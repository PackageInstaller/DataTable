using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.World.Tools;
using Protocal.Cs;

namespace Azur.Gameplay.PlayerModule;

public class AvatarData
{
	private const string ClothPrefabFolder = "Character/Prefab/";

	private const string HeadPrefabFolder = "Character/Replacement/HeadWear/";

	private const string BreastPrefabFolder = "Character/Replacement/ChestWear/";

	private const string BackPrefabFolder = "Character/Replacement/BackWear/";

	public static int Default_Cloth_ID = 10001;

	private readonly Dictionary<int, PlayerModPartData> m_PartInfoDict = new Dictionary<int, PlayerModPartData>();

	private readonly Dictionary<int, List<int>> m_ClothesDict = new Dictionary<int, List<int>>
	{
		[1] = new List<int>(),
		[2] = new List<int>(),
		[3] = new List<int>(),
		[4] = new List<int>(),
		[5] = new List<int>()
	};

	private Dictionary<int, int> m_Clothes2PresetId = new Dictionary<int, int>();

	private readonly Dictionary<int, List<int>> m_dicClothesColorFormula = new Dictionary<int, List<int>>();

	private readonly Dictionary<int, List<ColorPair>> m_dicClothesColorPair = new Dictionary<int, List<ColorPair>>();

	private readonly Dictionary<int, Dictionary<int, ClothesControl.SStockingInfo>> m_stockingValueDict = new Dictionary<int, Dictionary<int, ClothesControl.SStockingInfo>>();

	public bool IsFrozen { get; private set; }

	public int Sex { get; private set; }

	public int Complexion { get; private set; }

	public IReadOnlyDictionary<int, PlayerModPartData> PartInfoDict => m_PartInfoDict;

	public IReadOnlyDictionary<int, int> Clothes2PresetId => m_Clothes2PresetId;

	public IReadOnlyDictionary<int, List<int>> ClothesDict => m_ClothesDict;

	public IReadOnlyDictionary<int, List<int>> ClothesColorFormula => m_dicClothesColorFormula;

	public IReadOnlyDictionary<int, List<ColorPair>> ClothesColorPair => m_dicClothesColorPair;

	public AvatarData Freeze()
	{
		IsFrozen = true;
		return this;
	}

	private void EnsureEditable()
	{
		if (IsFrozen)
		{
			throw new InvalidOperationException("Frozen AvatarData cannot be modified. Clone it before editing.");
		}
	}

	public int GetClothId()
	{
		return GetClothesId(ClothesControl.EClothesRegion.Cloth);
	}

	public int GetWeaponId()
	{
		return GetClothesId(ClothesControl.EClothesRegion.Weapon);
	}

	public string GetTeamPic()
	{
		TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(GetClothId());
		if (data == null || data.teamPic == null)
		{
			return string.Empty;
		}
		int num = ((Sex != 1) ? 1 : 0);
		if (num >= data.teamPic.Count || data.teamPic.get_Item(num) == null || data.teamPic.get_Item(num).Count == 0)
		{
			return string.Empty;
		}
		return data.teamPic.get_Item(num).get_Item(0);
	}

	public string GetModelPath(int heroConfigId)
	{
		return GetPartPath(ClothesControl.EClothesRegion.Cloth, GetClothId());
	}

	public string GetAnimatorPath(int heroConfigId)
	{
		TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(GetClothId());
		if (data == null)
		{
			return string.Empty;
		}
		Dictionary<string, string> dictionary = ((Sex == 1) ? data.clothingAstM : data.clothingAstF);
		if (dictionary == null || !dictionary.TryGetValue(heroConfigId.ToString(), out var value))
		{
			return string.Empty;
		}
		return value;
	}

	public string GetPartPath(ClothesControl.EClothesRegion region, int clothingItemId)
	{
		TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(clothingItemId);
		if (data == null)
		{
			return string.Empty;
		}
		string text;
		switch (region)
		{
		case ClothesControl.EClothesRegion.Cloth:
		{
			text = "Character/Prefab/";
			string text2 = ((Sex == 1) ? data.clothingAvatarM : data.clothingAvatarF);
			if (!string.IsNullOrEmpty(text2))
			{
				return text + text2 + ".prefab";
			}
			return string.Empty;
		}
		case ClothesControl.EClothesRegion.Head:
			text = "Character/Replacement/HeadWear/";
			break;
		case ClothesControl.EClothesRegion.Breast:
			text = "Character/Replacement/ChestWear/";
			break;
		case ClothesControl.EClothesRegion.Back:
			text = "Character/Replacement/BackWear/";
			break;
		default:
			return string.Empty;
		}
		string text3 = ((Sex == 1) ? data.resPathM : data.resPathF);
		if (!string.IsNullOrEmpty(text3))
		{
			return text + text3 + ".prefab";
		}
		return string.Empty;
	}

