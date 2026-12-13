using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;

namespace BlackJack.ProjectU.Battle;

public class InnerSkillProcessAdapter : WrapProcessAdapter
{
	private static List<ProcessType> m_exceptList = new List<ProcessType>
	{
		ProcessType.ProcessType_InnerSkillHead,
		ProcessType.ProcessType_SkillHead
	};

	public override ProcessType closeType => ProcessType.ProcessType_InnerSkillTail;

	protected override void OnClose()
	{
		base.OnClose();
		CastSkillProcessAdapter castSkillProcessAdapter = FindChildBlockAdapter(ProcessType.ProcessType_CastSkill, m_exceptList) as CastSkillProcessAdapter;
		ActionProcessInnerSkillHead actionProcessInnerSkillHead = openProcess as ActionProcessInnerSkillHead;
		if (castSkillProcessAdapter != null && actionProcessInnerSkillHead != null)
		{
			castSkillProcessAdapter.overrideCastBuffId = actionProcessInnerSkillHead.m_srcBufId.GetValueOrDefault();
		}
		if (openProcess.m_owner != null && !BattleHelper._0024qUb(openProcess.m_owner._0024AFC()))
		{
			needForceInstant = true;
		}
	}

	protected override ProcessClip OnGetClip()
	{
		if (FindActionProcess<ActionProcessShieldBroken>() != null)
		{
			ParallelProcessClip parallelProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ParallelProcessClip>();
			parallelProcessClip.Add(ActionProcessFactory.CreateProcessClip(openProcess));
			for (int i = 0; i < childList.Count; i++)
			{
				parallelProcessClip.Add(childList.get_Item(i).GetClip());
			}
			parallelProcessClip.Add(ActionProcessFactory.CreateProcessClip(closeProcess));
			return parallelProcessClip;
		}
		return base.OnGetClip();
	}
}
