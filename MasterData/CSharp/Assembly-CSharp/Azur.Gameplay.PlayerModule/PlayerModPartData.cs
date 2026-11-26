using System.Collections.Generic;
using Azur.Gameplay.Table;
using Protocal.Cs;

namespace Azur.Gameplay.PlayerModule;

public class PlayerModPartData
{
	public const int EyeChannelStride = 4;

	public const int EmptyColorId = -1;

	private List<int> m_ColorIds = new List<int>();

	private List<uint> m_colorFormulaIds = new List<uint>(4) { 0u, 0u };

	private int m_TypeValue;

	private int m_Id;

	public int typeValue => m_TypeValue;

	public int id => m_Id;

	public IReadOnlyList<uint> GetColorFormulaIds()
	{
		return m_colorFormulaIds;
	}

	public void SetColorFormulaId(int presetId, int offset = 0)
	{
		if (offset >= 0 && offset < m_colorFormulaIds.Count)
		{
			m_colorFormulaIds.set_Item(offset, (uint)presetId);
		}
	}

	public IReadOnlyList<int> GetColorIds()
	{
		return m_ColorIds;
	}

	public void GetEyeColorHalves(List<int> left, List<int> right)
	{
		left.Clear();
		right.Clear();
		int num = m_ColorIds.Count / 2;
		for (int i = 0; i < num; i++)
		{
			left.Add(m_ColorIds.get_Item(i));
		}
		for (int j = num; j < m_ColorIds.Count; j++)
		{
			right.Add(m_ColorIds.get_Item(j));
		}
	}

	public IReadOnlyList<int> GetColorIdsToAvatar()
	{
		return m_ColorIds;
	}

	public PlayerModPartData(PartInfo data)
	{
		RefreshPartData(data);
	}

	public PlayerModPartData()
	{
	}

	public void RefreshPartData(PartInfo data)
	{
		if (data.ShouldSerializeType() && data.type != 0)
		{
			m_TypeValue = (int)data.type;
		}
		if (data.ShouldSerializeId() && data.id != 0)
		{
			m_Id = (int)data.id;
		}
		if (data.colors != null && data.colors.Count > 0)
		{
			LoadColorIds(data);
		}
		if (data.colorFormularIds != null)
		{
			m_colorFormulaIds = new List<uint>(data.colorFormularIds.Length);
			for (int i = 0; i < data.colorFormularIds.Length; i++)
			{
				m_colorFormulaIds.Add(data.colorFormularIds[i]);
			}
		}
	}

	public PlayerModPartData(TDColorFormula td)
	{
		m_TypeValue = td.part;
		m_Id = td.wardrobeId;
		if (td.GetColorIds().Count > 0)
		{
			m_ColorIds = ((m_TypeValue == 3) ? td.GetEyeColorIds() : td.GetColorIds());
		}
		m_colorFormulaIds.set_Item(0, (uint)td.id);
		if (m_TypeValue == 3)
		{
			m_ColorIds = PadEyeHalf(m_ColorIds);
			m_ColorIds.AddRange(m_ColorIds);
			m_colorFormulaIds.set_Item(1, (uint)td.id);
		}
	}

	public void SetTypeAndColorFormulaId(int type, int colorFormulaId, int eyeOffset = 0)
	{
		m_TypeValue = type;
		TDColorFormula data = TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetData(colorFormulaId);
		m_Id = data.wardrobeId;
		List<int> list = ((m_TypeValue == 3) ? data.GetEyeColorIds() : data.GetColorIds());
		if (list != null && list.Count > 0)
		{
			ApplyFormulaColorIds(list, eyeOffset);
		}
		m_colorFormulaIds.set_Item(eyeOffset, (uint)colorFormulaId);
	}

	private void ApplyFormulaColorIds(IReadOnlyList<int> ids, int eyeOffset)
	{
		if (m_TypeValue != 3)
		{
			m_ColorIds = new List<int>(ids);
			return;
		}
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		GetEyeColorHalves(list, list2);
		List<int> list3 = ((eyeOffset == 0) ? list : list2);
		list3.Clear();
		list3.AddRange(ids);
		ReplaceEyeColorIds(list, list2);
	}

	public void SetWardrobeId(int wardrobeId)
	{
		m_Id = wardrobeId;
	}

