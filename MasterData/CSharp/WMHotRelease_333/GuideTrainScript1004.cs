using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class GuideTrainScript1004
{
	private GuideScriptManager _guideManager;

	private Vector2 _outPos;

	public void Start()
	{
		GuideScriptManager.Init();
		_guideManager = GuideScriptManager.Inst;
		_guideManager.ShowScreenClickMask();
		_guideManager.BanClick();
		BattleEventSystem.Inst.AddEventListener(10, OnBattleBegin, this);
		BattleEventSystem.Inst.AddEventListener(66, OnBattleEnd, this);
	}

	private void OnBattleBegin(int id, IParam param)
	{
		_guideManager.GuideImgCtrl.TextBase.gameObject.SetActive(value: false);
		_outPos = new Vector2(350f, 280f);
		if (RoundManager.inst.CurRound == 1 && RoundManager.inst.IsPlayerTurn)
		{
			ShowTip("Key754");
		}
		Image component = BattleUI.inst.gameObject.FindChild("FieldUIAnchor/TopLeft/dengerousBg").GetComponent<Image>();
		_guideManager.AddClickMask(component.GetComponent<RectTransform>(), () =>
		{
			_guideManager.CanClick();
			GuidePointerCtrl.Inst.Hide();
			_guideManager.Clear();
			_guideManager.GuideFinish();
			BattleUI.inst.OnClickDengerous();
		}, Vector2.zero, Vector2.zero);
		BattleEventSystem.Inst.RemoveEventListener(10, OnBattleBegin, this);
	}

	private void OnBattleEnd(int id, IParam param)
	{
		BattleEventSystem.Inst.RemoveEventListener(66, OnBattleEnd, this);
	}

	private void ShowTip(string key)
	{
		GuidePointerCtrl.Inst.ShowTip(new List<string> { WMClientLanguage.GetString(key) }, needMask: false, AnchorType.Right, _outPos, GuideHeadType.M3lee);
		GuidePointerCtrl.Inst.tipRect.transform.DOLocalMoveX(GuidePointerCtrl.Inst.tipRect.transform.localPosition.x - 705f, 0.5f).SetEase(Ease.OutCubic);
	}
}
