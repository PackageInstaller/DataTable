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

	private BanPickState _0024zr;

	protected int m_sequence;

	protected ControllerId m_firstHandControllerId = ControllerId.ControllerId_None;

	protected ControllerId m_secondHandControllerId = ControllerId.ControllerId_None;

	protected BattleCompFormationSetupPeakArena m_compFormationSetup;

	protected BattleCompControllerPeakArena m_compController;

	protected IBattleCompReferee m_battleCompReferee;

	protected IBattleCompRecord m_compRecord;

	[CompilerGenerated]
	private Action _0024Zr;

	[CompilerGenerated]
	private Action<ControllerId, bool> _0024aR;

	[CompilerGenerated]
	private Action<ControllerId> _0024AR;

	[CompilerGenerated]
	private Action _0024bR;

	[CompilerGenerated]
	private Action<ControllerId, int, int, long> _0024BR;

	[CompilerGenerated]
	private Action<ControllerId, int, List<int>> _0024cR;

	[CompilerGenerated]
	private Action<ControllerId, int, List<int>> _0024CR;

	[CompilerGenerated]
	private Action _0024dR;

	[CompilerGenerated]
	private Action<long, uint> _0024DR;

	[CompilerGenerated]
	private Action<ControllerId, long> _0024eR;

	[CompilerGenerated]
	private Action<long> _0024ER;

	[CompilerGenerated]
	private Action<ControllerId, List<int>> _0024fR;

	[CompilerGenerated]
	private Action<ControllerId, BattleType, List<CharInstanceInfo>, List<CharInstanceInfo>> _0024FR;

	[CompilerGenerated]
	private Action<ControllerId> _0024gR;

	[CompilerGenerated]
	private Action<ControllerId, List<int>, List<CharInstanceInfo>> _0024GR;

	protected readonly Dictionary<ControllerId, BanPickList> m_controllerIdBanPickInfos = new Dictionary<ControllerId, BanPickList>();

	protected uint m_playerBanPickTimeout;

	protected uint m_configBanPickTimeout;

	protected uint m_playerSetFirstActionTimeout;

	protected uint m_configSetFirstActionTimeout;

	protected uint m_playerUpdatePrepareTeamTimeout;

	protected uint m_configUpdatePrepareTeamTimeout;

	protected uint m_playerTeamInputDelayTime;

	private bool _0024hR = true;

	private long _0024HR;

	private List<BanPickInfo> _0024iR = new List<BanPickInfo>();

	private Dictionary<ControllerId, int> _0024IR = new Dictionary<ControllerId, int>();

	private const int _0024jR = 10;

	private bool _0024JR;

	private DateTime _0024kR = DateTime.MinValue;

	private bool _0024KR;

	private BattleRecordBanPickExtraInfo _0024lR;

	private int _0024LR;

	public event Action EventOnBanPickTimeOut
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024Zr;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Zr, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024Zr;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Zr, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, bool> EventOnSetFirstActionTimeOut
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, bool> action = _0024aR;
			Action<ControllerId, bool> action2;
			do
			{
				action2 = action;
				Action<ControllerId, bool> value2 = (Action<ControllerId, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024aR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, bool> action = _0024aR;
			Action<ControllerId, bool> action2;
			do
			{
				action2 = action;
				Action<ControllerId, bool> value2 = (Action<ControllerId, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024aR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId> EventOnUpdatePrepareTeamTimeOut
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId> action = _0024AR;
			Action<ControllerId> action2;
			do
			{
				action2 = action;
				Action<ControllerId> value2 = (Action<ControllerId>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024AR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId> action = _0024AR;
			Action<ControllerId> action2;
			do
			{
				action2 = action;
				Action<ControllerId> value2 = (Action<ControllerId>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024AR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnBanPickSetupStart
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024bR;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024bR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024bR;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024bR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, int, int, long> EventOnBanPickSequenceStart
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, int, int, long> action = _0024BR;
			Action<ControllerId, int, int, long> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, int, long> value2 = (Action<ControllerId, int, int, long>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024BR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, int, int, long> action = _0024BR;
			Action<ControllerId, int, int, long> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, int, long> value2 = (Action<ControllerId, int, int, long>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024BR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, int, List<int>> EventOnBanPickSequenceEnd
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, int, List<int>> action = _0024cR;
			Action<ControllerId, int, List<int>> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, List<int>> value2 = (Action<ControllerId, int, List<int>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024cR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, int, List<int>> action = _0024cR;
			Action<ControllerId, int, List<int>> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, List<int>> value2 = (Action<ControllerId, int, List<int>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024cR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, int, List<int>> EventOnPrePick
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, int, List<int>> action = _0024CR;
			Action<ControllerId, int, List<int>> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, List<int>> value2 = (Action<ControllerId, int, List<int>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024CR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, int, List<int>> action = _0024CR;
			Action<ControllerId, int, List<int>> action2;
			do
			{
				action2 = action;
				Action<ControllerId, int, List<int>> value2 = (Action<ControllerId, int, List<int>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024CR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnBanPickSetupEnd
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024dR;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024dR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024dR;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024dR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<long, uint> EventOnSetFirstActionBegin
	{
		[CompilerGenerated]
		add
		{
			Action<long, uint> action = _0024DR;
			Action<long, uint> action2;
			do
			{
				action2 = action;
				Action<long, uint> value2 = (Action<long, uint>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024DR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<long, uint> action = _0024DR;
			Action<long, uint> action2;
			do
			{
				action2 = action;
				Action<long, uint> value2 = (Action<long, uint>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024DR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, long> EventOnSetFirstActionEnd
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, long> action = _0024eR;
			Action<ControllerId, long> action2;
			do
			{
				action2 = action;
				Action<ControllerId, long> value2 = (Action<ControllerId, long>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024eR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, long> action = _0024eR;
			Action<ControllerId, long> action2;
			do
			{
				action2 = action;
				Action<ControllerId, long> value2 = (Action<ControllerId, long>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024eR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<long> EventOnUpdatePrepareTeamBegin
	{
		[CompilerGenerated]
		add
		{
			Action<long> action = _0024ER;
			Action<long> action2;
			do
			{
				action2 = action;
				Action<long> value2 = (Action<long>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024ER, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<long> action = _0024ER;
			Action<long> action2;
			do
			{
				action2 = action;
				Action<long> value2 = (Action<long>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024ER, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, List<int>> EventOnUpdatePrepareTeamEnd
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, List<int>> action = _0024fR;
			Action<ControllerId, List<int>> action2;
			do
			{
				action2 = action;
				Action<ControllerId, List<int>> value2 = (Action<ControllerId, List<int>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024fR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, List<int>> action = _0024fR;
			Action<ControllerId, List<int>> action2;
			do
			{
				action2 = action;
				Action<ControllerId, List<int>> value2 = (Action<ControllerId, List<int>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024fR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, BattleType, List<CharInstanceInfo>, List<CharInstanceInfo>> EventOnUpdatePrepareTeam
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, BattleType, List<CharInstanceInfo>, List<CharInstanceInfo>> action = _0024FR;
			Action<ControllerId, BattleType, List<CharInstanceInfo>, List<CharInstanceInfo>> action2;
			do
			{
				action2 = action;
				Action<ControllerId, BattleType, List<CharInstanceInfo>, List<CharInstanceInfo>> value2 = (Action<ControllerId, BattleType, List<CharInstanceInfo>, List<CharInstanceInfo>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024FR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, BattleType, List<CharInstanceInfo>, List<CharInstanceInfo>> action = _0024FR;
			Action<ControllerId, BattleType, List<CharInstanceInfo>, List<CharInstanceInfo>> action2;
			do
			{
				action2 = action;
				Action<ControllerId, BattleType, List<CharInstanceInfo>, List<CharInstanceInfo>> value2 = (Action<ControllerId, BattleType, List<CharInstanceInfo>, List<CharInstanceInfo>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024FR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId> EventOnBanPickStageStart
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId> action = _0024gR;
			Action<ControllerId> action2;
			do
			{
				action2 = action;
				Action<ControllerId> value2 = (Action<ControllerId>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024gR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId> action = _0024gR;
			Action<ControllerId> action2;
			do
			{
				action2 = action;
				Action<ControllerId> value2 = (Action<ControllerId>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024gR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, List<int>, List<CharInstanceInfo>> EventOnGetCharInstanceInfos
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, List<int>, List<CharInstanceInfo>> action = _0024GR;
			Action<ControllerId, List<int>, List<CharInstanceInfo>> action2;
			do
			{
				action2 = action;
				Action<ControllerId, List<int>, List<CharInstanceInfo>> value2 = (Action<ControllerId, List<int>, List<CharInstanceInfo>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024GR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, List<int>, List<CharInstanceInfo>> action = _0024GR;
			Action<ControllerId, List<int>, List<CharInstanceInfo>> action2;
			do
			{
				action2 = action;
				Action<ControllerId, List<int>, List<CharInstanceInfo>> value2 = (Action<ControllerId, List<int>, List<CharInstanceInfo>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024GR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public BattleCompBanPick(IBattleCompOwner _1, int _1, int _1)
		: base(_1)
	{
		_0024LR = _1;
		if (!m_owner._0024Qzc()._0024feb() && _1 > 0)
		{
			_0024zr = BanPickState.SetFirstAction;
			_0024JR = true;
		}
	}

	public static BattleCompBanPick _0024hmA(List<int> _1, IBattleCompOwner _1)
	{
		int count = _1.Count;
		if (count > 0)
		{
			int num = _1.get_Item(0);
			if (num._0024ieb())
			{
				int num2 = 0;
				if (num._0024Heb() && count > 1)
				{
					num2 = _1.get_Item(1);
				}
				return new BattleCompBanPick(_1, num2, num);
			}
		}
		return null;
	}

	public override bool _0024Fzc()
	{
		bool result = base._0024Fzc();
		m_compFormationSetup = m_owner._0024PyC() as BattleCompFormationSetupPeakArena;
		m_compController = m_owner._0024NyC() as BattleCompControllerPeakArena;
		m_battleCompReferee = m_owner._0024SyC();
		m_compRecord = m_owner._0024tyC();
		_0024omA();
		return result;
	}

	public override bool _0024FqC()
	{
		if (_0024zr != BanPickState.SetFirstAction)
		{
			_0024HmA();
		}
		return base._0024FqC();
	}

	private void _0024HmA()
	{
		BattleCamp battleCamp = m_owner._0024syC()._0024RVC();
		DebugUtility._0024Odb("InitFirstSecondHand, first:{0}", battleCamp);
		m_firstHandControllerId = BattleTeamControllerHelper._0024aeb(battleCamp, 0);
		BanPickList value = new BanPickList();
		m_controllerIdBanPickInfos.set_Item(m_firstHandControllerId, value);
		battleCamp = ((battleCamp == BattleCamp.Attack) ? BattleCamp.Defend : BattleCamp.Attack);
		m_secondHandControllerId = BattleTeamControllerHelper._0024aeb(battleCamp, 0);
		BanPickList value2 = new BanPickList();
		m_controllerIdBanPickInfos.set_Item(m_secondHandControllerId, value2);
	}

	public void _0024FSC()
	{
		if (_0024bR != null)
		{
			_0024bR();
		}
		if (_0024zr == BanPickState.SetFirstAction)
		{
			if (_0024DR != null)
			{
				long ticks = m_compFormationSetup._0024unA().Ticks;
				_0024DR(ticks, m_playerSetFirstActionTimeout);
			}
		}
		else
		{
			long ticks2 = m_compFormationSetup._0024unA().Ticks;
			_0024imA(ticks2);
		}
	}

	private void _0024imA(long _1)
	{
		_0024zr = BanPickState.StartBanPick;
		m_sequence = 1;
		if (_0024gR != null)
		{
			_0024gR(m_firstHandControllerId);
		}
		ConfigDataPeakArenaBanpickSequence sequence = ConfigDataPeakArenaBanpickSequence.GetSequence(m_owner._0024Qzc(), m_sequence);
		_0024mmA(sequence, _1);
	}

	public bool _0024gSC()
	{
		return _0024zr == BanPickState.EndBanPick;
	}

	public bool _0024GSC(ControllerId _1, int _1)
	{
		if (!m_controllerIdBanPickInfos.TryGetValue(_1, out var value))
		{
			return false;
		}
		return value.m_pickList.IndexOf(_1) >= 0;
	}

	public long _0024hSC()
	{
		return _0024HR;
	}

	public bool _0024zsC(ControllerId _1, int _1, List<int> _1, out int _1)
	{
		if (_0024zr != BanPickState.StartBanPick)
		{
			_1 = 8931;
			return false;
		}
		ConfigDataPeakArenaBanpickSequence sequence = ConfigDataPeakArenaBanpickSequence.GetSequence(m_owner._0024Qzc(), m_sequence);
		if (sequence == null)
		{
			_1 = 8932;
			return false;
		}
		if (sequence.BanpickOperator == BanpickOperatorType.BanpickOperatorType_FirstHand)
		{
			if (_1 != m_firstHandControllerId)
			{
				_1 = 8933;
				return false;
			}
		}
		else if (sequence.BanpickOperator == BanpickOperatorType.BanpickOperatorType_SecondHand && _1 != m_secondHandControllerId)
		{
			_1 = 8933;
			return false;
		}
		if (_1 == 2)
		{
			if (!m_owner._0024Qzc()._0024feb())
			{
				_1 = 8934;
				return false;
			}
			if (sequence.BanpickType != BanpickType.BanpickType_Pick)
			{
				_1 = 8934;
				return false;
			}
			if (_1.Count > sequence.BanpickCount)
			{
				_1 = 8935;
				return false;
			}
			_1 = 0;
			return true;
		}
		if (_1 != (int)sequence.BanpickType)
		{
			_1 = 8934;
			return false;
		}
		if (_1.Count != sequence.BanpickCount)
		{
			_1 = 8935;
			return false;
		}
		if (m_owner._0024Qzc()._0024feb())
		{
			List<ControllerId> list = new List<ControllerId> { m_firstHandControllerId, m_secondHandControllerId };
			if (sequence.BanpickType == BanpickType.BanpickType_Ban)
			{
				foreach (int item in _1)
				{
					List<int> list2 = new List<int> { item };
					bool flag = false;
					foreach (ControllerId item2 in list)
					{
						if (m_compFormationSetup._0024vSC(item2, list2, out var _))
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						_1 = 8936;
						return false;
					}
				}
			}
			else if (!m_compFormationSetup._0024vSC(_1, _1, out _1))
			{
				return false;
			}
			foreach (ControllerId item3 in list)
			{
				if (!m_controllerIdBanPickInfos.TryGetValue(item3, out var value))
				{
					_1 = 1044;
					return false;
				}
				foreach (int item4 in _1)
				{
					if (value.m_pickList.IndexOf(item4) >= 0)
					{
						_1 = 8938;
						return false;
					}
					if (value.m_banList.IndexOf(item4) >= 0)
					{
						_1 = 8937;
						return false;
					}
				}
			}
		}
		else
		{
			ControllerId controllerId = _1;
			if (sequence.BanpickType == BanpickType.BanpickType_Ban)
			{
				controllerId = ((_1 == m_firstHandControllerId) ? m_secondHandControllerId : m_firstHandControllerId);
			}
			if (!m_compFormationSetup._0024vSC(controllerId, _1, out _1))
			{
				return false;
			}
			if (!m_controllerIdBanPickInfos.TryGetValue(controllerId, out var value2))
			{
				_1 = 1044;
				return false;
			}
			foreach (int item5 in _1)
			{
				if (value2.m_pickList.IndexOf(item5) >= 0)
				{
					_1 = 8938;
					return false;
				}
				if (value2.m_banList.IndexOf(item5) >= 0)
				{
					_1 = 8937;
					return false;
				}
			}
		}
		_1 = 0;
		return true;
	}

	public bool _0024ZsC(ControllerId _1, int _1, List<int> _1, long _1, out int _1, ref List<CharInstanceInfo> _1)
	{
		if (!_0024zsC(_1, _1, _1, out _1))
		{
			return false;
		}
		bool flag = false;
		_1 = 0;
		ConfigDataPeakArenaBanpickSequence sequence = ConfigDataPeakArenaBanpickSequence.GetSequence(m_owner._0024Qzc(), m_sequence);
		if (sequence.BanpickType == BanpickType.BanpickType_Ban)
		{
			ControllerId controllerId = ((_1 == m_firstHandControllerId) ? m_secondHandControllerId : m_firstHandControllerId);
			flag = ((!m_owner._0024Qzc()._0024feb()) ? _0024ImA(controllerId, _1, out _1) : _0024jmA(_1, controllerId, _1, out _1));
		}
		else if (sequence.BanpickType == BanpickType.BanpickType_Pick)
		{
			if (_1 == 2)
			{
				flag = true;
			}
			else
			{
				flag = _0024JmA(_1, _1, out _1);
				List<CharInstanceInfo> list = new List<CharInstanceInfo>(_1);
				m_compFormationSetup._0024UnA(_1, list);
				m_compFormationSetup._0024xSC(_1, _1);
			}
		}
		if (_1 == 2)
		{
			if (flag && _0024CR != null)
			{
				_0024CR(_1, 2, _1);
			}
		}
		else
		{
			if (flag)
			{
				if (_0024cR != null)
				{
					_0024cR(_1, (int)sequence.BanpickType, _1);
				}
				BanPickInfo banPickInfo = new BanPickInfo
				{
					m_playerCtxKey = m_compFormationSetup._0024zSC(_1),
					m_banPickType = _1,
					m_round = m_sequence
				};
				banPickInfo.m_targetIds.AddRange(_1);
				_0024iR.Add(banPickInfo);
				m_sequence++;
				sequence = ConfigDataPeakArenaBanpickSequence.GetSequence(m_owner._0024Qzc(), m_sequence);
				if (sequence == null)
				{
					DebugUtility._0024Odb("banpick finished, sequence id:{0}", m_sequence);
					_0024HR = _1;
					_0024lmA();
				}
				else
				{
					_0024mmA(sequence, _1);
				}
				_0024kmA();
			}
			_0024PmA(_1, _1, _1);
		}
		return flag;
	}

	public bool _0024aSC(out ControllerId _1, out int _1, out List<int> _1, out List<CharInstanceInfo> _1)
	{
		_1 = ControllerId.ControllerId_None;
		_1 = 0;
		_1 = new List<int>();
		_1 = new List<CharInstanceInfo>();
		ConfigDataPeakArenaBanpickSequence sequence = ConfigDataPeakArenaBanpickSequence.GetSequence(m_owner._0024Qzc(), m_sequence);
		if (sequence == null)
		{
			return false;
		}
		if (sequence.BanpickOperator == BanpickOperatorType.BanpickOperatorType_FirstHand)
		{
			_1 = m_firstHandControllerId;
		}
		else if (sequence.BanpickOperator == BanpickOperatorType.BanpickOperatorType_SecondHand)
		{
			_1 = m_secondHandControllerId;
		}
		_1 = (int)sequence.BanpickType;
		if (m_owner._0024Qzc()._0024feb())
		{
			ControllerId controllerId = _1;
			if (sequence.BanpickType == BanpickType.BanpickType_Ban)
			{
				controllerId = ((_1 == m_firstHandControllerId) ? m_secondHandControllerId : m_firstHandControllerId);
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
				m_compFormationSetup._0024wSC(controllerId, sequence.BanpickCount, hashSet.ToList(), _1, _1);
			}
			else if (sequence.BanpickType == BanpickType.BanpickType_Ban)
			{
				m_compFormationSetup._0024WSC(controllerId, sequence.BanpickCount, hashSet.ToList(), _1, _1);
			}
		}
		else
		{
			ControllerId controllerId2 = _1;
			if (sequence.BanpickType == BanpickType.BanpickType_Ban)
			{
				controllerId2 = ((_1 == m_firstHandControllerId) ? m_secondHandControllerId : m_firstHandControllerId);
			}
			if (!m_controllerIdBanPickInfos.TryGetValue(controllerId2, out var value2))
			{
				return false;
			}
			List<int> list2 = value2.m_pickList.Concat(value2.m_banList).ToList();
			if (sequence.BanpickType == BanpickType.BanpickType_Pick)
			{
				m_compFormationSetup._0024wSC(controllerId2, sequence.BanpickCount, list2, _1, _1);
			}
			else if (sequence.BanpickType == BanpickType.BanpickType_Ban)
			{
				m_compFormationSetup._0024WSC(controllerId2, sequence.BanpickCount, list2, _1, _1);
			}
		}
		return true;
	}

	public int _0024ASC()
	{
		return m_sequence;
	}

	public IEnumerable<BanPickInfo> _0024bSC(string _1)
	{
		foreach (BanPickInfo item in _0024iR)
		{
			if (item.m_playerCtxKey == _1)
			{
				yield return item;
			}
		}
	}

	public bool _0024BSC(ControllerId _1, bool _1, out int _1)
	{
		if (m_owner._0024Qzc()._0024feb())
		{
			_1 = 1080;
			return false;
		}
		if (_0024zr != BanPickState.SetFirstAction)
		{
			_1 = 1080;
			return false;
		}
		if (ControllerIdHelper._0024Beb(_1) != BattleCamp.Attack)
		{
			_1 = 1080;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024cSC(ControllerId _1, bool _1, long _1, out int _1)
	{
		if (!_0024BSC(_1, _1, out _1))
		{
			return false;
		}
		IBattleCompRule battleCompRule = m_owner._0024syC();
		BattleCamp battleCamp = ((!_1) ? BattleCamp.Defend : BattleCamp.Attack);
		battleCompRule._0024sVC(battleCamp);
		_0024HmA();
		_0024zr = BanPickState.UpdatePrepareTeam;
		_0024kR = DateTime.Now;
		if (_0024eR != null)
		{
			DateTime dateTime = _0024kR.AddMilliseconds(m_playerUpdatePrepareTeamTimeout);
			_0024eR(m_firstHandControllerId, dateTime.Ticks);
		}
		if (_0024ER != null)
		{
			_0024ER(_1);
		}
		_0024OmA(_1, _1);
		_1 = 0;
		return true;
	}

	public bool _0024CSC(ControllerId _1, List<int> _1, out int _1)
	{
		if (m_owner._0024Qzc()._0024feb())
		{
			_1 = 1081;
			return false;
		}
		if (_0024zr != BanPickState.UpdatePrepareTeam)
		{
			_1 = 1081;
			return false;
		}
		if (_0024IR.ContainsKey(_1))
		{
			_1 = 1082;
			return false;
		}
		int num = 0;
		num = PeakArenaHelper._0024aJb(DateTime.Now)?.MaxTeamMember ?? ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaMaxTeamMember);
		if (_1.Count == 0)
		{
			_1 = 0;
			return true;
		}
		IEnumerable<int> source = _1.Distinct();
		if (_1.Count != source.Count())
		{
			_1 = 8925;
			return false;
		}
		if (_1.Count != num)
		{
			_1 = 8927;
			return false;
		}
		if (!m_compFormationSetup._0024VSC(_1, _1, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024dSC(ControllerId _1, List<int> _1, long _1, out int _1)
	{
		if (!_0024CSC(_1, _1, out _1))
		{
			return false;
		}
		int value = (int)DateTime.Now.Subtract(_0024kR).TotalSeconds;
		_0024IR.Add(_1, value);
		List<CharInstanceInfo> list = new List<CharInstanceInfo>();
		List<CharInstanceInfo> list2 = new List<CharInstanceInfo>();
		foreach (int item2 in _1)
		{
			bool flag = m_compFormationSetup._0024wnA(_1, item2);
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
		if (_0024FR != null)
		{
			_0024FR(_1, m_owner._0024Qzc(), list, list2);
		}
		if (_0024fR != null)
		{
			_0024fR(_1, _1);
		}
		if (_0024IR.Count == 2)
		{
			_0024imA(_1);
		}
		_0024pmA(_1, _1);
		_1 = 0;
		return true;
	}

	public string _0024DSC()
	{
		ControllerId controllerId = BattleTeamControllerHelper._0024aeb(BattleCamp.Attack, 0);
		return m_compFormationSetup._0024zSC(controllerId);
	}

	public bool _0024eSC()
	{
		return _0024zr > BanPickState.SetFirstAction;
	}

	public int _0024ESC(ControllerId _1)
	{
		if (_0024IR.TryGetValue(_1, out var value))
		{
			return value;
		}
		return 0;
	}

	public bool _0024fSC(ControllerId _1)
	{
		ControllerId controllerId = BattleTeamControllerHelper._0024aeb(BattleCamp.Attack, 0);
		if (_1 == controllerId)
		{
			return _1 == m_firstHandControllerId;
		}
		return false;
	}

	public bool _0024ImA(ControllerId _1, List<int> _1, out int _1)
	{
		if (!m_controllerIdBanPickInfos.TryGetValue(_1, out var value))
		{
			_1 = 1044;
			return false;
		}
		value.m_banList.AddRange(_1);
		_1 = 0;
		return true;
	}

	public bool _0024jmA(ControllerId _1, ControllerId _1, List<int> _1, out int _1)
	{
		foreach (int item in _1)
		{
			List<int> list = new List<int> { item };
			ControllerId key = _1;
			if (m_compFormationSetup._0024vSC(_1, list, out var _))
			{
				key = _1;
			}
			if (!m_controllerIdBanPickInfos.TryGetValue(key, out var value))
			{
				_1 = 1044;
				return false;
			}
			value.m_banList.AddRange(list);
		}
		_1 = 0;
		return true;
	}

	public bool _0024JmA(ControllerId _1, List<int> _1, out int _1)
	{
		if (!m_controllerIdBanPickInfos.TryGetValue(_1, out var value))
		{
			_1 = 1044;
			return false;
		}
		value.m_pickList.AddRange(_1);
		_1 = 0;
		return true;
	}

	protected void _0024kmA()
	{
		m_playerBanPickTimeout = 0u;
	}

	protected bool _0024KmA()
	{
		return m_configBanPickTimeout != 0;
	}

	protected void _0024lmA()
	{
		_0024zr = BanPickState.EndBanPick;
		if (_0024dR != null)
		{
			_0024dR();
		}
	}

	protected void _0024LmA(uint _1)
	{
		ConfigDataPeakArenaBanpickSequence sequence = ConfigDataPeakArenaBanpickSequence.GetSequence(m_owner._0024Qzc(), m_sequence);
		if (sequence == null)
		{
			return;
		}
		ControllerId controllerId = ControllerId.ControllerId_None;
		if (sequence.BanpickOperator == BanpickOperatorType.BanpickOperatorType_FirstHand)
		{
			controllerId = m_firstHandControllerId;
		}
		else if (sequence.BanpickOperator == BanpickOperatorType.BanpickOperatorType_SecondHand)
		{
			controllerId = m_secondHandControllerId;
		}
		if (m_compController._0024zzc(controllerId) == 0)
		{
			if (m_playerBanPickTimeout > m_configBanPickTimeout + m_playerTeamInputDelayTime && _0024Zr != null)
			{
				_0024KR = true;
				_0024Zr();
				_0024KR = false;
			}
			return;
		}
		uint num = 0u;
		if (_0024hR)
		{
			_0024hR = false;
			if (!_0024JR)
			{
				num = 10000u;
			}
		}
		if (m_playerBanPickTimeout > m_configBanPickTimeout + num)
		{
			m_compController._0024Th(controllerId, _1);
		}
	}

	private void _0024mmA(ConfigDataPeakArenaBanpickSequence _1, long _1)
	{
		if (_1 != null && _0024BR != null)
		{
			ControllerId arg = ControllerId.ControllerId_None;
			if (_1.BanpickOperator == BanpickOperatorType.BanpickOperatorType_FirstHand)
			{
				arg = m_firstHandControllerId;
			}
			else if (_1.BanpickOperator == BanpickOperatorType.BanpickOperatorType_SecondHand)
			{
				arg = m_secondHandControllerId;
			}
			_0024BR(arg, (int)_1.BanpickType, _1.BanpickCount, _1);
		}
	}

	public override void _0024Gzc(uint _1)
	{
		if (m_compFormationSetup._0024TSC() && !m_battleCompReferee._0024mVC() && !_0024KR)
		{
			switch (_0024zr)
			{
			case BanPickState.SetFirstAction:
				_0024MmA(_1);
				break;
			case BanPickState.UpdatePrepareTeam:
				_0024nmA(_1);
				break;
			case BanPickState.StartBanPick:
				_0024NmA(_1);
				break;
			}
		}
	}

	private void _0024MmA(uint _1)
	{
		if (m_playerSetFirstActionTimeout == 0)
		{
			return;
		}
		if (m_playerSetFirstActionTimeout > _1)
		{
			m_playerSetFirstActionTimeout -= _1;
			return;
		}
		m_playerSetFirstActionTimeout = 0u;
		if (_0024aR != null)
		{
			ControllerId arg = BattleTeamControllerHelper._0024aeb(BattleCamp.Attack, 0);
			_0024aR(arg, arg2: true);
		}
	}

	private void _0024nmA(uint _1)
	{
		if (m_playerUpdatePrepareTeamTimeout == 0)
		{
			return;
		}
		if (m_playerUpdatePrepareTeamTimeout > _1)
		{
			m_playerUpdatePrepareTeamTimeout -= _1;
			return;
		}
		m_playerUpdatePrepareTeamTimeout = 0u;
		if (_0024AR != null)
		{
			ControllerId controllerId = BattleTeamControllerHelper._0024aeb(BattleCamp.Attack, 0);
			if (!_0024IR.ContainsKey(controllerId))
			{
				_0024AR(controllerId);
			}
			ControllerId controllerId2 = BattleTeamControllerHelper._0024aeb(BattleCamp.Defend, 0);
			if (!_0024IR.ContainsKey(controllerId2))
			{
				_0024AR(controllerId2);
			}
		}
	}

	private void _0024NmA(uint _1)
	{
		m_playerBanPickTimeout += _1;
		if (_0024KmA())
		{
			_0024LmA(_1);
		}
	}

	private void _0024omA()
	{
		_0024lR = new BattleRecordBanPickExtraInfo();
		m_compRecord._0024VwC().m_extraInfo = _0024lR;
	}

	public void _0024HSC(string _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1)
	{
		if (_0024lR == null)
		{
			return;
		}
		ControllerId controllerId = m_compFormationSetup._0024DMA(_1);
		if (controllerId == ControllerId.ControllerId_None || _0024lR.m_playerCharInfos.TryGetValue(controllerId, out var value))
		{
			return;
		}
		DebugUtility._0024Odb("SaveBattleRecordPlayerStaticActors, user id:{0}", _1);
		value = new List<BanPickSimpleCharInfo>();
		foreach (CharInstanceInfo item4 in _1)
		{
			BanPickSimpleCharInfo item = BanPickSimpleCharInfo._0024UDb(item4, CharInstanceInfoType.CharInstanceInfoType_SelfBox);
			value.Add(item);
			DebugUtility._0024Odb("SaveBattleRecordPlayerStaticActors for self, char id:{0}, skill id:{1}, passive skill id:{2}", item4.m_charId, ListExtensions.ToVisualString(item4.m_selectedSkillIds), ListExtensions.ToVisualString(item4.m_selectedPassiveSkillIds));
		}
		foreach (CharInstanceInfo item5 in _1)
		{
			BanPickSimpleCharInfo item2 = BanPickSimpleCharInfo._0024UDb(item5, CharInstanceInfoType.CharInstanceInfoType_PublicBox);
			value.Add(item2);
			DebugUtility._0024Odb("SaveBattleRecordPlayerStaticActors for public, char id:{0}, skill id:{1}, passive skill id:{2}", item5.m_charId, ListExtensions.ToVisualString(item5.m_selectedSkillIds), ListExtensions.ToVisualString(item5.m_selectedPassiveSkillIds));
		}
		foreach (CharInstanceInfo item6 in _1)
		{
			BanPickSimpleCharInfo item3 = BanPickSimpleCharInfo._0024UDb(item6, CharInstanceInfoType.CharInstanceInfoType_PrepareBox);
			value.Add(item3);
			DebugUtility._0024Odb("SaveBattleRecordPlayerStaticActors for prepare, char id:{0}, skill id:{1}, passive skill id:{2}", item6.m_charId, ListExtensions.ToVisualString(item6.m_selectedSkillIds), ListExtensions.ToVisualString(item6.m_selectedPassiveSkillIds));
		}
		_0024lR.m_playerCharInfos.Add(controllerId, value);
	}

	private void _0024OmA(ControllerId _1, bool _1)
	{
		if (_0024lR != null)
		{
			BanPickCmd banPickCmd = new BanPickCmd
			{
				m_cmdType = BanPickCmdType.SetFirstAction,
				m_controllerId = _1
			};
			banPickCmd.m_paramList.Add(_1 ? 1 : 0);
			_0024lR.m_banPickCmdList.Add(banPickCmd);
		}
	}

	private void _0024pmA(ControllerId _1, List<int> _1)
	{
		if (_0024lR != null)
		{
			BanPickCmd banPickCmd = new BanPickCmd
			{
				m_cmdType = BanPickCmdType.UpdatePrepareTeam,
				m_controllerId = _1
			};
			banPickCmd.m_paramList.AddRange(_1);
			_0024lR.m_banPickCmdList.Add(banPickCmd);
		}
	}

	private void _0024PmA(ControllerId _1, int _1, List<int> _1)
	{
		if (_0024lR != null)
		{
			BanPickCmd banPickCmd = new BanPickCmd
			{
				m_cmdType = BanPickCmdType.BanPick,
				m_controllerId = _1
			};
			banPickCmd.m_paramList.Add(_1);
			banPickCmd.m_paramList.AddRange(_1);
			_0024lR.m_banPickCmdList.Add(banPickCmd);
		}
	}
}
