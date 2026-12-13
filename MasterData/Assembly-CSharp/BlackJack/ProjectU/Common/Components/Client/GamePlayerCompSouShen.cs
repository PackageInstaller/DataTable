using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompSouShen : GamePlayerCompSouShenBase, IGamePlayerCompSouShen, IGamePlayerCompSouShenBase, IGamePlayerComp, IGamePlayerSouShenBase, IGamePlayerSouShen, ICustomizedProviderClientForBattle, ICustomizedProviderForBattle
{
	private ISouShenDataContainer _0024sCb;

	private IGamePlayerCompBag _0024SCb;

	private IGamePlayerCompBattle _0024tCb;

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
		_0024sCb = _0024kPB()._0024Emd() as ISouShenDataContainer;
		_0024SCb = _0024kPB()._0024ikD<IGamePlayerCompBag>("Bag");
		_0024tCb = _0024kPB()._0024ikD<IGamePlayerCompBattle>("Battle");
		return true;
	}

	protected override void _0024swd()
	{
		_0024bIB();
	}

	private void _0024bIB()
	{
		_0024qgc();
	}

	public void _0024Swd(SouShenAchieveType _1)
	{
		_0024vFc(_1);
	}

	public void _0024twd(int _1)
	{
		_0024VFc(_1);
	}

	public bool _0024Mod(BattleType _1, List<int> _1)
	{
		return true;
	}

	public bool _0024nod(BattleType _1)
	{
		return false;
	}

	public void _0024Nod(BattleType _1, bool _1, ref bool _1, List<int> _1)
	{
	}

	public bool _0024ood(BattleType _1, int _1)
	{
		return true;
	}

	public bool _0024Twd(int _1)
	{
		return _0024egc(_1);
	}

	public bool _0024uwd(int _1)
	{
		int _2;
		return _0024Egc(_1, out _2);
	}

	public bool _0024Uwd(int _1, SouShenExploreEventUnlockCondition _1)
	{
		return _0024fgc(_1, _1);
	}

	public bool _0024vwd(int _1, out DateTime _1)
	{
		return _0024sCb._0024UbE(_1, out _1);
	}

	public void _0024Vwd(int _1, List<BagItem> _1)
	{
		_0024SCb._0024LOd(_1);
		_0024Ggc(_1);
	}

	public bool _0024wwd(int _1, out SouShenExploreClientData _1)
	{
		return _0024sCb._0024HaD(_1, out _1);
	}

	private void _0024BIB(int _1, List<BagItem> _1)
	{
		_0024SCb._0024LOd(_1);
		_0024Ggc(_1);
	}

	public bool _0024Wwd(int _1, int _1, int _1, out int _1)
	{
		_1 = 0;
		if (_1 > 0)
		{
			SouShenCardGroupInfo souShenCardGroupInfo = _0024sCb._0024EbE(_1);
			if (souShenCardGroupInfo == null || !souShenCardGroupInfo._0024ELb())
			{
				_1 = 13810;
				return false;
			}
		}
		if (_1 > 0 && SouShenCardGroupInfo._0024cLb(_1) == null)
		{
			_1 = 13810;
			return false;
		}
		if (_1 > 0 && SouShenCardGroupInfo._0024cLb(_1) == null)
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
			_0024sCb._0024qbE(_1);
		}
		_0024tCb._0024Hfd(battleType, 0, 0, 0, 0, _1, _1);
		return true;
	}

	public IStaticActor _0024xwd(int _1)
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
		return SouShenCharacterHelper._0024MIB(configDataSouShenCharacterCardInfo.CharacterId, 0, num);
	}

	public IStaticActor _0024Xwd(int _1)
	{
		ConfigDataSouShenMonsterCardInfo configDataSouShenMonsterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(_1);
		if (configDataSouShenMonsterCardInfo == null)
		{
			return null;
		}
		return StaticActor.Builder._0024TnB(configDataSouShenMonsterCardInfo.CharacterId, configDataSouShenMonsterCardInfo.NPCLevel, StaticActorSourceFromType.SouShenMonsterCard);
	}

	public SouShenCharacterMonsterRefinerCard _0024ywd(int _1)
	{
		ConfigDataSouShenCharacterCardInfo characterCardByCharId = ConfigDataSouShenCharacterCardInfo.GetCharacterCardByCharId(_1);
		if (characterCardByCharId == null)
		{
			return null;
		}
		if (m_compCharacterBase._0024ahD(_1) == null)
		{
			return null;
		}
		return new SouShenCharacterMonsterRefinerCard(characterCardByCharId);
	}

	public SouShenCharacterCard _0024Ywd(int _1)
	{
		ConfigDataSouShenCharacterCardInfo configDataSouShenCharacterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(_1);
		if (configDataSouShenCharacterCardInfo == null)
		{
			return null;
		}
		if (_0024vgc(_1))
		{
			return null;
		}
		if (m_compCharacterBase._0024ahD(configDataSouShenCharacterCardInfo.CharacterId) == null)
		{
			return null;
		}
		return new SouShenCharacterCard(configDataSouShenCharacterCardInfo);
	}

	public SouShenMonsterCard _0024zwd(int _1)
	{
		ConfigDataSouShenMonsterCardInfo configDataSouShenMonsterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(_1);
		if (configDataSouShenMonsterCardInfo == null)
		{
			return null;
		}
		if (_0024vgc(_1))
		{
			return null;
		}
		int num = _0024sCb._0024kbE(_1, SouShenCardType.SouShenCardType_Monster);
		if (num <= 0)
		{
			return null;
		}
		return new SouShenMonsterCard(configDataSouShenMonsterCardInfo, num);
	}

	public SouShenSpellCard _0024Zwd(int _1)
	{
		ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(_1);
		if (configDataSouShenSpellCardInfo == null)
		{
			return null;
		}
		if (_0024vgc(_1))
		{
			return null;
		}
		int num = _0024sCb._0024kbE(_1, SouShenCardType.SouShenCardType_Spell);
		if (num <= 0)
		{
			return null;
		}
		return new SouShenSpellCard(configDataSouShenSpellCardInfo, num);
	}

	public int _0024aWd(int _1)
	{
		int num = _0024sCb._0024kbE(_1, SouShenCardType.SouShenCardType_Spell);
		if (num > 0)
		{
			return num;
		}
		num = _0024sCb._0024kbE(_1, SouShenCardType.SouShenCardType_Monster);
		if (num > 0)
		{
			return num;
		}
		ConfigDataSouShenCharacterCardInfo configDataSouShenCharacterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(_1);
		if (configDataSouShenCharacterCardInfo == null)
		{
			return num;
		}
		if (_0024vgc(_1))
		{
			return num;
		}
		if (m_compCharacterBase._0024ahD(configDataSouShenCharacterCardInfo.CharacterId) != null)
		{
			num = 1;
		}
		return num;
	}

	public bool _0024AWd(int _1, out SouShenCharacterMonsterRefinerCard _1, out List<SouShenCharacterCard> _1, out List<SouShenMonsterCard> _1, out List<SouShenSpellCard> _1)
	{
		_1 = null;
		_1 = new List<SouShenCharacterCard>();
		_1 = new List<SouShenMonsterCard>();
		_1 = new List<SouShenSpellCard>();
		SouShenCardGroupInfo souShenCardGroupInfo = _0024sCb._0024EbE(_1);
		if (souShenCardGroupInfo == null)
		{
			return false;
		}
		_1 = _0024DWd(_1);
		foreach (KeyValuePair<int, SouShenCardGroupCharacterInfo> characterCard in souShenCardGroupInfo.CharacterCards)
		{
			SouShenCharacterCard souShenCharacterCard = _0024bWd(_1, characterCard.Key);
			if (souShenCharacterCard != null)
			{
				_1.Add(souShenCharacterCard);
			}
		}
		foreach (int key in souShenCardGroupInfo.MonsterCardIds.Keys)
		{
			SouShenMonsterCard souShenMonsterCard = _0024eWd(_1, key);
			if (souShenMonsterCard != null)
			{
				_1.Add(souShenMonsterCard);
			}
		}
		foreach (int key2 in souShenCardGroupInfo.SpellCardIds.Keys)
		{
			SouShenSpellCard souShenSpellCard = _0024EWd(_1, key2);
			if (souShenSpellCard != null)
			{
				_1.Add(souShenSpellCard);
			}
		}
		return true;
	}

	public SouShenCharacterCard _0024bWd(int _1, int _1)
	{
		SouShenCardGroupInfo souShenCardGroupInfo = _0024sCb._0024EbE(_1);
		if (souShenCardGroupInfo == null)
		{
			return null;
		}
		SouShenCharacterCard souShenCharacterCard = _0024Ywd(_1);
		if (souShenCharacterCard == null)
		{
			return null;
		}
		SouShenCardGroupCharacterInfo souShenCardGroupCharacterInfo = souShenCardGroupInfo._0024GLb(_1);
		if (souShenCardGroupCharacterInfo == null)
		{
			return null;
		}
		IStaticActor staticActor = m_compCharacterBase._0024ahD(souShenCharacterCard._0024FXd());
		if (staticActor == null)
		{
			return null;
		}
		souShenCharacterCard._0024JIB(souShenCardGroupCharacterInfo, staticActor);
		return souShenCharacterCard;
	}

	public IStaticActor _0024BWd(int _1, int _1)
	{
		SouShenCharacterCard souShenCharacterCard = _0024bWd(_1, _1);
		if (souShenCharacterCard == null)
		{
			return null;
		}
		IStaticActor staticActor = m_compCharacterBase._0024ahD(souShenCharacterCard._0024FXd());
		return SouShenCharacterHelper._0024MIB(souShenCharacterCard._0024FXd(), staticActor._0024ReC(), souShenCharacterCard._0024GXd(), souShenCharacterCard.ActiveSkillIds, souShenCharacterCard.PassiveSkillIds);
	}

	public IStaticActor _0024cWd(int _1)
	{
		ConfigDataSouShenCharacterCardInfo configDataSouShenCharacterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(_1);
		if (configDataSouShenCharacterCardInfo == null)
		{
			return null;
		}
		int num = 0;
		IStaticActor staticActor = m_compCharacterBase._0024ahD(configDataSouShenCharacterCardInfo.CharacterId);
		if (staticActor != null)
		{
			num = staticActor._0024ReC();
		}
		int num2 = 0;
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
		if (configDataSouShenCardInfo != null)
		{
			num2 = configDataSouShenCardInfo.InitCost;
		}
		return SouShenCharacterHelper._0024MIB(configDataSouShenCharacterCardInfo.CharacterId, num, num2);
	}

	public IStaticActor _0024CWd(int _1)
	{
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(_1);
		if (configDataSouShenMonsterRefinerInfo == null)
		{
			return null;
		}
		return StaticActor.Builder._0024TnB(configDataSouShenMonsterRefinerInfo.NPCCharId, configDataSouShenMonsterRefinerInfo.NPCLevel, StaticActorSourceFromType.SouShenMonsterRefiner);
	}

	public IStaticActor _0024dWd(int _1)
	{
		SouShenMonsterCard souShenMonsterCard = _0024zwd(_1);
		if (souShenMonsterCard == null)
		{
			return null;
		}
		return StaticActor.Builder._0024TnB(souShenMonsterCard._0024FXd(), souShenMonsterCard.MonsterCardConf.NPCLevel, StaticActorSourceFromType.SouShenMonsterCard);
	}

	public SouShenCharacterMonsterRefinerCard _0024DWd(int _1)
	{
		SouShenCardGroupInfo souShenCardGroupInfo = _0024sCb._0024EbE(_1);
		if (souShenCardGroupInfo == null)
		{
			return null;
		}
		int num = souShenCardGroupInfo._0024nLb();
		if (num <= 0)
		{
			return null;
		}
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(num);
		if (configDataSouShenMonsterRefinerInfo == null)
		{
			_0024MPB("[SouShen] SouShenCardGroupGetDetailInfo MonsterRefinerId:{1} get conf is null", num);
			return null;
		}
		return _0024ywd(configDataSouShenMonsterRefinerInfo.CharacterId);
	}

	public SouShenMonsterCard _0024eWd(int _1, int _1)
	{
		SouShenCardGroupInfo souShenCardGroupInfo = _0024sCb._0024EbE(_1);
		if (souShenCardGroupInfo == null)
		{
			return null;
		}
		ConfigDataSouShenMonsterCardInfo configDataSouShenMonsterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(_1);
		if (configDataSouShenMonsterCardInfo == null)
		{
			return null;
		}
		int num = souShenCardGroupInfo._0024FLb(_1);
		if (num <= 0)
		{
			return null;
		}
		return new SouShenMonsterCard(configDataSouShenMonsterCardInfo, num);
	}

	public SouShenSpellCard _0024EWd(int _1, int _1)
	{
		SouShenCardGroupInfo souShenCardGroupInfo = _0024sCb._0024EbE(_1);
		if (souShenCardGroupInfo == null)
		{
			return null;
		}
		ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(_1);
		if (configDataSouShenSpellCardInfo == null)
		{
			return null;
		}
		int num = souShenCardGroupInfo._0024gLb(_1);
		if (num <= 0)
		{
			return null;
		}
		return new SouShenSpellCard(configDataSouShenSpellCardInfo, num);
	}

	public IEnumerable<SouShenCharacterMonsterRefinerCard> _0024fWd()
	{
		foreach (IStaticActor item in m_compCharacterBase._0024AhD())
		{
			int characterId = item.GetCharacterId();
			SouShenCharacterMonsterRefinerCard souShenCharacterMonsterRefinerCard = _0024ywd(characterId);
			if (souShenCharacterMonsterRefinerCard != null)
			{
				yield return souShenCharacterMonsterRefinerCard;
			}
		}
	}

	public IEnumerable<int> _0024FWd()
	{
		return ConfigDataSouShenMonsterRefinerInfo.GetCharRefinerAll();
	}

	public IEnumerable<SouShenCharacterCard> _0024gWd()
	{
		foreach (IStaticActor item in m_compCharacterBase._0024AhD())
		{
			ConfigDataSouShenCharacterCardInfo characterCardByCharId = ConfigDataSouShenCharacterCardInfo.GetCharacterCardByCharId(item.GetCharacterId());
			if (characterCardByCharId != null)
			{
				SouShenCharacterCard souShenCharacterCard = _0024Ywd(characterCardByCharId.ID);
				if (!_0024vgc(characterCardByCharId.ID))
				{
					yield return souShenCharacterCard;
				}
			}
		}
	}

	public IEnumerable<int> _0024GWd()
	{
		foreach (KeyValuePair<int, ConfigDataSouShenCharacterCardInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSouShenCharacterCardInfo())
		{
			ConfigDataSouShenCharacterCardInfo value = item.Value;
			if (!_0024vgc(value.ID))
			{
				yield return item.Key;
			}
		}
	}

	public IEnumerable<SouShenMonsterCard> _0024hWd()
	{
		SouShenGuildHallInfo souShenGuildHallInfo = _0024sCb._0024CbE();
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

	public IEnumerable<int> _0024HWd()
	{
		foreach (KeyValuePair<int, ConfigDataSouShenMonsterCardInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSouShenMonsterCardInfo())
		{
			ConfigDataSouShenMonsterCardInfo value = item.Value;
			if (!_0024vgc(value.ID))
			{
				yield return item.Key;
			}
		}
	}

	public IEnumerable<SouShenSpellCard> _0024iWd()
	{
		SouShenGuildHallInfo souShenGuildHallInfo = _0024sCb._0024CbE();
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

	public IEnumerable<int> _0024IWd()
	{
		foreach (KeyValuePair<int, ConfigDataSouShenSpellCardInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSouShenSpellCardInfo())
		{
			ConfigDataSouShenSpellCardInfo value = item.Value;
			if (!_0024vgc(value.ID))
			{
				yield return item.Key;
			}
		}
	}

	public void _0024jWd(SouShenCardGroupInfo _1)
	{
		if (_1 != null)
		{
			_0024sCb._0024haD(_1);
		}
	}

	public void _0024JWd(int _1, int _1, List<int> _1, List<int> _1)
	{
		_0024Hgc(_1, _1, _1, _1);
	}

	public void _0024kWd(bool _1, int _1, int _1, bool _1)
	{
		_0024Jgc(_1, _1, _1, _1);
	}

	public void _0024KWd(int _1, string _1)
	{
		_0024kgc(_1, _1);
	}

	public void _0024lWd(int _1, List<int> _1)
	{
		_0024LWd(_1);
		_0024sCb._0024FbE(_1);
	}

	protected override void _0024LWd(int _1)
	{
		_0024sCb._0024hbE(_1);
	}

	public void _0024mWd(List<int> _1)
	{
		if (_1.Count != 0)
		{
			_0024sCb._0024FbE(_1);
		}
	}

	public void _0024MWd(int _1, int _1, int _1, bool _1, bool _1)
	{
		_0024Lgc(_1, _1, _1, _1, _1);
	}

	public void _0024nWd(int _1)
	{
		_0024mgc(_1);
	}

	public void _0024NWd(int _1, List<int> _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(ConfigDataSouShenConstInfo.ConstValue.YaoChenItemId);
		m_compBagBase._0024ocD(configDataItemInfo.ItemType, configDataItemInfo.ID, _1, GameFunctionType.GameFunctionType_SouShen, "");
		_0024Mgc(_1);
	}

	public void _0024oWd(List<int> _1, List<BagItem> _1)
	{
		int _2 = 0;
		_0024ngc(_1, out _2);
		if (_1 != null && _1.Count > 0)
		{
			string text = $"decompose:{_2}";
			_0024SCb._0024LOd(_1, GameFunctionType.GameFunctionType_SouShen, text);
		}
	}

	public void _0024OWd(int _1, SouShenCardGroupExportInfo _1)
	{
		_0024Ngc(_1, _1);
	}

	public void _0024pWd(List<int> _1, DateTime _1)
	{
		_0024lPB("[SouShen] OnSouShenGuildHallMonsterRefinesRefresh onlines:{0} lastRefresh:{1}", _1.Count, _1);
		_0024sCb._0024nbE(_1);
		_0024sCb._0024MbE(_1);
	}

	public IEnumerable<SouShenMissionNPCInfo> _0024PWd()
	{
		SouShenGuildHallInfo souShenGuildHallInfo = _0024sCb._0024CbE();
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

	public void _0024qWd(int _1)
	{
		_0024sCb._0024ObE(_1);
	}

	public IEnumerable<SouShenBossChallengeInfo> _0024QWd()
	{
		SouShenGuildHallInfo souShenGuildHallInfo = _0024sCb._0024CbE();
		if (souShenGuildHallInfo == null)
		{
			yield break;
		}
		foreach (KeyValuePair<int, SouShenBossChallengeInfo> bossChallenge in souShenGuildHallInfo.BossChallenges)
		{
			SouShenBossChallengeInfo value = bossChallenge.Value;
			value.CanDisplay = _0024Ugc(value.DisplayConds);
			yield return value;
		}
		foreach (KeyValuePair<int, SouShenBossChallengeInfo> unlockBossChange in m_unlockBossChanges)
		{
			SouShenBossChallengeInfo value2 = unlockBossChange.Value;
			value2.CanDisplay = _0024Ugc(value2.DisplayConds);
			yield return value2;
		}
	}

	public IEnumerable<SouShenCardGroupInfo> _0024rWd()
	{
		foreach (SouShenCardGroupInfo item in _0024CzD())
		{
			if (item._0024ELb())
			{
				yield return item;
			}
		}
	}

	public void _0024RWd(int _1)
	{
		_0024sCb._0024qbE(_1);
	}

	public int _0024sWd()
	{
		return _0024agc();
	}

	public void _0024SWd(bool _1, int _1, int _1, int _1)
	{
		m_compBattleBase._0024Ifd(_1);
		_0024XFc(_1, _1, _1);
	}

	public void _0024tWd(BattleRecord _1, SouShenBattleResultInfo _1)
	{
		if (_1.IsWin)
		{
			if (_1.FromGuildHall)
			{
				if (_1.Rewards.Count > 0)
				{
					_0024SCb._0024LOd(_1.Rewards);
				}
				_0024Agc(_1);
			}
			else
			{
				_0024BIB(_1.Param1, _1.Rewards);
			}
			BattleResultStatInfo battleResultStatInfo = _0024tCb._0024Kpd();
			_0024bgc(battleResultStatInfo, _1, _1.GainAchievementIds);
		}
		m_compBattleBase._0024nfd();
	}

	public void _0024TWd(List<BagItem> _1)
	{
		if (_1 != null && _1.Count > 0)
		{
			_0024SCb._0024LOd(_1, GameFunctionType.GameFunctionType_SouShenPVPFast);
		}
		_0024pgc();
	}

	public void _0024uWd(SouShenPVPBattleReportInfo _1)
	{
		if (_1 != null)
		{
			_0024Qgc(_1);
			if (_1._0024Amb(m_compBasicCtxBase._0024PeD()))
			{
				_0024Pgc();
			}
		}
	}

	public IEnumerable<SouShenPVPBattleReportInfo> _0024UWd()
	{
		SouShenGuildHallInfo souShenGuildHallInfo = _0024sCb._0024CbE();
		if (souShenGuildHallInfo == null || souShenGuildHallInfo.PVPInfo == null)
		{
			yield break;
		}
		foreach (SouShenPVPBattleReportInfo battleReport in souShenGuildHallInfo.PVPInfo.BattleReports)
		{
			yield return battleReport;
		}
	}

	public void _0024vWd(SouShenCardPoolInfo _1, int _1, List<int> _1, List<int> _1, int _1)
	{
		_0024sCb._0024iaD(_1);
		ConfigDataSouShenSelectCardPoolInfo configDataSouShenSelectCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSelectCardPoolInfo(_1.Id);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataSouShenSelectCardPoolInfo.Ticket);
		int num = configDataSouShenSelectCardPoolInfo.TicketNum * _1;
		_0024SCb._0024ocD(configDataItemInfo.ItemType, configDataItemInfo.ID, num, GameFunctionType.GameFunctionType_SouShenSelectCard);
		foreach (int item2 in _1)
		{
			_1.Remove(item2);
		}
		foreach (int item3 in _1)
		{
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(item3);
			_0024sCb._0024KbE(item3, configDataSouShenCardInfo.CardType, 1);
			_0024Cgc(item3, 1, 4);
		}
		if (_1 > 0)
		{
			ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(ConfigDataSouShenConstInfo.ConstValue.DecomposeItemId);
			BagItem item = new BagItem(configDataItemInfo2.ItemType, configDataItemInfo2.ID, _1);
			_0024SCb._0024LOd(new List<BagItem> { item }, GameFunctionType.GameFunctionType_SouShenSelectCard);
		}
	}

	public void _0024VWd(int _1)
	{
		_0024wgc(_1);
	}

	public void _0024wWd(int _1)
	{
		_0024sCb._0024ABE(_1);
	}

	public IEnumerable<ConfigDataSouShenSelectCardPoolInfo> _0024WWd()
	{
		List<ConfigDataSouShenSelectCardPoolInfo> list = new List<ConfigDataSouShenSelectCardPoolInfo>();
		list.AddRange(ConfigDataSouShenSelectCardPoolInfo.s_normalCardPools);
		foreach (KeyValuePair<int, ConfigDataSouShenSelectCardPoolInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSouShenSelectCardPoolInfo())
		{
			ConfigDataSouShenSelectCardPoolInfo value = item.Value;
			if (value.PoolType == SouShenSelectCardPoolType.SouShenSelectCardPoolType_Activity && _0024aGc(value.ID))
			{
				list.Add(value);
			}
		}
		return list;
	}

	public bool _0024xWd()
	{
		return _0024Wgc() >= ConfigDataSouShenConstInfo.ConstValue.ActiveTaskMax;
	}

	public int _0024XWd()
	{
		return _0024Wgc();
	}

	public int _0024yWd()
	{
		return _0024sCb._0024zbE().ActiveNumWhenGetReward;
	}
}
