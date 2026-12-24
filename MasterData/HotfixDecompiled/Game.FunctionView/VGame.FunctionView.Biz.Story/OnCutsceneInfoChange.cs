namespace VGame.FunctionView.Biz.Story
{
	[Event(SceneType.Client)]
	public class OnCutsceneInfoChange : AAsyncEvent<Evt_OnCutsceneInfoChange>
	{
		protected override ETTask Run(Scene scene, Evt_OnCutsceneInfoChange evt)
		{
			int num = 1;
			StoryComponent storyComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ETTask.CompletedTask;
				case 2:
					((StoryComponent)(storyComponent)).ChangeCurCutsceneInfo((string)(evt.cutsceneName), ((evt.isAdd ? ((byte)1) : ((byte)0))) != 0);
					return ETTask.CompletedTask;
				}
				Log.LogInfo((string)("[Story] 剧情资源刷新-cutscene {0} isadd {1}"), (string)(evt.cutsceneName), ((evt.isAdd ? ((byte)1) : ((byte)0))) != 0);
				storyComponent = ((Entity)(((Entity)(scene)).ClientScene())).GetComponent<StoryComponent>();
				num = ((storyComponent == null) ? 0 : 2);
			}
		}
	}
}
