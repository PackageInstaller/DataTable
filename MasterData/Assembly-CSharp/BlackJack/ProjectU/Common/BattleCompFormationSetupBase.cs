using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.Common;

public abstract class BattleCompFormationSetupBase : BattleCompBase, IBattleCompFormationSetupBase, IBattleCompBase, IBattleFormationSetupBase
{
	public class GridActorSetup
	{
		public Grid2D m_grid2D;

		public BattleActorPlayer m_actor;
	}

	public struct PlayerAndTeam
	{
		public string m_playerCtxKey;

		public BattleTeamType m_teamType;

		public int m_teamId;
	}

	[CompilerGenerated]
	private Action<List<PlayerAndTeam>> _0024wR;

	[CompilerGenerated]
	private Action _0024WR;

	[CompilerGenerated]
	private Action<BattleTeamPlayer> _0024xR;

	[CompilerGenerated]
	private Action<BattleActorBase, Grid2D> _0024XR;

	[CompilerGenerated]
	private Action<BattleActorBase, BattleActorBase, Grid2D, Grid2D> _0024yR;

	[CompilerGenerated]
	private Action<BattleActorBase, Grid2D> _0024YR;

	[CompilerGenerated]
	private Action<BattleActorBase> _0024zR;

	[CompilerGenerated]
	private Action<BattleActorFaBao> _0024ZR;

	[CompilerGenerated]
	private Action<BattleActorFaBao> _0024as;

	[CompilerGenerated]
	private Action<BattleTeamPlayer> _0024As;

	[CompilerGenerated]
	private Action<BattleTeamPlayer> _0024bs;

	[CompilerGenerated]
	private Action<ControllerId> _0024Bs;

	[CompilerGenerated]
	private Action<ControllerId> _0024cs;

	[CompilerGenerated]
	private Action<ControllerId, int> _0024Cs;

	[CompilerGenerated]
	private Action _0024ds;

	[CompilerGenerated]
	private Action<ControllerId> _0024Ds;

	[CompilerGenerated]
	private Action _0024es;

	[CompilerGenerated]
	private Action<ControllerId, int, int, int> _0024Es;

	[CompilerGenerated]
	private Action<ControllerId, int, int, int> _0024fs;

	[CompilerGenerated]
	private Action<ControllerId, int, int, int, int> _0024Fs;

	protected BattleCompMap m_compMap;

	protected IBattleCompActorContainer m_compActorContainer;

	protected IBattleCompController m_compController;

	protected IBattleCompRecord m_compRecord;

	protected bool m_isStarted;

	protected bool m_isAllSetupEnd;

	protected readonly List<BattleTeamPlayer> m_attackPlayerTeamList = new List<BattleTeamPlayer>();

	private readonly HashSet<ControllerId> _0024gs = new HashSet<ControllerId>();

	protected int m_attackPlayerTeamCount;

	protected readonly List<BattleTeamPlayer> m_defendPlayerTeamList = new List<BattleTeamPlayer>();

	protected int m_defendPlayerTeamCount;

	private readonly HashSet<ControllerId> _0024Gs = new HashSet<ControllerId>();

	protected List<BattleTeamPlayer> m_curWorkingTeamList = new List<BattleTeamPlayer>();

	protected List<ControllerId> m_confirmedControllerIds = new List<ControllerId>();

	protected uint m_curWorkingTeamStartTime;

	protected List<PlayerTeamBattleFormationInfo> m_playerInitFormations;

	private readonly Dictionary<string, List<int>> _0024hs = new Dictionary<string, List<int>>();

	private readonly Dictionary<string, List<int>> _0024Hs = new Dictionary<string, List<int>>();

	protected readonly Dictionary<ControllerId, string> m_controllerId2UserId = new Dictionary<ControllerId, string>();

	private readonly Dictionary<ControllerId, Dictionary<int, int>> _0024is = new Dictionary<ControllerId, Dictionary<int, int>>();

	private readonly Dictionary<string, ControllerId> _0024Is = new Dictionary<string, ControllerId>();

	protected readonly Dictionary<ControllerId, DateTime> m_controllerIdConfirmTimes = new Dictionary<ControllerId, DateTime>();

	protected uint m_confirmStartDuration;

	protected uint m_confirmTimeout;

	private Random _0024js;

