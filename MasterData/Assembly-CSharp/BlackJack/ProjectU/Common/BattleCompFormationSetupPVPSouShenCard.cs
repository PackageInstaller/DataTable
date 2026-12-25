using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompFormationSetupPVPSouShenCard(IBattleCompOwner p1, List<PlayerTeamBattleFormationInfo> p2, uint p3) : BattleCompFormationSetupSouShenCard(p1, p2, p3), IBattleCompFormationSetupBase, IBattleCompBase, IBattleFormationSetupBase
{
	private List<ControllerId> _0024cS = new List<ControllerId>();

	private DateTime _0024CS = DateTime.MinValue;

	private DateTime _0024dS = DateTime.MinValue;

	private int _0024DS;

	private bool _0024eS;

	private IBattleCompFightBase _0024ES;

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		m_confirmTimeout = (uint)((ConfigDataSouShenPVPConstInfo.ConstValue.FormationTimeout + ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_MockActorActionTimeOut)) * 1000);
		return true;
	}

	public override bool _0024IVC()
	{
		if (!base._0024IVC())
		{
			return false;
		}
		_0024cS.AddRange(m_controllerId2UserId.Keys);
		_0024ES = m_owner._0024VDd();
		return true;
	}

	public override void _0024XeC(uint p1)
	{
		if (m_compBasicCtx._0024zeC())
		{
			return;
		}
		if (_0024eS)
		{
			_0024eS = false;
			foreach (PlayerTeamBattleFormationInfo playerInitFormation in m_playerInitFormations)
			{
				if (!playerInitFormation.IsRealPlayer)
				{
					_0024LNA(playerInitFormation.m_controllerId);
				}
			}
		}
		if (_0024DS > 0)
		{
			_0024DS -= (int)p1;
			if (_0024DS <= 0)
			{
				switch (_0024cS.Count)
				{
				case 2:
					_0024ES._0024kAd(6026);
					break;
				case 1:
				{
					ControllerId p2 = _0024cS.get_Item(0);
					_0024LNA(p2);
					break;
				}
				}
			}
		}
		if (_0024WyC())
		{
			base._0024XeC(p1);
		}
	}

	private void _0024LNA(ControllerId p1)
	{
		_0024hnA(p1);
	}

	protected override void _0024ryC(BattleTeamPlayer p1)
	{
		_0024ZMA(p1);
	}

	public new bool _0024wyC(ControllerId p1, long p2, out int p3)
	{
		p3 = 0;
		int num = _0024cS.IndexOf(p1);
		if (num != -1)
		{
			_0024cS.RemoveAt(num);
			if (p2 > 0)
			{
				_0024CS = new DateTime(p2);
			}
			else
			{
				_0024CS = DateTime.Now;
			}
		}
		if (_0024WyC())
		{
			_0024gnA();
		}
		return true;
	}

	public override bool _0024WyC()
	{
		return !_0024cS.Any();
	}

	public new long _0024AYC()
	{
		if (m_owner is BattleBase && _0024CS != DateTime.MinValue)
		{
			return _0024CS.Ticks;
		}
		return DateTime.Now.Ticks;
	}

	public override DateTime _0024bYC()
	{
		return _0024dS;
	}

	public new List<ControllerId> _0024xyC()
	{
		return _0024cS;
	}

	public override bool _0024eYC(ControllerId p1, List<int> p2, long p3, out int p4)
	{
		if (!base._0024eYC(p1, p2, p3, out p4))
		{
			return false;
		}
		if (p3 > 0)
		{
			_0024dS = new DateTime(p3);
		}
		else
		{
			_0024dS = DateTime.Now;
		}
		return true;
	}
}
