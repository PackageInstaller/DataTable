using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompSouShen : GamePlayerCompSouShenBase, IGamePlayerCompSouShen, IGamePlayerCompSouShenBase, IGamePlayerComp, IGamePlayerSouShenBase, IGamePlayerSouShen, ICustomizedProviderClientForBattle, ICustomizedProviderForBattle
{
	private ISouShenDataContainer _0024mfb;

	private IGamePlayerCompBag _0024Mfb;

	private IGamePlayerCompBattle _0024nfb;

	public GamePlayerCompSouShen(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024mfb = _0024NrB()._0024JRd() as ISouShenDataContainer;
		_0024Mfb = _0024NrB()._0024aQD<IGamePlayerCompBag>("Bag");
		_0024nfb = _0024NrB()._0024aQD<IGamePlayerCompBattle>("Battle");
		return true;
	}

	protected override void _0024ecD()
	{
		_0024VJB();
	}

	private void _0024VJB()
	{
		_0024DJc();
	}

	public void _0024EcD(SouShenAchieveType p1)
	{
		_0024Ijc(p1);
	}

	public void _0024fcD(int p1)
	{
		_0024jjc(p1);
	}

	public bool _0024STd(BattleType p1, List<int> p2)
	{
		return true;
	}

	public bool _0024tTd(BattleType p1)
	{
		return false;
	}

	public void _0024TTd(BattleType p1, bool p2, ref bool p3, List<int> p4)
	{
	}

	public bool _0024uTd(BattleType p1, int p2)
	{
		return true;
	}

	public bool _0024FcD(int p1)
	{
		return _0024Rjc(p1);
	}

	public bool _0024gcD(int p1)
	{
		int p2;
		return _0024sjc(p1, out p2);
	}

	public bool _0024GcD(int p1, SouShenExploreEventUnlockCondition p2)
	{
		return _0024Sjc(p1, p2);
	}

	public bool _0024hcD(int p1, out DateTime p2)
	{
		return _0024mfb._0024TjE(p1, out p2);
	}

	public void _0024HcD(int p1, List<BagItem> p2)
	{
		_0024Mfb._0024Rud(p2);
		_0024ujc(p1);
	}

	public bool _0024icD(int p1, out SouShenExploreClientData p2)
	{
		return _0024mfb._0024hgD(p1, out p2);
	}

	private void _0024wJB(int p1, List<BagItem> p2)
	{
		_0024Mfb._0024Rud(p2);
		_0024ujc(p1);
	}

	public bool _0024IcD(int p1, int p2, int p3, out int p4)
	{
		p4 = 0;
		if (p1 > 0)
		{
			SouShenCardGroupInfo souShenCardGroupInfo = _0024mfb._0024DjE(p1);
			if (souShenCardGroupInfo == null || !souShenCardGroupInfo._0024omb())
			{
				p4 = 13810;
				return false;
			}
		}
		if (p2 > 0 && SouShenCardGroupInfo._0024Lmb(p2) == null)
		{
			p4 = 13810;
			return false;
		}
		if (p3 > 0 && SouShenCardGroupInfo._0024Lmb(p3) == null)
		{
			p4 = 13810;
			return false;
		}
		BattleType p5 = BattleType.BattleType_SouShenMonsterRefiner;
		if (p3 <= 0)
		{
			p5 = BattleType.BattleType_SouShenBoss;
		}
		if (p1 > 0)
		{
			_0024mfb._0024pjE(p1);
		}
		_0024nfb._0024LKd(p5, 0, 0, 0, 0, p3, p2);
		return true;
	}

	public IStaticActor _0024jcD(int p1)
	{
		ConfigDataSouShenCharacterCardInfo configDataSouShenCharacterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(p1);
		if (configDataSouShenCharacterCardInfo == null)
		{
			return null;
		}
		int p2 = 0;
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p1);
		if (configDataSouShenCardInfo != null)
		{
			p2 = configDataSouShenCardInfo.InitCost;
		}
		return SouShenCharacterHelper._0024hkB(configDataSouShenCharacterCardInfo.CharacterId, 0, p2);
	}

	public IStaticActor _0024JcD(int p1)
	{
		ConfigDataSouShenMonsterCardInfo configDataSouShenMonsterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(p1);
		if (configDataSouShenMonsterCardInfo == null)
		{
			return null;
		}
		return StaticActor.Builder._0024xOB(configDataSouShenMonsterCardInfo.CharacterId, configDataSouShenMonsterCardInfo.NPCLevel, StaticActorSourceFromType.SouShenMonsterCard);
	}

	public SouShenCharacterMonsterRefinerCard _0024kcD(int p1)
	{
		ConfigDataSouShenCharacterCardInfo characterCardByCharId = ConfigDataSouShenCharacterCardInfo.GetCharacterCardByCharId(p1);
		if (characterCardByCharId == null)
		{
			return null;
		}
		if (m_compCharacterBase._0024snD(p1) == null)
		{
			return null;
		}
		return new SouShenCharacterMonsterRefinerCard(characterCardByCharId);
	}

	public SouShenCharacterCard _0024KcD(int p1)
	{
		ConfigDataSouShenCharacterCardInfo configDataSouShenCharacterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(p1);
		if (configDataSouShenCharacterCardInfo == null)
		{
			return null;
		}
		if (_0024IJc(p1))
		{
			return null;
		}
		if (m_compCharacterBase._0024snD(configDataSouShenCharacterCardInfo.CharacterId) == null)
		{
			return null;
		}
		return new SouShenCharacterCard(configDataSouShenCharacterCardInfo);
	}

	public SouShenMonsterCard _0024lcD(int p1)
	{
		ConfigDataSouShenMonsterCardInfo configDataSouShenMonsterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(p1);
		if (configDataSouShenMonsterCardInfo == null)
		{
			return null;
		}
		if (_0024IJc(p1))
		{
			return null;
		}
		int num = _0024mfb._0024jjE(p1, SouShenCardType.SouShenCardType_Monster);
		if (num <= 0)
		{
			return null;
		}
		return new SouShenMonsterCard(configDataSouShenMonsterCardInfo, num);
	}

	public SouShenSpellCard _0024LcD(int p1)
	{
		ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(p1);
		if (configDataSouShenSpellCardInfo == null)
		{
			return null;
		}
		if (_0024IJc(p1))
		{
			return null;
		}
		int num = _0024mfb._0024jjE(p1, SouShenCardType.SouShenCardType_Spell);
		if (num <= 0)
		{
			return null;
		}
		return new SouShenSpellCard(configDataSouShenSpellCardInfo, num);
	}

	public int _0024mcD(int p1)
	{
		int num = _0024mfb._0024jjE(p1, SouShenCardType.SouShenCardType_Spell);
		if (num > 0)
		{
			return num;
		}
		num = _0024mfb._0024jjE(p1, SouShenCardType.SouShenCardType_Monster);
		if (num > 0)
		{
			return num;
		}
		ConfigDataSouShenCharacterCardInfo configDataSouShenCharacterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(p1);
		if (configDataSouShenCharacterCardInfo == null)
		{
			return num;
		}
		if (_0024IJc(p1))
		{
			return num;
		}
		if (m_compCharacterBase._0024snD(configDataSouShenCharacterCardInfo.CharacterId) != null)
		{
			num = 1;
		}
		return num;
	}

	public bool _0024McD(int p1, out SouShenCharacterMonsterRefinerCard p2, out List<SouShenCharacterCard> p3, out List<SouShenMonsterCard> p4, out List<SouShenSpellCard> p5)
	{
		p2 = null;
		p3 = new List<SouShenCharacterCard>();
		p4 = new List<SouShenMonsterCard>();
		p5 = new List<SouShenSpellCard>();
		SouShenCardGroupInfo souShenCardGroupInfo = _0024mfb._0024DjE(p1);
		if (souShenCardGroupInfo == null)
		{
			return false;
		}
		p2 = _0024PcD(p1);
		foreach (KeyValuePair<int, SouShenCardGroupCharacterInfo> characterCard in souShenCardGroupInfo.CharacterCards)
		{
			SouShenCharacterCard souShenCharacterCard = _0024ncD(p1, characterCard.Key);
			if (souShenCharacterCard != null)
			{
				p3.Add(souShenCharacterCard);
			}
		}
		foreach (int key in souShenCardGroupInfo.MonsterCardIds.Keys)
		{
			SouShenMonsterCard souShenMonsterCard = _0024qcD(p1, key);
			if (souShenMonsterCard != null)
			{
				p4.Add(souShenMonsterCard);
			}
		}
		foreach (int key2 in souShenCardGroupInfo.SpellCardIds.Keys)
		{
			SouShenSpellCard souShenSpellCard = _0024QcD(p1, key2);
			if (souShenSpellCard != null)
			{
				p5.Add(souShenSpellCard);
			}
		}
		return true;
	}

	public SouShenCharacterCard _0024ncD(int p1, int p2)
	{
		SouShenCardGroupInfo souShenCardGroupInfo = _0024mfb._0024DjE(p1);
		if (souShenCardGroupInfo == null)
		{
			return null;
		}
		SouShenCharacterCard souShenCharacterCard = _0024KcD(p2);
		if (souShenCharacterCard == null)
		{
			return null;
		}
		SouShenCardGroupCharacterInfo souShenCardGroupCharacterInfo = souShenCardGroupInfo._0024qmb(p2);
		if (souShenCardGroupCharacterInfo == null)
		{
			return null;
		}
		IStaticActor staticActor = m_compCharacterBase._0024snD(souShenCharacterCard._0024RdD());
		if (staticActor == null)
		{
			return null;
		}
		souShenCharacterCard._0024ekB(souShenCardGroupCharacterInfo, staticActor);
		return souShenCharacterCard;
	}

	public IStaticActor _0024NcD(int p1, int p2)
	{
		SouShenCharacterCard souShenCharacterCard = _0024ncD(p1, p2);
		if (souShenCharacterCard == null)
		{
			return null;
		}
		IStaticActor staticActor = m_compCharacterBase._0024snD(souShenCharacterCard._0024RdD());
		return SouShenCharacterHelper._0024hkB(souShenCharacterCard._0024RdD(), staticActor._0024JJC(), souShenCharacterCard._0024SdD(), souShenCharacterCard.ActiveSkillIds, souShenCharacterCard.PassiveSkillIds);
	}

	public IStaticActor _0024ocD(int p1)
	{
		ConfigDataSouShenCharacterCardInfo configDataSouShenCharacterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(p1);
		if (configDataSouShenCharacterCardInfo == null)
		{
			return null;
		}
		int p2 = 0;
		IStaticActor staticActor = m_compCharacterBase._0024snD(configDataSouShenCharacterCardInfo.CharacterId);
		if (staticActor != null)
		{
			p2 = staticActor._0024JJC();
		}
		int p3 = 0;
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p1);
		if (configDataSouShenCardInfo != null)
		{
			p3 = configDataSouShenCardInfo.InitCost;
		}
		return SouShenCharacterHelper._0024hkB(configDataSouShenCharacterCardInfo.CharacterId, p2, p3);
	}

	public IStaticActor _0024OcD(int p1)
	{
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(p1);
		if (configDataSouShenMonsterRefinerInfo == null)
		{
			return null;
		}
		return StaticActor.Builder._0024xOB(configDataSouShenMonsterRefinerInfo.NPCCharId, configDataSouShenMonsterRefinerInfo.NPCLevel, StaticActorSourceFromType.SouShenMonsterRefiner);
	}

	public IStaticActor _0024pcD(int p1)
	{
		SouShenMonsterCard souShenMonsterCard = _0024lcD(p1);
		if (souShenMonsterCard == null)
		{
			return null;
		}
		return StaticActor.Builder._0024xOB(souShenMonsterCard._0024RdD(), souShenMonsterCard.MonsterCardConf.NPCLevel, StaticActorSourceFromType.SouShenMonsterCard);
	}

	public SouShenCharacterMonsterRefinerCard _0024PcD(int p1)
	{
		SouShenCardGroupInfo souShenCardGroupInfo = _0024mfb._0024DjE(p1);
		if (souShenCardGroupInfo == null)
		{
			return null;
		}
		int num = souShenCardGroupInfo._0024Wmb();
		if (num <= 0)
		{
			return null;
		}
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(num);
		if (configDataSouShenMonsterRefinerInfo == null)
		{
			_0024qrB("[SouShen] SouShenCardGroupGetDetailInfo MonsterRefinerId:{1} get conf is null", num);
			return null;
		}
		return _0024kcD(configDataSouShenMonsterRefinerInfo.CharacterId);
	}

	public SouShenMonsterCard _0024qcD(int p1, int p2)
	{
		SouShenCardGroupInfo souShenCardGroupInfo = _0024mfb._0024DjE(p1);
		if (souShenCardGroupInfo == null)
		{
			return null;
		}
		ConfigDataSouShenMonsterCardInfo configDataSouShenMonsterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(p2);
		if (configDataSouShenMonsterCardInfo == null)
		{
			return null;
		}
		int num = souShenCardGroupInfo._0024pmb(p2);
		if (num <= 0)
		{
			return null;
		}
		return new SouShenMonsterCard(configDataSouShenMonsterCardInfo, num);
	}

	public SouShenSpellCard _0024QcD(int p1, int p2)
	{
		SouShenCardGroupInfo souShenCardGroupInfo = _0024mfb._0024DjE(p1);
		if (souShenCardGroupInfo == null)
		{
			return null;
		}
		ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(p2);
		if (configDataSouShenSpellCardInfo == null)
		{
			return null;
		}
		int num = souShenCardGroupInfo._0024Pmb(p2);
		if (num <= 0)
		{
			return null;
		}
		return new SouShenSpellCard(configDataSouShenSpellCardInfo, num);
	}

	public IEnumerable<SouShenCharacterMonsterRefinerCard> _0024rcD()
	{
		foreach (IStaticActor item in m_compCharacterBase._0024SnD())
		{
			int characterId = item.GetCharacterId();
			SouShenCharacterMonsterRefinerCard souShenCharacterMonsterRefinerCard = _0024kcD(characterId);
			if (souShenCharacterMonsterRefinerCard != null)
			{
				yield return souShenCharacterMonsterRefinerCard;
			}
		}
	}

	public IEnumerable<int> _0024RcD()
	{
		return ConfigDataSouShenMonsterRefinerInfo.GetCharRefinerAll();
	}

	public IEnumerable<SouShenCharacterCard> _0024scD()
	{
		foreach (IStaticActor item in m_compCharacterBase._0024SnD())
		{
			ConfigDataSouShenCharacterCardInfo characterCardByCharId = ConfigDataSouShenCharacterCardInfo.GetCharacterCardByCharId(item.GetCharacterId());
			if (characterCardByCharId != null)
			{
				SouShenCharacterCard souShenCharacterCard = _0024KcD(characterCardByCharId.ID);
				if (!_0024IJc(characterCardByCharId.ID))
				{
					yield return souShenCharacterCard;
				}
			}
		}
	}

	public IEnumerable<int> _0024ScD()
	{
		foreach (KeyValuePair<int, ConfigDataSouShenCharacterCardInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSouShenCharacterCardInfo())
		{
			ConfigDataSouShenCharacterCardInfo value = item.Value;
			if (!_0024IJc(value.ID))
			{
				yield return item.Key;
			}
		}
	}

	public IEnumerable<SouShenMonsterCard> _0024tcD()
	{
		SouShenGuildHallInfo souShenGuildHallInfo = _0024mfb._0024BjE();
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

	public IEnumerable<int> _0024TcD()
	{
		foreach (KeyValuePair<int, ConfigDataSouShenMonsterCardInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSouShenMonsterCardInfo())
		{
			ConfigDataSouShenMonsterCardInfo value = item.Value;
			if (!_0024IJc(value.ID))
			{
				yield return item.Key;
			}
		}
	}

	public IEnumerable<SouShenSpellCard> _0024ucD()
	{
		SouShenGuildHallInfo souShenGuildHallInfo = _0024mfb._0024BjE();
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

	public IEnumerable<int> _0024UcD()
	{
		foreach (KeyValuePair<int, ConfigDataSouShenSpellCardInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSouShenSpellCardInfo())
		{
			ConfigDataSouShenSpellCardInfo value = item.Value;
			if (!_0024IJc(value.ID))
			{
				yield return item.Key;
			}
		}
	}

	public void _0024vcD(SouShenCardGroupInfo p1)
	{
		if (p1 != null)
		{
			_0024mfb._0024GgD(p1);
		}
	}

	public void _0024VcD(int p1, int p2, List<int> p3, List<int> p4)
	{
		_0024vjc(p1, p2, p3, p4);
	}

	public void _0024wcD(bool p1, int p2, int p3, bool p4)
	{
		_0024xjc(p1, p2, p3, p4);
	}

	public void _0024WcD(int p1, string p2)
	{
		_0024Xjc(p1, p2);
	}

	public void _0024xcD(int p1, List<int> p2)
	{
		_0024XcD(p1);
		_0024mfb._0024EjE(p2);
	}

	protected override void _0024XcD(int p1)
	{
		_0024mfb._0024gjE(p1);
	}

	public void _0024ycD(List<int> p1)
	{
		if (p1.Count != 0)
		{
			_0024mfb._0024EjE(p1);
		}
	}

	public void _0024YcD(int p1, int p2, int p3, bool p4, bool p5)
	{
		_0024zjc(p1, p2, p3, p4, p5);
	}

	public void _0024zcD(int p1)
	{
		_0024Zjc(p1);
	}

	public void _0024ZcD(int p1, List<int> p2)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(ConfigDataSouShenConstInfo.ConstValue.YaoChenItemId);
		m_compBagBase._0024OiD(configDataItemInfo.ItemType, configDataItemInfo.ID, p1, GameFunctionType.GameFunctionType_SouShen, "");
		_0024aJc(p2);
	}

	public void _0024aCD(List<int> p1, List<BagItem> p2)
	{
		int p3 = 0;
		_0024AJc(p1, out p3);
		if (p2 != null && p2.Count > 0)
		{
			string p4 = $"decompose:{p3}";
			_0024Mfb._0024Rud(p2, GameFunctionType.GameFunctionType_SouShen, p4);
		}
	}

	public void _0024ACD(int p1, SouShenCardGroupExportInfo p2)
	{
		_0024bJc(p1, p2);
	}

	public void _0024bCD(List<int> p1, DateTime p2)
	{
		_0024OrB("[SouShen] OnSouShenGuildHallMonsterRefinesRefresh onlines:{0} lastRefresh:{1}", p1.Count, p2);
		_0024mfb._0024mjE(p1);
		_0024mfb._0024LjE(p2);
	}

	public IEnumerable<SouShenMissionNPCInfo> _0024BCD()
	{
		SouShenGuildHallInfo souShenGuildHallInfo = _0024mfb._0024BjE();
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

	public void _0024cCD(int p1)
	{
		_0024mfb._0024NjE(p1);
	}

	public IEnumerable<SouShenBossChallengeInfo> _0024CCD()
	{
		SouShenGuildHallInfo souShenGuildHallInfo = _0024mfb._0024BjE();
		if (souShenGuildHallInfo == null)
		{
			yield break;
		}
		foreach (KeyValuePair<int, SouShenBossChallengeInfo> bossChallenge in souShenGuildHallInfo.BossChallenges)
		{
			SouShenBossChallengeInfo value = bossChallenge.Value;
			value.CanDisplay = _0024iJc(value.DisplayConds);
			yield return value;
		}
		foreach (KeyValuePair<int, SouShenBossChallengeInfo> unlockBossChange in m_unlockBossChanges)
		{
			SouShenBossChallengeInfo value2 = unlockBossChange.Value;
			value2.CanDisplay = _0024iJc(value2.DisplayConds);
			yield return value2;
		}
	}

	public IEnumerable<SouShenCardGroupInfo> _0024dCD()
	{
		foreach (SouShenCardGroupInfo item in _0024jFe())
		{
			if (item._0024omb())
			{
				yield return item;
			}
		}
	}

	public void _0024DCD(int p1)
	{
		_0024mfb._0024pjE(p1);
	}

	public int _0024eCD()
	{
		return _0024Njc();
	}

	public void _0024ECD(bool p1, int p2, int p3, int p4)
	{
		m_compBattleBase._0024MKd(p4);
		_0024ljc(p1, p2, p3);
	}

	public void _0024fCD(BattleRecord p1, SouShenBattleResultInfo p2)
	{
		if (p2.IsWin)
		{
			if (p2.FromGuildHall)
			{
				if (p2.Rewards.Count > 0)
				{
					_0024Mfb._0024Rud(p2.Rewards);
				}
				_0024ojc(p2);
			}
			else
			{
				_0024wJB(p2.Param1, p2.Rewards);
			}
			BattleResultStatInfo p3 = _0024nfb._0024QUd();
			_0024Ojc(p3, p1, p2.GainAchievementIds);
		}
		m_compBattleBase._0024rKd();
	}

	public void _0024FCD(List<BagItem> p1)
	{
		if (p1 != null && p1.Count > 0)
		{
			_0024Mfb._0024Rud(p1, GameFunctionType.GameFunctionType_SouShenPVPFast);
		}
		_0024CJc();
	}

	public void _0024gCD(SouShenPVPBattleReportInfo p1)
	{
		if (p1 != null)
		{
			_0024eJc(p1);
			if (p1._0024kMb(m_compBasicCtxBase._0024qkD()))
			{
				_0024dJc();
			}
		}
	}

	public IEnumerable<SouShenPVPBattleReportInfo> _0024GCD()
	{
		SouShenGuildHallInfo souShenGuildHallInfo = _0024mfb._0024BjE();
		if (souShenGuildHallInfo == null || souShenGuildHallInfo.PVPInfo == null)
		{
			yield break;
		}
		foreach (SouShenPVPBattleReportInfo battleReport in souShenGuildHallInfo.PVPInfo.BattleReports)
		{
			yield return battleReport;
		}
	}

	public void _0024hCD(SouShenCardPoolInfo p1, int p2, List<int> p3, List<int> p4, int p5)
	{
		_0024mfb._0024HgD(p1);
		ConfigDataSouShenSelectCardPoolInfo configDataSouShenSelectCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSelectCardPoolInfo(p1.Id);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataSouShenSelectCardPoolInfo.Ticket);
		int p6 = configDataSouShenSelectCardPoolInfo.TicketNum * p2;
		_0024Mfb._0024OiD(configDataItemInfo.ItemType, configDataItemInfo.ID, p6, GameFunctionType.GameFunctionType_SouShenSelectCard);
		foreach (int item2 in p4)
		{
			p3.Remove(item2);
		}
		foreach (int item3 in p3)
		{
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(item3);
			_0024mfb._0024JjE(item3, configDataSouShenCardInfo.CardType, 1);
			_0024qjc(item3, 1, 4);
		}
		if (p5 > 0)
		{
			ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(ConfigDataSouShenConstInfo.ConstValue.DecomposeItemId);
			BagItem item = new BagItem(configDataItemInfo2.ItemType, configDataItemInfo2.ID, p5);
			_0024Mfb._0024Rud(new List<BagItem> { item }, GameFunctionType.GameFunctionType_SouShenSelectCard);
		}
	}

	public void _0024HCD(int p1)
	{
		_0024JJc(p1);
	}

	public void _0024iCD(int p1)
	{
		_0024mfb._0024ZjE(p1);
	}

	public IEnumerable<ConfigDataSouShenSelectCardPoolInfo> _0024ICD()
	{
		List<ConfigDataSouShenSelectCardPoolInfo> list = new List<ConfigDataSouShenSelectCardPoolInfo>();
		list.AddRange(ConfigDataSouShenSelectCardPoolInfo.s_normalCardPools);
		foreach (KeyValuePair<int, ConfigDataSouShenSelectCardPoolInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSouShenSelectCardPoolInfo())
		{
			ConfigDataSouShenSelectCardPoolInfo value = item.Value;
			if (value.PoolType == SouShenSelectCardPoolType.SouShenSelectCardPoolType_Activity && _0024NJc(value.ID))
			{
				list.Add(value);
			}
		}
		return list;
	}

	public bool _0024jCD()
	{
		return _0024kJc() >= ConfigDataSouShenConstInfo.ConstValue.ActiveTaskMax;
	}

	public int _0024JCD()
	{
		return _0024kJc();
	}

	public int _0024kCD()
	{
		return _0024mfb._0024yjE().ActiveNumWhenGetReward;
	}
}
