using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompFormationSetupPVPSouShenCard(IBattleCompOwner _1, List<PlayerTeamBattleFormationInfo> _1, uint _1) : BattleCompFormationSetupSouShenCard(_1, _1, _1), IBattleCompFormationSetupBase, IBattleCompBase, IBattleFormationSetupBase
{
	private List<ControllerId> _0024ss = new List<ControllerId>();

	private DateTime _0024Ss = DateTime.MinValue;

	private DateTime _0024ts = DateTime.MinValue;

	private int _0024Ts;

	private bool _0024us;

	private IBattleCompFightBase _0024Us;

	public override bool _0024BDC()
	{
		if (!base._0024BDC())
		{
			return false;
		}
		m_confirmTimeout = (uint)((ConfigDataSouShenPVPConstInfo.ConstValue.FormationTimeout + ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_MockActorActionTimeOut)) * 1000);
		return true;
	}

	public override bool _0024iUC()
	{
		if (!base._0024iUC())
		{
			return false;
		}
		_0024ss.AddRange(m_controllerId2UserId.Keys);
		_0024Us = m_owner._0024TCd();
		return true;
	}

	public override void _0024CDC(uint _1)
	{
		if (m_compBasicCtx._0024eDC())
		{
			return;
		}
		if (_0024us)
		{
			_0024us = false;
			foreach (PlayerTeamBattleFormationInfo playerInitFormation in m_playerInitFormations)
			{
				if (!playerInitFormation.IsRealPlayer)
				{
					_0024VnA(playerInitFormation.m_controllerId);
				}
			}
		}
		if (_0024Ts > 0)
		{
			_0024Ts -= (int)_1;
			if (_0024Ts <= 0)
			{
				switch (_0024ss.Count)
				{
				case 2:
					_0024Us._0024jZC(6026);
					break;
				case 1:
				{
					ControllerId controllerId = _0024ss.get_Item(0);
					_0024VnA(controllerId);
					break;
				}
				}
			}
		}
		if (_0024wxC())
		{
			base._0024CDC(_1);
		}
	}

	private void _0024VnA(ControllerId _1)
	{
		_0024rMA(_1);
	}

	protected override void _0024QxC(BattleTeamPlayer _1)
	{
		_0024JMA(_1);
	}

	public new bool _0024VxC(ControllerId _1, long _1, out int _1)
	{
		_1 = 0;
		int num = _0024ss.IndexOf(_1);
		if (num != -1)
		{
			_0024ss.RemoveAt(num);
			if (_1 > 0)
			{
				_0024Ss = new DateTime(_1);
			}
			else
			{
				_0024Ss = DateTime.Now;
			}
		}
		if (_0024wxC())
		{
			_0024qMA();
		}
		return true;
	}

	public override bool _0024wxC()
	{
		return !_0024ss.Any();
	}

	public new long _0024aXC()
	{
		if (m_owner is BattleBase && _0024Ss != DateTime.MinValue)
		{
			return _0024Ss.Ticks;
		}
		return DateTime.Now.Ticks;
	}

	public override DateTime _0024AXC()
	{
		return _0024ts;
	}

	public new List<ControllerId> _0024WxC()
	{
		return _0024ss;
	}

	public override bool _0024DXC(ControllerId _1, List<int> _1, long _1, out int _1)
	{
		if (!base._0024DXC(_1, _1, _1, out _1))
		{
			return false;
		}
		if (_1 > 0)
		{
			_0024ts = new DateTime(_1);
		}
		else
		{
			_0024ts = DateTime.Now;
		}
		return true;
	}
}
