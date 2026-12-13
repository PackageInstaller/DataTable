using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompFormationSetupPVPSouShenCard(IBattleCompOwner _1, List<PlayerTeamBattleFormationInfo> _1, uint _1) : BattleCompFormationSetupSouShenCard(_1, _1, _1), IBattleCompFormationSetupBase, IBattleCompBase, IBattleFormationSetupBase
{
	private List<ControllerId> _0024os = new List<ControllerId>();

	private DateTime _0024Os = DateTime.MinValue;

	private DateTime _0024ps = DateTime.MinValue;

	private int _0024Ps;

	private bool _0024qs;

	private IBattleCompFightBase _0024Qs;

	public override bool _0024Fzc()
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		m_confirmTimeout = (uint)((ConfigDataSouShenPVPConstInfo.ConstValue.FormationTimeout + ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_MockActorActionTimeOut)) * 1000);
		return true;
	}

	public override bool _0024FqC()
	{
		if (!base._0024FqC())
		{
			return false;
		}
		_0024os.AddRange(m_controllerId2UserId.Keys);
		_0024Qs = m_owner._0024RyC();
		return true;
	}

	public override void _0024Gzc(uint _1)
	{
		if (m_compBasicCtx._0024izc())
		{
			return;
		}
		if (_0024qs)
		{
			_0024qs = false;
			foreach (PlayerTeamBattleFormationInfo playerInitFormation in m_playerInitFormations)
			{
				if (!playerInitFormation.IsRealPlayer)
				{
					_0024rnA(playerInitFormation.m_controllerId);
				}
			}
		}
		if (_0024Ps > 0)
		{
			_0024Ps -= (int)_1;
			if (_0024Ps <= 0)
			{
				switch (_0024os.Count)
				{
				case 2:
					_0024Qs._0024hvC(6026);
					break;
				case 1:
				{
					ControllerId controllerId = _0024os.get_Item(0);
					_0024rnA(controllerId);
					break;
				}
				}
			}
		}
		if (_0024TSC())
		{
			base._0024Gzc(_1);
		}
	}

	private void _0024rnA(ControllerId _1)
	{
		_0024MMA(_1);
	}

	protected override void _0024oSC(BattleTeamPlayer _1)
	{
		_0024fMA(_1);
	}

	public new bool _0024tSC(ControllerId _1, long _1, out int _1)
	{
		_1 = 0;
		int num = _0024os.IndexOf(_1);
		if (num != -1)
		{
			_0024os.RemoveAt(num);
			if (_1 > 0)
			{
				_0024Os = new DateTime(_1);
			}
			else
			{
				_0024Os = DateTime.Now;
			}
		}
		if (_0024TSC())
		{
			_0024LMA();
		}
		return true;
	}

	public override bool _0024TSC()
	{
		return !_0024os.Any();
	}

	public new long _0024XSC()
	{
		if (m_owner is BattleBase && _0024Os != DateTime.MinValue)
		{
			return _0024Os.Ticks;
		}
		return DateTime.Now.Ticks;
	}

	public override DateTime _0024ySC()
	{
		return _0024ps;
	}

	public new List<ControllerId> _0024uSC()
	{
		return _0024os;
	}

	public override bool _0024btC(ControllerId _1, List<int> _1, long _1, out int _1)
	{
		if (!base._0024btC(_1, _1, _1, out _1))
		{
			return false;
		}
		if (_1 > 0)
		{
			_0024ps = new DateTime(_1);
		}
		else
		{
			_0024ps = DateTime.Now;
		}
		return true;
	}
}
