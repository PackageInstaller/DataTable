using Azur.Gameplay.Core;

namespace Lens.Gameplay.Story;

public class StorySwitchCameraProcess : StoryProcess
{
	private bool m_IsReadyPending;

	public override void OnReset()
	{
		base.OnReset();
		m_IsReadyPending = false;
	}

	protected override void OnStart(VarList args = null)
	{
		m_IsReadyPending = true;
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_IsReadyPending)
		{
			m_IsReadyPending = false;
			state = EStoryProcessState.Ready;
		}
	}

	public void Revert()
	{
		if (!isComplete)
		{
			state = EStoryProcessState.Complete;
		}
	}
}
