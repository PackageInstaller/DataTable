using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompCTriditionalStyleBase : GamePlayerCompBase, IGamePlayerCompCTriditionalStyleBase, IGamePlayerComp, IGamePlayerCTriditionalStyleBase, ICustomizedProviderForBattle
{
	private ICTriditionalStyleDataContainerBase _0024bjb;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompMissionBase m_compMissionBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompEventPipeBase m_compPipeBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IOperateLog m_operateLog;

	protected GamePlayerCompCTriditionalStyleBase(IGamePlayerCompOwner p1)
		: base(p1)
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
		_0024bjb = _0024NrB()._0024SRd();
		m_compCharacterBase = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compBagBase = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_compPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compBattleBase = _0024NrB()._0024aQD<GamePlayerCompBattleBase>("Battle");
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compMissionBase = _0024NrB()._0024aQD<IGamePlayerCompMissionBase>("Mission");
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		m_compOperationalActivityBase.EventOnOperationalActivityStarted += (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_CTriditionalStyle)
			{
				_0024eOB(p1);
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_CTriditionalStyle)
			{
				_0024EOB(p1);
				ConfigDataCTriditionalStyleEntryInfo entryConfigByActivityId = ConfigDataCTriditionalStyleEntryInfo.GetEntryConfigByActivityId(p1._0024eke());
				if (entryConfigByActivityId != null)
				{
					_0024omD(entryConfigByActivityId.ID);
				}
			}
		};
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		m_compBattleBase._0024Kld(this);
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
		if (m_compOperationalActivityBase == null)
		{
			return;
		}
		m_compOperationalActivityBase.EventOnOperationalActivityStarted -= (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_CTriditionalStyle)
			{
				_0024eOB(p1);
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity -= (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_CTriditionalStyle)
			{
				_0024EOB(p1);
				ConfigDataCTriditionalStyleEntryInfo entryConfigByActivityId = ConfigDataCTriditionalStyleEntryInfo.GetEntryConfigByActivityId(p1._0024eke());
				if (entryConfigByActivityId != null)
				{
					_0024omD(entryConfigByActivityId.ID);
				}
			}
		};
	}

	public ConfigDataCTriditionalStyleEntryInfo _0024emD()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024zZD(OperationalActivityType.OperationalActivityType_CTriditionalStyle);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024ike(m_compBasicCtxBase._0024PUd()))
		{
			return null;
		}
		return ConfigDataCTriditionalStyleEntryInfo.GetEntryConfigByActivityId(iLBOperationalActivityBase._0024eke());
	}

	public CTriditionalStyleEntryInfo _0024EmD(int p1)
	{
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024bjb._0024tVe(p1);
		if (cTriditionalStyleEntryInfo == null)
		{
			if (!_0024YoB(p1, out var _))
			{
				return cTriditionalStyleEntryInfo;
			}
			cTriditionalStyleEntryInfo = _0024bjb._0024tVe(p1);
		}
		return cTriditionalStyleEntryInfo;
	}

	protected CTriditionalStyleEntryInfo _0024yoB()
	{
		ConfigDataCTriditionalStyleEntryInfo configDataCTriditionalStyleEntryInfo = _0024emD();
		if (configDataCTriditionalStyleEntryInfo == null)
		{
			return null;
		}
		if (!_0024YoB(configDataCTriditionalStyleEntryInfo.ID, out var _))
		{
			return null;
		}
		return _0024bjb._0024tVe(configDataCTriditionalStyleEntryInfo.ID);
	}

	protected bool _0024YoB(int p1, out int p2)
	{
		p2 = 0;
		ConfigDataCTriditionalStyleEntryInfo configDataCTriditionalStyleEntryInfo = _0024emD();
		if (configDataCTriditionalStyleEntryInfo == null)
		{
			p2 = 6906;
			return false;
		}
		if (configDataCTriditionalStyleEntryInfo.ID != p1)
		{
			p2 = 15351;
			return false;
		}
		if (_0024bjb._0024tVe(p1) == null)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024zZD(OperationalActivityType.OperationalActivityType_CTriditionalStyle);
			_0024zoB(configDataCTriditionalStyleEntryInfo, iLBOperationalActivityBase._0024Gke());
		}
		return true;
	}

	private void _0024zoB(ConfigDataCTriditionalStyleEntryInfo p1, DateTime p2)
	{
		int iD = p1.ID;
		if (_0024bjb._0024tVe(iD) == null)
		{
			_0024bjb._0024uVe(iD, p2);
		}
	}

	public bool _0024fmD(int p1, int p2, int p3, out int p4)
	{
		if (!_0024YoB(p1, out p4))
		{
			return false;
		}
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024bjb._0024tVe(p1);
		ConfigDataCTriditionalStyleEntryInfo config = cTriditionalStyleEntryInfo.Config;
		if (!config.LevelIds.Contains(p2))
		{
			p4 = 15352;
			return false;
		}
		ConfigDataCTriditionalStyleLevelInfo configDataCTriditionalStyleLevelInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleLevelInfo(p2);
		if (configDataCTriditionalStyleLevelInfo == null)
		{
			p4 = -111;
			return false;
		}
		if (configDataCTriditionalStyleLevelInfo.PreLevelId > 0 && (!cTriditionalStyleEntryInfo.LevelInfos.TryGetValue(configDataCTriditionalStyleLevelInfo.PreLevelId, out var value) || !value.FirstPass))
		{
			p4 = 15353;
			return false;
		}
		CTriditionalStyleLevelInfo cTriditionalStyleLevelInfo = _0024bjb._0024UVe(p1, p2, p3: false);
		if (cTriditionalStyleLevelInfo != null && !cTriditionalStyleLevelInfo.FirstPass && m_compBagBase._0024TiD())
		{
			p4 = 3001;
			return false;
		}
		if (config.IsExtMode() && !configDataCTriditionalStyleLevelInfo.GetInitSecretItemBufs().Contains(p3))
		{
			p4 = 15355;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024cbe())
		{
			p4 = 8946;
			return false;
		}
		return true;
	}

	protected void _0024ZoB(int p1, int p2, int p3)
	{
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024bjb._0024tVe(p1);
		if (cTriditionalStyleEntryInfo != null && cTriditionalStyleEntryInfo.Config != null)
		{
			ConfigDataCTriditionalStyleLevelInfo configDataCTriditionalStyleLevelInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleLevelInfo(p2);
			if (configDataCTriditionalStyleLevelInfo != null)
			{
				int battleSceneId = configDataCTriditionalStyleLevelInfo.BattleSceneId;
				m_compBattleBase._0024LKd(BattleType.BattleType_CTriditionalStyle, p1, p2, battleSceneId, p3);
				m_operateLog.OutputFightOperateLog(battleSceneId, BattleType.BattleType_CTriditionalStyle, BattleControlType.BattleControlType_Mone, BattleResult.Start);
			}
		}
	}

	protected int _0024aOB()
	{
		return m_compBattleBase._0024KKd(2);
	}

	public int _0024FmD()
	{
		return m_compBattleBase._0024KKd(0);
	}

	public int _0024gmD()
	{
		return m_compBattleBase._0024KKd(1);
	}

	protected void _0024AOB(int p1, int p2, int p3, int p4, BattleRecord p5, BattleResultStatInfo p6)
	{
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024bjb._0024tVe(p1);
		if (cTriditionalStyleEntryInfo == null)
		{
			return;
		}
		_0024bjb._0024vVe(p1, p2);
		int num = _0024bOB(p5);
		if (ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleLevelInfo(p2).LevelType == CTriditionalStyleLevelType.CTriditionalStyleLevelType_Infinity)
		{
			if (cTriditionalStyleEntryInfo.Config.IsExtMode())
			{
				_0024bjb._0024WVe(p1, 0, p4);
				if (num > 0)
				{
					_0024bjb._0024WVe(p1, num, p4);
				}
			}
			else
			{
				_0024bjb._0024VVe(p1, p4);
			}
		}
		Dictionary<int, int> p7 = _0024BOB(p6);
		_0024bjb._0024wVe(p1, p2, p7);
		foreach (int completedAchievementId in p6.m_completedAchievementIds)
		{
			if (!m_compBattleBase._0024yKd(completedAchievementId))
			{
				m_compBattleBase._0024YKd(completedAchievementId);
			}
		}
		m_compBattleBase._0024Eld(BattleType.BattleType_CTriditionalStyle, p5, p6._0024Sfb());
		m_compPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.CTriditionalStyleFinished, p1, p2, num));
		Dictionary<string, object> dictionary = p5._0024jfb();
		if (dictionary == null)
		{
			dictionary = new Dictionary<string, object>();
		}
		string p8 = JsonConvert.SerializeObject(dictionary);
		m_operateLog.OutputFightOperateLog(p3, BattleType.BattleType_CTriditionalStyle, p5.m_controlTypes.get_Item(0), BattleResult.Win, p5, p6._0024Sfb(), null, null, p8);
		m_compBattleBase._0024rKd();
	}

	protected int _0024bOB(BattleRecord p1)
	{
		if (p1 == null)
		{
			return 0;
		}
		return p1.m_playerFormationList.Find((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo) => playerTeamBattleFormationInfo.m_playerCtxKey == m_compBasicCtxBase._0024qkD())?.m_members.Count ?? 0;
	}

	protected Dictionary<int, int> _0024BOB(BattleResultStatInfo p1)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		if (p1.m_cTriditionalStyleStatisticsInfo != null)
		{
			dictionary.set_Item(1, p1.m_cTriditionalStyleStatisticsInfo.TotalWave);
			dictionary.set_Item(2, p1.m_cTriditionalStyleStatisticsInfo.ExploreLevel);
			dictionary.set_Item(3, p1.m_cTriditionalStyleStatisticsInfo.WeaponBufNum);
			dictionary.set_Item(4, p1.m_cTriditionalStyleStatisticsInfo.SecretItemBufNum);
			dictionary.set_Item(5, p1.m_cTriditionalStyleStatisticsInfo.HighLevelBufNum);
			dictionary.set_Item(6, p1.m_cTriditionalStyleStatisticsInfo.WeaponBufNum + p1.m_cTriditionalStyleStatisticsInfo.SecretItemBufNum + p1.m_cTriditionalStyleStatisticsInfo.HighLevelBufNum);
		}
		return dictionary;
	}

	public bool _0024GmD(int p1, int p2, int p3, int p4)
	{
		if (_0024bjb._0024tVe(p1) == null || p2 <= 0)
		{
			return false;
		}
		CTriditionalStyleLevelInfo cTriditionalStyleLevelInfo = _0024bjb._0024UVe(p1, p2, p3: false);
		if (cTriditionalStyleLevelInfo == null || !cTriditionalStyleLevelInfo.FirstPass)
		{
			return false;
		}
		int value = 0;
		cTriditionalStyleLevelInfo.HisTopProps.TryGetValue(p3, out value);
		return value >= p4;
	}

	public int _0024hmD(int p1, int p2)
	{
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024bjb._0024tVe(p1);
		if (cTriditionalStyleEntryInfo == null)
		{
			return 0;
		}
		int value = 0;
		cTriditionalStyleEntryInfo.TotalProps.TryGetValue(p2, out value);
		return value;
	}

	protected int _0024cOB()
	{
		return m_compBattleBase._0024KKd(3);
	}

	protected CTriditionalStyleEntryInfo _0024COB()
	{
		int p = m_compBattleBase._0024KKd(0);
		return _0024bjb._0024tVe(p);
	}

	public IEnumerable<BattleType> _0024Rld()
	{
		yield return BattleType.BattleType_CTriditionalStyle;
	}

	private bool _0024HmD(BattleType p1, out int p2)
	{
		p2 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024sld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HmD
		return this._0024HmD(p1, out p2);
	}

	private IEnumerable<int> _0024imD(BattleType p1)
	{
		yield break;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Sld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $imD
		return this._0024imD(p1);
	}

	private BattleBase _0024ImD(BattleType p1, IPropertiesCalculaterPool p2)
	{
		return new Battle4CTriditionalStyle(p2);
	}

	BattleBase ICustomizedProviderForBattle._0024tld(BattleType p1, IPropertiesCalculaterPool p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ImD
		return this._0024ImD(p1, p2);
	}

	private void _0024jmD(BattleType p1)
	{
	}

	void ICustomizedProviderForBattle._0024Tld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jmD
		this._0024jmD(p1);
	}

	private void _0024JmD(BattleType p1, out int p2)
	{
		p2 = 0;
	}

	void ICustomizedProviderForBattle._0024uld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JmD
		this._0024JmD(p1, out p2);
	}

	private BattleCamp _0024kmD(BattleType p1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Uld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kmD
		return this._0024kmD(p1);
	}

	private bool _0024KmD(BattleType p1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024vld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KmD
		return this._0024KmD(p1);
	}

	private bool _0024lmD(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Vld(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lmD
		return this._0024lmD(p1, p2, out p3);
	}

	public bool _0024ykd(BattleType p1)
	{
		return false;
	}

	public bool _0024Ykd(BattleType p1, int p2, out int p3)
	{
		throw new NotImplementedException();
	}

	private void _0024LmD(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
	}

	void ICustomizedProviderForBattle._0024wld(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LmD
		this._0024LmD(p1, ref p2, ref p3, ref p4, ref p5);
	}

	private void _0024mmD(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
	}

	void ICustomizedProviderForBattle._0024Wld(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mmD
		this._0024mmD(p1, ref p2, ref p3, p4);
	}

	private void _0024MmD(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
	}

	void ICustomizedProviderForBattle._0024xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $MmD
		this._0024MmD(p1, p2, ref p3, ref p4);
	}

	private void _0024nmD(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		if (p1 != BattleType.BattleType_CTriditionalStyle)
		{
			return;
		}
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024COB();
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
					p3.Add(configDataCTriditionalStyleExtInitEnvInfo.AssistId);
				}
				if (configDataCTriditionalStyleExtInitEnvInfo.AssistTarget == BattleAssistTargetType.BattleAssistTargetType_Enemy || configDataCTriditionalStyleExtInitEnvInfo.AssistTarget == BattleAssistTargetType.BattleAssistTargetType_Both)
				{
					p4.Add(configDataCTriditionalStyleExtInitEnvInfo.AssistId);
				}
			}
		}
	}

	void ICustomizedProviderForBattle._0024Xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nmD
		this._0024nmD(p1, p2, ref p3, ref p4);
	}

	private IEnumerable<int> _0024NmD(BattleType p1)
	{
		if (p1 == BattleType.BattleType_CTriditionalStyle)
		{
			CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024COB();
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

	IEnumerable<int> ICustomizedProviderForBattle._0024yld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $NmD
		return this._0024NmD(p1);
	}

	protected void _0024dOB(ILBOperationalActivityBase p1)
	{
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_CTriditionalStyle)
		{
			_0024eOB(p1);
		}
	}

	protected void _0024DOB(ILBOperationalActivityBase p1)
	{
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_CTriditionalStyle)
		{
			_0024EOB(p1);
			ConfigDataCTriditionalStyleEntryInfo entryConfigByActivityId = ConfigDataCTriditionalStyleEntryInfo.GetEntryConfigByActivityId(p1._0024eke());
			if (entryConfigByActivityId != null)
			{
				_0024omD(entryConfigByActivityId.ID);
			}
		}
	}

	protected virtual void _0024omD(int p1)
	{
	}

	private void _0024eOB(ILBOperationalActivityBase p1)
	{
		ConfigDataCTriditionalStyleEntryInfo entryConfigByActivityId = ConfigDataCTriditionalStyleEntryInfo.GetEntryConfigByActivityId(p1._0024eke());
		if (entryConfigByActivityId == null)
		{
			return;
		}
		foreach (int missionId in entryConfigByActivityId.MissionIds)
		{
			if (!m_compMissionBase._0024VYD(missionId, out var _, out var p3, p4: false) && p3 != 4601)
			{
				_0024qrB("StartActivityTasks mission:{0} Accept failed, err:{1}", missionId, p3);
			}
		}
		_0024OrB("StartActivityTasks");
	}

	private void _0024EOB(ILBOperationalActivityBase p1)
	{
		m_compMissionBase._0024LIe(MissionType.MissionType_CTriditionalStyle);
	}
}
