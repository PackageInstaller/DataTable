namespace StoryFlowSequencer
{
	public static class StoryFlowHandheldInstanceHook
	{
		public delegate void OnCreatedDelegate(GameObject actor, GameObject instance);

		public static OnCreatedDelegate OnCreatedOverwrite;

		public static void NotifyCreated(GameObject actor, GameObject instance)
		{
			switch (0)
			{
			}
			OnCreatedDelegate onCreatedOverwrite = OnCreatedOverwrite;
			if (onCreatedOverwrite == null)
			{
				return;
			}
			try
			{
				switch (0)
				{
				}
				onCreatedOverwrite(actor, instance);
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception ex2 = ex;
				StoryFlowSequencerDebug.LogError((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("[Handheld] 手持物实例创建回调失败："), (Exception)(ex2))), (UnityEngine.Object)(instance));
			}
		}
	}
}
