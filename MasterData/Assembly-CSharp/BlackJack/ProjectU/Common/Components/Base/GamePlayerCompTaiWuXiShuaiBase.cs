using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompTaiWuXiShuaiBase : GamePlayerCompBase, IGamePlayerCompTaiWuXiShuaiBase, IGamePlayerComp, IGamePlayerTaiWuXiShuaiBase
{
	protected sealed class CaptureStartContext
	{
		public ConfigDataTaiWuXiShuaiEntryInfo EntryCfg;

		public ConfigDataTaiWuXiShuaiCatchNodeInfo CatchNodeCfg;

		public TaiWuXiShuaiCatchNodeState CatchNodeState;

		public int NowTime;
	}

	protected sealed class CaptureToolUseContext
	{
		public TaiWuXiShuaiCaptureSessionInfo SessionInfo;

		public ConfigDataTaiWuXiShuaiToolInfo ToolCfg;

		public int UsedCount;
	}

	protected sealed class CaptureCommitContext
	{
		public TaiWuXiShuaiEntryInfo EntryInfo;

		public ConfigDataTaiWuXiShuaiEntryInfo EntryCfg;

		public TaiWuXiShuaiCaptureSessionInfo SessionInfo;

		public TaiWuXiShuaiCaptureGridInfo GridInfo;

		public int NowTime;
	}

	protected sealed class CricketIdentifyContext
	{
		public ConfigDataTaiWuXiShuaiEntryInfo EntryCfg;

		public TaiWuXiShuaiCricketInfo CricketInfo;

		public ConfigDataTaiWuXiShuaiIdentifyInfo IdentifyCfg;

		public ConfigDataTaiWuXiShuaiCricketNormalColorInfo SourceColorCfg;

		public ConfigDataTaiWuXiShuaiCricketPartInfo SourcePartCfg;

		public ConfigDataTaiWuXiShuaiCatchPointInfo SourceCatchPointCfg;
	}

	protected static readonly DateTime InitUnixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

	private const int _0024ypb = 3;

	protected ITaiWuXiShuaiDataContainerBase m_dcBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompConditionBase m_compConditionBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected GamePlayerCompTaiWuXiShuaiBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "TaiWuXiShuai";
	}

	public override void _0024ZVd()
	{
		if (m_compOperationalActivityBase != null)
		{
			m_compOperationalActivityBase.EventOnOperationalActivityStarted -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
			{
				if (iLBOperationalActivityBase != null)
				{
					ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = _0024ZEe(iLBOperationalActivityBase._0024pIe());
					if (configDataTaiWuXiShuaiEntryInfo != null)
					{
						if (m_dcBase._0024dIE(configDataTaiWuXiShuaiEntryInfo.ID))
						{
							m_dcBase._0024DIE(configDataTaiWuXiShuaiEntryInfo.ID);
						}
						if (m_dcBase._0024BIE(configDataTaiWuXiShuaiEntryInfo.ID))
						{
							_0024bJc(configDataTaiWuXiShuaiEntryInfo);
						}
					}
				}
			};
		}
		base._0024ZVd();
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024fQB()._0024wQd();
		m_compOperationalActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compFuncOpenBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compConditionBase = _0024fQB()._0024ypD<IGamePlayerCompConditionBase>("Condition");
		m_compBasicCtxBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBagBase = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		if (m_compOperationalActivityBase != null)
		{
			m_compOperationalActivityBase.EventOnOperationalActivityStarted += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
			{
				if (iLBOperationalActivityBase != null)
				{
					ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = _0024ZEe(iLBOperationalActivityBase._0024pIe());
					if (configDataTaiWuXiShuaiEntryInfo != null)
					{
						if (m_dcBase._0024dIE(configDataTaiWuXiShuaiEntryInfo.ID))
						{
							m_dcBase._0024DIE(configDataTaiWuXiShuaiEntryInfo.ID);
						}
						if (m_dcBase._0024BIE(configDataTaiWuXiShuaiEntryInfo.ID))
						{
							_0024bJc(configDataTaiWuXiShuaiEntryInfo);
						}
					}
				}
			};
		}
		return true;
	}

	public bool _0024REe(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_TaiWuXiShuai, out _1))
		{
			return false;
		}
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(_1);
		if (configDataTaiWuXiShuaiEntryInfo == null)
		{
			_1 = 16151;
			return false;
		}
		if (configDataTaiWuXiShuaiEntryInfo.OpenCondition != null && configDataTaiWuXiShuaiEntryInfo.OpenCondition.Count > 0 && !m_compConditionBase._0024aPD(configDataTaiWuXiShuaiEntryInfo.OpenCondition, out _1))
		{
			return false;
		}
		if (configDataTaiWuXiShuaiEntryInfo.ActivityId > 0 && m_compOperationalActivityBase != null && !m_compOperationalActivityBase._0024KAe(configDataTaiWuXiShuaiEntryInfo.ActivityId, out _1, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		if (m_dcBase._0024bIE(_1) == null)
		{
			_1 = 16153;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024sEe(int _1, int _1, out int _1)
	{
		if (!_0024REe(_1, out _1))
		{
			return false;
		}
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(_1);
		if (configDataTaiWuXiShuaiEntryInfo == null || !configDataTaiWuXiShuaiEntryInfo.MapIdList.Contains(_1))
		{
			_1 = ((configDataTaiWuXiShuaiEntryInfo == null) ? 16151 : 16155);
			return false;
		}
		ConfigDataTaiWuXiShuaiMapInfo configDataTaiWuXiShuaiMapInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiMapInfo(_1);
		if (configDataTaiWuXiShuaiMapInfo == null)
		{
			_1 = 16154;
			return false;
		}
		if (configDataTaiWuXiShuaiMapInfo.UnlockConditionList != null && configDataTaiWuXiShuaiMapInfo.UnlockConditionList.Count > 0 && !m_compConditionBase._0024aPD(configDataTaiWuXiShuaiMapInfo.UnlockConditionList, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024SEe(int _1, int _1, int _1, out int _1)
	{
		if (!_0024sEe(_1, _1, out _1))
		{
			return false;
		}
		ConfigDataTaiWuXiShuaiMapInfo configDataTaiWuXiShuaiMapInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiMapInfo(_1);
		if (configDataTaiWuXiShuaiMapInfo == null || !configDataTaiWuXiShuaiMapInfo.CatchNodeIds.Contains(_1))
		{
			_1 = ((configDataTaiWuXiShuaiMapInfo == null) ? 16154 : 16158);
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCatchNodeInfo(_1) == null)
		{
			_1 = 16157;
			return false;
		}
		ConfigDataTaiWuXiShuaiNodeInfo configDataTaiWuXiShuaiNodeInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiNodeInfo(_1);
		if (configDataTaiWuXiShuaiNodeInfo == null || configDataTaiWuXiShuaiNodeInfo.NodeType != TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Catch)
		{
			_1 = ((configDataTaiWuXiShuaiNodeInfo == null) ? 16178 : 16179);
			return false;
		}
		if (configDataTaiWuXiShuaiNodeInfo.UnlockConditionList != null && configDataTaiWuXiShuaiNodeInfo.UnlockConditionList.Count > 0 && !m_compConditionBase._0024aPD(configDataTaiWuXiShuaiNodeInfo.UnlockConditionList, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024tEe(int _1, int _1, int _1, out int _1)
	{
		if (!_0024REe(_1, out _1))
		{
			return false;
		}
		if (_1 <= 0)
		{
			_1 = 16181;
			return false;
		}
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(_1);
		ConfigDataTaiWuXiShuaiToolInfo configDataTaiWuXiShuaiToolInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiToolInfo(_1);
		if (configDataTaiWuXiShuaiEntryInfo == null || configDataTaiWuXiShuaiToolInfo == null)
		{
			_1 = ((configDataTaiWuXiShuaiEntryInfo == null) ? 16151 : 16165);
			return false;
		}
		if (!_0024fJc(configDataTaiWuXiShuaiToolInfo, _1, out var _2))
		{
			_1 = 16181;
			return false;
		}
		return _0024EJc(configDataTaiWuXiShuaiEntryInfo, _2, out _1);
	}

	public bool _0024TEe(int _1, int _1, int _1, out int _1)
	{
		CaptureStartContext _2;
		return _0024xjc(_1, _1, _1, out _2, out _1);
	}

	public bool _0024uEe(int _1, long _1, int _1, out int _1)
	{
		CaptureToolUseContext _2;
		return _0024Xjc(_1, _1, _1, out _2, out _1);
	}

	public bool _0024UEe(int _1, long _1, int _1, out int _1)
	{
		CaptureCommitContext _2;
		return _0024yjc(_1, _1, _1, out _2, out _1);
	}

	public bool _0024vEe(int _1, long _1, out int _1)
	{
		if (!_0024REe(_1, out _1))
		{
			return false;
		}
		TaiWuXiShuaiCaptureSessionInfo taiWuXiShuaiCaptureSessionInfo = m_dcBase._0024rIE(_1);
		if (taiWuXiShuaiCaptureSessionInfo == null || taiWuXiShuaiCaptureSessionInfo.SessionId != _1 || taiWuXiShuaiCaptureSessionInfo.EntryId != _1)
		{
			_1 = 16161;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024VEe(int _1, IReadOnlyList<long> _1, out int _1)
	{
		if (!_0024REe(_1, out _1))
		{
			return false;
		}
		if (_1 == null || _1.Count == 0)
		{
			_1 = 16190;
			return false;
		}
		HashSet<long> hashSet = new HashSet<long>();
		foreach (long item in _1)
		{
			if (item <= 0 || !hashSet.Add(item))
			{
				_1 = 16190;
				return false;
			}
			TaiWuXiShuaiCricketInfo taiWuXiShuaiCricketInfo = m_dcBase._0024gIE(_1, item);
			if (taiWuXiShuaiCricketInfo == null)
			{
				_1 = 16167;
				return false;
			}
			if (!_0024FJc(_1, taiWuXiShuaiCricketInfo, out var _, out _1))
			{
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public bool _0024wEe(int _1, out int _1)
	{
		if (!_0024REe(_1, out _1))
		{
			return false;
		}
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(_1);
		if (configDataTaiWuXiShuaiEntryInfo == null)
		{
			_1 = 16151;
			return false;
		}
		if (configDataTaiWuXiShuaiEntryInfo.CurrencyItemId > 0 && ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataTaiWuXiShuaiEntryInfo.CurrencyItemId) == null)
		{
			_1 = 3005;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected bool _0024xjc(int _1, int _1, int _1, out CaptureStartContext _1, out int _1)
	{
		_1 = null;
		if (!_0024SEe(_1, _1, _1, out _1))
		{
			return false;
		}
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(_1);
		ConfigDataTaiWuXiShuaiCatchNodeInfo configDataTaiWuXiShuaiCatchNodeInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCatchNodeInfo(_1);
		if (configDataTaiWuXiShuaiEntryInfo == null || configDataTaiWuXiShuaiCatchNodeInfo == null)
		{
			_1 = ((configDataTaiWuXiShuaiEntryInfo == null) ? 16151 : 16157);
			return false;
		}
		int num = _0024GJc();
		if (!_0024Yjc(_1, num, out _1))
		{
			return false;
		}
		if (configDataTaiWuXiShuaiEntryInfo.CricketJarCapacity > 0 && m_dcBase._0024hIE(_1) >= configDataTaiWuXiShuaiEntryInfo.CricketJarCapacity)
		{
			_1 = 16160;
			return false;
		}
		TaiWuXiShuaiCatchNodeState taiWuXiShuaiCatchNodeState = m_dcBase._0024fIE(_1, _1, configDataTaiWuXiShuaiCatchNodeInfo.InitialCatchCount, num);
		_0024zjc(_1, configDataTaiWuXiShuaiCatchNodeInfo, taiWuXiShuaiCatchNodeState, num);
		if (taiWuXiShuaiCatchNodeState == null || taiWuXiShuaiCatchNodeState.CurrentCount <= 0)
		{
			_1 = 16159;
			return false;
		}
		_1 = new CaptureStartContext
		{
			EntryCfg = configDataTaiWuXiShuaiEntryInfo,
			CatchNodeCfg = configDataTaiWuXiShuaiCatchNodeInfo,
			CatchNodeState = taiWuXiShuaiCatchNodeState,
			NowTime = num
		};
		_1 = 0;
		return true;
	}

	protected bool _0024Xjc(int _1, long _1, int _1, out CaptureToolUseContext _1, out int _1)
	{
		_1 = null;
		if (!_0024REe(_1, out _1))
		{
			return false;
		}
		TaiWuXiShuaiCaptureSessionInfo taiWuXiShuaiCaptureSessionInfo = m_dcBase._0024rIE(_1);
		if (taiWuXiShuaiCaptureSessionInfo == null || taiWuXiShuaiCaptureSessionInfo.EntryId != _1 || taiWuXiShuaiCaptureSessionInfo.SessionId != _1 || taiWuXiShuaiCaptureSessionInfo.State != TaiWuXiShuaiCaptureSessionState.Running)
		{
			_1 = 16161;
			return false;
		}
		if (_0024GJc() > taiWuXiShuaiCaptureSessionInfo.EndTime)
		{
			taiWuXiShuaiCaptureSessionInfo.State = TaiWuXiShuaiCaptureSessionState.Expired;
			m_dcBase._0024RIE(_1);
			_1 = 16162;
			return false;
		}
		ConfigDataTaiWuXiShuaiToolInfo configDataTaiWuXiShuaiToolInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiToolInfo(_1);
		if (configDataTaiWuXiShuaiToolInfo == null)
		{
			_1 = 16165;
			return false;
		}
		if (taiWuXiShuaiCaptureSessionInfo.UsedToolCounts == null)
		{
			taiWuXiShuaiCaptureSessionInfo.UsedToolCounts = new Dictionary<int, int>();
		}
		taiWuXiShuaiCaptureSessionInfo.UsedToolCounts.TryGetValue(_1, out var value);
		if (configDataTaiWuXiShuaiToolInfo.LimitPerSession > 0 && value >= configDataTaiWuXiShuaiToolInfo.LimitPerSession)
		{
			_1 = 16166;
			return false;
		}
		if (m_dcBase._0024IIE(_1, _1) <= 0)
		{
			_1 = 16182;
			return false;
		}
		_1 = new CaptureToolUseContext
		{
			SessionInfo = taiWuXiShuaiCaptureSessionInfo,
			ToolCfg = configDataTaiWuXiShuaiToolInfo,
			UsedCount = value
		};
		_1 = 0;
		return true;
	}

	protected bool _0024yjc(int _1, long _1, int _1, out CaptureCommitContext _1, out int _1)
	{
		_1 = null;
		if (!_0024REe(_1, out _1))
		{
			return false;
		}
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = m_dcBase._0024bIE(_1);
		TaiWuXiShuaiCaptureSessionInfo taiWuXiShuaiCaptureSessionInfo = m_dcBase._0024rIE(_1);
		if (taiWuXiShuaiEntryInfo == null || taiWuXiShuaiCaptureSessionInfo == null || taiWuXiShuaiCaptureSessionInfo.SessionId != _1 || taiWuXiShuaiCaptureSessionInfo.State != TaiWuXiShuaiCaptureSessionState.Running || taiWuXiShuaiCaptureSessionInfo.EntryId != _1)
		{
			_1 = 16161;
			return false;
		}
		int num = _0024GJc();
		if (num > taiWuXiShuaiCaptureSessionInfo.EndTime)
		{
			taiWuXiShuaiCaptureSessionInfo.State = TaiWuXiShuaiCaptureSessionState.Expired;
			m_dcBase._0024RIE(_1);
			_1 = 16162;
			return false;
		}
		TaiWuXiShuaiCaptureGridInfo taiWuXiShuaiCaptureGridInfo = ((taiWuXiShuaiCaptureSessionInfo.GridInfos == null) ? null : taiWuXiShuaiCaptureSessionInfo.GridInfos.FirstOrDefault((TaiWuXiShuaiCaptureGridInfo taiWuXiShuaiCaptureGridInfo2) => taiWuXiShuaiCaptureGridInfo2.GridIndex == _1));
		if (taiWuXiShuaiCaptureGridInfo == null || taiWuXiShuaiCaptureGridInfo.CricketInfo == null)
		{
			_1 = 16163;
			return false;
		}
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(_1);
		ConfigDataTaiWuXiShuaiCatchNodeInfo configDataTaiWuXiShuaiCatchNodeInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCatchNodeInfo(taiWuXiShuaiCaptureSessionInfo.CatchNodeId);
		if (configDataTaiWuXiShuaiEntryInfo == null || configDataTaiWuXiShuaiCatchNodeInfo == null)
		{
			_1 = ((configDataTaiWuXiShuaiEntryInfo == null) ? 16151 : 16157);
			return false;
		}
		if (configDataTaiWuXiShuaiEntryInfo.CricketJarCapacity > 0 && m_dcBase._0024hIE(_1) >= configDataTaiWuXiShuaiEntryInfo.CricketJarCapacity)
		{
			_1 = 16160;
			return false;
		}
		_1 = new CaptureCommitContext
		{
			EntryInfo = taiWuXiShuaiEntryInfo,
			EntryCfg = configDataTaiWuXiShuaiEntryInfo,
			SessionInfo = taiWuXiShuaiCaptureSessionInfo,
			GridInfo = taiWuXiShuaiCaptureGridInfo,
			NowTime = num
		};
		_1 = 0;
		return true;
	}

	private bool _0024Yjc(int _1, int _1, out int _1)
	{
		TaiWuXiShuaiCaptureSessionInfo taiWuXiShuaiCaptureSessionInfo = m_dcBase._0024rIE(_1);
		if (taiWuXiShuaiCaptureSessionInfo == null)
		{
			_1 = 0;
			return true;
		}
		if (taiWuXiShuaiCaptureSessionInfo.State == TaiWuXiShuaiCaptureSessionState.Running && _1 <= taiWuXiShuaiCaptureSessionInfo.EndTime)
		{
			_1 = 16180;
			return false;
		}
		if (taiWuXiShuaiCaptureSessionInfo.State == TaiWuXiShuaiCaptureSessionState.Running)
		{
			taiWuXiShuaiCaptureSessionInfo.State = TaiWuXiShuaiCaptureSessionState.Expired;
		}
		m_dcBase._0024RIE(_1);
		_1 = 0;
		return true;
	}

	private void _0024zjc(int _1, ConfigDataTaiWuXiShuaiCatchNodeInfo _1, TaiWuXiShuaiCatchNodeState _1, int _1)
	{
		if (_1 == null || _1 == null)
		{
			return;
		}
		int num = Math.Max(0, _1.MaxCatchCount);
		_1.CurrentCount = _0024hJc(_1.CurrentCount, 0, num);
		int recoverIntervalOverrideSec = _1.RecoverIntervalOverrideSec;
		if (recoverIntervalOverrideSec <= 0)
		{
			if (_1.LastRecoverTime <= 0)
			{
				_1.LastRecoverTime = _1;
			}
			m_dcBase._0024FIE(_1, _1);
			return;
		}
		if (_1.CurrentCount >= num)
		{
			_1.LastRecoverTime = _1;
			m_dcBase._0024FIE(_1, _1);
			return;
		}
		if (_1.LastRecoverTime <= 0)
		{
			_1.LastRecoverTime = _1;
		}
		int num2 = Math.Max(0, _1 - _1.LastRecoverTime) / recoverIntervalOverrideSec;
		if (num2 <= 0)
		{
			m_dcBase._0024FIE(_1, _1);
			return;
		}
		_1.CurrentCount = Math.Min(num, _1.CurrentCount + num2);
		_1.LastRecoverTime = ((_1.CurrentCount >= num) ? _1 : (_1.LastRecoverTime + num2 * recoverIntervalOverrideSec));
		m_dcBase._0024FIE(_1, _1);
	}

	public bool _0024WEe(int _1, IReadOnlyList<long> _1, out int _1)
	{
		if (!_0024REe(_1, out _1))
		{
			return false;
		}
		if (_1 == null || _1.Count != 3)
		{
			_1 = 16189;
			return false;
		}
		HashSet<long> hashSet = new HashSet<long>();
		foreach (long item in _1)
		{
			if (item <= 0 || !hashSet.Add(item))
			{
				_1 = 16189;
				return false;
			}
			if (m_dcBase._0024gIE(_1, item) == null)
			{
				_1 = 16167;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public virtual bool _0024xEe(int _1, long _1, out int _1)
	{
		CricketIdentifyContext _2;
		return _0024Zjc(_1, _1, out _2, out _1);
	}

	protected bool _0024Zjc(int _1, long _1, out CricketIdentifyContext _1, out int _1)
	{
		_1 = null;
		if (!_0024REe(_1, out _1))
		{
			return false;
		}
		TaiWuXiShuaiCricketInfo taiWuXiShuaiCricketInfo = m_dcBase._0024gIE(_1, _1);
		if (taiWuXiShuaiCricketInfo == null || taiWuXiShuaiCricketInfo.CricketType != TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Normal || taiWuXiShuaiCricketInfo.Identified)
		{
			_1 = ((taiWuXiShuaiCricketInfo == null) ? 16167 : 16168);
			return false;
		}
		ConfigDataTaiWuXiShuaiIdentifyInfo configDataTaiWuXiShuaiIdentifyInfo = _0024dJc(taiWuXiShuaiCricketInfo.Grade);
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(_1);
		if (configDataTaiWuXiShuaiIdentifyInfo == null || configDataTaiWuXiShuaiEntryInfo == null)
		{
			_1 = ((configDataTaiWuXiShuaiIdentifyInfo == null) ? 16169 : 16151);
			return false;
		}
		if (!_0024DJc(taiWuXiShuaiCricketInfo, out var _2, out var _3, out var _4, out _1))
		{
			return false;
		}
		if (!_0024eJc(configDataTaiWuXiShuaiIdentifyInfo, _2, _4))
		{
			_1 = 16164;
			return false;
		}
		if (!_0024EJc(configDataTaiWuXiShuaiEntryInfo, configDataTaiWuXiShuaiIdentifyInfo.CostItemCount, out _1))
		{
			return false;
		}
		_1 = new CricketIdentifyContext
		{
			EntryCfg = configDataTaiWuXiShuaiEntryInfo,
			CricketInfo = taiWuXiShuaiCricketInfo,
			IdentifyCfg = configDataTaiWuXiShuaiIdentifyInfo,
			SourceColorCfg = _2,
			SourcePartCfg = _3,
			SourceCatchPointCfg = _4
		};
		_1 = 0;
		return true;
	}

	public bool _0024XEe(int _1, int _1, out int _1)
	{
		if (!_0024REe(_1, out _1))
		{
			return false;
		}
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(_1);
		TaiWuXSHandBookInfo taiWuXSHandBookInfo = configDataTaiWuXiShuaiEntryInfo?.HandbookRewards.FirstOrDefault((TaiWuXSHandBookInfo taiWuXSHandBookInfo2) => taiWuXSHandBookInfo2.XiShuaiNum == _1);
		if (configDataTaiWuXiShuaiEntryInfo == null || taiWuXSHandBookInfo == null)
		{
			_1 = ((configDataTaiWuXiShuaiEntryInfo == null) ? 16151 : 16170);
			return false;
		}
		if (m_dcBase._0024NIE(_1, _1))
		{
			_1 = 16172;
			return false;
		}
		if (m_dcBase._0024nIE(_1) < _1)
		{
			_1 = 16171;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024yEe(int _1, int _1, int _1, out int _1)
	{
		return _0024aJc(_1, _1, _1, TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Master, out _1);
	}

	public bool _0024YEe(int _1, int _1, int _1, out int _1)
	{
		return _0024aJc(_1, _1, _1, TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Treasure, out _1);
	}

	public bool _0024zEe(int _1, int _1, int _1, out int _1)
	{
		if (!_0024YEe(_1, _1, _1, out _1))
		{
			return false;
		}
		if (m_dcBase._0024PIE(_1, _1))
		{
			_1 = 16177;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiTreasureNodeInfo(_1) == null)
		{
			_1 = 16175;
			return false;
		}
		_1 = 0;
		return true;
	}

	public ConfigDataTaiWuXiShuaiEntryInfo _0024ZEe(int _1)
	{
		foreach (KeyValuePair<int, ConfigDataTaiWuXiShuaiEntryInfo> item in ConfigDataLoader.Instance.GetAllConfigDataTaiWuXiShuaiEntryInfo())
		{
			if (item.Value.ActivityId == _1)
			{
				return item.Value;
			}
		}
		return null;
	}

	public TaiWuXiShuaiEntryInfo _0024afe(int _1)
	{
		return m_dcBase._0024bIE(_1);
	}

	public IReadOnlyList<long> _0024Afe(int _1)
	{
		return m_dcBase._0024HIE(_1);
	}

	public TaiWuXiShuaiCaptureSessionInfo _0024bfe(int _1)
	{
		return m_dcBase._0024rIE(_1);
	}

	public IEnumerable<TaiWuXiShuaiEntryInfo> _0024Bfe()
	{
		return m_dcBase._0024CIE();
	}

	public int _0024cfe(int _1, int _1, int _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = m_dcBase._0024bIE(_1);
		if (taiWuXiShuaiEntryInfo == null || taiWuXiShuaiEntryInfo.HandbookInfos == null)
		{
			return 0;
		}
		return Enumerable.Count(taiWuXiShuaiEntryInfo.HandbookInfos, (TaiWuXiShuaiHandbookInfo taiWuXiShuaiHandbookInfo) => (_1 <= 0 || taiWuXiShuaiHandbookInfo.Grade >= _1) && (_1 <= 0 || taiWuXiShuaiHandbookInfo.Grade <= _1));
	}

	public int _0024Cfe(int _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = m_dcBase._0024bIE(_1);
		if (taiWuXiShuaiEntryInfo == null || taiWuXiShuaiEntryInfo.PassedMasterNodeIds == null)
		{
			return 0;
		}
		return Enumerable.Count(taiWuXiShuaiEntryInfo.PassedMasterNodeIds, (KeyValuePair<int, bool> keyValuePair) => keyValuePair.Value && ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiMasterNodeInfo(keyValuePair.Key) != null);
	}

	public bool _0024dfe(int _1, int _1)
	{
		bool flag = _1 > 0 && _1 == 0;
		bool flag2 = _1 == 0 && _1 > 0;
		if (!flag && !flag2)
		{
			return false;
		}
		if (flag)
		{
			if (ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiMasterNodeInfo(_1) == null)
			{
				return false;
			}
			bool value = default;
			foreach (TaiWuXiShuaiEntryInfo item in m_dcBase._0024CIE())
			{
				if ((item?.PassedMasterNodeIds != null && item.PassedMasterNodeIds.TryGetValue(_1, out value)) & value)
				{
					return true;
				}
			}
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (TaiWuXiShuaiEntryInfo item2 in m_dcBase._0024CIE())
		{
			if (item2?.PassedMasterNodeIds == null)
			{
				continue;
			}
			foreach (KeyValuePair<int, bool> passedMasterNodeId in item2.PassedMasterNodeIds)
			{
				if (passedMasterNodeId.Value && ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiMasterNodeInfo(passedMasterNodeId.Key) != null)
				{
					hashSet.Add(passedMasterNodeId.Key);
				}
			}
		}
		return hashSet.Count >= _1;
	}

	public virtual bool _0024efe(int _1, out int _1)
	{
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(_1);
		if (configDataTaiWuXiShuaiEntryInfo == null)
		{
			_1 = 16151;
			return false;
		}
		if (!m_dcBase._0024cIE(_1))
		{
			_1 = 16153;
			return false;
		}
		_0024bJc(configDataTaiWuXiShuaiEntryInfo);
		_1 = 0;
		return true;
	}

	public bool _0024Dfe(IReadOnlyList<TaiWuXiShuaiCricketInfo> _1, ConfigDataTaiWuXiShuaiMasterNodeInfo _1, out TaiWuXiShuaiBattleCalcResult _1, out int _1)
	{
		int num = m_compBasicCtxBase._0024WID().Next();
		return TaiWuXiShuaiHelper.Instance._0024QJc(_1, _1, num, out _1, out _1);
	}

	protected bool _0024aJc(int _1, int _1, int _1, TaiWuXiShuaiNodeType _1, out int _1)
	{
		if (!_0024sEe(_1, _1, out _1))
		{
			return false;
		}
		ConfigDataTaiWuXiShuaiMapInfo configDataTaiWuXiShuaiMapInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiMapInfo(_1);
		if (configDataTaiWuXiShuaiMapInfo == null || !configDataTaiWuXiShuaiMapInfo.OtherNodeIds.Contains(_1))
		{
			if (configDataTaiWuXiShuaiMapInfo == null)
			{
				_1 = 16154;
			}
			else
			{
				switch (_1)
				{
				case TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Master:
					_1 = 16174;
					break;
				case TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Treasure:
					_1 = 16176;
					break;
				default:
					_1 = 16179;
					break;
				}
			}
			return false;
		}
		ConfigDataTaiWuXiShuaiNodeInfo configDataTaiWuXiShuaiNodeInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiNodeInfo(_1);
		if (configDataTaiWuXiShuaiNodeInfo == null || configDataTaiWuXiShuaiNodeInfo.NodeType != _1)
		{
			_1 = ((configDataTaiWuXiShuaiNodeInfo == null) ? 16178 : 16179);
			return false;
		}
		if (configDataTaiWuXiShuaiNodeInfo.UnlockConditionList != null && configDataTaiWuXiShuaiNodeInfo.UnlockConditionList.Count > 0 && !m_compConditionBase._0024aPD(configDataTaiWuXiShuaiNodeInfo.UnlockConditionList, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	private void _0024AJc(ILBOperationalActivityBase _1)
	{
		if (_1 == null)
		{
			return;
		}
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = _0024ZEe(_1._0024pIe());
		if (configDataTaiWuXiShuaiEntryInfo != null)
		{
			if (m_dcBase._0024dIE(configDataTaiWuXiShuaiEntryInfo.ID))
			{
				m_dcBase._0024DIE(configDataTaiWuXiShuaiEntryInfo.ID);
			}
			if (m_dcBase._0024BIE(configDataTaiWuXiShuaiEntryInfo.ID))
			{
				_0024bJc(configDataTaiWuXiShuaiEntryInfo);
			}
		}
	}

	private void _0024bJc(ConfigDataTaiWuXiShuaiEntryInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		m_dcBase._0024eIE(_1.ID, _1.CricketLuckMin);
		_0024BJc(_1);
		if (_1.InitCrickets == null || _1.InitCrickets.Count == 0)
		{
			return;
		}
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		int num = _0024CJc(dateTime);
		foreach (TaiWuXSInitCricketInfo initCricket in _1.InitCrickets)
		{
			TaiWuXiShuaiCricketInfo taiWuXiShuaiCricketInfo = _0024cJc(_1, initCricket);
			if (taiWuXiShuaiCricketInfo == null)
			{
				_0024HQB("TaiWuXiShuai init cricket config invalid, EntryId:{0}, RareId:{1}, TrueColorId:{2}, ColorId:{3}, PartId:{4}, CatchNodeId:{5}, CatchPointId:{6}", _1.ID, initCricket?.RareCricketId ?? 0, initCricket?.TrueColorId ?? 0, initCricket?.NormalColorId ?? 0, initCricket?.NormalPartId ?? 0, initCricket?.FromCatchNodeId ?? 0, initCricket?.FromCatchPointId ?? 0);
			}
			else
			{
				taiWuXiShuaiCricketInfo.CricketUid = m_dcBase._0024KIE(_1.ID);
				if (taiWuXiShuaiCricketInfo.CricketUid <= 0)
				{
					_0024HQB("TaiWuXiShuai alloc init cricket uid failed, EntryId:{0}", _1.ID);
				}
				else
				{
					taiWuXiShuaiCricketInfo.GotTime = dateTime;
					m_dcBase._0024lIE(_1.ID, taiWuXiShuaiCricketInfo);
					m_dcBase._0024MIE(_1.ID, taiWuXiShuaiCricketInfo, num);
				}
			}
		}
	}

	private void _0024BJc(ConfigDataTaiWuXiShuaiEntryInfo _1)
	{
		if (_1.InitItems == null || _1.InitItems.Count == 0)
		{
			return;
		}
		foreach (TaiWuXSInitIteminfo initItem in _1.InitItems)
		{
			if (initItem == null || initItem.ID <= 0 || initItem.Count <= 0 || ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiToolInfo(initItem.ID) == null)
			{
				_0024HQB("TaiWuXiShuai init item config invalid, EntryId:{0}, ToolId:{1}, Count:{2}", _1.ID, initItem?.ID ?? 0, initItem?.Count ?? 0);
			}
			else
			{
				m_dcBase._0024JIE(_1.ID, initItem.ID, initItem.Count);
			}
		}
	}

	private TaiWuXiShuaiCricketInfo _0024cJc(ConfigDataTaiWuXiShuaiEntryInfo _1, TaiWuXSInitCricketInfo _1)
	{
		if (_1 == null || _1 == null || _1.RareCricketId < 0 || _1.TrueColorId < 0 || _1.NormalColorId < 0 || _1.NormalPartId < 0 || _1.FromCatchNodeId <= 0 || _1.FromCatchPointId <= 0)
		{
			return null;
		}
		ConfigDataTaiWuXiShuaiCatchNodeInfo configDataTaiWuXiShuaiCatchNodeInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCatchNodeInfo(_1.FromCatchNodeId);
		ConfigDataTaiWuXiShuaiCatchPointInfo configDataTaiWuXiShuaiCatchPointInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCatchPointInfo(_1.FromCatchPointId);
		bool flag = _1.MapIdList != null && _1.MapIdList.Any((int num) =>
		{
			ConfigDataTaiWuXiShuaiMapInfo configDataTaiWuXiShuaiMapInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiMapInfo(num);
			return configDataTaiWuXiShuaiMapInfo != null && configDataTaiWuXiShuaiMapInfo.CatchNodeIds != null && configDataTaiWuXiShuaiMapInfo.CatchNodeIds.Contains(_1.FromCatchNodeId);
		});
		if (configDataTaiWuXiShuaiCatchNodeInfo == null || configDataTaiWuXiShuaiCatchPointInfo == null || !flag || configDataTaiWuXiShuaiCatchNodeInfo.CatchPointIds == null || !configDataTaiWuXiShuaiCatchNodeInfo.CatchPointIds.Contains(configDataTaiWuXiShuaiCatchPointInfo.ID))
		{
			return null;
		}
		bool flag2 = _1.RareCricketId > 0;
		bool flag3 = _1.TrueColorId > 0;
		bool flag4 = _1.NormalColorId > 0 || _1.NormalPartId > 0;
		if ((flag4 && (_1.NormalColorId <= 0 || _1.NormalPartId <= 0)) || (flag2 ? 1 : 0) + (flag3 ? 1 : 0) + (flag4 ? 1 : 0) != 1)
		{
			return null;
		}
		if (flag2)
		{
			ConfigDataTaiWuXiShuaiRareCricketInfo configDataTaiWuXiShuaiRareCricketInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiRareCricketInfo(_1.RareCricketId);
			if (configDataTaiWuXiShuaiRareCricketInfo != null && configDataTaiWuXiShuaiRareCricketInfo.GroupID == configDataTaiWuXiShuaiCatchPointInfo.RareCricketGroupId)
			{
				return new TaiWuXiShuaiCricketInfo
				{
					CricketType = TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Rare,
					SpecialId = configDataTaiWuXiShuaiRareCricketInfo.ID,
					Grade = configDataTaiWuXiShuaiRareCricketInfo.Grade,
					FromCatchNodeId = configDataTaiWuXiShuaiCatchNodeInfo.ID,
					FromCatchPointId = configDataTaiWuXiShuaiCatchPointInfo.ID
				};
			}
			return null;
		}
		if (flag3)
		{
			ConfigDataTaiWuXiShuaiTrueColorCricketInfo configDataTaiWuXiShuaiTrueColorCricketInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiTrueColorCricketInfo(_1.TrueColorId);
			if (configDataTaiWuXiShuaiTrueColorCricketInfo != null && configDataTaiWuXiShuaiTrueColorCricketInfo.GroupID == configDataTaiWuXiShuaiCatchPointInfo.TrueColorGroupId)
			{
				return new TaiWuXiShuaiCricketInfo
				{
					CricketType = TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_TrueColor,
					SpecialId = configDataTaiWuXiShuaiTrueColorCricketInfo.ID,
					Grade = configDataTaiWuXiShuaiTrueColorCricketInfo.Grade,
					FromCatchNodeId = configDataTaiWuXiShuaiCatchNodeInfo.ID,
					FromCatchPointId = configDataTaiWuXiShuaiCatchPointInfo.ID
				};
			}
			return null;
		}
		ConfigDataTaiWuXiShuaiCricketNormalColorInfo configDataTaiWuXiShuaiCricketNormalColorInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketNormalColorInfo(_1.NormalColorId);
		ConfigDataTaiWuXiShuaiCricketPartInfo configDataTaiWuXiShuaiCricketPartInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketPartInfo(_1.NormalPartId);
		if (configDataTaiWuXiShuaiCricketNormalColorInfo == null || configDataTaiWuXiShuaiCricketPartInfo == null || configDataTaiWuXiShuaiCricketNormalColorInfo.ColorType == TaiWuXiShuaiCricketColorType.TaiWuXiShuaiCricketColorType_All || configDataTaiWuXiShuaiCricketNormalColorInfo.GroupID != configDataTaiWuXiShuaiCatchPointInfo.NormalColorGroupId || configDataTaiWuXiShuaiCricketPartInfo.GroupID != configDataTaiWuXiShuaiCatchPointInfo.NormalPartGroupId)
		{
			return null;
		}
		return new TaiWuXiShuaiCricketInfo
		{
			CricketType = TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Normal,
			ColorId = configDataTaiWuXiShuaiCricketNormalColorInfo.ID,
			PartId = configDataTaiWuXiShuaiCricketPartInfo.ID,
			Grade = Math.Max(configDataTaiWuXiShuaiCricketNormalColorInfo.Grade, configDataTaiWuXiShuaiCricketPartInfo.Grade),
			FromCatchNodeId = configDataTaiWuXiShuaiCatchNodeInfo.ID,
			FromCatchPointId = configDataTaiWuXiShuaiCatchPointInfo.ID
		};
	}

	private static int _0024CJc(DateTime _1)
	{
		if (!(_1 == default(DateTime)))
		{
			return (int)(_1.ToUniversalTime() - InitUnixEpoch).TotalSeconds;
		}
		return 0;
	}

	protected ConfigDataTaiWuXiShuaiIdentifyInfo _0024dJc(int _1)
	{
		foreach (KeyValuePair<int, ConfigDataTaiWuXiShuaiIdentifyInfo> item in ConfigDataLoader.Instance.GetAllConfigDataTaiWuXiShuaiIdentifyInfo())
		{
			if (item.Value.SourceGrade == _1)
			{
				return item.Value;
			}
		}
		return null;
	}

	protected bool _0024DJc(TaiWuXiShuaiCricketInfo _1, out ConfigDataTaiWuXiShuaiCricketNormalColorInfo _1, out ConfigDataTaiWuXiShuaiCricketPartInfo _1, out ConfigDataTaiWuXiShuaiCatchPointInfo _1, out int _1)
	{
		_1 = ((_1 == null) ? null : ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketNormalColorInfo(_1.ColorId));
		_1 = ((_1 == null) ? null : ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketPartInfo(_1.PartId));
		_1 = ((_1 == null || _1.FromCatchPointId <= 0) ? null : ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCatchPointInfo(_1.FromCatchPointId));
		if (_1 == null || _1 == null || _1 == null || _1.ColorType == TaiWuXiShuaiCricketColorType.TaiWuXiShuaiCricketColorType_All)
		{
			_1 = 16164;
			return false;
		}
		_1 = 0;
		return true;
	}

	private static bool _0024eJc(ConfigDataTaiWuXiShuaiIdentifyInfo _1, ConfigDataTaiWuXiShuaiCricketNormalColorInfo _1, ConfigDataTaiWuXiShuaiCatchPointInfo _1)
	{
		if (_1.TargetCricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_TrueColor)
		{
			return (from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataTaiWuXiShuaiTrueColorCricketInfo()
				select keyValuePair.Value).Any((ConfigDataTaiWuXiShuaiTrueColorCricketInfo configDataTaiWuXiShuaiTrueColorCricketInfo) => configDataTaiWuXiShuaiTrueColorCricketInfo.GroupID == _1.TrueColorGroupId && configDataTaiWuXiShuaiTrueColorCricketInfo.Grade == _1.TargetGrade && (configDataTaiWuXiShuaiTrueColorCricketInfo.ColorType == TaiWuXiShuaiCricketColorType.TaiWuXiShuaiCricketColorType_All || configDataTaiWuXiShuaiTrueColorCricketInfo.ColorType == _1.ColorType));
		}
		List<ConfigDataTaiWuXiShuaiCricketPartInfo> partConfigs = (from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataTaiWuXiShuaiCricketPartInfo()
			select keyValuePair.Value into configDataTaiWuXiShuaiCricketPartInfo
			where configDataTaiWuXiShuaiCricketPartInfo.GroupID == _1.NormalPartGroupId
			select configDataTaiWuXiShuaiCricketPartInfo).ToList();
		return (from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataTaiWuXiShuaiCricketNormalColorInfo()
			select keyValuePair.Value into configDataTaiWuXiShuaiCricketNormalColorInfo
			where configDataTaiWuXiShuaiCricketNormalColorInfo.GroupID == _1.NormalColorGroupId && configDataTaiWuXiShuaiCricketNormalColorInfo.Grade <= _1.TargetGrade && configDataTaiWuXiShuaiCricketNormalColorInfo.ColorType == _1.ColorType
			select configDataTaiWuXiShuaiCricketNormalColorInfo).Any((ConfigDataTaiWuXiShuaiCricketNormalColorInfo configDataTaiWuXiShuaiCricketNormalColorInfo) => partConfigs.Any((ConfigDataTaiWuXiShuaiCricketPartInfo configDataTaiWuXiShuaiCricketPartInfo) => (configDataTaiWuXiShuaiCricketNormalColorInfo.Grade >= _1.TargetGrade) ? (configDataTaiWuXiShuaiCricketPartInfo.Grade <= _1.TargetGrade) : (configDataTaiWuXiShuaiCricketPartInfo.Grade == _1.TargetGrade)));
	}

	protected bool _0024EJc(ConfigDataTaiWuXiShuaiEntryInfo _1, int _1, out int _1)
	{
		if (_1 == null)
		{
			_1 = 16151;
			return false;
		}
		if (_1 <= 0 || _1.CurrencyItemId <= 0)
		{
			_1 = 0;
			return true;
		}
		if (!m_compBagBase._0024WhD(ItemType.ItemType_Item, _1.CurrencyItemId, _1))
		{
			_1 = 3002;
			return false;
		}
		_1 = 0;
		return true;
	}

	private static bool _0024fJc(ConfigDataTaiWuXiShuaiToolInfo _1, int _1, out int _1)
	{
		_1 = 0;
		if (_1 == null || _1 <= 0)
		{
			return false;
		}
		long num = (long)Math.Max(0, _1.CostItemCount) * (long)_1;
		if (num > int.MaxValue)
		{
			return false;
		}
		_1 = (int)num;
		return true;
	}

	private static bool _0024FJc(int _1, TaiWuXiShuaiCricketInfo _1, out ItemInfo _1, out int _1)
	{
		_1 = null;
		int num = _0024gJc(_1);
		if (num <= 0)
		{
			_1 = 0;
			return true;
		}
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(_1);
		if (configDataTaiWuXiShuaiEntryInfo == null)
		{
			_1 = 16151;
			return false;
		}
		if (configDataTaiWuXiShuaiEntryInfo.CurrencyItemId <= 0)
		{
			_1 = 0;
			return true;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataTaiWuXiShuaiEntryInfo.CurrencyItemId);
		if (configDataItemInfo == null)
		{
			_1 = 3005;
			return false;
		}
		_1 = new ItemInfo
		{
			ItemType = configDataItemInfo.ItemType,
			ItemId = configDataTaiWuXiShuaiEntryInfo.CurrencyItemId,
			Count = num
		};
		_1 = 0;
		return true;
	}

	private static int _0024gJc(TaiWuXiShuaiCricketInfo _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		if (_1.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Normal)
		{
			ConfigDataTaiWuXiShuaiCricketNormalColorInfo configDataTaiWuXiShuaiCricketNormalColorInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketNormalColorInfo(_1.ColorId);
			ConfigDataTaiWuXiShuaiCricketPartInfo configDataTaiWuXiShuaiCricketPartInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketPartInfo(_1.PartId);
			return (configDataTaiWuXiShuaiCricketNormalColorInfo?.SellPrice ?? 0) + (configDataTaiWuXiShuaiCricketPartInfo?.SellPriceAdd ?? 0);
		}
		if (_1.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_TrueColor)
		{
			return ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiTrueColorCricketInfo(_1.SpecialId)?.SellPrice ?? 0;
		}
		return ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiRareCricketInfo(_1.SpecialId)?.SellPrice ?? 0;
	}

	private int _0024GJc()
	{
		return (int)(m_compBasicCtxBase._0024NTd().ToUniversalTime() - InitUnixEpoch).TotalSeconds;
	}

	private static int _0024hJc(int _1, int _1, int _1)
	{
		if (_1 < _1)
		{
			_1 = _1;
		}
		if (_1 < _1)
		{
			return _1;
		}
		if (_1 <= _1)
		{
			return _1;
		}
		return _1;
	}

	protected static void _0024HJc(TaiWuXiShuaiCaptureSessionInfo _1, ConfigDataTaiWuXiShuaiToolInfo _1)
	{
		if (_1 == null || _1.GridInfos == null || _1 == null || _1.ToolEffects == null)
		{
			return;
		}
		int num = 0;
		bool flag = false;
		foreach (TaiWuXSToolEffectInfo toolEffect in _1.ToolEffects)
		{
			if (toolEffect.ToolType == TaiWuXiShuaiToolType.TaiWuXiShuaiToolType_ShowBest)
			{
				num = Math.Max(num, toolEffect.P1);
			}
			else if (toolEffect.ToolType == TaiWuXiShuaiToolType.TaiWuXiShuaiToolType_ShowColor)
			{
				flag = true;
			}
		}
		if (flag)
		{
			foreach (TaiWuXiShuaiCaptureGridInfo gridInfo in _1.GridInfos)
			{
				gridInfo.ColorRevealed = true;
			}
		}
		if (num <= 0)
		{
			return;
		}
		foreach (TaiWuXiShuaiCaptureGridInfo item in (from taiWuXiShuaiCaptureGridInfo in _1.GridInfos
			orderby (taiWuXiShuaiCaptureGridInfo.CricketInfo != null) ? taiWuXiShuaiCaptureGridInfo.CricketInfo.Grade : 0 descending, taiWuXiShuaiCaptureGridInfo.GridIndex
			select taiWuXiShuaiCaptureGridInfo).Take(num))
		{
			item.BestRevealed = true;
		}
	}
}