	public void SetColorId(int colorId, int index)
	{
		if (index >= 0)
		{
			while (m_ColorIds.Count <= index)
			{
				m_ColorIds.Add(-1);
			}
			m_ColorIds.set_Item(index, colorId);
		}
	}

	public void ReplaceEyeColorIds(IReadOnlyList<int> left, IReadOnlyList<int> right)
	{
		m_ColorIds = new List<int>(8);
		m_ColorIds.AddRange(PadEyeHalf(left));
		m_ColorIds.AddRange(PadEyeHalf(right));
	}

	private static List<int> PadEyeHalf(IReadOnlyList<int> src)
	{
		List<int> list = new List<int>(4);
		int num = ((src != null) ? ((src.Count > 4) ? 4 : src.Count) : 0);
		for (int i = 0; i < num; i++)
		{
			list.Add(src.get_Item(i));
		}
		while (list.Count < 4)
		{
			list.Add(-1);
		}
		return list;
	}

	public void WriteColorsToPartInfo(PartInfo partInfo)
	{
		partInfo.colors.Clear();
		if (m_ColorIds == null || m_ColorIds.Count == 0)
		{
			return;
		}
		if (m_TypeValue == 3)
		{
			int num = m_ColorIds.Count / 2;
			for (int i = 0; i < num; i++)
			{
				if (m_ColorIds.get_Item(i) >= 0)
				{
					AddColorPair(partInfo, i, m_ColorIds.get_Item(i));
				}
			}
			for (int j = num; j < m_ColorIds.Count; j++)
			{
				if (m_ColorIds.get_Item(j) >= 0)
				{
					AddColorPair(partInfo, 4 + (j - num), m_ColorIds.get_Item(j));
				}
			}
			return;
		}
		for (int k = 0; k < m_ColorIds.Count; k++)
		{
			if (m_ColorIds.get_Item(k) >= 0)
			{
				AddColorPair(partInfo, k, m_ColorIds.get_Item(k));
			}
		}
	}

	private static void AddColorPair(PartInfo partInfo, int index, int colorId)
	{
		ColorPair colorPair = ProtoFactory.Get<ColorPair>();
		colorPair.index = (uint)index;
		colorPair.colorId = (uint)colorId;
		partInfo.colors.Add(colorPair);
	}

	private void LoadColorIds(PartInfo data)
	{
		m_ColorIds = new List<int>();
		if (m_TypeValue == 3)
		{
			LoadEyeColorsByIndex(data);
			return;
		}
		List<ColorPair> list = new List<ColorPair>(data.colors.Count);
		for (int i = 0; i < data.colors.Count; i++)
		{
			list.Add(data.colors.get_Item(i));
		}
		list.Sort((ColorPair a, ColorPair b) => a.index.CompareTo(b.index));
		for (int num = 0; num < list.Count; num++)
		{
			m_ColorIds.Add((int)list.get_Item(num).colorId);
		}
	}

	private void LoadEyeColorsByIndex(PartInfo data)
	{
		int[] array = new int[4] { -1, -1, -1, -1 };
		int[] array2 = new int[4] { -1, -1, -1, -1 };
		for (int i = 0; i < data.colors.Count; i++)
		{
			ColorPair colorPair = data.colors.get_Item(i);
			if (colorPair != null && colorPair.index < 8)
			{
				int index = (int)colorPair.index;
				int colorId = (int)colorPair.colorId;
				if (index < 4)
				{
					array[index] = colorId;
				}
				else if (index < 8)
				{
					array2[index - 4] = colorId;
				}
			}
		}
		m_ColorIds.AddRange(array);
		m_ColorIds.AddRange(array2);
	}

	public PlayerModPartData Clone()
	{
		PlayerModPartData playerModPartData = new PlayerModPartData();
		if (m_ColorIds != null)
		{
			playerModPartData.m_ColorIds = new List<int>(m_ColorIds.Count);
			playerModPartData.m_ColorIds.AddRange(m_ColorIds);
		}
		if (m_colorFormulaIds != null)
		{
			playerModPartData.m_colorFormulaIds = new List<uint>(m_colorFormulaIds.Count);
			playerModPartData.m_colorFormulaIds.AddRange(m_colorFormulaIds);
		}
		playerModPartData.m_TypeValue = m_TypeValue;
		playerModPartData.m_Id = m_Id;
		return playerModPartData;
	}
}
