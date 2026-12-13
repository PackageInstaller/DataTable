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

	public SoulFilterPlanUIData(Dictionary<uint, byte> _1, List<int> _1)
	{
		if (_1 != null)
		{
			int[] source = Enum.GetValues(typeof(SoulFilterPlanKey)).Cast<int>().ToArray();
			foreach (uint item in _1.Keys.ToList())
			{
				if (!source.Contains((int)item))
				{
					_1.Remove(item);
				}
			}
		}
		DicFilterValues = new Dictionary<uint, byte>(_1?.Count ?? 1);
		SetFilterValues(_1);
		SoulTypeIds = new List<int>();
		if (_1 != null)
		{
			SoulTypeIds.AddRange(_1);
		}
	}

	public SoulFilterPlanUIData(List<SoulFilterPlanKey> _1)
	{
		DicFilterValues = new Dictionary<uint, byte>(_1?.Count ?? 1);
		if (_1 != null)
		{
			foreach (SoulFilterPlanKey item in _1)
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

	public bool SetFilterValue(SoulFilterPlanKey _1, byte _1)
	{
		if (HaveFilterValue(_1, _1))
		{
			return false;
		}
		byte b = (byte)(GetFilterValue(_1) | _1);
		SetValueWithModify(_1, b);
		return true;
	}

	public bool RemoveFilterValue(SoulFilterPlanKey _1, byte _1)
	{
		if (!HaveFilterValue(_1, _1))
		{
			return false;
		}
		byte b = (byte)(GetFilterValue(_1) & ~_1);
		SetValueWithModify(_1, b);
		return true;
	}

	public bool HaveFilterValue(SoulFilterPlanKey _1, byte _1)
	{
		return (GetFilterValue(_1) & _1) != 0;
	}

	public bool EqualFilterValue(SoulFilterPlanKey _1, byte _1)
	{
		return GetFilterValue(_1) == _1;
	}

	public bool HaveFilterValue(SoulFilterPlanKey _1)
	{
		return GetFilterValue(_1) != 0;
	}

	public bool HaveFilterType(SoulFilterPlanKey _1)
	{
		return DicFilterValues.ContainsKey((uint)_1);
	}

	public void ResetFilterValues()
	{
		foreach (uint item in DicFilterValues.Keys.ToList())
		{
			SetValueWithModify((SoulFilterPlanKey)item, 0);
		}
	}

	public byte GetFilterValue(SoulFilterPlanKey _1)
	{
		if (!DicFilterValues.ContainsKey((uint)_1))
		{
			return 0;
		}
		return DicFilterValues.get_Item((uint)_1);
	}

	public void SetSoulTypeIds(IEnumerable<int> _1)
	{
		SoulTypeIds.Clear();
		if (_1 != null)
		{
			SoulTypeIds.AddRange(_1);
		}
	}

	public void SetFilterValues(Dictionary<uint, byte> _1)
	{
		ResetFilterValues();
		if (_1 == null)
		{
			return;
		}
		DicFilterValues.Clear();
		foreach (KeyValuePair<uint, byte> item in _1)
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

	private void SetValueWithModify(SoulFilterPlanKey _1, byte _1)
	{
		byte filterValue = GetFilterValue(_1);
		if ((m_exclusiveTypes & (1 << (int)_1)) != 0L)
		{
			_1 = ((byte)(_1 & ~filterValue)).GetMaxFlagValue();
		}
		if ((m_getFail2FirstTypes & (1 << (int)_1)) != 0L && _1 == 0)
		{
			_1 = 1;
		}
		DicFilterValues.set_Item((uint)_1, _1);
	}
}
