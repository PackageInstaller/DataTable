using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompCTriditionalStyleBase : GamePlayerCompBase, IGamePlayerCompCTriditionalStyleBase, IGamePlayerComp, IGamePlayerCTriditionalStyleBase, ICustomizedProviderForBattle
{
	private ICTriditionalStyleDataContainerBase _0024eGb;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompMissionBase m_compMissionBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompEventPipeBase m_compPipeBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IOperateLog m_operateLog;

	protected GamePlayerCompCTriditionalStyleBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "CTriditionalStyle";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024eGb = _0024kPB()._0024Nmd();
		m_compCharacterBase = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_compBagBase = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		m_compPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compBattleBase = _0024kPB()._0024ikD<GamePlayerCompBattleBase>("Battle");
		m_compFuncOpenBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compMissionBase = _0024kPB()._0024ikD<IGamePlayerCompMissionBase>("Mission");
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compOperationalActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		m_compOperationalActivityBase.EventOnOperationalActivityStarted += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_CTriditionalStyle)
			{
				_0024WMB(iLBOperationalActivityBase);
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_CTriditionalStyle)
			{
				_0024xMB(iLBOperationalActivityBase);
				ConfigDataCTriditionalStyleEntryInfo entryConfigByActivityId = ConfigDataCTriditionalStyleEntryInfo.GetEntryConfigByActivityId(iLBOperationalActivityBase._0024dCe());
				if (entryConfigByActivityId != null)
				{
					_0024NgD(entryConfigByActivityId.ID);
				}
			}
		};
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		m_compBattleBase._0024gFd(this);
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
		if (m_compOperationalActivityBase == null)
		{
			return;
		}
		m_compOperationalActivityBase.EventOnOperationalActivityStarted -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_CTriditionalStyle)
			{
				_0024WMB(iLBOperationalActivityBase);
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_CTriditionalStyle)
			{
				_0024xMB(iLBOperationalActivityBase);
				ConfigDataCTriditionalStyleEntryInfo entryConfigByActivityId = ConfigDataCTriditionalStyleEntryInfo.GetEntryConfigByActivityId(iLBOperationalActivityBase._0024dCe());
				if (entryConfigByActivityId != null)
				{
					_0024NgD(entryConfigByActivityId.ID);
				}
			}
		};
	}

	public ConfigDataCTriditionalStyleEntryInfo _0024DgD()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024FTD(OperationalActivityType.OperationalActivityType_CTriditionalStyle);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024hCe(m_compBasicCtxBase._0024Jpd()))
		{
			return null;
		}
		return ConfigDataCTriditionalStyleEntryInfo.GetEntryConfigByActivityId(iLBOperationalActivityBase._0024dCe());
	}

	public CTriditionalStyleEntryInfo _0024egD(int _1)
	{
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024eGb._0024koe(_1);
		if (cTriditionalStyleEntryInfo == null)
		{
			if (!_0024rMB(_1, out var _))
			{
				return cTriditionalStyleEntryInfo;
			}
			cTriditionalStyleEntryInfo = _0024eGb._0024koe(_1);
		}
		return cTriditionalStyleEntryInfo;
	}

	protected CTriditionalStyleEntryInfo _0024QMB()
	{
		ConfigDataCTriditionalStyleEntryInfo configDataCTriditionalStyleEntryInfo = _0024DgD();
		if (configDataCTriditionalStyleEntryInfo == null)
		{
			return null;
		}
		if (!_0024rMB(configDataCTriditionalStyleEntryInfo.ID, out var _))
		{
			return null;
		}
		return _0024eGb._0024koe(configDataCTriditionalStyleEntryInfo.ID);
	}

	protected bool _0024rMB(int _1, out int _1)
	{
		_1 = 0;
		ConfigDataCTriditionalStyleEntryInfo configDataCTriditionalStyleEntryInfo = _0024DgD();
		if (configDataCTriditionalStyleEntryInfo == null)
		{
			_1 = 6906;
			return false;
		}
		if (configDataCTriditionalStyleEntryInfo.ID != _1)
		{
			_1 = 15351;
			return false;
		}
		if (_0024eGb._0024koe(_1) == null)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024FTD(OperationalActivityType.OperationalActivityType_CTriditionalStyle);
			_0024RMB(configDataCTriditionalStyleEntryInfo, iLBOperationalActivityBase._0024FCe());
		}
		return true;
	}

	private void _0024RMB(ConfigDataCTriditionalStyleEntryInfo _1, DateTime _1)
	{
		int iD = _1.ID;
		if (_0024eGb._0024koe(iD) == null)
		{
			_0024eGb._0024loe(iD, _1);
		}
	}

	public bool _0024EgD(int _1, int _1, int _1, out int _1)
	{
		if (!_0024rMB(_1, out _1))
		{
			return false;
		}
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024eGb._0024koe(_1);
		ConfigDataCTriditionalStyleEntryInfo config = cTriditionalStyleEntryInfo.Config;
		if (!config.LevelIds.Contains(_1))
		{
			_1 = 15352;
			return false;
		}
		ConfigDataCTriditionalStyleLevelInfo configDataCTriditionalStyleLevelInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleLevelInfo(_1);
		if (configDataCTriditionalStyleLevelInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (configDataCTriditionalStyleLevelInfo.PreLevelId > 0 && (!cTriditionalStyleEntryInfo.LevelInfos.TryGetValue(configDataCTriditionalStyleLevelInfo.PreLevelId, out var value) || !value.FirstPass))
		{
			_1 = 15353;
			return false;
		}
		CTriditionalStyleLevelInfo cTriditionalStyleLevelInfo = _0024eGb._0024Loe(_1, _1, _1: false);
		if (cTriditionalStyleLevelInfo != null && !cTriditionalStyleLevelInfo.FirstPass && m_compBagBase._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		if (config.IsExtMode() && !configDataCTriditionalStyleLevelInfo.GetInitSecretItemBufs().Contains(_1))
		{
			_1 = 15355;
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

	protected void _0024sMB(int _1, int _1, int _1)
	{
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024eGb._0024koe(_1);
		if (cTriditionalStyleEntryInfo != null && cTriditionalStyleEntryInfo.Config != null)
		{
			ConfigDataCTriditionalStyleLevelInfo configDataCTriditionalStyleLevelInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleLevelInfo(_1);
			if (configDataCTriditionalStyleLevelInfo != null)
			{
				int battleSceneId = configDataCTriditionalStyleLevelInfo.BattleSceneId;
				m_compBattleBase._0024Hfd(BattleType.BattleType_CTriditionalStyle, _1, _1, battleSceneId, _1);
				m_operateLog.OutputFightOperateLog(battleSceneId, BattleType.BattleType_CTriditionalStyle, BattleControlType.BattleControlType_Mone, BattleResult.Start);
			}
		}
	}

	protected int _0024SMB()
	{
		return m_compBattleBase._0024Gfd(2);
	}

	public int _0024fgD()
	{
		return m_compBattleBase._0024Gfd(0);
	}

	public int _0024FgD()
	{
		return m_compBattleBase._0024Gfd(1);
	}

	protected void _0024tMB(int _1, int _1, int _1, int _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024eGb._0024koe(_1);
		if (cTriditionalStyleEntryInfo == null)
		{
			return;
		}
		_0024eGb._0024moe(_1, _1);
		int num = _0024TMB(_1);
		if (ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleLevelInfo(_1).LevelType == CTriditionalStyleLevelType.CTriditionalStyleLevelType_Infinity)
		{
			if (cTriditionalStyleEntryInfo.Config.IsExtMode())
			{
				_0024eGb._0024Noe(_1, 0, _1);
				if (num > 0)
				{
					_0024eGb._0024Noe(_1, num, _1);
				}
			}
			else
			{
				_0024eGb._0024Moe(_1, _1);
			}
		}
		Dictionary<int, int> dictionary = _0024uMB(_1);
		_0024eGb._0024noe(_1, _1, dictionary);
		foreach (int completedAchievementId in _1.m_completedAchievementIds)
		{
			if (!m_compBattleBase._0024ufd(completedAchievementId))
			{
				m_compBattleBase._0024Ufd(completedAchievementId);
			}
		}
		m_compBattleBase._0024aFd(BattleType.BattleType_CTriditionalStyle, _1, _1._0024lEb());
		m_compPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.CTriditionalStyleFinished, _1, _1, num));
		Dictionary<string, object> dictionary2 = _1._0024BEb();
		if (dictionary2 == null)
		{
			dictionary2 = new Dictionary<string, object>();
		}
		string text = JsonConvert.SerializeObject(dictionary2);
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_CTriditionalStyle, _1.m_controlTypes.get_Item(0), BattleResult.Win, _1, _1._0024lEb(), null, null, text);
		m_compBattleBase._0024nfd();
	}

	protected int _0024TMB(BattleRecord _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		return _1.m_playerFormationList.Find((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo) => playerTeamBattleFormationInfo.m_playerCtxKey == m_compBasicCtxBase._0024PeD())?.m_members.Count ?? 0;
	}

	protected Dictionary<int, int> _0024uMB(BattleResultStatInfo _1)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		if (_1.m_cTriditionalStyleStatisticsInfo != null)
		{
			dictionary.set_Item(1, _1.m_cTriditionalStyleStatisticsInfo.TotalWave);
			dictionary.set_Item(2, _1.m_cTriditionalStyleStatisticsInfo.ExploreLevel);
			dictionary.set_Item(3, _1.m_cTriditionalStyleStatisticsInfo.WeaponBufNum);
			dictionary.set_Item(4, _1.m_cTriditionalStyleStatisticsInfo.SecretItemBufNum);
			dictionary.set_Item(5, _1.m_cTriditionalStyleStatisticsInfo.HighLevelBufNum);
			dictionary.set_Item(6, _1.m_cTriditionalStyleStatisticsInfo.WeaponBufNum + _1.m_cTriditionalStyleStatisticsInfo.SecretItemBufNum + _1.m_cTriditionalStyleStatisticsInfo.HighLevelBufNum);
		}
		return dictionary;
	}

	public bool _0024ggD(int _1, int _1, int _1, int _1)
	{
		if (_0024eGb._0024koe(_1) == null || _1 <= 0)
		{
			return false;
		}
		CTriditionalStyleLevelInfo cTriditionalStyleLevelInfo = _0024eGb._0024Loe(_1, _1, _1: false);
		if (cTriditionalStyleLevelInfo == null || !cTriditionalStyleLevelInfo.FirstPass)
		{
			return false;
		}
		int value = 0;
		cTriditionalStyleLevelInfo.HisTopProps.TryGetValue(_1, out value);
		return value >= _1;
	}

	public int _0024GgD(int _1, int _1)
	{
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024eGb._0024koe(_1);
		if (cTriditionalStyleEntryInfo == null)
		{
			return 0;
		}
		int value = 0;
		cTriditionalStyleEntryInfo.TotalProps.TryGetValue(_1, out value);
		return value;
	}

	protected int _0024UMB()
	{
		return m_compBattleBase._0024Gfd(3);
	}

	protected CTriditionalStyleEntryInfo _0024vMB()
	{
		int num = m_compBattleBase._0024Gfd(0);
		return _0024eGb._0024koe(num);
	}

	public IEnumerable<BattleType> _0024nFd()
	{
		yield return BattleType.BattleType_CTriditionalStyle;
	}

	private bool _0024hgD(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024NFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hgD
		return this._0024hgD(_1, out _1);
	}

	private IEnumerable<int> _0024HgD(BattleType _1)
	{
		yield break;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024oFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HgD
		return this._0024HgD(_1);
	}

	private BattleBase _0024igD(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4CTriditionalStyle(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024OFd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $igD
		return this._0024igD(_1, _1);
	}

	private void _0024IgD(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024pFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $IgD
		this._0024IgD(_1);
	}

	private void _0024jgD(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024PFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jgD
		this._0024jgD(_1, out _1);
	}

	private BattleCamp _0024JgD(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024qFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JgD
		return this._0024JgD(_1);
	}

	private bool _0024kgD(BattleType _1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024QFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kgD
		return this._0024kgD(_1);
	}

	private bool _0024KgD(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024rFd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KgD
		return this._0024KgD(_1, _1, out _1);
	}

	public bool _0024uEd(BattleType _1)
	{
		return false;
	}

	public bool _0024UEd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024lgD(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024RFd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lgD
		this._0024lgD(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024LgD(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	void ICustomizedProviderForBattle._0024sFd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LgD
		this._0024LgD(_1, ref _1, ref _1, _1);
	}

	private void _0024mgD(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	void ICustomizedProviderForBattle._0024SFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mgD
		this._0024mgD(_1, _1, ref _1, ref _1);
	}

	private void _0024MgD(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		if (_1 != BattleType.BattleType_CTriditionalStyle)
		{
			return;
		}
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024vMB();
		if (cTriditionalStyleEntryInfo == null || cTriditionalStyleEntryInfo.Config == null || !cTriditionalStyleEntryInfo.Config.IsExtMode())
		{
			return;
		}
		foreach (int initAssistId in cTriditionalStyleEntryInfo.Config.ExtInfo.InitAssistIds)
		{
			ConfigDataCTriditionalStyleExtInitEnvInfo configDataCTriditionalStyleExtInitEnvInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleExtInitEnvInfo(initAssistId);
			if (configDataCTriditionalStyleExtInitEnvInfo != null && configDataCTriditionalStyleExtInitEnvInfo.AssistId > 0)
			{
				if (configDataCTriditionalStyleExtInitEnvInfo.AssistTarget == BattleAssistTargetType.BattleAssistTargetType_Side || configDataCTriditionalStyleExtInitEnvInfo.AssistTarget == BattleAssistTargetType.BattleAssistTargetType_Both)
				{
					_1.Add(configDataCTriditionalStyleExtInitEnvInfo.AssistId);
				}
				if (configDataCTriditionalStyleExtInitEnvInfo.AssistTarget == BattleAssistTargetType.BattleAssistTargetType_Enemy || configDataCTriditionalStyleExtInitEnvInfo.AssistTarget == BattleAssistTargetType.BattleAssistTargetType_Both)
				{
					_1.Add(configDataCTriditionalStyleExtInitEnvInfo.AssistId);
				}
			}
		}
	}

	void ICustomizedProviderForBattle._0024tFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $MgD
		this._0024MgD(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024ngD(BattleType _1)
	{
		if (_1 == BattleType.BattleType_CTriditionalStyle)
		{
			CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024vMB();
			if (cTriditionalStyleEntryInfo == null || cTriditionalStyleEntryInfo.Config == null)
			{
				return EnumerableEmptyRefs.EmptyListInts;
			}
			if (cTriditionalStyleEntryInfo.Config.IsExtMode())
			{
				List<int> list = new List<int>();
				{
					foreach (int initAssistId in cTriditionalStyleEntryInfo.Config.ExtInfo.InitAssistIds)
					{
						ConfigDataCTriditionalStyleExtInitEnvInfo configDataCTriditionalStyleExtInitEnvInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleExtInitEnvInfo(initAssistId);
						if (configDataCTriditionalStyleExtInitEnvInfo != null && configDataCTriditionalStyleExtInitEnvInfo.TriggerId > 0)
						{
							list.Add(configDataCTriditionalStyleExtInitEnvInfo.TriggerId);
						}
					}
					return list;
				}
			}
		}
		return EnumerableEmptyRefs.EmptyListInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024TFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ngD
		return this._0024ngD(_1);
	}

	protected void _0024VMB(ILBOperationalActivityBase _1)
	{
		if (_1._0024eCe() == OperationalActivityType.OperationalActivityType_CTriditionalStyle)
		{
			_0024WMB(_1);
		}
	}

	protected void _0024wMB(ILBOperationalActivityBase _1)
	{
		if (_1._0024eCe() == OperationalActivityType.OperationalActivityType_CTriditionalStyle)
		{
			_0024xMB(_1);
			ConfigDataCTriditionalStyleEntryInfo entryConfigByActivityId = ConfigDataCTriditionalStyleEntryInfo.GetEntryConfigByActivityId(_1._0024dCe());
			if (entryConfigByActivityId != null)
			{
				_0024NgD(entryConfigByActivityId.ID);
			}
		}
	}

	protected virtual void _0024NgD(int _1)
	{
	}

	private void _0024WMB(ILBOperationalActivityBase _1)
	{
		ConfigDataCTriditionalStyleEntryInfo entryConfigByActivityId = ConfigDataCTriditionalStyleEntryInfo.GetEntryConfigByActivityId(_1._0024dCe());
		if (entryConfigByActivityId == null)
		{
			return;
		}
		foreach (int missionId in entryConfigByActivityId.MissionIds)
		{
			if (!m_compMissionBase._0024cSD(missionId, out var _, out var _3, _1: false) && _3 != 4601)
			{
				_0024MPB("StartActivityTasks mission:{0} Accept failed, err:{1}", missionId, _3);
			}
		}
		_0024lPB("StartActivityTasks");
	}

	private void _0024xMB(ILBOperationalActivityBase _1)
	{
		m_compMissionBase._0024Kbe(MissionType.MissionType_CTriditionalStyle);
	}
}
