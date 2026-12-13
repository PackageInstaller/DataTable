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
	private Action<List<PlayerAndTeam>> _0024sR;

	[CompilerGenerated]
	private Action _0024SR;

	[CompilerGenerated]
	private Action<BattleTeamPlayer> _0024tR;

	[CompilerGenerated]
	private Action<BattleActorBase, Grid2D> _0024TR;

	[CompilerGenerated]
	private Action<BattleActorBase, BattleActorBase, Grid2D, Grid2D> _0024uR;

	[CompilerGenerated]
	private Action<BattleActorBase, Grid2D> _0024UR;

	[CompilerGenerated]
	private Action<BattleActorBase> _0024vR;

	[CompilerGenerated]
	private Action<BattleActorFaBao> _0024VR;

	[CompilerGenerated]
	private Action<BattleActorFaBao> _0024wR;

	[CompilerGenerated]
	private Action<BattleTeamPlayer> _0024WR;

	[CompilerGenerated]
	private Action<BattleTeamPlayer> _0024xR;

	[CompilerGenerated]
	private Action<ControllerId> _0024XR;

	[CompilerGenerated]
	private Action<ControllerId> _0024yR;

	[CompilerGenerated]
	private Action<ControllerId, int> _0024YR;

	[CompilerGenerated]
	private Action _0024zR;

	[CompilerGenerated]
	private Action<ControllerId> _0024ZR;

	[CompilerGenerated]
	private Action _0024as;

	[CompilerGenerated]
	private Action<ControllerId, int, int, int> _0024As;

	[CompilerGenerated]
	private Action<ControllerId, int, int, int> _0024bs;

	[CompilerGenerated]
	private Action<ControllerId, int, int, int, int> _0024Bs;

	protected BattleCompMap m_compMap;

	protected IBattleCompActorContainer m_compActorContainer;

	protected IBattleCompController m_compController;

	protected IBattleCompRecord m_compRecord;

	protected bool m_isStarted;

	protected bool m_isAllSetupEnd;

	protected readonly List<BattleTeamPlayer> m_attackPlayerTeamList = new List<BattleTeamPlayer>();

	private readonly HashSet<ControllerId> _0024cs = new HashSet<ControllerId>();

	protected int m_attackPlayerTeamCount;

	protected readonly List<BattleTeamPlayer> m_defendPlayerTeamList = new List<BattleTeamPlayer>();

	protected int m_defendPlayerTeamCount;

	private readonly HashSet<ControllerId> _0024Cs = new HashSet<ControllerId>();

	protected List<BattleTeamPlayer> m_curWorkingTeamList = new List<BattleTeamPlayer>();

	protected List<ControllerId> m_confirmedControllerIds = new List<ControllerId>();

	protected uint m_curWorkingTeamStartTime;

	protected List<PlayerTeamBattleFormationInfo> m_playerInitFormations;

	private readonly Dictionary<string, List<int>> _0024ds = new Dictionary<string, List<int>>();

	private readonly Dictionary<string, List<int>> _0024Ds = new Dictionary<string, List<int>>();

	protected readonly Dictionary<ControllerId, string> m_controllerId2UserId = new Dictionary<ControllerId, string>();

	private readonly Dictionary<ControllerId, Dictionary<int, int>> _0024es = new Dictionary<ControllerId, Dictionary<int, int>>();

	private readonly Dictionary<string, ControllerId> _0024Es = new Dictionary<string, ControllerId>();

	protected readonly Dictionary<ControllerId, DateTime> m_controllerIdConfirmTimes = new Dictionary<ControllerId, DateTime>();

	protected uint m_confirmStartDuration;

	protected uint m_confirmTimeout;

	private Random _0024fs;

	public event Action<List<PlayerAndTeam>> EventOnFormationSetupStart
	{
		[CompilerGenerated]
		add
		{
			Action<List<PlayerAndTeam>> action = _0024sR;
			Action<List<PlayerAndTeam>> action2;
			do
			{
				action2 = action;
				Action<List<PlayerAndTeam>> value2 = (Action<List<PlayerAndTeam>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024sR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<List<PlayerAndTeam>> action = _0024sR;
			Action<List<PlayerAndTeam>> action2;
			do
			{
				action2 = action;
				Action<List<PlayerAndTeam>> value2 = (Action<List<PlayerAndTeam>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024sR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnFormationSetupEnd
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024SR;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024SR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024SR;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024SR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<BattleTeamPlayer> EventOnTeamFormationSetupStart
	{
		[CompilerGenerated]
		add
		{
			Action<BattleTeamPlayer> action = _0024tR;
			Action<BattleTeamPlayer> action2;
			do
			{
				action2 = action;
				Action<BattleTeamPlayer> value2 = (Action<BattleTeamPlayer>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024tR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleTeamPlayer> action = _0024tR;
			Action<BattleTeamPlayer> action2;
			do
			{
				action2 = action;
				Action<BattleTeamPlayer> value2 = (Action<BattleTeamPlayer>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024tR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<BattleActorBase, Grid2D> EventOnActorFormationSetup
	{
		[CompilerGenerated]
		add
		{
			Action<BattleActorBase, Grid2D> action = _0024TR;
			Action<BattleActorBase, Grid2D> action2;
			do
			{
				action2 = action;
				Action<BattleActorBase, Grid2D> value2 = (Action<BattleActorBase, Grid2D>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024TR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleActorBase, Grid2D> action = _0024TR;
			Action<BattleActorBase, Grid2D> action2;
			do
			{
				action2 = action;
				Action<BattleActorBase, Grid2D> value2 = (Action<BattleActorBase, Grid2D>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024TR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<BattleActorBase, BattleActorBase, Grid2D, Grid2D> EventOnActorFormationExchangePose
	{
		[CompilerGenerated]
		add
		{
			Action<BattleActorBase, BattleActorBase, Grid2D, Grid2D> action = _0024uR;
			Action<BattleActorBase, BattleActorBase, Grid2D, Grid2D> action2;
			do
			{
				action2 = action;
				Action<BattleActorBase, BattleActorBase, Grid2D, Grid2D> value2 = (Action<BattleActorBase, BattleActorBase, Grid2D, Grid2D>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024uR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleActorBase, BattleActorBase, Grid2D, Grid2D> action = _0024uR;
			Action<BattleActorBase, BattleActorBase, Grid2D, Grid2D> action2;
			do
			{
				action2 = action;
				Action<BattleActorBase, BattleActorBase, Grid2D, Grid2D> value2 = (Action<BattleActorBase, BattleActorBase, Grid2D, Grid2D>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024uR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<BattleActorBase, Grid2D> EventOnActorFormationMove
	{
		[CompilerGenerated]
		add
		{
			Action<BattleActorBase, Grid2D> action = _0024UR;
			Action<BattleActorBase, Grid2D> action2;
			do
			{
				action2 = action;
				Action<BattleActorBase, Grid2D> value2 = (Action<BattleActorBase, Grid2D>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024UR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleActorBase, Grid2D> action = _0024UR;
			Action<BattleActorBase, Grid2D> action2;
			do
			{
				action2 = action;
				Action<BattleActorBase, Grid2D> value2 = (Action<BattleActorBase, Grid2D>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024UR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<BattleActorBase> EventOnActorFormationRemove
	{
		[CompilerGenerated]
		add
		{
			Action<BattleActorBase> action = _0024vR;
			Action<BattleActorBase> action2;
			do
			{
				action2 = action;
				Action<BattleActorBase> value2 = (Action<BattleActorBase>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024vR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleActorBase> action = _0024vR;
			Action<BattleActorBase> action2;
			do
			{
				action2 = action;
				Action<BattleActorBase> value2 = (Action<BattleActorBase>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024vR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<BattleActorFaBao> EventOnFaBaoActorFormationSetup
	{
		[CompilerGenerated]
		add
		{
			Action<BattleActorFaBao> action = _0024VR;
			Action<BattleActorFaBao> action2;
			do
			{
				action2 = action;
				Action<BattleActorFaBao> value2 = (Action<BattleActorFaBao>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024VR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleActorFaBao> action = _0024VR;
			Action<BattleActorFaBao> action2;
			do
			{
				action2 = action;
				Action<BattleActorFaBao> value2 = (Action<BattleActorFaBao>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024VR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<BattleActorFaBao> EventOnFaBaoActorFormationRemove
	{
		[CompilerGenerated]
		add
		{
			Action<BattleActorFaBao> action = _0024wR;
			Action<BattleActorFaBao> action2;
			do
			{
				action2 = action;
				Action<BattleActorFaBao> value2 = (Action<BattleActorFaBao>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024wR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleActorFaBao> action = _0024wR;
			Action<BattleActorFaBao> action2;
			do
			{
				action2 = action;
				Action<BattleActorFaBao> value2 = (Action<BattleActorFaBao>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024wR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<BattleTeamPlayer> EventOnTeamFormationSetupEnd
	{
		[CompilerGenerated]
		add
		{
			Action<BattleTeamPlayer> action = _0024WR;
			Action<BattleTeamPlayer> action2;
			do
			{
				action2 = action;
				Action<BattleTeamPlayer> value2 = (Action<BattleTeamPlayer>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024WR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleTeamPlayer> action = _0024WR;
			Action<BattleTeamPlayer> action2;
			do
			{
				action2 = action;
				Action<BattleTeamPlayer> value2 = (Action<BattleTeamPlayer>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024WR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<BattleTeamPlayer> EventOnTeamCancelFormationSetup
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

	public event Action<ControllerId> EventOnTeamFormationConfirmTimeOut
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId> action = _0024XR;
			Action<ControllerId> action2;
			do
			{
				action2 = action;
				Action<ControllerId> value2 = (Action<ControllerId>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024XR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId> action = _0024XR;
			Action<ControllerId> action2;
			do
			{
				action2 = action;
				Action<ControllerId> value2 = (Action<ControllerId>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024XR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId> EventOnTeamFormationTimeOutGiveUp
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId> action = _0024yR;
			Action<ControllerId> action2;
			do
			{
				action2 = action;
				Action<ControllerId> value2 = (Action<ControllerId>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024yR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId> action = _0024yR;
			Action<ControllerId> action2;
			do
			{
				action2 = action;
				Action<ControllerId> value2 = (Action<ControllerId>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024yR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, int> EventOnSetPlayerActorInFormationFail
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, int> action = _0024YR;
			Action<ControllerId, int> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int> value2 = (Action<ControllerId, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024YR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, int> action = _0024YR;
			Action<ControllerId, int> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int> value2 = (Action<ControllerId, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024YR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnAllPlayerGetReady
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024zR;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024zR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024zR;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024zR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId> EventOnRaiseControllerGetReady
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId> action = _0024ZR;
			Action<ControllerId> action2;
			do
			{
				action2 = action;
				Action<ControllerId> value2 = (Action<ControllerId>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024ZR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId> action = _0024ZR;
			Action<ControllerId> action2;
			do
			{
				action2 = action;
				Action<ControllerId> value2 = (Action<ControllerId>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024ZR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnFormationSetupAllTeamStarted
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024as;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024as, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024as;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024as, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, int, int, int> EventOnReInforceActorFormationSetup
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, int, int, int> action = _0024As;
			Action<ControllerId, int, int, int> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, int, int> value2 = (Action<ControllerId, int, int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024As, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, int, int, int> action = _0024As;
			Action<ControllerId, int, int, int> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, int, int> value2 = (Action<ControllerId, int, int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024As, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, int, int, int> EventOnReInforceActorFormationRemove
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, int, int, int> action = _0024bs;
			Action<ControllerId, int, int, int> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, int, int> value2 = (Action<ControllerId, int, int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024bs, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, int, int, int> action = _0024bs;
			Action<ControllerId, int, int, int> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, int, int> value2 = (Action<ControllerId, int, int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024bs, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, int, int, int, int> EventOnReInforceActorFormationMove
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, int, int, int, int> action = _0024Bs;
			Action<ControllerId, int, int, int, int> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, int, int, int> value2 = (Action<ControllerId, int, int, int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Bs, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, int, int, int, int> action = _0024Bs;
			Action<ControllerId, int, int, int, int> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, int, int, int> value2 = (Action<ControllerId, int, int, int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Bs, value2, action2);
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

	public override bool _0024Fzc()
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		if (!BattleInitFormationInfosVerifier._0024JnA(m_playerInitFormations))
		{
			DebugUtility._0024Pdb("BattleCompFormationSetupBase::Init fail m_playerInitFormations = null");
			return false;
		}
		m_compMap = (BattleCompMap)m_owner._0024OyC();
		m_compActorContainer = m_owner._0024pyC();
		m_compController = m_owner._0024NyC();
		m_compRecord = m_owner._0024tyC();
		_0024fs = new Random(m_compBasicCtx._0024Lzc());
		return true;
	}

	public override bool _0024FqC()
	{
		if (!base._0024FqC())
		{
			return false;
		}
		_0024TmA(m_playerInitFormations);
		_0024XtC();
		return true;
	}

	protected bool _0024TmA(List<PlayerTeamBattleFormationInfo> _1)
	{
		if (_1 == null)
		{
			return true;
		}
		foreach (PlayerTeamBattleFormationInfo item in _1)
		{
			switch (ControllerIdHelper._0024Beb(item.m_controllerId))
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
			m_compController._0024Vzc(item2.m_controllerId, item2.IsRealPlayer);
			m_controllerId2UserId.set_Item(item2.m_controllerId, item2.m_playerCtxKey);
			_0024Es.set_Item(item2.m_playerCtxKey, item2.m_controllerId);
		}
		foreach (PlayerTeamBattleFormationInfo item3 in _1)
		{
			BattleTeamPlayer battleTeamPlayer = _0024eMA(item3);
			if (item3.m_battleCamp == BattleCamp.Attack)
			{
				m_attackPlayerTeamList.Add(battleTeamPlayer);
				_0024cs.Add(battleTeamPlayer._0024rHA());
			}
			else if (item3.m_battleCamp == BattleCamp.Defend)
			{
				m_defendPlayerTeamList.Add(battleTeamPlayer);
				_0024Cs.Add(battleTeamPlayer._0024rHA());
			}
			_0024JMA(battleTeamPlayer);
			_0024dMA(battleTeamPlayer._0024IIA());
		}
		return true;
	}

	public virtual void _0024pSC()
	{
		if (!m_isStarted)
		{
			m_isStarted = true;
		}
		if (_0024umA())
		{
			_0024ttC();
			_0024OSC();
			return;
		}
		_0024ttC();
		List<BattleTeamPlayer> list = _0024nSC();
		if (list != null)
		{
			_0024EMA(list);
		}
		_0024kMA();
	}

	private bool _0024umA()
	{
		return m_compBasicCtx._0024hzc().IsSkipInit;
	}

	public int _0024PSC(BattleTeamType _1)
	{
		int num = 0;
		foreach (BattleTeamPlayer attackPlayerTeam in m_attackPlayerTeamList)
		{
			foreach (BattleActorBase item in attackPlayerTeam._0024MHA())
			{
				if (item._0024kbC() == _1)
				{
					num++;
				}
			}
		}
		foreach (BattleTeamPlayer defendPlayerTeam in m_defendPlayerTeamList)
		{
			foreach (BattleActorBase item2 in defendPlayerTeam._0024MHA())
			{
				if (item2._0024kbC() == _1)
				{
					num++;
				}
			}
		}
		return num;
	}

	public List<int> _0024qSC(ControllerId _1)
	{
		string text = _0024zSC(_1);
		return _0024rtC(text);
	}

	public IList<int> _0024QSC(string _1)
	{
		if (_0024Ds.ContainsKey(_1))
		{
			return _0024Ds.get_Item(_1);
		}
		return EnumerableEmptyRefs.EmptyInts;
	}

	public int _0024rSC(string _1)
	{
		return _0024rtC(_1).Count;
	}

	public int _0024RSC(ControllerId _1)
	{
		if (m_controllerId2UserId.ContainsKey(_1))
		{
			return _0024rSC(m_controllerId2UserId.get_Item(_1));
		}
		return 0;
	}

	public FormationPlayerInfo _0024sSC(ControllerId _1)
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

	public Dictionary<string, List<int>> _0024SSC()
	{
		return _0024ds;
	}

	public bool _0024tSC(ControllerId _1, long _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	public virtual bool _0024TSC()
	{
		return true;
	}

	public List<ControllerId> _0024uSC()
	{
		return null;
	}

	public virtual int _0024USC(ControllerId _1)
	{
		return 0;
	}

	public bool _0024vSC(ControllerId _1, List<int> _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	public bool _0024VSC(ControllerId _1, List<int> _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	public void _0024wSC(ControllerId _1, int _1, List<int> _1, List<int> _1, List<CharInstanceInfo> _1)
	{
	}

	public void _0024WSC(ControllerId _1, int _1, List<int> _1, List<int> _1, List<CharInstanceInfo> _1)
	{
	}

	public virtual void _0024xSC(ControllerId _1, List<int> _1)
	{
	}

	public long _0024XSC()
	{
		return 0L;
	}

	public virtual DateTime _0024ySC()
	{
		return DateTime.MinValue;
	}

	public IEnumerable<ControllerId> _0024YSC(BattleCamp _1)
	{
		return _1 switch
		{
			BattleCamp.Attack => (IEnumerable<ControllerId>)_0024cs, 
			BattleCamp.Defend => _0024Cs, 
			_ => EnumerableEmptyRefs.EmptyControllerIds, 
		};
	}

	public string _0024zSC(ControllerId _1)
	{
		m_controllerId2UserId.TryGetValue(_1, out var value);
		return value;
	}

	public bool _0024ZSC(ControllerId _1, Dictionary<int, int> _1, out int _1)
	{
		if (_0024CtC())
		{
			_1 = 1046;
			return false;
		}
		m_compRecord._0024xwC(_1, _1);
		foreach (KeyValuePair<int, int> item in _1)
		{
			if (m_compActorContainer._0024LqC(item.Key) is BattleActorChar battleActorChar && item.Value != 0)
			{
				battleActorChar._0024PI(item.Value);
			}
		}
		_1 = 0;
		return true;
	}

	public List<int> _0024atC(ControllerId _1)
	{
		return m_compRecord._0024XwC(_1);
	}

	public void _0024AtC(string _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1)
	{
	}

	public virtual bool _0024btC(ControllerId _1, List<int> _1, long _1, out int _1)
	{
		_1 = 13851;
		return false;
	}

	protected virtual bool _0024BtC(ControllerId _1, int _1)
	{
		return true;
	}

	public CharInstanceInfo _0024ctC(BattleActorBase _1)
	{
		if (!(_1 is BattleActorPlayer battleActorPlayer))
		{
			return null;
		}
		ControllerId controllerId = battleActorPlayer._0024yfC();
		int num = battleActorPlayer._0024QeC();
		if (!_0024BtC(controllerId, num))
		{
			return null;
		}
		CharInstanceInfo charInstanceInfo = null;
		if (battleActorPlayer._0024Nj())
		{
			charInstanceInfo = _0024VtC(num);
		}
		if (charInstanceInfo == null)
		{
			charInstanceInfo = _0024ZmA(controllerId, num);
		}
		return charInstanceInfo;
	}

	public void _0024UmA()
	{
		foreach (KeyValuePair<string, List<int>> item in _0024ds)
		{
			item.Value.Clear();
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = m_compBasicCtx._0024hzc();
		foreach (BattleTeamPlayer item2 in _0024vmA())
		{
			string text = item2._0024IIA();
			foreach (BattleActorBase item3 in item2._0024MHA())
			{
				if (item3 is BattleActorPlayer battleActorPlayer && !configDataBattleSceneInfo._0024gnA(battleActorPlayer._0024EbC()))
				{
					_0024VmA(text, battleActorPlayer);
				}
			}
		}
	}

	private IEnumerable<BattleTeamPlayer> _0024vmA()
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

	private void _0024VmA(string _1, BattleActorPlayer _1)
	{
		if (!_0024ds.ContainsKey(_1))
		{
			_0024ds.Add(_1, new List<int>());
		}
		if (!_0024rtC(_1).Contains(_1._0024QeC()))
		{
			_0024ds.get_Item(_1).Add(_1._0024QeC());
			DebugUtility._0024Odb("m_userId2FormationCharIds -> AddFormationCharId formationCharIds:{0} playerCtxKey:{1}", _0024ds.get_Item(_1).Count, _1);
		}
	}

	private void _0024wmA(string _1, BattleActorPlayer _1)
	{
		if (_0024ds.ContainsKey(_1))
		{
			_0024ds.get_Item(_1).Remove(_1._0024QeC());
		}
	}

	public bool _0024CtC()
	{
		return m_isAllSetupEnd;
	}

	public bool _0024dtC()
	{
		if (m_isStarted && m_confirmedControllerIds.Count == m_curWorkingTeamList.Count)
		{
			return true;
		}
		return false;
	}

	public bool _0024DtC(ControllerId _1)
	{
		return m_confirmedControllerIds.Contains(_1);
	}

	public List<ConfActorPose> _0024etC()
	{
		return _0024WmA(BattleCamp.Attack);
	}

	public List<ConfActorPose> _0024EtC()
	{
		return _0024WmA(BattleCamp.Defend);
	}

	protected List<ConfActorPose> _0024WmA(BattleCamp _1)
	{
		return _1 switch
		{
			BattleCamp.Attack => (List<ConfActorPose>)m_compBasicCtx._0024hzc().AttackTeamFormationGrids, 
			BattleCamp.Defend => m_compBasicCtx._0024hzc().DefendTeamFormationGrids, 
			_ => null, 
		};
	}

	public List<ConfActorPose> _0024ftC(ControllerId _1)
	{
		BattleCamp battleCamp = ControllerIdHelper._0024Beb(_1);
		int num = _0024ymA(battleCamp);
		if (num == 1)
		{
			return _0024WmA(battleCamp);
		}
		List<ConfActorPose> list = _0024WmA(battleCamp);
		int num2 = list.Count / num;
		if (list.Count % num > 0)
		{
			num2++;
		}
		int num3 = _0024xmA(_1);
		int num4 = num3 * num2;
		int count = num2;
		if (num4 > 0 && num4 * num2 > list.Count)
		{
			count = list.Count - num3 * num2;
		}
		return list.GetRange(num4, count);
	}

	private int _0024xmA(ControllerId _1)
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

	private List<BattleTeamPlayer> _0024XmA(BattleCamp _1)
	{
		return _1 switch
		{
			BattleCamp.Attack => m_attackPlayerTeamList, 
			BattleCamp.Defend => m_defendPlayerTeamList, 
			_ => null, 
		};
	}

	private int _0024ymA(BattleCamp _1)
	{
		return _1 switch
		{
			BattleCamp.Attack => m_attackPlayerTeamCount, 
			BattleCamp.Defend => m_defendPlayerTeamCount, 
			_ => 0, 
		};
	}

	public bool _0024FtC()
	{
		if (m_curWorkingTeamList == null || m_curWorkingTeamList.Count == 0)
		{
			return true;
		}
		return _0024mSC(m_curWorkingTeamList.get_Item(0));
	}

	public abstract bool _0024mSC(BattleTeamPlayer _1);

	public abstract bool _0024MSC(BattleTeamPlayer _1);

	protected int _0024YmA(BattleTeamPlayer _1, bool _1 = false)
	{
		int num = 0;
		foreach (BattleActorBase item in _1._0024MHA(_1: true))
		{
			if (item._0024DbC() == BattleActorSourceType.Formation)
			{
				if (_1 && item._0024ebC() == BattleActorType.FaBao)
				{
					num++;
				}
				else if (!_1 && item._0024ebC() != BattleActorType.FaBao)
				{
					num++;
				}
			}
		}
		return num;
	}

	public virtual bool _0024gtC(ControllerId _1, CharInstanceInfo _1, Grid2D _1, out int _1)
	{
		if (!_0024GtC(_1, _1, _1, out _1))
		{
			return false;
		}
		PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem = _0024StC(_1).m_reforceItems.Find((PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem2) => reInforceItem2.m_charId == _1.m_charId);
		if (reInforceItem != null && _0024otC(_1, reInforceItem.m_charId, reInforceItem.m_skillId, out _1))
		{
			return false;
		}
		if (m_compActorContainer._0024RqC(_1) is BattleActorPlayer battleActorPlayer)
		{
			_0024cMA(battleActorPlayer);
		}
		BattleActorPlayer battleActorPlayer2 = _0024aMA(_1, _1, _1);
		battleActorPlayer2._0024oj(_1._0024pFb());
		_0024gMA(_1, battleActorPlayer2, _1);
		return true;
	}

	public virtual bool _0024GtC(ControllerId _1, CharInstanceInfo _1, Grid2D _1, out int _1)
	{
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			_1 = 0;
			return true;
		}
		if (!_0024qMA(_1))
		{
			_1 = 1003;
			return false;
		}
		if (_0024DtC(_1))
		{
			_1 = 1003;
			return false;
		}
		if (!_0024ytC(_1, _1, out _1))
		{
			return false;
		}
		BattleGrid battleGrid = m_compMap._0024fZc(_1);
		if (battleGrid == null)
		{
			_1 = 1014;
			return false;
		}
		if (!_0024HtC(_1, _1))
		{
			_1 = 1012;
			return false;
		}
		if (!_0024zmA(_1.m_charId, battleGrid, out _1))
		{
			return false;
		}
		BattleTeamPlayer battleTeamPlayer = _0024QMA(_1);
		if (!_0024ftC(_1).Exists((ConfActorPose confActorPose) => confActorPose.X == _1.m_x && confActorPose.Y == _1.m_y))
		{
			_1 = 1007;
			return false;
		}
		BattleActorChar battleActorChar = battleGrid._0024jH();
		if (battleActorChar == null && _0024mSC(battleTeamPlayer))
		{
			_1 = 1002;
			return false;
		}
		if (battleActorChar != null && battleActorChar._0024KbC() != battleTeamPlayer)
		{
			_1 = 1006;
			return false;
		}
		PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem = _0024StC(_1).m_reforceItems.Find((PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem2) => reInforceItem2.m_charId == _1.m_charId);
		if (reInforceItem != null && !_0024OtC(_1, reInforceItem.m_charId, reInforceItem.m_skillId, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	private bool _0024zmA(int _1, BattleGrid _1, out int _1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		if (configDataCharacterInfo == null)
		{
			_1 = 1012;
			return false;
		}
		if (!_1._0024FH(configDataCharacterInfo.MoveType))
		{
			_1 = 1013;
			return false;
		}
		if (!_0024htC(_1, _1, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	protected virtual bool _0024htC(int _1, BattleGrid _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	protected virtual bool _0024HtC(ControllerId _1, CharInstanceInfo _1)
	{
		return true;
	}

	protected CharInstanceInfo _0024ZmA(ControllerId _1, int _1)
	{
		return null;
	}

	private BattleActorPlayer _0024aMA(ControllerId _1, CharInstanceInfo _1, Grid2D _1)
	{
		BattleTeamPlayer battleTeamPlayer = _0024QMA(_1);
		int num = _0024bMA(battleTeamPlayer._0024kHA(), _1.m_charId);
		BattleActorPose? battleActorPose = _0024NMA(battleTeamPlayer._0024kHA(), _1);
		BattleActorPlayer battleActorPlayer = m_compActorContainer._0024yqC(BattleActorSourceType.Formation, battleTeamPlayer, _1, battleActorPose.Value, num, null, 0);
		if (battleActorPlayer == null)
		{
			throw new Exception("BattleCompActorContainer::CreatePlayerActor error");
		}
		_0024VmA(battleTeamPlayer._0024IIA(), battleActorPlayer);
		return battleActorPlayer;
	}

	protected BattleActorPlayer _0024AMA(BattleTeamPlayer _1, CharInstanceInfo _1, BattleActorPose _1)
	{
		int num = _0024bMA(_1._0024kHA(), _1.m_charId);
		BattleActorPlayer battleActorPlayer = m_compActorContainer._0024yqC(BattleActorSourceType.Formation, _1, _1, _1, num, null, 0);
		if (battleActorPlayer == null)
		{
			throw new Exception("BattleCompActorContainer::CreatePlayerActor error");
		}
		_0024VmA(_1._0024IIA(), battleActorPlayer);
		return battleActorPlayer;
	}

	private int _0024bMA(BattleTeamType _1, int _1)
	{
		return _0024sMA(_1, _1)?.ActorId ?? 0;
	}

	public virtual bool _0024itC(ControllerId _1, int _1, Grid2D _1, out int _1)
	{
		if (!_0024ItC(_1, _1, _1, out _1))
		{
			return false;
		}
		if (!(m_compActorContainer._0024LqC(_1) is BattleActorChar battleActorChar))
		{
			return false;
		}
		BattleActorChar battleActorChar2 = m_compMap._0024fZc(_1)._0024jH();
		if (battleActorChar2 != null)
		{
			Grid2D grid2D = battleActorChar._0024pbC();
			Grid2D grid2D2 = battleActorChar2._0024pbC();
			m_compActorContainer._0024CQC(battleActorChar, battleActorChar2);
			_0024GMA(battleActorChar, battleActorChar2, grid2D, grid2D2);
		}
		else
		{
			BattleTeamPlayer battleTeamPlayer = _0024QMA(_1);
			BattleActorPose? battleActorPose = _0024NMA(battleTeamPlayer._0024kHA(), _1);
			m_compActorContainer._0024cQC(battleActorChar, battleActorPose.Value);
			_0024hMA(battleActorChar, battleActorPose.Value.m_location);
		}
		return true;
	}

	public bool _0024ItC(ControllerId _1, int _1, Grid2D _1, out int _1)
	{
		_1 = 0;
		if (!_0024qMA(_1))
		{
			_1 = 1003;
			return false;
		}
		if (_0024DtC(_1))
		{
			_1 = 1003;
			return false;
		}
		BattleTeamPlayer battleTeamPlayer = _0024QMA(_1);
		if (!_0024NMA(battleTeamPlayer._0024kHA(), _1).HasValue)
		{
			_1 = 1007;
			return false;
		}
		BattleActorChar battleActorChar = battleTeamPlayer._0024kIA(_1);
		if (battleActorChar == null || !battleActorChar._0024NeC())
		{
			_1 = 1005;
			return false;
		}
		BattleGrid battleGrid = m_compMap._0024fZc(_1);
		if (!_0024BMA(battleActorChar, battleGrid, out _1))
		{
			return false;
		}
		BattleActorChar battleActorChar2 = battleGrid._0024jH();
		if (battleActorChar2 != null)
		{
			BattleGrid battleGrid2 = battleActorChar._0024WbC();
			if (!_0024BMA(battleActorChar2, battleGrid2, out _1))
			{
				return false;
			}
			if (battleActorChar2._0024KbC() != battleTeamPlayer)
			{
				_1 = 1006;
				return false;
			}
			if (!_0024YtC(battleActorChar2))
			{
				_1 = 1008;
				return false;
			}
		}
		return true;
	}

	public bool _0024jtC(BattleTeamBase _1, int _1, Grid2D _1, out int _1)
	{
		_1 = 0;
		if (!(_1 is BattleTeamPlayer battleTeamPlayer))
		{
			_1 = 1003;
			return false;
		}
		if (_0024DtC(_1._0024rHA()))
		{
			_1 = 1003;
			return false;
		}
		if (!_0024NMA(_1._0024kHA(), _1).HasValue)
		{
			_1 = 1007;
			return false;
		}
		BattleActorChar battleActorChar = battleTeamPlayer._0024kIA(_1);
		if (battleActorChar == null || !battleActorChar._0024NeC())
		{
			_1 = 1005;
			return false;
		}
		BattleGrid battleGrid = m_compMap._0024fZc(_1);
		if (!_0024BMA(battleActorChar, battleGrid, out _1))
		{
			return false;
		}
		BattleActorChar battleActorChar2 = battleGrid._0024jH();
		if (battleActorChar2 != null)
		{
			BattleGrid battleGrid2 = battleActorChar._0024WbC();
			if (!_0024BMA(battleActorChar2, battleGrid2, out _1))
			{
				return false;
			}
			if (battleActorChar2._0024KbC() != _1)
			{
				_1 = 1006;
				return false;
			}
			if (!_0024YtC(battleActorChar2))
			{
				_1 = 1008;
				return false;
			}
		}
		return true;
	}

	public virtual bool _0024JtC(BattleTeamBase _1, int _1, Grid2D _1, out int _1)
	{
		if (!_0024jtC(_1, _1, _1, out _1))
		{
			return false;
		}
		if (!(m_compActorContainer._0024LqC(_1) is BattleActorChar battleActorChar))
		{
			return false;
		}
		BattleActorChar battleActorChar2 = m_compMap._0024fZc(_1)._0024jH();
		if (battleActorChar2 != null)
		{
			Grid2D grid2D = battleActorChar._0024pbC();
			Grid2D grid2D2 = battleActorChar2._0024pbC();
			m_compActorContainer._0024CQC(battleActorChar, battleActorChar2);
			_0024GMA(battleActorChar, battleActorChar2, grid2D, grid2D2);
		}
		else
		{
			BattleActorPose? battleActorPose = _0024NMA(_1._0024kHA(), _1);
			m_compActorContainer._0024cQC(battleActorChar, battleActorPose.Value);
			_0024hMA(battleActorChar, battleActorPose.Value.m_location);
		}
		return true;
	}

	private bool _0024BMA(BattleActorChar _1, BattleGrid _1, out int _1)
	{
		if (!_1._0024FH(_1._0024jI()))
		{
			_1 = 1013;
			return false;
		}
		if (!_0024htC(_1._0024QeC(), _1, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	public virtual bool _0024ktC(ControllerId _1, int _1, out int _1)
	{
		_1 = 0;
		if (!_0024KtC(_1, _1, out _1))
		{
			return false;
		}
		BattleActorPlayer battleActorPlayer = m_compActorContainer._0024LqC(_1) as BattleActorPlayer;
		_0024cMA(battleActorPlayer);
		return true;
	}

	public virtual bool _0024KtC(ControllerId _1, int _1, out int _1)
	{
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			_1 = 0;
			return true;
		}
		if (!_0024qMA(_1))
		{
			_1 = 1003;
			return false;
		}
		if (_0024DtC(_1))
		{
			_1 = 1003;
			return false;
		}
		BattleActorChar battleActorChar = _0024QMA(_1)._0024kIA(_1);
		if (battleActorChar == null || !battleActorChar._0024NeC())
		{
			_1 = 1005;
			return false;
		}
		if (!_0024ztC(battleActorChar))
		{
			_1 = 1020;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected void _0024cMA(BattleActorChar _1)
	{
		if (_1 == null)
		{
			return;
		}
		m_compActorContainer._0024bQC(_1);
		m_compActorContainer._0024fQC(_1._0024EbC());
		if (_1._0024KbC() is BattleTeamPlayer battleTeamPlayer)
		{
			if (_1._0024NeC())
			{
				_0024wmA(battleTeamPlayer._0024IIA(), _1 as BattleActorPlayer);
			}
			_0024HMA(_1);
		}
	}

	public bool _0024ltC(ControllerId _1, FaBaoInstanceInfo _1, int _1, out int _1)
	{
		if (!_0024LtC(_1, _1, _1, out _1))
		{
			return false;
		}
		BattleTeamPlayer battleTeamPlayer = _0024QMA(_1);
		BattleActorFaBao battleActorFaBao = m_compActorContainer._0024ZqC(BattleActorSourceType.Formation, battleTeamPlayer, _1, _1);
		DebugUtility._0024Odb("SetFaBaoActorInFormation fabao id:{0}, actor id:{1}, slotId:{2}", _1.FaBaoId, battleActorFaBao._0024EbC(), _1);
		_0024iMA(battleActorFaBao);
		return true;
	}

	public bool _0024LtC(ControllerId _1, FaBaoInstanceInfo _1, int _1, out int _1)
	{
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			_1 = 0;
			return true;
		}
		if (!_0024qMA(_1))
		{
			_1 = 1003;
			return false;
		}
		if (_0024DtC(_1))
		{
			_1 = 1003;
			return false;
		}
		if (!_0024rMA(_1, _1.FaBaoId, _1, out _1))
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

	public bool _0024mtC(ControllerId _1, int _1, out int _1)
	{
		if (!_0024MtC(_1, _1, out _1))
		{
			return false;
		}
		BattleTeamPlayer battleTeamPlayer = _0024QMA(_1);
		int num = battleTeamPlayer._0024tiA(_1);
		battleTeamPlayer._0024SiA(0, num);
		BattleActorFaBao battleActorFaBao = battleTeamPlayer._0024KIA(_1);
		_0024cMA(battleActorFaBao);
		_0024IMA(battleActorFaBao);
		return true;
	}

	public bool _0024MtC(ControllerId _1, int _1, out int _1)
	{
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			_1 = 0;
			return true;
		}
		if (!_0024qMA(_1))
		{
			_1 = 1003;
			return false;
		}
		if (_0024DtC(_1))
		{
			_1 = 1003;
			return false;
		}
		BattleTeamPlayer battleTeamPlayer = _0024QMA(_1);
		BattleActorFaBao battleActorFaBao = battleTeamPlayer._0024KIA(_1);
		if (battleActorFaBao == null)
		{
			_1 = 1005;
			return false;
		}
		if (battleTeamPlayer._0024tiA(_1) == 0)
		{
			_1 = 1005;
			return false;
		}
		if (!battleActorFaBao._0024OeC())
		{
			_1 = 1090;
			return false;
		}
		if (!_0024ztC(battleActorFaBao))
		{
			_1 = 1020;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024ntC(ControllerId _1, int _1, int _1, int _1, int _1, out int _1)
	{
		if (!_0024NtC(_1, _1, _1, _1, _1, out _1))
		{
			return false;
		}
		BattleActorChar battleActorChar = (m_compActorContainer._0024kqC(_1) as BattleTeamPlayer)._0024JIA(_1);
		if (battleActorChar != null && !_0024ktC(_1, battleActorChar._0024EbC(), out _1))
		{
			return false;
		}
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _0024StC(_1);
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
		if (_0024As != null)
		{
			_0024As(_1, _1, _1, playerTeamBattleFormationInfo.m_reforceItems.Count - 1);
		}
		_1 = 0;
		return true;
	}

	public bool _0024NtC(ControllerId _1, int _1, int _1, int _1, int _1, out int _1)
	{
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			_1 = 0;
			return true;
		}
		BattleBase battleBase = m_owner as BattleBase;
		if (!battleBase._0024byA())
		{
			_1 = 1119;
			return false;
		}
		if (battleBase._0024VXA())
		{
			_1 = 1130;
			return false;
		}
		if (!_0024qMA(_1))
		{
			_1 = 1003;
			return false;
		}
		if (_0024DtC(_1))
		{
			_1 = 1003;
			return false;
		}
		if (!_0024CMA(_1, _1, _1, _1, _1, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	protected bool _0024CMA(ControllerId _1, int _1, int _1, int _1, int _1, out int _1)
	{
		if (!(m_compActorContainer._0024kqC(_1) is BattleTeamPlayer battleTeamPlayer))
		{
			_1 = 1004;
			return false;
		}
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _0024StC(_1);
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
		BattleActorChar battleActorChar = battleTeamPlayer._0024JIA(_1);
		if (battleActorChar != null && !_0024KtC(_1, battleActorChar._0024EbC(), out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024otC(ControllerId _1, int _1, int _1, out int _1)
	{
		if (!_0024OtC(_1, _1, _1, out _1))
		{
			return false;
		}
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _0024StC(_1);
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
		if (_0024bs != null)
		{
			_0024bs(_1, _1, _1, num);
		}
		_1 = 0;
		return true;
	}

	public bool _0024OtC(ControllerId _1, int _1, int _1, out int _1)
	{
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			_1 = 0;
			return true;
		}
		if ((m_owner as BattleBase)._0024VXA())
		{
			_1 = 1130;
			return false;
		}
		if (!_0024qMA(_1))
		{
			_1 = 1003;
			return false;
		}
		if (_0024DtC(_1))
		{
			_1 = 1003;
			return false;
		}
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _0024StC(_1);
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

	public List<PlayerTeamBattleFormationInfo.ReInforceItem> _0024rPC(ControllerId _1)
	{
		List<PlayerTeamBattleFormationInfo.ReInforceItem> list = new List<PlayerTeamBattleFormationInfo.ReInforceItem>();
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _0024StC(_1);
		if (playerTeamBattleFormationInfo != null)
		{
			list.AddRange(playerTeamBattleFormationInfo.m_reforceItems);
		}
		return list;
	}

	public bool _0024ptC(ControllerId _1, int _1, int _1, out int _1)
	{
		if (!_0024PtC(_1, _1, _1, out _1))
		{
			return false;
		}
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _0024StC(_1);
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
		if (_0024Bs != null)
		{
			_0024Bs(_1, reInforceItem.m_charId, reInforceItem.m_skillId, reInforceItem2.m_charId, reInforceItem2.m_skillId);
		}
		return true;
	}

	public bool _0024PtC(ControllerId _1, int _1, int _1, out int _1)
	{
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			_1 = 0;
			return true;
		}
		if (!_0024qMA(_1))
		{
			_1 = 1003;
			return false;
		}
		if (_0024DtC(_1))
		{
			_1 = 1003;
			return false;
		}
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _0024StC(_1);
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

	public virtual bool _0024qtC(ControllerId _1, out int _1)
	{
		if (!_0024QtC(_1, out _1))
		{
			return false;
		}
		BattleTeamPlayer battleTeamPlayer = _0024QMA(_1);
		if (!_0024stC(battleTeamPlayer))
		{
			_1 = 1046;
			return false;
		}
		_1 = 0;
		return true;
	}

	public virtual bool _0024lSC(ControllerId _1, out int _1)
	{
		_1 = 1070;
		return false;
	}

	public virtual bool _0024LSC(ControllerId _1, out int _1)
	{
		_1 = 1070;
		return false;
	}

	public virtual bool _0024QtC(ControllerId _1, out int _1)
	{
		if (!_0024qMA(_1))
		{
			_1 = 1001;
			return false;
		}
		BattleTeamPlayer battleTeamPlayer = _0024QMA(_1);
		if (!_0024NSC(battleTeamPlayer))
		{
			_1 = 1028;
			return false;
		}
		_1 = 0;
		return true;
	}

	public List<int> _0024rtC(string _1)
	{
		if (!string.IsNullOrEmpty(_1) && _0024ds.ContainsKey(_1))
		{
			return _0024ds.get_Item(_1);
		}
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public void _0024dMA(string _1)
	{
		ControllerId controllerId = _0024DMA(_1);
		List<ConfActorPose> list = _0024ftC(controllerId);
		BattleCamp battleCamp = ControllerIdHelper._0024Beb(controllerId);
		List<ConfActorPose> list2 = _0024WmA(battleCamp);
		List<int> list3 = new List<int>(list2.Capacity);
		List<int> list4 = new List<int>();
		foreach (ConfActorPose item2 in list2)
		{
			if (list.Contains(item2))
			{
				BattleActorChar battleActorChar = m_compActorContainer._0024RqC(new Grid2D(item2.X, item2.Y));
				if (battleActorChar != null && !m_compBasicCtx._0024hzc()._0024gnA(battleActorChar._0024EbC()))
				{
					int item = battleActorChar._0024QeC();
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
		_0024Ds.set_Item(_1, list3);
		foreach (BattleActorBase item3 in m_compActorContainer._0024IqC(controllerId)._0024MHA())
		{
			if (item3 is BattleActorPlayer battleActorPlayer && !m_compBasicCtx._0024hzc()._0024gnA(item3._0024EbC()))
			{
				if (!list3.Contains(battleActorPlayer._0024QeC()))
				{
					list3.Add(battleActorPlayer._0024QeC());
				}
				if (!list4.Contains(battleActorPlayer._0024QeC()))
				{
					list4.Add(battleActorPlayer._0024QeC());
				}
			}
		}
		_0024ds.set_Item(_1, list4);
		DebugUtility._0024Odb("m_userId2FormationCharIds -> SaveFormationCharIdsByPlayerCtxKey formationCharIds:{0} playerCtxKey:{1}", list4.Count, _1);
	}

	public ControllerId _0024DMA(string _1)
	{
		if (_0024Es.ContainsKey(_1))
		{
			return _0024Es.get_Item(_1);
		}
		return ControllerId.ControllerId_None;
	}

	public override void _0024Gzc(uint _1)
	{
		if (!m_isStarted || m_compBasicCtx._0024izc())
		{
			return;
		}
		m_confirmStartDuration += _1;
		if (!_0024CtC() && m_curWorkingTeamList != null)
		{
			_0024mMA(_1);
			if (m_confirmedControllerIds.Count == m_curWorkingTeamList.Count)
			{
				_0024OSC();
			}
			else if (_0024TtC())
			{
				_0024utC();
			}
		}
	}

	protected BattleTeamPlayer _0024eMA(PlayerTeamBattleFormationInfo _1)
	{
		ControllerId controllerId = _1.m_controllerId;
		BattleTeamType battleTeamType = ControllerIdHelper._0024Aeb(controllerId);
		BattleTeamPlayer battleTeamPlayer = (BattleTeamPlayer)m_compActorContainer._0024IqC(controllerId);
		if (battleTeamPlayer == null)
		{
			battleTeamPlayer = m_compActorContainer._0024XqC(battleTeamType, controllerId);
		}
		m_compActorContainer._0024VqC(battleTeamPlayer, _1.m_playerCtxKey);
		if (!_0024RtC(_1, battleTeamPlayer))
		{
			return null;
		}
		return battleTeamPlayer;
	}

	protected virtual bool _0024RtC(PlayerTeamBattleFormationInfo _1, BattleTeamPlayer _1)
	{
		if (_1.m_members != null && _1.m_members.Count != 0)
		{
			foreach (PlayerTeamBattleFormationInfo.Item member in _1.m_members)
			{
				if (_0024mSC(_1))
				{
					break;
				}
				BattleActorPose? battleActorPose = _0024nMA(_1._0024kHA(), member.m_charIntanceInfo.m_charId);
				if (!battleActorPose.HasValue)
				{
					battleActorPose = ((!member.m_location.HasValue) ? _0024OMA(_1._0024rHA()) : _0024NMA(_1._0024kHA(), member.m_location.Value));
				}
				if (!battleActorPose.HasValue || m_compActorContainer._0024RqC(battleActorPose.Value.m_location) != null)
				{
					continue;
				}
				ConfigDataBattleSceneInfo configDataBattleSceneInfo = m_compBasicCtx._0024hzc();
				int num = configDataBattleSceneInfo._0024GnA(_1._0024kHA(), member.m_charIntanceInfo.m_charId);
				if (num == 0)
				{
					num = member.m_actorId;
					m_compActorContainer._0024EQC(num);
				}
				if (!configDataBattleSceneInfo._0024gnA(num))
				{
					BattleActorPlayer battleActorPlayer = m_compActorContainer._0024yqC(BattleActorSourceType.Formation, _1, member.m_charIntanceInfo, battleActorPose.Value, num, member.m_actionValue, member.m_aiTacticId);
					if (battleActorPlayer != null)
					{
						_0024VmA(_1.m_playerCtxKey, battleActorPlayer);
					}
					else
					{
						DebugUtility._0024Pdb("InitSinglePlayerTeamInitFormation::BattleCompFormationSetupBase CreatePlayerActor fail");
					}
				}
			}
		}
		if (_1.m_fabaoItems != null && _1.m_fabaoItems.Count != 0)
		{
			foreach (PlayerTeamBattleFormationInfo.FaBaoItem fabaoItem in _1.m_fabaoItems)
			{
				if (_0024MSC(_1))
				{
					break;
				}
				int actorId = fabaoItem.m_actorId;
				m_compActorContainer._0024EQC(actorId);
				if (m_compActorContainer._0024ZqC(BattleActorSourceType.Formation, _1, fabaoItem.m_faBaoInstanceInfo, fabaoItem.m_slotId, actorId) == null)
				{
					DebugUtility._0024Pdb("InitSinglePlayerTeamInitFormation::BattleCompFormationSetupBase CreateFaBaoActor fail");
				}
			}
		}
		_1._0024RHA(_1.m_controllerId);
		return true;
	}

	protected abstract List<BattleTeamPlayer> _0024nSC();

	protected void _0024EMA(List<BattleTeamPlayer> _1)
	{
		m_curWorkingTeamStartTime = m_compBasicCtx._0024Hzc();
		m_curWorkingTeamList.Clear();
		foreach (BattleTeamPlayer item in _1)
		{
			_0024oSC(item);
		}
	}

	protected virtual void _0024oSC(BattleTeamPlayer _1)
	{
		_0024fMA(_1);
	}

	protected void _0024fMA(BattleTeamPlayer _1)
	{
		m_curWorkingTeamList.Add(_1);
		if (_0024tR != null)
		{
			_0024tR(_1);
		}
		DebugUtility._0024Odb("OnTeamFormationSetupStart, team controller:{0}", _1._0024rHA());
	}

	protected void _0024FMA(ControllerId _1, int _1)
	{
		if (_0024YR != null)
		{
			_0024YR(_1, _1);
		}
	}

	protected void _0024gMA(ControllerId _1, BattleActorBase _1, Grid2D _1)
	{
		if (_0024TR != null)
		{
			_0024TR(_1, _1);
		}
	}

	public void _0024GMA(BattleActorBase _1, BattleActorBase _1, Grid2D _1, Grid2D _1)
	{
		if (_0024uR != null)
		{
			_0024uR(_1, _1, _1, _1);
		}
	}

	protected void _0024hMA(BattleActorBase _1, Grid2D _1)
	{
		if (_0024UR != null)
		{
			_0024UR(_1, _1);
		}
	}

	protected void _0024HMA(BattleActorBase _1)
	{
		if (_0024vR != null)
		{
			_0024vR(_1);
		}
	}

	protected void _0024iMA(BattleActorFaBao _1)
	{
		if (_0024VR != null)
		{
			_0024VR(_1);
		}
	}

	protected void _0024IMA(BattleActorFaBao _1)
	{
		if (_0024wR != null)
		{
			_0024wR(_1);
		}
	}

	protected void _0024jMA(BattleTeamPlayer _1)
	{
		if (_0024xR != null)
		{
			_0024xR(_1);
		}
	}

	protected virtual bool _0024stC(BattleTeamPlayer _1)
	{
		if (m_confirmedControllerIds.Contains(_1._0024rHA()))
		{
			return false;
		}
		m_confirmedControllerIds.Add(_1._0024rHA());
		_1._0024mIA();
		_0024JMA(_1);
		_0024dMA(_1._0024IIA());
		if (_0024WR != null)
		{
			_0024WR(_1);
		}
		m_controllerIdConfirmTimes.set_Item(_1._0024rHA(), DateTime.Now);
		return true;
	}

	protected void _0024JMA(BattleTeamPlayer _1)
	{
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _0024StC(_1._0024rHA());
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo2 = new PlayerTeamBattleFormationInfo();
		playerTeamBattleFormationInfo2.m_playerCtxKey = _1._0024IIA();
		playerTeamBattleFormationInfo2.m_playerInfo = playerTeamBattleFormationInfo.m_playerInfo;
		playerTeamBattleFormationInfo2.IsRealPlayer = playerTeamBattleFormationInfo.IsRealPlayer;
		foreach (BattleActorBase item3 in _1._0024MHA(_1: true))
		{
			if (!(item3 is BattleActorChar battleActorChar) || battleActorChar._0024DbC() != BattleActorSourceType.Formation)
			{
				continue;
			}
			if (battleActorChar._0024OeC())
			{
				if (battleActorChar is BattleActorFaBao battleActorFaBao)
				{
					int slotId = _1._0024tiA(battleActorFaBao._0024Hj());
					PlayerTeamBattleFormationInfo.FaBaoItem item = new PlayerTeamBattleFormationInfo.FaBaoItem
					{
						m_actorId = battleActorChar._0024EbC(),
						m_faBaoInstanceInfo = battleActorFaBao._0024hj(),
						m_slotId = slotId
					};
					playerTeamBattleFormationInfo2.m_fabaoItems.Add(item);
				}
			}
			else
			{
				PlayerTeamBattleFormationInfo.Item item2 = new PlayerTeamBattleFormationInfo.Item();
				item2.m_actorId = battleActorChar._0024EbC();
				item2.m_charIntanceInfo = battleActorChar._0024mI();
				item2.m_location = battleActorChar._0024pbC();
				item2.m_actionValue = battleActorChar._0024pI();
				item2.m_aiTacticId = battleActorChar._0024lDC();
				playerTeamBattleFormationInfo2.m_members.Add(item2);
			}
		}
		playerTeamBattleFormationInfo2.m_controllerId = _1._0024rHA();
		if (_1._0024kHA()._0024GyA())
		{
			playerTeamBattleFormationInfo2.m_battleCamp = BattleCamp.Attack;
		}
		else if (_1._0024kHA()._0024hyA())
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
		m_compRecord._0024WwC(playerTeamBattleFormationInfo2);
	}

	public PlayerTeamBattleFormationInfo _0024StC(ControllerId _1)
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

	protected virtual void _0024ttC()
	{
		if (_0024sR != null)
		{
			_0024sR(_0024PMA());
		}
	}

	protected void _0024kMA()
	{
		if (_0024as != null)
		{
			_0024as();
		}
	}

	protected virtual void _0024OSC()
	{
		m_isAllSetupEnd = true;
		foreach (KeyValuePair<string, ControllerId> item in _0024Es)
		{
			_0024dMA(item.Key);
		}
		if (_0024SR != null)
		{
			_0024SR();
		}
	}

	protected virtual bool _0024TtC()
	{
		if (m_confirmTimeout == 0)
		{
			return false;
		}
		return m_confirmStartDuration > m_confirmTimeout;
	}

	protected virtual void _0024utC()
	{
		foreach (BattleTeamPlayer curWorkingTeam in m_curWorkingTeamList)
		{
			if (!_0024DtC(curWorkingTeam._0024rHA()))
			{
				_0024KMA(curWorkingTeam._0024rHA());
			}
		}
	}

	protected void _0024KMA(ControllerId _1)
	{
		if (_0024XR != null)
		{
			_0024XR(_1);
		}
	}

	protected void _0024lMA(ControllerId _1)
	{
		if (_0024yR != null)
		{
			_0024yR(_1);
		}
	}

	protected void _0024LMA()
	{
		if (_0024zR != null)
		{
			_0024zR();
		}
	}

	protected void _0024mMA(uint _1)
	{
		foreach (BattleTeamPlayer curWorkingTeam in m_curWorkingTeamList)
		{
			if (curWorkingTeam._0024QIA(_1) && !_0024DtC(curWorkingTeam._0024rHA()))
			{
				_0024KMA(curWorkingTeam._0024rHA());
			}
		}
	}

	protected void _0024MMA(ControllerId _1)
	{
		if (_0024ZR != null)
		{
			_0024ZR(_1);
		}
	}

	public int _0024qPC(ControllerId _1)
	{
		if (m_playerInitFormations == null)
		{
			return 0;
		}
		return _0024StC(_1)?.m_fabaoCarryId ?? 0;
	}

	public int _0024QPC(ControllerId _1, FaBaoCustomizeType _1)
	{
		if (m_playerInitFormations == null)
		{
			return 0;
		}
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _0024StC(_1);
		if (playerTeamBattleFormationInfo != null)
		{
			int value = 0;
			playerTeamBattleFormationInfo.m_fabaoCustomized.TryGetValue((int)_1, out value);
			return value;
		}
		return 0;
	}

	public virtual void _0024UtC(List<CharInstanceInfo> _1, int _1)
	{
	}

	public virtual List<CharInstanceInfo> _0024vtC()
	{
		return EnumerableEmptyRefs.EmptyCharInstanceInfoList;
	}

	public virtual CharInstanceInfo _0024VtC(int _1)
	{
		return null;
	}

	public virtual int _0024wtC()
	{
		return 0;
	}

	public virtual int _0024WtC()
	{
		return m_compBasicCtx._0024hzc().AttackTeamFormationMax;
	}

	public virtual int _0024xtC()
	{
		return m_compBasicCtx._0024hzc().DefendTeamFormationMax;
	}

	protected virtual void _0024XtC()
	{
	}

	protected BattleActorPose? _0024nMA(BattleTeamType _1, int _1)
	{
		BattleSceneActorSetupInfo battleSceneActorSetupInfo = m_owner._0024nyC()._0024hzc().CharActorSetups.Find((BattleSceneActorSetupInfo battleSceneActorSetupInfo2) => battleSceneActorSetupInfo2.TeamType == (int)_1 && battleSceneActorSetupInfo2.CharacterId == _1);
		if (battleSceneActorSetupInfo != null)
		{
			return new BattleActorPose
			{
				m_location = new Grid2D(battleSceneActorSetupInfo.X, battleSceneActorSetupInfo.Y)
			};
		}
		return null;
	}

	protected BattleActorPose? _0024NMA(BattleTeamType _1, Grid2D _1)
	{
		List<ConfActorPose> list = null;
		if (_0024SMA(_1))
		{
			list = m_owner._0024nyC()._0024hzc().AttackTeamFormationGrids;
		}
		else if (_0024tMA(_1))
		{
			list = m_owner._0024nyC()._0024hzc().DefendTeamFormationGrids;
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

	protected BattleActorPose? _0024oMA(BattleTeamType _1)
	{
		foreach (BattleActorPose item in _0024pMA(_1))
		{
			if (m_compMap._0024zh(item.m_location))
			{
				return item;
			}
		}
		return null;
	}

	protected BattleActorPose? _0024OMA(ControllerId _1)
	{
		foreach (ConfActorPose item in _0024ftC(_1))
		{
			if (m_compMap._0024zh(new Grid2D(item.X, item.Y)))
			{
				return new BattleActorPose
				{
					m_location = new Grid2D(item.X, item.Y)
				};
			}
		}
		return null;
	}

	protected List<BattleActorPose> _0024pMA(BattleTeamType _1)
	{
		List<BattleActorPose> list = new List<BattleActorPose>();
		foreach (BattleSceneActorSetupInfo setup in m_compBasicCtx._0024hzc().CharActorSetups.FindAll((BattleSceneActorSetupInfo battleSceneActorSetupInfo) => battleSceneActorSetupInfo.TeamType == (int)_1))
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
		List<ConfActorPose> list2 = ((!_0024SMA(_1)) ? m_compBasicCtx._0024hzc().DefendTeamFormationGrids : m_compBasicCtx._0024hzc().AttackTeamFormationGrids);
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

	protected List<PlayerAndTeam> _0024PMA()
	{
		List<PlayerAndTeam> list = new List<PlayerAndTeam>();
		foreach (BattleTeamPlayer attackPlayerTeam in m_attackPlayerTeamList)
		{
			list.Add(new PlayerAndTeam
			{
				m_playerCtxKey = attackPlayerTeam._0024IIA(),
				m_teamType = attackPlayerTeam._0024kHA(),
				m_teamId = attackPlayerTeam._0024JHA()
			});
		}
		foreach (BattleTeamPlayer defendPlayerTeam in m_defendPlayerTeamList)
		{
			list.Add(new PlayerAndTeam
			{
				m_playerCtxKey = defendPlayerTeam._0024IIA(),
				m_teamType = defendPlayerTeam._0024kHA(),
				m_teamId = defendPlayerTeam._0024JHA()
			});
		}
		return list;
	}

	protected bool _0024qMA(ControllerId _1)
	{
		return _0024QMA(_1) != null;
	}

	protected BattleTeamPlayer _0024QMA(ControllerId _1)
	{
		if (m_curWorkingTeamList == null || m_curWorkingTeamList.Count == 0)
		{
			return null;
		}
		foreach (BattleTeamPlayer curWorkingTeam in m_curWorkingTeamList)
		{
			if (curWorkingTeam._0024rHA() == _1)
			{
				return curWorkingTeam;
			}
		}
		return null;
	}

	public virtual bool _0024ytC(ControllerId _1, CharInstanceInfo _1, out int _1)
	{
		_1 = 0;
		if (!(m_compActorContainer._0024kqC(_1) is BattleTeamPlayer battleTeamPlayer))
		{
			_1 = 1004;
			return false;
		}
		if (battleTeamPlayer._0024JIA(_1.m_charId) != null)
		{
			_1 = 1011;
			return false;
		}
		return true;
	}

	private bool _0024rMA(ControllerId _1, int _1, int _1, out int _1)
	{
		_1 = 0;
		if (!(m_compActorContainer._0024kqC(_1) is BattleTeamPlayer battleTeamPlayer))
		{
			_1 = 1004;
			return false;
		}
		if (battleTeamPlayer._0024KIA(_1) != null)
		{
			_1 = 1092;
			return false;
		}
		if (battleTeamPlayer._0024tiA(_1) > 0)
		{
			_1 = 1092;
			return false;
		}
		int num = battleTeamPlayer._0024TiA(_1);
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

	public bool _0024YtC(IBattleActorChar _1)
	{
		return m_owner._0024nyC()._0024hzc().CharActorSetups.Find((BattleSceneActorSetupInfo battleSceneActorSetupInfo) => battleSceneActorSetupInfo.CharacterId == _1._0024QeC() && battleSceneActorSetupInfo.ActorId == _1._0024EbC())?.CanChangePose ?? true;
	}

	public bool _0024ztC(IBattleActorChar _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext && !projectUPlayerContext.GamePlayer._0024Opd(_1._0024QeC()))
		{
			return false;
		}
		return m_owner._0024nyC()._0024hzc().CharActorSetups.Find((BattleSceneActorSetupInfo battleSceneActorSetupInfo) => battleSceneActorSetupInfo.CharacterId == _1._0024QeC() && battleSceneActorSetupInfo.ActorId == _1._0024EbC())?.CanRemove ?? true;
	}

	protected BattleSceneActorSetupInfo _0024RMA(int _1)
	{
		return m_owner._0024nyC()._0024hzc().CharActorSetups.Find((BattleSceneActorSetupInfo battleSceneActorSetupInfo) => battleSceneActorSetupInfo.ActorId == _1);
	}

	protected BattleSceneActorSetupInfo _0024sMA(BattleTeamType _1, int _1)
	{
		return m_owner._0024nyC()._0024hzc().CharActorSetups.Find((BattleSceneActorSetupInfo battleSceneActorSetupInfo) => battleSceneActorSetupInfo.TeamType == (int)_1 && battleSceneActorSetupInfo.CharacterId == _1);
	}

	protected abstract bool _0024NSC(BattleTeamPlayer _1);

	protected bool _0024SMA(BattleTeamType _1)
	{
		if (_1 != BattleTeamType.TeamA)
		{
			return _1 == BattleTeamType.TeamANpc;
		}
		return true;
	}

	protected bool _0024tMA(BattleTeamType _1)
	{
		if (_1 != BattleTeamType.TeamB && _1 != BattleTeamType.TeamBNpc && _1 != BattleTeamType.TeamC)
		{
			return _1 == BattleTeamType.TeamCNpc;
		}
		return true;
	}

	protected bool _0024TMA(ControllerId _1)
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

	public bool _0024ZtC(ControllerId _1, int _1)
	{
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _0024StC(_1);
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

	public SBSectHuanShouBattleInstanceInfo _0024aTC(ControllerId _1)
	{
		return _0024ATC(_1)?.m_huanShouInstanceInfo;
	}

	public PlayerTeamBattleFormationInfo.HuanShouItem _0024ATC(ControllerId _1)
	{
		return _0024StC(_1)?.m_huanShouItem;
	}

	public bool _0024bTC(ControllerId _1, PlayerTeamBattleFormationInfo.HuanShouItem _1, out int _1)
	{
		if (!_0024BTC(_1, _1, out _1))
		{
			return false;
		}
		_0024StC(_1).m_huanShouItem = _1;
		m_compRecord._0024zwC(_1, _1);
		return true;
	}

	public bool _0024BTC(ControllerId _1, PlayerTeamBattleFormationInfo.HuanShouItem _1, out int _1)
	{
		if (!_0024qMA(_1))
		{
			_1 = 1003;
			return false;
		}
		if (_0024DtC(_1))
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
		if (_0024StC(_1) == null)
		{
			_1 = 1044;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024cTC(ControllerId _1, out int _1)
	{
		if (!_0024CTC(_1, out _1))
		{
			return false;
		}
		_0024StC(_1).m_huanShouItem = null;
		_1 = 0;
		return true;
	}

	public bool _0024CTC(ControllerId _1, out int _1)
	{
		if (!_0024qMA(_1))
		{
			_1 = 1003;
			return false;
		}
		if (_0024DtC(_1))
		{
			_1 = 1003;
			return false;
		}
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _0024StC(_1);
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