	private int GetClothesId(ClothesControl.EClothesRegion region)
	{
		if (!m_ClothesDict.TryGetValue((int)region, out var value) || value.Count <= 0)
		{
			return 0;
		}
		return value.get_Item(0);
	}

	public int GetWardrobeId(EPlayerModType modType)
	{
		if (m_PartInfoDict.TryGetValue((int)modType, out var value))
		{
			return value.id;
		}
		return -1;
	}

	public void SetColorFormulaId(EPlayerModType modType, int formulaId, int eyeOffset = 0)
	{
		EnsureEditable();
		if (formulaId <= 0)
		{
			return;
		}
		if (modType == EPlayerModType.Skin)
		{
			Complexion = formulaId;
			return;
		}
		if (!m_PartInfoDict.TryGetValue((int)modType, out var value))
		{
			value = new PlayerModPartData();
			m_PartInfoDict.Add((int)modType, value);
		}
		value.SetTypeAndColorFormulaId((int)modType, formulaId, eyeOffset);
	}

	public void SetWardrobeId(EPlayerModType modType, int wardrobeId)
	{
		EnsureEditable();
		if (wardrobeId > 0)
		{
			if (!m_PartInfoDict.TryGetValue((int)modType, out var value))
			{
				value = new PlayerModPartData();
				m_PartInfoDict.Add((int)modType, value);
			}
			value.SetWardrobeId(wardrobeId);
		}
		else
		{
			m_PartInfoDict.Remove((int)modType);
		}
	}

	public void SetPartPresetId(int modType, int presetId, int offset = 0)
	{
		EnsureEditable();
		if (modType == 12)
		{
			Complexion = presetId;
			return;
		}
		if (!m_PartInfoDict.TryGetValue(modType, out var value))
		{
			value = new PlayerModPartData();
			m_PartInfoDict.Add(modType, value);
		}
		value.SetColorFormulaId(presetId, offset);
	}

	public int GetPartPresetId(int modType, int eyeOffset = 0)
	{
		if (modType == 12)
		{
			return Complexion;
		}
		if (m_PartInfoDict.TryGetValue(modType, out var value))
		{
			IReadOnlyList<uint> colorFormulaIds = value.GetColorFormulaIds();
			if (colorFormulaIds.Count > 0)
			{
				if (eyeOffset > 0 && eyeOffset < colorFormulaIds.Count)
				{
					return (int)colorFormulaIds.get_Item(eyeOffset);
				}
				return (int)colorFormulaIds.get_Item(0);
			}
		}
		return 0;
	}

	public int GetColorId(EPlayerModType modType, int colorIndex)
	{
		if (m_PartInfoDict.TryGetValue((int)modType, out var value))
		{
			IReadOnlyList<int> colorIds = value.GetColorIds();
			if (colorIndex > 0)
			{
				if (colorIds.Count >= colorIndex)
				{
					return colorIds.get_Item(colorIndex - 1);
				}
				return -1;
			}
			if (colorIds.Count > 0)
			{
				return colorIds.get_Item(0);
			}
		}
		return -1;
	}

	public IReadOnlyList<int> GetColorIds(EPlayerModType modType)
	{
		if (m_PartInfoDict.TryGetValue((int)modType, out var value))
		{
			return value.GetColorIds();
		}
		return null;
	}

	public void SetColorId(EPlayerModType modType, int colorId, int colorIndex)
	{
		EnsureEditable();
		if (m_PartInfoDict.TryGetValue((int)modType, out var value))
		{
			value.SetColorId(colorId, colorIndex);
		}
	}

	public void ReplaceEyeColorIds(EPlayerModType modType, IReadOnlyList<int> left, IReadOnlyList<int> right)
	{
		EnsureEditable();
		if (m_PartInfoDict.TryGetValue((int)modType, out var value))
		{
			value.ReplaceEyeColorIds(left, right);
		}
	}