	public event Action<List<PlayerAndTeam>> EventOnFormationSetupStart
	{
		[CompilerGenerated]
		add
		{
			Action<List<PlayerAndTeam>> action = _0024wR;
			Action<List<PlayerAndTeam>> action2;
			do
			{
				action2 = action;
				Action<List<PlayerAndTeam>> value2 = (Action<List<PlayerAndTeam>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024wR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<List<PlayerAndTeam>> action = _0024wR;
			Action<List<PlayerAndTeam>> action2;
			do
			{
				action2 = action;
				Action<List<PlayerAndTeam>> value2 = (Action<List<PlayerAndTeam>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024wR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnFormationSetupEnd
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024WR;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024WR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024WR;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024WR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<BattleTeamPlayer> EventOnTeamFormationSetupStart
	{
		[CompilerGenerated]
		add
		{
			Action<BattleTeamPlayer> action = _0024xR;
			Action<BattleTeamPlayer> action2;
			do
			{
				action2 = action;
				Action<BattleTeamPlayer> value2 = (Action<BattleTeamPlayer>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024xR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleTeamPlayer> action = _0024xR;
			Action<BattleTeamPlayer> action2;
			do
			{
				action2 = action;
				Action<BattleTeamPlayer> value2 = (Action<BattleTeamPlayer>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024xR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<BattleActorBase, Grid2D> EventOnActorFormationSetup
	{
		[CompilerGenerated]
		add
		{
			Action<BattleActorBase, Grid2D> action = _0024XR;
			Action<BattleActorBase, Grid2D> action2;
			do
			{
				action2 = action;
				Action<BattleActorBase, Grid2D> value2 = (Action<BattleActorBase, Grid2D>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024XR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleActorBase, Grid2D> action = _0024XR;
			Action<BattleActorBase, Grid2D> action2;
			do
			{
				action2 = action;
				Action<BattleActorBase, Grid2D> value2 = (Action<BattleActorBase, Grid2D>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024XR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<BattleActorBase, BattleActorBase, Grid2D, Grid2D> EventOnActorFormationExchangePose
	{
		[CompilerGenerated]
		add
		{
			Action<BattleActorBase, BattleActorBase, Grid2D, Grid2D> action = _0024yR;
			Action<BattleActorBase, BattleActorBase, Grid2D, Grid2D> action2;
			do
			{
				action2 = action;
				Action<BattleActorBase, BattleActorBase, Grid2D, Grid2D> value2 = (Action<BattleActorBase, BattleActorBase, Grid2D, Grid2D>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024yR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleActorBase, BattleActorBase, Grid2D, Grid2D> action = _0024yR;
			Action<BattleActorBase, BattleActorBase, Grid2D, Grid2D> action2;
			do
			{
				action2 = action;
				Action<BattleActorBase, BattleActorBase, Grid2D, Grid2D> value2 = (Action<BattleActorBase, BattleActorBase, Grid2D, Grid2D>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024yR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<BattleActorBase, Grid2D> EventOnActorFormationMove
	{
		[CompilerGenerated]
		add
		{
			Action<BattleActorBase, Grid2D> action = _0024YR;
			Action<BattleActorBase, Grid2D> action2;
			do
			{
				action2 = action;
				Action<BattleActorBase, Grid2D> value2 = (Action<BattleActorBase, Grid2D>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024YR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleActorBase, Grid2D> action = _0024YR;
			Action<BattleActorBase, Grid2D> action2;
			do
			{
				action2 = action;
				Action<BattleActorBase, Grid2D> value2 = (Action<BattleActorBase, Grid2D>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024YR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<BattleActorBase> EventOnActorFormationRemove
	{
		[CompilerGenerated]
		add
		{
			Action<BattleActorBase> action = _0024zR;
			Action<BattleActorBase> action2;
			do
			{
				action2 = action;
				Action<BattleActorBase> value2 = (Action<BattleActorBase>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024zR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleActorBase> action = _0024zR;
			Action<BattleActorBase> action2;
			do
			{
				action2 = action;
				Action<BattleActorBase> value2 = (Action<BattleActorBase>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024zR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<BattleActorFaBao> EventOnFaBaoActorFormationSetup
	{
		[CompilerGenerated]
		add
		{
			Action<BattleActorFaBao> action = _0024ZR;
			Action<BattleActorFaBao> action2;
			do
			{
				action2 = action;
				Action<BattleActorFaBao> value2 = (Action<BattleActorFaBao>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024ZR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleActorFaBao> action = _0024ZR;
			Action<BattleActorFaBao> action2;
			do
			{
				action2 = action;
				Action<BattleActorFaBao> value2 = (Action<BattleActorFaBao>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024ZR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<BattleActorFaBao> EventOnFaBaoActorFormationRemove
	{
		[CompilerGenerated]
		add
		{
			Action<BattleActorFaBao> action = _0024as;
			Action<BattleActorFaBao> action2;
			do
			{
				action2 = action;
				Action<BattleActorFaBao> value2 = (Action<BattleActorFaBao>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024as, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleActorFaBao> action = _0024as;
			Action<BattleActorFaBao> action2;
			do
			{
				action2 = action;
				Action<BattleActorFaBao> value2 = (Action<BattleActorFaBao>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024as, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<BattleTeamPlayer> EventOnTeamFormationSetupEnd
	{
		[CompilerGenerated]
		add
		{
			Action<BattleTeamPlayer> action = _0024As;
			Action<BattleTeamPlayer> action2;
			do
			{
				action2 = action;
				Action<BattleTeamPlayer> value2 = (Action<BattleTeamPlayer>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024As, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleTeamPlayer> action = _0024As;
			Action<BattleTeamPlayer> action2;
			do
			{
				action2 = action;
				Action<BattleTeamPlayer> value2 = (Action<BattleTeamPlayer>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024As, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<BattleTeamPlayer> EventOnTeamCancelFormationSetup
	{
		[CompilerGenerated]
		add
		{
			Action<BattleTeamPlayer> action = _0024bs;
			Action<BattleTeamPlayer> action2;
			do
			{
				action2 = action;
				Action<BattleTeamPlayer> value2 = (Action<BattleTeamPlayer>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024bs, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleTeamPlayer> action = _0024bs;
			Action<BattleTeamPlayer> action2;
			do
			{
				action2 = action;
				Action<BattleTeamPlayer> value2 = (Action<BattleTeamPlayer>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024bs, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId> EventOnTeamFormationConfirmTimeOut
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId> action = _0024Bs;
			Action<ControllerId> action2;
			do
			{
				action2 = action;
				Action<ControllerId> value2 = (Action<ControllerId>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Bs, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId> action = _0024Bs;
			Action<ControllerId> action2;
			do
			{
				action2 = action;
				Action<ControllerId> value2 = (Action<ControllerId>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Bs, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId> EventOnTeamFormationTimeOutGiveUp
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId> action = _0024cs;
			Action<ControllerId> action2;
			do
			{
				action2 = action;
				Action<ControllerId> value2 = (Action<ControllerId>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024cs, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId> action = _0024cs;
			Action<ControllerId> action2;
			do
			{
				action2 = action;
				Action<ControllerId> value2 = (Action<ControllerId>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024cs, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, int> EventOnSetPlayerActorInFormationFail
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, int> action = _0024Cs;
			Action<ControllerId, int> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int> value2 = (Action<ControllerId, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Cs, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, int> action = _0024Cs;
			Action<ControllerId, int> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int> value2 = (Action<ControllerId, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Cs, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnAllPlayerGetReady
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024ds;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024ds, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024ds;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024ds, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId> EventOnRaiseControllerGetReady
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId> action = _0024Ds;
			Action<ControllerId> action2;
			do
			{
				action2 = action;
				Action<ControllerId> value2 = (Action<ControllerId>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Ds, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId> action = _0024Ds;
			Action<ControllerId> action2;
			do
			{
				action2 = action;
				Action<ControllerId> value2 = (Action<ControllerId>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Ds, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnFormationSetupAllTeamStarted
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024es;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024es, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024es;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024es, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, int, int, int> EventOnReInforceActorFormationSetup
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, int, int, int> action = _0024Es;
			Action<ControllerId, int, int, int> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, int, int> value2 = (Action<ControllerId, int, int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Es, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, int, int, int> action = _0024Es;
			Action<ControllerId, int, int, int> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, int, int> value2 = (Action<ControllerId, int, int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Es, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, int, int, int> EventOnReInforceActorFormationRemove
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, int, int, int> action = _0024fs;
			Action<ControllerId, int, int, int> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, int, int> value2 = (Action<ControllerId, int, int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024fs, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, int, int, int> action = _0024fs;
			Action<ControllerId, int, int, int> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, int, int> value2 = (Action<ControllerId, int, int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024fs, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, int, int, int, int> EventOnReInforceActorFormationMove
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, int, int, int, int> action = _0024Fs;
			Action<ControllerId, int, int, int, int> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, int, int, int> value2 = (Action<ControllerId, int, int, int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Fs, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, int, int, int, int> action = _0024Fs;
			Action<ControllerId, int, int, int, int> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, int, int, int> value2 = (Action<ControllerId, int, int, int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Fs, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected BattleCompFormationSetupBase(IBattleCompOwner _1, List<PlayerTeamBattleFormationInfo> _1, uint _1)
		: base(_1)
	{
		m_playerInitFormations = _1;
		m_confirmTimeout = _1;
	}

	public override bool _0024BDC()
	{
		if (!base._0024BDC())
		{
			return false;
		}
		if (!BattleInitFormationInfosVerifier._0024onA(m_playerInitFormations))
		{
			DebugUtility._0024rdb("BattleCompFormationSetupBase::Init fail m_playerInitFormations = null");
			return false;
		}
		m_compMap = (BattleCompMap)m_owner._0024QCd();
		m_compActorContainer = m_owner._0024rCd();
		m_compController = m_owner._0024PCd();
		m_compRecord = m_owner._0024vCd();
		_0024js = new Random(m_compBasicCtx._0024HDC());
		return true;
	}

	public override bool _0024iUC()
	{
		if (!base._0024iUC())
		{
			return false;
		}
		_0024ymA(m_playerInitFormations);
		_0024ayC();
		return true;
	}

	protected bool _0024ymA(List<PlayerTeamBattleFormationInfo> _1)
	{
		if (_1 == null)
		{
			return true;
		}
		foreach (PlayerTeamBattleFormationInfo item in _1)
		{
			switch (ControllerIdHelper._0024deb(item.m_controllerId))
			{
			case BattleCamp.Attack:
				m_attackPlayerTeamCount++;
				break;
			case BattleCamp.Defend:
				m_defendPlayerTeamCount++;
				break;
			}
		}
		foreach (PlayerTeamBattleFormationInfo item2 in _1)
		{
			m_compController._0024RDC(item2.m_controllerId, item2.IsRealPlayer);
			m_controllerId2UserId.set_Item(item2.m_controllerId, item2.m_playerCtxKey);
			_0024Is.set_Item(item2.m_playerCtxKey, item2.m_controllerId);
		}
		foreach (PlayerTeamBattleFormationInfo item3 in _1)
		{
			BattleTeamPlayer battleTeamPlayer = _0024IMA(item3);
			if (item3.m_battleCamp == BattleCamp.Attack)
			{
				m_attackPlayerTeamList.Add(battleTeamPlayer);
				_0024gs.Add(battleTeamPlayer._0024oHA());
			}
			else if (item3.m_battleCamp == BattleCamp.Defend)
			{
				m_defendPlayerTeamList.Add(battleTeamPlayer);
				_0024Gs.Add(battleTeamPlayer._0024oHA());
			}
			_0024oMA(battleTeamPlayer);
			_0024HMA(battleTeamPlayer._0024EIA());
		}
		return true;
	}

	public virtual void _0024RxC()
	{
		if (!m_isStarted)
		{
			m_isStarted = true;
		}
		if (_0024YmA())
		{
			_0024VXC();
			_0024rxC();
			return;
		}
		_0024VXC();
		List<BattleTeamPlayer> list = _0024PxC();
		if (list != null)
		{
			_0024jMA(list);
		}
		_0024OMA();
	}

	private bool _0024YmA()
	{
		return m_compBasicCtx._0024dDC().IsSkipInit;
	}

	public int _0024sxC(BattleTeamType _1)
	{
		int num = 0;
		foreach (BattleTeamPlayer attackPlayerTeam in m_attackPlayerTeamList)
		{
			foreach (BattleActorBase item in attackPlayerTeam._0024JHA())
			{
				if (item._0024gFC() == _1)
				{
					num++;
				}
			}
		}
		foreach (BattleTeamPlayer defendPlayerTeam in m_defendPlayerTeamList)
		{
			foreach (BattleActorBase item2 in defendPlayerTeam._0024JHA())
			{
				if (item2._0024gFC() == _1)
				{
					num++;
				}
			}
		}
		return num;
	}

	public List<int> _0024SxC(ControllerId _1)
	{
		string text = _0024BXC(_1);
		return _0024TXC(text);
	}

	public IList<int> _0024txC(string _1)
	{
		if (_0024Hs.ContainsKey(_1))
		{
			return _0024Hs.get_Item(_1);
		}
		return EnumerableEmptyRefs.EmptyInts;
	}

	public int _0024TxC(string _1)
	{
		return _0024TXC(_1).Count;
	}

	public int _0024uxC(ControllerId _1)
	{
		if (m_controllerId2UserId.ContainsKey(_1))
		{
			return _0024TxC(m_controllerId2UserId.get_Item(_1));
		}
		return 0;
	}

	public FormationPlayerInfo _0024UxC(ControllerId _1)
	{
		foreach (PlayerTeamBattleFormationInfo playerInitFormation in m_playerInitFormations)
		{
			if (playerInitFormation.m_controllerId == _1)
			{
				return playerInitFormation.m_playerInfo;
			}
		}
		return null;
	}

	public Dictionary<string, List<int>> _0024vxC()
	{
		return _0024hs;
	}

	public bool _0024VxC(ControllerId _1, long _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	public virtual bool _0024wxC()
	{
		return true;
	}

	public List<ControllerId> _0024WxC()
	{
		return null;
	}

	public virtual int _0024xxC(ControllerId _1)
	{
		return 0;
	}

	public bool _0024XxC(ControllerId _1, List<int> _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	public bool _0024yxC(ControllerId _1, List<int> _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	public void _0024YxC(ControllerId _1, int _1, List<int> _1, List<int> _1, List<CharInstanceInfo> _1)
	{
	}

	public void _0024zxC(ControllerId _1, int _1, List<int> _1, List<int> _1, List<CharInstanceInfo> _1)
	{
	}

	public virtual void _0024ZxC(ControllerId _1, List<int> _1)
	{
	}

	public long _0024aXC()
	{
		return 0L;
	}

	public virtual DateTime _0024AXC()
	{
		return DateTime.MinValue;
	}

	public IEnumerable<ControllerId> _0024bXC(BattleCamp _1)
	{
		return _1 switch
		{
			BattleCamp.Attack => (IEnumerable<ControllerId>)_0024gs, 
			BattleCamp.Defend => _0024Gs, 
			_ => EnumerableEmptyRefs.EmptyControllerIds, 
		};
	}

	public string _0024BXC(ControllerId _1)
	{
		m_controllerId2UserId.TryGetValue(_1, out var value);
		return value;
	}

	public bool _0024cXC(ControllerId _1, Dictionary<int, int> _1, out int _1)
	{
		if (_0024fXC())
		{
			_1 = 1046;
			return false;
		}
		m_compRecord._0024zAd(_1, _1);
		foreach (KeyValuePair<int, int> item in _1)
		{
			if (m_compActorContainer._0024oUC(item.Key) is BattleActorChar battleActorChar && item.Value != 0)
			{
				battleActorChar._0024PI(item.Value);
			}
		}
		_1 = 0;
		return true;
	}

	public List<int> _0024CXC(ControllerId _1)
	{
		return m_compRecord._0024ZAd(_1);
	}

	public void _0024dXC(string _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1)
	{
	}

	public virtual bool _0024DXC(ControllerId _1, List<int> _1, long _1, out int _1)
	{
		_1 = 13851;
		return false;
	}

	protected virtual bool _0024eXC(ControllerId _1, int _1)
	{
		return true;
	}

	public CharInstanceInfo _0024EXC(BattleActorBase _1)
	{
		if (!(_1 is BattleActorPlayer battleActorPlayer))
		{
			return null;
		}
		ControllerId controllerId = battleActorPlayer._0024UJC();
		int num = battleActorPlayer._0024MIC();
		if (!_0024eXC(controllerId, num))
		{
			return null;
		}
		CharInstanceInfo charInstanceInfo = null;
		if (battleActorPlayer._0024Nj())
		{
			charInstanceInfo = _0024yXC(num);
		}
		if (charInstanceInfo == null)
		{
			charInstanceInfo = _0024eMA(controllerId, num);
		}
		return charInstanceInfo;
	}

	public void _0024zmA()
	{
		foreach (KeyValuePair<string, List<int>> item in _0024hs)
		{
			item.Value.Clear();
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = m_compBasicCtx._0024dDC();
		foreach (BattleTeamPlayer item2 in _0024ZmA())
		{
			string text = item2._0024EIA();
			foreach (BattleActorBase item3 in item2._0024JHA())
			{
				if (item3 is BattleActorPlayer battleActorPlayer && !configDataBattleSceneInfo._0024KnA(battleActorPlayer._0024AFC()))
				{
					_0024aMA(text, battleActorPlayer);
				}
			}
		}
	}

	private IEnumerable<BattleTeamPlayer> _0024ZmA()
	{
		foreach (BattleTeamPlayer attackPlayerTeam in m_attackPlayerTeamList)
		{
			yield return attackPlayerTeam;
		}
		foreach (BattleTeamPlayer defendPlayerTeam in m_defendPlayerTeamList)
		{
			yield return defendPlayerTeam;
		}
	}

	private void _0024aMA(string _1, BattleActorPlayer _1)
	{
		if (!_0024hs.ContainsKey(_1))
		{
			_0024hs.Add(_1, new List<int>());
		}
		if (!_0024TXC(_1).Contains(_1._0024MIC()))
		{
			_0024hs.get_Item(_1).Add(_1._0024MIC());
			DebugUtility._0024qdb("m_userId2FormationCharIds -> AddFormationCharId formationCharIds:{0} playerCtxKey:{1}", _0024hs.get_Item(_1).Count, _1);
		}
	}

	private void _0024AMA(string _1, BattleActorPlayer _1)
	{
		if (_0024hs.ContainsKey(_1))
		{
			_0024hs.get_Item(_1).Remove(_1._0024MIC());
		}
	}

	public bool _0024fXC()
	{
		return m_isAllSetupEnd;
	}

	public bool _0024FXC()
	{
		if (m_isStarted && m_confirmedControllerIds.Count == m_curWorkingTeamList.Count)
		{
			return true;
		}
		return false;
	}

	public bool _0024gXC(ControllerId _1)
	{
		return m_confirmedControllerIds.Contains(_1);
	}

	public List<ConfActorPose> _0024GXC()
	{
		return _0024bMA(BattleCamp.Attack);
	}

	public List<ConfActorPose> _0024hXC()
	{
		return _0024bMA(BattleCamp.Defend);
	}

	protected List<ConfActorPose> _0024bMA(BattleCamp _1)
	{
		return _1 switch
		{
			BattleCamp.Attack => (List<ConfActorPose>)m_compBasicCtx._0024dDC().AttackTeamFormationGrids, 
			BattleCamp.Defend => m_compBasicCtx._0024dDC().DefendTeamFormationGrids, 
			_ => null, 
		};
	}

	public List<ConfActorPose> _0024HXC(ControllerId _1)
	{
		BattleCamp battleCamp = ControllerIdHelper._0024deb(_1);
		int num = _0024CMA(battleCamp);
		if (num == 1)
		{
			return _0024bMA(battleCamp);
		}
		List<ConfActorPose> list = _0024bMA(battleCamp);
		int num2 = list.Count / num;
		if (list.Count % num > 0)
		{
			num2++;
		}
		int num3 = _0024BMA(_1);
		int num4 = num3 * num2;
		int count = num2;
		if (num4 > 0 && num4 * num2 > list.Count)
		{
			count = list.Count - num3 * num2;
		}
		return list.GetRange(num4, count);
	}

	private int _0024BMA(ControllerId _1)
	{
		switch (_1)
		{
		case ControllerId.ControllerId_AttackPlayer0:
		case ControllerId.ControllerId_DefendPlayer0:
			return 0;
		case ControllerId.ControllerId_AttackPlayer1:
		case ControllerId.ControllerId_DefendPlayer1:
			return 1;
		case ControllerId.ControllerId_AttackPlayer2:
		case ControllerId.ControllerId_DefendPlayer2:
			return 2;
		default:
			return -1;
		}
	}

	private List<BattleTeamPlayer> _0024cMA(BattleCamp _1)
	{
		return _1 switch
		{
			BattleCamp.Attack => m_attackPlayerTeamList, 
			BattleCamp.Defend => m_defendPlayerTeamList, 
			_ => null, 
		};
	}

	private int _0024CMA(BattleCamp _1)
	{
		return _1 switch
		{
			BattleCamp.Attack => m_attackPlayerTeamCount, 
			BattleCamp.Defend => m_defendPlayerTeamCount, 
			_ => 0, 
		};
	}

	public bool _0024iXC()
	{
		if (m_curWorkingTeamList == null || m_curWorkingTeamList.Count == 0)
		{
			return true;
		}
		return _0024OxC(m_curWorkingTeamList.get_Item(0));
	}

	public abstract bool _0024OxC(BattleTeamPlayer _1);

	public abstract bool _0024pxC(BattleTeamPlayer _1);

	protected int _0024dMA(BattleTeamPlayer _1, bool _1 = false)
	{
		int num = 0;
		foreach (BattleActorBase item in _1._0024JHA(_1: true))
		{
			if (item._0024ZfC() == BattleActorSourceType.Formation)
			{
				if (_1 && item._0024aFC() == BattleActorType.FaBao)
				{
					num++;
				}
				else if (!_1 && item._0024aFC() != BattleActorType.FaBao)
				{
					num++;
				}
			}
		}
		return num;
	}

	public virtual bool _0024IXC(ControllerId _1, CharInstanceInfo _1, Grid2D _1, out int _1)
	{
		if (!_0024jXC(_1, _1, _1, out _1))
		{
			return false;
		}
		PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem = _0024vXC(_1).m_reforceItems.Find((PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem2) => reInforceItem2.m_charId == _1.m_charId);
		if (reInforceItem != null && _0024QXC(_1, reInforceItem.m_charId, reInforceItem.m_skillId, out _1))
		{
			return false;
		}
		if (m_compActorContainer._0024uUC(_1) is BattleActorPlayer battleActorPlayer)
		{
			_0024GMA(battleActorPlayer);
		}
		BattleActorPlayer battleActorPlayer2 = _0024EMA(_1, _1, _1);
		battleActorPlayer2._0024oj(_1._0024RFb());
		_0024KMA(_1, battleActorPlayer2, _1);
		return true;
	}

	public virtual bool _0024jXC(ControllerId _1, CharInstanceInfo _1, Grid2D _1, out int _1)
	{
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			_1 = 0;
			return true;
		}
		if (!_0024UMA(_1))
		{
			_1 = 1003;
			return false;
		}
		if (_0024gXC(_1))
		{
			_1 = 1003;
			return false;
		}
		if (!_0024AyC(_1, _1, out _1))
		{
			return false;
		}
		BattleGrid battleGrid = m_compMap._0024AeC(_1);
		if (battleGrid == null)
		{
			_1 = 1014;
			return false;
		}
		if (!_0024kXC(_1, _1))
		{
			_1 = 1012;
			return false;
		}
		if (!_0024DMA(_1.m_charId, battleGrid, out _1))
		{
			return false;
		}
		BattleTeamPlayer battleTeamPlayer = _0024vMA(_1);
		if (!_0024HXC(_1).Exists((ConfActorPose confActorPose) => confActorPose.X == _1.m_x && confActorPose.Y == _1.m_y))
		{
			_1 = 1007;
			return false;
		}
		BattleActorChar battleActorChar = battleGrid._0024JH();
		if (battleActorChar == null && _0024OxC(battleTeamPlayer))
		{
			_1 = 1002;
			return false;
		}
		if (battleActorChar != null && battleActorChar._0024GFC() != battleTeamPlayer)
		{
			_1 = 1006;
			return false;
		}
		PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem = _0024vXC(_1).m_reforceItems.Find((PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem2) => reInforceItem2.m_charId == _1.m_charId);
		if (reInforceItem != null && !_0024rXC(_1, reInforceItem.m_charId, reInforceItem.m_skillId, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	private bool _0024DMA(int _1, BattleGrid _1, out int _1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		if (configDataCharacterInfo == null)
		{
			_1 = 1012;
			return false;
		}
		if (!_1._0024gH(configDataCharacterInfo.MoveType))
		{
			_1 = 1013;
			return false;
		}
		if (!_0024JXC(_1, _1, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	protected virtual bool _0024JXC(int _1, BattleGrid _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024kXC(ControllerId _1, CharInstanceInfo _1)
	{
		return true;
	}

	protected CharInstanceInfo _0024eMA(ControllerId _1, int _1)
	{
		return null;
	}

	private BattleActorPlayer _0024EMA(ControllerId _1, CharInstanceInfo _1, Grid2D _1)
	{
		BattleTeamPlayer battleTeamPlayer = _0024vMA(_1);
		int num = _0024FMA(battleTeamPlayer._0024hHA(), _1.m_charId);
		BattleActorPose? battleActorPose = _0024sMA(battleTeamPlayer._0024hHA(), _1);
		BattleActorPlayer battleActorPlayer = m_compActorContainer._0024AvC(BattleActorSourceType.Formation, battleTeamPlayer, _1, battleActorPose.Value, num, null, 0);
		if (battleActorPlayer == null)
		{
			throw new Exception("BattleCompActorContainer::CreatePlayerActor error");
		}
		_0024aMA(battleTeamPlayer._0024EIA(), battleActorPlayer);
		return battleActorPlayer;
	}

	protected BattleActorPlayer _0024fMA(BattleTeamPlayer _1, CharInstanceInfo _1, BattleActorPose _1)
	{
		int num = _0024FMA(_1._0024hHA(), _1.m_charId);
		BattleActorPlayer battleActorPlayer = m_compActorContainer._0024AvC(BattleActorSourceType.Formation, _1, _1, _1, num, null, 0);
		if (battleActorPlayer == null)
		{
			throw new Exception("BattleCompActorContainer::CreatePlayerActor error");
		}
		_0024aMA(_1._0024EIA(), battleActorPlayer);
		return battleActorPlayer;
	}

	private int _0024FMA(BattleTeamType _1, int _1)
	{
		return _0024WMA(_1, _1)?.ActorId ?? 0;
	}

	public virtual bool _0024KXC(ControllerId _1, int _1, Grid2D _1, out int _1)
	{
		if (!_0024lXC(_1, _1, _1, out _1))
		{
			return false;
		}
		if (!(m_compActorContainer._0024oUC(_1) is BattleActorChar battleActorChar))
		{
			return false;
		}
		BattleActorChar battleActorChar2 = m_compMap._0024AeC(_1)._0024JH();
		if (battleActorChar2 != null)
		{
			Grid2D grid2D = battleActorChar._0024lFC();
			Grid2D grid2D2 = battleActorChar2._0024lFC();
			m_compActorContainer._0024fvC(battleActorChar, battleActorChar2);
			_0024lMA(battleActorChar, battleActorChar2, grid2D, grid2D2);
		}
		else
		{
			BattleTeamPlayer battleTeamPlayer = _0024vMA(_1);
			BattleActorPose? battleActorPose = _0024sMA(battleTeamPlayer._0024hHA(), _1);
			m_compActorContainer._0024EvC(battleActorChar, battleActorPose.Value);
			_0024LMA(battleActorChar, battleActorPose.Value.m_location);
		}
		return true;
	}

	public bool _0024lXC(ControllerId _1, int _1, Grid2D _1, out int _1)
	{
		_1 = 0;
		if (!_0024UMA(_1))
		{
			_1 = 1003;
			return false;
		}
		if (_0024gXC(_1))
		{
			_1 = 1003;
			return false;
		}
		BattleTeamPlayer battleTeamPlayer = _0024vMA(_1);
		if (!_0024sMA(battleTeamPlayer._0024hHA(), _1).HasValue)
		{
			_1 = 1007;
			return false;
		}
		BattleActorChar battleActorChar = battleTeamPlayer._0024gIA(_1);
		if (battleActorChar == null || !battleActorChar._0024jIC())
		{
			_1 = 1005;
			return false;
		}
		BattleGrid battleGrid = m_compMap._0024AeC(_1);
		if (!_0024gMA(battleActorChar, battleGrid, out _1))
		{
			return false;
		}
		BattleActorChar battleActorChar2 = battleGrid._0024JH();
		if (battleActorChar2 != null)
		{
			BattleGrid battleGrid2 = battleActorChar._0024SFC();
			if (!_0024gMA(battleActorChar2, battleGrid2, out _1))
			{
				return false;
			}
			if (battleActorChar2._0024GFC() != battleTeamPlayer)
			{
				_1 = 1006;
				return false;
			}
			if (!_0024byC(battleActorChar2))
			{
				_1 = 1008;
				return false;
			}
		}
		return true;
	}

	public bool _0024LXC(BattleTeamBase _1, int _1, Grid2D _1, out int _1)
	{
		_1 = 0;
		if (!(_1 is BattleTeamPlayer battleTeamPlayer))
		{
			_1 = 1003;
			return false;
		}
		if (_0024gXC(_1._0024oHA()))
		{
			_1 = 1003;
			return false;
		}
		if (!_0024sMA(_1._0024hHA(), _1).HasValue)
		{
			_1 = 1007;
			return false;
		}
		BattleActorChar battleActorChar = battleTeamPlayer._0024gIA(_1);
		if (battleActorChar == null || !battleActorChar._0024jIC())
		{
			_1 = 1005;
			return false;
		}
		BattleGrid battleGrid = m_compMap._0024AeC(_1);
		if (!_0024gMA(battleActorChar, battleGrid, out _1))
		{
			return false;
		}
		BattleActorChar battleActorChar2 = battleGrid._0024JH();
		if (battleActorChar2 != null)
		{
			BattleGrid battleGrid2 = battleActorChar._0024SFC();
			if (!_0024gMA(battleActorChar2, battleGrid2, out _1))
			{
				return false;
			}
			if (battleActorChar2._0024GFC() != _1)
			{
				_1 = 1006;
				return false;
			}
			if (!_0024byC(battleActorChar2))
			{
				_1 = 1008;
				return false;
			}
		}
		return true;
	}

	public virtual bool _0024mXC(BattleTeamBase _1, int _1, Grid2D _1, out int _1)
	{
		if (!_0024LXC(_1, _1, _1, out _1))
		{
			return false;
		}
		if (!(m_compActorContainer._0024oUC(_1) is BattleActorChar battleActorChar))
		{
			return false;
		}
		BattleActorChar battleActorChar2 = m_compMap._0024AeC(_1)._0024JH();
		if (battleActorChar2 != null)
		{
			Grid2D grid2D = battleActorChar._0024lFC();
			Grid2D grid2D2 = battleActorChar2._0024lFC();
			m_compActorContainer._0024fvC(battleActorChar, battleActorChar2);
			_0024lMA(battleActorChar, battleActorChar2, grid2D, grid2D2);
		}
		else
		{
			BattleActorPose? battleActorPose = _0024sMA(_1._0024hHA(), _1);
			m_compActorContainer._0024EvC(battleActorChar, battleActorPose.Value);
			_0024LMA(battleActorChar, battleActorPose.Value.m_location);
		}
		return true;
	}

	private bool _0024gMA(BattleActorChar _1, BattleGrid _1, out int _1)
	{
		if (!_1._0024gH(_1._0024jI()))
		{
			_1 = 1013;
			return false;
		}
		if (!_0024JXC(_1._0024MIC(), _1, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	public virtual bool _0024MXC(ControllerId _1, int _1, out int _1)
	{
		_1 = 0;
		if (!_0024nXC(_1, _1, out _1))
		{
			return false;
		}
		BattleActorPlayer battleActorPlayer = m_compActorContainer._0024oUC(_1) as BattleActorPlayer;
		_0024GMA(battleActorPlayer);
		return true;
	}

	public virtual bool _0024nXC(ControllerId _1, int _1, out int _1)
	{
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			_1 = 0;
			return true;
		}
		if (!_0024UMA(_1))
		{
			_1 = 1003;
			return false;
		}
		if (_0024gXC(_1))
		{
			_1 = 1003;
			return false;
		}
		BattleActorChar battleActorChar = _0024vMA(_1)._0024gIA(_1);
		if (battleActorChar == null || !battleActorChar._0024jIC())
		{
			_1 = 1005;
			return false;
		}
		if (!_0024ByC(battleActorChar))
		{
			_1 = 1020;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected void _0024GMA(BattleActorChar _1)
	{
		if (_1 == null)
		{
			return;
		}
		m_compActorContainer._0024DvC(_1);
		m_compActorContainer._0024HvC(_1._0024AFC());
		if (_1._0024GFC() is BattleTeamPlayer battleTeamPlayer)
		{
			if (_1._0024jIC())
			{
				_0024AMA(battleTeamPlayer._0024EIA(), _1 as BattleActorPlayer);
			}
			_0024mMA(_1);
		}
	}

	public bool _0024NXC(ControllerId _1, FaBaoInstanceInfo _1, int _1, out int _1)
	{
		if (!_0024oXC(_1, _1, _1, out _1))
		{
			return false;
		}
		BattleTeamPlayer battleTeamPlayer = _0024vMA(_1);
		BattleActorFaBao battleActorFaBao = m_compActorContainer._0024cvC(BattleActorSourceType.Formation, battleTeamPlayer, _1, _1);
		DebugUtility._0024qdb("SetFaBaoActorInFormation fabao id:{0}, actor id:{1}, slotId:{2}", _1.FaBaoId, battleActorFaBao._0024AFC(), _1);
		_0024MMA(battleActorFaBao);
		return true;
	}

	public bool _0024oXC(ControllerId _1, FaBaoInstanceInfo _1, int _1, out int _1)
	{
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			_1 = 0;
			return true;
		}
		if (!_0024UMA(_1))
		{
			_1 = 1003;
			return false;
		}
		if (_0024gXC(_1))
		{
			_1 = 1003;
			return false;
		}
		if (!_0024VMA(_1, _1.FaBaoId, _1, out _1))
		{
			return false;
		}
		ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(_1.FaBaoId);
		if (configDataFaBaoInfo == null)
		{
			_1 = 13000;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataFaBaoInfo.CharacterID) == null)
		{
			_1 = 13000;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024OXC(ControllerId _1, int _1, out int _1)
	{
		if (!_0024pXC(_1, _1, out _1))
		{
			return false;
		}
		BattleTeamPlayer battleTeamPlayer = _0024vMA(_1);
		int num = battleTeamPlayer._0024PiA(_1);
		battleTeamPlayer._0024piA(0, num);
		BattleActorFaBao battleActorFaBao = battleTeamPlayer._0024GIA(_1);
		_0024GMA(battleActorFaBao);
		_0024nMA(battleActorFaBao);
		return true;
	}

	public bool _0024pXC(ControllerId _1, int _1, out int _1)
	{
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			_1 = 0;
			return true;
		}
		if (!_0024UMA(_1))
		{
			_1 = 1003;
			return false;
		}
		if (_0024gXC(_1))
		{
			_1 = 1003;
			return false;
		}
		BattleTeamPlayer battleTeamPlayer = _0024vMA(_1);
		BattleActorFaBao battleActorFaBao = battleTeamPlayer._0024GIA(_1);
		if (battleActorFaBao == null)
		{
			_1 = 1005;
			return false;
		}
		if (battleTeamPlayer._0024PiA(_1) == 0)
		{
			_1 = 1005;
			return false;
		}
		if (!battleActorFaBao._0024kIC())
		{
			_1 = 1090;
			return false;
		}
		if (!_0024ByC(battleActorFaBao))
		{
			_1 = 1020;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024PXC(ControllerId _1, int _1, int _1, int _1, int _1, out int _1)
	{
		if (!_0024qXC(_1, _1, _1, _1, _1, out _1))
		{
			return false;
		}
		BattleActorChar battleActorChar = (m_compActorContainer._0024MUC(_1) as BattleTeamPlayer)._0024FIA(_1);
		if (battleActorChar != null && !_0024MXC(_1, battleActorChar._0024AFC(), out _1))
		{
			return false;
		}
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _0024vXC(_1);
		if (playerTeamBattleFormationInfo == null)
		{
			_1 = 1003;
			return false;
		}
		playerTeamBattleFormationInfo.m_reforceItems.Add(new PlayerTeamBattleFormationInfo.ReInforceItem
		{
			m_charId = _1,
			m_skillId = _1,
			m_skinId = _1,
			m_star = _1
		});
		if (_0024Es != null)
		{
			_0024Es(_1, _1, _1, playerTeamBattleFormationInfo.m_reforceItems.Count - 1);
		}
		_1 = 0;
		return true;
	}

	public bool _0024qXC(ControllerId _1, int _1, int _1, int _1, int _1, out int _1)
	{
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			_1 = 0;
			return true;
		}
		BattleBase battleBase = m_owner as BattleBase;
		if (!battleBase._0024CyA())
		{
			_1 = 1119;
			return false;
		}
		if (battleBase._0024xXA())
		{
			_1 = 1130;
			return false;
		}
		if (!_0024UMA(_1))
		{
			_1 = 1003;
			return false;
		}
		if (_0024gXC(_1))
		{
			_1 = 1003;
			return false;
		}
		if (!_0024hMA(_1, _1, _1, _1, _1, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	protected bool _0024hMA(ControllerId _1, int _1, int _1, int _1, int _1, out int _1)
	{
		if (!(m_compActorContainer._0024MUC(_1) is BattleTeamPlayer battleTeamPlayer))
		{
			_1 = 1004;
			return false;
		}
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _0024vXC(_1);
		if (playerTeamBattleFormationInfo == null)
		{
			_1 = 1003;
			return false;
		}
		if (playerTeamBattleFormationInfo.m_reforceItems.Find((PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem) => reInforceItem.m_charId == _1 && reInforceItem.m_skillId == _1) != null)
		{
			_1 = 1125;
			return false;
		}
		if (playerTeamBattleFormationInfo.m_reforceItems.Count >= ConfigDataCharacterReInforceInfo.S_FORMATION_NUM_MAX)
		{
			_1 = 1123;
			return false;
		}
		List<CareerType> list = new List<CareerType>();
		foreach (PlayerTeamBattleFormationInfo.ReInforceItem reforceItem in playerTeamBattleFormationInfo.m_reforceItems)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(reforceItem.m_charId);
			if (configDataCharacterInfo == null)
			{
				_1 = 1012;
				return false;
			}
			if (list.Contains(configDataCharacterInfo.Career))
			{
				_1 = 1124;
				return false;
			}
			list.Add(configDataCharacterInfo.Career);
		}
		BattleActorChar battleActorChar = battleTeamPlayer._0024FIA(_1);
		if (battleActorChar != null && !_0024nXC(_1, battleActorChar._0024AFC(), out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024QXC(ControllerId _1, int _1, int _1, out int _1)
	{
		if (!_0024rXC(_1, _1, _1, out _1))
		{
			return false;
		}
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _0024vXC(_1);
		if (playerTeamBattleFormationInfo == null)
		{
			_1 = 1003;
			return false;
		}
		int num = playerTeamBattleFormationInfo.m_reforceItems.FindIndex((PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem) => reInforceItem.m_charId == _1 && reInforceItem.m_skillId == _1);
		if (num >= 0)
		{
			playerTeamBattleFormationInfo.m_reforceItems.RemoveAt(num);
		}
		if (_0024fs != null)
		{
			_0024fs(_1, _1, _1, num);
		}
		_1 = 0;
		return true;
	}

	public bool _0024rXC(ControllerId _1, int _1, int _1, out int _1)
	{
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			_1 = 0;
			return true;
		}
		if ((m_owner as BattleBase)._0024xXA())
		{
			_1 = 1130;
			return false;
		}
		if (!_0024UMA(_1))
		{
			_1 = 1003;
			return false;
		}
		if (_0024gXC(_1))
		{
			_1 = 1003;
			return false;
		}
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _0024vXC(_1);
		if (playerTeamBattleFormationInfo == null)
		{
			_1 = 1003;
			return false;
		}
		if (playerTeamBattleFormationInfo.m_reforceItems.Find((PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem) => reInforceItem.m_charId == _1 && reInforceItem.m_skillId == _1) == null)
		{
			_1 = 1126;
			return false;
		}
		_1 = 0;
		return true;
	}

	public List<PlayerTeamBattleFormationInfo.ReInforceItem> _0024OuC(ControllerId _1)
	{
		List<PlayerTeamBattleFormationInfo.ReInforceItem> list = new List<PlayerTeamBattleFormationInfo.ReInforceItem>();
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _0024vXC(_1);
		if (playerTeamBattleFormationInfo != null)
		{
			list.AddRange(playerTeamBattleFormationInfo.m_reforceItems);
		}
		return list;
	}

	public bool _0024RXC(ControllerId _1, int _1, int _1, out int _1)
	{
		if (!_0024sXC(_1, _1, _1, out _1))
		{
			return false;
		}
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _0024vXC(_1);
		if (playerTeamBattleFormationInfo == null)
		{
			_1 = 1003;
			return false;
		}
		_1 = 0;
		if (_1 == _1)
		{
			return true;
		}
		int index = playerTeamBattleFormationInfo.m_reforceItems.FindIndex((PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem3) => reInforceItem3.m_skillId == _1);
		int index2 = playerTeamBattleFormationInfo.m_reforceItems.FindIndex((PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem3) => reInforceItem3.m_skillId == _1);
		PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem = playerTeamBattleFormationInfo.m_reforceItems.get_Item(index);
		PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem2 = playerTeamBattleFormationInfo.m_reforceItems.get_Item(index2);
		playerTeamBattleFormationInfo.m_reforceItems.set_Item(index, reInforceItem2);
		playerTeamBattleFormationInfo.m_reforceItems.set_Item(index2, reInforceItem);
		if (_0024Fs != null)
		{
			_0024Fs(_1, reInforceItem.m_charId, reInforceItem.m_skillId, reInforceItem2.m_charId, reInforceItem2.m_skillId);
		}
		return true;
	}

	public bool _0024sXC(ControllerId _1, int _1, int _1, out int _1)
	{
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			_1 = 0;
			return true;
		}
		if (!_0024UMA(_1))
		{
			_1 = 1003;
			return false;
		}
		if (_0024gXC(_1))
		{
			_1 = 1003;
			return false;
		}
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _0024vXC(_1);
		if (playerTeamBattleFormationInfo == null)
		{
			_1 = 1003;
			return false;
		}
		if (playerTeamBattleFormationInfo.m_reforceItems.Find((PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem) => reInforceItem.m_skillId == _1) == null)
		{
			_1 = 1126;
			return false;
		}
		if (playerTeamBattleFormationInfo.m_reforceItems.Find((PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem) => reInforceItem.m_skillId == _1) == null)
		{
			_1 = 1126;
			return false;
		}
		_1 = 0;
		return true;
	}

	public virtual bool _0024SXC(ControllerId _1, out int _1)
	{
		if (!_0024tXC(_1, out _1))
		{
			return false;
		}
		BattleTeamPlayer battleTeamPlayer = _0024vMA(_1);
		if (!_0024UXC(battleTeamPlayer))
		{
			_1 = 1046;
			return false;
		}
		_1 = 0;
		return true;
	}

	public virtual bool _0024NxC(ControllerId _1, out int _1)
	{
		_1 = 1070;
		return false;
	}

	public virtual bool _0024oxC(ControllerId _1, out int _1)
	{
		_1 = 1070;
		return false;
	}

	public virtual bool _0024tXC(ControllerId _1, out int _1)
	{
		if (!_0024UMA(_1))
		{
			_1 = 1001;
			return false;
		}
		BattleTeamPlayer battleTeamPlayer = _0024vMA(_1);
		if (!_0024qxC(battleTeamPlayer))
		{
			_1 = 1028;
			return false;
		}
		_1 = 0;
		return true;
	}

	public List<int> _0024TXC(string _1)
	{
		if (!string.IsNullOrEmpty(_1) && _0024hs.ContainsKey(_1))
		{
			return _0024hs.get_Item(_1);
		}
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public void _0024HMA(string _1)
	{
		ControllerId controllerId = _0024iMA(_1);
		List<ConfActorPose> list = _0024HXC(controllerId);
		BattleCamp battleCamp = ControllerIdHelper._0024deb(controllerId);
		List<ConfActorPose> list2 = _0024bMA(battleCamp);
		List<int> list3 = new List<int>(list2.Capacity);
		List<int> list4 = new List<int>();
		foreach (ConfActorPose item2 in list2)
		{
			if (list.Contains(item2))
			{
				BattleActorChar battleActorChar = m_compActorContainer._0024uUC(new Grid2D(item2.X, item2.Y));
				if (battleActorChar != null && !m_compBasicCtx._0024dDC()._0024KnA(battleActorChar._0024AFC()))
				{
					int item = battleActorChar._0024MIC();
					if (!list3.Contains(item))
					{
						list3.Add(item);
					}
					if (!list4.Contains(item))
					{
						list4.Add(item);
					}
					continue;
				}
			}
			list3.Add(0);
		}
		_0024Hs.set_Item(_1, list3);
		foreach (BattleActorBase item3 in m_compActorContainer._0024lUC(controllerId)._0024JHA())
		{
			if (item3 is BattleActorPlayer battleActorPlayer && !m_compBasicCtx._0024dDC()._0024KnA(item3._0024AFC()))
			{
				if (!list3.Contains(battleActorPlayer._0024MIC()))
				{
					list3.Add(battleActorPlayer._0024MIC());
				}
				if (!list4.Contains(battleActorPlayer._0024MIC()))
				{
					list4.Add(battleActorPlayer._0024MIC());
				}
			}
		}
		_0024hs.set_Item(_1, list4);
		DebugUtility._0024qdb("m_userId2FormationCharIds -> SaveFormationCharIdsByPlayerCtxKey formationCharIds:{0} playerCtxKey:{1}", list4.Count, _1);
	}

	public ControllerId _0024iMA(string _1)
	{
		if (_0024Is.ContainsKey(_1))
		{
			return _0024Is.get_Item(_1);
		}
		return ControllerId.ControllerId_None;
	}

	public override void _0024CDC(uint _1)
	{
		if (!m_isStarted || m_compBasicCtx._0024eDC())
		{
			return;
		}
		m_confirmStartDuration += _1;
		if (!_0024fXC() && m_curWorkingTeamList != null)
		{
			_0024QMA(_1);
			if (m_confirmedControllerIds.Count == m_curWorkingTeamList.Count)
			{
				_0024rxC();
			}
			else if (_0024wXC())
			{
				_0024WXC();
			}
		}
	}

	protected BattleTeamPlayer _0024IMA(PlayerTeamBattleFormationInfo _1)
	{
		ControllerId controllerId = _1.m_controllerId;
		BattleTeamType battleTeamType = ControllerIdHelper._0024ceb(controllerId);
		BattleTeamPlayer battleTeamPlayer = (BattleTeamPlayer)m_compActorContainer._0024lUC(controllerId);
		if (battleTeamPlayer == null)
		{
			battleTeamPlayer = m_compActorContainer._0024avC(battleTeamType, controllerId);
		}
		m_compActorContainer._0024yUC(battleTeamPlayer, _1.m_playerCtxKey);
		if (!_0024uXC(_1, battleTeamPlayer))
		{
			return null;
		}
		return battleTeamPlayer;
	}

	protected virtual bool _0024uXC(PlayerTeamBattleFormationInfo _1, BattleTeamPlayer _1)
	{
		if (_1.m_members != null && _1.m_members.Count != 0)
		{
			foreach (PlayerTeamBattleFormationInfo.Item member in _1.m_members)
			{
				if (_0024OxC(_1))
				{
					break;
				}
				BattleActorPose? battleActorPose = _0024RMA(_1._0024hHA(), member.m_charIntanceInfo.m_charId);
				if (!battleActorPose.HasValue)
				{
					battleActorPose = ((!member.m_location.HasValue) ? _0024tMA(_1._0024oHA()) : _0024sMA(_1._0024hHA(), member.m_location.Value));
				}
				if (!battleActorPose.HasValue || m_compActorContainer._0024uUC(battleActorPose.Value.m_location) != null)
				{
					continue;
				}
				ConfigDataBattleSceneInfo configDataBattleSceneInfo = m_compBasicCtx._0024dDC();
				int num = configDataBattleSceneInfo._0024lnA(_1._0024hHA(), member.m_charIntanceInfo.m_charId);
				if (num == 0)
				{
					num = member.m_actorId;
					m_compActorContainer._0024hvC(num);
				}
				if (!configDataBattleSceneInfo._0024KnA(num))
				{
					BattleActorPlayer battleActorPlayer = m_compActorContainer._0024AvC(BattleActorSourceType.Formation, _1, member.m_charIntanceInfo, battleActorPose.Value, num, member.m_actionValue, member.m_aiTacticId);
					if (battleActorPlayer != null)
					{
						_0024aMA(_1.m_playerCtxKey, battleActorPlayer);
					}
					else
					{
						DebugUtility._0024rdb("InitSinglePlayerTeamInitFormation::BattleCompFormationSetupBase CreatePlayerActor fail");
					}
				}
			}
		}
		if (_1.m_fabaoItems != null && _1.m_fabaoItems.Count != 0)
		{
			foreach (PlayerTeamBattleFormationInfo.FaBaoItem fabaoItem in _1.m_fabaoItems)
			{
				if (_0024pxC(_1))
				{
					break;
				}
				int actorId = fabaoItem.m_actorId;
				m_compActorContainer._0024hvC(actorId);
				if (m_compActorContainer._0024cvC(BattleActorSourceType.Formation, _1, fabaoItem.m_faBaoInstanceInfo, fabaoItem.m_slotId, actorId) == null)
				{
					DebugUtility._0024rdb("InitSinglePlayerTeamInitFormation::BattleCompFormationSetupBase CreateFaBaoActor fail");
				}
			}
		}
		_1._0024OHA(_1.m_controllerId);
		return true;
	}

	protected abstract List<BattleTeamPlayer> _0024PxC();

	protected void _0024jMA(List<BattleTeamPlayer> _1)
	{
		m_curWorkingTeamStartTime = m_compBasicCtx._0024DDC();
		m_curWorkingTeamList.Clear();
		foreach (BattleTeamPlayer item in _1)
		{
			_0024QxC(item);
		}
	}

	protected virtual void _0024QxC(BattleTeamPlayer _1)
	{
		_0024JMA(_1);
	}

	protected void _0024JMA(BattleTeamPlayer _1)
	{
		m_curWorkingTeamList.Add(_1);
		if (_0024xR != null)
		{
			_0024xR(_1);
		}
		DebugUtility._0024qdb("OnTeamFormationSetupStart, team controller:{0}", _1._0024oHA());
	}

	protected void _0024kMA(ControllerId _1, int _1)
	{
		if (_0024Cs != null)
		{
			_0024Cs(_1, _1);
		}
	}

	protected void _0024KMA(ControllerId _1, BattleActorBase _1, Grid2D _1)
	{
		if (_0024XR != null)
		{
			_0024XR(_1, _1);
		}
	}

	public void _0024lMA(BattleActorBase _1, BattleActorBase _1, Grid2D _1, Grid2D _1)
	{
		if (_0024yR != null)
		{
			_0024yR(_1, _1, _1, _1);
		}
	}

	protected void _0024LMA(BattleActorBase _1, Grid2D _1)
	{
		if (_0024YR != null)
		{
			_0024YR(_1, _1);
		}
	}

	protected void _0024mMA(BattleActorBase _1)
	{
		if (_0024zR != null)
		{
			_0024zR(_1);
		}
	}

	protected void _0024MMA(BattleActorFaBao _1)
	{
		if (_0024ZR != null)
		{
			_0024ZR(_1);
		}
	}

	protected void _0024nMA(BattleActorFaBao _1)
	{
		if (_0024as != null)
		{
			_0024as(_1);
		}
	}

	protected void _0024NMA(BattleTeamPlayer _1)
	{
		if (_0024bs != null)
		{
			_0024bs(_1);
		}
	}

	protected virtual bool _0024UXC(BattleTeamPlayer _1)
	{
		if (m_confirmedControllerIds.Contains(_1._0024oHA()))
		{
			return false;
		}
		m_confirmedControllerIds.Add(_1._0024oHA());
		_1._0024iIA();
		_0024oMA(_1);
		_0024HMA(_1._0024EIA());
		if (_0024As != null)
		{
			_0024As(_1);
		}
		m_controllerIdConfirmTimes.set_Item(_1._0024oHA(), DateTime.Now);
		return true;
	}

	protected void _0024oMA(BattleTeamPlayer _1)
	{
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _0024vXC(_1._0024oHA());
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo2 = new PlayerTeamBattleFormationInfo();
		playerTeamBattleFormationInfo2.m_playerCtxKey = _1._0024EIA();
		playerTeamBattleFormationInfo2.m_playerInfo = playerTeamBattleFormationInfo.m_playerInfo;
		playerTeamBattleFormationInfo2.IsRealPlayer = playerTeamBattleFormationInfo.IsRealPlayer;
		foreach (BattleActorBase item3 in _1._0024JHA(_1: true))
		{
			if (!(item3 is BattleActorChar battleActorChar) || battleActorChar._0024ZfC() != BattleActorSourceType.Formation)
			{
				continue;
			}
			if (battleActorChar._0024kIC())
			{
				if (battleActorChar is BattleActorFaBao battleActorFaBao)
				{
					int slotId = _1._0024PiA(battleActorFaBao._0024Hj());
					PlayerTeamBattleFormationInfo.FaBaoItem item = new PlayerTeamBattleFormationInfo.FaBaoItem
					{
						m_actorId = battleActorChar._0024AFC(),
						m_faBaoInstanceInfo = battleActorFaBao._0024hj(),
						m_slotId = slotId
					};
					playerTeamBattleFormationInfo2.m_fabaoItems.Add(item);
				}
			}
			else
			{
				PlayerTeamBattleFormationInfo.Item item2 = new PlayerTeamBattleFormationInfo.Item();
				item2.m_actorId = battleActorChar._0024AFC();
				item2.m_charIntanceInfo = battleActorChar._0024mI();
				item2.m_location = battleActorChar._0024lFC();
				item2.m_actionValue = battleActorChar._0024pI();
				item2.m_aiTacticId = battleActorChar._0024GiC();
				playerTeamBattleFormationInfo2.m_members.Add(item2);
			}
		}
		playerTeamBattleFormationInfo2.m_controllerId = _1._0024oHA();
		if (_1._0024hHA()._0024iyA())
		{
			playerTeamBattleFormationInfo2.m_battleCamp = BattleCamp.Attack;
		}
		else if (_1._0024hHA()._0024IyA())
		{
			playerTeamBattleFormationInfo2.m_battleCamp = BattleCamp.Defend;
		}
		playerTeamBattleFormationInfo2.m_huanShouItem = playerTeamBattleFormationInfo.m_huanShouItem;
		playerTeamBattleFormationInfo2.m_cardGroupInfo = playerTeamBattleFormationInfo.m_cardGroupInfo;
		playerTeamBattleFormationInfo2.m_souShenNPCMonsterRefinerId = playerTeamBattleFormationInfo.m_souShenNPCMonsterRefinerId;
		playerTeamBattleFormationInfo2.m_xiyouRelicInfos.AddRange(playerTeamBattleFormationInfo.m_xiyouRelicInfos);
		playerTeamBattleFormationInfo2.m_fabaoRuleId = playerTeamBattleFormationInfo.m_fabaoRuleId;
		playerTeamBattleFormationInfo2.m_fabaoCarryId = playerTeamBattleFormationInfo.m_fabaoCarryId;
		playerTeamBattleFormationInfo2.m_fabaoAttachEnergyId = playerTeamBattleFormationInfo.m_fabaoAttachEnergyId;
		playerTeamBattleFormationInfo2.m_fabaoCustomized = new Dictionary<int, int>(playerTeamBattleFormationInfo.m_fabaoCustomized);
		playerTeamBattleFormationInfo2.m_reforceItems.AddRange(playerTeamBattleFormationInfo.m_reforceItems);
		m_compRecord._0024YAd(playerTeamBattleFormationInfo2);
	}

	public PlayerTeamBattleFormationInfo _0024vXC(ControllerId _1)
	{
		foreach (PlayerTeamBattleFormationInfo playerInitFormation in m_playerInitFormations)
		{
			if (playerInitFormation.m_controllerId == _1)
			{
				return playerInitFormation;
			}
		}
		return null;
	}

	protected virtual void _0024VXC()
	{
		if (_0024wR != null)
		{
			_0024wR(_0024uMA());
		}
	}

	protected void _0024OMA()
	{
		if (_0024es != null)
		{
			_0024es();
		}
	}

	protected virtual void _0024rxC()
	{
		m_isAllSetupEnd = true;
		foreach (KeyValuePair<string, ControllerId> item in _0024Is)
		{
			_0024HMA(item.Key);
		}
		if (_0024WR != null)
		{
			_0024WR();
		}
	}

	protected virtual bool _0024wXC()
	{
		if (m_confirmTimeout == 0)
		{
			return false;
		}
		return m_confirmStartDuration > m_confirmTimeout;
	}

	protected virtual void _0024WXC()
	{
		foreach (BattleTeamPlayer curWorkingTeam in m_curWorkingTeamList)
		{
			if (!_0024gXC(curWorkingTeam._0024oHA()))
			{
				_0024pMA(curWorkingTeam._0024oHA());
			}
		}
	}

	protected void _0024pMA(ControllerId _1)
	{
		if (_0024Bs != null)
		{
			_0024Bs(_1);
		}
	}

	protected void _0024PMA(ControllerId _1)
	{
		if (_0024cs != null)
		{
			_0024cs(_1);
		}
	}

	protected void _0024qMA()
	{
		if (_0024ds != null)
		{
			_0024ds();
		}
	}

	protected void _0024QMA(uint _1)
	{
		foreach (BattleTeamPlayer curWorkingTeam in m_curWorkingTeamList)
		{
			if (curWorkingTeam._0024MIA(_1) && !_0024gXC(curWorkingTeam._0024oHA()))
			{
				_0024pMA(curWorkingTeam._0024oHA());
			}
		}
	}

	protected void _0024rMA(ControllerId _1)
	{
		if (_0024Ds != null)
		{
			_0024Ds(_1);
		}
	}

	public int _0024NuC(ControllerId _1)
	{
		if (m_playerInitFormations == null)
		{
			return 0;
		}
		return _0024vXC(_1)?.m_fabaoCarryId ?? 0;
	}

	public int _0024ouC(ControllerId _1, FaBaoCustomizeType _1)
	{
		if (m_playerInitFormations == null)
		{
			return 0;
		}
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _0024vXC(_1);
		if (playerTeamBattleFormationInfo != null)
		{
			int value = 0;
			playerTeamBattleFormationInfo.m_fabaoCustomized.TryGetValue((int)_1, out value);
			return value;
		}
		return 0;
	}

	public virtual void _0024xXC(List<CharInstanceInfo> _1, int _1)
	{
	}

	public virtual List<CharInstanceInfo> _0024XXC()
	{
		return EnumerableEmptyRefs.EmptyCharInstanceInfoList;
	}

	public virtual CharInstanceInfo _0024yXC(int _1)
	{
		return null;
	}

	public virtual int _0024YXC()
	{
		return 0;
	}

	public virtual int _0024zXC()
	{
		return m_compBasicCtx._0024dDC().AttackTeamFormationMax;
	}

	public virtual int _0024ZXC()
	{
		return m_compBasicCtx._0024dDC().DefendTeamFormationMax;
	}

	protected virtual void _0024ayC()
	{
	}

	protected BattleActorPose? _0024RMA(BattleTeamType _1, int _1)
	{
		BattleSceneActorSetupInfo battleSceneActorSetupInfo = m_owner._0024pCd()._0024dDC().CharActorSetups.Find((BattleSceneActorSetupInfo battleSceneActorSetupInfo2) => battleSceneActorSetupInfo2.TeamType == (int)_1 && battleSceneActorSetupInfo2.CharacterId == _1);
		if (battleSceneActorSetupInfo != null)
		{
			return new BattleActorPose
			{
				m_location = new Grid2D(battleSceneActorSetupInfo.X, battleSceneActorSetupInfo.Y)
			};
		}
		return null;
	}

	protected BattleActorPose? _0024sMA(BattleTeamType _1, Grid2D _1)
	{
		List<ConfActorPose> list = null;
		if (_0024xMA(_1))
		{
			list = m_owner._0024pCd()._0024dDC().AttackTeamFormationGrids;
		}
		else if (_0024XMA(_1))
		{
			list = m_owner._0024pCd()._0024dDC().DefendTeamFormationGrids;
		}
		if (list != null)
		{
			ConfActorPose confActorPose = list.Find((ConfActorPose confActorPose2) => confActorPose2.X == _1.m_x && confActorPose2.Y == _1.m_y);
			if (confActorPose != null)
			{
				return new BattleActorPose(confActorPose);
			}
		}
		return null;
	}

	protected BattleActorPose? _0024SMA(BattleTeamType _1)
	{
		foreach (BattleActorPose item in _0024TMA(_1))
		{
			if (m_compMap._0024Zh(item.m_location))
			{
				return item;
			}
		}
		return null;
	}

	protected BattleActorPose? _0024tMA(ControllerId _1)
	{
		foreach (ConfActorPose item in _0024HXC(_1))
		{
			if (m_compMap._0024Zh(new Grid2D(item.X, item.Y)))
			{
				return new BattleActorPose
				{
					m_location = new Grid2D(item.X, item.Y)
				};
			}
		}
		return null;
	}

	protected List<BattleActorPose> _0024TMA(BattleTeamType _1)
	{
		List<BattleActorPose> list = new List<BattleActorPose>();
		foreach (BattleSceneActorSetupInfo setup in m_compBasicCtx._0024dDC().CharActorSetups.FindAll((BattleSceneActorSetupInfo battleSceneActorSetupInfo) => battleSceneActorSetupInfo.TeamType == (int)_1))
		{
			if (!list.Exists((BattleActorPose battleActorPose) => battleActorPose.m_location.m_x == setup.X && battleActorPose.m_location.m_y == setup.Y))
			{
				BattleActorPose item = new BattleActorPose
				{
					m_location = new Grid2D(setup.X, setup.Y)
				};
				list.Add(item);
			}
		}
		List<ConfActorPose> list2 = ((!_0024xMA(_1)) ? m_compBasicCtx._0024dDC().DefendTeamFormationGrids : m_compBasicCtx._0024dDC().AttackTeamFormationGrids);
		foreach (ConfActorPose confPose in list2)
		{
			if (!list.Exists((BattleActorPose battleActorPose) => battleActorPose.m_location.m_x == confPose.X && battleActorPose.m_location.m_y == confPose.Y))
			{
				BattleActorPose item2 = new BattleActorPose
				{
					m_location = new Grid2D(confPose.X, confPose.Y),
					m_battleDir = BattleDir.BattleDir_Up
				};
				list.Add(item2);
			}
		}
		return list;
	}

	protected List<PlayerAndTeam> _0024uMA()
	{
		List<PlayerAndTeam> list = new List<PlayerAndTeam>();
		foreach (BattleTeamPlayer attackPlayerTeam in m_attackPlayerTeamList)
		{
			list.Add(new PlayerAndTeam
			{
				m_playerCtxKey = attackPlayerTeam._0024EIA(),
				m_teamType = attackPlayerTeam._0024hHA(),
				m_teamId = attackPlayerTeam._0024GHA()
			});
		}
		foreach (BattleTeamPlayer defendPlayerTeam in m_defendPlayerTeamList)
		{
			list.Add(new PlayerAndTeam
			{
				m_playerCtxKey = defendPlayerTeam._0024EIA(),
				m_teamType = defendPlayerTeam._0024hHA(),
				m_teamId = defendPlayerTeam._0024GHA()
			});
		}
		return list;
	}

	protected bool _0024UMA(ControllerId _1)
	{
		return _0024vMA(_1) != null;
	}

	protected BattleTeamPlayer _0024vMA(ControllerId _1)
	{
		if (m_curWorkingTeamList == null || m_curWorkingTeamList.Count == 0)
		{
			return null;
		}
		foreach (BattleTeamPlayer curWorkingTeam in m_curWorkingTeamList)
		{
			if (curWorkingTeam._0024oHA() == _1)
			{
				return curWorkingTeam;
			}
		}
		return null;
	}

	public virtual bool _0024AyC(ControllerId _1, CharInstanceInfo _1, out int _1)
	{
		_1 = 0;
		if (!(m_compActorContainer._0024MUC(_1) is BattleTeamPlayer battleTeamPlayer))
		{
			_1 = 1004;
			return false;
		}
		if (battleTeamPlayer._0024FIA(_1.m_charId) != null)
		{
			_1 = 1011;
			return false;
		}
		return true;
	}

	private bool _0024VMA(ControllerId _1, int _1, int _1, out int _1)
	{
		_1 = 0;
		if (!(m_compActorContainer._0024MUC(_1) is BattleTeamPlayer battleTeamPlayer))
		{
			_1 = 1004;
			return false;
		}
		if (battleTeamPlayer._0024GIA(_1) != null)
		{
			_1 = 1092;
			return false;
		}
		if (battleTeamPlayer._0024PiA(_1) > 0)
		{
			_1 = 1092;
			return false;
		}
		int num = battleTeamPlayer._0024qiA(_1);
		if (num < 0)
		{
			_1 = 1100;
			return false;
		}
		if (num != 0)
		{
			_1 = 1101;
			return false;
		}
		return true;
	}

	public bool _0024byC(IBattleActorChar _1)
	{
		return m_owner._0024pCd()._0024dDC().CharActorSetups.Find((BattleSceneActorSetupInfo battleSceneActorSetupInfo) => battleSceneActorSetupInfo.CharacterId == _1._0024MIC() && battleSceneActorSetupInfo.ActorId == _1._0024AFC())?.CanChangePose ?? true;
	}

	public bool _0024ByC(IBattleActorChar _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext && !projectUPlayerContext.GamePlayer._0024STd(_1._0024MIC()))
		{
			return false;
		}
		return m_owner._0024pCd()._0024dDC().CharActorSetups.Find((BattleSceneActorSetupInfo battleSceneActorSetupInfo) => battleSceneActorSetupInfo.CharacterId == _1._0024MIC() && battleSceneActorSetupInfo.ActorId == _1._0024AFC())?.CanRemove ?? true;
	}

	protected BattleSceneActorSetupInfo _0024wMA(int _1)
	{
		return m_owner._0024pCd()._0024dDC().CharActorSetups.Find((BattleSceneActorSetupInfo battleSceneActorSetupInfo) => battleSceneActorSetupInfo.ActorId == _1);
	}

	protected BattleSceneActorSetupInfo _0024WMA(BattleTeamType _1, int _1)
	{
		return m_owner._0024pCd()._0024dDC().CharActorSetups.Find((BattleSceneActorSetupInfo battleSceneActorSetupInfo) => battleSceneActorSetupInfo.TeamType == (int)_1 && battleSceneActorSetupInfo.CharacterId == _1);
	}

	protected abstract bool _0024qxC(BattleTeamPlayer _1);

	protected bool _0024xMA(BattleTeamType _1)
	{
		if (_1 != BattleTeamType.TeamA)
		{
			return _1 == BattleTeamType.TeamANpc;
		}
		return true;
	}

	protected bool _0024XMA(BattleTeamType _1)
	{
		if (_1 != BattleTeamType.TeamB && _1 != BattleTeamType.TeamBNpc && _1 != BattleTeamType.TeamC)
		{
			return _1 == BattleTeamType.TeamCNpc;
		}
		return true;
	}

	protected bool _0024yMA(ControllerId _1)
	{
		foreach (PlayerTeamBattleFormationInfo playerInitFormation in m_playerInitFormations)
		{
			if (playerInitFormation.m_controllerId == _1)
			{
				return playerInitFormation.IsRealPlayer;
			}
		}
		return true;
	}

	public bool _0024cyC(ControllerId _1, int _1)
	{
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _0024vXC(_1);
		if (playerTeamBattleFormationInfo == null)
		{
			return false;
		}
		PlayerTeamBattleFormationInfo.HuanShouItem huanShouItem = playerTeamBattleFormationInfo.m_huanShouItem;
		if (huanShouItem != null)
		{
			if (huanShouItem.m_huanShouInstanceInfo != null)
			{
				return huanShouItem.m_huanShouInstanceInfo.HuanShouId == _1;
			}
			return false;
		}
		return false;
	}

	public SBSectHuanShouBattleInstanceInfo _0024CyC(ControllerId _1)
	{
		return _0024dyC(_1)?.m_huanShouInstanceInfo;
	}

	public PlayerTeamBattleFormationInfo.HuanShouItem _0024dyC(ControllerId _1)
	{
		return _0024vXC(_1)?.m_huanShouItem;
	}

	public bool _0024DyC(ControllerId _1, PlayerTeamBattleFormationInfo.HuanShouItem _1, out int _1)
	{
		if (!_0024eyC(_1, _1, out _1))
		{
			return false;
		}
		_0024vXC(_1).m_huanShouItem = _1;
		m_compRecord._0024bbd(_1, _1);
		return true;
	}

	public bool _0024eyC(ControllerId _1, PlayerTeamBattleFormationInfo.HuanShouItem _1, out int _1)
	{
		if (!_0024UMA(_1))
		{
			_1 = 1003;
			return false;
		}
		if (_0024gXC(_1))
		{
			_1 = 1003;
			return false;
		}
		if (_1 == null || _1.m_huanShouInstanceInfo == null)
		{
			_1 = 13659;
			return false;
		}
		ConfigDataSBSectHuanShouBaseInfo configDataSBSectHuanShouBaseInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouBaseInfo(_1.m_huanShouInstanceInfo.HuanShouId);
		if (configDataSBSectHuanShouBaseInfo == null)
		{
			_1 = 13572;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataSBSectHuanShouBaseInfo.CharId) == null)
		{
			_1 = 13000;
			return false;
		}
		if (_0024vXC(_1) == null)
		{
			_1 = 1044;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024EyC(ControllerId _1, out int _1)
	{
		if (!_0024fyC(_1, out _1))
		{
			return false;
		}
		_0024vXC(_1).m_huanShouItem = null;
		_1 = 0;
		return true;
	}

	public bool _0024fyC(ControllerId _1, out int _1)
	{
		if (!_0024UMA(_1))
		{
			_1 = 1003;
			return false;
		}
		if (_0024gXC(_1))
		{
			_1 = 1003;
			return false;
		}
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _0024vXC(_1);
		if (playerTeamBattleFormationInfo == null)
		{
			_1 = 1044;
			return false;
		}
		if (playerTeamBattleFormationInfo.m_huanShouItem == null || playerTeamBattleFormationInfo.m_huanShouItem.m_huanShouInstanceInfo == null)
		{
			_1 = 13661;
			return false;
		}
		_1 = 0;
		return true;
	}
}
