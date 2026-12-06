using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class GuideTrainScript1021
{
	private GuideScriptManager _guideManager;

	private Vector2 _outPos;

	private GameObject _arror;

	public void Start()
	{
		GuideScriptManager.Init();
		_guideManager = GuideScriptManager.Inst;
		BattleEventSystem.Inst.AddEventListener(10, OnBattleBegin, this);
		BattleEventSystem.Inst.AddEventListener(66, OnBattleEnd, this);
	}

	private void OnBattleBegin(int id, IParam param)
	{
		_guideManager.ShowScreenClickMask();
		_guideManager.ScreenMask.SetActive(value: false);
		_outPos = new Vector2(350f, 280f);
		if (RoundManager.inst.CurRound == 1 && RoundManager.inst.IsPlayerTurn)
		{
			ShowTip("Key759");
		}
		Transform transform = BattleUI.inst.SelectUnitUIAnim.self.CommandSkillBtnParent.transform;
		_arror = Common.AddChild(transform, Define.UIEffect_GuideArror).gameObject;
		BattleEventSystem.Inst.RemoveEventListener(10, OnBattleBegin, this);
	}

	private void OnBattleEnd(int id, IParam param)
	{
		BattleEventSystem.Inst.RemoveEventListener(66, OnBattleEnd, this);
	}

	private void ShowTip(string key)
	{
		GuidePointerCtrl.Inst.ShowTip(new List<string> { WMClientLanguage.GetString(key) }, needMask: true, AnchorType.Right, _outPos, GuideHeadType.M3lee, () =>
		{
			Object.Destroy(_arror);
		});
		GuidePointerCtrl.Inst.tipRect.transform.DOLocalMoveX(GuidePointerCtrl.Inst.tipRect.transform.localPosition.x - 705f, 0.5f).SetEase(Ease.OutCubic);
	}
}
