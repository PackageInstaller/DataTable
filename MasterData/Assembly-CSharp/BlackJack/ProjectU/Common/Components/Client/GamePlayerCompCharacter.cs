using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompCharacter : GamePlayerCompCharacterBase, IGamePlayerCompCharacter, IGamePlayerCompCharacterBase, IGamePlayerCharacterBase, IGamePlayerComp, IGamePlayerCharacter
{
	protected ICharacterDataContainer m_dc;

	protected IGamePlayerCompBag m_compBag;

	protected IGamePlayerCompUseItem m_compUseItem;

	public GamePlayerCompCharacter(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dc = m_dcBase as ICharacterDataContainer;
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		m_compBag = _0024fQB()._0024ypD<IGamePlayerCompBag>("Bag");
		m_compUseItem = _0024fQB()._0024ypD<IGamePlayerCompUseItem>("UserItem");
		return true;
	}

	public int _0024kud(int _1)
	{
		CharacterInfo characterInfo = _0024omD(_1);
		if (characterInfo == null)
		{
			return 0;
		}
		return ConfigDataLoader.Instance.GetConfigDataCharacterLevelInfo(characterInfo.Level)?.Exp ?? 0;
	}

	public bool _0024Kud(int _1)
	{
		CharacterInfo characterInfo = _0024omD(_1);
		if (characterInfo == null)
		{
			return false;
		}
		return _0024lud(_1) == characterInfo.Level;
	}

	public int _0024lud(int _1)
	{
		Dictionary<int, ConfigDataCharacterLevelInfo> allConfigDataCharacterLevelInfo = ConfigDataLoader.Instance.GetAllConfigDataCharacterLevelInfo();
		int num = int.MinValue;
		foreach (KeyValuePair<int, ConfigDataCharacterLevelInfo> item in allConfigDataCharacterLevelInfo)
		{
			if (item.Key > num)
			{
				num = item.Key;
			}
		}
		int num2 = m_compBasicBase._0024uiD();
		if (num2 < num)
		{
			return num2 + 1;
		}
		return num2;
	}

	public void _0024Lud(int _1, List<BagItem> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		_1 = BagItemHelper._0024MLB(_1);
		foreach (BagItem item in _1)
		{
			m_compUseItem._0024iDD(item.m_type, item.m_itemId, item.InstanceId, item.m_count, new List<int> { _1 }, _1: false, GameFunctionType.GameFunctionType_CharacterAddExpLevelUP, string.Empty);
		}
	}

	public bool _0024giB(int _1, CharacterEquipType _1, int _1, ref List<CommonPropertyInfo> _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	protected override void _0024mud(int _1, int _1)
	{
		base._0024mud(_1, _1);
		if (_0024fOB(_1, _1))
		{
			int startGradeId = _0024qmD(_1)._0024HMd().Config.StartGradeId;
			ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = ConfigDataLoader.Instance.GetConfigDataWeaponGradeInfo(startGradeId);
			BagItem[] array = new BagItem[1]
			{
				new BagItem(ItemType.ItemType_WeaponRecipe, configDataWeaponGradeInfo.NeedRecipeId, 1)
			};
			m_compBag._0024Ptd(array);
		}
	}

	public bool _0024Mud(int _1, int _1, int _1, IEnumerable<BagItem> _1, int _1, int _1)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		list.AddRange(_0024lpB(_1, (StarCrystalSlotType)_1, _1));
		foreach (BagItem item in _1)
		{
			for (int i = 0; i < item.m_count; i++)
			{
				list.AddRange(_0024lpB(_1, (StarCrystalSlotType)_1, item.m_itemId));
			}
		}
		List<int> list2 = m_compBagBase._0024jiD(_1, (StarCrystalSlotType)_1);
		int num = m_compBagBase._0024JiD((StarCrystalSlotType)_1);
		int num2 = 0;
		foreach (ItemInfo item2 in list)
		{
			if (list2.Contains(item2.ItemId))
			{
				m_compBagBase._0024LiD(_1, (StarCrystalSlotType)_1, item2.Count, GameFunctionType.GameFunctionType_StarCrystal);
			}
			else
			{
				m_compBagBase._0024MhD(item2.ItemType, item2.ItemId, item2.Count, GameFunctionType.GameFunctionType_StarCrystal);
				if (num == item2.ItemId)
				{
					_0024JOB(_1, (StarCrystalSlotType)_1, item2.Count);
				}
			}
			if (item2.ItemType == ItemType.ItemType_Material)
			{
				num2 += item2.Count;
			}
		}
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor == null)
		{
			DebugUtility._0024rdb("OnCharacterStarCrystalCondenseAck can not find char . charId：{0}", _1);
			return false;
		}
		int _2 = 0;
		staticActor._0024xmd(_1, 0, out _2);
		staticActor._0024wmd(_1, _1, out _2);
		staticActor._0024zmd(num2);
		return true;
	}

	public void _0024nud(int _1, int _1, int _1)
	{
		_0024LpB(_1, _1, _1);
	}

	public void _0024Nud(int _1, int _1, int _1, int _1, int _1, int _1, int _1)
	{
		List<int> list = m_compBagBase._0024jiD(_1, (StarCrystalSlotType)_1);
		int num = m_compBagBase._0024JiD((StarCrystalSlotType)_1);
		foreach (ItemInfo item in _0024lpB(_1, (StarCrystalSlotType)_1, _1))
		{
			if (list.Contains(item.ItemId))
			{
				m_compBagBase._0024LiD(_1, (StarCrystalSlotType)_1, item.Count, GameFunctionType.GameFunctionType_StarCrystal);
				continue;
			}
			m_compBagBase._0024MhD(item.ItemType, item.ItemId, item.Count, GameFunctionType.GameFunctionType_StarCrystal);
			if (num == item.ItemId)
			{
				_0024JOB(_1, (StarCrystalSlotType)_1, item.Count);
			}
		}
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor == null)
		{
			DebugUtility._0024rdb("OnCharacterStarCrystalCondenseAck can not find char . charId：{0}", _1);
			return;
		}
		int _2 = 0;
		staticActor._0024xmd(_1, _1, out _2);
		int num2 = _1;
		if (_1 != 0)
		{
			num2 = _1;
		}
		staticActor._0024wmd(_1, num2, out _2);
		staticActor._0024zmd(1);
	}

	public void _0024oud(int _1, int _1)
	{
		_0024qmD(_1)?._0024mld(_1);
		_0024eMD(_1, out var _2, out var _);
		if (_2 != 0)
		{
			m_compBag._0024MhD(ItemType.ItemType_Item, _2, 1, GameFunctionType.GameFunctionType_CharacterList);
		}
	}

	public void _0024Oud(int _1, int _1, int _1)
	{
		_0024OMD(_1, _1, _1);
	}

	public void _0024pud(int _1, int _1)
	{
		_0024HpB(_1, _1);
	}

	public IEnumerable<ConfigDataDivineWeaponEnhanceUnitLevelInfo> _0024Pud(int _1, DivineWeaponEnhanceGroupType _1, int _1, int _1)
	{
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor == null)
		{
			return Enumerable.Empty<ConfigDataDivineWeaponEnhanceUnitLevelInfo>();
		}
		CharacterDivineWeaponInfo characterDivineWeaponInfo = staticActor._0024yld();
		return _0024oOB(characterDivineWeaponInfo, _1, _1, _1);
	}

	public bool _0024qud(int _1, int _1, List<BagItem> _1, out int _1)
	{
		_1 = 0;
		if (!_0024NOB(_1, _1, out _1))
		{
			return false;
		}
		m_compBag._0024Ptd(_1);
		return true;
	}

	public bool _0024Qud(int _1, List<int> _1, List<BagItem> _1, out int _1)
	{
		_1 = 0;
		foreach (int item in _1)
		{
			if (!_0024NOB(_1, item, out _1))
			{
				return false;
			}
		}
		m_compBag._0024Ptd(_1);
		return true;
	}

	public void _0024rud(int _1, int _1, List<BagItem> _1)
	{
		m_compBag._0024Ptd(_1);
		_0024nOB(_1, _1);
	}

	public void _0024Rud(int _1)
	{
		IStaticActor staticActor = m_compSelfBuildSectBase._0024yde(_1);
		if (staticActor != null)
		{
			staticActor._0024bFC();
			m_charId2Actors.set_Item(_1, staticActor);
		}
	}

	public void _0024sud(int _1)
	{
		int num = 0;
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor != null)
		{
			num = staticActor._0024NIC();
		}
		int num2 = 0;
		ConfigDataSouShenCharacterCardInfo characterCardByCharId = ConfigDataSouShenCharacterCardInfo.GetCharacterCardByCharId(_1);
		if (characterCardByCharId != null)
		{
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(characterCardByCharId.ID);
			if (configDataSouShenCardInfo != null)
			{
				num2 = configDataSouShenCardInfo.InitCost;
			}
		}
		int num3 = 0;
		foreach (int item in staticActor._0024khC())
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(item);
			if (configDataSkillInfo != null)
			{
				num3 += configDataSkillInfo.SkillPointsCost;
			}
		}
		foreach (int item2 in staticActor._0024NhC())
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(item2);
			if (configDataPassiveSkillInfo != null)
			{
				num3 += configDataPassiveSkillInfo.SkillPointsCost;
			}
		}
		num2 += num3 * 100 / ConfigDataSouShenConstInfo.ConstValue.SkillPoint2Cost;
		staticActor = SouShenCharacterHelper._0024YjB(_1, num, num2);
		staticActor._0024bFC();
		m_charId2Actors.set_Item(_1, staticActor);
	}

	public void _0024Sud(IStaticActor _1)
	{
		m_charId2Actors.set_Item(_1._0024MIC(), _1);
	}

	public void _0024tud(int _1, bool _1, int _1, int _1, out int _1)
	{
		_0024FpB(_1, _1, _1, _1, out _1);
	}

	public bool _0024Tud(int _1, int _1)
	{
		ConfigDataCharacterKillEffectInfo configDataCharacterKillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterKillEffectInfo(_1);
		if (configDataCharacterKillEffectInfo == null)
		{
			DebugUtility._0024rdb("ConfigDataCharacterKillEffectInfo ID: {0} is null!", _1);
			return false;
		}
		if (configDataCharacterKillEffectInfo.KillEffectType == KillEffectType.KillEffectType_Privilege && !configDataCharacterKillEffectInfo.OwnerCharIdList.Contains(_1))
		{
			return false;
		}
		return true;
	}

	public bool _0024uud(int _1)
	{
		return _0024onD(_1) != null;
	}

	public int _0024Uud(int _1)
	{
		if (!m_killEffectId2CharIdSet.ContainsKey(_1))
		{
			return 0;
		}
		return m_killEffectId2CharIdSet.get_Item(_1).FirstOrDefault();
	}

	public HashSet<int> _0024vud(int _1)
	{
		if (!m_killEffectId2CharIdSet.ContainsKey(_1))
		{
			return null;
		}
		return m_killEffectId2CharIdSet.get_Item(_1);
	}

	public void _0024Vud(int _1, List<BagItem> _1)
	{
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor != null)
		{
			staticActor._0024mKd(-staticActor._0024LKd(), GameFunctionType.GameFunctionType_RecycleCharacterFootprint, _1.ToString());
			m_compBag._0024Ptd(_1);
		}
	}
}
