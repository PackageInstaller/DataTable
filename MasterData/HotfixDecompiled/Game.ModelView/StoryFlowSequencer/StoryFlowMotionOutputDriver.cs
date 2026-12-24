namespace StoryFlowSequencer
{
	internal sealed class StoryFlowMotionOutputDriver : MonoBehaviour
	{
		private StoryFlowTransformRuntime _runtime;

		private Animator _animator;

		public void Bind(StoryFlowTransformRuntime runtime, Animator animator)
		{
			_runtime = runtime;
			_animator = animator;
		}

		public void Unbind(StoryFlowTransformRuntime runtime)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_runtime == runtime)
					{
						break;
					}
					return;
				case 1:
					_runtime = null;
					_animator = null;
					return;
				}
				num = 1;
			}
		}

		private void OnAnimatorMove()
		{
			int num = 0;
			StoryFlowTransformRuntime storyFlowTransformRuntime = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((StoryFlowTransformRuntime)(storyFlowTransformRuntime)).HandleAnimatorMove((Animator)(_animator));
					return;
				}
				StoryFlowTransformRuntime runtime = _runtime;
				if (runtime == null)
				{
					storyFlowTransformRuntime = runtime;
					num = 2;
				}
				else
				{
					storyFlowTransformRuntime = runtime;
					num = 1;
				}
			}
		}
	}
}
