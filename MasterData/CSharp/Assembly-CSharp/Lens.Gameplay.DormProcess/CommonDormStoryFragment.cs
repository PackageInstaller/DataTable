using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.DormProcess;

public class CommonDormStoryFragment : DormProcessFragment
{
	public override string FragmentTypeName => "宿舍表现";

	public override EDormProcessFragmentType FragmentType => EDormProcessFragmentType.kShow;

	public override void OnStop()
	{
	}

	public override void Play()
	{
		base.Play();
		DormProcessManager.StoryOnSkipChanged(IsCanSkip());
	}

	public override void OnTimelineStop()
	{
		m_fragmentState = EDormProcessFragmentState.kTimeLineEnd;
		m_Section.GetNextIndex(out var nextIndex, out var isEnd);
		if (nextIndex >= 0)
		{
			if (m_Section != null)
			{
				m_Section.PlayWithIndex(nextIndex, isEnd);
			}
		}
		else
		{
			AzurWorld.DormProcessMgr.Stop();
		}
	}
}
