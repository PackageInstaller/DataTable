namespace Slate
{
	public interface IStoryAwakePreload
	{
		bool NeedStoryAwakePreLoad { get; }

		ETTask StoryAwakePreLoad();
	}
}
