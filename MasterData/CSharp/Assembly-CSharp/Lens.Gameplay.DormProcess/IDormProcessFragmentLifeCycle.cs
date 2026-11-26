namespace Lens.Gameplay.DormProcess;

public interface IDormProcessFragmentLifeCycle
{
	void OnFragmentReadyEnd(DormProcessFragment fragment)
	{
	}

	void OnFragmentPreEnd(DormProcessFragment fragment)
	{
	}

	void OnFragmentEnd(DormProcessFragment fragment)
	{
	}

	void OnSetSpeed(float speed)
	{
	}

	void OnPause(bool isPause)
	{
	}
}
