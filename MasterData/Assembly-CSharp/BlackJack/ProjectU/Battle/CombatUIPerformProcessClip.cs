using System;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;

namespace BlackJack.ProjectU.Battle;

public class CombatUIPerformProcessClip : ProcessClip
{
	public ActionProcess actionProcess;

	public bool needWaitEnd;

	public override bool canStart => !isInstant;

	public static CombatUIPerformProcessClip Create(ActionProcess _1, bool _1 = true)
	{
		CombatUIPerformProcessClip combatUIPerformProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<CombatUIPerformProcessClip>();
		combatUIPerformProcessClip.actionProcess = _1;
		combatUIPerformProcessClip.needWaitEnd = _1;
		return combatUIPerformProcessClip;
	}

	protected override void OnStartClip()
	{
		Singleton<EventManager>.Instance._0024SNb<ActionProcess, Action>(EventID.CombatUIShowDetail, actionProcess, End);
	}
}
