using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CustomizedFaBaoProviderForBattleImplDefault : ICustomizedFaBaoProviderForBattle
{
	private IEnumerable<BattleType> _0024fKd()
	{
		yield break;
	}

	IEnumerable<BattleType> ICustomizedFaBaoProviderForBattle._0024cLd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fKd
		return this._0024fKd();
	}

	private bool _0024FKd(BattleType p1)
	{
		return false;
	}

	bool ICustomizedFaBaoProviderForBattle._0024CLd(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $FKd
		return this._0024FKd(p1);
	}

	private void _0024gKd(BattleType p1, PlayerTeamBattleFormationInfo p2)
	{
		throw new NotSupportedException();
	}

	void ICustomizedFaBaoProviderForBattle._0024dLd(BattleType p1, PlayerTeamBattleFormationInfo p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gKd
		this._0024gKd(p1, p2);
	}

	private bool _0024GKd(BattleType p1, PlayerTeamBattleFormationInfo p2, out int p3)
	{
		throw new NotSupportedException();
	}

	bool ICustomizedFaBaoProviderForBattle._0024DLd(BattleType p1, PlayerTeamBattleFormationInfo p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $GKd
		return this._0024GKd(p1, p2, out p3);
	}
}
