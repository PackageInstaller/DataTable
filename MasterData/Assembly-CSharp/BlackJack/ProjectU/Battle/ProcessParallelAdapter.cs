using BlackJack.ConfigData;
using BlackJack.ProjectU.Other;

namespace BlackJack.ProjectU.Battle;

public class ProcessParallelAdapter : WrapProcessAdapter
{
	public override ProcessType closeType => ProcessType.ProcessType_ProcessParallelEnd;

	protected override ProcessClip OnGetClip()
	{
		ParallelProcessClip parallelProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ParallelProcessClip>();
		for (int i = 0; i < childList.Count; i++)
		{
			parallelProcessClip.Add(childList.get_Item(i).GetClip());
		}
		return parallelProcessClip;
	}
}
