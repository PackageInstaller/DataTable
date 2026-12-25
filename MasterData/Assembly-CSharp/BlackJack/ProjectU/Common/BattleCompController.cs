using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace BlackJack.ProjectU.Common;

public class BattleCompController(IBattleCompOwner p1) : BattleCompBase(p1), IBattleCompController, IBattleCompBase, IBattleController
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

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		return true;
	}

	public override void _0024XeC(uint p1)
	{
		BattleController[] id2Controller = m_id2Controller;
		foreach (BattleController battleController in id2Controller)
		{
			if (battleController != null && battleController.IsRealPlayer && !battleController.IsConnected)
			{
				battleController.TotalOfflineTime += p1;
			}
		}
	}

	public bool _0024LEC(ControllerId p1)
	{
		if (p1 < ControllerId.ControllerId_AttackPlayer0 || (int)p1 >= m_id2Controller.Length)
		{
			return true;
		}
		return m_id2Controller[(int)p1]?.IsConnected ?? true;
	}

	public void _0024mEC(ControllerId p1, bool p2)
	{
		if (p1 < ControllerId.ControllerId_AttackPlayer0 || (int)p1 >= m_id2Controller.Length)
		{
			return;
		}
		BattleController battleController = m_id2Controller[(int)p1];
		if (battleController != null)
		{
			battleController.IsConnected = p2;
			if (_0024KF != null)
			{
				_0024KF(p1, p2);
			}
		}
	}

	public uint _0024PEC(ControllerId p1)
	{
		if (p1 < ControllerId.ControllerId_AttackPlayer0 || (int)p1 >= m_id2Controller.Length)
		{
			return 0u;
		}
		BattleController battleController = m_id2Controller[(int)p1];
		if (battleController == null || !battleController.ShouldSyncPublicInputTimeout)
		{
			return 0u;
		}
		return m_configPublicBanPickTimeout - battleController.PublicBanPickTimeout;
	}

	public uint _0024qEC(ControllerId p1)
	{
		if (p1 < ControllerId.ControllerId_AttackPlayer0 || (int)p1 >= m_id2Controller.Length)
		{
			return 0u;
		}
		return m_id2Controller[(int)p1]?.PublicBanPickTimeout ?? 0;
	}

	public void _0024QEC(ControllerId p1, uint p2)
	{
		if (p1 >= ControllerId.ControllerId_AttackPlayer0 && (int)p1 < m_id2Controller.Length)
		{
			BattleController battleController = m_id2Controller[(int)p1];
			if (battleController != null)
			{
				battleController.PublicBanPickTimeout = m_configPublicBanPickTimeout - p2;
			}
		}
	}

	public void _0024MEC(ControllerId p1, bool p2)
	{
		if (p1 >= ControllerId.ControllerId_AttackPlayer0 && (int)p1 < m_id2Controller.Length)
		{
			BattleController battleController = new BattleController(p1, p2)
			{
				PublicInputTimeout = m_configPublicInputTimeout,
				PublicBanPickTimeout = m_configPublicBanPickTimeout
			};
			m_id2Controller[(int)p1] = battleController;
		}
	}

	public void _0024nEC()
	{
	}

	public uint _0024NEC(ControllerId p1)
	{
		if (p1 < ControllerId.ControllerId_AttackPlayer0 || (int)p1 >= m_id2Controller.Length)
		{
			return 0u;
		}
		BattleController battleController = m_id2Controller[(int)p1];
		if (battleController == null || !battleController.ShouldSyncPublicInputTimeout)
		{
			return 0u;
		}
		return m_configPublicInputTimeout - battleController.PublicInputTimeout;
	}

	public void _0024pEC(ControllerId p1, uint p2)
	{
		if (p1 >= ControllerId.ControllerId_AttackPlayer0 && (int)p1 < m_id2Controller.Length)
		{
			BattleController battleController = m_id2Controller[(int)p1];
			if (battleController != null)
			{
				battleController.PublicInputTimeout = ((p2 < m_configPublicInputTimeout) ? (m_configPublicInputTimeout - p2) : 0u);
			}
		}
	}

	public uint _0024Sh(ControllerId p1)
	{
		if (p1 < ControllerId.ControllerId_AttackPlayer0 || (int)p1 >= m_id2Controller.Length)
		{
			return 0u;
		}
		return m_id2Controller[(int)p1]?.TotalOfflineTime ?? 0;
	}

	public uint _0024oEC(ControllerId p1)
	{
		if (p1 < ControllerId.ControllerId_AttackPlayer0 || (int)p1 >= m_id2Controller.Length)
		{
			return 0u;
		}
		return m_id2Controller[(int)p1]?.PublicInputTimeout ?? 0;
	}

	public uint _0024OEC()
	{
		return m_configPublicInputTimeout;
	}

	public void _0024th(ControllerId p1, uint p2)
	{
		if (p1 < ControllerId.ControllerId_AttackPlayer0 || (int)p1 >= m_id2Controller.Length)
		{
			return;
		}
		BattleController battleController = m_id2Controller[(int)p1];
		if (battleController != null && battleController.PublicInputTimeout != 0)
		{
			if (battleController.PublicInputTimeout > p2)
			{
				battleController.PublicInputTimeout -= p2;
			}
			else
			{
				battleController.PublicInputTimeout = 0u;
			}
			battleController.ShouldSyncPublicInputTimeout = true;
		}
	}
}
