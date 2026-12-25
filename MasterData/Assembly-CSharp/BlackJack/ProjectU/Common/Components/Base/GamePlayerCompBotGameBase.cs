using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompBotGameBase : GamePlayerCompBase, IGamePlayerCompBotGameBase, IGamePlayerComp, IGamePlayerBotGameBase, ICustomizedFaBaoProviderForBattle, IGameEventPipeListener
{
	private IBotGameDataContainerBase _0024PIb;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompEventPipeBase m_compPipeBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompOperationalActivityBase m_compActivityBase;

	protected IGamePlayerCompConditionBase m_compConditionBase;

	protected IGamePlayerCompEquipSeparatorBase m_compEquipSeparatorBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IOperateLog m_operateLog;

	protected GamePlayerCompBotGameBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "BotGame";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024PIb = _0024NrB()._0024tRd();
		m_compBagBase = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_compPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compConditionBase = _0024NrB()._0024aQD<IGamePlayerCompConditionBase>("Condition");
		m_compEquipSeparatorBase = _0024NrB()._0024aQD<IGamePlayerCompEquipSeparatorBase>("EquipSeparator");
		m_compBattleBase = _0024NrB()._0024aQD<IGamePlayerCompBattleBase>("Battle");
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		m_compPipeBase._0024RtD(this);
		m_compActivityBase.EventOnOperationalActivityStarted += (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_BotGame)
			{
				BotGameGSEntryInfo botGameGSEntryInfo = _0024YNB();
				if (botGameGSEntryInfo != null)
				{
					_0024OrB("init entry:{0} when activity start", botGameGSEntryInfo.EntryId);
				}
				else
				{
					_0024OrB("init entry failed when activity:{0} start", p1._0024eke());
				}
			}
		};
		m_compBattleBase._0024Mld(this);
		return true;
	}

	public override bool _0024Mwd()
	{
		if (!base._0024Mwd())
		{
			return false;
		}
		return true;
	}

	public override void _0024Bxd()
	{
		base._0024Bxd();
		if (m_compPipeBase != null)
		{
			m_compPipeBase._0024stD(this);
		}
		if (m_compActivityBase == null)
		{
			return;
		}
		m_compActivityBase.EventOnOperationalActivityStarted -= (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_BotGame)
			{
				BotGameGSEntryInfo botGameGSEntryInfo = _0024YNB();
				if (botGameGSEntryInfo != null)
				{
					_0024OrB("init entry:{0} when activity start", botGameGSEntryInfo.EntryId);
				}
				else
				{
					_0024OrB("init entry failed when activity:{0} start", p1._0024eke());
				}
			}
		};
	}

	public int _0024TlD()
	{
		return ConfigDataLoader.Instance.BotGameGetCurEntry(m_compBasicCtxBase._0024PUd())?.ID ?? 0;
	}

	public List<CharSimplestInfo> _0024ulD(List<int> p1)
	{
		List<CharSimplestInfo> list = new List<CharSimplestInfo>();
		BotGameGSEntryInfo botGameGSEntryInfo = _0024YNB();
		if (botGameGSEntryInfo == null || botGameGSEntryInfo.Conf == null)
		{
			return list;
		}
		foreach (int item in p1)
		{
			IStaticActor staticActor = m_compEquipSeparatorBase._0024ItD(botGameGSEntryInfo.Conf.ESType, item);
			if (staticActor != null)
			{
				list.Add(staticActor._0024PMD());
			}
		}
		return list;
	}

	public List<CharInstanceInfo> _0024UlD()
	{
		List<CharInstanceInfo> list = new List<CharInstanceInfo>();
		BotGameGSEntryInfo botGameGSEntryInfo = _0024YNB();
		if (botGameGSEntryInfo == null || botGameGSEntryInfo.Conf == null || botGameGSEntryInfo.DisplayInfo == null)
		{
			return list;
		}
		foreach (CharSimplestInfo formationPosInfo in botGameGSEntryInfo.DisplayInfo.FormationPosInfos)
		{
			IStaticActor staticActor = m_compEquipSeparatorBase._0024ItD(botGameGSEntryInfo.Conf.ESType, formationPosInfo.CharId);
			if (staticActor != null)
			{
				CharInstanceInfo charInstanceInfo = staticActor._0024OMD();
				charInstanceInfo.SourceFrom = CharInstanceSourceFrom.SourceFrom_BotGame;
				list.Add(charInstanceInfo);
			}
		}
		return list;
	}

	public bool _0024vlD(List<int> p1, out int p2)
	{
		p2 = 0;
		HashSet<int> hashSet = new HashSet<int>(p1);
		if (p1.Count != hashSet.Count)
		{
			p2 = -33;
			return false;
		}
		ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.BotGameGetCurEntry(m_compBasicCtxBase._0024PUd());
		if (configDataBotGameEntryInfo == null)
		{
			p2 = 15401;
			return false;
		}
		BotGameGSEntryInfo botGameGSEntryInfo = _0024YNB();
		if (botGameGSEntryInfo._0024zFb(m_compBasicCtxBase._0024PUd()) != BotGameSeasonStage.MatchStage)
		{
			p2 = 15403;
			return false;
		}
		if (botGameGSEntryInfo.IsJoin)
		{
			p2 = 15402;
			return false;
		}
		if (p1.Count != configDataBotGameEntryInfo.AttackFomationNum)
		{
			p2 = -33;
			return false;
		}
		foreach (int item in p1)
		{
			if (m_compEquipSeparatorBase._0024ItD(configDataBotGameEntryInfo.ESType, item) == null)
			{
				p2 = -33;
				return false;
			}
		}
		if (configDataBotGameEntryInfo.IsOldWorld())
		{
			foreach (int item2 in p1)
			{
				if (!configDataBotGameEntryInfo.IsCharAllowed(item2))
				{
					p2 = 15427;
					return false;
				}
			}
		}
		if (!m_compConditionBase._0024cQD(configDataBotGameEntryInfo.JoinConditions, out p2))
		{
			return false;
		}
		return true;
	}

	public bool _0024VlD(List<int> p1, out int p2)
	{
		p2 = 0;
		HashSet<int> hashSet = new HashSet<int>(p1);
		if (p1.Count != hashSet.Count)
		{
			p2 = -33;
			return false;
		}
		BotGameGSEntryInfo botGameGSEntryInfo = _0024YNB();
		if (botGameGSEntryInfo == null)
		{
			p2 = 15401;
			return false;
		}
		if (botGameGSEntryInfo._0024zFb(m_compBasicCtxBase._0024PUd()) != BotGameSeasonStage.MatchStage)
		{
			p2 = 15403;
			return false;
		}
		if (!botGameGSEntryInfo.IsJoin)
		{
			p2 = 15405;
			return false;
		}
		if (p1.Count != botGameGSEntryInfo.Conf.AttackFomationNum)
		{
			p2 = -33;
			return false;
		}
		foreach (int item in p1)
		{
			if (m_compEquipSeparatorBase._0024ItD(botGameGSEntryInfo.Conf.ESType, item) == null)
			{
				p2 = -33;
				return false;
			}
		}
		if (botGameGSEntryInfo.Conf.IsOldWorld())
		{
			foreach (int item2 in p1)
			{
				if (!botGameGSEntryInfo.Conf.IsCharAllowed(item2))
				{
					p2 = 15427;
					return false;
				}
			}
		}
		return true;
	}

	public bool _0024wlD(int p1, bool p2, out int p3)
	{
		p3 = 0;
		if (p1 <= 0)
		{
			p3 = -33;
			return false;
		}
		BotGameGSEntryInfo botGameGSEntryInfo = _0024YNB();
		if (botGameGSEntryInfo == null)
		{
			p3 = 15401;
			return false;
		}
		if (botGameGSEntryInfo._0024zFb(m_compBasicCtxBase._0024PUd()) != BotGameSeasonStage.MatchStage)
		{
			p3 = 15403;
			return false;
		}
		if (p2)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(botGameGSEntryInfo.Conf.BotPointId);
			if (configDataItemInfo == null || !m_compBagBase._0024YiD(configDataItemInfo.ItemType, configDataItemInfo.ID, p1))
			{
				p3 = 15407;
				return false;
			}
		}
		return true;
	}

	public BotGameGSEntryInfo _0024WlD()
	{
		return _0024YNB();
	}

	public void _0024xlD(BotGameSeasonRedisInfo p1)
	{
		_0024PIb._0024BVe(p1);
	}

	public BotGameSeasonRedisInfo _0024XlD()
	{
		return _0024PIb._0024cVe();
	}

	public void _0024ylD(BotGameBottedInfo p1)
	{
		_0024PIb._0024AVe(p1);
	}

	public BotGameBottedInfo _0024YlD()
	{
		return _0024PIb._0024bVe();
	}

	public bool _0024zlD(int p1, out int p2)
	{
		p2 = 0;
		BotGameGSEntryInfo botGameGSEntryInfo = _0024YNB();
		if (botGameGSEntryInfo == null)
		{
			p2 = 15401;
			return false;
		}
		BotGameSeasonRedisInfo botGameSeasonRedisInfo = _0024PIb._0024cVe();
		if (botGameSeasonRedisInfo == null)
		{
			p2 = 15401;
			return false;
		}
		if (botGameGSEntryInfo._0024zFb(m_compBasicCtxBase._0024PUd()) != BotGameSeasonStage.MatchStage)
		{
			p2 = 15403;
			return false;
		}
		if (botGameGSEntryInfo.MissionRewardGet.TryGetValue(p1, out var value) & value)
		{
			p2 = 15412;
			return false;
		}
		if (!botGameSeasonRedisInfo.GlobalMissionInfs.TryGetValue(p1, out var value2))
		{
			p2 = 15410;
			return false;
		}
		if (!value2.IsComplete)
		{
			p2 = 15411;
			return false;
		}
		if (m_compBagBase._0024TiD())
		{
			p2 = 3001;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataBotGameMissionInfo(p1) == null)
		{
			p2 = 3101;
			return false;
		}
		return true;
	}

	public bool _0024ZlD(out int p1)
	{
		p1 = 0;
		BotGameGSEntryInfo botGameGSEntryInfo = _0024YNB();
		if (botGameGSEntryInfo == null)
		{
			p1 = 15401;
			return false;
		}
		if (!botGameGSEntryInfo.IsJoin)
		{
			p1 = 15405;
			return false;
		}
		if (botGameGSEntryInfo._0024zFb(m_compBasicCtxBase._0024PUd()) != BotGameSeasonStage.BattleStage)
		{
			p1 = 15413;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024cbe())
		{
			p1 = 8946;
			return false;
		}
		return true;
	}

	protected void _0024tNB()
	{
		BotGameGSEntryInfo botGameGSEntryInfo = _0024YNB();
		if (botGameGSEntryInfo != null && botGameGSEntryInfo.Conf != null)
		{
			BattleType botGameBattleType = botGameGSEntryInfo.Conf.GetBotGameBattleType();
			m_compBattleBase._0024LKd(botGameBattleType, botGameGSEntryInfo.Conf.ID, botGameGSEntryInfo.Conf.BattleSceneId);
			m_operateLog.OutputFightOperateLog(botGameGSEntryInfo.Conf.BattleSceneId, botGameBattleType, BattleControlType.BattleControlType_Mone, BattleResult.Start);
		}
	}

	protected void _0024TNB(int p1, ulong p2, BattleRecord p3, BattleResultStatInfo p4)
	{
		BotGameGSEntryInfo botGameGSEntryInfo = _0024YNB();
		if (botGameGSEntryInfo != null && botGameGSEntryInfo.Conf != null)
		{
			_0024PIb._0024zve(botGameGSEntryInfo.EntryId, p1, p2);
			BattleType botGameBattleType = botGameGSEntryInfo.Conf.GetBotGameBattleType();
			m_compBattleBase._0024Eld(botGameBattleType, p3, p4._0024Sfb());
			Dictionary<string, object> dictionary = p3._0024jfb();
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, object>();
			}
			dictionary.set_Item("damage", (object)p1);
			string p5 = JsonConvert.SerializeObject(dictionary);
			m_operateLog.OutputFightOperateLog(p3.m_battleSceneId, botGameBattleType, p3.m_controlTypes.get_Item(0), BattleResult.Win, p3, p4._0024Sfb(), null, null, p5);
			m_compBattleBase._0024rKd();
		}
	}

	public bool _0024aLD(int p1, out int p2)
	{
		p2 = 0;
		BotGameGSEntryInfo botGameGSEntryInfo = _0024YNB();
		if (botGameGSEntryInfo == null || botGameGSEntryInfo.Conf == null)
		{
			p2 = 15401;
			return false;
		}
		if (botGameGSEntryInfo.Conf.GetBattleRewardByScore(p1) == null)
		{
			p2 = -33;
			return false;
		}
		BotGameBottedInfo botGameBottedInfo = _0024PIb._0024bVe();
		if (Math.Max(botGameGSEntryInfo.HisBattleScore, botGameBottedInfo?.BeBottedScoreMax ?? 0) < p1)
		{
			p2 = 15414;
			return false;
		}
		if (p1 <= botGameGSEntryInfo.BattleRewardScore)
		{
			p2 = 15415;
			return false;
		}
		if (m_compBagBase._0024TiD())
		{
			p2 = 3001;
			return false;
		}
		return true;
	}

	protected void _0024uNB(int p1)
	{
		BotGameGSEntryInfo botGameGSEntryInfo = _0024YNB();
		if (botGameGSEntryInfo != null)
		{
			_0024PIb._0024aVe(botGameGSEntryInfo.EntryId, p1);
		}
	}

	public bool _0024ALD(int p1, out int p2)
	{
		p2 = 0;
		BotGameGSEntryInfo botGameGSEntryInfo = _0024YNB();
		if (botGameGSEntryInfo == null)
		{
			p2 = 15401;
			return false;
		}
		BotGameSeasonRedisInfo botGameSeasonRedisInfo = _0024PIb._0024cVe();
		if (botGameSeasonRedisInfo == null)
		{
			p2 = 15401;
			return false;
		}
		BotGameSeasonStage botGameSeasonStage = botGameGSEntryInfo._0024zFb(m_compBasicCtxBase._0024PUd());
		if (botGameSeasonStage != BotGameSeasonStage.BattleStage && botGameSeasonStage != BotGameSeasonStage.RewardStage)
		{
			p2 = 15416;
			return false;
		}
		if (botGameGSEntryInfo.BattleMissionRewardGet.TryGetValue(p1, out var value) & value)
		{
			p2 = 15419;
			return false;
		}
		if (!botGameSeasonRedisInfo.BattleMissionInfos.TryGetValue(p1, out var value2))
		{
			p2 = 15417;
			return false;
		}
		if (!value2.IsComplete)
		{
			p2 = 15418;
			return false;
		}
		if (m_compBagBase._0024TiD())
		{
			p2 = 3001;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataBotGameBattleMissionInfo(p1) == null)
		{
			p2 = 3101;
			return false;
		}
		return true;
	}

	public bool _0024bLD(out int p1)
	{
		p1 = 0;
		BotGameGSEntryInfo botGameGSEntryInfo = _0024YNB();
		if (botGameGSEntryInfo == null)
		{
			p1 = 15401;
			return false;
		}
		if (botGameGSEntryInfo._0024zFb(m_compBasicCtxBase._0024PUd()) != BotGameSeasonStage.RewardStage)
		{
			p1 = 15421;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024cbe())
		{
			p1 = 8946;
			return false;
		}
		return true;
	}

	protected void _0024UNB()
	{
		BotGameGSEntryInfo botGameGSEntryInfo = _0024YNB();
		if (botGameGSEntryInfo != null && botGameGSEntryInfo.Conf != null)
		{
			BattleType botGameRewardBattleType = botGameGSEntryInfo.Conf.GetBotGameRewardBattleType();
			m_compBattleBase._0024LKd(botGameRewardBattleType, botGameGSEntryInfo.Conf.ID, botGameGSEntryInfo.Conf.RewardBattleSceneId);
			m_operateLog.OutputFightOperateLog(botGameGSEntryInfo.Conf.RewardBattleSceneId, botGameRewardBattleType, BattleControlType.BattleControlType_Mone, BattleResult.Start);
		}
	}

	protected void _0024vNB(int p1, BattleRecord p2, BattleResultStatInfo p3)
	{
		BotGameGSEntryInfo botGameGSEntryInfo = _0024YNB();
		if (botGameGSEntryInfo != null && botGameGSEntryInfo.Conf != null)
		{
			_0024PIb._0024Zve(botGameGSEntryInfo.EntryId, p1);
			BattleType botGameRewardBattleType = botGameGSEntryInfo.Conf.GetBotGameRewardBattleType();
			m_compBattleBase._0024Eld(botGameRewardBattleType, p2, p3._0024Sfb());
			Dictionary<string, object> dictionary = p2._0024jfb();
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, object>();
			}
			dictionary.set_Item("damage", (object)p1);
			string p4 = JsonConvert.SerializeObject(dictionary);
			m_operateLog.OutputFightOperateLog(p2.m_battleSceneId, botGameRewardBattleType, p2.m_controlTypes.get_Item(0), BattleResult.Win, p2, p3._0024Sfb(), null, null, p4);
			m_compBattleBase._0024rKd();
		}
	}

	public void _0024BLD(BotGameAidLogInfo p1)
	{
		if (p1 != null)
		{
			int nextAidLogIndex = ConfigDataBotGameBattleHelperSetupInfo.Setup.GetNextAidLogIndex(_0024PIb.NextAidLogIndex);
			if (_0024PIb._0024dVe() == ConfigDataBotGameBattleHelperSetupInfo.Setup.AidLogMax)
			{
				_0024PIb._0024DVe(_0024PIb.NextAidLogIndex, p1);
			}
			else
			{
				_0024PIb._0024eVe(p1);
			}
			_0024PIb.NextAidLogIndex = nextAidLogIndex;
		}
	}

	public List<BotGameAidLogInfo> _0024cLD()
	{
		return _0024PIb._0024fVe();
	}

	public IEnumerable<IStaticActor> _0024CLD(int p1)
	{
		ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(p1);
		if (configDataBotGameEntryInfo == null)
		{
			yield break;
		}
		BattleType battleType = m_compBattleBase._0024kKd();
		if (battleType == BattleType.BattleType_BotGameReward || battleType == BattleType.BattleType_BotGameRewardOldWorld)
		{
			foreach (IStaticActor item in m_compEquipSeparatorBase._0024KtD(configDataBotGameEntryInfo.ESType))
			{
				if (battleType != BattleType.BattleType_BotGameRewardOldWorld || configDataBotGameEntryInfo.IsCharAllowed(item._0024IJC()))
				{
					yield return item;
				}
			}
			yield break;
		}
		BotGameGSEntryInfo botGameGSEntryInfo = _0024PIb._0024vve(p1);
		if (botGameGSEntryInfo == null || botGameGSEntryInfo.DisplayInfo == null)
		{
			yield break;
		}
		foreach (CharSimplestInfo formationPosInfo in botGameGSEntryInfo.DisplayInfo.FormationPosInfos)
		{
			IStaticActor staticActor = m_compEquipSeparatorBase._0024ItD(configDataBotGameEntryInfo.ESType, formationPosInfo.CharId);
			if (staticActor != null)
			{
				yield return staticActor;
			}
		}
	}

	public IStaticActor _0024dLD(int p1, int p2)
	{
		ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(p1);
		if (configDataBotGameEntryInfo == null)
		{
			return null;
		}
		BotGameGSEntryInfo botGameGSEntryInfo = _0024PIb._0024vve(p1);
		if (botGameGSEntryInfo == null || botGameGSEntryInfo.DisplayInfo == null)
		{
			return null;
		}
		foreach (CharSimplestInfo formationPosInfo in botGameGSEntryInfo.DisplayInfo.FormationPosInfos)
		{
			if (formationPosInfo.CharId == p2)
			{
				return m_compEquipSeparatorBase._0024ItD(configDataBotGameEntryInfo.ESType, formationPosInfo.CharId);
			}
		}
		return null;
	}

	private IEnumerable<BattleType> _0024DLD()
	{
		yield return BattleType.BattleType_BotGame;
		yield return BattleType.BattleType_BotGamePreview;
		yield return BattleType.BattleType_BotGameOldWorld;
		yield return BattleType.BattleType_BotGameReward;
		yield return BattleType.BattleType_BotGameRewardOldWorld;
	}

	IEnumerable<BattleType> ICustomizedFaBaoProviderForBattle._0024cLd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $DLD
		return this._0024DLD();
	}

	private bool _0024eLD(BattleType p1)
	{
		ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = _0024xNB(p1);
		if (configDataBotGameEntryInfo != null && configDataBotGameEntryInfo.BattleFaBaoIds != null)
		{
			return configDataBotGameEntryInfo.BattleFaBaoIds.Count > 0;
		}
		return false;
	}

	bool ICustomizedFaBaoProviderForBattle._0024CLd(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $eLD
		return this._0024eLD(p1);
	}

	private void _0024ELD(BattleType p1, PlayerTeamBattleFormationInfo p2)
	{
		if (p2 != null)
		{
			List<PlayerTeamBattleFormationInfo.FaBaoItem> list = _0024VNB(p1);
			if (list.Count != 0)
			{
				p2.m_fabaoItems.AddRange(list);
				p2.m_fabaoRuleId = _0024wNB(p1);
				p2.m_fabaoCarryId = _0024WNB(p1);
			}
		}
	}

	void ICustomizedFaBaoProviderForBattle._0024dLd(BattleType p1, PlayerTeamBattleFormationInfo p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ELD
		this._0024ELD(p1, p2);
	}

	private bool _0024fLD(BattleType p1, PlayerTeamBattleFormationInfo p2, out int p3)
	{
		p3 = 0;
		List<PlayerTeamBattleFormationInfo.FaBaoItem> list = _0024VNB(p1);
		if (list.Count == 0)
		{
			return true;
		}
		if (p2 == null || p2.m_fabaoItems == null || p2.m_fabaoItems.Count != list.Count)
		{
			p3 = 13884;
			return false;
		}
		for (int i = 0; i < list.Count; i++)
		{
			PlayerTeamBattleFormationInfo.FaBaoItem faBaoItem = list.get_Item(i);
			PlayerTeamBattleFormationInfo.FaBaoItem faBaoItem2 = p2.m_fabaoItems.get_Item(i);
			if (faBaoItem == null || faBaoItem2 == null || faBaoItem.m_faBaoInstanceInfo == null || faBaoItem2.m_faBaoInstanceInfo == null || faBaoItem.m_slotId != faBaoItem2.m_slotId || !faBaoItem2.m_faBaoInstanceInfo.Equals(faBaoItem.m_faBaoInstanceInfo))
			{
				p3 = 13884;
				return false;
			}
		}
		if (p2.m_fabaoRuleId != _0024wNB(p1) || p2.m_fabaoCarryId != _0024WNB(p1) || p2.m_fabaoAttachEnergyId != 0 || (p2.m_fabaoCustomized != null && p2.m_fabaoCustomized.Count > 0))
		{
			p3 = 13884;
			return false;
		}
		return true;
	}

	bool ICustomizedFaBaoProviderForBattle._0024DLd(BattleType p1, PlayerTeamBattleFormationInfo p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fLD
		return this._0024fLD(p1, p2, out p3);
	}

	private List<PlayerTeamBattleFormationInfo.FaBaoItem> _0024VNB(BattleType p1)
	{
		List<PlayerTeamBattleFormationInfo.FaBaoItem> list = new List<PlayerTeamBattleFormationInfo.FaBaoItem>();
		ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = _0024xNB(p1);
		if (configDataBotGameEntryInfo == null || configDataBotGameEntryInfo.BattleFaBaoIds == null || configDataBotGameEntryInfo.BattleFaBaoIds.Count == 0)
		{
			return list;
		}
		int num = 1;
		foreach (int battleFaBaoId in configDataBotGameEntryInfo.BattleFaBaoIds)
		{
			FaBaoInstanceInfo faBaoInstanceInfo = new FaBaoInstanceInfo(battleFaBaoId);
			faBaoInstanceInfo.CurLevel = new FaBaoLevelInfo
			{
				Level = 1
			};
			PlayerTeamBattleFormationInfo.FaBaoItem faBaoItem = new PlayerTeamBattleFormationInfo.FaBaoItem();
			faBaoItem.m_faBaoInstanceInfo = faBaoInstanceInfo;
			faBaoItem.m_slotId = num;
			list.Add(faBaoItem);
			num++;
		}
		return list;
	}

	private int _0024wNB(BattleType p1)
	{
		return _0024xNB(p1)?.BattleFaBaoRuleId ?? 0;
	}

	private int _0024WNB(BattleType p1)
	{
		return _0024xNB(p1)?.BattleFaBaoCarryId ?? 0;
	}

	private ConfigDataBotGameEntryInfo _0024xNB(BattleType p1)
	{
		if (!_0024XNB(p1))
		{
			return null;
		}
		int num = m_compBattleBase._0024KKd(0);
		if (num > 0)
		{
			return ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(num);
		}
		return _0024YNB()?.Conf;
	}

	private bool _0024XNB(BattleType p1)
	{
		if (p1 != BattleType.BattleType_BotGame && p1 != BattleType.BattleType_BotGamePreview && p1 != BattleType.BattleType_BotGameOldWorld && p1 != BattleType.BattleType_BotGameReward)
		{
			return p1 == BattleType.BattleType_BotGameRewardOldWorld;
		}
		return true;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
	}

	public virtual List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine> { GameEventIdDefine.CharacterStarUp };
	}

	public virtual void OnEvent(GameEvent p1)
	{
		if (p1.m_eventId != GameEventIdDefine.CharacterStarUp)
		{
			return;
		}
		GameEventDefault starUpEvent = p1 as GameEventDefault;
		BotGameGSEntryInfo botGameGSEntryInfo = _0024YNB();
		if (starUpEvent == null || botGameGSEntryInfo == null || !botGameGSEntryInfo.IsJoin || botGameGSEntryInfo.DisplayInfo == null)
		{
			return;
		}
		BotGameSeasonStage botGameSeasonStage = botGameGSEntryInfo._0024zFb(m_compBasicCtxBase._0024PUd());
		if (botGameSeasonStage == BotGameSeasonStage.MatchStage || botGameSeasonStage == BotGameSeasonStage.BattleStage)
		{
			CharSimplestInfo charSimplestInfo = botGameGSEntryInfo.DisplayInfo.FormationPosInfos.Find((CharSimplestInfo charSimplestInfo3) => charSimplestInfo3.CharId == starUpEvent.m_p1);
			if (charSimplestInfo != null && charSimplestInfo.Star != starUpEvent.m_p2)
			{
				List<CharSimplestInfo> list = new List<CharSimplestInfo>(botGameGSEntryInfo.DisplayInfo.FormationPosInfos);
				CharSimplestInfo charSimplestInfo2 = charSimplestInfo._0024IGb();
				charSimplestInfo2.Star = starUpEvent.m_p2;
				list.set_Item(list.IndexOf(charSimplestInfo), charSimplestInfo2);
				_0024PIb._0024xve(botGameGSEntryInfo.EntryId, list);
			}
		}
	}

	protected void _0024yNB(ILBOperationalActivityBase p1)
	{
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_BotGame)
		{
			BotGameGSEntryInfo botGameGSEntryInfo = _0024YNB();
			if (botGameGSEntryInfo != null)
			{
				_0024OrB("init entry:{0} when activity start", botGameGSEntryInfo.EntryId);
			}
			else
			{
				_0024OrB("init entry failed when activity:{0} start", p1._0024eke());
			}
		}
	}

	protected BotGameGSEntryInfo _0024YNB()
	{
		ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.BotGameGetCurEntry(m_compBasicCtxBase._0024PUd());
		if (configDataBotGameEntryInfo == null)
		{
			return null;
		}
		BotGameGSEntryInfo botGameGSEntryInfo = _0024PIb._0024vve(configDataBotGameEntryInfo.ID);
		if (botGameGSEntryInfo == null)
		{
			botGameGSEntryInfo = new BotGameGSEntryInfo(configDataBotGameEntryInfo.ID);
			botGameGSEntryInfo.DisplayInfo.UserId = m_compBasicCtxBase._0024qkD();
			botGameGSEntryInfo.MatchStartTime = configDataBotGameEntryInfo.SeasonStartTime;
			botGameGSEntryInfo.SeasonEndTime = configDataBotGameEntryInfo.SeasonEndTime;
			_0024PIb._0024Vve(botGameGSEntryInfo);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(botGameGSEntryInfo.Conf.BotPointId);
			if (configDataItemInfo != null)
			{
				m_compBagBase._0024oiD(configDataItemInfo.ItemType, configDataItemInfo.ID, botGameGSEntryInfo.Conf.InitBotPoints, GameFunctionType.GameFunctionType_BotGame);
			}
		}
		return botGameGSEntryInfo;
	}
}
