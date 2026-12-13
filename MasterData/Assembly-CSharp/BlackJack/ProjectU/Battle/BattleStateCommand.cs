using System;

namespace BlackJack.ProjectU.Battle;

public class BattleStateCommand
{
	public EBattleStateType stateType;

	public EBattleStateCommandType cmdType;

	public Action<BattleStateBase> actionOnEnd;

	public object[] prms;
}
