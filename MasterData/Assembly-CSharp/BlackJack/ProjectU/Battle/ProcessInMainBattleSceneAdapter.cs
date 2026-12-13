using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;

namespace BlackJack.ProjectU.Battle;

public class ProcessInMainBattleSceneAdapter : BlockProcessAdapter
{
	private Queue<ActionProcessTeleport> m_teleports;

	private HashSet<ActionProcess> m_isUsedProcesses;

	protected override void OnInit()
	{
		base.OnInit();
		foreach (ActionProcess process in m_processList)
		{
			if (process is ActionProcessTeleport item)
			{
				if (m_teleports == null)
				{
					m_teleports = new Queue<ActionProcessTeleport>();
				}
				m_teleports.Enqueue(item);
			}
		}
	}

	protected override ProcessClip OnGetClip()
	{
		SequenceProcessClip sequenceProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<SequenceProcessClip>();
		bool flag = !BattleStaticVar.isSkippingBattlePerformance;
		foreach (ActionProcess process in m_processList)
		{
			if (m_isUsedProcesses != null && m_isUsedProcesses.Contains(process))
			{
				continue;
			}
			ProcessClip processClip = ActionProcessFactory.CreateProcessClip(process);
			sequenceProcessClip.Add(processClip);
			if (flag && processClip is PlayDramaProcessClip playDramaProcessClip && !m_teleports.IsNullOrEmpty())
			{
				ActionProcessTeleport actionProcessTeleport = m_teleports.Dequeue();
				playDramaProcessClip.m_grid2D = actionProcessTeleport.m_destLocation;
				if (m_isUsedProcesses == null)
				{
					m_isUsedProcesses = new HashSet<ActionProcess>();
				}
				m_isUsedProcesses.Add(actionProcessTeleport);
			}
		}
		return sequenceProcessClip;
	}
}
