using Framework.Helper;
using Framework.Signal;
using GameLogic;
using UnityEngine;

public class WinAnimEvents : MonoBehaviour
{
	public void Effect_ZhanDouShengLi()
	{
		Singleton<SignalManager>.Get().Find<Signal_AnimEvent_PlayCombatWinLabelEffect>()?.Invoke();
	}
}
