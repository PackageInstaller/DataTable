using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CustomizedFaBaoProviderForBattleImplDefault : ICustomizedFaBaoProviderForBattle
{
	private IEnumerable<BattleType> _0024bfd()
	{
		yield break;
	}

	IEnumerable<BattleType> ICustomizedFaBaoProviderForBattle._0024XFd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $bfd
		return this._0024bfd();
	}

	private bool _0024Bfd(BattleType _1)
	{
		return false;
	}

	bool ICustomizedFaBaoProviderForBattle._0024yFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Bfd
		return this._0024Bfd(_1);
	}

	private void _0024cfd(BattleType _1, PlayerTeamBattleFormationInfo _1)
	{
		throw new NotSupportedException();
	}

	void ICustomizedFaBaoProviderForBattle._0024YFd(BattleType _1, PlayerTeamBattleFormationInfo _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $cfd
		this._0024cfd(_1, _1);
	}

	private bool _0024Cfd(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1)
	{
		throw new NotSupportedException();
	}

	bool ICustomizedFaBaoProviderForBattle._0024zFd(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Cfd
		return this._0024Cfd(_1, _1, out _1);
	}
}
