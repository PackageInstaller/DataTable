using System;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class BattleActorPropSnapshotActionClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (isInstant)
		{
			End();
			return;
		}
		Singleton<EventManager>.Instance._0024wNb<ActionProcess, Action>(EventID.CombatUIShowDetail, m_actionProcess, null);
		End();
	}
}
