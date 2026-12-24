namespace VGame.Mono
{
	public class SM_SetParamBool : SM_SetParam<bool>
	{
		protected override void Execute(Animator animator)
		{
			((SM_SetParam<bool>)(this)).Execute((Animator)(animator));
			((Animator)(animator)).SetBool((string)(name), ((value ? ((byte)1) : ((byte)0))) != 0);
		}
	}
}
