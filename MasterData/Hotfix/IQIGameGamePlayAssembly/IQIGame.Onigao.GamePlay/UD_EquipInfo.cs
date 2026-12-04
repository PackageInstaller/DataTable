using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_EquipInfo : UIBaseData
{
	private List<ItemEquipmentData> _equipItems = new List<ItemEquipmentData>(8);

	private IReadOnlyDictionary<int, float> _dicAllAttributeCid2Value;

	private List<int> _allAttributeCids = new List<int>(8);

	public UIEquipInfoTabType viewType { get; set; }

	public ItemEquipmentData equipItem { get; private set; }

	public IReadOnlyList<ItemEquipmentData> equipItems => _equipItems;

	public int equipCount => _equipItems.Count;

	public int equipIndex => IndexOf(equipItem);

	public IReadOnlyList<int> allAttributeCids => _allAttributeCids;

	public UD_EquipInfo Sync(UIEquipInfoTabType viewType, ItemEquipmentData equipItem, List<ItemEquipmentData> equipItems)
	{
		this.viewType = viewType;
		this.equipItem = equipItem;
		_equipItems.Clear();
		if (equipItems != null && equipItems.Count > 0)
		{
			_equipItems.AddRange(equipItems);
		}
		else
		{
			_equipItems.Add(equipItem);
		}
		_dicAllAttributeCid2Value = AttributeDataUtils.GetEquipAllAttributeDic(this.equipItem, GameDataCenter.PlayerData.equipSkins);
		_allAttributeCids.Clear();
		_allAttributeCids.AddRange(_dicAllAttributeCid2Value.Keys);
		return this;
	}

	public void ChangeEquip(ItemEquipmentData equipItem)
	{
		this.equipItem = equipItem;
		_dicAllAttributeCid2Value = AttributeDataUtils.GetEquipAllAttributeDic(this.equipItem, GameDataCenter.PlayerData.equipSkins);
		_allAttributeCids.Clear();
		_allAttributeCids.AddRange(_dicAllAttributeCid2Value.Keys);
	}

	public void ChangeEquip(int index)
	{
		ChangeEquip(GetEquip(index));
	}

	public int IndexOf(ItemEquipmentData equipItem)
	{
		return equipItems.IndexOf(equipItem);
	}

	private ItemEquipmentData GetEquip(int index)
	{
		return equipItems.get_Item(index);
	}

	public void RefresEquipItems()
	{
		ItemModuleData item = GameDataCenter.PlayerData.item;
		for (int num = _equipItems.Count - 1; num >= 0; num--)
		{
			ItemEquipmentData itemEquipmentData = _equipItems.get_Item(num);
			if (itemEquipmentData.id <= 0 || !item.IsContainsItem(itemEquipmentData.id))
			{
				_equipItems.Remove(itemEquipmentData);
			}
		}
	}

	public float GetAttributeValue(int attributeCid)
	{
		if (!_dicAllAttributeCid2Value.TryGetValue(attributeCid, out var value))
		{
			return 0f;
		}
		return value;
	}

	public float GetLevelAttributeGrowth(int attributeCid)
	{
		return AttributeDataUtils.GetEquipStarAttributeGrowth(equipItem, attributeCid);
	}

	public void Clear()
	{
		viewType = UIEquipInfoTabType.Details;
		equipItem = null;
		_equipItems.Clear();
		_dicAllAttributeCid2Value = null;
		_allAttributeCids.Clear();
	}

	public override void OnPoolReset()
	{
		Clear();
	}

	public static UD_EquipInfo NewFromPool()
	{
		return ClassPool<UD_EquipInfo>.Get();
	}
}
