using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using HttpProto;

namespace GameLogic.GameModules.PlayerModule;

public class EquipWear
{
	private Buddy _ownerBuddy;

	private long[] _equips = new long[GlobalConfig.EQUIP_SLOT];

	private long[] _suits = new long[GlobalConfig.SUIT_SEAT_MAX];

	public long this[EnumEquipSlot slot] => _equips[(int)slot];

	public long this[EnumSuitSlot slot] => _suits[(int)(slot - 1)];

	public List<Skill> CoreSkill
	{
		get
		{
			List<Skill> list = null;
			_ = CoreData;
			if (this[EnumEquipSlot.Core] > 0)
			{
				ProtoData_Item item = DataMisc.GetItem((_ownerBuddy == null) ? null : _ownerBuddy.OwnerPlayer, this[EnumEquipSlot.Core]);
				if (item != null)
				{
					GameData_Equip equipDataOfItemCsvId = DataMisc.GetEquipDataOfItemCsvId(item.CsvId());
					if (equipDataOfItemCsvId != null && !equipDataOfItemCsvId.skillId.IsNullOrEmpty())
					{
						list = Singleton<EquipManager>.Get().GetEquipSkill(equipDataOfItemCsvId.skillId, item.awake);
					}
				}
			}
			if (list == null)
			{
				list = new List<Skill>();
			}
			for (int i = 0; i < list.Count; i++)
			{
				Skill skill = list.get_Item(i);
				if (skill == null || skill.Data == null)
				{
					continue;
				}
				int num = 0;
				for (int j = 0; j < list.Count; j++)
				{
					Skill skill2 = list.get_Item(j);
					if (skill2 != null && skill2.Data != null && skill2.Data.ID == skill.Data.ID)
					{
						num++;
					}
				}
				skill.PassiveExecuteCount = ((num <= 0) ? 1 : num);
			}
			return list;
		}
	}

	public GameData_Equip CoreData
	{
		get
		{
			if (this[EnumEquipSlot.Core] > 0)
			{
				ProtoData_Item item = DataMisc.GetItem((_ownerBuddy == null) ? null : _ownerBuddy.OwnerPlayer, this[EnumEquipSlot.Core]);
				if (item != null)
				{
					return DataMisc.GetEquipDataOfItemCsvId(item.CsvId());
				}
			}
			return null;
		}
	}

	public List<Skill> SuitSkills
	{
		get
		{
			List<Skill> list = new List<Skill>();
			List<VecInt2> suitGroupState = GetSuitGroupState();
			for (int i = 0; i < suitGroupState.Count; i++)
			{
				list.AddRange(Singleton<EquipManager>.Get().GetSuitGroupSkill(suitGroupState.get_Item(i).x, suitGroupState.get_Item(i).y));
			}
			for (int j = 0; j < list.Count; j++)
			{
				Skill skill = list.get_Item(j);
				if (skill == null || skill.Data == null)
				{
					continue;
				}
				int num = 0;
				for (int k = 0; k < list.Count; k++)
				{
					Skill skill2 = list.get_Item(k);
					if (skill2 != null && skill2.Data != null && skill2.Data.ID == skill.Data.ID)
					{
						num++;
					}
				}
				skill.PassiveExecuteCount = ((num <= 0) ? 1 : num);
			}
			return list;
		}
	}

	public EquipWear(Buddy buddy)
	{
		_ownerBuddy = buddy;
	}

