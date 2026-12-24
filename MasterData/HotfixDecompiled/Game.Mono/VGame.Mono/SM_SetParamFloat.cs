namespace VGame.Mono
{
	public class SM_SetParamFloat : SM_SetParam<float>
	{
		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			((SM_SetParam<float>)(this)).OnStateEnter((Animator)(animator), (stateInfo), (layerIndex));
		}

		protected override void Execute(Animator animator)
		{
			((SM_SetParam<float>)(this)).Execute((Animator)(animator));
			((Animator)(animator)).SetFloat((string)(name), (value));
		}
	}
}
