namespace StoryFlowSequencer
{
	public static class StoryFlowSequencerParentManager
	{
		private static bool _isApplicationQuitting;

		public static Func<Transform> GetManagerParentOverwrite { get; set; }

		public static Func<Transform> GetActorParentOverwrite { get; set; }

		static StoryFlowSequencerParentManager()
		{
			Application.quitting += (Action)(new Action(OnApplicationQuitting));
		}

		public static Transform GetManagerParent()
		{
			if (_isApplicationQuitting)
			{
				return null;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (StoryFlowSequencerParentManager.GetManagerParentOverwrite == null)
					{
						return null;
					}
					break;
				case 1:
					return StoryFlowSequencerParentManager.GetManagerParentOverwrite();
				}
				num = 1;
			}
		}

		public static Transform GetActorParent()
		{
			if (_isApplicationQuitting)
			{
				return null;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (StoryFlowSequencerParentManager.GetActorParentOverwrite == null)
					{
						return null;
					}
					break;
				case 1:
					return StoryFlowSequencerParentManager.GetActorParentOverwrite();
				}
				num = 1;
			}
		}

		private static void OnApplicationQuitting()
		{
			_isApplicationQuitting = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}
	}
}
