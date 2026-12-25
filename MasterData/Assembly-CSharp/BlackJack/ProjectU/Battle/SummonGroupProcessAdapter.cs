using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class SummonGroupProcessAdapter : WrapProcessAdapter
{
	public override ProcessType closeType => ProcessType.ProcessType_SummonGroupEnd;

	protected override ProcessClip OnGetClip()
	{
		if ((openProcess as ActionProcessSummonGroupStart).m_focusCamera)
		{
			SequenceProcessClip sequenceProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<SequenceProcessClip>();
			for (int i = 0; i < childList.Count; i++)
			{
				if (childList.get_Item(i) is WrapProcessAdapter wrapProcessAdapter)
				{
					ActionProcessSummon actionProcessSummon = wrapProcessAdapter.FindActionProcess<ActionProcessSummon>();
					if (actionProcessSummon != null)
					{
						CameraFocusPosProcessClip cameraFocusPosProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<CameraFocusPosProcessClip>();
						cameraFocusPosProcessClip.lookAtPos = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(actionProcessSummon.m_actor._0024GGC());
						sequenceProcessClip.Add(cameraFocusPosProcessClip);
					}
				}
				sequenceProcessClip.Add(childList.get_Item(i).GetClip());
			}
			return sequenceProcessClip;
		}
		ParallelProcessClip parallelProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ParallelProcessClip>();
		for (int j = 0; j < childList.Count; j++)
		{
			parallelProcessClip.Add(childList.get_Item(j).GetClip());
		}
		return parallelProcessClip;
	}
}
