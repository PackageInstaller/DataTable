using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class MonsterRefinerManaUpdateProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (!(m_actionProcess is ActionProcessMonsterRefinerManaUpdate actionProcessMonsterRefinerManaUpdate))
		{
			Debug.LogError("MonsterRefinerManaUpdateProcessClip process is null");
			End();
		}
		else if (actionProcessMonsterRefinerManaUpdate.m_controllerId != Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId)
		{
			End();
		}
		else if (isInstant)
		{
			End();
		}
		else
		{
			Debug.Log("MonsterRefinerManaUpdateProcessClip Start");
			End();
		}
	}
}
