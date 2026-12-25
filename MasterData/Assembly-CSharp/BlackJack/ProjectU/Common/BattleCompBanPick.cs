using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class BattleCompBanPick : BattleCompBase, IBattleCompBanPick, IBattleCompBase, IBattleBanPick
{
	private enum BanPickState
	{
		None,
		SetFirstAction,
		UpdatePrepareTeam,
		StartBanPick,
		EndBanPick
	}

	protected class BanPickList
	{
		public List<int> m_banList = new List<int>();

		public List<int> m_pickList = new List<int>();
	}

	private BanPickState _0024nR;

	protected int m_sequence;

	protected ControllerId m_firstHandControllerId = ControllerId.ControllerId_None;

	protected ControllerId m_secondHandControllerId = ControllerId.ControllerId_None;

	protected BattleCompFormationSetupPeakArena m_compFormationSetup;

	protected BattleCompControllerPeakArena m_compController;

	protected IBattleCompReferee m_battleCompReferee;

	protected IBattleCompRecord m_compRecord;

	[CompilerGenerated]
	private Action _0024NR;

	[CompilerGenerated]
	private Action<ControllerId, bool> _0024oR;

	[CompilerGenerated]
	private Action<ControllerId> _0024OR;

	[CompilerGenerated]
	private Action _0024pR;

	[CompilerGenerated]
	private Action<ControllerId, int, int, long> _0024PR;

	[CompilerGenerated]
	private Action<ControllerId, int, List<int>> _0024qR;

	[CompilerGenerated]
	private Action<ControllerId, int, List<int>> _0024QR;

	[CompilerGenerated]
	private Action _0024rR;

	[CompilerGenerated]
	private Action<long, uint> _0024RR;

	[CompilerGenerated]
	private Action<ControllerId, long> _0024sR;

	[CompilerGenerated]
	private Action<long> _0024SR;

	[CompilerGenerated]
	private Action<ControllerId, List<int>> _0024tR;

	[CompilerGenerated]
	private Action<ControllerId, BattleType, List<CharInstanceInfo>, List<CharInstanceInfo>> _0024TR;

	[CompilerGenerated]
	private Action<ControllerId> _0024uR;

	[CompilerGenerated]
	private Action<ControllerId, List<int>, List<CharInstanceInfo>> _0024UR;

	protected readonly Dictionary<ControllerId, BanPickList> m_controllerIdBanPickInfos = new Dictionary<ControllerId, BanPickList>();

	protected uint m_playerBanPickTimeout;

	protected uint m_configBanPickTimeout;

	protected uint m_playerSetFirstActionTimeout;

	protected uint m_configSetFirstActionTimeout;

	protected uint m_playerUpdatePrepareTeamTimeout;

	protected uint m_configUpdatePrepareTeamTimeout;

	protected uint m_playerTeamInputDelayTime;

	private bool _0024vR = true;

	private long _0024VR;

	private List<BanPickInfo> _0024wR = new List<BanPickInfo>();

	private Dictionary<ControllerId, int> _0024WR = new Dictionary<ControllerId, int>();

	private const int _0024xR = 10;

	private bool _0024XR;

	private DateTime _0024yR = DateTime.MinValue;

	private bool _0024YR;

	private BattleRecordBanPickExtraInfo _0024zR;

	private int _0024ZR;

	public event Action EventOnBanPickTimeOut
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024NR;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024NR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024NR;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024NR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, bool> EventOnSetFirstActionTimeOut
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, bool> action = _0024oR;
			Action<ControllerId, bool> action2;
			do
			{
				action2 = action;
				Action<ControllerId, bool> value2 = (Action<ControllerId, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024oR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, bool> action = _0024oR;
			Action<ControllerId, bool> action2;
			do
			{
				action2 = action;
				Action<ControllerId, bool> value2 = (Action<ControllerId, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024oR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId> EventOnUpdatePrepareTeamTimeOut
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId> action = _0024OR;
			Action<ControllerId> action2;
			do
			{
				action2 = action;
				Action<ControllerId> value2 = (Action<ControllerId>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024OR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId> action = _0024OR;
			Action<ControllerId> action2;
			do
			{
				action2 = action;
				Action<ControllerId> value2 = (Action<ControllerId>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024OR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnBanPickSetupStart
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024pR;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024pR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024pR;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024pR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, int, int, long> EventOnBanPickSequenceStart
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, int, int, long> action = _0024PR;
			Action<ControllerId, int, int, long> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, int, long> value2 = (Action<ControllerId, int, int, long>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024PR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, int, int, long> action = _0024PR;
			Action<ControllerId, int, int, long> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, int, long> value2 = (Action<ControllerId, int, int, long>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024PR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, int, List<int>> EventOnBanPickSequenceEnd
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, int, List<int>> action = _0024qR;
			Action<ControllerId, int, List<int>> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, List<int>> value2 = (Action<ControllerId, int, List<int>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024qR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, int, List<int>> action = _0024qR;
			Action<ControllerId, int, List<int>> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, List<int>> value2 = (Action<ControllerId, int, List<int>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024qR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, int, List<int>> EventOnPrePick
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, int, List<int>> action = _0024QR;
			Action<ControllerId, int, List<int>> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, List<int>> value2 = (Action<ControllerId, int, List<int>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024QR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, int, List<int>> action = _0024QR;
			Action<ControllerId, int, List<int>> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, List<int>> value2 = (Action<ControllerId, int, List<int>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024QR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnBanPickSetupEnd
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024rR;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024rR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024rR;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024rR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<long, uint> EventOnSetFirstActionBegin
	{
		[CompilerGenerated]
		add
		{
			Action<long, uint> action = _0024RR;
			Action<long, uint> action2;
			do
			{
				action2 = action;
				Action<long, uint> value2 = (Action<long, uint>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024RR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<long, uint> action = _0024RR;
			Action<long, uint> action2;
			do
			{
				action2 = action;
				Action<long, uint> value2 = (Action<long, uint>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024RR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, long> EventOnSetFirstActionEnd
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, long> action = _0024sR;
			Action<ControllerId, long> action2;
			do
			{
				action2 = action;
				Action<ControllerId, long> value2 = (Action<ControllerId, long>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024sR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, long> action = _0024sR;
			Action<ControllerId, long> action2;
			do
			{
				action2 = action;
				Action<ControllerId, long> value2 = (Action<ControllerId, long>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024sR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<long> EventOnUpdatePrepareTeamBegin
	{
		[CompilerGenerated]
		add
		{
			Action<long> action = _0024SR;
			Action<long> action2;
			do
			{
				action2 = action;
				Action<long> value2 = (Action<long>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024SR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<long> action = _0024SR;
			Action<long> action2;
			do
			{
				action2 = action;
				Action<long> value2 = (Action<long>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024SR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, List<int>> EventOnUpdatePrepareTeamEnd
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, List<int>> action = _0024tR;
			Action<ControllerId, List<int>> action2;
			do
			{
				action2 = action;
				Action<ControllerId, List<int>> value2 = (Action<ControllerId, List<int>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024tR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, List<int>> action = _0024tR;
			Action<ControllerId, List<int>> action2;
			do
			{
				action2 = action;
				Action<ControllerId, List<int>> value2 = (Action<ControllerId, List<int>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024tR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, BattleType, List<CharInstanceInfo>, List<CharInstanceInfo>> EventOnUpdatePrepareTeam
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, BattleType, List<CharInstanceInfo>, List<CharInstanceInfo>> action = _0024TR;
			Action<ControllerId, BattleType, List<CharInstanceInfo>, List<CharInstanceInfo>> action2;
			do
			{
				action2 = action;
				Action<ControllerId, BattleType, List<CharInstanceInfo>, List<CharInstanceInfo>> value2 = (Action<ControllerId, BattleType, List<CharInstanceInfo>, List<CharInstanceInfo>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024TR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, BattleType, List<CharInstanceInfo>, List<CharInstanceInfo>> action = _0024TR;
			Action<ControllerId, BattleType, List<CharInstanceInfo>, List<CharInstanceInfo>> action2;
			do
			{
				action2 = action;
				Action<ControllerId, BattleType, List<CharInstanceInfo>, List<CharInstanceInfo>> value2 = (Action<ControllerId, BattleType, List<CharInstanceInfo>, List<CharInstanceInfo>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024TR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId> EventOnBanPickStageStart
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId> action = _0024uR;
			Action<ControllerId> action2;
			do
			{
				action2 = action;
				Action<ControllerId> value2 = (Action<ControllerId>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024uR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId> action = _0024uR;
			Action<ControllerId> action2;
			do
			{
				action2 = action;
				Action<ControllerId> value2 = (Action<ControllerId>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024uR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, List<int>, List<CharInstanceInfo>> EventOnGetCharInstanceInfos
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, List<int>, List<CharInstanceInfo>> action = _0024UR;
			Action<ControllerId, List<int>, List<CharInstanceInfo>> action2;
			do
			{
				action2 = action;
				Action<ControllerId, List<int>, List<CharInstanceInfo>> value2 = (Action<ControllerId, List<int>, List<CharInstanceInfo>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024UR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, List<int>, List<CharInstanceInfo>> action = _0024UR;
			Action<ControllerId, List<int>, List<CharInstanceInfo>> action2;
			do
			{
				action2 = action;
				Action<ControllerId, List<int>, List<CharInstanceInfo>> value2 = (Action<ControllerId, List<int>, List<CharInstanceInfo>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024UR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public BattleCompBanPick(IBattleCompOwner p1, int p2, int p3)
		: base(p1)
	{
		_0024ZR = p3;
		if (!m_owner._0024HEC()._0024mEb() && p2 > 0)
		{
			_0024nR = BanPickState.SetFirstAction;
			_0024XR = true;
		}
	}

	public static BattleCompBanPick _0024BMA(List<int> p1, IBattleCompOwner p2)
	{
		int count = p1.Count;
		if (count > 0)
		{
			int num = p1.get_Item(0);
			if (num._0024pEb())
			{
				int p3 = 0;
				if (num._0024OEb() && count > 1)
				{
					p3 = p1.get_Item(1);
				}
				return new BattleCompBanPick(p2, p3, num);
			}
		}
		return null;
	}

	public override bool _0024WeC()
	{
		bool result = base._0024WeC();
		m_compFormationSetup = m_owner._0024TDd() as BattleCompFormationSetupPeakArena;
		m_compController = m_owner._0024RDd() as BattleCompControllerPeakArena;
		m_battleCompReferee = m_owner._0024WDd();
		m_compRecord = m_owner._0024xDd();
		_0024IMA();
		return result;
	}

	public override bool _0024IVC()
	{
		if (_0024nR != BanPickState.SetFirstAction)
		{
			_0024cMA();
		}
		return base._0024IVC();
	}

	private void _0024cMA()
	{
		BattleCamp battleCamp = m_owner._0024wDd()._0024Ubd();
		DebugUtility._0024VDb("InitFirstSecondHand, first:{0}", battleCamp);
		m_firstHandControllerId = BattleTeamControllerHelper._0024hEb(battleCamp, 0);
		BanPickList value = new BanPickList();
		m_controllerIdBanPickInfos.set_Item(m_firstHandControllerId, value);
		battleCamp = ((battleCamp == BattleCamp.Attack) ? BattleCamp.Defend : BattleCamp.Attack);
		m_secondHandControllerId = BattleTeamControllerHelper._0024hEb(battleCamp, 0);
		BanPickList value2 = new BanPickList();
		m_controllerIdBanPickInfos.set_Item(m_secondHandControllerId, value2);
	}

	public void _0024IyC()
	{
		if (_0024pR != null)
		{
			_0024pR();
		}
		if (_0024nR == BanPickState.SetFirstAction)
		{
			if (_0024RR != null)
			{
				long ticks = m_compFormationSetup._0024ONA().Ticks;
				_0024RR(ticks, m_playerSetFirstActionTimeout);
			}
		}
		else
		{
			long ticks2 = m_compFormationSetup._0024ONA().Ticks;
			_0024CMA(ticks2);
		}
	}

	private void _0024CMA(long p1)
	{
		_0024nR = BanPickState.StartBanPick;
		m_sequence = 1;
		if (_0024uR != null)
		{
			_0024uR(m_firstHandControllerId);
		}
		ConfigDataPeakArenaBanpickSequence sequence = ConfigDataPeakArenaBanpickSequence.GetSequence(m_owner._0024HEC(), m_sequence);
		_0024GMA(sequence, p1);
	}

	public bool _0024jyC()
	{
		return _0024nR == BanPickState.EndBanPick;
	}

	public bool _0024JyC(ControllerId p1, int p2)
	{
		if (!m_controllerIdBanPickInfos.TryGetValue(p1, out var value))
		{
			return false;
		}
		return value.m_pickList.IndexOf(p2) >= 0;
	}

	public long _0024kyC()
	{
		return _0024VR;
	}

	public bool _0024cyC(ControllerId p1, int p2, List<int> p3, out int p4)
	{
		if (_0024nR != BanPickState.StartBanPick)
		{
			p4 = 8931;
			return false;
		}
		ConfigDataPeakArenaBanpickSequence sequence = ConfigDataPeakArenaBanpickSequence.GetSequence(m_owner._0024HEC(), m_sequence);
		if (sequence == null)
		{
			p4 = 8932;
			return false;
		}
		if (sequence.BanpickOperator == BanpickOperatorType.BanpickOperatorType_FirstHand)
		{
			if (p1 != m_firstHandControllerId)
			{
				p4 = 8933;
				return false;
			}
		}
		else if (sequence.BanpickOperator == BanpickOperatorType.BanpickOperatorType_SecondHand && p1 != m_secondHandControllerId)
		{
			p4 = 8933;
			return false;
		}
		if (p2 == 2)
		{
			if (!m_owner._0024HEC()._0024mEb())
			{
				p4 = 8934;
				return false;
			}
			if (sequence.BanpickType != BanpickType.BanpickType_Pick)
			{
				p4 = 8934;
				return false;
			}
			if (p3.Count > sequence.BanpickCount)
			{
				p4 = 8935;
				return false;
			}
			p4 = 0;
			return true;
		}
		if (p2 != (int)sequence.BanpickType)
		{
			p4 = 8934;
			return false;
		}
		if (p3.Count != sequence.BanpickCount)
		{
			p4 = 8935;
			return false;
		}
		if (m_owner._0024HEC()._0024mEb())
		{
			List<ControllerId> list = new List<ControllerId> { m_firstHandControllerId, m_secondHandControllerId };
			if (sequence.BanpickType == BanpickType.BanpickType_Ban)
			{
				foreach (int item in p3)
				{
					List<int> p5 = new List<int> { item };
					bool flag = false;
					foreach (ControllerId item2 in list)
					{
						if (m_compFormationSetup._0024yyC(item2, p5, out var _))
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						p4 = 8936;
						return false;
					}
				}
			}
			else if (!m_compFormationSetup._0024yyC(p1, p3, out p4))
			{
				return false;
			}
			foreach (ControllerId item3 in list)
			{
				if (!m_controllerIdBanPickInfos.TryGetValue(item3, out var value))
				{
					p4 = 1044;
					return false;
				}
				foreach (int item4 in p3)
				{
					if (value.m_pickList.IndexOf(item4) >= 0)
					{
						p4 = 8938;
						return false;
					}
					if (value.m_banList.IndexOf(item4) >= 0)
					{
						p4 = 8937;
						return false;
					}
				}
			}
		}
		else
		{
			ControllerId controllerId = p1;
			if (sequence.BanpickType == BanpickType.BanpickType_Ban)
			{
				controllerId = ((p1 == m_firstHandControllerId) ? m_secondHandControllerId : m_firstHandControllerId);
			}
			if (!m_compFormationSetup._0024yyC(controllerId, p3, out p4))
			{
				return false;
			}
			if (!m_controllerIdBanPickInfos.TryGetValue(controllerId, out var value2))
			{
				p4 = 1044;
				return false;
			}
			foreach (int item5 in p3)
			{
				if (value2.m_pickList.IndexOf(item5) >= 0)
				{
					p4 = 8938;
					return false;
				}
				if (value2.m_banList.IndexOf(item5) >= 0)
				{
					p4 = 8937;
					return false;
				}
			}
		}
		p4 = 0;
		return true;
	}

	public bool _0024CyC(ControllerId p1, int p2, List<int> p3, long p4, out int p5, ref List<CharInstanceInfo> p6)
	{
		if (!_0024cyC(p1, p2, p3, out p5))
		{
			return false;
		}
		bool flag = false;
		p5 = 0;
		ConfigDataPeakArenaBanpickSequence sequence = ConfigDataPeakArenaBanpickSequence.GetSequence(m_owner._0024HEC(), m_sequence);
		if (sequence.BanpickType == BanpickType.BanpickType_Ban)
		{
			ControllerId controllerId = ((p1 == m_firstHandControllerId) ? m_secondHandControllerId : m_firstHandControllerId);
			flag = ((!m_owner._0024HEC()._0024mEb()) ? _0024dMA(controllerId, p3, out p5) : _0024DMA(p1, controllerId, p3, out p5));
		}
		else if (sequence.BanpickType == BanpickType.BanpickType_Pick)
		{
			if (p2 == 2)
			{
				flag = true;
			}
			else
			{
				flag = _0024eMA(p1, p3, out p5);
				List<CharInstanceInfo> p7 = new List<CharInstanceInfo>(p6);
				m_compFormationSetup._0024pNA(p1, p7);
				m_compFormationSetup._0024aYC(p1, p3);
			}
		}
		if (p2 == 2)
		{
			if (flag && _0024QR != null)
			{
				_0024QR(p1, 2, p3);
			}
		}
		else
		{
			if (flag)
			{
				if (_0024qR != null)
				{
					_0024qR(p1, (int)sequence.BanpickType, p3);
				}
				BanPickInfo banPickInfo = new BanPickInfo
				{
					m_playerCtxKey = m_compFormationSetup._0024cYC(p1),
					m_banPickType = p2,
					m_round = m_sequence
				};
				banPickInfo.m_targetIds.AddRange(p3);
				_0024wR.Add(banPickInfo);
				m_sequence++;
				sequence = ConfigDataPeakArenaBanpickSequence.GetSequence(m_owner._0024HEC(), m_sequence);
				if (sequence == null)
				{
					DebugUtility._0024VDb("banpick finished, sequence id:{0}", m_sequence);
					_0024VR = p4;
					_0024FMA();
				}
				else
				{
					_0024GMA(sequence, p4);
				}
				_0024EMA();
			}
			_0024kMA(p1, p2, p3);
		}
		return flag;
	}

	public bool _0024dyC(out ControllerId p1, out int p2, out List<int> p3, out List<CharInstanceInfo> p4)
	{
		p1 = ControllerId.ControllerId_None;
		p2 = 0;
		p3 = new List<int>();
		p4 = new List<CharInstanceInfo>();
		ConfigDataPeakArenaBanpickSequence sequence = ConfigDataPeakArenaBanpickSequence.GetSequence(m_owner._0024HEC(), m_sequence);
		if (sequence == null)
		{
			return false;
		}
		if (sequence.BanpickOperator == BanpickOperatorType.BanpickOperatorType_FirstHand)
		{
			p1 = m_firstHandControllerId;
		}
		else if (sequence.BanpickOperator == BanpickOperatorType.BanpickOperatorType_SecondHand)
		{
			p1 = m_secondHandControllerId;
		}
		p2 = (int)sequence.BanpickType;
		if (m_owner._0024HEC()._0024mEb())
		{
			ControllerId p5 = p1;
			if (sequence.BanpickType == BanpickType.BanpickType_Ban)
			{
				p5 = ((p1 == m_firstHandControllerId) ? m_secondHandControllerId : m_firstHandControllerId);
			}
			List<ControllerId> list = new List<ControllerId> { m_firstHandControllerId, m_secondHandControllerId };
			HashSet<int> hashSet = new HashSet<int>();
			foreach (ControllerId item in list)
			{
				if (!m_controllerIdBanPickInfos.TryGetValue(item, out var value))
				{
					return false;
				}
				foreach (int item2 in value.m_pickList.Concat(value.m_banList).ToList())
				{
					hashSet.Add(item2);
				}
			}
			if (sequence.BanpickType == BanpickType.BanpickType_Pick)
			{
				m_compFormationSetup._0024zyC(p5, sequence.BanpickCount, hashSet.ToList(), p3, p4);
			}
			else if (sequence.BanpickType == BanpickType.BanpickType_Ban)
			{
				m_compFormationSetup._0024ZyC(p5, sequence.BanpickCount, hashSet.ToList(), p3, p4);
			}
		}
		else
		{
			ControllerId controllerId = p1;
			if (sequence.BanpickType == BanpickType.BanpickType_Ban)
			{
				controllerId = ((p1 == m_firstHandControllerId) ? m_secondHandControllerId : m_firstHandControllerId);
			}
			if (!m_controllerIdBanPickInfos.TryGetValue(controllerId, out var value2))
			{
				return false;
			}
			List<int> p6 = value2.m_pickList.Concat(value2.m_banList).ToList();
			if (sequence.BanpickType == BanpickType.BanpickType_Pick)
			{
				m_compFormationSetup._0024zyC(controllerId, sequence.BanpickCount, p6, p3, p4);
			}
			else if (sequence.BanpickType == BanpickType.BanpickType_Ban)
			{
				m_compFormationSetup._0024ZyC(controllerId, sequence.BanpickCount, p6, p3, p4);
			}
		}
		return true;
	}

	public int _0024DyC()
	{
		return m_sequence;
	}

	public IEnumerable<BanPickInfo> _0024eyC(string p1)
	{
		foreach (BanPickInfo item in _0024wR)
		{
			if (item.m_playerCtxKey == p1)
			{
				yield return item;
			}
		}
	}

	public bool _0024EyC(ControllerId p1, bool p2, out int p3)
	{
		if (m_owner._0024HEC()._0024mEb())
		{
			p3 = 1080;
			return false;
		}
		if (_0024nR != BanPickState.SetFirstAction)
		{
			p3 = 1080;
			return false;
		}
		if (ControllerIdHelper._0024IEb(p1) != BattleCamp.Attack)
		{
			p3 = 1080;
			return false;
		}
		p3 = 0;
		return true;
	}

	public bool _0024fyC(ControllerId p1, bool p2, long p3, out int p4)
	{
		if (!_0024EyC(p1, p2, out p4))
		{
			return false;
		}
		IBattleCompRule battleCompRule = m_owner._0024wDd();
		BattleCamp p5 = ((!p2) ? BattleCamp.Defend : BattleCamp.Attack);
		battleCompRule._0024vbd(p5);
		_0024cMA();
		_0024nR = BanPickState.UpdatePrepareTeam;
		_0024yR = DateTime.Now;
		if (_0024sR != null)
		{
			DateTime dateTime = _0024yR.AddMilliseconds(m_playerUpdatePrepareTeamTimeout);
			_0024sR(m_firstHandControllerId, dateTime.Ticks);
		}
		if (_0024SR != null)
		{
			_0024SR(p3);
		}
		_0024jMA(p1, p2);
		p4 = 0;
		return true;
	}

	public bool _0024FyC(ControllerId p1, List<int> p2, out int p3)
	{
		if (m_owner._0024HEC()._0024mEb())
		{
			p3 = 1081;
			return false;
		}
		if (_0024nR != BanPickState.UpdatePrepareTeam)
		{
			p3 = 1081;
			return false;
		}
		if (_0024WR.ContainsKey(p1))
		{
			p3 = 1082;
			return false;
		}
		int num = 0;
		num = PeakArenaHelper._0024Jkb(DateTime.Now)?.MaxTeamMember ?? ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaMaxTeamMember);
		if (p2.Count == 0)
		{
			p3 = 0;
			return true;
		}
		IEnumerable<int> source = p2.Distinct();
		if (p2.Count != source.Count())
		{
			p3 = 8925;
			return false;
		}
		if (p2.Count != num)
		{
			p3 = 8927;
			return false;
		}
		if (!m_compFormationSetup._0024YyC(p1, p2, out p3))
		{
			return false;
		}
		p3 = 0;
		return true;
	}

	public bool _0024gyC(ControllerId p1, List<int> p2, long p3, out int p4)
	{
		if (!_0024FyC(p1, p2, out p4))
		{
			return false;
		}
		int value = (int)DateTime.Now.Subtract(_0024yR).TotalSeconds;
		_0024WR.Add(p1, value);
		List<CharInstanceInfo> list = new List<CharInstanceInfo>();
		List<CharInstanceInfo> list2 = new List<CharInstanceInfo>();
		foreach (int item2 in p2)
		{
			bool flag = m_compFormationSetup._0024QNA(p1, item2);
			CharInstanceInfo item = new CharInstanceInfo(item2);
			if (flag)
			{
				list2.Add(item);
			}
			else
			{
				list.Add(item);
			}
		}
		if (_0024TR != null)
		{
			_0024TR(p1, m_owner._0024HEC(), list, list2);
		}
		if (_0024tR != null)
		{
			_0024tR(p1, p2);
		}
		if (_0024WR.Count == 2)
		{
			_0024CMA(p3);
		}
		_0024JMA(p1, p2);
		p4 = 0;
		return true;
	}

	public string _0024GyC()
	{
		ControllerId p = BattleTeamControllerHelper._0024hEb(BattleCamp.Attack, 0);
		return m_compFormationSetup._0024cYC(p);
	}

	public bool _0024hyC()
	{
		return _0024nR > BanPickState.SetFirstAction;
	}

	public int _0024HyC(ControllerId p1)
	{
		if (_0024WR.TryGetValue(p1, out var value))
		{
			return value;
		}
		return 0;
	}

	public bool _0024iyC(ControllerId p1)
	{
		ControllerId controllerId = BattleTeamControllerHelper._0024hEb(BattleCamp.Attack, 0);
		if (p1 == controllerId)
		{
			return p1 == m_firstHandControllerId;
		}
		return false;
	}

	public bool _0024dMA(ControllerId p1, List<int> p2, out int p3)
	{
		if (!m_controllerIdBanPickInfos.TryGetValue(p1, out var value))
		{
			p3 = 1044;
			return false;
		}
		value.m_banList.AddRange(p2);
		p3 = 0;
		return true;
	}

	public bool _0024DMA(ControllerId p1, ControllerId p2, List<int> p3, out int p4)
	{
		foreach (int item in p3)
		{
			List<int> list = new List<int> { item };
			ControllerId key = p1;
			if (m_compFormationSetup._0024yyC(p2, list, out var _))
			{
				key = p2;
			}
			if (!m_controllerIdBanPickInfos.TryGetValue(key, out var value))
			{
				p4 = 1044;
				return false;
			}
			value.m_banList.AddRange(list);
		}
		p4 = 0;
		return true;
	}

	public bool _0024eMA(ControllerId p1, List<int> p2, out int p3)
	{
		if (!m_controllerIdBanPickInfos.TryGetValue(p1, out var value))
		{
			p3 = 1044;
			return false;
		}
		value.m_pickList.AddRange(p2);
		p3 = 0;
		return true;
	}

	protected void _0024EMA()
	{
		m_playerBanPickTimeout = 0u;
	}

	protected bool _0024fMA()
	{
		return m_configBanPickTimeout != 0;
	}

	protected void _0024FMA()
	{
		_0024nR = BanPickState.EndBanPick;
		if (_0024rR != null)
		{
			_0024rR();
		}
	}

	protected void _0024gMA(uint p1)
	{
		ConfigDataPeakArenaBanpickSequence sequence = ConfigDataPeakArenaBanpickSequence.GetSequence(m_owner._0024HEC(), m_sequence);
		if (sequence == null)
		{
			return;
		}
		ControllerId p2 = ControllerId.ControllerId_None;
		if (sequence.BanpickOperator == BanpickOperatorType.BanpickOperatorType_FirstHand)
		{
			p2 = m_firstHandControllerId;
		}
		else if (sequence.BanpickOperator == BanpickOperatorType.BanpickOperatorType_SecondHand)
		{
			p2 = m_secondHandControllerId;
		}
		if (m_compController._0024qEC(p2) == 0)
		{
			if (m_playerBanPickTimeout > m_configBanPickTimeout + m_playerTeamInputDelayTime && _0024NR != null)
			{
				_0024YR = true;
				_0024NR();
				_0024YR = false;
			}
			return;
		}
		uint num = 0u;
		if (_0024vR)
		{
			_0024vR = false;
			if (!_0024XR)
			{
				num = 10000u;
			}
		}
		if (m_playerBanPickTimeout > m_configBanPickTimeout + num)
		{
			m_compController._0024uh(p2, p1);
		}
	}

	private void _0024GMA(ConfigDataPeakArenaBanpickSequence p1, long p2)
	{
		if (p1 != null && _0024PR != null)
		{
			ControllerId arg = ControllerId.ControllerId_None;
			if (p1.BanpickOperator == BanpickOperatorType.BanpickOperatorType_FirstHand)
			{
				arg = m_firstHandControllerId;
			}
			else if (p1.BanpickOperator == BanpickOperatorType.BanpickOperatorType_SecondHand)
			{
				arg = m_secondHandControllerId;
			}
			_0024PR(arg, (int)p1.BanpickType, p1.BanpickCount, p2);
		}
	}

	public override void _0024XeC(uint p1)
	{
		if (m_compFormationSetup._0024WyC() && !m_battleCompReferee._0024pbd() && !_0024YR)
		{
			switch (_0024nR)
			{
			case BanPickState.SetFirstAction:
				_0024hMA(p1);
				break;
			case BanPickState.UpdatePrepareTeam:
				_0024HMA(p1);
				break;
			case BanPickState.StartBanPick:
				_0024iMA(p1);
				break;
			}
		}
	}

	private void _0024hMA(uint p1)
	{
		if (m_playerSetFirstActionTimeout == 0)
		{
			return;
		}
		if (m_playerSetFirstActionTimeout > p1)
		{
			m_playerSetFirstActionTimeout -= p1;
			return;
		}
		m_playerSetFirstActionTimeout = 0u;
		if (_0024oR != null)
		{
			ControllerId arg = BattleTeamControllerHelper._0024hEb(BattleCamp.Attack, 0);
			_0024oR(arg, arg2: true);
		}
	}

	private void _0024HMA(uint p1)
	{
		if (m_playerUpdatePrepareTeamTimeout == 0)
		{
			return;
		}
		if (m_playerUpdatePrepareTeamTimeout > p1)
		{
			m_playerUpdatePrepareTeamTimeout -= p1;
			return;
		}
		m_playerUpdatePrepareTeamTimeout = 0u;
		if (_0024OR != null)
		{
			ControllerId controllerId = BattleTeamControllerHelper._0024hEb(BattleCamp.Attack, 0);
			if (!_0024WR.ContainsKey(controllerId))
			{
				_0024OR(controllerId);
			}
			ControllerId controllerId2 = BattleTeamControllerHelper._0024hEb(BattleCamp.Defend, 0);
			if (!_0024WR.ContainsKey(controllerId2))
			{
				_0024OR(controllerId2);
			}
		}
	}

	private void _0024iMA(uint p1)
	{
		m_playerBanPickTimeout += p1;
		if (_0024fMA())
		{
			_0024gMA(p1);
		}
	}

	private void _0024IMA()
	{
		_0024zR = new BattleRecordBanPickExtraInfo();
		m_compRecord._0024YBd().m_extraInfo = _0024zR;
	}

	public void _0024KyC(string p1, List<CharInstanceInfo> p2, List<CharInstanceInfo> p3, List<CharInstanceInfo> p4)
	{
		if (_0024zR == null)
		{
			return;
		}
		ControllerId controllerId = m_compFormationSetup._0024yMA(p1);
		if (controllerId == ControllerId.ControllerId_None || _0024zR.m_playerCharInfos.TryGetValue(controllerId, out var value))
		{
			return;
		}
		DebugUtility._0024VDb("SaveBattleRecordPlayerStaticActors, user id:{0}", p1);
		value = new List<BanPickSimpleCharInfo>();
		foreach (CharInstanceInfo item4 in p2)
		{
			BanPickSimpleCharInfo item = BanPickSimpleCharInfo._0024BEb(item4, CharInstanceInfoType.CharInstanceInfoType_SelfBox);
			value.Add(item);
			DebugUtility._0024VDb("SaveBattleRecordPlayerStaticActors for self, char id:{0}, skill id:{1}, passive skill id:{2}", item4.m_charId, ListExtensions.ToVisualString(item4.m_selectedSkillIds), ListExtensions.ToVisualString(item4.m_selectedPassiveSkillIds));
		}
		foreach (CharInstanceInfo item5 in p3)
		{
			BanPickSimpleCharInfo item2 = BanPickSimpleCharInfo._0024BEb(item5, CharInstanceInfoType.CharInstanceInfoType_PublicBox);
			value.Add(item2);
			DebugUtility._0024VDb("SaveBattleRecordPlayerStaticActors for public, char id:{0}, skill id:{1}, passive skill id:{2}", item5.m_charId, ListExtensions.ToVisualString(item5.m_selectedSkillIds), ListExtensions.ToVisualString(item5.m_selectedPassiveSkillIds));
		}
		foreach (CharInstanceInfo item6 in p4)
		{
			BanPickSimpleCharInfo item3 = BanPickSimpleCharInfo._0024BEb(item6, CharInstanceInfoType.CharInstanceInfoType_PrepareBox);
			value.Add(item3);
			DebugUtility._0024VDb("SaveBattleRecordPlayerStaticActors for prepare, char id:{0}, skill id:{1}, passive skill id:{2}", item6.m_charId, ListExtensions.ToVisualString(item6.m_selectedSkillIds), ListExtensions.ToVisualString(item6.m_selectedPassiveSkillIds));
		}
		_0024zR.m_playerCharInfos.Add(controllerId, value);
	}

	private void _0024jMA(ControllerId p1, bool p2)
	{
		if (_0024zR != null)
		{
			BanPickCmd banPickCmd = new BanPickCmd
			{
				m_cmdType = BanPickCmdType.SetFirstAction,
				m_controllerId = p1
			};
			banPickCmd.m_paramList.Add(p2 ? 1 : 0);
			_0024zR.m_banPickCmdList.Add(banPickCmd);
		}
	}

	private void _0024JMA(ControllerId p1, List<int> p2)
	{
		if (_0024zR != null)
		{
			BanPickCmd banPickCmd = new BanPickCmd
			{
				m_cmdType = BanPickCmdType.UpdatePrepareTeam,
				m_controllerId = p1
			};
			banPickCmd.m_paramList.AddRange(p2);
			_0024zR.m_banPickCmdList.Add(banPickCmd);
		}
	}

	private void _0024kMA(ControllerId p1, int p2, List<int> p3)
	{
		if (_0024zR != null)
		{
			BanPickCmd banPickCmd = new BanPickCmd
			{
				m_cmdType = BanPickCmdType.BanPick,
				m_controllerId = p1
			};
			banPickCmd.m_paramList.Add(p2);
			banPickCmd.m_paramList.AddRange(p3);
			_0024zR.m_banPickCmdList.Add(banPickCmd);
		}
	}
}
