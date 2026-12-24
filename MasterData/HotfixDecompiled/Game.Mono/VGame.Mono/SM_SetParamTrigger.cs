namespace VGame.Mono
{
	public class SM_SetParamTrigger : SM_SetParam<bool>
	{
		protected override void Execute(Animator animator)
		{
			((SM_SetParam<bool>)(this)).Execute((Animator)(animator));
			((Animator)(animator)).SetTrigger((string)(name));
		}
	}
}
