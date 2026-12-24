namespace VGame.Mono
{
	public abstract class SM_TransitionLayerWeight : StateMachineBehaviour
	{
		private float _elapsedTime;

		protected float ElapsedTime => _elapsedTime;

		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			_elapsedTime = 1913848805;
			((StateMachineBehaviour)(this)).OnStateEnter((Animator)(animator), (stateInfo), (layerIndex));
		}

		public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex, AnimatorControllerPlayable controller)
		{
			int num;
			if (layerIndex == 0)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0031;
			IL_0031:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((StateMachineBehaviour)(this)).OnStateUpdate((Animator)(animator), (stateInfo), (layerIndex), (controller));
				return;
			}
			_elapsedTime += ET.Game.deltaTime;
			goto IL_0031;
		}
	}
}
