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
	private Action<List<PlayerAndTeam>> _0024gs;

	[CompilerGenerated]
	private Action _0024Gs;

	[CompilerGenerated]
	private Action<BattleTeamPlayer> _0024hs;

	[CompilerGenerated]
	private Action<BattleActorBase, Grid2D> _0024Hs;

	[CompilerGenerated]
	private Action<BattleActorBase, BattleActorBase, Grid2D, Grid2D> _0024is;

	[CompilerGenerated]
	private Action<BattleActorBase, Grid2D> _0024Is;

	[CompilerGenerated]
	private Action<BattleActorBase> _0024js;

	[CompilerGenerated]
	private Action<BattleActorFaBao> _0024Js;

	[CompilerGenerated]
	private Action<BattleActorFaBao> _0024ks;

	[CompilerGenerated]
	private Action<BattleTeamPlayer> _0024Ks;

	[CompilerGenerated]
	private Action<BattleTeamPlayer> _0024ls;

	[CompilerGenerated]
	private Action<ControllerId> _0024Ls;

	[CompilerGenerated]
	private Action<ControllerId> _0024ms;

	[CompilerGenerated]
	private Action<ControllerId, int> _0024Ms;

	[CompilerGenerated]
	private Action _0024ns;

	[CompilerGenerated]
	private Action<ControllerId> _0024Ns;

	[CompilerGenerated]
	private Action _0024os;

	[CompilerGenerated]
	private Action<ControllerId, int, int, int> _0024Os;

	[CompilerGenerated]
	private Action<ControllerId, int, int, int> _0024ps;

	[CompilerGenerated]
	private Action<ControllerId, int, int, int, int> _0024Ps;

	protected BattleCompMap m_compMap;

	protected IBattleCompActorContainer m_compActorContainer;

	protected IBattleCompController m_compController;

	protected IBattleCompRecord m_compRecord;

	protected bool m_isStarted;

	protected bool m_isAllSetupEnd;

	protected readonly List<BattleTeamPlayer> m_attackPlayerTeamList = new List<BattleTeamPlayer>();

	private readonly HashSet<ControllerId> _0024qs = new HashSet<ControllerId>();

	protected int m_attackPlayerTeamCount;

	protected readonly List<BattleTeamPlayer> m_defendPlayerTeamList = new List<BattleTeamPlayer>();

	protected int m_defendPlayerTeamCount;

	private readonly HashSet<ControllerId> _0024Qs = new HashSet<ControllerId>();

	protected List<BattleTeamPlayer> m_curWorkingTeamList = new List<BattleTeamPlayer>();

	protected List<ControllerId> m_confirmedControllerIds = new List<ControllerId>();

	protected uint m_curWorkingTeamStartTime;

	protected List<PlayerTeamBattleFormationInfo> m_playerInitFormations;

	private readonly Dictionary<string, List<int>> _0024rs = new Dictionary<string, List<int>>();

	private readonly Dictionary<string, List<int>> _0024Rs = new Dictionary<string, List<int>>();

	protected readonly Dictionary<ControllerId, string> m_controllerId2UserId = new Dictionary<ControllerId, string>();

	private readonly Dictionary<ControllerId, Dictionary<int, int>> _0024ss = new Dictionary<ControllerId, Dictionary<int, int>>();

	private readonly Dictionary<string, ControllerId> _0024Ss = new Dictionary<string, ControllerId>();

	protected readonly Dictionary<ControllerId, DateTime> m_controllerIdConfirmTimes = new Dictionary<ControllerId, DateTime>();

	protected uint m_confirmStartDuration;

	protected uint m_confirmTimeout;

	private Random _0024ts;

	public event Action<List<PlayerAndTeam>> EventOnFormationSetupStart
	{
		[CompilerGenerated]
		add
		{
			Action<List<PlayerAndTeam>> action = _0024gs;
			Action<List<PlayerAndTeam>> action2;
			do
			{
				action2 = action;
				Action<List<PlayerAndTeam>> value2 = (Action<List<PlayerAndTeam>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024gs, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<List<PlayerAndTeam>> action = _0024gs;
			Action<List<PlayerAndTeam>> action2;
			do
			{
				action2 = action;
				Action<List<PlayerAndTeam>> value2 = (Action<List<PlayerAndTeam>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024gs, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnFormationSetupEnd
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024Gs;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Gs, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024Gs;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Gs, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<BattleTeamPlayer> EventOnTeamFormationSetupStart
	{
		[CompilerGenerated]
		add
		{
			Action<BattleTeamPlayer> action = _0024hs;
			Action<BattleTeamPlayer> action2;
			do
			{
				action2 = action;
				Action<BattleTeamPlayer> value2 = (Action<BattleTeamPlayer>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024hs, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleTeamPlayer> action = _0024hs;
			Action<BattleTeamPlayer> action2;
			do
			{
				action2 = action;
				Action<BattleTeamPlayer> value2 = (Action<BattleTeamPlayer>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024hs, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<BattleActorBase, Grid2D> EventOnActorFormationSetup
	{
		[CompilerGenerated]
		add
		{
			Action<BattleActorBase, Grid2D> action = _0024Hs;
			Action<BattleActorBase, Grid2D> action2;
			do
			{
				action2 = action;
				Action<BattleActorBase, Grid2D> value2 = (Action<BattleActorBase, Grid2D>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Hs, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleActorBase, Grid2D> action = _0024Hs;
			Action<BattleActorBase, Grid2D> action2;
			do
			{
				action2 = action;
				Action<BattleActorBase, Grid2D> value2 = (Action<BattleActorBase, Grid2D>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Hs, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<BattleActorBase, BattleActorBase, Grid2D, Grid2D> EventOnActorFormationExchangePose
	{
		[CompilerGenerated]
		add
		{
			Action<BattleActorBase, BattleActorBase, Grid2D, Grid2D> action = _0024is;
			Action<BattleActorBase, BattleActorBase, Grid2D, Grid2D> action2;
			do
			{
				action2 = action;
				Action<BattleActorBase, BattleActorBase, Grid2D, Grid2D> value2 = (Action<BattleActorBase, BattleActorBase, Grid2D, Grid2D>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024is, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleActorBase, BattleActorBase, Grid2D, Grid2D> action = _0024is;
			Action<BattleActorBase, BattleActorBase, Grid2D, Grid2D> action2;
			do
			{
				action2 = action;
				Action<BattleActorBase, BattleActorBase, Grid2D, Grid2D> value2 = (Action<BattleActorBase, BattleActorBase, Grid2D, Grid2D>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024is, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<BattleActorBase, Grid2D> EventOnActorFormationMove
	{
		[CompilerGenerated]
		add
		{
			Action<BattleActorBase, Grid2D> action = _0024Is;
			Action<BattleActorBase, Grid2D> action2;
			do
			{
				action2 = action;
				Action<BattleActorBase, Grid2D> value2 = (Action<BattleActorBase, Grid2D>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Is, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleActorBase, Grid2D> action = _0024Is;
			Action<BattleActorBase, Grid2D> action2;
			do
			{
				action2 = action;
				Action<BattleActorBase, Grid2D> value2 = (Action<BattleActorBase, Grid2D>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Is, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<BattleActorBase> EventOnActorFormationRemove
	{
		[CompilerGenerated]
		add
		{
			Action<BattleActorBase> action = _0024js;
			Action<BattleActorBase> action2;
			do
			{
				action2 = action;
				Action<BattleActorBase> value2 = (Action<BattleActorBase>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024js, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleActorBase> action = _0024js;
			Action<BattleActorBase> action2;
			do
			{
				action2 = action;
				Action<BattleActorBase> value2 = (Action<BattleActorBase>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024js, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<BattleActorFaBao> EventOnFaBaoActorFormationSetup
	{
		[CompilerGenerated]
		add
		{
			Action<BattleActorFaBao> action = _0024Js;
			Action<BattleActorFaBao> action2;
			do
			{
				action2 = action;
				Action<BattleActorFaBao> value2 = (Action<BattleActorFaBao>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Js, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleActorFaBao> action = _0024Js;
			Action<BattleActorFaBao> action2;
			do
			{
				action2 = action;
				Action<BattleActorFaBao> value2 = (Action<BattleActorFaBao>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Js, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<BattleActorFaBao> EventOnFaBaoActorFormationRemove
	{
		[CompilerGenerated]
		add
		{
			Action<BattleActorFaBao> action = _0024ks;
			Action<BattleActorFaBao> action2;
			do
			{
				action2 = action;
				Action<BattleActorFaBao> value2 = (Action<BattleActorFaBao>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024ks, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleActorFaBao> action = _0024ks;
			Action<BattleActorFaBao> action2;
			do
			{
				action2 = action;
				Action<BattleActorFaBao> value2 = (Action<BattleActorFaBao>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024ks, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<BattleTeamPlayer> EventOnTeamFormationSetupEnd
	{
		[CompilerGenerated]
		add
		{
			Action<BattleTeamPlayer> action = _0024Ks;
			Action<BattleTeamPlayer> action2;
			do
			{
				action2 = action;
				Action<BattleTeamPlayer> value2 = (Action<BattleTeamPlayer>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Ks, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleTeamPlayer> action = _0024Ks;
			Action<BattleTeamPlayer> action2;
			do
			{
				action2 = action;
				Action<BattleTeamPlayer> value2 = (Action<BattleTeamPlayer>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Ks, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<BattleTeamPlayer> EventOnTeamCancelFormationSetup
	{
		[CompilerGenerated]
		add
		{
			Action<BattleTeamPlayer> action = _0024ls;
			Action<BattleTeamPlayer> action2;
			do
			{
				action2 = action;
				Action<BattleTeamPlayer> value2 = (Action<BattleTeamPlayer>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024ls, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleTeamPlayer> action = _0024ls;
			Action<BattleTeamPlayer> action2;
			do
			{
				action2 = action;
				Action<BattleTeamPlayer> value2 = (Action<BattleTeamPlayer>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024ls, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId> EventOnTeamFormationConfirmTimeOut
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId> action = _0024Ls;
			Action<ControllerId> action2;
			do
			{
				action2 = action;
				Action<ControllerId> value2 = (Action<ControllerId>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Ls, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId> action = _0024Ls;
			Action<ControllerId> action2;
			do
			{
				action2 = action;
				Action<ControllerId> value2 = (Action<ControllerId>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Ls, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId> EventOnTeamFormationTimeOutGiveUp
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId> action = _0024ms;
			Action<ControllerId> action2;
			do
			{
				action2 = action;
				Action<ControllerId> value2 = (Action<ControllerId>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024ms, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId> action = _0024ms;
			Action<ControllerId> action2;
			do
			{
				action2 = action;
				Action<ControllerId> value2 = (Action<ControllerId>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024ms, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, int> EventOnSetPlayerActorInFormationFail
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, int> action = _0024Ms;
			Action<ControllerId, int> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int> value2 = (Action<ControllerId, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Ms, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, int> action = _0024Ms;
			Action<ControllerId, int> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int> value2 = (Action<ControllerId, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Ms, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnAllPlayerGetReady
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024ns;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024ns, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024ns;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024ns, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId> EventOnRaiseControllerGetReady
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId> action = _0024Ns;
			Action<ControllerId> action2;
			do
			{
				action2 = action;
				Action<ControllerId> value2 = (Action<ControllerId>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Ns, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId> action = _0024Ns;
			Action<ControllerId> action2;
			do
			{
				action2 = action;
				Action<ControllerId> value2 = (Action<ControllerId>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Ns, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnFormationSetupAllTeamStarted
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024os;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024os, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024os;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024os, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, int, int, int> EventOnReInforceActorFormationSetup
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, int, int, int> action = _0024Os;
			Action<ControllerId, int, int, int> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, int, int> value2 = (Action<ControllerId, int, int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Os, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, int, int, int> action = _0024Os;
			Action<ControllerId, int, int, int> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, int, int> value2 = (Action<ControllerId, int, int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Os, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, int, int, int> EventOnReInforceActorFormationRemove
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, int, int, int> action = _0024ps;
			Action<ControllerId, int, int, int> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, int, int> value2 = (Action<ControllerId, int, int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024ps, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, int, int, int> action = _0024ps;
			Action<ControllerId, int, int, int> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, int, int> value2 = (Action<ControllerId, int, int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024ps, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, int, int, int, int> EventOnReInforceActorFormationMove
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, int, int, int, int> action = _0024Ps;
			Action<ControllerId, int, int, int, int> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, int, int, int> value2 = (Action<ControllerId, int, int, int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Ps, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, int, int, int, int> action = _0024Ps;
			Action<ControllerId, int, int, int, int> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, int, int, int> value2 = (Action<ControllerId, int, int, int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Ps, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected BattleCompFormationSetupBase(IBattleCompOwner p1, List<PlayerTeamBattleFormationInfo> p2, uint p3)
		: base(p1)
	{
		m_playerInitFormations = p2;
		m_confirmTimeout = p3;
	}

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		if (!BattleInitFormationInfosVerifier._0024eNA(m_playerInitFormations))
		{
			DebugUtility._0024WDb("BattleCompFormationSetupBase::Init fail m_playerInitFormations = null");
			return false;
		}
		m_compMap = (BattleCompMap)m_owner._0024SDd();
		m_compActorContainer = m_owner._0024tDd();
		m_compController = m_owner._0024RDd();
		m_compRecord = m_owner._0024xDd();
		_0024ts = new Random(m_compBasicCtx._0024CEC());
		return true;
	}

	public override bool _0024IVC()
	{
		if (!base._0024IVC())
		{
			return false;
		}
		_0024oMA(m_playerInitFormations);
		_0024AzC();
		return true;
	}

	protected bool _0024oMA(List<PlayerTeamBattleFormationInfo> p1)
	{
		if (p1 == null)
		{
			return true;
		}
		foreach (PlayerTeamBattleFormationInfo item in p1)
		{
			switch (ControllerIdHelper._0024IEb(item.m_controllerId))
			{
			case BattleCamp.Attack:
				m_attackPlayerTeamCount++;
				break;
			case BattleCamp.Defend:
				m_defendPlayerTeamCount++;
				break;
			}
		}
		foreach (PlayerTeamBattleFormationInfo item2 in p1)
		{
			m_compController._0024MEC(item2.m_controllerId, item2.IsRealPlayer);
			m_controllerId2UserId.set_Item(item2.m_controllerId, item2.m_playerCtxKey);
			_0024Ss.set_Item(item2.m_playerCtxKey, item2.m_controllerId);
		}
		foreach (PlayerTeamBattleFormationInfo item3 in p1)
		{
			BattleTeamPlayer battleTeamPlayer = _0024YMA(item3);
			if (item3.m_battleCamp == BattleCamp.Attack)
			{
				m_attackPlayerTeamList.Add(battleTeamPlayer);
				_0024qs.Add(battleTeamPlayer._0024CiA());
			}
			else if (item3.m_battleCamp == BattleCamp.Defend)
			{
				m_defendPlayerTeamList.Add(battleTeamPlayer);
				_0024Qs.Add(battleTeamPlayer._0024CiA());
			}
			_0024enA(battleTeamPlayer);
			_0024XMA(battleTeamPlayer._0024uIA());
		}
		return true;
	}

	public virtual void _0024syC()
	{
		if (!m_isStarted)
		{
			m_isStarted = true;
		}
		if (_0024OMA())
		{
			_0024wYC();
			_0024RyC();
			return;
		}
		_0024wYC();
		List<BattleTeamPlayer> list = _0024qyC();
		if (list != null)
		{
			_0024zMA(list);
		}
		_0024EnA();
	}

	private bool _0024OMA()
	{
		return m_compBasicCtx._0024yeC().IsSkipInit;
	}

	public int _0024SyC(BattleTeamType p1)
	{
		int num = 0;
		foreach (BattleTeamPlayer attackPlayerTeam in m_attackPlayerTeamList)
		{
			foreach (BattleActorBase item in attackPlayerTeam._0024yHA())
			{
				if (item._0024BGC() == p1)
				{
					num++;
				}
			}
		}
		foreach (BattleTeamPlayer defendPlayerTeam in m_defendPlayerTeamList)
		{
			foreach (BattleActorBase item2 in defendPlayerTeam._0024yHA())
			{
				if (item2._0024BGC() == p1)
				{
					num++;
				}
			}
		}
		return num;
	}

	public List<int> _0024tyC(ControllerId p1)
	{
		string p2 = _0024cYC(p1);
		return _0024uYC(p2);
	}

	public IList<int> _0024TyC(string p1)
	{
		if (_0024Rs.ContainsKey(p1))
		{
			return _0024Rs.get_Item(p1);
		}
		return EnumerableEmptyRefs.EmptyInts;
	}

	public int _0024uyC(string p1)
	{
		return _0024uYC(p1).Count;
	}

	public int _0024UyC(ControllerId p1)
	{
		if (m_controllerId2UserId.ContainsKey(p1))
		{
			return _0024uyC(m_controllerId2UserId.get_Item(p1));
		}
		return 0;
	}

	public FormationPlayerInfo _0024vyC(ControllerId p1)
	{
		foreach (PlayerTeamBattleFormationInfo playerInitFormation in m_playerInitFormations)
		{
			if (playerInitFormation.m_controllerId == p1)
			{
				return playerInitFormation.m_playerInfo;
			}
		}
		return null;
	}

	public Dictionary<string, List<int>> _0024VyC()
	{
		return _0024rs;
	}

	public bool _0024wyC(ControllerId p1, long p2, out int p3)
	{
		p3 = 0;
		return true;
	}

	public virtual bool _0024WyC()
	{
		return true;
	}

	public List<ControllerId> _0024xyC()
	{
		return null;
	}

	public virtual int _0024XyC(ControllerId p1)
	{
		return 0;
	}

	public bool _0024yyC(ControllerId p1, List<int> p2, out int p3)
	{
		p3 = 0;
		return true;
	}

	public bool _0024YyC(ControllerId p1, List<int> p2, out int p3)
	{
		p3 = 0;
		return true;
	}

	public void _0024zyC(ControllerId p1, int p2, List<int> p3, List<int> p4, List<CharInstanceInfo> p5)
	{
	}

	public void _0024ZyC(ControllerId p1, int p2, List<int> p3, List<int> p4, List<CharInstanceInfo> p5)
	{
	}

	public virtual void _0024aYC(ControllerId p1, List<int> p2)
	{
	}

	public long _0024AYC()
	{
		return 0L;
	}

	public virtual DateTime _0024bYC()
	{
		return DateTime.MinValue;
	}

	public IEnumerable<ControllerId> _0024BYC(BattleCamp p1)
	{
		return p1 switch
		{
			BattleCamp.Attack => (IEnumerable<ControllerId>)_0024qs, 
			BattleCamp.Defend => _0024Qs, 
			_ => EnumerableEmptyRefs.EmptyControllerIds, 
		};
	}

	public string _0024cYC(ControllerId p1)
	{
		m_controllerId2UserId.TryGetValue(p1, out var value);
		return value;
	}

	public bool _0024CYC(ControllerId p1, Dictionary<int, int> p2, out int p3)
	{
		if (_0024FYC())
		{
			p3 = 1046;
			return false;
		}
		m_compRecord._0024acd(p1, p2);
		foreach (KeyValuePair<int, int> item in p2)
		{
			if (m_compActorContainer._0024OVC(item.Key) is BattleActorChar battleActorChar && item.Value != 0)
			{
				battleActorChar._0024PI(item.Value);
			}
		}
		p3 = 0;
		return true;
	}

	public List<int> _0024dYC(ControllerId p1)
	{
		return m_compRecord._0024Acd(p1);
	}

	public void _0024DYC(string p1, List<CharInstanceInfo> p2, List<CharInstanceInfo> p3)
	{
	}

	public virtual bool _0024eYC(ControllerId p1, List<int> p2, long p3, out int p4)
	{
		p4 = 13851;
		return false;
	}

	protected virtual bool _0024EYC(ControllerId p1, int p2)
	{
		return true;
	}

	public CharInstanceInfo _0024fYC(BattleActorBase p1)
	{
		if (!(p1 is BattleActorPlayer battleActorPlayer))
		{
			return null;
		}
		ControllerId p2 = battleActorPlayer._0024sKC();
		int num = battleActorPlayer._0024IJC();
		if (!_0024EYC(p2, num))
		{
			return null;
		}
		CharInstanceInfo charInstanceInfo = null;
		if (battleActorPlayer._0024Nj())
		{
			charInstanceInfo = _0024YYC(num);
		}
		if (charInstanceInfo == null)
		{
			charInstanceInfo = _0024uMA(p2, num);
		}
		return charInstanceInfo;
	}

	public void _0024pMA()
	{
		foreach (KeyValuePair<string, List<int>> item in _0024rs)
		{
			item.Value.Clear();
		}
		ConfigDataBattleSceneInfo p = m_compBasicCtx._0024yeC();
		foreach (BattleTeamPlayer item2 in _0024PMA())
		{
			string p2 = item2._0024uIA();
			foreach (BattleActorBase item3 in item2._0024yHA())
			{
				if (item3 is BattleActorPlayer battleActorPlayer && !p._0024ANA(battleActorPlayer._0024wgC()))
				{
					_0024qMA(p2, battleActorPlayer);
				}
			}
		}
	}

	private IEnumerable<BattleTeamPlayer> _0024PMA()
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

	private void _0024qMA(string p1, BattleActorPlayer p2)
	{
		if (!_0024rs.ContainsKey(p1))
		{
			_0024rs.Add(p1, new List<int>());
		}
		if (!_0024uYC(p1).Contains(p2._0024IJC()))
		{
			_0024rs.get_Item(p1).Add(p2._0024IJC());
			DebugUtility._0024VDb("m_userId2FormationCharIds -> AddFormationCharId formationCharIds:{0} playerCtxKey:{1}", _0024rs.get_Item(p1).Count, p1);
		}
	}

	private void _0024QMA(string p1, BattleActorPlayer p2)
	{
		if (_0024rs.ContainsKey(p1))
		{
			_0024rs.get_Item(p1).Remove(p2._0024IJC());
		}
	}

	public bool _0024FYC()
	{
		return m_isAllSetupEnd;
	}

	public bool _0024gYC()
	{
		if (m_isStarted && m_confirmedControllerIds.Count == m_curWorkingTeamList.Count)
		{
			return true;
		}
		return false;
	}

	public bool _0024GYC(ControllerId p1)
	{
		return m_confirmedControllerIds.Contains(p1);
	}

	public List<ConfActorPose> _0024hYC()
	{
		return _0024rMA(BattleCamp.Attack);
	}

	public List<ConfActorPose> _0024HYC()
	{
		return _0024rMA(BattleCamp.Defend);
	}

	protected List<ConfActorPose> _0024rMA(BattleCamp p1)
	{
		return p1 switch
		{
			BattleCamp.Attack => (List<ConfActorPose>)m_compBasicCtx._0024yeC().AttackTeamFormationGrids, 
			BattleCamp.Defend => m_compBasicCtx._0024yeC().DefendTeamFormationGrids, 
			_ => null, 
		};
	}

	public List<ConfActorPose> _0024iYC(ControllerId p1)
	{
		BattleCamp p2 = ControllerIdHelper._0024IEb(p1);
		int num = _0024SMA(p2);
		if (num == 1)
		{
			return _0024rMA(p2);
		}
		List<ConfActorPose> list = _0024rMA(p2);
		int num2 = list.Count / num;
		if (list.Count % num > 0)
		{
			num2++;
		}
		int num3 = _0024RMA(p1);
		int num4 = num3 * num2;
		int count = num2;
		if (num4 > 0 && num4 * num2 > list.Count)
		{
			count = list.Count - num3 * num2;
		}
		return list.GetRange(num4, count);
	}

	private int _0024RMA(ControllerId p1)
	{
		switch (p1)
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

	private List<BattleTeamPlayer> _0024sMA(BattleCamp p1)
	{
		return p1 switch
		{
			BattleCamp.Attack => m_attackPlayerTeamList, 
			BattleCamp.Defend => m_defendPlayerTeamList, 
			_ => null, 
		};
	}

	private int _0024SMA(BattleCamp p1)
	{
		return p1 switch
		{
			BattleCamp.Attack => m_attackPlayerTeamCount, 
			BattleCamp.Defend => m_defendPlayerTeamCount, 
			_ => 0, 
		};
	}

	public bool _0024IYC()
	{
		if (m_curWorkingTeamList == null || m_curWorkingTeamList.Count == 0)
		{
			return true;
		}
		return _0024pyC(m_curWorkingTeamList.get_Item(0));
	}

	public abstract bool _0024pyC(BattleTeamPlayer p1);

	public abstract bool _0024PyC(BattleTeamPlayer p1);

	protected int _0024tMA(BattleTeamPlayer p1, bool p2 = false)
	{
		int num = 0;
		foreach (BattleActorBase item in p1._0024yHA(p1: true))
		{
			if (item._0024vgC() == BattleActorSourceType.Formation)
			{
				if (p2 && item._0024VgC() == BattleActorType.FaBao)
				{
					num++;
				}
				else if (!p2 && item._0024VgC() != BattleActorType.FaBao)
				{
					num++;
				}
			}
		}
		return num;
	}

	public virtual bool _0024jYC(ControllerId p1, CharInstanceInfo p2, Grid2D p3, out int p4)
	{
		if (!_0024JYC(p1, p2, p3, out p4))
		{
			return false;
		}
		PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem = _0024VYC(p1).m_reforceItems.Find((PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem2) => reInforceItem2.m_charId == p2.m_charId);
		if (reInforceItem != null && _0024rYC(p1, reInforceItem.m_charId, reInforceItem.m_skillId, out p4))
		{
			return false;
		}
		if (m_compActorContainer._0024UVC(p3) is BattleActorPlayer p5)
		{
			_0024WMA(p5);
		}
		BattleActorPlayer battleActorPlayer = _0024UMA(p1, p2, p3);
		battleActorPlayer._0024oj(p2._0024Xgb());
		_0024AnA(p1, battleActorPlayer, p3);
		return true;
	}

	public virtual bool _0024JYC(ControllerId p1, CharInstanceInfo p2, Grid2D p3, out int p4)
	{
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			p4 = 0;
			return true;
		}
		if (!_0024KnA(p1))
		{
			p4 = 1003;
			return false;
		}
		if (_0024GYC(p1))
		{
			p4 = 1003;
			return false;
		}
		if (!_0024bzC(p1, p2, out p4))
		{
			return false;
		}
		BattleGrid battleGrid = m_compMap._0024wEC(p3);
		if (battleGrid == null)
		{
			p4 = 1014;
			return false;
		}
		if (!_0024KYC(p1, p2))
		{
			p4 = 1012;
			return false;
		}
		if (!_0024TMA(p2.m_charId, battleGrid, out p4))
		{
			return false;
		}
		BattleTeamPlayer battleTeamPlayer = _0024lnA(p1);
		if (!_0024iYC(p1).Exists((ConfActorPose confActorPose) => confActorPose.X == p3.m_x && confActorPose.Y == p3.m_y))
		{
			p4 = 1007;
			return false;
		}
		BattleActorChar battleActorChar = battleGrid._0024JH();
		if (battleActorChar == null && _0024pyC(battleTeamPlayer))
		{
			p4 = 1002;
			return false;
		}
		if (battleActorChar != null && battleActorChar._0024cGC() != battleTeamPlayer)
		{
			p4 = 1006;
			return false;
		}
		PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem = _0024VYC(p1).m_reforceItems.Find((PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem2) => reInforceItem2.m_charId == p2.m_charId);
		if (reInforceItem != null && !_0024RYC(p1, reInforceItem.m_charId, reInforceItem.m_skillId, out p4))
		{
			return false;
		}
		p4 = 0;
		return true;
	}

	private bool _0024TMA(int p1, BattleGrid p2, out int p3)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		if (configDataCharacterInfo == null)
		{
			p3 = 1012;
			return false;
		}
		if (!p2._0024gH(configDataCharacterInfo.MoveType))
		{
			p3 = 1013;
			return false;
		}
		if (!_0024kYC(p1, p2, out p3))
		{
			return false;
		}
		p3 = 0;
		return true;
	}

	protected virtual bool _0024kYC(int p1, BattleGrid p2, out int p3)
	{
		p3 = 0;
		return true;
	}

	protected virtual bool _0024KYC(ControllerId p1, CharInstanceInfo p2)
	{
		return true;
	}

	protected CharInstanceInfo _0024uMA(ControllerId p1, int p2)
	{
		return null;
	}

	private BattleActorPlayer _0024UMA(ControllerId p1, CharInstanceInfo p2, Grid2D p3)
	{
		BattleTeamPlayer battleTeamPlayer = _0024lnA(p1);
		int p4 = _0024VMA(battleTeamPlayer._0024VHA(), p2.m_charId);
		BattleActorPose? battleActorPose = _0024inA(battleTeamPlayer._0024VHA(), p3);
		BattleActorPlayer battleActorPlayer = m_compActorContainer._0024bwC(BattleActorSourceType.Formation, battleTeamPlayer, p2, battleActorPose.Value, p4, null, 0);
		if (battleActorPlayer == null)
		{
			throw new Exception("BattleCompActorContainer::CreatePlayerActor error");
		}
		_0024qMA(battleTeamPlayer._0024uIA(), battleActorPlayer);
		return battleActorPlayer;
	}

	protected BattleActorPlayer _0024vMA(BattleTeamPlayer p1, CharInstanceInfo p2, BattleActorPose p3)
	{
		int p4 = _0024VMA(p1._0024VHA(), p2.m_charId);
		BattleActorPlayer battleActorPlayer = m_compActorContainer._0024bwC(BattleActorSourceType.Formation, p1, p2, p3, p4, null, 0);
		if (battleActorPlayer == null)
		{
			throw new Exception("BattleCompActorContainer::CreatePlayerActor error");
		}
		_0024qMA(p1._0024uIA(), battleActorPlayer);
		return battleActorPlayer;
	}

	private int _0024VMA(BattleTeamType p1, int p2)
	{
		return _0024MnA(p1, p2)?.ActorId ?? 0;
	}

	public virtual bool _0024lYC(ControllerId p1, int p2, Grid2D p3, out int p4)
	{
		if (!_0024LYC(p1, p2, p3, out p4))
		{
			return false;
		}
		if (!(m_compActorContainer._0024OVC(p2) is BattleActorChar battleActorChar))
		{
			return false;
		}
		BattleActorChar battleActorChar2 = m_compMap._0024wEC(p3)._0024JH();
		if (battleActorChar2 != null)
		{
			Grid2D p5 = battleActorChar._0024GGC();
			Grid2D p6 = battleActorChar2._0024GGC();
			m_compActorContainer._0024FwC(battleActorChar, battleActorChar2);
			_0024bnA(battleActorChar, battleActorChar2, p5, p6);
		}
		else
		{
			BattleTeamPlayer battleTeamPlayer = _0024lnA(p1);
			BattleActorPose? battleActorPose = _0024inA(battleTeamPlayer._0024VHA(), p3);
			m_compActorContainer._0024fwC(battleActorChar, battleActorPose.Value);
			_0024BnA(battleActorChar, battleActorPose.Value.m_location);
		}
		return true;
	}

	public bool _0024LYC(ControllerId p1, int p2, Grid2D p3, out int p4)
	{
		p4 = 0;
		if (!_0024KnA(p1))
		{
			p4 = 1003;
			return false;
		}
		if (_0024GYC(p1))
		{
			p4 = 1003;
			return false;
		}
		BattleTeamPlayer battleTeamPlayer = _0024lnA(p1);
		if (!_0024inA(battleTeamPlayer._0024VHA(), p3).HasValue)
		{
			p4 = 1007;
			return false;
		}
		BattleActorChar battleActorChar = battleTeamPlayer._0024VIA(p2);
		if (battleActorChar == null || !battleActorChar._0024fJC())
		{
			p4 = 1005;
			return false;
		}
		BattleGrid battleGrid = m_compMap._0024wEC(p3);
		if (!_0024wMA(battleActorChar, battleGrid, out p4))
		{
			return false;
		}
		BattleActorChar battleActorChar2 = battleGrid._0024JH();
		if (battleActorChar2 != null)
		{
			BattleGrid p5 = battleActorChar._0024oGC();
			if (!_0024wMA(battleActorChar2, p5, out p4))
			{
				return false;
			}
			if (battleActorChar2._0024cGC() != battleTeamPlayer)
			{
				p4 = 1006;
				return false;
			}
			if (!_0024BzC(battleActorChar2))
			{
				p4 = 1008;
				return false;
			}
		}
		return true;
	}

	public bool _0024mYC(BattleTeamBase p1, int p2, Grid2D p3, out int p4)
	{
		p4 = 0;
		if (!(p1 is BattleTeamPlayer battleTeamPlayer))
		{
			p4 = 1003;
			return false;
		}
		if (_0024GYC(p1._0024CiA()))
		{
			p4 = 1003;
			return false;
		}
		if (!_0024inA(p1._0024VHA(), p3).HasValue)
		{
			p4 = 1007;
			return false;
		}
		BattleActorChar battleActorChar = battleTeamPlayer._0024VIA(p2);
		if (battleActorChar == null || !battleActorChar._0024fJC())
		{
			p4 = 1005;
			return false;
		}
		BattleGrid battleGrid = m_compMap._0024wEC(p3);
		if (!_0024wMA(battleActorChar, battleGrid, out p4))
		{
			return false;
		}
		BattleActorChar battleActorChar2 = battleGrid._0024JH();
		if (battleActorChar2 != null)
		{
			BattleGrid p5 = battleActorChar._0024oGC();
			if (!_0024wMA(battleActorChar2, p5, out p4))
			{
				return false;
			}
			if (battleActorChar2._0024cGC() != p1)
			{
				p4 = 1006;
				return false;
			}
			if (!_0024BzC(battleActorChar2))
			{
				p4 = 1008;
				return false;
			}
		}
		return true;
	}

	public virtual bool _0024MYC(BattleTeamBase p1, int p2, Grid2D p3, out int p4)
	{
		if (!_0024mYC(p1, p2, p3, out p4))
		{
			return false;
		}
		if (!(m_compActorContainer._0024OVC(p2) is BattleActorChar battleActorChar))
		{
			return false;
		}
		BattleActorChar battleActorChar2 = m_compMap._0024wEC(p3)._0024JH();
		if (battleActorChar2 != null)
		{
			Grid2D p5 = battleActorChar._0024GGC();
			Grid2D p6 = battleActorChar2._0024GGC();
			m_compActorContainer._0024FwC(battleActorChar, battleActorChar2);
			_0024bnA(battleActorChar, battleActorChar2, p5, p6);
		}
		else
		{
			BattleActorPose? battleActorPose = _0024inA(p1._0024VHA(), p3);
			m_compActorContainer._0024fwC(battleActorChar, battleActorPose.Value);
			_0024BnA(battleActorChar, battleActorPose.Value.m_location);
		}
		return true;
	}

	private bool _0024wMA(BattleActorChar p1, BattleGrid p2, out int p3)
	{
		if (!p2._0024gH(p1._0024jI()))
		{
			p3 = 1013;
			return false;
		}
		if (!_0024kYC(p1._0024IJC(), p2, out p3))
		{
			return false;
		}
		p3 = 0;
		return true;
	}

	public virtual bool _0024nYC(ControllerId p1, int p2, out int p3)
	{
		p3 = 0;
		if (!_0024NYC(p1, p2, out p3))
		{
			return false;
		}
		BattleActorPlayer p4 = m_compActorContainer._0024OVC(p2) as BattleActorPlayer;
		_0024WMA(p4);
		return true;
	}

	public virtual bool _0024NYC(ControllerId p1, int p2, out int p3)
	{
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			p3 = 0;
			return true;
		}
		if (!_0024KnA(p1))
		{
			p3 = 1003;
			return false;
		}
		if (_0024GYC(p1))
		{
			p3 = 1003;
			return false;
		}
		BattleActorChar battleActorChar = _0024lnA(p1)._0024VIA(p2);
		if (battleActorChar == null || !battleActorChar._0024fJC())
		{
			p3 = 1005;
			return false;
		}
		if (!_0024czC(battleActorChar))
		{
			p3 = 1020;
			return false;
		}
		p3 = 0;
		return true;
	}

	protected void _0024WMA(BattleActorChar p1)
	{
		if (p1 == null)
		{
			return;
		}
		m_compActorContainer._0024ewC(p1);
		m_compActorContainer._0024iwC(p1._0024wgC());
		if (p1._0024cGC() is BattleTeamPlayer battleTeamPlayer)
		{
			if (p1._0024fJC())
			{
				_0024QMA(battleTeamPlayer._0024uIA(), p1 as BattleActorPlayer);
			}
			_0024cnA(p1);
		}
	}

	public bool _0024oYC(ControllerId p1, FaBaoInstanceInfo p2, int p3, out int p4)
	{
		if (!_0024OYC(p1, p2, p3, out p4))
		{
			return false;
		}
		BattleTeamPlayer p5 = _0024lnA(p1);
		BattleActorFaBao battleActorFaBao = m_compActorContainer._0024CwC(BattleActorSourceType.Formation, p5, p2, p3);
		DebugUtility._0024VDb("SetFaBaoActorInFormation fabao id:{0}, actor id:{1}, slotId:{2}", p2.FaBaoId, battleActorFaBao._0024wgC(), p3);
		_0024CnA(battleActorFaBao);
		return true;
	}

	public bool _0024OYC(ControllerId p1, FaBaoInstanceInfo p2, int p3, out int p4)
	{
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			p4 = 0;
			return true;
		}
		if (!_0024KnA(p1))
		{
			p4 = 1003;
			return false;
		}
		if (_0024GYC(p1))
		{
			p4 = 1003;
			return false;
		}
		if (!_0024LnA(p1, p2.FaBaoId, p3, out p4))
		{
			return false;
		}
		ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(p2.FaBaoId);
		if (configDataFaBaoInfo == null)
		{
			p4 = 13000;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataFaBaoInfo.CharacterID) == null)
		{
			p4 = 13000;
			return false;
		}
		p4 = 0;
		return true;
	}

	public bool _0024pYC(ControllerId p1, int p2, out int p3)
	{
		if (!_0024PYC(p1, p2, out p3))
		{
			return false;
		}
		BattleTeamPlayer battleTeamPlayer = _0024lnA(p1);
		int p4 = battleTeamPlayer._0024EIA(p2);
		battleTeamPlayer._0024eIA(0, p4);
		BattleActorFaBao p5 = battleTeamPlayer._0024wIA(p2);
		_0024WMA(p5);
		_0024dnA(p5);
		return true;
	}

	public bool _0024PYC(ControllerId p1, int p2, out int p3)
	{
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			p3 = 0;
			return true;
		}
		if (!_0024KnA(p1))
		{
			p3 = 1003;
			return false;
		}
		if (_0024GYC(p1))
		{
			p3 = 1003;
			return false;
		}
		BattleTeamPlayer battleTeamPlayer = _0024lnA(p1);
		BattleActorFaBao battleActorFaBao = battleTeamPlayer._0024wIA(p2);
		if (battleActorFaBao == null)
		{
			p3 = 1005;
			return false;
		}
		if (battleTeamPlayer._0024EIA(p2) == 0)
		{
			p3 = 1005;
			return false;
		}
		if (!battleActorFaBao._0024gJC())
		{
			p3 = 1090;
			return false;
		}
		if (!_0024czC(battleActorFaBao))
		{
			p3 = 1020;
			return false;
		}
		p3 = 0;
		return true;
	}

	public bool _0024qYC(ControllerId p1, int p2, int p3, int p4, int p5, out int p6)
	{
		if (!_0024QYC(p1, p2, p3, p4, p5, out p6))
		{
			return false;
		}
		BattleActorChar battleActorChar = (m_compActorContainer._0024nVC(p1) as BattleTeamPlayer)._0024vIA(p2);
		if (battleActorChar != null && !_0024nYC(p1, battleActorChar._0024wgC(), out p6))
		{
			return false;
		}
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _0024VYC(p1);
		if (playerTeamBattleFormationInfo == null)
		{
			p6 = 1003;
			return false;
		}
		playerTeamBattleFormationInfo.m_reforceItems.Add(new PlayerTeamBattleFormationInfo.ReInforceItem
		{
			m_charId = p2,
			m_skillId = p3,
			m_skinId = p4,
			m_star = p5
		});
		if (_0024Os != null)
		{
			_0024Os(p1, p2, p3, playerTeamBattleFormationInfo.m_reforceItems.Count - 1);
		}
		p6 = 0;
		return true;
	}

	public bool _0024QYC(ControllerId p1, int p2, int p3, int p4, int p5, out int p6)
	{
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			p6 = 0;
			return true;
		}
		BattleBase battleBase = m_owner as BattleBase;
		if (!battleBase._0024WyA())
		{
			p6 = 1119;
			return false;
		}
		if (battleBase._0024ryA())
		{
			p6 = 1130;
			return false;
		}
		if (!_0024KnA(p1))
		{
			p6 = 1003;
			return false;
		}
		if (_0024GYC(p1))
		{
			p6 = 1003;
			return false;
		}
		if (!_0024xMA(p1, p2, p3, p4, p5, out p6))
		{
			return false;
		}
		p6 = 0;
		return true;
	}

	protected bool _0024xMA(ControllerId p1, int p2, int p3, int p4, int p5, out int p6)
	{
		if (!(m_compActorContainer._0024nVC(p1) is BattleTeamPlayer battleTeamPlayer))
		{
			p6 = 1004;
			return false;
		}
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _0024VYC(p1);
		if (playerTeamBattleFormationInfo == null)
		{
			p6 = 1003;
			return false;
		}
		if (playerTeamBattleFormationInfo.m_reforceItems.Find((PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem) => reInforceItem.m_charId == p2 && reInforceItem.m_skillId == p3) != null)
		{
			p6 = 1125;
			return false;
		}
		if (playerTeamBattleFormationInfo.m_reforceItems.Count >= ConfigDataCharacterReInforceInfo.S_FORMATION_NUM_MAX)
		{
			p6 = 1123;
			return false;
		}
		List<CareerType> list = new List<CareerType>();
		foreach (PlayerTeamBattleFormationInfo.ReInforceItem reforceItem in playerTeamBattleFormationInfo.m_reforceItems)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(reforceItem.m_charId);
			if (configDataCharacterInfo == null)
			{
				p6 = 1012;
				return false;
			}
			if (list.Contains(configDataCharacterInfo.Career))
			{
				p6 = 1124;
				return false;
			}
			list.Add(configDataCharacterInfo.Career);
		}
		BattleActorChar battleActorChar = battleTeamPlayer._0024vIA(p2);
		if (battleActorChar != null && !_0024NYC(p1, battleActorChar._0024wgC(), out p6))
		{
			return false;
		}
		p6 = 0;
		return true;
	}

	public bool _0024rYC(ControllerId p1, int p2, int p3, out int p4)
	{
		if (!_0024RYC(p1, p2, p3, out p4))
		{
			return false;
		}
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _0024VYC(p1);
		if (playerTeamBattleFormationInfo == null)
		{
			p4 = 1003;
			return false;
		}
		int num = playerTeamBattleFormationInfo.m_reforceItems.FindIndex((PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem) => reInforceItem.m_charId == p2 && reInforceItem.m_skillId == p3);
		if (num >= 0)
		{
			playerTeamBattleFormationInfo.m_reforceItems.RemoveAt(num);
		}
		if (_0024ps != null)
		{
			_0024ps(p1, p2, p3, num);
		}
		p4 = 0;
		return true;
	}

	public bool _0024RYC(ControllerId p1, int p2, int p3, out int p4)
	{
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			p4 = 0;
			return true;
		}
		if ((m_owner as BattleBase)._0024ryA())
		{
			p4 = 1130;
			return false;
		}
		if (!_0024KnA(p1))
		{
			p4 = 1003;
			return false;
		}
		if (_0024GYC(p1))
		{
			p4 = 1003;
			return false;
		}
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _0024VYC(p1);
		if (playerTeamBattleFormationInfo == null)
		{
			p4 = 1003;
			return false;
		}
		if (playerTeamBattleFormationInfo.m_reforceItems.Find((PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem) => reInforceItem.m_charId == p2 && reInforceItem.m_skillId == p3) == null)
		{
			p4 = 1126;
			return false;
		}
		p4 = 0;
		return true;
	}

	public List<PlayerTeamBattleFormationInfo.ReInforceItem> _0024pvC(ControllerId p1)
	{
		List<PlayerTeamBattleFormationInfo.ReInforceItem> list = new List<PlayerTeamBattleFormationInfo.ReInforceItem>();
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _0024VYC(p1);
		if (playerTeamBattleFormationInfo != null)
		{
			list.AddRange(playerTeamBattleFormationInfo.m_reforceItems);
		}
		return list;
	}

	public bool _0024sYC(ControllerId p1, int p2, int p3, out int p4)
	{
		if (!_0024SYC(p1, p2, p3, out p4))
		{
			return false;
		}
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _0024VYC(p1);
		if (playerTeamBattleFormationInfo == null)
		{
			p4 = 1003;
			return false;
		}
		p4 = 0;
		if (p2 == p3)
		{
			return true;
		}
		int index = playerTeamBattleFormationInfo.m_reforceItems.FindIndex((PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem3) => reInforceItem3.m_skillId == p2);
		int index2 = playerTeamBattleFormationInfo.m_reforceItems.FindIndex((PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem3) => reInforceItem3.m_skillId == p3);
		PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem = playerTeamBattleFormationInfo.m_reforceItems.get_Item(index);
		PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem2 = playerTeamBattleFormationInfo.m_reforceItems.get_Item(index2);
		playerTeamBattleFormationInfo.m_reforceItems.set_Item(index, reInforceItem2);
		playerTeamBattleFormationInfo.m_reforceItems.set_Item(index2, reInforceItem);
		if (_0024Ps != null)
		{
			_0024Ps(p1, reInforceItem.m_charId, reInforceItem.m_skillId, reInforceItem2.m_charId, reInforceItem2.m_skillId);
		}
		return true;
	}

	public bool _0024SYC(ControllerId p1, int p2, int p3, out int p4)
	{
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			p4 = 0;
			return true;
		}
		if (!_0024KnA(p1))
		{
			p4 = 1003;
			return false;
		}
		if (_0024GYC(p1))
		{
			p4 = 1003;
			return false;
		}
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _0024VYC(p1);
		if (playerTeamBattleFormationInfo == null)
		{
			p4 = 1003;
			return false;
		}
		if (playerTeamBattleFormationInfo.m_reforceItems.Find((PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem) => reInforceItem.m_skillId == p2) == null)
		{
			p4 = 1126;
			return false;
		}
		if (playerTeamBattleFormationInfo.m_reforceItems.Find((PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem) => reInforceItem.m_skillId == p3) == null)
		{
			p4 = 1126;
			return false;
		}
		p4 = 0;
		return true;
	}

	public virtual bool _0024tYC(ControllerId p1, out int p2)
	{
		if (!_0024TYC(p1, out p2))
		{
			return false;
		}
		BattleTeamPlayer p3 = _0024lnA(p1);
		if (!_0024vYC(p3))
		{
			p2 = 1046;
			return false;
		}
		p2 = 0;
		return true;
	}

	public virtual bool _0024oyC(ControllerId p1, out int p2)
	{
		p2 = 1070;
		return false;
	}

	public virtual bool _0024OyC(ControllerId p1, out int p2)
	{
		p2 = 1070;
		return false;
	}

	public virtual bool _0024TYC(ControllerId p1, out int p2)
	{
		if (!_0024KnA(p1))
		{
			p2 = 1001;
			return false;
		}
		BattleTeamPlayer p3 = _0024lnA(p1);
		if (!_0024QyC(p3))
		{
			p2 = 1028;
			return false;
		}
		p2 = 0;
		return true;
	}

	public List<int> _0024uYC(string p1)
	{
		if (!string.IsNullOrEmpty(p1) && _0024rs.ContainsKey(p1))
		{
			return _0024rs.get_Item(p1);
		}
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public void _0024XMA(string p1)
	{
		ControllerId p2 = _0024yMA(p1);
		List<ConfActorPose> list = _0024iYC(p2);
		BattleCamp p3 = ControllerIdHelper._0024IEb(p2);
		List<ConfActorPose> list2 = _0024rMA(p3);
		List<int> list3 = new List<int>(list2.Capacity);
		List<int> list4 = new List<int>();
		foreach (ConfActorPose item2 in list2)
		{
			if (list.Contains(item2))
			{
				BattleActorChar battleActorChar = m_compActorContainer._0024UVC(new Grid2D(item2.X, item2.Y));
				if (battleActorChar != null && !m_compBasicCtx._0024yeC()._0024ANA(battleActorChar._0024wgC()))
				{
					int item = battleActorChar._0024IJC();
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
		_0024Rs.set_Item(p1, list3);
		foreach (BattleActorBase item3 in m_compActorContainer._0024LVC(p2)._0024yHA())
		{
			if (item3 is BattleActorPlayer battleActorPlayer && !m_compBasicCtx._0024yeC()._0024ANA(item3._0024wgC()))
			{
				if (!list3.Contains(battleActorPlayer._0024IJC()))
				{
					list3.Add(battleActorPlayer._0024IJC());
				}
				if (!list4.Contains(battleActorPlayer._0024IJC()))
				{
					list4.Add(battleActorPlayer._0024IJC());
				}
			}
		}
		_0024rs.set_Item(p1, list4);
		DebugUtility._0024VDb("m_userId2FormationCharIds -> SaveFormationCharIdsByPlayerCtxKey formationCharIds:{0} playerCtxKey:{1}", list4.Count, p1);
	}

	public ControllerId _0024yMA(string p1)
	{
		if (_0024Ss.ContainsKey(p1))
		{
			return _0024Ss.get_Item(p1);
		}
		return ControllerId.ControllerId_None;
	}

	public override void _0024XeC(uint p1)
	{
		if (!m_isStarted || m_compBasicCtx._0024zeC())
		{
			return;
		}
		m_confirmStartDuration += p1;
		if (!_0024FYC() && m_curWorkingTeamList != null)
		{
			_0024GnA(p1);
			if (m_confirmedControllerIds.Count == m_curWorkingTeamList.Count)
			{
				_0024RyC();
			}
			else if (_0024WYC())
			{
				_0024xYC();
			}
		}
	}

	protected BattleTeamPlayer _0024YMA(PlayerTeamBattleFormationInfo p1)
	{
		ControllerId controllerId = p1.m_controllerId;
		BattleTeamType p2 = ControllerIdHelper._0024HEb(controllerId);
		BattleTeamPlayer battleTeamPlayer = (BattleTeamPlayer)m_compActorContainer._0024LVC(controllerId);
		if (battleTeamPlayer == null)
		{
			battleTeamPlayer = m_compActorContainer._0024AwC(p2, controllerId);
		}
		m_compActorContainer._0024YVC(battleTeamPlayer, p1.m_playerCtxKey);
		if (!_0024UYC(p1, battleTeamPlayer))
		{
			return null;
		}
		return battleTeamPlayer;
	}

	protected virtual bool _0024UYC(PlayerTeamBattleFormationInfo p1, BattleTeamPlayer p2)
	{
		if (p1.m_members != null && p1.m_members.Count != 0)
		{
			foreach (PlayerTeamBattleFormationInfo.Item member in p1.m_members)
			{
				if (_0024pyC(p2))
				{
					break;
				}
				BattleActorPose? battleActorPose = _0024HnA(p2._0024VHA(), member.m_charIntanceInfo.m_charId);
				if (!battleActorPose.HasValue)
				{
					battleActorPose = ((!member.m_location.HasValue) ? _0024jnA(p2._0024CiA()) : _0024inA(p2._0024VHA(), member.m_location.Value));
				}
				if (!battleActorPose.HasValue || m_compActorContainer._0024UVC(battleActorPose.Value.m_location) != null)
				{
					continue;
				}
				ConfigDataBattleSceneInfo p3 = m_compBasicCtx._0024yeC();
				int num = p3._0024bNA(p2._0024VHA(), member.m_charIntanceInfo.m_charId);
				if (num == 0)
				{
					num = member.m_actorId;
					m_compActorContainer._0024HwC(num);
				}
				if (!p3._0024ANA(num))
				{
					BattleActorPlayer battleActorPlayer = m_compActorContainer._0024bwC(BattleActorSourceType.Formation, p2, member.m_charIntanceInfo, battleActorPose.Value, num, member.m_actionValue, member.m_aiTacticId);
					if (battleActorPlayer != null)
					{
						_0024qMA(p1.m_playerCtxKey, battleActorPlayer);
					}
					else
					{
						DebugUtility._0024WDb("InitSinglePlayerTeamInitFormation::BattleCompFormationSetupBase CreatePlayerActor fail");
					}
				}
			}
		}
		if (p1.m_fabaoItems != null && p1.m_fabaoItems.Count != 0)
		{
			foreach (PlayerTeamBattleFormationInfo.FaBaoItem fabaoItem in p1.m_fabaoItems)
			{
				if (_0024PyC(p2))
				{
					break;
				}
				int actorId = fabaoItem.m_actorId;
				m_compActorContainer._0024HwC(actorId);
				if (m_compActorContainer._0024CwC(BattleActorSourceType.Formation, p2, fabaoItem.m_faBaoInstanceInfo, fabaoItem.m_slotId, actorId) == null)
				{
					DebugUtility._0024WDb("InitSinglePlayerTeamInitFormation::BattleCompFormationSetupBase CreateFaBaoActor fail");
				}
			}
		}
		p2._0024diA(p1.m_controllerId);
		return true;
	}

	protected abstract List<BattleTeamPlayer> _0024qyC();

	protected void _0024zMA(List<BattleTeamPlayer> p1)
	{
		m_curWorkingTeamStartTime = m_compBasicCtx._0024YeC();
		m_curWorkingTeamList.Clear();
		foreach (BattleTeamPlayer item in p1)
		{
			_0024ryC(item);
		}
	}

	protected virtual void _0024ryC(BattleTeamPlayer p1)
	{
		_0024ZMA(p1);
	}

	protected void _0024ZMA(BattleTeamPlayer p1)
	{
		m_curWorkingTeamList.Add(p1);
		if (_0024hs != null)
		{
			_0024hs(p1);
		}
		DebugUtility._0024VDb("OnTeamFormationSetupStart, team controller:{0}", p1._0024CiA());
	}

	protected void _0024anA(ControllerId p1, int p2)
	{
		if (_0024Ms != null)
		{
			_0024Ms(p1, p2);
		}
	}

	protected void _0024AnA(ControllerId p1, BattleActorBase p2, Grid2D p3)
	{
		if (_0024Hs != null)
		{
			_0024Hs(p2, p3);
		}
	}

	public void _0024bnA(BattleActorBase p1, BattleActorBase p2, Grid2D p3, Grid2D p4)
	{
		if (_0024is != null)
		{
			_0024is(p1, p2, p3, p4);
		}
	}

	protected void _0024BnA(BattleActorBase p1, Grid2D p2)
	{
		if (_0024Is != null)
		{
			_0024Is(p1, p2);
		}
	}

	protected void _0024cnA(BattleActorBase p1)
	{
		if (_0024js != null)
		{
			_0024js(p1);
		}
	}

	protected void _0024CnA(BattleActorFaBao p1)
	{
		if (_0024Js != null)
		{
			_0024Js(p1);
		}
	}

	protected void _0024dnA(BattleActorFaBao p1)
	{
		if (_0024ks != null)
		{
			_0024ks(p1);
		}
	}

	protected void _0024DnA(BattleTeamPlayer p1)
	{
		if (_0024ls != null)
		{
			_0024ls(p1);
		}
	}

	protected virtual bool _0024vYC(BattleTeamPlayer p1)
	{
		if (m_confirmedControllerIds.Contains(p1._0024CiA()))
		{
			return false;
		}
		m_confirmedControllerIds.Add(p1._0024CiA());
		p1._0024XIA();
		_0024enA(p1);
		_0024XMA(p1._0024uIA());
		if (_0024Ks != null)
		{
			_0024Ks(p1);
		}
		m_controllerIdConfirmTimes.set_Item(p1._0024CiA(), DateTime.Now);
		return true;
	}

	protected void _0024enA(BattleTeamPlayer p1)
	{
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _0024VYC(p1._0024CiA());
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo2 = new PlayerTeamBattleFormationInfo();
		playerTeamBattleFormationInfo2.m_playerCtxKey = p1._0024uIA();
		playerTeamBattleFormationInfo2.m_playerInfo = playerTeamBattleFormationInfo.m_playerInfo;
		playerTeamBattleFormationInfo2.IsRealPlayer = playerTeamBattleFormationInfo.IsRealPlayer;
		foreach (BattleActorBase item3 in p1._0024yHA(p1: true))
		{
			if (!(item3 is BattleActorChar battleActorChar) || battleActorChar._0024vgC() != BattleActorSourceType.Formation)
			{
				continue;
			}
			if (battleActorChar._0024gJC())
			{
				if (battleActorChar is BattleActorFaBao battleActorFaBao)
				{
					int slotId = p1._0024EIA(battleActorFaBao._0024Hj());
					PlayerTeamBattleFormationInfo.FaBaoItem item = new PlayerTeamBattleFormationInfo.FaBaoItem
					{
						m_actorId = battleActorChar._0024wgC(),
						m_faBaoInstanceInfo = battleActorFaBao._0024hj(),
						m_slotId = slotId
					};
					playerTeamBattleFormationInfo2.m_fabaoItems.Add(item);
				}
			}
			else
			{
				PlayerTeamBattleFormationInfo.Item item2 = new PlayerTeamBattleFormationInfo.Item();
				item2.m_actorId = battleActorChar._0024wgC();
				item2.m_charIntanceInfo = battleActorChar._0024mI();
				item2.m_location = battleActorChar._0024GGC();
				item2.m_actionValue = battleActorChar._0024pI();
				item2.m_aiTacticId = battleActorChar._0024CjC();
				playerTeamBattleFormationInfo2.m_members.Add(item2);
			}
		}
		playerTeamBattleFormationInfo2.m_controllerId = p1._0024CiA();
		if (p1._0024VHA()._0024cYA())
		{
			playerTeamBattleFormationInfo2.m_battleCamp = BattleCamp.Attack;
		}
		else if (p1._0024VHA()._0024CYA())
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
		m_compRecord._0024ZBd(playerTeamBattleFormationInfo2);
	}

	public PlayerTeamBattleFormationInfo _0024VYC(ControllerId p1)
	{
		foreach (PlayerTeamBattleFormationInfo playerInitFormation in m_playerInitFormations)
		{
			if (playerInitFormation.m_controllerId == p1)
			{
				return playerInitFormation;
			}
		}
		return null;
	}

	protected virtual void _0024wYC()
	{
		if (_0024gs != null)
		{
			_0024gs(_0024knA());
		}
	}

	protected void _0024EnA()
	{
		if (_0024os != null)
		{
			_0024os();
		}
	}

	protected virtual void _0024RyC()
	{
		m_isAllSetupEnd = true;
		foreach (KeyValuePair<string, ControllerId> item in _0024Ss)
		{
			_0024XMA(item.Key);
		}
		if (_0024Gs != null)
		{
			_0024Gs();
		}
	}

	protected virtual bool _0024WYC()
	{
		if (m_confirmTimeout == 0)
		{
			return false;
		}
		return m_confirmStartDuration > m_confirmTimeout;
	}

	protected virtual void _0024xYC()
	{
		foreach (BattleTeamPlayer curWorkingTeam in m_curWorkingTeamList)
		{
			if (!_0024GYC(curWorkingTeam._0024CiA()))
			{
				_0024fnA(curWorkingTeam._0024CiA());
			}
		}
	}

	protected void _0024fnA(ControllerId p1)
	{
		if (_0024Ls != null)
		{
			_0024Ls(p1);
		}
	}

	protected void _0024FnA(ControllerId p1)
	{
		if (_0024ms != null)
		{
			_0024ms(p1);
		}
	}

	protected void _0024gnA()
	{
		if (_0024ns != null)
		{
			_0024ns();
		}
	}

	protected void _0024GnA(uint p1)
	{
		foreach (BattleTeamPlayer curWorkingTeam in m_curWorkingTeamList)
		{
			if (curWorkingTeam._0024cjA(p1) && !_0024GYC(curWorkingTeam._0024CiA()))
			{
				_0024fnA(curWorkingTeam._0024CiA());
			}
		}
	}

	protected void _0024hnA(ControllerId p1)
	{
		if (_0024Ns != null)
		{
			_0024Ns(p1);
		}
	}

	public int _0024ovC(ControllerId p1)
	{
		if (m_playerInitFormations == null)
		{
			return 0;
		}
		return _0024VYC(p1)?.m_fabaoCarryId ?? 0;
	}

	public int _0024OvC(ControllerId p1, FaBaoCustomizeType p2)
	{
		if (m_playerInitFormations == null)
		{
			return 0;
		}
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _0024VYC(p1);
		if (playerTeamBattleFormationInfo != null)
		{
			int value = 0;
			playerTeamBattleFormationInfo.m_fabaoCustomized.TryGetValue((int)p2, out value);
			return value;
		}
		return 0;
	}

	public virtual void _0024XYC(List<CharInstanceInfo> p1, int p2)
	{
	}

	public virtual List<CharInstanceInfo> _0024yYC()
	{
		return EnumerableEmptyRefs.EmptyCharInstanceInfoList;
	}

	public virtual CharInstanceInfo _0024YYC(int p1)
	{
		return null;
	}

	public virtual int _0024zYC()
	{
		return 0;
	}

	public virtual int _0024ZYC()
	{
		return m_compBasicCtx._0024yeC().AttackTeamFormationMax;
	}

	public virtual int _0024azC()
	{
		return m_compBasicCtx._0024yeC().DefendTeamFormationMax;
	}

	protected virtual void _0024AzC()
	{
	}

	protected BattleActorPose? _0024HnA(BattleTeamType p1, int p2)
	{
		BattleSceneActorSetupInfo battleSceneActorSetupInfo = m_owner._0024rDd()._0024yeC().CharActorSetups.Find((BattleSceneActorSetupInfo battleSceneActorSetupInfo2) => battleSceneActorSetupInfo2.TeamType == (int)p1 && battleSceneActorSetupInfo2.CharacterId == p2);
		if (battleSceneActorSetupInfo != null)
		{
			return new BattleActorPose
			{
				m_location = new Grid2D(battleSceneActorSetupInfo.X, battleSceneActorSetupInfo.Y)
			};
		}
		return null;
	}

	protected BattleActorPose? _0024inA(BattleTeamType p1, Grid2D p2)
	{
		List<ConfActorPose> list = null;
		if (_0024nnA(p1))
		{
			list = m_owner._0024rDd()._0024yeC().AttackTeamFormationGrids;
		}
		else if (_0024NnA(p1))
		{
			list = m_owner._0024rDd()._0024yeC().DefendTeamFormationGrids;
		}
		if (list != null)
		{
			ConfActorPose confActorPose = list.Find((ConfActorPose confActorPose2) => confActorPose2.X == p2.m_x && confActorPose2.Y == p2.m_y);
			if (confActorPose != null)
			{
				return new BattleActorPose(confActorPose);
			}
		}
		return null;
	}

	protected BattleActorPose? _0024InA(BattleTeamType p1)
	{
		foreach (BattleActorPose item in _0024JnA(p1))
		{
			if (m_compMap._0024Zh(item.m_location))
			{
				return item;
			}
		}
		return null;
	}

	protected BattleActorPose? _0024jnA(ControllerId p1)
	{
		foreach (ConfActorPose item in _0024iYC(p1))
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

	protected List<BattleActorPose> _0024JnA(BattleTeamType p1)
	{
		List<BattleActorPose> list = new List<BattleActorPose>();
		foreach (BattleSceneActorSetupInfo setup in m_compBasicCtx._0024yeC().CharActorSetups.FindAll((BattleSceneActorSetupInfo battleSceneActorSetupInfo) => battleSceneActorSetupInfo.TeamType == (int)p1))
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
		List<ConfActorPose> list2 = ((!_0024nnA(p1)) ? m_compBasicCtx._0024yeC().DefendTeamFormationGrids : m_compBasicCtx._0024yeC().AttackTeamFormationGrids);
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

	protected List<PlayerAndTeam> _0024knA()
	{
		List<PlayerAndTeam> list = new List<PlayerAndTeam>();
		foreach (BattleTeamPlayer attackPlayerTeam in m_attackPlayerTeamList)
		{
			list.Add(new PlayerAndTeam
			{
				m_playerCtxKey = attackPlayerTeam._0024uIA(),
				m_teamType = attackPlayerTeam._0024VHA(),
				m_teamId = attackPlayerTeam._0024vHA()
			});
		}
		foreach (BattleTeamPlayer defendPlayerTeam in m_defendPlayerTeamList)
		{
			list.Add(new PlayerAndTeam
			{
				m_playerCtxKey = defendPlayerTeam._0024uIA(),
				m_teamType = defendPlayerTeam._0024VHA(),
				m_teamId = defendPlayerTeam._0024vHA()
			});
		}
		return list;
	}

	protected bool _0024KnA(ControllerId p1)
	{
		return _0024lnA(p1) != null;
	}

	protected BattleTeamPlayer _0024lnA(ControllerId p1)
	{
		if (m_curWorkingTeamList == null || m_curWorkingTeamList.Count == 0)
		{
			return null;
		}
		foreach (BattleTeamPlayer curWorkingTeam in m_curWorkingTeamList)
		{
			if (curWorkingTeam._0024CiA() == p1)
			{
				return curWorkingTeam;
			}
		}
		return null;
	}

	public virtual bool _0024bzC(ControllerId p1, CharInstanceInfo p2, out int p3)
	{
		p3 = 0;
		if (!(m_compActorContainer._0024nVC(p1) is BattleTeamPlayer battleTeamPlayer))
		{
			p3 = 1004;
			return false;
		}
		if (battleTeamPlayer._0024vIA(p2.m_charId) != null)
		{
			p3 = 1011;
			return false;
		}
		return true;
	}

	private bool _0024LnA(ControllerId p1, int p2, int p3, out int p4)
	{
		p4 = 0;
		if (!(m_compActorContainer._0024nVC(p1) is BattleTeamPlayer battleTeamPlayer))
		{
			p4 = 1004;
			return false;
		}
		if (battleTeamPlayer._0024wIA(p2) != null)
		{
			p4 = 1092;
			return false;
		}
		if (battleTeamPlayer._0024EIA(p2) > 0)
		{
			p4 = 1092;
			return false;
		}
		int num = battleTeamPlayer._0024fIA(p3);
		if (num < 0)
		{
			p4 = 1100;
			return false;
		}
		if (num != 0)
		{
			p4 = 1101;
			return false;
		}
		return true;
	}

	public bool _0024BzC(IBattleActorChar p1)
	{
		return m_owner._0024rDd()._0024yeC().CharActorSetups.Find((BattleSceneActorSetupInfo battleSceneActorSetupInfo) => battleSceneActorSetupInfo.CharacterId == p1._0024IJC() && battleSceneActorSetupInfo.ActorId == p1._0024wgC())?.CanChangePose ?? true;
	}

	public bool _0024czC(IBattleActorChar p1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext && !projectUPlayerContext.GamePlayer._0024UUd(p1._0024IJC()))
		{
			return false;
		}
		return m_owner._0024rDd()._0024yeC().CharActorSetups.Find((BattleSceneActorSetupInfo battleSceneActorSetupInfo) => battleSceneActorSetupInfo.CharacterId == p1._0024IJC() && battleSceneActorSetupInfo.ActorId == p1._0024wgC())?.CanRemove ?? true;
	}

	protected BattleSceneActorSetupInfo _0024mnA(int p1)
	{
		return m_owner._0024rDd()._0024yeC().CharActorSetups.Find((BattleSceneActorSetupInfo battleSceneActorSetupInfo) => battleSceneActorSetupInfo.ActorId == p1);
	}

	protected BattleSceneActorSetupInfo _0024MnA(BattleTeamType p1, int p2)
	{
		return m_owner._0024rDd()._0024yeC().CharActorSetups.Find((BattleSceneActorSetupInfo battleSceneActorSetupInfo) => battleSceneActorSetupInfo.TeamType == (int)p1 && battleSceneActorSetupInfo.CharacterId == p2);
	}

	protected abstract bool _0024QyC(BattleTeamPlayer p1);

	protected bool _0024nnA(BattleTeamType p1)
	{
		if (p1 != BattleTeamType.TeamA)
		{
			return p1 == BattleTeamType.TeamANpc;
		}
		return true;
	}

	protected bool _0024NnA(BattleTeamType p1)
	{
		if (p1 != BattleTeamType.TeamB && p1 != BattleTeamType.TeamBNpc && p1 != BattleTeamType.TeamC)
		{
			return p1 == BattleTeamType.TeamCNpc;
		}
		return true;
	}

	protected bool _0024onA(ControllerId p1)
	{
		foreach (PlayerTeamBattleFormationInfo playerInitFormation in m_playerInitFormations)
		{
			if (playerInitFormation.m_controllerId == p1)
			{
				return playerInitFormation.IsRealPlayer;
			}
		}
		return true;
	}

	public bool _0024CzC(ControllerId p1, int p2)
	{
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _0024VYC(p1);
		if (playerTeamBattleFormationInfo == null)
		{
			return false;
		}
		PlayerTeamBattleFormationInfo.HuanShouItem huanShouItem = playerTeamBattleFormationInfo.m_huanShouItem;
		if (huanShouItem != null)
		{
			if (huanShouItem.m_huanShouInstanceInfo != null)
			{
				return huanShouItem.m_huanShouInstanceInfo.HuanShouId == p2;
			}
			return false;
		}
		return false;
	}

	public SBSectHuanShouBattleInstanceInfo _0024dzC(ControllerId p1)
	{
		return _0024DzC(p1)?.m_huanShouInstanceInfo;
	}

	public PlayerTeamBattleFormationInfo.HuanShouItem _0024DzC(ControllerId p1)
	{
		return _0024VYC(p1)?.m_huanShouItem;
	}

	public bool _0024ezC(ControllerId p1, PlayerTeamBattleFormationInfo.HuanShouItem p2, out int p3)
	{
		if (!_0024EzC(p1, p2, out p3))
		{
			return false;
		}
		_0024VYC(p1).m_huanShouItem = p2;
		m_compRecord._0024ccd(p1, p2);
		return true;
	}

	public bool _0024EzC(ControllerId p1, PlayerTeamBattleFormationInfo.HuanShouItem p2, out int p3)
	{
		if (!_0024KnA(p1))
		{
			p3 = 1003;
			return false;
		}
		if (_0024GYC(p1))
		{
			p3 = 1003;
			return false;
		}
		if (p2 == null || p2.m_huanShouInstanceInfo == null)
		{
			p3 = 13659;
			return false;
		}
		ConfigDataSBSectHuanShouBaseInfo configDataSBSectHuanShouBaseInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouBaseInfo(p2.m_huanShouInstanceInfo.HuanShouId);
		if (configDataSBSectHuanShouBaseInfo == null)
		{
			p3 = 13572;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataSBSectHuanShouBaseInfo.CharId) == null)
		{
			p3 = 13000;
			return false;
		}
		if (_0024VYC(p1) == null)
		{
			p3 = 1044;
			return false;
		}
		p3 = 0;
		return true;
	}

	public bool _0024fzC(ControllerId p1, out int p2)
	{
		if (!_0024FzC(p1, out p2))
		{
			return false;
		}
		_0024VYC(p1).m_huanShouItem = null;
		p2 = 0;
		return true;
	}

	public bool _0024FzC(ControllerId p1, out int p2)
	{
		if (!_0024KnA(p1))
		{
			p2 = 1003;
			return false;
		}
		if (_0024GYC(p1))
		{
			p2 = 1003;
			return false;
		}
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _0024VYC(p1);
		if (playerTeamBattleFormationInfo == null)
		{
			p2 = 1044;
			return false;
		}
		if (playerTeamBattleFormationInfo.m_huanShouItem == null || playerTeamBattleFormationInfo.m_huanShouItem.m_huanShouInstanceInfo == null)
		{
			p2 = 13661;
			return false;
		}
		p2 = 0;
		return true;
	}
}
