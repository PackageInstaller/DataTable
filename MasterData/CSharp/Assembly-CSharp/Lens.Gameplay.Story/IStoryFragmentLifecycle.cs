namespace Lens.Gameplay.Story;

public interface IStoryFragmentLifecycle
{
	void OnFragmentReadyEnd(StoryFragment fragment)
	{
	}

	void OnFragmentPreEnd(StoryFragment fragment)
	{
	}

	void OnFragmentEnd(StoryFragment fragment)
	{
	}

	void OnSetSpeed(float speed)
	{
	}

	void OnPause(bool isPause)
	{
	}
}
