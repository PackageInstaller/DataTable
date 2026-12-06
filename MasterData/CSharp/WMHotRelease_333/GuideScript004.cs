using System.Collections.Generic;
using UnityEngine;

public class GuideScript004
{
	private GuideScriptManager _guideManager;

	public void Start()
	{
		GuideScriptManager.Init();
		_guideManager = GuideScriptManager.Inst;
		_guideManager.ShowScreenClickMask();
		BattleEventSystem.Inst.AddEventListener(10, OnBattleTurnBegin, this);
		GameCamera.inst.GuideForbidDrag();
	}

	private void OnBattleTurnBegin(int id, IParam param)
	{
		GameCamera.inst.GuideForbidDrag();
		if (RoundManager.inst.CurRound == 1 && RoundManager.inst.IsPlayerTurn)
		{
			OnClickStartBattle();
			BattleEventSystem.Inst.RemoveEventListener(10, OnBattleTurnBegin, this);
		}
	}

	private void OnClickStartBattle()
	{
		if (BattleUI.inst == null)
		{
			_guideManager.Clear();
			_guideManager.GuideFinish();
		}
		else
		{
			Step2();
		}
	}

	private void Step2()
	{
		_guideManager.ShowScreenClickMask();
		Vector2 canvasSize = UIRootCtrl.inst.canvasSize;
		Vector2 vector = new Vector2(canvasSize.x * 0.5f - 354f - 100f, canvasSize.y * 0.5f - 98f - 50f);
		GuidePointerCtrl.Inst.ShowTip(new List<string> { WMClientLanguage.GetString("Key760") }, needMask: true, AnchorType.Center, vector, GuideHeadType.BT5, Step3);
		_guideManager.ClickBtnResponseArea.localPosition = GuideUtils.CalculationPosition(new GridVector(10, 7));
		_guideManager.ClickBtnResponseArea.sizeDelta = new Vector2(100f, 100f);
		_guideManager.AddClickMask(_guideManager.ClickBtnResponseArea, null, new Vector2(-60f, -60f), new Vector2(60f, 60f));
		_guideManager.GuideImgCtrl.TextBase.gameObject.SetActive(value: false);
	}

	private void Step3()
	{
		_guideManager.Clear();
		_guideManager.GuideFinish();
		GameCamera.inst.GuideCancelForbidDrag();
	}
}
