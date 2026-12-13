using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace BlackJack.ProjectU.Common;

public class BattleCompController(IBattleCompOwner _1) : BattleCompBase(_1), IBattleCompController, IBattleCompBase, IBattleController
{
	[CompilerGenerated]
	private Action<ControllerId, bool> _0024KF;

	protected readonly BattleController[] m_id2Controller = new BattleController[9];

	protected uint m_configPublicInputTimeout;

	protected uint m_configPublicBanPickTimeout;

	public event Action<ControllerId, bool> EventOnControllerConnectStatusUpdate
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, bool> action = _0024KF;
			Action<ControllerId, bool> action2;
			do
			{
				action2 = action;
				Action<ControllerId, bool> value2 = (Action<ControllerId, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024KF, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, bool> action = _0024KF;
			Action<ControllerId, bool> action2;
			do
			{
				action2 = action;
				Action<ControllerId, bool> value2 = (Action<ControllerId, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024KF, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public override bool _0024BDC()
	{
		if (!base._0024BDC())
		{
			return false;
		}
		return true;
	}

	public override void _0024CDC(uint _1)
	{
		BattleController[] id2Controller = m_id2Controller;
		foreach (BattleController battleController in id2Controller)
		{
			if (battleController != null && battleController.IsRealPlayer && !battleController.IsConnected)
			{
				battleController.TotalOfflineTime += _1;
			}
		}
	}

	public bool _0024QDC(ControllerId _1)
	{
		if (_1 < ControllerId.ControllerId_AttackPlayer0 || (int)_1 >= m_id2Controller.Length)
		{
			return true;
		}
		return m_id2Controller[(int)_1]?.IsConnected ?? true;
	}

	public void _0024rDC(ControllerId _1, bool _1)
	{
		if (_1 < ControllerId.ControllerId_AttackPlayer0 || (int)_1 >= m_id2Controller.Length)
		{
			return;
		}
		BattleController battleController = m_id2Controller[(int)_1];
		if (battleController != null)
		{
			battleController.IsConnected = _1;
			if (_0024KF != null)
			{
				_0024KF(_1, _1);
			}
		}
	}

	public uint _0024UDC(ControllerId _1)
	{
		if (_1 < ControllerId.ControllerId_AttackPlayer0 || (int)_1 >= m_id2Controller.Length)
		{
			return 0u;
		}
		BattleController battleController = m_id2Controller[(int)_1];
		if (battleController == null || !battleController.ShouldSyncPublicInputTimeout)
		{
			return 0u;
		}
		return m_configPublicBanPickTimeout - battleController.PublicBanPickTimeout;
	}

	public uint _0024vDC(ControllerId _1)
	{
		if (_1 < ControllerId.ControllerId_AttackPlayer0 || (int)_1 >= m_id2Controller.Length)
		{
			return 0u;
		}
		return m_id2Controller[(int)_1]?.PublicBanPickTimeout ?? 0;
	}

	public void _0024VDC(ControllerId _1, uint _1)
	{
		if (_1 >= ControllerId.ControllerId_AttackPlayer0 && (int)_1 < m_id2Controller.Length)
		{
			BattleController battleController = m_id2Controller[(int)_1];
			if (battleController != null)
			{
				battleController.PublicBanPickTimeout = m_configPublicBanPickTimeout - _1;
			}
		}
	}

	public void _0024RDC(ControllerId _1, bool _1)
	{
		if (_1 >= ControllerId.ControllerId_AttackPlayer0 && (int)_1 < m_id2Controller.Length)
		{
			BattleController battleController = new BattleController(_1, _1)
			{
				PublicInputTimeout = m_configPublicInputTimeout,
				PublicBanPickTimeout = m_configPublicBanPickTimeout
			};
			m_id2Controller[(int)_1] = battleController;
		}
	}

	public void _0024sDC()
	{
	}

	public uint _0024SDC(ControllerId _1)
	{
		if (_1 < ControllerId.ControllerId_AttackPlayer0 || (int)_1 >= m_id2Controller.Length)
		{
			return 0u;
		}
		BattleController battleController = m_id2Controller[(int)_1];
		if (battleController == null || !battleController.ShouldSyncPublicInputTimeout)
		{
			return 0u;
		}
		return m_configPublicInputTimeout - battleController.PublicInputTimeout;
	}

	public void _0024uDC(ControllerId _1, uint _1)
	{
		if (_1 >= ControllerId.ControllerId_AttackPlayer0 && (int)_1 < m_id2Controller.Length)
		{
			BattleController battleController = m_id2Controller[(int)_1];
			if (battleController != null)
			{
				battleController.PublicInputTimeout = ((_1 < m_configPublicInputTimeout) ? (m_configPublicInputTimeout - _1) : 0u);
			}
		}
	}

	public uint _0024Sh(ControllerId _1)
	{
		if (_1 < ControllerId.ControllerId_AttackPlayer0 || (int)_1 >= m_id2Controller.Length)
		{
			return 0u;
		}
		return m_id2Controller[(int)_1]?.TotalOfflineTime ?? 0;
	}

	public uint _0024tDC(ControllerId _1)
	{
		if (_1 < ControllerId.ControllerId_AttackPlayer0 || (int)_1 >= m_id2Controller.Length)
		{
			return 0u;
		}
		return m_id2Controller[(int)_1]?.PublicInputTimeout ?? 0;
	}

	public uint _0024TDC()
	{
		return m_configPublicInputTimeout;
	}

	public void _0024th(ControllerId _1, uint _1)
	{
		if (_1 < ControllerId.ControllerId_AttackPlayer0 || (int)_1 >= m_id2Controller.Length)
		{
			return;
		}
		BattleController battleController = m_id2Controller[(int)_1];
		if (battleController != null && battleController.PublicInputTimeout != 0)
		{
			if (battleController.PublicInputTimeout > _1)
			{
				battleController.PublicInputTimeout -= _1;
			}
			else
			{
				battleController.PublicInputTimeout = 0u;
			}
			battleController.ShouldSyncPublicInputTimeout = true;
		}
	}
}