	public void GetCoreBulletMech(List<string> out_list)
	{
		if (out_list == null)
		{
			return;
		}
		GameData_Equip coreData = CoreData;
		if (coreData == null || coreData.bulletMechId.IsNullOrEmpty())
		{
			return;
		}
		string[] array = coreData.bulletMechId.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			if (!array[i].IsNullOrEmpty())
			{
				out_list.Add(array[i]);
			}
		}
	}

	public void GetSuitBulletMech(List<string> out_list)
	{
		if (out_list == null)
		{
			return;
		}
		List<VecInt2> suitGroupState = GetSuitGroupState();
		for (int i = 0; i < suitGroupState.Count; i++)
		{
			int x = suitGroupState.get_Item(i).x;
			int y = suitGroupState.get_Item(i).y;
			GameData_EquipSuitGroup equipSuitGroupData = DataMisc.GetEquipSuitGroupData(x);
			if (equipSuitGroupData == null)
			{
				continue;
			}
			for (int j = 0; j < equipSuitGroupData.bulletMechId.Length; j++)
			{
				if (j >= GlobalConfig.SuitEffectStage.Count || y < GlobalConfig.SuitEffectStage.get_Item(j) || equipSuitGroupData.bulletMechId[j].IsNullOrEmpty())
				{
					continue;
				}
				string[] array = equipSuitGroupData.bulletMechId[j].Split('|');
				for (int k = 0; k < array.Length; k++)
				{
					if (!array[k].IsNullOrEmpty())
					{
						out_list.Add(array[k]);
					}
				}
			}
		}
	}

	public void Refresh(ProtoData_characterInfo in_info, long weaponId)
	{
		if (in_info != null)
		{
			for (int i = 0; i < _equips.Length; i++)
			{
				Singleton<EquipManager>.Get().UpdateOwnerRecord(_equips[i], 0);
			}
			for (int j = 0; j < _suits.Length; j++)
			{
				Singleton<EquipManager>.Get().UpdateOwnerRecord(_suits[j], 0);
			}
			_equips[0] = ((in_info.weapon > 0) ? in_info.weapon : weaponId);
			_equips[1] = in_info.core1;
			_suits[0] = in_info.suit1;
			_suits[1] = in_info.suit2;
			_suits[2] = in_info.suit3;
			_suits[3] = in_info.suit4;
			_suits[4] = in_info.suit5;
			_suits[5] = in_info.suit6;
			for (int k = 0; k < _equips.Length; k++)
			{
				Singleton<EquipManager>.Get().UpdateOwnerRecord(_equips[k], _ownerBuddy.ID);
			}
			for (int l = 0; l < _suits.Length; l++)
			{
				Singleton<EquipManager>.Get().UpdateOwnerRecord(_suits[l], _ownerBuddy.ID);
			}
		}
	}

	public CharacterAttribute GetAttributes()
	{
		CharacterAttribute characterAttribute = new CharacterAttribute();
		characterAttribute.Reset();
		characterAttribute.Sum(GetWeaponAttributes());
		characterAttribute.Sum(GetCoreAttributes());
		characterAttribute.Sum(GetSuitsAttributes());
		return characterAttribute;
	}

	public CharacterAttribute GetWeaponAttributes()
	{
		return Singleton<EquipManager>.Get().GetWeaponAttribute(_equips[0]);
	}

	public CharacterAttribute GetCoreAttributes()
	{
		return Singleton<EquipManager>.Get().GetCoreAttribute(_equips[1]);
	}

	public GameData_EquipAwake GetCoreAwakeData()
	{
		return Singleton<EquipManager>.Get().GetCoreAwakeData(_equips[1]);
	}

	public GameData_Item GetCoreData()
	{
		ProtoData_Item protoData_Item = Singleton<PlayerManager>.Get().Master?.PackageSubSystem?.GetItem(_equips[1]);
		if (protoData_Item == null)
		{
			protoData_Item = Singleton<EquipManager>.Get().GetVirtualEquip(_equips[1]);
		}
		return protoData_Item?.Csv;
	}

	public CharacterAttribute GetSuitsAttributes()
	{
		CharacterAttribute characterAttribute = new CharacterAttribute();
		characterAttribute.Reset();
		for (int i = 0; i < _suits.Length; i++)
		{
			ProtoData_Item protoData_Item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(_suits[i]);
			if (protoData_Item == null)
			{
				protoData_Item = Singleton<EquipManager>.Get().GetVirtualEquip(_suits[i]);
			}
			List<VecInt2> suitAllAttribute = Singleton<EquipManager>.Get().GetSuitAllAttribute(protoData_Item);
			for (int j = 0; j < suitAllAttribute.Count; j++)
			{
				characterAttribute.Sum(suitAllAttribute.get_Item(j).x, suitAllAttribute.get_Item(j).y);
			}
		}
		List<VecInt2> suitGroupState = GetSuitGroupState();
		for (int k = 0; k < suitGroupState.Count; k++)
		{
			characterAttribute.Sum(Singleton<EquipManager>.Get().GetSuitGroupEffect(suitGroupState.get_Item(k).x, suitGroupState.get_Item(k).y));
		}
		return characterAttribute;
	}

	public List<VecInt2> GetSuitGroupState()
	{
		List<VecInt2> list = new List<VecInt2>();
		for (int i = 0; i < _suits.Length; i++)
		{
			bool flag = false;
			ProtoData_Item protoData_Item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(_suits[i]);
			if (protoData_Item == null)
			{
				protoData_Item = Singleton<EquipManager>.Get().GetVirtualEquip(_suits[i]);
			}
			if (protoData_Item == null)
			{
				continue;
			}
			GameData_EquipSuit equipSuit = DataMisc.GetEquipSuit(protoData_Item.cItemId);
			if (equipSuit == null)
			{
				continue;
			}
			for (int j = 0; j < list.Count; j++)
			{
				if (list.get_Item(j).x == equipSuit.groupId)
				{
					flag = true;
					VecInt2 value = list.get_Item(j);
					value.y++;
					list.set_Item(j, value);
					break;
				}
			}
			if (!flag)
			{
				list.Add(new VecInt2(equipSuit.groupId, 1));
			}
		}
		return list;
	}

	public List<ProtoData_Item> GetActiveEffectSuits()
	{
		List<ProtoData_Item> list = new List<ProtoData_Item>();
		List<ProtoData_Item> list2 = new List<ProtoData_Item>();
		for (int i = 0; i < _suits.Length; i++)
		{
			ProtoData_Item protoData_Item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(_suits[i]);
			if (protoData_Item == null)
			{
				protoData_Item = Singleton<EquipManager>.Get().GetVirtualEquip(_suits[i]);
			}
			if (protoData_Item == null)
			{
				continue;
			}
			GameData_EquipSuit equipSuit = DataMisc.GetEquipSuit(protoData_Item.cItemId);
			if (equipSuit == null)
			{
				continue;
			}
			bool flag = false;
			for (int j = 0; j < list2.Count; j++)
			{
				if (DataMisc.GetEquipSuit(list2.get_Item(j).cItemId).groupId == equipSuit.groupId)
				{
					if (list2.get_Item(j).itemId != protoData_Item.itemId)
					{
						list.Add(protoData_Item);
						list.Add(list2.get_Item(j));
					}
					else
					{
						list.Add(protoData_Item);
					}
					list2.RemoveAt(j);
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list2.Add(protoData_Item);
			}
		}
		return list;
	}

	public List<CompSuitGroupData> GetActiveEffectSuitGroup()
	{
		List<CompSuitGroupData> list = new List<CompSuitGroupData>();
		List<ProtoData_Item> activeEffectSuits = GetActiveEffectSuits();
		for (int i = 0; i < activeEffectSuits.Count; i++)
		{
			ProtoData_Item proto = activeEffectSuits.get_Item(i);
			CompSuitData compData = new CompSuitData(proto);
			int suitGroupActiveCount = GLMisc.GetSuitGroupActiveCount(compData);
			CompSuitGroupData item = new CompSuitGroupData(compData.Group, suitGroupActiveCount, 0);
			if (!list.Contains(item))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public bool IsEquiped(long in_equipId)
	{
		if (_equips.ArrayContains(in_equipId) || _suits.ArrayContains(in_equipId))
		{
			return true;
		}
		return false;
	}

	public bool CanEquip(int type, int seat)
	{
		bool result = false;
		if (type == 101 || type == 102)
		{
			if (_equips[type] == 0L)
			{
				result = true;
			}
		}
		else if (_suits[seat] == 0L)
		{
			result = true;
		}
		return result;
	}

	public void UpdateData_Wear(List<long> in_list)
	{
		for (int i = 0; i < in_list.Count; i++)
		{
			UpdateData_Wear(in_list.get_Item(i));
		}
	}

	public void UpdateData_Wear(long in_equipId)
	{
		if (_ownerBuddy == null || _ownerBuddy.OwnerPlayer == null)
		{
			return;
		}
		ProtoData_Item item = _ownerBuddy.OwnerPlayer.PackageSubSystem.GetItem(in_equipId);
		if (item == null)
		{
			return;
		}
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(item.cItemId);
		if (data == null)
		{
			return;
		}
		int maxGroupCount = GetMaxGroupCount();
		if (data.itemType == 101)
		{
			Singleton<EquipManager>.Get().UpdateOwnerRecord(_equips[0], 0);
			_equips[0] = item.itemId;
		}
		else if (data.itemType == 102)
		{
			Singleton<EquipManager>.Get().UpdateOwnerRecord(_equips[1], 0);
			_equips[1] = item.itemId;
		}
		else if (data.itemType == 103)
		{
			GameData_EquipSuit equipSuit = DataMisc.GetEquipSuit(item.cItemId);
			if (equipSuit == null)
			{
				return;
			}
			Singleton<EquipManager>.Get().UpdateOwnerRecord(_suits[equipSuit.seat - 1], 0);
			_suits[equipSuit.seat - 1] = item.itemId;
		}
		Singleton<EquipManager>.Get().UpdateOwnerRecord(in_equipId, _ownerBuddy.ID);
		Singleton<SignalManager>.Get().Find<Signal_Player__HintInstigateAll>()?.Invoke();
		int maxGroupCount2 = GetMaxGroupCount();
		if (maxGroupCount != maxGroupCount2)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_EquipUpgrade_GroupMaxCountChange>()?.Invoke(maxGroupCount2);
		}
	}

	public void UpdateData_Unwear(List<long> in_list)
	{
		for (int i = 0; i < in_list.Count; i++)
		{
			UpdateData_Unwear(in_list.get_Item(i));
		}
	}

	public void UpdateData_Unwear(long in_equipId)
	{
		int maxGroupCount = GetMaxGroupCount();
		Singleton<EquipManager>.Get().UpdateOwnerRecord(in_equipId, 0);
		if (this[EnumEquipSlot.Weapon] == in_equipId)
		{
			_equips[0] = 0L;
		}
		else if (this[EnumEquipSlot.Core] == in_equipId)
		{
			_equips[1] = 0L;
		}
		else
		{
			for (int i = 0; i < _suits.Length; i++)
			{
				if (_suits[i] == in_equipId)
				{
					_suits[i] = 0L;
					break;
				}
			}
		}
		int maxGroupCount2 = GetMaxGroupCount();
		if (maxGroupCount != maxGroupCount2)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_EquipUpgrade_GroupMaxCountChange>()?.Invoke(maxGroupCount2);
		}
	}

	private int GetMaxGroupCount()
	{
		List<VecInt2> suitGroupState = GetSuitGroupState();
		int num = 0;
		if (suitGroupState != null)
		{
			for (int i = 0; i < suitGroupState.Count; i++)
			{
				if (suitGroupState.get_Item(i).x > 0 && suitGroupState.get_Item(i).y > num)
				{
					num = suitGroupState.get_Item(i).y;
				}
			}
		}
		return num;
	}
}
