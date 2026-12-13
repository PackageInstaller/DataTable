using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;

namespace BlackJack.ProjectU.Battle;

public class BufTriggerAnnounceGroupProcessAdapter : WrapProcessAdapter
{
	private List<KeyValuePair<int, SequenceProcessClip>> m_actorMap = new List<KeyValuePair<int, SequenceProcessClip>>();

	public override ProcessType closeType => ProcessType.ProcessType_BufTriggerAnnounceGroupEnd;

	protected override ProcessClip OnGetClip()
	{
		SequenceProcessClip sequenceProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<SequenceProcessClip>();
		sequenceProcessClip.Add(ActionProcessFactory.CreateProcessClip(openProcess));
		ParallelProcessClip parallelProcessClip = null;
		m_actorMap.Clear();
		for (int i = 0; i < childList.Count; i++)
		{
			ProcessAdapter processAdapter = childList.get_Item(i);
			int actorId = GetActorId(processAdapter);
			if (actorId > 0)
			{
				if (parallelProcessClip == null)
				{
					parallelProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ParallelProcessClip>();
				}
				GetSequence(actorId, parallelProcessClip).Add(processAdapter.GetClip());
				continue;
			}
			if (parallelProcessClip != null)
			{
				sequenceProcessClip.Add(parallelProcessClip);
				parallelProcessClip = null;
				m_actorMap.Clear();
			}
			sequenceProcessClip.Add(processAdapter.GetClip());
		}
		if (parallelProcessClip != null)
		{
			sequenceProcessClip.Add(parallelProcessClip);
		}
		m_actorMap.Clear();
		sequenceProcessClip.Add(ActionProcessFactory.CreateProcessClip(closeProcess));
		return sequenceProcessClip;
	}

	private SequenceProcessClip GetSequence(int _1, ParallelProcessClip _1)
	{
		foreach (KeyValuePair<int, SequenceProcessClip> item in m_actorMap)
		{
			if (item.Key == _1)
			{
				return item.Value;
			}
		}
		SequenceProcessClip sequenceProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<SequenceProcessClip>();
		_1.Add(sequenceProcessClip);
		m_actorMap.Add(new KeyValuePair<int, SequenceProcessClip>(_1, sequenceProcessClip));
		return sequenceProcessClip;
	}

	private int GetActorId(ProcessAdapter _1)
	{
		if (_1 is InnerSkillProcessAdapter { openProcess: not null } innerSkillProcessAdapter && innerSkillProcessAdapter.openProcess.m_owner != null)
		{
			return innerSkillProcessAdapter.openProcess.m_owner._0024EbC();
		}
		if (!(_1 is BlockProcessAdapter blockProcessAdapter) || !blockProcessAdapter.IsAllSameActor())
		{
			return -1;
		}
		for (int i = 0; i < blockProcessAdapter.processList.Count; i++)
		{
			BattleActorBase owner = blockProcessAdapter.processList.get_Item(i).m_owner;
			if (owner != null)
			{
				return owner._0024EbC();
			}
		}
		return -1;
	}
}
