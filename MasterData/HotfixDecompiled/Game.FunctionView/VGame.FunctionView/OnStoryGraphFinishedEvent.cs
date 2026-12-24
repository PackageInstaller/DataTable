namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class OnStoryGraphFinishedEvent : AEvent<Evt_OnStoryGraphFinished>
	{
		protected override void Run(Scene scene, Evt_OnStoryGraphFinished argv)
		{
			StoryComponent storyComponent = default;
			Story story = default;
						goto __obf_state_235_default;
			__obf_state_235_default:
				Log.LogInfo((string)("OnStoryGraphFinishedEvent storyID={0}"), (argv.StoryID));
				storyComponent = ((Entity)(scene)).GetComponent<StoryComponent>();
				if (storyComponent == null)
				{
					return;
				}
				goto __obf_state_235_1;
			__obf_state_235_2:
				if (!((Story)(story)).isPhoneStory)
				{
					goto __obf_state_235_3;
				}
				return;
			__obf_state_235_3:
				((SkipMgr)(YIUIFramework.Singleton<SkipMgr>.Inst)).CloseSkip();
				return;
			__obf_state_235_1:
				((StoryComponent)(storyComponent)).OnStoryFinish((argv.StoryID), ((argv.Success ? ((byte)1) : ((byte)0))) != 0);
				story = ((StoryComponent)(storyComponent)).GetStory((argv.StoryID));
				if (story != null && story != null)
				{
					goto __obf_state_235_2;
				}
				return;


		}
	}
}
