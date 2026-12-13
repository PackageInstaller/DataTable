using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;

namespace BlackJack.ProjectU.Battle;

public class SkillStageAdapter : WrapProcessAdapter
{
	public override ProcessType closeType => ProcessType.ProcessType_SkillStageEnd;

	public int m_skillId => ((ActionProcessSkillStageBegin)m_openProcess).m_skillId;

	public int m_skillStage => ((ActionProcessSkillStageBegin)m_openProcess).m_stage;

	protected override ProcessClip OnGetClip()
	{
		SequenceProcessClip sequenceProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<SequenceProcessClip>();
		sequenceProcessClip.Add(ActionProcessFactory.CreateProcessClip(openProcess));
		for (int i = 0; i < childList.Count; i++)
		{
			sequenceProcessClip.Add(childList.get_Item(i).GetClip());
		}
		sequenceProcessClip.Add(ActionProcessFactory.CreateProcessClip(closeProcess));
		return sequenceProcessClip;
	}
}
