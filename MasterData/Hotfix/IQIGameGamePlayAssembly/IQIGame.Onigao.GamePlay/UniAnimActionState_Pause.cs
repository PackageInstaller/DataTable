namespace IQIGame.Onigao.GamePlay;

public class UniAnimActionState_Pause : UniAnimActionFsmBaseState
{
	public override EUniAnimActionState stateId => EUniAnimActionState.Pause;

	public UniAnimActionState_Pause(UniAnim uniAnim)
		: base(uniAnim)
	{
	}
}
