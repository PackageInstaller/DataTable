using System;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class ImmuneProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (isInstant)
		{
			End();
			return;
		}
		if (!(m_actionProcess is ActionProcessImmune { m_immuneType: var immuneType } actionProcessImmune))
		{
			End();
			return;
		}
		Singleton<EventManager>.Instance._0024WNb<int, int, Action>(EventID.SceneActorImmune, actionProcessImmune.m_owner._0024AFC(), (int)immuneType, null);
		End();
	}
}
