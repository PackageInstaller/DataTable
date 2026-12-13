using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenProviderForBattleImplDefault : ISouShenProviderForBattle
{
	private IEnumerable<BattleType> _0024XEd()
	{
		return new List<BattleType>();
	}

	IEnumerable<BattleType> ISouShenProviderForBattle._0024uFd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $XEd
		return this._0024XEd();
	}

	private bool _0024yEd(BattleType _1)
	{
		return false;
	}

	bool ISouShenProviderForBattle._0024UFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $yEd
		return this._0024yEd(_1);
	}

	private void _0024YEd(BattleType _1, PlayerTeamBattleFormationInfo _1)
	{
		throw new NotSupportedException();
	}

	void ISouShenProviderForBattle._0024vFd(BattleType _1, PlayerTeamBattleFormationInfo _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $YEd
		this._0024YEd(_1, _1);
	}

	private bool _0024zEd(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1)
	{
		throw new NotSupportedException();
	}

	bool ISouShenProviderForBattle._0024VFd(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $zEd
		return this._0024zEd(_1, _1, out _1);
	}

	private bool _0024ZEd(BattleType _1)
	{
		return false;
	}

	bool ISouShenProviderForBattle._0024wFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ZEd
		return this._0024ZEd(_1);
	}

	private void _0024afd(BattleType _1, PlayerTeamBattleFormationInfo _1)
	{
		throw new NotSupportedException();
	}

	void ISouShenProviderForBattle._0024WFd(BattleType _1, PlayerTeamBattleFormationInfo _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $afd
		this._0024afd(_1, _1);
	}

	private bool _0024Afd(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1)
	{
		throw new NotSupportedException();
	}

	bool ISouShenProviderForBattle._0024xFd(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Afd
		return this._0024Afd(_1, _1, out _1);
	}
}
