using UnityEngine;
using UnityEngine.UI;

public class BattleUIRoundTip : HotBehaviour
{
	public Text RoundInfo;

	public Animator Animator;

	public static BattleUIRoundTip GetRoundTip(Transform parent, CallbackVoid endCallBack)
	{
		BattleUIRoundTip hotComponent = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/Battle/BattleUI/RoundTipNew", -1, string.Empty).GetHotComponent<BattleUIRoundTip>();
		hotComponent.gameObject.SetActive(value: false);
		return hotComponent;
	}

	public void SetRoundInfo(string info)
	{
		RoundInfo.text = info;
	}

	public void GotoEnd()
	{
		GameCtrl.inst.SetBattleStateEvent(BattleStateEventType.RoundUIAnimationEnd, null);
		gameObject.SetActive(value: false);
	}
}
