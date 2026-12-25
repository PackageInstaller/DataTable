using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class SoulFilterPlanUIData
{
	private uint m_exclusiveTypes = GetExcludeTypes();

	private uint m_getFail2FirstTypes = GetDefaultValueTypes();

	public Dictionary<uint, byte> DicFilterValues { get; private set; }

	public List<int> SoulTypeIds { get; private set; }

	public static uint GetExcludeTypes()
	{
		return 67108355u;
	}

	public static uint GetDefaultValueTypes()
	{
		return 3u;
	}

	public SoulFilterPlanUIData()
	{
		Array values = Enum.GetValues(typeof(SoulFilterPlanKey));
		DicFilterValues = new Dictionary<uint, byte>(values.Length);
		foreach (int item in values)
		{
			if (item > 0)
			{
				DicFilterValues.set_Item((uint)item, (byte)0);
			}
		}
		ResetFilterValues();
		SoulTypeIds = new List<int>();
	}

	public SoulFilterPlanUIData(Dictionary<uint, byte> p1, List<int> p2)
	{
		if (p1 != null)
		{
			int[] source = Enum.GetValues(typeof(SoulFilterPlanKey)).Cast<int>().ToArray();
			foreach (uint item in p1.Keys.ToList())
			{
				if (!source.Contains((int)item))
				{
					p1.Remove(item);
				}
			}
		}
		DicFilterValues = new Dictionary<uint, byte>(p1?.Count ?? 1);
		SetFilterValues(p1);
		SoulTypeIds = new List<int>();
		if (p2 != null)
		{
			SoulTypeIds.AddRange(p2);
		}
	}

	public SoulFilterPlanUIData(List<SoulFilterPlanKey> p1)
	{
		DicFilterValues = new Dictionary<uint, byte>(p1?.Count ?? 1);
		if (p1 != null)
		{
			foreach (SoulFilterPlanKey item in p1)
			{
				if (item > SoulFilterPlanKey.SoulFilterPlanKey_None)
				{
					DicFilterValues.set_Item((uint)item, (byte)0);
				}
			}
		}
		ResetFilterValues();
		SoulTypeIds = new List<int>();
	}

	public bool SetFilterValue(SoulFilterPlanKey p1, byte p2)
	{
		if (HaveFilterValue(p1, p2))
		{
			return false;
		}
		byte p3 = (byte)(GetFilterValue(p1) | p2);
		SetValueWithModify(p1, p3);
		return true;
	}

	public bool RemoveFilterValue(SoulFilterPlanKey p1, byte p2)
	{
		if (!HaveFilterValue(p1, p2))
		{
			return false;
		}
		byte p3 = (byte)(GetFilterValue(p1) & ~p2);
		SetValueWithModify(p1, p3);
		return true;
	}

	public bool HaveFilterValue(SoulFilterPlanKey p1, byte p2)
	{
		return (GetFilterValue(p1) & p2) != 0;
	}

	public bool EqualFilterValue(SoulFilterPlanKey p1, byte p2)
	{
		return GetFilterValue(p1) == p2;
	}

	public bool HaveFilterValue(SoulFilterPlanKey p1)
	{
		return GetFilterValue(p1) != 0;
	}

	public bool HaveFilterType(SoulFilterPlanKey p1)
	{
		return DicFilterValues.ContainsKey((uint)p1);
	}

	public void ResetFilterValues()
	{
		foreach (uint item in DicFilterValues.Keys.ToList())
		{
			SetValueWithModify((SoulFilterPlanKey)item, 0);
		}
	}

	public byte GetFilterValue(SoulFilterPlanKey p1)
	{
		if (!DicFilterValues.ContainsKey((uint)p1))
		{
			return 0;
		}
		return DicFilterValues.get_Item((uint)p1);
	}

	public void SetSoulTypeIds(IEnumerable<int> p1)
	{
		SoulTypeIds.Clear();
		if (p1 != null)
		{
			SoulTypeIds.AddRange(p1);
		}
	}

	public void SetFilterValues(Dictionary<uint, byte> p1)
	{
		ResetFilterValues();
		if (p1 == null)
		{
			return;
		}
		DicFilterValues.Clear();
		foreach (KeyValuePair<uint, byte> item in p1)
		{
			SetValueWithModify((SoulFilterPlanKey)item.Key, item.Value);
		}
	}

	public bool IsValid4Server()
	{
		if (SoulTypeIds.Count > 0)
		{
			return true;
		}
		foreach (KeyValuePair<uint, byte> dicFilterValue in DicFilterValues)
		{
			if (((m_getFail2FirstTypes & (1 << (int)dicFilterValue.Key)) != 0) ? (dicFilterValue.Value > 1) : (dicFilterValue.Value > 0))
			{
				return true;
			}
		}
		return false;
	}

	private void SetValueWithModify(SoulFilterPlanKey p1, byte p2)
	{
		byte filterValue = GetFilterValue(p1);
		if ((m_exclusiveTypes & (1 << (int)p1)) != 0L)
		{
			p2 = ((byte)(p2 & ~filterValue)).GetMaxFlagValue();
		}
		if ((m_getFail2FirstTypes & (1 << (int)p1)) != 0L && p2 == 0)
		{
			p2 = 1;
		}
		DicFilterValues.set_Item((uint)p1, p2);
	}
}
