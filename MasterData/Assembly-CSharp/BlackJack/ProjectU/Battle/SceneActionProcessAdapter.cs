using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;

namespace BlackJack.ProjectU.Battle;

public class SceneActionProcessAdapter : WrapProcessAdapter
{
	public override ProcessType closeType => ProcessType.ProcessType_SceneActionEnd;

	protected override ProcessClip OnGetClip()
	{
		ActionProcessSceneActionBegin begin = openProcess as ActionProcessSceneActionBegin;
		if (begin == null || !begin.m_bigBloodBossId.HasValue)
		{
			return base.OnGetClip();
		}
		SequenceProcessClip sequenceProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<SequenceProcessClip>();
		sequenceProcessClip.Add(CallbackProcessClip.Create(() =>
		{
			battleInstance._0024TwA(begin.m_bigBloodBossId.Value);
		}));
		sequenceProcessClip.Add(base.OnGetClip());
		return sequenceProcessClip;
	}
}
