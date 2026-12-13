using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CustomizedFaBaoProviderForBattleImplDefault : ICustomizedFaBaoProviderForBattle
{
	private IEnumerable<BattleType> _0024dJd()
	{
		yield break;
	}

	IEnumerable<BattleType> ICustomizedFaBaoProviderForBattle._0024aKd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $dJd
		return this._0024dJd();
	}

	private bool _0024DJd(BattleType _1)
	{
		return false;
	}

	bool ICustomizedFaBaoProviderForBattle._0024AKd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $DJd
		return this._0024DJd(_1);
	}

	private void _0024eJd(BattleType _1, PlayerTeamBattleFormationInfo _1)
	{
		throw new NotSupportedException();
	}

	void ICustomizedFaBaoProviderForBattle._0024bKd(BattleType _1, PlayerTeamBattleFormationInfo _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $eJd
		this._0024eJd(_1, _1);
	}

	private bool _0024EJd(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1)
	{
		throw new NotSupportedException();
	}

	bool ICustomizedFaBaoProviderForBattle._0024BKd(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $EJd
		return this._0024EJd(_1, _1, out _1);
	}
}
