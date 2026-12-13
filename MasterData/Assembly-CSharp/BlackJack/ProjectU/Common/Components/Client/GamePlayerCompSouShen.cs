using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompSouShen : GamePlayerCompSouShenBase, IGamePlayerCompSouShen, IGamePlayerCompSouShenBase, IGamePlayerComp, IGamePlayerSouShenBase, IGamePlayerSouShen, ICustomizedProviderClientForBattle, ICustomizedProviderForBattle
{
	private ISouShenDataContainer _0024OEb;

	private IGamePlayerCompBag _0024pEb;

	private IGamePlayerCompBattle _0024PEb;

	public GamePlayerCompSouShen(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024OEb = _0024fQB()._0024HQd() as ISouShenDataContainer;
		_0024pEb = _0024fQB()._0024ypD<IGamePlayerCompBag>("Bag");
		_0024PEb = _0024fQB()._0024ypD<IGamePlayerCompBattle>("Battle");
		return true;
	}

	protected override void _0024cbD()
	{
		_0024njB();
	}

	private void _0024njB()
	{
		_0024PIc();
	}

	public void _0024CbD(SouShenAchieveType _1)
	{
		_0024Uic(_1);
	}

	public void _0024dbD(int _1)
	{
		_0024vic(_1);
	}

	public bool _0024QSd(BattleType _1, List<int> _1)
	{
		return true;
	}

	public bool _0024rSd(BattleType _1)
	{
		return false;
	}

	public void _0024RSd(BattleType _1, bool _1, ref bool _1, List<int> _1)
	{
	}

	public bool _0024sSd(BattleType _1, int _1)
	{
		return true;
	}

	public bool _0024DbD(int _1)
	{
		return _0024DIc(_1);
	}

	public bool _0024ebD(int _1)
	{
		int _2;
		return _0024eIc(_1, out _2);
	}

	public bool _0024EbD(int _1, SouShenExploreEventUnlockCondition _1)
	{
		return _0024EIc(_1, _1);
	}

	public bool _0024fbD(int _1, out DateTime _1)
	{
		return _0024OEb._0024diE(_1, out _1);
	}

	public void _0024FbD(int _1, List<BagItem> _1)
	{
		_0024pEb._0024Ptd(_1);
		_0024gIc(_1);
	}

	public bool _0024gbD(int _1, out SouShenExploreClientData _1)
	{
		return _0024OEb._0024ffD(_1, out _1);
	}

	private void _0024NjB(int _1, List<BagItem> _1)
	{
		_0024pEb._0024Ptd(_1);
		_0024gIc(_1);
	}

	public bool _0024GbD(int _1, int _1, int _1, out int _1)
	{
		_1 = 0;
		if (_1 > 0)
		{
			SouShenCardGroupInfo souShenCardGroupInfo = _0024OEb._0024nHE(_1);
			if (souShenCardGroupInfo == null || !souShenCardGroupInfo._0024iLb())
			{
				_1 = 13810;
				return false;
			}
		}
		if (_1 > 0 && SouShenCardGroupInfo._0024FLb(_1) == null)
		{
			_1 = 13810;
			return false;
		}
		if (_1 > 0 && SouShenCardGroupInfo._0024FLb(_1) == null)
		{
			_1 = 13810;
			return false;
		}
		BattleType battleType = BattleType.BattleType_SouShenMonsterRefiner;
		if (_1 <= 0)
		{
			battleType = BattleType.BattleType_SouShenBoss;
		}
		if (_1 > 0)
		{
			_0024OEb._0024YHE(_1);
		}
		_0024PEb._0024JJd(battleType, 0, 0, 0, 0, _1, _1);
		return true;
	}

	public IStaticActor _0024hbD(int _1)
	{
		ConfigDataSouShenCharacterCardInfo configDataSouShenCharacterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(_1);
		if (configDataSouShenCharacterCardInfo == null)
		{
			return null;
		}
		int num = 0;
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
		if (configDataSouShenCardInfo != null)
		{
			num = configDataSouShenCardInfo.InitCost;
		}
		return SouShenCharacterHelper._0024YjB(configDataSouShenCharacterCardInfo.CharacterId, 0, num);
	}

	public IStaticActor _0024HbD(int _1)
	{
		ConfigDataSouShenMonsterCardInfo configDataSouShenMonsterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(_1);
		if (configDataSouShenMonsterCardInfo == null)
		{
			return null;
		}
		return StaticActor.Builder._0024OoB(configDataSouShenMonsterCardInfo.CharacterId, configDataSouShenMonsterCardInfo.NPCLevel, StaticActorSourceFromType.SouShenMonsterCard);
	}

	public SouShenCharacterMonsterRefinerCard _0024ibD(int _1)
	{
		ConfigDataSouShenCharacterCardInfo characterCardByCharId = ConfigDataSouShenCharacterCardInfo.GetCharacterCardByCharId(_1);
		if (characterCardByCharId == null)
		{
			return null;
		}
		if (m_compCharacterBase._0024qmD(_1) == null)
		{
			return null;
		}
		return new SouShenCharacterMonsterRefinerCard(characterCardByCharId);
	}

	public SouShenCharacterCard _0024IbD(int _1)
	{
		ConfigDataSouShenCharacterCardInfo configDataSouShenCharacterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(_1);
		if (configDataSouShenCharacterCardInfo == null)
		{
			return null;
		}
		if (_0024UIc(_1))
		{
			return null;
		}
		if (m_compCharacterBase._0024qmD(configDataSouShenCharacterCardInfo.CharacterId) == null)
		{
			return null;
		}
		return new SouShenCharacterCard(configDataSouShenCharacterCardInfo);
	}

	public SouShenMonsterCard _0024jbD(int _1)
	{
		ConfigDataSouShenMonsterCardInfo configDataSouShenMonsterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(_1);
		if (configDataSouShenMonsterCardInfo == null)
		{
			return null;
		}
		if (_0024UIc(_1))
		{
			return null;
		}
		int num = _0024OEb._0024SHE(_1, SouShenCardType.SouShenCardType_Monster);
		if (num <= 0)
		{
			return null;
		}
		return new SouShenMonsterCard(configDataSouShenMonsterCardInfo, num);
	}

	public SouShenSpellCard _0024JbD(int _1)
	{
		ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(_1);
		if (configDataSouShenSpellCardInfo == null)
		{
			return null;
		}
		if (_0024UIc(_1))
		{
			return null;
		}
		int num = _0024OEb._0024SHE(_1, SouShenCardType.SouShenCardType_Spell);
		if (num <= 0)
		{
			return null;
		}
		return new SouShenSpellCard(configDataSouShenSpellCardInfo, num);
	}

	public int _0024kbD(int _1)
	{
		int num = _0024OEb._0024SHE(_1, SouShenCardType.SouShenCardType_Spell);
		if (num > 0)
		{
			return num;
		}
		num = _0024OEb._0024SHE(_1, SouShenCardType.SouShenCardType_Monster);
		if (num > 0)
		{
			return num;
		}
		ConfigDataSouShenCharacterCardInfo configDataSouShenCharacterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(_1);
		if (configDataSouShenCharacterCardInfo == null)
		{
			return num;
		}
		if (_0024UIc(_1))
		{
			return num;
		}
		if (m_compCharacterBase._0024qmD(configDataSouShenCharacterCardInfo.CharacterId) != null)
		{
			num = 1;
		}
		return num;
	}

	public bool _0024KbD(int _1, out SouShenCharacterMonsterRefinerCard _1, out List<SouShenCharacterCard> _1, out List<SouShenMonsterCard> _1, out List<SouShenSpellCard> _1)
	{
		_1 = null;
		_1 = new List<SouShenCharacterCard>();
		_1 = new List<SouShenMonsterCard>();
		_1 = new List<SouShenSpellCard>();
		SouShenCardGroupInfo souShenCardGroupInfo = _0024OEb._0024nHE(_1);
		if (souShenCardGroupInfo == null)
		{
			return false;
		}
		_1 = _0024NbD(_1);
		foreach (KeyValuePair<int, SouShenCardGroupCharacterInfo> characterCard in souShenCardGroupInfo.CharacterCards)
		{
			SouShenCharacterCard souShenCharacterCard = _0024lbD(_1, characterCard.Key);
			if (souShenCharacterCard != null)
			{
				_1.Add(souShenCharacterCard);
			}
		}
		foreach (int key in souShenCardGroupInfo.MonsterCardIds.Keys)
		{
			SouShenMonsterCard souShenMonsterCard = _0024obD(_1, key);
			if (souShenMonsterCard != null)
			{
				_1.Add(souShenMonsterCard);
			}
		}
		foreach (int key2 in souShenCardGroupInfo.SpellCardIds.Keys)
		{
			SouShenSpellCard souShenSpellCard = _0024ObD(_1, key2);
			if (souShenSpellCard != null)
			{
				_1.Add(souShenSpellCard);
			}
		}
		return true;
	}

	public SouShenCharacterCard _0024lbD(int _1, int _1)
	{
		SouShenCardGroupInfo souShenCardGroupInfo = _0024OEb._0024nHE(_1);
		if (souShenCardGroupInfo == null)
		{
			return null;
		}
		SouShenCharacterCard souShenCharacterCard = _0024IbD(_1);
		if (souShenCharacterCard == null)
		{
			return null;
		}
		SouShenCardGroupCharacterInfo souShenCardGroupCharacterInfo = souShenCardGroupInfo._0024kLb(_1);
		if (souShenCardGroupCharacterInfo == null)
		{
			return null;
		}
		IStaticActor staticActor = m_compCharacterBase._0024qmD(souShenCharacterCard._0024PcD());
		if (staticActor == null)
		{
			return null;
		}
		souShenCharacterCard._0024VjB(souShenCardGroupCharacterInfo, staticActor);
		return souShenCharacterCard;
	}

	public IStaticActor _0024LbD(int _1, int _1)
	{
		SouShenCharacterCard souShenCharacterCard = _0024lbD(_1, _1);
		if (souShenCharacterCard == null)
		{
			return null;
		}
		IStaticActor staticActor = m_compCharacterBase._0024qmD(souShenCharacterCard._0024PcD());
		return SouShenCharacterHelper._0024YjB(souShenCharacterCard._0024PcD(), staticActor._0024NIC(), souShenCharacterCard._0024QcD(), souShenCharacterCard.ActiveSkillIds, souShenCharacterCard.PassiveSkillIds);
	}

	public IStaticActor _0024mbD(int _1)
	{
		ConfigDataSouShenCharacterCardInfo configDataSouShenCharacterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(_1);
		if (configDataSouShenCharacterCardInfo == null)
		{
			return null;
		}
		int num = 0;
		IStaticActor staticActor = m_compCharacterBase._0024qmD(configDataSouShenCharacterCardInfo.CharacterId);
		if (staticActor != null)
		{
			num = staticActor._0024NIC();
		}
		int num2 = 0;
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
		if (configDataSouShenCardInfo != null)
		{
			num2 = configDataSouShenCardInfo.InitCost;
		}
		return SouShenCharacterHelper._0024YjB(configDataSouShenCharacterCardInfo.CharacterId, num, num2);
	}

	public IStaticActor _0024MbD(int _1)
	{
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(_1);
		if (configDataSouShenMonsterRefinerInfo == null)
		{
			return null;
		}
		return StaticActor.Builder._0024OoB(configDataSouShenMonsterRefinerInfo.NPCCharId, configDataSouShenMonsterRefinerInfo.NPCLevel, StaticActorSourceFromType.SouShenMonsterRefiner);
	}

	public IStaticActor _0024nbD(int _1)
	{
		SouShenMonsterCard souShenMonsterCard = _0024jbD(_1);
		if (souShenMonsterCard == null)
		{
			return null;
		}
		return StaticActor.Builder._0024OoB(souShenMonsterCard._0024PcD(), souShenMonsterCard.MonsterCardConf.NPCLevel, StaticActorSourceFromType.SouShenMonsterCard);
	}

	public SouShenCharacterMonsterRefinerCard _0024NbD(int _1)
	{
		SouShenCardGroupInfo souShenCardGroupInfo = _0024OEb._0024nHE(_1);
		if (souShenCardGroupInfo == null)
		{
			return null;
		}
		int num = souShenCardGroupInfo._0024QLb();
		if (num <= 0)
		{
			return null;
		}
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(num);
		if (configDataSouShenMonsterRefinerInfo == null)
		{
			_0024HQB("[SouShen] SouShenCardGroupGetDetailInfo MonsterRefinerId:{1} get conf is null", num);
			return null;
		}
		return _0024ibD(configDataSouShenMonsterRefinerInfo.CharacterId);
	}

	public SouShenMonsterCard _0024obD(int _1, int _1)
	{
		SouShenCardGroupInfo souShenCardGroupInfo = _0024OEb._0024nHE(_1);
		if (souShenCardGroupInfo == null)
		{
			return null;
		}
		ConfigDataSouShenMonsterCardInfo configDataSouShenMonsterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(_1);
		if (configDataSouShenMonsterCardInfo == null)
		{
			return null;
		}
		int num = souShenCardGroupInfo._0024jLb(_1);
		if (num <= 0)
		{
			return null;
		}
		return new SouShenMonsterCard(configDataSouShenMonsterCardInfo, num);
	}

	public SouShenSpellCard _0024ObD(int _1, int _1)
	{
		SouShenCardGroupInfo souShenCardGroupInfo = _0024OEb._0024nHE(_1);
		if (souShenCardGroupInfo == null)
		{
			return null;
		}
		ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(_1);
		if (configDataSouShenSpellCardInfo == null)
		{
			return null;
		}
		int num = souShenCardGroupInfo._0024JLb(_1);
		if (num <= 0)
		{
			return null;
		}
		return new SouShenSpellCard(configDataSouShenSpellCardInfo, num);
	}

	public IEnumerable<SouShenCharacterMonsterRefinerCard> _0024pbD()
	{
		foreach (IStaticActor item in m_compCharacterBase._0024QmD())
		{
			int characterId = item.GetCharacterId();
			SouShenCharacterMonsterRefinerCard souShenCharacterMonsterRefinerCard = _0024ibD(characterId);
			if (souShenCharacterMonsterRefinerCard != null)
			{
				yield return souShenCharacterMonsterRefinerCard;
			}
		}
	}

	public IEnumerable<int> _0024PbD()
	{
		return ConfigDataSouShenMonsterRefinerInfo.GetCharRefinerAll();
	}

	public IEnumerable<SouShenCharacterCard> _0024qbD()
	{
		foreach (IStaticActor item in m_compCharacterBase._0024QmD())
		{
			ConfigDataSouShenCharacterCardInfo characterCardByCharId = ConfigDataSouShenCharacterCardInfo.GetCharacterCardByCharId(item.GetCharacterId());
			if (characterCardByCharId != null)
			{
				SouShenCharacterCard souShenCharacterCard = _0024IbD(characterCardByCharId.ID);
				if (!_0024UIc(characterCardByCharId.ID))
				{
					yield return souShenCharacterCard;
				}
			}
		}
	}

	public IEnumerable<int> _0024QbD()
	{
		foreach (KeyValuePair<int, ConfigDataSouShenCharacterCardInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSouShenCharacterCardInfo())
		{
			ConfigDataSouShenCharacterCardInfo value = item.Value;
			if (!_0024UIc(value.ID))
			{
				yield return item.Key;
			}
		}
	}

	public IEnumerable<SouShenMonsterCard> _0024rbD()
	{
		SouShenGuildHallInfo souShenGuildHallInfo = _0024OEb._0024lHE();
		if (souShenGuildHallInfo == null)
		{
			yield break;
		}
		foreach (KeyValuePair<int, int> monsterCardId in souShenGuildHallInfo.MonsterCardIds)
		{
			int key = monsterCardId.Key;
			int value = monsterCardId.Value;
			if (value > 0)
			{
				ConfigDataSouShenMonsterCardInfo configDataSouShenMonsterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(key);
				if (configDataSouShenMonsterCardInfo != null)
				{
					yield return new SouShenMonsterCard(configDataSouShenMonsterCardInfo, value);
				}
			}
		}
	}

	public IEnumerable<int> _0024RbD()
	{
		foreach (KeyValuePair<int, ConfigDataSouShenMonsterCardInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSouShenMonsterCardInfo())
		{
			ConfigDataSouShenMonsterCardInfo value = item.Value;
			if (!_0024UIc(value.ID))
			{
				yield return item.Key;
			}
		}
	}

	public IEnumerable<SouShenSpellCard> _0024sbD()
	{
		SouShenGuildHallInfo souShenGuildHallInfo = _0024OEb._0024lHE();
		if (souShenGuildHallInfo == null)
		{
			yield break;
		}
		foreach (KeyValuePair<int, int> spellCardId in souShenGuildHallInfo.SpellCardIds)
		{
			int key = spellCardId.Key;
			int value = spellCardId.Value;
			if (value > 0)
			{
				ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(key);
				if (configDataSouShenSpellCardInfo != null)
				{
					yield return new SouShenSpellCard(configDataSouShenSpellCardInfo, value);
				}
			}
		}
	}

	public IEnumerable<int> _0024SbD()
	{
		foreach (KeyValuePair<int, ConfigDataSouShenSpellCardInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSouShenSpellCardInfo())
		{
			ConfigDataSouShenSpellCardInfo value = item.Value;
			if (!_0024UIc(value.ID))
			{
				yield return item.Key;
			}
		}
	}

	public void _0024tbD(SouShenCardGroupInfo _1)
	{
		if (_1 != null)
		{
			_0024OEb._0024EfD(_1);
		}
	}

	public void _0024TbD(int _1, int _1, List<int> _1, List<int> _1)
	{
		_0024hIc(_1, _1, _1, _1);
	}

	public void _0024ubD(bool _1, int _1, int _1, bool _1)
	{
		_0024jIc(_1, _1, _1, _1);
	}

	public void _0024UbD(int _1, string _1)
	{
		_0024JIc(_1, _1);
	}

	public void _0024vbD(int _1, List<int> _1)
	{
		_0024VbD(_1);
		_0024OEb._0024oHE(_1);
	}

	protected override void _0024VbD(int _1)
	{
		_0024OEb._0024PHE(_1);
	}

	public void _0024wbD(List<int> _1)
	{
		if (_1.Count != 0)
		{
			_0024OEb._0024oHE(_1);
		}
	}

	public void _0024WbD(int _1, int _1, int _1, bool _1, bool _1)
	{
		_0024lIc(_1, _1, _1, _1, _1);
	}

	public void _0024xbD(int _1)
	{
		_0024LIc(_1);
	}

	public void _0024XbD(int _1, List<int> _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(ConfigDataSouShenConstInfo.ConstValue.YaoChenItemId);
		m_compBagBase._0024MhD(configDataItemInfo.ItemType, configDataItemInfo.ID, _1, GameFunctionType.GameFunctionType_SouShen, "");
		_0024mIc(_1);
	}

	public void _0024ybD(List<int> _1, List<BagItem> _1)
	{
		int _2 = 0;
		_0024MIc(_1, out _2);
		if (_1 != null && _1.Count > 0)
		{
			string text = $"decompose:{_2}";
			_0024pEb._0024Ptd(_1, GameFunctionType.GameFunctionType_SouShen, text);
		}
	}

	public void _0024YbD(int _1, SouShenCardGroupExportInfo _1)
	{
		_0024nIc(_1, _1);
	}

	public void _0024zbD(List<int> _1, DateTime _1)
	{
		_0024gQB("[SouShen] OnSouShenGuildHallMonsterRefinesRefresh onlines:{0} lastRefresh:{1}", _1.Count, _1);
		_0024OEb._0024VHE(_1);
		_0024OEb._0024vHE(_1);
	}

	public IEnumerable<SouShenMissionNPCInfo> _0024ZbD()
	{
		SouShenGuildHallInfo souShenGuildHallInfo = _0024OEb._0024lHE();
		if (souShenGuildHallInfo == null)
		{
			yield break;
		}
		foreach (KeyValuePair<int, SouShenMissionNPCInfo> missionNPC in souShenGuildHallInfo.MissionNPCs)
		{
			yield return missionNPC.Value;
		}
		foreach (KeyValuePair<int, SouShenMissionNPCInfo> unlockGuildHallMissionNPC in m_unlockGuildHallMissionNPCs)
		{
			yield return unlockGuildHallMissionNPC.Value;
		}
	}

	public void _0024aBD(int _1)
	{
		_0024OEb._0024xHE(_1);
	}

	public IEnumerable<SouShenBossChallengeInfo> _0024ABD()
	{
		SouShenGuildHallInfo souShenGuildHallInfo = _0024OEb._0024lHE();
		if (souShenGuildHallInfo == null)
		{
			yield break;
		}
		foreach (KeyValuePair<int, SouShenBossChallengeInfo> bossChallenge in souShenGuildHallInfo.BossChallenges)
		{
			SouShenBossChallengeInfo value = bossChallenge.Value;
			value.CanDisplay = _0024uIc(value.DisplayConds);
			yield return value;
		}
		foreach (KeyValuePair<int, SouShenBossChallengeInfo> unlockBossChange in m_unlockBossChanges)
		{
			SouShenBossChallengeInfo value2 = unlockBossChange.Value;
			value2.CanDisplay = _0024uIc(value2.DisplayConds);
			yield return value2;
		}
	}

	public IEnumerable<SouShenCardGroupInfo> _0024bBD()
	{
		foreach (SouShenCardGroupInfo item in _0024AEe())
		{
			if (item._0024iLb())
			{
				yield return item;
			}
		}
	}

	public void _0024BBD(int _1)
	{
		_0024OEb._0024YHE(_1);
	}

	public int _0024cBD()
	{
		return _0024Zic();
	}

	public void _0024CBD(bool _1, int _1, int _1, int _1)
	{
		m_compBattleBase._0024KJd(_1);
		_0024xic(_1, _1, _1);
	}

	public void _0024dBD(BattleRecord _1, SouShenBattleResultInfo _1)
	{
		if (_1.IsWin)
		{
			if (_1.FromGuildHall)
			{
				if (_1.Rewards.Count > 0)
				{
					_0024pEb._0024Ptd(_1.Rewards);
				}
				_0024aIc(_1);
			}
			else
			{
				_0024NjB(_1.Param1, _1.Rewards);
			}
			BattleResultStatInfo battleResultStatInfo = _0024PEb._0024OTd();
			_0024AIc(battleResultStatInfo, _1, _1.GainAchievementIds);
		}
		m_compBattleBase._0024pJd();
	}

	public void _0024DBD(List<BagItem> _1)
	{
		if (_1 != null && _1.Count > 0)
		{
			_0024pEb._0024Ptd(_1, GameFunctionType.GameFunctionType_SouShenPVPFast);
		}
		_0024OIc();
	}

	public void _0024eBD(SouShenPVPBattleReportInfo _1)
	{
		if (_1 != null)
		{
			_0024qIc(_1);
			if (_1._0024emb(m_compBasicCtxBase._0024ojD()))
			{
				_0024pIc();
			}
		}
	}

	public IEnumerable<SouShenPVPBattleReportInfo> _0024EBD()
	{
		SouShenGuildHallInfo souShenGuildHallInfo = _0024OEb._0024lHE();
		if (souShenGuildHallInfo == null || souShenGuildHallInfo.PVPInfo == null)
		{
			yield break;
		}
		foreach (SouShenPVPBattleReportInfo battleReport in souShenGuildHallInfo.PVPInfo.BattleReports)
		{
			yield return battleReport;
		}
	}

	public void _0024fBD(SouShenCardPoolInfo _1, int _1, List<int> _1, List<int> _1, int _1)
	{
		_0024OEb._0024FfD(_1);
		ConfigDataSouShenSelectCardPoolInfo configDataSouShenSelectCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSelectCardPoolInfo(_1.Id);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataSouShenSelectCardPoolInfo.Ticket);
		int num = configDataSouShenSelectCardPoolInfo.TicketNum * _1;
		_0024pEb._0024MhD(configDataItemInfo.ItemType, configDataItemInfo.ID, num, GameFunctionType.GameFunctionType_SouShenSelectCard);
		foreach (int item2 in _1)
		{
			_1.Remove(item2);
		}
		foreach (int item3 in _1)
		{
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(item3);
			_0024OEb._0024tHE(item3, configDataSouShenCardInfo.CardType, 1);
			_0024cIc(item3, 1, 4);
		}
		if (_1 > 0)
		{
			ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(ConfigDataSouShenConstInfo.ConstValue.DecomposeItemId);
			BagItem item = new BagItem(configDataItemInfo2.ItemType, configDataItemInfo2.ID, _1);
			_0024pEb._0024Ptd(new List<BagItem> { item }, GameFunctionType.GameFunctionType_SouShenSelectCard);
		}
	}

	public void _0024FBD(int _1)
	{
		_0024VIc(_1);
	}

	public void _0024gBD(int _1)
	{
		_0024OEb._0024jiE(_1);
	}

	public IEnumerable<ConfigDataSouShenSelectCardPoolInfo> _0024GBD()
	{
		List<ConfigDataSouShenSelectCardPoolInfo> list = new List<ConfigDataSouShenSelectCardPoolInfo>();
		list.AddRange(ConfigDataSouShenSelectCardPoolInfo.s_normalCardPools);
		foreach (KeyValuePair<int, ConfigDataSouShenSelectCardPoolInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSouShenSelectCardPoolInfo())
		{
			ConfigDataSouShenSelectCardPoolInfo value = item.Value;
			if (value.PoolType == SouShenSelectCardPoolType.SouShenSelectCardPoolType_Activity && _0024ZIc(value.ID))
			{
				list.Add(value);
			}
		}
		return list;
	}

	public bool _0024hBD()
	{
		return _0024wIc() >= ConfigDataSouShenConstInfo.ConstValue.ActiveTaskMax;
	}

	public int _0024HBD()
	{
		return _0024wIc();
	}

	public int _0024iBD()
	{
		return _0024OEb._0024HiE().ActiveNumWhenGetReward;
	}
}
