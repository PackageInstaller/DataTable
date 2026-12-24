namespace StoryFlowSys
{
	public interface IStoryFlowActorComponent
	{
		void OnActorSleep();

		void OnActorWake();

		void OnActorSessionEnd();
	}
}
