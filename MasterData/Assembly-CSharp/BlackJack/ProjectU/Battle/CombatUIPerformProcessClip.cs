using System;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;

namespace BlackJack.ProjectU.Battle;

public class CombatUIPerformProcessClip : ProcessClip
{
	public ActionProcess actionProcess;

	public bool needWaitEnd;

	public override bool canStart => !isInstant;

	public static CombatUIPerformProcessClip Create(ActionProcess p1, bool p2 = true)
	{
		CombatUIPerformProcessClip combatUIPerformProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<CombatUIPerformProcessClip>();
		combatUIPerformProcessClip.actionProcess = p1;
		combatUIPerformProcessClip.needWaitEnd = p2;
		return combatUIPerformProcessClip;
	}

	protected override void OnStartClip()
	{
		Singleton<EventManager>.Instance._0024cOb<ActionProcess, Action>(EventID.CombatUIShowDetail, actionProcess, End);
	}
}
