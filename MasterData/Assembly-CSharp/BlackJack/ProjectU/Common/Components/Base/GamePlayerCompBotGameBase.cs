using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompBotGameBase : GamePlayerCompBase, IGamePlayerCompBotGameBase, IGamePlayerComp, IGamePlayerBotGameBase, ICustomizedFaBaoProviderForBattle, IGameEventPipeListener
{
	private IBotGameDataContainerBase _0024Sgb;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompEventPipeBase m_compPipeBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompOperationalActivityBase m_compActivityBase;

	protected IGamePlayerCompConditionBase m_compConditionBase;

	protected IGamePlayerCompEquipSeparatorBase m_compEquipSeparatorBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IOperateLog m_operateLog;

	protected GamePlayerCompBotGameBase(IGamePlayerCompOwner _1)
		: base(_1)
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
		_0024Sgb = _0024kPB()._0024omd();
		m_compBagBase = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		m_compPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compConditionBase = _0024kPB()._0024ikD<IGamePlayerCompConditionBase>("Condition");
		m_compEquipSeparatorBase = _0024kPB()._0024ikD<IGamePlayerCompEquipSeparatorBase>("EquipSeparator");
		m_compBattleBase = _0024kPB()._0024ikD<IGamePlayerCompBattleBase>("Battle");
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		m_compPipeBase._0024ZMD(this);
		m_compActivityBase.EventOnOperationalActivityStarted += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_BotGame)
			{
				BotGameGSEntryInfo botGameGSEntryInfo = _0024rmB();
				if (botGameGSEntryInfo != null)
				{
					_0024lPB("init entry:{0} when activity start", botGameGSEntryInfo.EntryId);
				}
				else
				{
					_0024lPB("init entry failed when activity:{0} start", iLBOperationalActivityBase._0024dCe());
				}
			}
		};
		m_compBattleBase._0024iFd(this);
		return true;
	}

	public override bool _0024GQd()
	{
		if (!base._0024GQd())
		{
			return false;
		}
		return true;
	}

	public override void _0024Vrd()
	{
		base._0024Vrd();
		if (m_compPipeBase != null)
		{
			m_compPipeBase._0024anD(this);
		}
		if (m_compActivityBase == null)
		{
			return;
		}
		m_compActivityBase.EventOnOperationalActivityStarted -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_BotGame)
			{
				BotGameGSEntryInfo botGameGSEntryInfo = _0024rmB();
				if (botGameGSEntryInfo != null)
				{
					_0024lPB("init entry:{0} when activity start", botGameGSEntryInfo.EntryId);
				}
				else
				{
					_0024lPB("init entry failed when activity:{0} start", iLBOperationalActivityBase._0024dCe());
				}
			}
		};
	}

	public int _0024tfD()
	{
		return ConfigDataLoader.Instance.BotGameGetCurEntry(m_compBasicCtxBase._0024Jpd())?.ID ?? 0;
	}

	public List<CharSimplestInfo> _0024TfD(List<int> _1)
	{
		List<CharSimplestInfo> list = new List<CharSimplestInfo>();
		BotGameGSEntryInfo botGameGSEntryInfo = _0024rmB();
		if (botGameGSEntryInfo == null || botGameGSEntryInfo.Conf == null)
		{
			return list;
		}
		foreach (int item in _1)
		{
			IStaticActor staticActor = m_compEquipSeparatorBase._0024QMD(botGameGSEntryInfo.Conf.ESType, item);
			if (staticActor != null)
			{
				list.Add(staticActor._0024pGD());
			}
		}
		return list;
	}

	public List<CharInstanceInfo> _0024ufD()
	{
		List<CharInstanceInfo> list = new List<CharInstanceInfo>();
		BotGameGSEntryInfo botGameGSEntryInfo = _0024rmB();
		if (botGameGSEntryInfo == null || botGameGSEntryInfo.Conf == null || botGameGSEntryInfo.DisplayInfo == null)
		{
			return list;
		}
		foreach (CharSimplestInfo formationPosInfo in botGameGSEntryInfo.DisplayInfo.FormationPosInfos)
		{
			IStaticActor staticActor = m_compEquipSeparatorBase._0024QMD(botGameGSEntryInfo.Conf.ESType, formationPosInfo.CharId);
			if (staticActor != null)
			{
				CharInstanceInfo charInstanceInfo = staticActor._0024oGD();
				charInstanceInfo.SourceFrom = CharInstanceSourceFrom.SourceFrom_BotGame;
				list.Add(charInstanceInfo);
			}
		}
		return list;
	}

	public bool _0024UfD(List<int> _1, out int _1)
	{
		_1 = 0;
		HashSet<int> hashSet = new HashSet<int>(_1);
		if (_1.Count != hashSet.Count)
		{
			_1 = -33;
			return false;
		}
		ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.BotGameGetCurEntry(m_compBasicCtxBase._0024Jpd());
		if (configDataBotGameEntryInfo == null)
		{
			_1 = 15401;
			return false;
		}
		BotGameGSEntryInfo botGameGSEntryInfo = _0024rmB();
		if (botGameGSEntryInfo._0024Rfb(m_compBasicCtxBase._0024Jpd()) != BotGameSeasonStage.MatchStage)
		{
			_1 = 15403;
			return false;
		}
		if (botGameGSEntryInfo.IsJoin)
		{
			_1 = 15402;
			return false;
		}
		if (_1.Count != configDataBotGameEntryInfo.AttackFomationNum)
		{
			_1 = -33;
			return false;
		}
		foreach (int item in _1)
		{
			if (m_compEquipSeparatorBase._0024QMD(configDataBotGameEntryInfo.ESType, item) == null)
			{
				_1 = -33;
				return false;
			}
		}
		if (configDataBotGameEntryInfo.IsOldWorld())
		{
			foreach (int item2 in _1)
			{
				if (!configDataBotGameEntryInfo.IsCharAllowed(item2))
				{
					_1 = 15427;
					return false;
				}
			}
		}
		if (!m_compConditionBase._0024kkD(configDataBotGameEntryInfo.JoinConditions, out _1))
		{
			return false;
		}
		return true;
	}

	public bool _0024vfD(List<int> _1, out int _1)
	{
		_1 = 0;
		HashSet<int> hashSet = new HashSet<int>(_1);
		if (_1.Count != hashSet.Count)
		{
			_1 = -33;
			return false;
		}
		BotGameGSEntryInfo botGameGSEntryInfo = _0024rmB();
		if (botGameGSEntryInfo == null)
		{
			_1 = 15401;
			return false;
		}
		if (botGameGSEntryInfo._0024Rfb(m_compBasicCtxBase._0024Jpd()) != BotGameSeasonStage.MatchStage)
		{
			_1 = 15403;
			return false;
		}
		if (!botGameGSEntryInfo.IsJoin)
		{
			_1 = 15405;
			return false;
		}
		if (_1.Count != botGameGSEntryInfo.Conf.AttackFomationNum)
		{
			_1 = -33;
			return false;
		}
		foreach (int item in _1)
		{
			if (m_compEquipSeparatorBase._0024QMD(botGameGSEntryInfo.Conf.ESType, item) == null)
			{
				_1 = -33;
				return false;
			}
		}
		if (botGameGSEntryInfo.Conf.IsOldWorld())
		{
			foreach (int item2 in _1)
			{
				if (!botGameGSEntryInfo.Conf.IsCharAllowed(item2))
				{
					_1 = 15427;
					return false;
				}
			}
		}
		return true;
	}

	public bool _0024VfD(int _1, bool _1, out int _1)
	{
		_1 = 0;
		if (_1 <= 0)
		{
			_1 = -33;
			return false;
		}
		BotGameGSEntryInfo botGameGSEntryInfo = _0024rmB();
		if (botGameGSEntryInfo == null)
		{
			_1 = 15401;
			return false;
		}
		if (botGameGSEntryInfo._0024Rfb(m_compBasicCtxBase._0024Jpd()) != BotGameSeasonStage.MatchStage)
		{
			_1 = 15403;
			return false;
		}
		if (_1)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(botGameGSEntryInfo.Conf.BotPointId);
			if (configDataItemInfo == null || !m_compBagBase._0024ycD(configDataItemInfo.ItemType, configDataItemInfo.ID, _1))
			{
				_1 = 15407;
				return false;
			}
		}
		return true;
	}

	public BotGameGSEntryInfo _0024wfD()
	{
		return _0024rmB();
	}

	public void _0024WfD(BotGameSeasonRedisInfo _1)
	{
		_0024Sgb._0024SNe(_1);
	}

	public BotGameSeasonRedisInfo _0024xfD()
	{
		return _0024Sgb._0024tNe();
	}

	public void _0024XfD(BotGameBottedInfo _1)
	{
		_0024Sgb._0024RNe(_1);
	}

	public BotGameBottedInfo _0024yfD()
	{
		return _0024Sgb._0024sNe();
	}

	public bool _0024YfD(int _1, out int _1)
	{
		_1 = 0;
		BotGameGSEntryInfo botGameGSEntryInfo = _0024rmB();
		if (botGameGSEntryInfo == null)
		{
			_1 = 15401;
			return false;
		}
		BotGameSeasonRedisInfo botGameSeasonRedisInfo = _0024Sgb._0024tNe();
		if (botGameSeasonRedisInfo == null)
		{
			_1 = 15401;
			return false;
		}
		if (botGameGSEntryInfo._0024Rfb(m_compBasicCtxBase._0024Jpd()) != BotGameSeasonStage.MatchStage)
		{
			_1 = 15403;
			return false;
		}
		if (botGameGSEntryInfo.MissionRewardGet.TryGetValue(_1, out var value) & value)
		{
			_1 = 15412;
			return false;
		}
		if (!botGameSeasonRedisInfo.GlobalMissionInfs.TryGetValue(_1, out var value2))
		{
			_1 = 15410;
			return false;
		}
		if (!value2.IsComplete)
		{
			_1 = 15411;
			return false;
		}
		if (m_compBagBase._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataBotGameMissionInfo(_1) == null)
		{
			_1 = 3101;
			return false;
		}
		return true;
	}

	public bool _0024zfD(out int _1)
	{
		_1 = 0;
		BotGameGSEntryInfo botGameGSEntryInfo = _0024rmB();
		if (botGameGSEntryInfo == null)
		{
			_1 = 15401;
			return false;
		}
		if (!botGameGSEntryInfo.IsJoin)
		{
			_1 = 15405;
			return false;
		}
		if (botGameGSEntryInfo._0024Rfb(m_compBasicCtxBase._0024Jpd()) != BotGameSeasonStage.BattleStage)
		{
			_1 = 15413;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024IUD())
		{
			_1 = 8946;
			return false;
		}
		return true;
	}

	protected void _0024LmB()
	{
		BotGameGSEntryInfo botGameGSEntryInfo = _0024rmB();
		if (botGameGSEntryInfo != null && botGameGSEntryInfo.Conf != null)
		{
			BattleType botGameBattleType = botGameGSEntryInfo.Conf.GetBotGameBattleType();
			m_compBattleBase._0024Hfd(botGameBattleType, botGameGSEntryInfo.Conf.ID, botGameGSEntryInfo.Conf.BattleSceneId);
			m_operateLog.OutputFightOperateLog(botGameGSEntryInfo.Conf.BattleSceneId, botGameBattleType, BattleControlType.BattleControlType_Mone, BattleResult.Start);
		}
	}

	protected void _0024mmB(int _1, ulong _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		BotGameGSEntryInfo botGameGSEntryInfo = _0024rmB();
		if (botGameGSEntryInfo != null && botGameGSEntryInfo.Conf != null)
		{
			_0024Sgb._0024qNe(botGameGSEntryInfo.EntryId, _1, _1);
			BattleType botGameBattleType = botGameGSEntryInfo.Conf.GetBotGameBattleType();
			m_compBattleBase._0024aFd(botGameBattleType, _1, _1._0024lEb());
			Dictionary<string, object> dictionary = _1._0024BEb();
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, object>();
			}
			dictionary.set_Item("damage", (object)_1);
			string text = JsonConvert.SerializeObject(dictionary);
			m_operateLog.OutputFightOperateLog(_1.m_battleSceneId, botGameBattleType, _1.m_controlTypes.get_Item(0), BattleResult.Win, _1, _1._0024lEb(), null, null, text);
			m_compBattleBase._0024nfd();
		}
	}

	public bool _0024ZfD(int _1, out int _1)
	{
		_1 = 0;
		BotGameGSEntryInfo botGameGSEntryInfo = _0024rmB();
		if (botGameGSEntryInfo == null || botGameGSEntryInfo.Conf == null)
		{
			_1 = 15401;
			return false;
		}
		if (botGameGSEntryInfo.Conf.GetBattleRewardByScore(_1) == null)
		{
			_1 = -33;
			return false;
		}
		BotGameBottedInfo botGameBottedInfo = _0024Sgb._0024sNe();
		if (Math.Max(botGameGSEntryInfo.HisBattleScore, botGameBottedInfo?.BeBottedScoreMax ?? 0) < _1)
		{
			_1 = 15414;
			return false;
		}
		if (_1 <= botGameGSEntryInfo.BattleRewardScore)
		{
			_1 = 15415;
			return false;
		}
		if (m_compBagBase._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		return true;
	}

	protected void _0024MmB(int _1)
	{
		BotGameGSEntryInfo botGameGSEntryInfo = _0024rmB();
		if (botGameGSEntryInfo != null)
		{
			_0024Sgb._0024rNe(botGameGSEntryInfo.EntryId, _1);
		}
	}

	public bool _0024aFD(int _1, out int _1)
	{
		_1 = 0;
		BotGameGSEntryInfo botGameGSEntryInfo = _0024rmB();
		if (botGameGSEntryInfo == null)
		{
			_1 = 15401;
			return false;
		}
		BotGameSeasonRedisInfo botGameSeasonRedisInfo = _0024Sgb._0024tNe();
		if (botGameSeasonRedisInfo == null)
		{
			_1 = 15401;
			return false;
		}
		BotGameSeasonStage botGameSeasonStage = botGameGSEntryInfo._0024Rfb(m_compBasicCtxBase._0024Jpd());
		if (botGameSeasonStage != BotGameSeasonStage.BattleStage && botGameSeasonStage != BotGameSeasonStage.RewardStage)
		{
			_1 = 15416;
			return false;
		}
		if (botGameGSEntryInfo.BattleMissionRewardGet.TryGetValue(_1, out var value) & value)
		{
			_1 = 15419;
			return false;
		}
		if (!botGameSeasonRedisInfo.BattleMissionInfos.TryGetValue(_1, out var value2))
		{
			_1 = 15417;
			return false;
		}
		if (!value2.IsComplete)
		{
			_1 = 15418;
			return false;
		}
		if (m_compBagBase._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataBotGameBattleMissionInfo(_1) == null)
		{
			_1 = 3101;
			return false;
		}
		return true;
	}

	public bool _0024AFD(out int _1)
	{
		_1 = 0;
		BotGameGSEntryInfo botGameGSEntryInfo = _0024rmB();
		if (botGameGSEntryInfo == null)
		{
			_1 = 15401;
			return false;
		}
		if (botGameGSEntryInfo._0024Rfb(m_compBasicCtxBase._0024Jpd()) != BotGameSeasonStage.RewardStage)
		{
			_1 = 15421;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024IUD())
		{
			_1 = 8946;
			return false;
		}
		return true;
	}

	protected void _0024nmB()
	{
		BotGameGSEntryInfo botGameGSEntryInfo = _0024rmB();
		if (botGameGSEntryInfo != null && botGameGSEntryInfo.Conf != null)
		{
			BattleType botGameRewardBattleType = botGameGSEntryInfo.Conf.GetBotGameRewardBattleType();
			m_compBattleBase._0024Hfd(botGameRewardBattleType, botGameGSEntryInfo.Conf.ID, botGameGSEntryInfo.Conf.RewardBattleSceneId);
			m_operateLog.OutputFightOperateLog(botGameGSEntryInfo.Conf.RewardBattleSceneId, botGameRewardBattleType, BattleControlType.BattleControlType_Mone, BattleResult.Start);
		}
	}

	protected void _0024NmB(int _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		BotGameGSEntryInfo botGameGSEntryInfo = _0024rmB();
		if (botGameGSEntryInfo != null && botGameGSEntryInfo.Conf != null)
		{
			_0024Sgb._0024QNe(botGameGSEntryInfo.EntryId, _1);
			BattleType botGameRewardBattleType = botGameGSEntryInfo.Conf.GetBotGameRewardBattleType();
			m_compBattleBase._0024aFd(botGameRewardBattleType, _1, _1._0024lEb());
			Dictionary<string, object> dictionary = _1._0024BEb();
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, object>();
			}
			dictionary.set_Item("damage", (object)_1);
			string text = JsonConvert.SerializeObject(dictionary);
			m_operateLog.OutputFightOperateLog(_1.m_battleSceneId, botGameRewardBattleType, _1.m_controlTypes.get_Item(0), BattleResult.Win, _1, _1._0024lEb(), null, null, text);
			m_compBattleBase._0024nfd();
		}
	}

	public void _0024bFD(BotGameAidLogInfo _1)
	{
		if (_1 != null)
		{
			int nextAidLogIndex = ConfigDataBotGameBattleHelperSetupInfo.Setup.GetNextAidLogIndex(_0024Sgb.NextAidLogIndex);
			if (_0024Sgb._0024uNe() == ConfigDataBotGameBattleHelperSetupInfo.Setup.AidLogMax)
			{
				_0024Sgb._0024UNe(_0024Sgb.NextAidLogIndex, _1);
			}
			else
			{
				_0024Sgb._0024vNe(_1);
			}
			_0024Sgb.NextAidLogIndex = nextAidLogIndex;
		}
	}

	public List<BotGameAidLogInfo> _0024BFD()
	{
		return _0024Sgb._0024wNe();
	}

	public IEnumerable<IStaticActor> _0024cFD(int _1)
	{
		ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(_1);
		if (configDataBotGameEntryInfo == null)
		{
			yield break;
		}
		BattleType battleType = m_compBattleBase._0024gfd();
		if (battleType == BattleType.BattleType_BotGameReward || battleType == BattleType.BattleType_BotGameRewardOldWorld)
		{
			foreach (IStaticActor item in m_compEquipSeparatorBase._0024SMD(configDataBotGameEntryInfo.ESType))
			{
				if (battleType != BattleType.BattleType_BotGameRewardOldWorld || configDataBotGameEntryInfo.IsCharAllowed(item._0024QeC()))
				{
					yield return item;
				}
			}
			yield break;
		}
		BotGameGSEntryInfo botGameGSEntryInfo = _0024Sgb._0024mNe(_1);
		if (botGameGSEntryInfo == null || botGameGSEntryInfo.DisplayInfo == null)
		{
			yield break;
		}
		foreach (CharSimplestInfo formationPosInfo in botGameGSEntryInfo.DisplayInfo.FormationPosInfos)
		{
			IStaticActor staticActor = m_compEquipSeparatorBase._0024QMD(configDataBotGameEntryInfo.ESType, formationPosInfo.CharId);
			if (staticActor != null)
			{
				yield return staticActor;
			}
		}
	}

	public IStaticActor _0024CFD(int _1, int _1)
	{
		ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(_1);
		if (configDataBotGameEntryInfo == null)
		{
			return null;
		}
		BotGameGSEntryInfo botGameGSEntryInfo = _0024Sgb._0024mNe(_1);
		if (botGameGSEntryInfo == null || botGameGSEntryInfo.DisplayInfo == null)
		{
			return null;
		}
		foreach (CharSimplestInfo formationPosInfo in botGameGSEntryInfo.DisplayInfo.FormationPosInfos)
		{
			if (formationPosInfo.CharId == _1)
			{
				return m_compEquipSeparatorBase._0024QMD(configDataBotGameEntryInfo.ESType, formationPosInfo.CharId);
			}
		}
		return null;
	}

	private IEnumerable<BattleType> _0024dFD()
	{
		yield return BattleType.BattleType_BotGame;
		yield return BattleType.BattleType_BotGamePreview;
		yield return BattleType.BattleType_BotGameOldWorld;
		yield return BattleType.BattleType_BotGameReward;
		yield return BattleType.BattleType_BotGameRewardOldWorld;
	}

	IEnumerable<BattleType> ICustomizedFaBaoProviderForBattle._0024XFd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $dFD
		return this._0024dFD();
	}

	private bool _0024DFD(BattleType _1)
	{
		ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = _0024PmB(_1);
		if (configDataBotGameEntryInfo != null && configDataBotGameEntryInfo.BattleFaBaoIds != null)
		{
			return configDataBotGameEntryInfo.BattleFaBaoIds.Count > 0;
		}
		return false;
	}

	bool ICustomizedFaBaoProviderForBattle._0024yFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $DFD
		return this._0024DFD(_1);
	}

	private void _0024eFD(BattleType _1, PlayerTeamBattleFormationInfo _1)
	{
		if (_1 != null)
		{
			List<PlayerTeamBattleFormationInfo.FaBaoItem> list = _0024omB(_1);
			if (list.Count != 0)
			{
				_1.m_fabaoItems.AddRange(list);
				_1.m_fabaoRuleId = _0024OmB(_1);
				_1.m_fabaoCarryId = _0024pmB(_1);
			}
		}
	}

	void ICustomizedFaBaoProviderForBattle._0024YFd(BattleType _1, PlayerTeamBattleFormationInfo _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $eFD
		this._0024eFD(_1, _1);
	}

	private bool _0024EFD(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1)
	{
		_1 = 0;
		List<PlayerTeamBattleFormationInfo.FaBaoItem> list = _0024omB(_1);
		if (list.Count == 0)
		{
			return true;
		}
		if (_1 == null || _1.m_fabaoItems == null || _1.m_fabaoItems.Count != list.Count)
		{
			_1 = 13884;
			return false;
		}
		for (int i = 0; i < list.Count; i++)
		{
			PlayerTeamBattleFormationInfo.FaBaoItem faBaoItem = list.get_Item(i);
			PlayerTeamBattleFormationInfo.FaBaoItem faBaoItem2 = _1.m_fabaoItems.get_Item(i);
			if (faBaoItem == null || faBaoItem2 == null || faBaoItem.m_faBaoInstanceInfo == null || faBaoItem2.m_faBaoInstanceInfo == null || faBaoItem.m_slotId != faBaoItem2.m_slotId || !faBaoItem2.m_faBaoInstanceInfo.Equals(faBaoItem.m_faBaoInstanceInfo))
			{
				_1 = 13884;
				return false;
			}
		}
		if (_1.m_fabaoRuleId != _0024OmB(_1) || _1.m_fabaoCarryId != _0024pmB(_1) || _1.m_fabaoAttachEnergyId != 0 || (_1.m_fabaoCustomized != null && _1.m_fabaoCustomized.Count > 0))
		{
			_1 = 13884;
			return false;
		}
		return true;
	}

	bool ICustomizedFaBaoProviderForBattle._0024zFd(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $EFD
		return this._0024EFD(_1, _1, out _1);
	}

	private List<PlayerTeamBattleFormationInfo.FaBaoItem> _0024omB(BattleType _1)
	{
		List<PlayerTeamBattleFormationInfo.FaBaoItem> list = new List<PlayerTeamBattleFormationInfo.FaBaoItem>();
		ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = _0024PmB(_1);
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

	private int _0024OmB(BattleType _1)
	{
		return _0024PmB(_1)?.BattleFaBaoRuleId ?? 0;
	}

	private int _0024pmB(BattleType _1)
	{
		return _0024PmB(_1)?.BattleFaBaoCarryId ?? 0;
	}

	private ConfigDataBotGameEntryInfo _0024PmB(BattleType _1)
	{
		if (!_0024qmB(_1))
		{
			return null;
		}
		int num = m_compBattleBase._0024Gfd(0);
		if (num > 0)
		{
			return ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(num);
		}
		return _0024rmB()?.Conf;
	}

	private bool _0024qmB(BattleType _1)
	{
		if (_1 != BattleType.BattleType_BotGame && _1 != BattleType.BattleType_BotGamePreview && _1 != BattleType.BattleType_BotGameOldWorld && _1 != BattleType.BattleType_BotGameReward)
		{
			return _1 == BattleType.BattleType_BotGameRewardOldWorld;
		}
		return true;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(GetSupportEventIds());
	}

	public virtual List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine> { GameEventIdDefine.CharacterStarUp };
	}

	public virtual void OnEvent(GameEvent _1)
	{
		if (_1.m_eventId != GameEventIdDefine.CharacterStarUp)
		{
			return;
		}
		GameEventDefault starUpEvent = _1 as GameEventDefault;
		BotGameGSEntryInfo botGameGSEntryInfo = _0024rmB();
		if (starUpEvent == null || botGameGSEntryInfo == null || !botGameGSEntryInfo.IsJoin || botGameGSEntryInfo.DisplayInfo == null)
		{
			return;
		}
		BotGameSeasonStage botGameSeasonStage = botGameGSEntryInfo._0024Rfb(m_compBasicCtxBase._0024Jpd());
		if (botGameSeasonStage == BotGameSeasonStage.MatchStage || botGameSeasonStage == BotGameSeasonStage.BattleStage)
		{
			CharSimplestInfo charSimplestInfo = botGameGSEntryInfo.DisplayInfo.FormationPosInfos.Find((CharSimplestInfo charSimplestInfo3) => charSimplestInfo3.CharId == starUpEvent.m_p1);
			if (charSimplestInfo != null && charSimplestInfo.Star != starUpEvent.m_p2)
			{
				List<CharSimplestInfo> list = new List<CharSimplestInfo>(botGameGSEntryInfo.DisplayInfo.FormationPosInfos);
				CharSimplestInfo charSimplestInfo2 = charSimplestInfo._0024agb();
				charSimplestInfo2.Star = starUpEvent.m_p2;
				list.set_Item(list.IndexOf(charSimplestInfo), charSimplestInfo2);
				_0024Sgb._0024oNe(botGameGSEntryInfo.EntryId, list);
			}
		}
	}

	protected void _0024QmB(ILBOperationalActivityBase _1)
	{
		if (_1._0024eCe() == OperationalActivityType.OperationalActivityType_BotGame)
		{
			BotGameGSEntryInfo botGameGSEntryInfo = _0024rmB();
			if (botGameGSEntryInfo != null)
			{
				_0024lPB("init entry:{0} when activity start", botGameGSEntryInfo.EntryId);
			}
			else
			{
				_0024lPB("init entry failed when activity:{0} start", _1._0024dCe());
			}
		}
	}

	protected BotGameGSEntryInfo _0024rmB()
	{
		ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.BotGameGetCurEntry(m_compBasicCtxBase._0024Jpd());
		if (configDataBotGameEntryInfo == null)
		{
			return null;
		}
		BotGameGSEntryInfo botGameGSEntryInfo = _0024Sgb._0024mNe(configDataBotGameEntryInfo.ID);
		if (botGameGSEntryInfo == null)
		{
			botGameGSEntryInfo = new BotGameGSEntryInfo(configDataBotGameEntryInfo.ID);
			botGameGSEntryInfo.DisplayInfo.UserId = m_compBasicCtxBase._0024PeD();
			botGameGSEntryInfo.MatchStartTime = configDataBotGameEntryInfo.SeasonStartTime;
			botGameGSEntryInfo.SeasonEndTime = configDataBotGameEntryInfo.SeasonEndTime;
			_0024Sgb._0024MNe(botGameGSEntryInfo);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(botGameGSEntryInfo.Conf.BotPointId);
			if (configDataItemInfo != null)
			{
				m_compBagBase._0024NcD(configDataItemInfo.ItemType, configDataItemInfo.ID, botGameGSEntryInfo.Conf.InitBotPoints, GameFunctionType.GameFunctionType_BotGame);
			}
		}
		return botGameGSEntryInfo;
	}
}