	private bool CheckClothesConflict(int clothId1, int clothId2)
	{
		TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(clothId1);
		TDClothingItem data2 = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(clothId2);
		if (data != null && data2 != null)
		{
			foreach (int item in data.occupy)
			{
				if (data2.occupy.Contains(item))
				{
					return true;
				}
			}
		}
		return false;
	}

	public void SetClothesId(int clothId)
	{
		EnsureEditable();
		TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(clothId);
		if (!m_ClothesDict.TryGetValue(data.typeId, out var value))
		{
			return;
		}
		if (data.typeId == 1 || data.typeId == 5)
		{
			value.Clear();
		}
		foreach (KeyValuePair<int, List<int>> item in m_ClothesDict)
		{
			for (int num = item.Value.Count - 1; num >= 0; num--)
			{
				if (CheckClothesConflict(clothId, item.Value.get_Item(num)) && num < value.Count)
				{
					value.RemoveAt(num);
				}
			}
		}
		value.Add(clothId);
	}

	public void RemoveClothesId(int clothId)
	{
		EnsureEditable();
		TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(clothId);
		if (m_ClothesDict.TryGetValue(data.typeId, out var value))
		{
			value.Remove(clothId);
		}
	}

	public void ResetClothColorDic(int clothId)
	{
		EnsureEditable();
		if (m_dicClothesColorPair.ContainsKey(clothId))
		{
			m_dicClothesColorPair.get_Item(clothId).Clear();
		}
	}

	public void ResetClothColorFormulaDic(int clothId)
	{
		EnsureEditable();
		if (m_dicClothesColorFormula.ContainsKey(clothId))
		{
			m_dicClothesColorFormula.get_Item(clothId).Clear();
		}
	}

	public void SetClothColor(int clothId, int region, int colorInt)
	{
		EnsureEditable();
		if (!m_dicClothesColorPair.ContainsKey(clothId))
		{
			m_dicClothesColorPair.set_Item(clothId, new List<ColorPair>());
		}
		ColorPair colorPair = (from pair in m_dicClothesColorPair.get_Item(clothId)
			where pair.index == region
			select pair).FirstOrDefault();
		if (colorPair == null)
		{
			m_dicClothesColorPair.get_Item(clothId).Add(new ColorPair
			{
				index = (uint)region,
				colorId = (uint)colorInt
			});
		}
		else
		{
			colorPair.colorId = (uint)colorInt;
		}
	}

	public void SetClothColorFormulaId(int clothId, int colorFormulaId)
	{
		EnsureEditable();
		m_dicClothesColorFormula.set_Item(clothId, new List<int> { colorFormulaId });
	}

	public void SetSilkValue(int clothId, int stockingId, int silkValue)
	{
		EnsureEditable();
		if (!m_stockingValueDict.TryGetValue(clothId, out var value) || value == null)
		{
			value = new Dictionary<int, ClothesControl.SStockingInfo>();
			m_stockingValueDict.set_Item(clothId, value);
		}
		foreach (int item in new List<int>(value.Keys))
		{
			ClothesControl.SStockingInfo value2 = value.get_Item(item);
			value2.bUse = false;
			value.set_Item(item, value2);
		}
		value.set_Item(stockingId, new ClothesControl.SStockingInfo(stockingId, silkValue, bUse: true));
	}

	public ClothesControl.SStockingInfo GetSilkValue(int clothId, int stockingId = 0)
	{
		TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(clothId);
		int configId = ((data.stockingRecommendIds.Count <= 0) ? 1 : data.stockingRecommendIds.get_Item(0));
		ClothesControl.SStockingInfo result = new ClothesControl.SStockingInfo(configId, AvatarManager.DefaultSilkVal);
		if (!m_stockingValueDict.TryGetValue(clothId, out var value) || value == null)
		{
			return result;
		}
		foreach (ClothesControl.SStockingInfo item in new List<ClothesControl.SStockingInfo>(value.Values))
		{
			if (stockingId != 0)
			{
				if (item.configId == stockingId)
				{
					return item;
				}
			}
			else if (item.bUse)
			{
				return item;
			}
		}
		return result;
	}

