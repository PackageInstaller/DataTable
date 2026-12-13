using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenProviderForBattleImplDefault : ISouShenProviderForBattle
{
	private IEnumerable<BattleType> _0024Zjd()
	{
		return new List<BattleType>();
	}

	IEnumerable<BattleType> ISouShenProviderForBattle._0024Wkd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Zjd
		return this._0024Zjd();
	}

	private bool _0024aJd(BattleType _1)
	{
		return false;
	}

	bool ISouShenProviderForBattle._0024xkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $aJd
		return this._0024aJd(_1);
	}

	private void _0024AJd(BattleType _1, PlayerTeamBattleFormationInfo _1)
	{
		throw new NotSupportedException();
	}

	void ISouShenProviderForBattle._0024Xkd(BattleType _1, PlayerTeamBattleFormationInfo _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $AJd
		this._0024AJd(_1, _1);
	}

	private bool _0024bJd(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1)
	{
		throw new NotSupportedException();
	}

	bool ISouShenProviderForBattle._0024ykd(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $bJd
		return this._0024bJd(_1, _1, out _1);
	}

	private bool _0024BJd(BattleType _1)
	{
		return false;
	}

	bool ISouShenProviderForBattle._0024Ykd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $BJd
		return this._0024BJd(_1);
	}

	private void _0024cJd(BattleType _1, PlayerTeamBattleFormationInfo _1)
	{
		throw new NotSupportedException();
	}

	void ISouShenProviderForBattle._0024zkd(BattleType _1, PlayerTeamBattleFormationInfo _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $cJd
		this._0024cJd(_1, _1);
	}

	private bool _0024CJd(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1)
	{
		throw new NotSupportedException();
	}

	bool ISouShenProviderForBattle._0024Zkd(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $CJd
		return this._0024CJd(_1, _1, out _1);
	}
}
