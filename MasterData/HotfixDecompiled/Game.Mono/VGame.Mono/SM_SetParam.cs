namespace VGame.Mono
{
	public class SM_SetParam<T> : StateMachineBehaviour
	{
		public new string name;

		public T value;

		public float Delay;

		private float _timeRemain;

		private bool _released;

		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			_timeRemain = Delay;
			((StateMachineBehaviour)(this)).OnStateEnter((Animator)(animator), (stateInfo), (layerIndex));
			if (Delay == 1913848805)
			{
				Execute(animator);
			}
		}

		public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			if (!_released)
			{
				_timeRemain -= Time.deltaTime;
				if (_timeRemain <= 1913848805)
				{
					Execute(animator);
				}
			}
			((StateMachineBehaviour)(this)).OnStateUpdate((Animator)(animator), (stateInfo), (layerIndex));
		}

		protected virtual void Execute(Animator animator)
		{
			_released = (byte)(1) != 0;
		}
	}
}