	public Dictionary<int, ClothesControl.SStockingInfo> GetSilkValueDict()
	{
		Dictionary<int, ClothesControl.SStockingInfo> dictionary = new Dictionary<int, ClothesControl.SStockingInfo>();
		foreach (KeyValuePair<int, Dictionary<int, ClothesControl.SStockingInfo>> item in m_stockingValueDict)
		{
			foreach (KeyValuePair<int, ClothesControl.SStockingInfo> item2 in item.Value)
			{
				if (item2.Value.bUse)
				{
					dictionary.set_Item(item.Key, item2.Value);
					break;
				}
			}
		}
		return dictionary;
	}

	public void Refresh(PlayerWardrobeData data)
	{
		EnsureEditable();
		m_PartInfoDict.Clear();
		ClearClothes(data.list_Clothes.Count);
		m_dicClothesColorFormula.Clear();
		m_dicClothesColorPair.Clear();
		m_stockingValueDict.Clear();
		Sex = data.sex;
		Complexion = data.complexion;
		foreach (KeyValuePair<int, PlayerModPartData> item in data.PartInfoDict)
		{
			m_PartInfoDict.Add(item.Key, item.Value.Clone());
		}
		int num = -1;
		int num2 = -1;
		for (int i = 0; i < data.list_Clothes.Count; i++)
		{
			if (data.list_Clothes.get_Item(i).type == 1)
			{
				num = (int)data.list_Clothes.get_Item(i).id;
				foreach (KeyValuePair<int, Dictionary<int, int>> item2 in data.MapClothId2PresetId)
				{
					if (item2.Key == Sex && item2.Value.ContainsKey(num))
					{
						m_Clothes2PresetId.set_Item(num, item2.Value.get_Item(num));
					}
				}
			}
			if (data.list_Clothes.get_Item(i).type == 99)
			{
				num2 = i;
				continue;
			}
			int id = (int)data.list_Clothes.get_Item(i).id;
			TDClothingItem data2 = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(id);
			if (!(data2 != null))
			{
				continue;
			}
			if (m_ClothesDict.TryGetValue(data2.typeId, out var value))
			{
				value.Add(id);
				m_dicClothesColorPair.Add(id, data.list_Clothes.get_Item(i).colors.Select((ColorPair cp) => new ColorPair
				{
					index = cp.index,
					colorId = cp.colorId
				}).ToList());
				if (data.list_Clothes.get_Item(i).colorFormularIds != null)
				{
					m_dicClothesColorFormula.Add(id, data.list_Clothes.get_Item(i).colorFormularIds.Select((uint result) => (int)result).ToList());
				}
			}
			else
			{
				MJLog.LogError("添加装饰失败,没有这个部位:{0}", data2.typeId);
			}
		}
		if (num2 != -1 && num != -1)
		{
			int id2 = (int)data.list_Clothes.get_Item(num2).id;
			int stocks = (int)data.list_Clothes.get_Item(num2).stocks;
			if (stocks != 0)
			{
				m_stockingValueDict.Add(num, new Dictionary<int, ClothesControl.SStockingInfo> { [id2] = new ClothesControl.SStockingInfo(id2, stocks, bUse: true) });
			}
		}
	}

	public void SetSex(int sex)
	{
		EnsureEditable();
		Sex = sex;
	}

	public void CopyPartInfoFrom(AvatarData source)
	{
		EnsureEditable();
		m_PartInfoDict.Clear();
		foreach (KeyValuePair<int, PlayerModPartData> item in source.m_PartInfoDict)
		{
			m_PartInfoDict.set_Item(item.Key, item.Value.Clone());
		}
		Complexion = source.Complexion;
	}

	public void CopyClothesFrom(AvatarData source)
	{
		EnsureEditable();
		ClearClothes(source.m_ClothesDict.Values.Sum((List<int> v) => v.Count));
		foreach (KeyValuePair<int, List<int>> item in source.m_ClothesDict)
		{
			m_ClothesDict.set_Item(item.Key, item.Value.ToList());
		}
		m_dicClothesColorPair.Clear();
		foreach (KeyValuePair<int, List<ColorPair>> item2 in source.m_dicClothesColorPair)
		{
			m_dicClothesColorPair.set_Item(item2.Key, item2.Value.Select((ColorPair cp) => new ColorPair
			{
				index = cp.index,
				colorId = cp.colorId
			}).ToList());
		}
		m_dicClothesColorFormula.Clear();
		foreach (KeyValuePair<int, List<int>> item3 in source.m_dicClothesColorFormula)
		{
			m_dicClothesColorFormula.set_Item(item3.Key, item3.Value.ToList());
		}
		m_stockingValueDict.Clear();
		foreach (KeyValuePair<int, Dictionary<int, ClothesControl.SStockingInfo>> item4 in source.m_stockingValueDict)
		{
			m_stockingValueDict.set_Item(item4.Key, new Dictionary<int, ClothesControl.SStockingInfo>(item4.Value));
		}
	}

