using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class BattleGoalUICtrl : HotBehaviour
{
	public Text goalText;

	public CanvasGroup GoalPanel;

	private CallBackVoid _closeCB;

	public CanvasGroup BGCanvas;

	public static BattleGoalUICtrl Show(string goal, CallBackVoid cb = null)
	{
		BattleGoalUICtrl battleGoalUICtrl = LogicUtils.AddChild<BattleGoalUICtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/Battle/BattleUI/BattleGoalUI.prefab", -1, string.Empty, isSetSizeZero: false);
		Common.InitFullRect(battleGoalUICtrl.transform);
		battleGoalUICtrl.Init(cb, goal);
		return battleGoalUICtrl;
	}

	private void Init(CallBackVoid cb, string goal)
	{
		_closeCB = cb;
		goalText.text = goal;
		Sequence sequence = DOTween.Sequence();
		sequence.Append(GoalPanel.DOFade(1f, 0.5f));
		sequence.AppendInterval(2f);
		sequence.Append(GoalPanel.DOFade(0f, 0.5f));
		sequence.OnComplete(() =>
		{
			BattleNewMonsterInfoCtrl.Inst().Show(() =>
			{
				HideSelf();
			});
			BattleUI.inst.InitContion();
		});
	}

	public void OnClickClose()
	{
	}

	private void HideSelf()
	{
		HotBehaviour.Destroy(gameObject);
		BattleUI.inst.FadeIn();
		GameCamera.inst.CancelForbidDrag();
		FormationCtrl.inst.SetDragState(enable: true);
		if (_closeCB != null)
		{
			_closeCB();
		}
	}
}
