using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenProviderForBattleImplDefault : ISouShenProviderForBattle
{
	private IEnumerable<BattleType> _0024BKd()
	{
		return new List<BattleType>();
	}

	IEnumerable<BattleType> ISouShenProviderForBattle._0024Yld()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $BKd
		return this._0024BKd();
	}

	private bool _0024cKd(BattleType p1)
	{
		return false;
	}

	bool ISouShenProviderForBattle._0024zld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $cKd
		return this._0024cKd(p1);
	}

	private void _0024CKd(BattleType p1, PlayerTeamBattleFormationInfo p2)
	{
		throw new NotSupportedException();
	}

	void ISouShenProviderForBattle._0024Zld(BattleType p1, PlayerTeamBattleFormationInfo p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $CKd
		this._0024CKd(p1, p2);
	}

	private bool _0024dKd(BattleType p1, PlayerTeamBattleFormationInfo p2, out int p3)
	{
		throw new NotSupportedException();
	}

	bool ISouShenProviderForBattle._0024aLd(BattleType p1, PlayerTeamBattleFormationInfo p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $dKd
		return this._0024dKd(p1, p2, out p3);
	}

	private bool _0024DKd(BattleType p1)
	{
		return false;
	}

	bool ISouShenProviderForBattle._0024ALd(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $DKd
		return this._0024DKd(p1);
	}

	private void _0024eKd(BattleType p1, PlayerTeamBattleFormationInfo p2)
	{
		throw new NotSupportedException();
	}

	void ISouShenProviderForBattle._0024bLd(BattleType p1, PlayerTeamBattleFormationInfo p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $eKd
		this._0024eKd(p1, p2);
	}

	private bool _0024EKd(BattleType p1, PlayerTeamBattleFormationInfo p2, out int p3)
	{
		throw new NotSupportedException();
	}

	bool ISouShenProviderForBattle._0024BLd(BattleType p1, PlayerTeamBattleFormationInfo p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $EKd
		return this._0024EKd(p1, p2, out p3);
	}
}
