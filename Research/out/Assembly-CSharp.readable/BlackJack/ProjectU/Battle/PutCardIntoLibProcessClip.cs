using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class PutCardIntoLibProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (!(m_actionProcess is ActionProcessPutCardIntoLib actionProcessPutCardIntoLib))
		{
			Debug.LogError("PutCardIntoLibProcessClip process is null");
			End();
		}
		else if (actionProcessPutCardIntoLib.m_controllerId != Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId)
		{
			End();
		}
		else if (isInstant)
		{
			End();
		}
		else
		{
			Debug.Log("PutCardIntoLibProcessClip Start");
			End();
		}
	}
}
