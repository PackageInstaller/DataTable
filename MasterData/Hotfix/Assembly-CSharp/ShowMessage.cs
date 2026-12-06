using Framework.Helper;
using Framework.Signal;
using GameLogic;
using UnityEngine;

public class ShowMessage : StateMachineBehaviour
{
	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (stateInfo.IsName("HideGachaPage"))
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_MessageTip_EnableOverlayMessage>()?.Invoke(enabled: false);
		}
		else if (stateInfo.IsName("ShowGachaPage"))
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_MessageTip_EnableOverlayMessage>()?.Invoke(enabled: true);
		}
	}
}
