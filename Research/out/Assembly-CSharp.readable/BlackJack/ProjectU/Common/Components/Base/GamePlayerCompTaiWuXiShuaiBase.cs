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

	private const int _0024VPb = 3;

	protected ITaiWuXiShuaiDataContainerBase m_dcBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompConditionBase m_compConditionBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected GamePlayerCompTaiWuXiShuaiBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "TaiWuXiShuai";
	}

	public override void _0024Bxd()
	{
		if (m_compOperationalActivityBase != null)
		{
			m_compOperationalActivityBase.EventOnOperationalActivityStarted -= (ILBOperationalActivityBase p1) =>
			{
				if (p1 != null)
				{
					ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = _0024ige(p1._0024eke());
					if (configDataTaiWuXiShuaiEntryInfo != null)
					{
						if (m_dcBase._0024TJE(configDataTaiWuXiShuaiEntryInfo.ID))
						{
							m_dcBase._0024uJE(configDataTaiWuXiShuaiEntryInfo.ID);
						}
						if (m_dcBase._0024sJE(configDataTaiWuXiShuaiEntryInfo.ID))
						{
							_0024pkc(configDataTaiWuXiShuaiEntryInfo);
						}
					}
				}
			};
		}
		base._0024Bxd();
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024NrB()._0024yRd();
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compConditionBase = _0024NrB()._0024aQD<IGamePlayerCompConditionBase>("Condition");
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBagBase = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		if (m_compOperationalActivityBase != null)
		{
			m_compOperationalActivityBase.EventOnOperationalActivityStarted += (ILBOperationalActivityBase p1) =>
			{
				if (p1 != null)
				{
					ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = _0024ige(p1._0024eke());
					if (configDataTaiWuXiShuaiEntryInfo != null)
					{
						if (m_dcBase._0024TJE(configDataTaiWuXiShuaiEntryInfo.ID))
						{
							m_dcBase._0024uJE(configDataTaiWuXiShuaiEntryInfo.ID);
						}
						if (m_dcBase._0024sJE(configDataTaiWuXiShuaiEntryInfo.ID))
						{
							_0024pkc(configDataTaiWuXiShuaiEntryInfo);
						}
					}
				}
			};
		}
		return true;
	}

	public bool _0024age(int p1, out int p2)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_TaiWuXiShuai, out p2))
		{
			return false;
		}
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(p1);
		if (configDataTaiWuXiShuaiEntryInfo == null)
		{
			p2 = 16151;
			return false;
		}
		if (configDataTaiWuXiShuaiEntryInfo.OpenCondition != null && configDataTaiWuXiShuaiEntryInfo.OpenCondition.Count > 0 && !m_compConditionBase._0024cQD(configDataTaiWuXiShuaiEntryInfo.OpenCondition, out p2))
		{
			return false;
		}
		if (configDataTaiWuXiShuaiEntryInfo.ActivityId > 0 && m_compOperationalActivityBase != null && !m_compOperationalActivityBase._0024MBe(configDataTaiWuXiShuaiEntryInfo.ActivityId, out p2, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		if (m_dcBase._0024RJE(p1) == null)
		{
			p2 = 16153;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024Age(int p1, int p2, out int p3)
	{
		if (!_0024age(p1, out p3))
		{
			return false;
		}
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(p1);
		if (configDataTaiWuXiShuaiEntryInfo == null || !configDataTaiWuXiShuaiEntryInfo.MapIdList.Contains(p2))
		{
			p3 = ((configDataTaiWuXiShuaiEntryInfo == null) ? 16151 : 16155);
			return false;
		}
		ConfigDataTaiWuXiShuaiMapInfo configDataTaiWuXiShuaiMapInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiMapInfo(p2);
		if (configDataTaiWuXiShuaiMapInfo == null)
		{
			p3 = 16154;
			return false;
		}
		if (configDataTaiWuXiShuaiMapInfo.UnlockConditionList != null && configDataTaiWuXiShuaiMapInfo.UnlockConditionList.Count > 0 && !m_compConditionBase._0024cQD(configDataTaiWuXiShuaiMapInfo.UnlockConditionList, out p3))
		{
			return false;
		}
		p3 = 0;
		return true;
	}

	public bool _0024bge(int p1, int p2, int p3, out int p4)
	{
		if (!_0024Age(p1, p2, out p4))
		{
			return false;
		}
		ConfigDataTaiWuXiShuaiMapInfo configDataTaiWuXiShuaiMapInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiMapInfo(p2);
		if (configDataTaiWuXiShuaiMapInfo == null || !configDataTaiWuXiShuaiMapInfo.CatchNodeIds.Contains(p3))
		{
			p4 = ((configDataTaiWuXiShuaiMapInfo == null) ? 16154 : 16158);
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCatchNodeInfo(p3) == null)
		{
			p4 = 16157;
			return false;
		}
		ConfigDataTaiWuXiShuaiNodeInfo configDataTaiWuXiShuaiNodeInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiNodeInfo(p3);
		if (configDataTaiWuXiShuaiNodeInfo == null || configDataTaiWuXiShuaiNodeInfo.NodeType != TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Catch)
		{
			p4 = ((configDataTaiWuXiShuaiNodeInfo == null) ? 16178 : 16179);
			return false;
		}
		if (configDataTaiWuXiShuaiNodeInfo.UnlockConditionList != null && configDataTaiWuXiShuaiNodeInfo.UnlockConditionList.Count > 0 && !m_compConditionBase._0024cQD(configDataTaiWuXiShuaiNodeInfo.UnlockConditionList, out p4))
		{
			return false;
		}
		p4 = 0;
		return true;
	}

	public bool _0024Bge(int p1, int p2, int p3, out int p4)
	{
		if (!_0024age(p1, out p4))
		{
			return false;
		}
		if (p3 <= 0)
		{
			p4 = 16181;
			return false;
		}
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(p1);
		ConfigDataTaiWuXiShuaiToolInfo configDataTaiWuXiShuaiToolInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiToolInfo(p2);
		if (configDataTaiWuXiShuaiEntryInfo == null || configDataTaiWuXiShuaiToolInfo == null)
		{
			p4 = ((configDataTaiWuXiShuaiEntryInfo == null) ? 16151 : 16165);
			return false;
		}
		if (!_0024tkc(configDataTaiWuXiShuaiToolInfo, p3, out var p5))
		{
			p4 = 16181;
			return false;
		}
		return _0024Skc(configDataTaiWuXiShuaiEntryInfo, p5, out p4);
	}

	public bool _0024cge(int p1, int p2, int p3, out int p4)
	{
		CaptureStartContext p5;
		return _0024lkc(p1, p2, p3, out p5, out p4);
	}

	public bool _0024Cge(int p1, long p2, int p3, out int p4)
	{
		CaptureToolUseContext p5;
		return _0024Lkc(p1, p2, p3, out p5, out p4);
	}

	public bool _0024dge(int p1, long p2, int p3, out int p4)
	{
		CaptureCommitContext p5;
		return _0024mkc(p1, p2, p3, out p5, out p4);
	}

	public bool _0024Dge(int p1, long p2, out int p3)
	{
		if (!_0024age(p1, out p3))
		{
			return false;
		}
		TaiWuXiShuaiCaptureSessionInfo taiWuXiShuaiCaptureSessionInfo = m_dcBase._0024HkE(p1);
		if (taiWuXiShuaiCaptureSessionInfo == null || taiWuXiShuaiCaptureSessionInfo.SessionId != p2 || taiWuXiShuaiCaptureSessionInfo.EntryId != p1)
		{
			p3 = 16161;
			return false;
		}
		p3 = 0;
		return true;
	}

	public bool _0024ege(int p1, IReadOnlyList<long> p2, out int p3)
	{
		if (!_0024age(p1, out p3))
		{
			return false;
		}
		if (p2 == null || p2.Count == 0)
		{
			p3 = 16190;
			return false;
		}
		HashSet<long> hashSet = new HashSet<long>();
		foreach (long item in p2)
		{
			if (item <= 0 || !hashSet.Add(item))
			{
				p3 = 16190;
				return false;
			}
			TaiWuXiShuaiCricketInfo taiWuXiShuaiCricketInfo = m_dcBase._0024WJE(p1, item);
			if (taiWuXiShuaiCricketInfo == null)
			{
				p3 = 16167;
				return false;
			}
			if (!_0024Tkc(p1, taiWuXiShuaiCricketInfo, out var _, out p3))
			{
				return false;
			}
		}
		p3 = 0;
		return true;
	}

	public bool _0024Ege(int p1, out int p2)
	{
		if (!_0024age(p1, out p2))
		{
			return false;
		}
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(p1);
		if (configDataTaiWuXiShuaiEntryInfo == null)
		{
			p2 = 16151;
			return false;
		}
		if (configDataTaiWuXiShuaiEntryInfo.CurrencyItemId > 0 && ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataTaiWuXiShuaiEntryInfo.CurrencyItemId) == null)
		{
			p2 = 3005;
			return false;
		}
		p2 = 0;
		return true;
	}

	protected bool _0024lkc(int p1, int p2, int p3, out CaptureStartContext p4, out int p5)
	{
		p4 = null;
		if (!_0024bge(p1, p2, p3, out p5))
		{
			return false;
		}
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(p1);
		ConfigDataTaiWuXiShuaiCatchNodeInfo configDataTaiWuXiShuaiCatchNodeInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCatchNodeInfo(p3);
		if (configDataTaiWuXiShuaiEntryInfo == null || configDataTaiWuXiShuaiCatchNodeInfo == null)
		{
			p5 = ((configDataTaiWuXiShuaiEntryInfo == null) ? 16151 : 16157);
			return false;
		}
		int num = _0024Ukc();
		if (!_0024Mkc(p1, num, out p5))
		{
			return false;
		}
		if (configDataTaiWuXiShuaiEntryInfo.CricketJarCapacity > 0 && m_dcBase._0024XJE(p1) >= configDataTaiWuXiShuaiEntryInfo.CricketJarCapacity)
		{
			p5 = 16160;
			return false;
		}
		TaiWuXiShuaiCatchNodeState taiWuXiShuaiCatchNodeState = m_dcBase._0024VJE(p1, p3, configDataTaiWuXiShuaiCatchNodeInfo.InitialCatchCount, num);
		_0024nkc(p1, configDataTaiWuXiShuaiCatchNodeInfo, taiWuXiShuaiCatchNodeState, num);
		if (taiWuXiShuaiCatchNodeState == null || taiWuXiShuaiCatchNodeState.CurrentCount <= 0)
		{
			p5 = 16159;
			return false;
		}
		p4 = new CaptureStartContext
		{
			EntryCfg = configDataTaiWuXiShuaiEntryInfo,
			CatchNodeCfg = configDataTaiWuXiShuaiCatchNodeInfo,
			CatchNodeState = taiWuXiShuaiCatchNodeState,
			NowTime = num
		};
		p5 = 0;
		return true;
	}

	protected bool _0024Lkc(int p1, long p2, int p3, out CaptureToolUseContext p4, out int p5)
	{
		p4 = null;
		if (!_0024age(p1, out p5))
		{
			return false;
		}
		TaiWuXiShuaiCaptureSessionInfo taiWuXiShuaiCaptureSessionInfo = m_dcBase._0024HkE(p1);
		if (taiWuXiShuaiCaptureSessionInfo == null || taiWuXiShuaiCaptureSessionInfo.EntryId != p1 || taiWuXiShuaiCaptureSessionInfo.SessionId != p2 || taiWuXiShuaiCaptureSessionInfo.State != TaiWuXiShuaiCaptureSessionState.Running)
		{
			p5 = 16161;
			return false;
		}
		if (_0024Ukc() > taiWuXiShuaiCaptureSessionInfo.EndTime)
		{
			taiWuXiShuaiCaptureSessionInfo.State = TaiWuXiShuaiCaptureSessionState.Expired;
			m_dcBase._0024ikE(p1);
			p5 = 16162;
			return false;
		}
		ConfigDataTaiWuXiShuaiToolInfo configDataTaiWuXiShuaiToolInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiToolInfo(p3);
		if (configDataTaiWuXiShuaiToolInfo == null)
		{
			p5 = 16165;
			return false;
		}
		if (taiWuXiShuaiCaptureSessionInfo.UsedToolCounts == null)
		{
			taiWuXiShuaiCaptureSessionInfo.UsedToolCounts = new Dictionary<int, int>();
		}
		taiWuXiShuaiCaptureSessionInfo.UsedToolCounts.TryGetValue(p3, out var value);
		if (configDataTaiWuXiShuaiToolInfo.LimitPerSession > 0 && value >= configDataTaiWuXiShuaiToolInfo.LimitPerSession)
		{
			p5 = 16166;
			return false;
		}
		if (m_dcBase._0024zJE(p1, p3) <= 0)
		{
			p5 = 16182;
			return false;
		}
		p4 = new CaptureToolUseContext
		{
			SessionInfo = taiWuXiShuaiCaptureSessionInfo,
			ToolCfg = configDataTaiWuXiShuaiToolInfo,
			UsedCount = value
		};
		p5 = 0;
		return true;
	}

	protected bool _0024mkc(int p1, long p2, int p3, out CaptureCommitContext p4, out int p5)
	{
		p4 = null;
		if (!_0024age(p1, out p5))
		{
			return false;
		}
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = m_dcBase._0024RJE(p1);
		TaiWuXiShuaiCaptureSessionInfo taiWuXiShuaiCaptureSessionInfo = m_dcBase._0024HkE(p1);
		if (taiWuXiShuaiEntryInfo == null || taiWuXiShuaiCaptureSessionInfo == null || taiWuXiShuaiCaptureSessionInfo.SessionId != p2 || taiWuXiShuaiCaptureSessionInfo.State != TaiWuXiShuaiCaptureSessionState.Running || taiWuXiShuaiCaptureSessionInfo.EntryId != p1)
		{
			p5 = 16161;
			return false;
		}
		int num = _0024Ukc();
		if (num > taiWuXiShuaiCaptureSessionInfo.EndTime)
		{
			taiWuXiShuaiCaptureSessionInfo.State = TaiWuXiShuaiCaptureSessionState.Expired;
			m_dcBase._0024ikE(p1);
			p5 = 16162;
			return false;
		}
		TaiWuXiShuaiCaptureGridInfo taiWuXiShuaiCaptureGridInfo = ((taiWuXiShuaiCaptureSessionInfo.GridInfos == null) ? null : taiWuXiShuaiCaptureSessionInfo.GridInfos.FirstOrDefault((TaiWuXiShuaiCaptureGridInfo taiWuXiShuaiCaptureGridInfo2) => taiWuXiShuaiCaptureGridInfo2.GridIndex == p3));
		if (taiWuXiShuaiCaptureGridInfo == null || taiWuXiShuaiCaptureGridInfo.CricketInfo == null)
		{
			p5 = 16163;
			return false;
		}
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(p1);
		ConfigDataTaiWuXiShuaiCatchNodeInfo configDataTaiWuXiShuaiCatchNodeInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCatchNodeInfo(taiWuXiShuaiCaptureSessionInfo.CatchNodeId);
		if (configDataTaiWuXiShuaiEntryInfo == null || configDataTaiWuXiShuaiCatchNodeInfo == null)
		{
			p5 = ((configDataTaiWuXiShuaiEntryInfo == null) ? 16151 : 16157);
			return false;
		}
		if (configDataTaiWuXiShuaiEntryInfo.CricketJarCapacity > 0 && m_dcBase._0024XJE(p1) >= configDataTaiWuXiShuaiEntryInfo.CricketJarCapacity)
		{
			p5 = 16160;
			return false;
		}
		p4 = new CaptureCommitContext
		{
			EntryInfo = taiWuXiShuaiEntryInfo,
			EntryCfg = configDataTaiWuXiShuaiEntryInfo,
			SessionInfo = taiWuXiShuaiCaptureSessionInfo,
			GridInfo = taiWuXiShuaiCaptureGridInfo,
			NowTime = num
		};
		p5 = 0;
		return true;
	}

	private bool _0024Mkc(int p1, int p2, out int p3)
	{
		TaiWuXiShuaiCaptureSessionInfo taiWuXiShuaiCaptureSessionInfo = m_dcBase._0024HkE(p1);
		if (taiWuXiShuaiCaptureSessionInfo == null)
		{
			p3 = 0;
			return true;
		}
		if (taiWuXiShuaiCaptureSessionInfo.State == TaiWuXiShuaiCaptureSessionState.Running && p2 <= taiWuXiShuaiCaptureSessionInfo.EndTime)
		{
			p3 = 16180;
			return false;
		}
		if (taiWuXiShuaiCaptureSessionInfo.State == TaiWuXiShuaiCaptureSessionState.Running)
		{
			taiWuXiShuaiCaptureSessionInfo.State = TaiWuXiShuaiCaptureSessionState.Expired;
		}
		m_dcBase._0024ikE(p1);
		p3 = 0;
		return true;
	}

	private void _0024nkc(int p1, ConfigDataTaiWuXiShuaiCatchNodeInfo p2, TaiWuXiShuaiCatchNodeState p3, int p4)
	{
		if (p3 == null || p2 == null)
		{
			return;
		}
		int num = Math.Max(0, p2.MaxCatchCount);
		p3.CurrentCount = _0024vkc(p3.CurrentCount, 0, num);
		int recoverIntervalOverrideSec = p2.RecoverIntervalOverrideSec;
		if (recoverIntervalOverrideSec <= 0)
		{
			if (p3.LastRecoverTime <= 0)
			{
				p3.LastRecoverTime = p4;
			}
			m_dcBase._0024wJE(p1, p3);
			return;
		}
		if (p3.CurrentCount >= num)
		{
			p3.LastRecoverTime = p4;
			m_dcBase._0024wJE(p1, p3);
			return;
		}
		if (p3.LastRecoverTime <= 0)
		{
			p3.LastRecoverTime = p4;
		}
		int num2 = Math.Max(0, p4 - p3.LastRecoverTime) / recoverIntervalOverrideSec;
		if (num2 <= 0)
		{
			m_dcBase._0024wJE(p1, p3);
			return;
		}
		p3.CurrentCount = Math.Min(num, p3.CurrentCount + num2);
		p3.LastRecoverTime = ((p3.CurrentCount >= num) ? p4 : (p3.LastRecoverTime + num2 * recoverIntervalOverrideSec));
		m_dcBase._0024wJE(p1, p3);
	}

	public bool _0024fge(int p1, IReadOnlyList<long> p2, out int p3)
	{
		if (!_0024age(p1, out p3))
		{
			return false;
		}
		if (p2 == null || p2.Count != 3)
		{
			p3 = 16189;
			return false;
		}
		HashSet<long> hashSet = new HashSet<long>();
		foreach (long item in p2)
		{
			if (item <= 0 || !hashSet.Add(item))
			{
				p3 = 16189;
				return false;
			}
			if (m_dcBase._0024WJE(p1, item) == null)
			{
				p3 = 16167;
				return false;
			}
		}
		p3 = 0;
		return true;
	}

	public virtual bool _0024Fge(int p1, long p2, out int p3)
	{
		CricketIdentifyContext p4;
		return _0024Nkc(p1, p2, out p4, out p3);
	}

	protected bool _0024Nkc(int p1, long p2, out CricketIdentifyContext p3, out int p4)
	{
		p3 = null;
		if (!_0024age(p1, out p4))
		{
			return false;
		}
		TaiWuXiShuaiCricketInfo taiWuXiShuaiCricketInfo = m_dcBase._0024WJE(p1, p2);
		if (taiWuXiShuaiCricketInfo == null || taiWuXiShuaiCricketInfo.CricketType != TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Normal || taiWuXiShuaiCricketInfo.Identified)
		{
			p4 = ((taiWuXiShuaiCricketInfo == null) ? 16167 : 16168);
			return false;
		}
		ConfigDataTaiWuXiShuaiIdentifyInfo configDataTaiWuXiShuaiIdentifyInfo = _0024rkc(taiWuXiShuaiCricketInfo.Grade);
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(p1);
		if (configDataTaiWuXiShuaiIdentifyInfo == null || configDataTaiWuXiShuaiEntryInfo == null)
		{
			p4 = ((configDataTaiWuXiShuaiIdentifyInfo == null) ? 16169 : 16151);
			return false;
		}
		if (!_0024Rkc(taiWuXiShuaiCricketInfo, out var p5, out var p6, out var p7, out p4))
		{
			return false;
		}
		if (!_0024skc(configDataTaiWuXiShuaiIdentifyInfo, p5, p7))
		{
			p4 = 16164;
			return false;
		}
		if (!_0024Skc(configDataTaiWuXiShuaiEntryInfo, configDataTaiWuXiShuaiIdentifyInfo.CostItemCount, out p4))
		{
			return false;
		}
		p3 = new CricketIdentifyContext
		{
			EntryCfg = configDataTaiWuXiShuaiEntryInfo,
			CricketInfo = taiWuXiShuaiCricketInfo,
			IdentifyCfg = configDataTaiWuXiShuaiIdentifyInfo,
			SourceColorCfg = p5,
			SourcePartCfg = p6,
			SourceCatchPointCfg = p7
		};
		p4 = 0;
		return true;
	}

	public bool _0024gge(int p1, int p2, out int p3)
	{
		if (!_0024age(p1, out p3))
		{
			return false;
		}
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(p1);
		TaiWuXSHandBookInfo taiWuXSHandBookInfo = configDataTaiWuXiShuaiEntryInfo?.HandbookRewards.FirstOrDefault((TaiWuXSHandBookInfo taiWuXSHandBookInfo2) => taiWuXSHandBookInfo2.XiShuaiNum == p2);
		if (configDataTaiWuXiShuaiEntryInfo == null || taiWuXSHandBookInfo == null)
		{
			p3 = ((configDataTaiWuXiShuaiEntryInfo == null) ? 16151 : 16170);
			return false;
		}
		if (m_dcBase._0024ekE(p1, p2))
		{
			p3 = 16172;
			return false;
		}
		if (m_dcBase._0024DkE(p1) < p2)
		{
			p3 = 16171;
			return false;
		}
		p3 = 0;
		return true;
	}

	public bool _0024Gge(int p1, int p2, int p3, out int p4)
	{
		return _0024okc(p1, p2, p3, TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Master, out p4);
	}

	public bool _0024hge(int p1, int p2, int p3, out int p4)
	{
		return _0024okc(p1, p2, p3, TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Treasure, out p4);
	}

	public bool _0024Hge(int p1, int p2, int p3, out int p4)
	{
		if (!_0024hge(p1, p2, p3, out p4))
		{
			return false;
		}
		if (m_dcBase._0024gkE(p1, p3))
		{
			p4 = 16177;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiTreasureNodeInfo(p3) == null)
		{
			p4 = 16175;
			return false;
		}
		p4 = 0;
		return true;
	}

	public ConfigDataTaiWuXiShuaiEntryInfo _0024ige(int p1)
	{
		foreach (KeyValuePair<int, ConfigDataTaiWuXiShuaiEntryInfo> item in ConfigDataLoader.Instance.GetAllConfigDataTaiWuXiShuaiEntryInfo())
		{
			if (item.Value.ActivityId == p1)
			{
				return item.Value;
			}
		}
		return null;
	}

	public TaiWuXiShuaiEntryInfo _0024Ige(int p1)
	{
		return m_dcBase._0024RJE(p1);
	}

	public IReadOnlyList<long> _0024jge(int p1)
	{
		return m_dcBase._0024yJE(p1);
	}

	public TaiWuXiShuaiCaptureSessionInfo _0024Jge(int p1)
	{
		return m_dcBase._0024HkE(p1);
	}

	public IEnumerable<TaiWuXiShuaiEntryInfo> _0024kge()
	{
		return m_dcBase._0024tJE();
	}

	public int _0024Kge(int p1, int p2, int p3)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = m_dcBase._0024RJE(p1);
		if (taiWuXiShuaiEntryInfo == null || taiWuXiShuaiEntryInfo.HandbookInfos == null)
		{
			return 0;
		}
		return Enumerable.Count(taiWuXiShuaiEntryInfo.HandbookInfos, (TaiWuXiShuaiHandbookInfo taiWuXiShuaiHandbookInfo) => (p2 <= 0 || taiWuXiShuaiHandbookInfo.Grade >= p2) && (p3 <= 0 || taiWuXiShuaiHandbookInfo.Grade <= p3));
	}

	public int _0024lge(int p1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = m_dcBase._0024RJE(p1);
		if (taiWuXiShuaiEntryInfo == null || taiWuXiShuaiEntryInfo.PassedMasterNodeIds == null)
		{
			return 0;
		}
		return Enumerable.Count(taiWuXiShuaiEntryInfo.PassedMasterNodeIds, (KeyValuePair<int, bool> keyValuePair) => keyValuePair.Value && ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiMasterNodeInfo(keyValuePair.Key) != null);
	}

	public bool _0024Lge(int p1, int p2)
	{
		bool flag = p1 > 0 && p2 == 0;
		bool flag2 = p1 == 0 && p2 > 0;
		if (!flag && !flag2)
		{
			return false;
		}
		if (flag)
		{
			if (ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiMasterNodeInfo(p1) == null)
			{
				return false;
			}
			bool value = default;
			foreach (TaiWuXiShuaiEntryInfo item in m_dcBase._0024tJE())
			{
				if ((item?.PassedMasterNodeIds != null && item.PassedMasterNodeIds.TryGetValue(p1, out value)) & value)
				{
					return true;
				}
			}
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (TaiWuXiShuaiEntryInfo item2 in m_dcBase._0024tJE())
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
		return hashSet.Count >= p2;
	}

	public virtual bool _0024Mge(int p1, out int p2)
	{
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(p1);
		if (configDataTaiWuXiShuaiEntryInfo == null)
		{
			p2 = 16151;
			return false;
		}
		if (!m_dcBase._0024SJE(p1))
		{
			p2 = 16153;
			return false;
		}
		_0024pkc(configDataTaiWuXiShuaiEntryInfo);
		p2 = 0;
		return true;
	}

	public bool _0024mge(IReadOnlyList<TaiWuXiShuaiCricketInfo> p1, ConfigDataTaiWuXiShuaiMasterNodeInfo p2, out TaiWuXiShuaiBattleCalcResult p3, out int p4)
	{
		int p5 = m_compBasicCtxBase._0024YJD().Next();
		return TaiWuXiShuaiHelper.Instance._0024EKc(p1, p2, p5, out p3, out p4);
	}

	protected bool _0024okc(int p1, int p2, int p3, TaiWuXiShuaiNodeType p4, out int p5)
	{
		if (!_0024Age(p1, p2, out p5))
		{
			return false;
		}
		ConfigDataTaiWuXiShuaiMapInfo configDataTaiWuXiShuaiMapInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiMapInfo(p2);
		if (configDataTaiWuXiShuaiMapInfo == null || !configDataTaiWuXiShuaiMapInfo.OtherNodeIds.Contains(p3))
		{
			if (configDataTaiWuXiShuaiMapInfo == null)
			{
				p5 = 16154;
			}
			else
			{
				switch (p4)
				{
				case TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Master:
					p5 = 16174;
					break;
				case TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Treasure:
					p5 = 16176;
					break;
				default:
					p5 = 16179;
					break;
				}
			}
			return false;
		}
		ConfigDataTaiWuXiShuaiNodeInfo configDataTaiWuXiShuaiNodeInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiNodeInfo(p3);
		if (configDataTaiWuXiShuaiNodeInfo == null || configDataTaiWuXiShuaiNodeInfo.NodeType != p4)
		{
			p5 = ((configDataTaiWuXiShuaiNodeInfo == null) ? 16178 : 16179);
			return false;
		}
		if (configDataTaiWuXiShuaiNodeInfo.UnlockConditionList != null && configDataTaiWuXiShuaiNodeInfo.UnlockConditionList.Count > 0 && !m_compConditionBase._0024cQD(configDataTaiWuXiShuaiNodeInfo.UnlockConditionList, out p5))
		{
			return false;
		}
		p5 = 0;
		return true;
	}

	private void _0024Okc(ILBOperationalActivityBase p1)
	{
		if (p1 == null)
		{
			return;
		}
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = _0024ige(p1._0024eke());
		if (configDataTaiWuXiShuaiEntryInfo != null)
		{
			if (m_dcBase._0024TJE(configDataTaiWuXiShuaiEntryInfo.ID))
			{
				m_dcBase._0024uJE(configDataTaiWuXiShuaiEntryInfo.ID);
			}
			if (m_dcBase._0024sJE(configDataTaiWuXiShuaiEntryInfo.ID))
			{
				_0024pkc(configDataTaiWuXiShuaiEntryInfo);
			}
		}
	}

	private void _0024pkc(ConfigDataTaiWuXiShuaiEntryInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		m_dcBase._0024UJE(p1.ID, p1.CricketLuckMin);
		_0024Pkc(p1);
		if (p1.InitCrickets == null || p1.InitCrickets.Count == 0)
		{
			return;
		}
		DateTime dateTime = m_compBasicCtxBase._0024PUd();
		int p2 = _0024Qkc(dateTime);
		foreach (TaiWuXSInitCricketInfo initCricket in p1.InitCrickets)
		{
			TaiWuXiShuaiCricketInfo taiWuXiShuaiCricketInfo = _0024qkc(p1, initCricket);
			if (taiWuXiShuaiCricketInfo == null)
			{
				_0024qrB("TaiWuXiShuai init cricket config invalid, EntryId:{0}, RareId:{1}, TrueColorId:{2}, ColorId:{3}, PartId:{4}, CatchNodeId:{5}, CatchPointId:{6}", p1.ID, initCricket?.RareCricketId ?? 0, initCricket?.TrueColorId ?? 0, initCricket?.NormalColorId ?? 0, initCricket?.NormalPartId ?? 0, initCricket?.FromCatchNodeId ?? 0, initCricket?.FromCatchPointId ?? 0);
			}
			else
			{
				taiWuXiShuaiCricketInfo.CricketUid = m_dcBase._0024bkE(p1.ID);
				if (taiWuXiShuaiCricketInfo.CricketUid <= 0)
				{
					_0024qrB("TaiWuXiShuai alloc init cricket uid failed, EntryId:{0}", p1.ID);
				}
				else
				{
					taiWuXiShuaiCricketInfo.GotTime = dateTime;
					m_dcBase._0024BkE(p1.ID, taiWuXiShuaiCricketInfo);
					m_dcBase._0024dkE(p1.ID, taiWuXiShuaiCricketInfo, p2);
				}
			}
		}
	}

	private void _0024Pkc(ConfigDataTaiWuXiShuaiEntryInfo p1)
	{
		if (p1.InitItems == null || p1.InitItems.Count == 0)
		{
			return;
		}
		foreach (TaiWuXSInitIteminfo initItem in p1.InitItems)
		{
			if (initItem == null || initItem.ID <= 0 || initItem.Count <= 0 || ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiToolInfo(initItem.ID) == null)
			{
				_0024qrB("TaiWuXiShuai init item config invalid, EntryId:{0}, ToolId:{1}, Count:{2}", p1.ID, initItem?.ID ?? 0, initItem?.Count ?? 0);
			}
			else
			{
				m_dcBase._0024akE(p1.ID, initItem.ID, initItem.Count);
			}
		}
	}

	private TaiWuXiShuaiCricketInfo _0024qkc(ConfigDataTaiWuXiShuaiEntryInfo p1, TaiWuXSInitCricketInfo p2)
	{
		if (p1 == null || p2 == null || p2.RareCricketId < 0 || p2.TrueColorId < 0 || p2.NormalColorId < 0 || p2.NormalPartId < 0 || p2.FromCatchNodeId <= 0 || p2.FromCatchPointId <= 0)
		{
			return null;
		}
		ConfigDataTaiWuXiShuaiCatchNodeInfo configDataTaiWuXiShuaiCatchNodeInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCatchNodeInfo(p2.FromCatchNodeId);
		ConfigDataTaiWuXiShuaiCatchPointInfo configDataTaiWuXiShuaiCatchPointInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCatchPointInfo(p2.FromCatchPointId);
		bool flag = p1.MapIdList != null && p1.MapIdList.Any((int p3) =>
		{
			ConfigDataTaiWuXiShuaiMapInfo configDataTaiWuXiShuaiMapInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiMapInfo(p3);
			return configDataTaiWuXiShuaiMapInfo != null && configDataTaiWuXiShuaiMapInfo.CatchNodeIds != null && configDataTaiWuXiShuaiMapInfo.CatchNodeIds.Contains(p2.FromCatchNodeId);
		});
		if (configDataTaiWuXiShuaiCatchNodeInfo == null || configDataTaiWuXiShuaiCatchPointInfo == null || !flag || configDataTaiWuXiShuaiCatchNodeInfo.CatchPointIds == null || !configDataTaiWuXiShuaiCatchNodeInfo.CatchPointIds.Contains(configDataTaiWuXiShuaiCatchPointInfo.ID))
		{
			return null;
		}
		bool flag2 = p2.RareCricketId > 0;
		bool flag3 = p2.TrueColorId > 0;
		bool flag4 = p2.NormalColorId > 0 || p2.NormalPartId > 0;
		if ((flag4 && (p2.NormalColorId <= 0 || p2.NormalPartId <= 0)) || (flag2 ? 1 : 0) + (flag3 ? 1 : 0) + (flag4 ? 1 : 0) != 1)
		{
			return null;
		}
		if (flag2)
		{
			ConfigDataTaiWuXiShuaiRareCricketInfo configDataTaiWuXiShuaiRareCricketInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiRareCricketInfo(p2.RareCricketId);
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
			ConfigDataTaiWuXiShuaiTrueColorCricketInfo configDataTaiWuXiShuaiTrueColorCricketInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiTrueColorCricketInfo(p2.TrueColorId);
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
		ConfigDataTaiWuXiShuaiCricketNormalColorInfo configDataTaiWuXiShuaiCricketNormalColorInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketNormalColorInfo(p2.NormalColorId);
		ConfigDataTaiWuXiShuaiCricketPartInfo configDataTaiWuXiShuaiCricketPartInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketPartInfo(p2.NormalPartId);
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

	private static int _0024Qkc(DateTime p1)
	{
		if (!(p1 == default(DateTime)))
		{
			return (int)(p1.ToUniversalTime() - InitUnixEpoch).TotalSeconds;
		}
		return 0;
	}

	protected ConfigDataTaiWuXiShuaiIdentifyInfo _0024rkc(int p1)
	{
		foreach (KeyValuePair<int, ConfigDataTaiWuXiShuaiIdentifyInfo> item in ConfigDataLoader.Instance.GetAllConfigDataTaiWuXiShuaiIdentifyInfo())
		{
			if (item.Value.SourceGrade == p1)
			{
				return item.Value;
			}
		}
		return null;
	}

	protected bool _0024Rkc(TaiWuXiShuaiCricketInfo p1, out ConfigDataTaiWuXiShuaiCricketNormalColorInfo p2, out ConfigDataTaiWuXiShuaiCricketPartInfo p3, out ConfigDataTaiWuXiShuaiCatchPointInfo p4, out int p5)
	{
		p2 = ((p1 == null) ? null : ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketNormalColorInfo(p1.ColorId));
		p3 = ((p1 == null) ? null : ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketPartInfo(p1.PartId));
		p4 = ((p1 == null || p1.FromCatchPointId <= 0) ? null : ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCatchPointInfo(p1.FromCatchPointId));
		if (p2 == null || p3 == null || p4 == null || p2.ColorType == TaiWuXiShuaiCricketColorType.TaiWuXiShuaiCricketColorType_All)
		{
			p5 = 16164;
			return false;
		}
		p5 = 0;
		return true;
	}

	private static bool _0024skc(ConfigDataTaiWuXiShuaiIdentifyInfo p1, ConfigDataTaiWuXiShuaiCricketNormalColorInfo p2, ConfigDataTaiWuXiShuaiCatchPointInfo p3)
	{
		if (p1.TargetCricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_TrueColor)
		{
			return (from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataTaiWuXiShuaiTrueColorCricketInfo()
				select keyValuePair.Value).Any((ConfigDataTaiWuXiShuaiTrueColorCricketInfo configDataTaiWuXiShuaiTrueColorCricketInfo) => configDataTaiWuXiShuaiTrueColorCricketInfo.GroupID == p3.TrueColorGroupId && configDataTaiWuXiShuaiTrueColorCricketInfo.Grade == p1.TargetGrade && (configDataTaiWuXiShuaiTrueColorCricketInfo.ColorType == TaiWuXiShuaiCricketColorType.TaiWuXiShuaiCricketColorType_All || configDataTaiWuXiShuaiTrueColorCricketInfo.ColorType == p2.ColorType));
		}
		List<ConfigDataTaiWuXiShuaiCricketPartInfo> partConfigs = (from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataTaiWuXiShuaiCricketPartInfo()
			select keyValuePair.Value into configDataTaiWuXiShuaiCricketPartInfo
			where configDataTaiWuXiShuaiCricketPartInfo.GroupID == p3.NormalPartGroupId
			select configDataTaiWuXiShuaiCricketPartInfo).ToList();
		return (from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataTaiWuXiShuaiCricketNormalColorInfo()
			select keyValuePair.Value into configDataTaiWuXiShuaiCricketNormalColorInfo
			where configDataTaiWuXiShuaiCricketNormalColorInfo.GroupID == p3.NormalColorGroupId && configDataTaiWuXiShuaiCricketNormalColorInfo.Grade <= p1.TargetGrade && configDataTaiWuXiShuaiCricketNormalColorInfo.ColorType == p2.ColorType
			select configDataTaiWuXiShuaiCricketNormalColorInfo).Any((ConfigDataTaiWuXiShuaiCricketNormalColorInfo configDataTaiWuXiShuaiCricketNormalColorInfo) => partConfigs.Any((ConfigDataTaiWuXiShuaiCricketPartInfo configDataTaiWuXiShuaiCricketPartInfo) => (configDataTaiWuXiShuaiCricketNormalColorInfo.Grade >= p1.TargetGrade) ? (configDataTaiWuXiShuaiCricketPartInfo.Grade <= p1.TargetGrade) : (configDataTaiWuXiShuaiCricketPartInfo.Grade == p1.TargetGrade)));
	}

	protected bool _0024Skc(ConfigDataTaiWuXiShuaiEntryInfo p1, int p2, out int p3)
	{
		if (p1 == null)
		{
			p3 = 16151;
			return false;
		}
		if (p2 <= 0 || p1.CurrencyItemId <= 0)
		{
			p3 = 0;
			return true;
		}
		if (!m_compBagBase._0024YiD(ItemType.ItemType_Item, p1.CurrencyItemId, p2))
		{
			p3 = 3002;
			return false;
		}
		p3 = 0;
		return true;
	}

	private static bool _0024tkc(ConfigDataTaiWuXiShuaiToolInfo p1, int p2, out int p3)
	{
		p3 = 0;
		if (p1 == null || p2 <= 0)
		{
			return false;
		}
		long num = (long)Math.Max(0, p1.CostItemCount) * (long)p2;
		if (num > int.MaxValue)
		{
			return false;
		}
		p3 = (int)num;
		return true;
	}

	private static bool _0024Tkc(int p1, TaiWuXiShuaiCricketInfo p2, out ItemInfo p3, out int p4)
	{
		p3 = null;
		int num = _0024ukc(p2);
		if (num <= 0)
		{
			p4 = 0;
			return true;
		}
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(p1);
		if (configDataTaiWuXiShuaiEntryInfo == null)
		{
			p4 = 16151;
			return false;
		}
		if (configDataTaiWuXiShuaiEntryInfo.CurrencyItemId <= 0)
		{
			p4 = 0;
			return true;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataTaiWuXiShuaiEntryInfo.CurrencyItemId);
		if (configDataItemInfo == null)
		{
			p4 = 3005;
			return false;
		}
		p3 = new ItemInfo
		{
			ItemType = configDataItemInfo.ItemType,
			ItemId = configDataTaiWuXiShuaiEntryInfo.CurrencyItemId,
			Count = num
		};
		p4 = 0;
		return true;
	}

	private static int _0024ukc(TaiWuXiShuaiCricketInfo p1)
	{
		if (p1 == null)
		{
			return 0;
		}
		if (p1.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Normal)
		{
			ConfigDataTaiWuXiShuaiCricketNormalColorInfo configDataTaiWuXiShuaiCricketNormalColorInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketNormalColorInfo(p1.ColorId);
			ConfigDataTaiWuXiShuaiCricketPartInfo configDataTaiWuXiShuaiCricketPartInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketPartInfo(p1.PartId);
			return (configDataTaiWuXiShuaiCricketNormalColorInfo?.SellPrice ?? 0) + (configDataTaiWuXiShuaiCricketPartInfo?.SellPriceAdd ?? 0);
		}
		if (p1.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_TrueColor)
		{
			return ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiTrueColorCricketInfo(p1.SpecialId)?.SellPrice ?? 0;
		}
		return ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiRareCricketInfo(p1.SpecialId)?.SellPrice ?? 0;
	}

	private int _0024Ukc()
	{
		return (int)(m_compBasicCtxBase._0024PUd().ToUniversalTime() - InitUnixEpoch).TotalSeconds;
	}

	private static int _0024vkc(int p1, int p2, int p3)
	{
		if (p3 < p2)
		{
			p3 = p2;
		}
		if (p1 < p2)
		{
			return p2;
		}
		if (p1 <= p3)
		{
			return p1;
		}
		return p3;
	}

	protected static void _0024Vkc(TaiWuXiShuaiCaptureSessionInfo p1, ConfigDataTaiWuXiShuaiToolInfo p2)
	{
		if (p1 == null || p1.GridInfos == null || p2 == null || p2.ToolEffects == null)
		{
			return;
		}
		int num = 0;
		bool flag = false;
		foreach (TaiWuXSToolEffectInfo toolEffect in p2.ToolEffects)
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
			foreach (TaiWuXiShuaiCaptureGridInfo gridInfo in p1.GridInfos)
			{
				gridInfo.ColorRevealed = true;
			}
		}
		if (num <= 0)
		{
			return;
		}
		foreach (TaiWuXiShuaiCaptureGridInfo item in (from taiWuXiShuaiCaptureGridInfo in p1.GridInfos
			orderby (taiWuXiShuaiCaptureGridInfo.CricketInfo != null) ? taiWuXiShuaiCaptureGridInfo.CricketInfo.Grade : 0 descending, taiWuXiShuaiCaptureGridInfo.GridIndex
			select taiWuXiShuaiCaptureGridInfo).Take(num))
		{
			item.BestRevealed = true;
		}
	}
}
