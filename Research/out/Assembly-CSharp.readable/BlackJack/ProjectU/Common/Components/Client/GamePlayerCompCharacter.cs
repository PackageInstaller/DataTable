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

	public GamePlayerCompCharacter(IGamePlayerCompOwner p1)
		: base(p1)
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

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		m_compBag = _0024NrB()._0024aQD<IGamePlayerCompBag>("Bag");
		m_compUseItem = _0024NrB()._0024aQD<IGamePlayerCompUseItem>("UserItem");
		return true;
	}

	public int _0024mvd(int p1)
	{
		CharacterInfo characterInfo = _0024qnD(p1);
		if (characterInfo == null)
		{
			return 0;
		}
		return ConfigDataLoader.Instance.GetConfigDataCharacterLevelInfo(characterInfo.Level)?.Exp ?? 0;
	}

	public bool _0024Mvd(int p1)
	{
		CharacterInfo characterInfo = _0024qnD(p1);
		if (characterInfo == null)
		{
			return false;
		}
		return _0024nvd(p1) == characterInfo.Level;
	}

	public int _0024nvd(int p1)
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
		int num2 = m_compBasicBase._0024wjD();
		if (num2 < num)
		{
			return num2 + 1;
		}
		return num2;
	}

	public void _0024Nvd(int p1, List<BagItem> p2)
	{
		if (p2 == null || p2.Count == 0)
		{
			return;
		}
		p2 = BagItemHelper._0024vmB(p2);
		foreach (BagItem item in p2)
		{
			m_compUseItem._0024kED(item.m_type, item.m_itemId, item.InstanceId, item.m_count, new List<int> { p1 }, p6: false, GameFunctionType.GameFunctionType_CharacterAddExpLevelUP, string.Empty);
		}
	}

	public bool _0024OIB(int p1, CharacterEquipType p2, int p3, ref List<CommonPropertyInfo> p4, out int p5)
	{
		p5 = 0;
		return true;
	}

	protected override void _0024ovd(int p1, int p2)
	{
		base._0024ovd(p1, p2);
		if (_0024NpB(p1, p2))
		{
			int startGradeId = _0024snD(p1)._0024JNd().Config.StartGradeId;
			ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = ConfigDataLoader.Instance.GetConfigDataWeaponGradeInfo(startGradeId);
			BagItem[] p3 = new BagItem[1]
			{
				new BagItem(ItemType.ItemType_WeaponRecipe, configDataWeaponGradeInfo.NeedRecipeId, 1)
			};
			m_compBag._0024Rud(p3);
		}
	}

	public bool _0024Ovd(int p1, int p2, int p3, IEnumerable<BagItem> p4, int p5, int p6)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		list.AddRange(_0024TPB(p1, (StarCrystalSlotType)p5, p3));
		foreach (BagItem item in p4)
		{
			for (int i = 0; i < item.m_count; i++)
			{
				list.AddRange(_0024TPB(p1, (StarCrystalSlotType)p5, item.m_itemId));
			}
		}
		List<int> list2 = m_compBagBase._0024ljD(p1, (StarCrystalSlotType)p5);
		int num = m_compBagBase._0024LjD((StarCrystalSlotType)p5);
		int num2 = 0;
		foreach (ItemInfo item2 in list)
		{
			if (list2.Contains(item2.ItemId))
			{
				m_compBagBase._0024NjD(p1, (StarCrystalSlotType)p5, item2.Count, GameFunctionType.GameFunctionType_StarCrystal);
			}
			else
			{
				m_compBagBase._0024OiD(item2.ItemType, item2.ItemId, item2.Count, GameFunctionType.GameFunctionType_StarCrystal);
				if (num == item2.ItemId)
				{
					_0024spB(p1, (StarCrystalSlotType)p5, item2.Count);
				}
			}
			if (item2.ItemType == ItemType.ItemType_Material)
			{
				num2 += item2.Count;
			}
		}
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor == null)
		{
			DebugUtility._0024WDb("OnCharacterStarCrystalCondenseAck can not find char . charId：{0}", p1);
			return false;
		}
		int p7 = 0;
		staticActor._0024znd(p5, 0, out p7);
		staticActor._0024ynd(p2, p6, out p7);
		staticActor._0024bNd(num2);
		return true;
	}

	public void _0024pvd(int p1, int p2, int p3)
	{
		_0024uPB(p1, p2, p3);
	}

	public void _0024Pvd(int p1, int p2, int p3, int p4, int p5, int p6, int p7)
	{
		List<int> list = m_compBagBase._0024ljD(p1, (StarCrystalSlotType)p3);
		int num = m_compBagBase._0024LjD((StarCrystalSlotType)p3);
		foreach (ItemInfo item in _0024TPB(p1, (StarCrystalSlotType)p3, p4))
		{
			if (list.Contains(item.ItemId))
			{
				m_compBagBase._0024NjD(p1, (StarCrystalSlotType)p3, item.Count, GameFunctionType.GameFunctionType_StarCrystal);
				continue;
			}
			m_compBagBase._0024OiD(item.ItemType, item.ItemId, item.Count, GameFunctionType.GameFunctionType_StarCrystal);
			if (num == item.ItemId)
			{
				_0024spB(p1, (StarCrystalSlotType)p3, item.Count);
			}
		}
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor == null)
		{
			DebugUtility._0024WDb("OnCharacterStarCrystalCondenseAck can not find char . charId：{0}", p1);
			return;
		}
		int p8 = 0;
		staticActor._0024znd(p3, p7, out p8);
		int p9 = p5;
		if (p6 != 0)
		{
			p9 = p6;
		}
		staticActor._0024ynd(p2, p9, out p8);
		staticActor._0024bNd(1);
	}

	public void _0024qvd(int p1, int p2)
	{
		_0024snD(p1)?._0024omd(p2);
		_0024gND(p2, out var p3, out var _);
		if (p3 != 0)
		{
			m_compBag._0024OiD(ItemType.ItemType_Item, p3, 1, GameFunctionType.GameFunctionType_CharacterList);
		}
	}

	public void _0024Qvd(int p1, int p2, int p3)
	{
		_0024QND(p1, p2, p3);
	}

	public void _0024rvd(int p1, int p2)
	{
		_0024qPB(p1, p2);
	}

	public IEnumerable<ConfigDataDivineWeaponEnhanceUnitLevelInfo> _0024Rvd(int p1, DivineWeaponEnhanceGroupType p2, int p3, int p4)
	{
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor == null)
		{
			return Enumerable.Empty<ConfigDataDivineWeaponEnhanceUnitLevelInfo>();
		}
		CharacterDivineWeaponInfo p5 = staticActor._0024aMd();
		return _0024WpB(p5, p2, p3, p4);
	}

	public bool _0024svd(int p1, int p2, List<BagItem> p3, out int p4)
	{
		p4 = 0;
		if (!_0024wpB(p1, p2, out p4))
		{
			return false;
		}
		m_compBag._0024Rud(p3);
		return true;
	}

	public bool _0024Svd(int p1, List<int> p2, List<BagItem> p3, out int p4)
	{
		p4 = 0;
		foreach (int item in p2)
		{
			if (!_0024wpB(p1, item, out p4))
			{
				return false;
			}
		}
		m_compBag._0024Rud(p3);
		return true;
	}

	public void _0024tvd(int p1, int p2, List<BagItem> p3)
	{
		m_compBag._0024Rud(p3);
		_0024VpB(p1, p2);
	}

	public void _0024Tvd(int p1)
	{
		IStaticActor staticActor = m_compSelfBuildSectBase._0024GEe(p1);
		if (staticActor != null)
		{
			staticActor._0024WgC();
			m_charId2Actors.set_Item(p1, staticActor);
		}
	}

	public void _0024uvd(int p1)
	{
		int p2 = 0;
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor != null)
		{
			p2 = staticActor._0024JJC();
		}
		int num = 0;
		ConfigDataSouShenCharacterCardInfo characterCardByCharId = ConfigDataSouShenCharacterCardInfo.GetCharacterCardByCharId(p1);
		if (characterCardByCharId != null)
		{
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(characterCardByCharId.ID);
			if (configDataSouShenCardInfo != null)
			{
				num = configDataSouShenCardInfo.InitCost;
			}
		}
		int num2 = 0;
		foreach (int item in staticActor._0024giC())
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(item);
			if (configDataSkillInfo != null)
			{
				num2 += configDataSkillInfo.SkillPointsCost;
			}
		}
		foreach (int item2 in staticActor._0024JiC())
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(item2);
			if (configDataPassiveSkillInfo != null)
			{
				num2 += configDataPassiveSkillInfo.SkillPointsCost;
			}
		}
		num += num2 * 100 / ConfigDataSouShenConstInfo.ConstValue.SkillPoint2Cost;
		staticActor = SouShenCharacterHelper._0024hkB(p1, p2, num);
		staticActor._0024WgC();
		m_charId2Actors.set_Item(p1, staticActor);
	}

	public void _0024Uvd(IStaticActor p1)
	{
		m_charId2Actors.set_Item(p1._0024IJC(), p1);
	}

	public void _0024vvd(int p1, bool p2, int p3, int p4, out int p5)
	{
		_0024oPB(p1, p2, p3, p4, out p5);
	}

	public bool _0024Vvd(int p1, int p2)
	{
		ConfigDataCharacterKillEffectInfo configDataCharacterKillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterKillEffectInfo(p2);
		if (configDataCharacterKillEffectInfo == null)
		{
			DebugUtility._0024WDb("ConfigDataCharacterKillEffectInfo ID: {0} is null!", p2);
			return false;
		}
		if (configDataCharacterKillEffectInfo.KillEffectType == KillEffectType.KillEffectType_Privilege && !configDataCharacterKillEffectInfo.OwnerCharIdList.Contains(p1))
		{
			return false;
		}
		return true;
	}

	public bool _0024wvd(int p1)
	{
		return _0024qoD(p1) != null;
	}

	public int _0024Wvd(int p1)
	{
		if (!m_killEffectId2CharIdSet.ContainsKey(p1))
		{
			return 0;
		}
		return m_killEffectId2CharIdSet.get_Item(p1).FirstOrDefault();
	}

	public HashSet<int> _0024xvd(int p1)
	{
		if (!m_killEffectId2CharIdSet.ContainsKey(p1))
		{
			return null;
		}
		return m_killEffectId2CharIdSet.get_Item(p1);
	}

	public void _0024Xvd(int p1, List<BagItem> p2)
	{
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor != null)
		{
			staticActor._0024oLd(-staticActor._0024NLd(), GameFunctionType.GameFunctionType_RecycleCharacterFootprint, p1.ToString());
			m_compBag._0024Rud(p2);
		}
	}
}
