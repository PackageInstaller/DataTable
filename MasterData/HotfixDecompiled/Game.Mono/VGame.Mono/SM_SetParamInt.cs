namespace VGame.Mono
{
	public class SM_SetParamInt : SM_SetParam<int>
	{
		protected override void Execute(Animator animator)
		{
			((SM_SetParam<int>)(this)).Execute((Animator)(animator));
			((Animator)(animator)).SetInteger((string)(name), (value));
		}
	}
}
