using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompCTriditionalStyleBase : GamePlayerCompBase, IGamePlayerCompCTriditionalStyleBase, IGamePlayerComp, IGamePlayerCTriditionalStyleBase, ICustomizedProviderForBattle
{
	private ICTriditionalStyleDataContainerBase _0024DIb;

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
		_0024DIb = _0024fQB()._0024QQd();
		m_compCharacterBase = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compBagBase = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		m_compPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compBattleBase = _0024fQB()._0024ypD<GamePlayerCompBattleBase>("Battle");
		m_compFuncOpenBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compMissionBase = _0024fQB()._0024ypD<IGamePlayerCompMissionBase>("Mission");
		m_compBasicCtxBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compOperationalActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		m_compOperationalActivityBase.EventOnOperationalActivityStarted += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_CTriditionalStyle)
			{
				_0024VNB(iLBOperationalActivityBase);
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_CTriditionalStyle)
			{
				_0024wNB(iLBOperationalActivityBase);
				ConfigDataCTriditionalStyleEntryInfo entryConfigByActivityId = ConfigDataCTriditionalStyleEntryInfo.GetEntryConfigByActivityId(iLBOperationalActivityBase._0024pIe());
				if (entryConfigByActivityId != null)
				{
					_0024mlD(entryConfigByActivityId.ID);
				}
			}
		};
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		m_compBattleBase._0024Ikd(this);
		return true;
	}

	public override bool _0024Kvd()
	{
		if (!base._0024Kvd())
		{
			return false;
		}
		return true;
	}

	public override void _0024ZVd()
	{
		base._0024ZVd();
		if (m_compOperationalActivityBase == null)
		{
			return;
		}
		m_compOperationalActivityBase.EventOnOperationalActivityStarted -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_CTriditionalStyle)
			{
				_0024VNB(iLBOperationalActivityBase);
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_CTriditionalStyle)
			{
				_0024wNB(iLBOperationalActivityBase);
				ConfigDataCTriditionalStyleEntryInfo entryConfigByActivityId = ConfigDataCTriditionalStyleEntryInfo.GetEntryConfigByActivityId(iLBOperationalActivityBase._0024pIe());
				if (entryConfigByActivityId != null)
				{
					_0024mlD(entryConfigByActivityId.ID);
				}
			}
		};
	}

	public ConfigDataCTriditionalStyleEntryInfo _0024clD()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024xYD(OperationalActivityType.OperationalActivityType_CTriditionalStyle);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024tIe(m_compBasicCtxBase._0024NTd()))
		{
			return null;
		}
		return ConfigDataCTriditionalStyleEntryInfo.GetEntryConfigByActivityId(iLBOperationalActivityBase._0024pIe());
	}

	public CTriditionalStyleEntryInfo _0024ClD(int _1)
	{
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024DIb._0024eUe(_1);
		if (cTriditionalStyleEntryInfo == null)
		{
			if (!_0024qNB(_1, out var _))
			{
				return cTriditionalStyleEntryInfo;
			}
			cTriditionalStyleEntryInfo = _0024DIb._0024eUe(_1);
		}
		return cTriditionalStyleEntryInfo;
	}

	protected CTriditionalStyleEntryInfo _0024PNB()
	{
		ConfigDataCTriditionalStyleEntryInfo configDataCTriditionalStyleEntryInfo = _0024clD();
		if (configDataCTriditionalStyleEntryInfo == null)
		{
			return null;
		}
		if (!_0024qNB(configDataCTriditionalStyleEntryInfo.ID, out var _))
		{
			return null;
		}
		return _0024DIb._0024eUe(configDataCTriditionalStyleEntryInfo.ID);
	}

	protected bool _0024qNB(int _1, out int _1)
	{
		_1 = 0;
		ConfigDataCTriditionalStyleEntryInfo configDataCTriditionalStyleEntryInfo = _0024clD();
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
		if (_0024DIb._0024eUe(_1) == null)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024xYD(OperationalActivityType.OperationalActivityType_CTriditionalStyle);
			_0024QNB(configDataCTriditionalStyleEntryInfo, iLBOperationalActivityBase._0024RIe());
		}
		return true;
	}

	private void _0024QNB(ConfigDataCTriditionalStyleEntryInfo _1, DateTime _1)
	{
		int iD = _1.ID;
		if (_0024DIb._0024eUe(iD) == null)
		{
			_0024DIb._0024fUe(iD, _1);
		}
	}

	public bool _0024dlD(int _1, int _1, int _1, out int _1)
	{
		if (!_0024qNB(_1, out _1))
		{
			return false;
		}
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024DIb._0024eUe(_1);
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
		CTriditionalStyleLevelInfo cTriditionalStyleLevelInfo = _0024DIb._0024FUe(_1, _1, _1: false);
		if (cTriditionalStyleLevelInfo != null && !cTriditionalStyleLevelInfo.FirstPass && m_compBagBase._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		if (config.IsExtMode() && !configDataCTriditionalStyleLevelInfo.GetInitSecretItemBufs().Contains(_1))
		{
			_1 = 15355;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024aae())
		{
			_1 = 8946;
			return false;
		}
		return true;
	}

	protected void _0024rNB(int _1, int _1, int _1)
	{
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024DIb._0024eUe(_1);
		if (cTriditionalStyleEntryInfo != null && cTriditionalStyleEntryInfo.Config != null)
		{
			ConfigDataCTriditionalStyleLevelInfo configDataCTriditionalStyleLevelInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleLevelInfo(_1);
			if (configDataCTriditionalStyleLevelInfo != null)
			{
				int battleSceneId = configDataCTriditionalStyleLevelInfo.BattleSceneId;
				m_compBattleBase._0024JJd(BattleType.BattleType_CTriditionalStyle, _1, _1, battleSceneId, _1);
				m_operateLog.OutputFightOperateLog(battleSceneId, BattleType.BattleType_CTriditionalStyle, BattleControlType.BattleControlType_Mone, BattleResult.Start);
			}
		}
	}

	protected int _0024RNB()
	{
		return m_compBattleBase._0024IJd(2);
	}

	public int _0024DlD()
	{
		return m_compBattleBase._0024IJd(0);
	}

	public int _0024elD()
	{
		return m_compBattleBase._0024IJd(1);
	}

	protected void _0024sNB(int _1, int _1, int _1, int _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024DIb._0024eUe(_1);
		if (cTriditionalStyleEntryInfo == null)
		{
			return;
		}
		_0024DIb._0024gUe(_1, _1);
		int num = _0024SNB(_1);
		if (ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleLevelInfo(_1).LevelType == CTriditionalStyleLevelType.CTriditionalStyleLevelType_Infinity)
		{
			if (cTriditionalStyleEntryInfo.Config.IsExtMode())
			{
				_0024DIb._0024HUe(_1, 0, _1);
				if (num > 0)
				{
					_0024DIb._0024HUe(_1, num, _1);
				}
			}
			else
			{
				_0024DIb._0024GUe(_1, _1);
			}
		}
		Dictionary<int, int> dictionary = _0024tNB(_1);
		_0024DIb._0024hUe(_1, _1, dictionary);
		foreach (int completedAchievementId in _1.m_completedAchievementIds)
		{
			if (!m_compBattleBase._0024wJd(completedAchievementId))
			{
				m_compBattleBase._0024WJd(completedAchievementId);
			}
		}
		m_compBattleBase._0024Ckd(BattleType.BattleType_CTriditionalStyle, _1, _1._0024MEb());
		m_compPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.CTriditionalStyleFinished, _1, _1, num));
		Dictionary<string, object> dictionary2 = _1._0024dEb();
		if (dictionary2 == null)
		{
			dictionary2 = new Dictionary<string, object>();
		}
		string text = JsonConvert.SerializeObject(dictionary2);
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_CTriditionalStyle, _1.m_controlTypes.get_Item(0), BattleResult.Win, _1, _1._0024MEb(), null, null, text);
		m_compBattleBase._0024pJd();
	}

	protected int _0024SNB(BattleRecord _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		return _1.m_playerFormationList.Find((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo) => playerTeamBattleFormationInfo.m_playerCtxKey == m_compBasicCtxBase._0024ojD())?.m_members.Count ?? 0;
	}

	protected Dictionary<int, int> _0024tNB(BattleResultStatInfo _1)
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

	public bool _0024ElD(int _1, int _1, int _1, int _1)
	{
		if (_0024DIb._0024eUe(_1) == null || _1 <= 0)
		{
			return false;
		}
		CTriditionalStyleLevelInfo cTriditionalStyleLevelInfo = _0024DIb._0024FUe(_1, _1, _1: false);
		if (cTriditionalStyleLevelInfo == null || !cTriditionalStyleLevelInfo.FirstPass)
		{
			return false;
		}
		int value = 0;
		cTriditionalStyleLevelInfo.HisTopProps.TryGetValue(_1, out value);
		return value >= _1;
	}

	public int _0024flD(int _1, int _1)
	{
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024DIb._0024eUe(_1);
		if (cTriditionalStyleEntryInfo == null)
		{
			return 0;
		}
		int value = 0;
		cTriditionalStyleEntryInfo.TotalProps.TryGetValue(_1, out value);
		return value;
	}

	protected int _0024TNB()
	{
		return m_compBattleBase._0024IJd(3);
	}

	protected CTriditionalStyleEntryInfo _0024uNB()
	{
		int num = m_compBattleBase._0024IJd(0);
		return _0024DIb._0024eUe(num);
	}

	public IEnumerable<BattleType> _0024Pkd()
	{
		yield return BattleType.BattleType_CTriditionalStyle;
	}

	private bool _0024FlD(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024qkd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $FlD
		return this._0024FlD(_1, out _1);
	}

	private IEnumerable<int> _0024glD(BattleType _1)
	{
		yield break;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Qkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $glD
		return this._0024glD(_1);
	}

	private BattleBase _0024GlD(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4CTriditionalStyle(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024rkd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $GlD
		return this._0024GlD(_1, _1);
	}

	private void _0024hlD(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024Rkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hlD
		this._0024hlD(_1);
	}

	private void _0024HlD(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024skd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HlD
		this._0024HlD(_1, out _1);
	}

	private BattleCamp _0024ilD(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Skd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ilD
		return this._0024ilD(_1);
	}

	private bool _0024IlD(BattleType _1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024tkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $IlD
		return this._0024IlD(_1);
	}

	private bool _0024jlD(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Tkd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jlD
		return this._0024jlD(_1, _1, out _1);
	}

	public bool _0024wjd(BattleType _1)
	{
		return false;
	}

	public bool _0024Wjd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024JlD(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024ukd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JlD
		this._0024JlD(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024klD(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	void ICustomizedProviderForBattle._0024Ukd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $klD
		this._0024klD(_1, ref _1, ref _1, _1);
	}

	private void _0024KlD(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	void ICustomizedProviderForBattle._0024vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KlD
		this._0024KlD(_1, _1, ref _1, ref _1);
	}

	private void _0024llD(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		if (_1 != BattleType.BattleType_CTriditionalStyle)
		{
			return;
		}
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024uNB();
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

	void ICustomizedProviderForBattle._0024Vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $llD
		this._0024llD(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024LlD(BattleType _1)
	{
		if (_1 == BattleType.BattleType_CTriditionalStyle)
		{
			CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024uNB();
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

	IEnumerable<int> ICustomizedProviderForBattle._0024wkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LlD
		return this._0024LlD(_1);
	}

	protected void _0024UNB(ILBOperationalActivityBase _1)
	{
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_CTriditionalStyle)
		{
			_0024VNB(_1);
		}
	}

	protected void _0024vNB(ILBOperationalActivityBase _1)
	{
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_CTriditionalStyle)
		{
			_0024wNB(_1);
			ConfigDataCTriditionalStyleEntryInfo entryConfigByActivityId = ConfigDataCTriditionalStyleEntryInfo.GetEntryConfigByActivityId(_1._0024pIe());
			if (entryConfigByActivityId != null)
			{
				_0024mlD(entryConfigByActivityId.ID);
			}
		}
	}

	protected virtual void _0024mlD(int _1)
	{
	}

	private void _0024VNB(ILBOperationalActivityBase _1)
	{
		ConfigDataCTriditionalStyleEntryInfo entryConfigByActivityId = ConfigDataCTriditionalStyleEntryInfo.GetEntryConfigByActivityId(_1._0024pIe());
		if (entryConfigByActivityId == null)
		{
			return;
		}
		foreach (int missionId in entryConfigByActivityId.MissionIds)
		{
			if (!m_compMissionBase._0024TXD(missionId, out var _, out var _3, _1: false) && _3 != 4601)
			{
				_0024HQB("StartActivityTasks mission:{0} Accept failed, err:{1}", missionId, _3);
			}
		}
		_0024gQB("StartActivityTasks");
	}

	private void _0024wNB(ILBOperationalActivityBase _1)
	{
		m_compMissionBase._0024Whe(MissionType.MissionType_CTriditionalStyle);
	}
}