	public void CopyClothesIdFrom(AvatarData source)
	{
		EnsureEditable();
		ClearClothes(source.m_ClothesDict.Values.Sum((List<int> v) => v.Count));
		foreach (KeyValuePair<int, List<int>> item in source.m_ClothesDict)
		{
			m_ClothesDict.set_Item(item.Key, item.Value.ToList());
		}
	}

	public AvatarData Clone()
	{
		AvatarData avatarData = new AvatarData();
		avatarData.Sex = Sex;
		avatarData.Complexion = Complexion;
		foreach (KeyValuePair<int, PlayerModPartData> item in m_PartInfoDict)
		{
			avatarData.m_PartInfoDict.set_Item(item.Key, item.Value.Clone());
		}
		foreach (KeyValuePair<int, List<int>> item2 in m_ClothesDict)
		{
			avatarData.m_ClothesDict.set_Item(item2.Key, item2.Value.Clone());
		}
		foreach (KeyValuePair<int, List<ColorPair>> item3 in m_dicClothesColorPair)
		{
			avatarData.m_dicClothesColorPair.set_Item(item3.Key, item3.Value.Select((ColorPair cp) => new ColorPair
			{
				index = cp.index,
				colorId = cp.colorId
			}).ToList());
		}
		foreach (KeyValuePair<int, List<int>> item4 in m_dicClothesColorFormula)
		{
			avatarData.m_dicClothesColorFormula.set_Item(item4.Key, item4.Value.Clone());
		}
		foreach (KeyValuePair<int, Dictionary<int, ClothesControl.SStockingInfo>> item5 in m_stockingValueDict)
		{
			avatarData.m_stockingValueDict.set_Item(item5.Key, new Dictionary<int, ClothesControl.SStockingInfo>(item5.Value));
		}
		foreach (KeyValuePair<int, int> item6 in m_Clothes2PresetId)
		{
			avatarData.m_Clothes2PresetId.set_Item(item6.Key, item6.Value);
		}
		return avatarData;
	}

	public void SetPresetIdByClothId(int clothId, int presetId)
	{
		EnsureEditable();
		m_Clothes2PresetId.set_Item(clothId, presetId);
	}

	public void SetDefaultAvatarData(int sex, bool bClearCloth = true)
	{
		EnsureEditable();
		Sex = sex;
		Complexion = TDColorFormulaTable.GetDefaultColorFormulaId(12, sex);
		foreach (int initialDatum in TDColorFormulaTable.GetInitialData())
		{
			TDColorFormula data = TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetData(initialDatum);
			if (!(null == data) && data.sex == sex && data.part != 12 && data.part != 11)
			{
				m_PartInfoDict.set_Item(data.part, new PlayerModPartData(data));
			}
		}
		if (bClearCloth)
		{
			ClearClothes();
		}
		ClearClothes();
	}

	public void OnReset()
	{
		m_PartInfoDict.Clear();
		m_PartInfoDict.Clear();
	}

	public void ClearClothes(int count = 0)
	{
		EnsureEditable();
		foreach (KeyValuePair<int, List<int>> item2 in m_ClothesDict)
		{
			item2.Value.Clear();
		}
		if (count == 0)
		{
			IReadOnlyList<IReadOnlyList<int>> readOnlyList = TDGameExtend.listListVal(TDGameTable.GetData("CLOTHING_DEFAULT_CONF"));
			if (readOnlyList != null)
			{
				foreach (IReadOnlyList<int> item3 in readOnlyList)
				{
					if (item3 != null && item3.Count >= 2)
					{
						int key = item3.get_Item(0);
						int item = item3.get_Item(1);
						if (m_ClothesDict.TryGetValue(key, out var value))
						{
							value.Add(item);
						}
					}
				}
			}
		}
		m_stockingValueDict.Clear();
		m_dicClothesColorPair.Clear();
		m_dicClothesColorFormula.Clear();
	}
}
