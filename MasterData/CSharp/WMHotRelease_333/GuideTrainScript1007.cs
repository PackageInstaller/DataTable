using System.Collections.Generic;
using UnityEngine;

public class GuideTrainScript1007
{
	private GuideScriptManager _guideManager;

	private GridVector _su76Pos = new GridVector(2, 2);

	public void Start()
	{
		GuideScriptManager.Init();
		_guideManager = GuideScriptManager.Inst;
		_guideManager.ShowScreenClickMask();
		_guideManager.GuideImgCtrl.TextBase.gameObject.SetActive(value: false);
		BattleEventSystem.Inst.AddEventListener(10, OnBattleBegin, this);
	}

	private void OnBattleBegin(int id, IParam param)
	{
		if (RoundManager.inst.CurRound == 1 && RoundManager.inst.IsPlayerTurn)
		{
			GameCamera.inst.LookAtUnitSmooth(_su76Pos, () =>
			{
				GuidePointerCtrl.Inst.ShowTip(new List<string> { WMClientLanguage.GetString("Key1831") }, needMask: true, AnchorType.Right, new Vector3(-360f, 280f), GuideHeadType.SU76, SwordFishSayInRound);
			});
			BattleEventSystem.Inst.RemoveEventListener(10, OnBattleBegin, this);
		}
	}

	private void SwordFishSayInRound()
	{
		GuidePointerCtrl.Inst.ShowTip(new List<string> { WMClientLanguage.GetString("Key1832") }, needMask: true, AnchorType.Right, new Vector3(-360f, 280f), GuideHeadType.SwordFish, SwordFishSay2InRound);
	}

	private void SwordFishSay2InRound()
	{
		GuidePointerCtrl.Inst.ShowTip(new List<string> { WMClientLanguage.GetString("Key1833") }, needMask: true, AnchorType.Right, new Vector3(-360f, 280f), GuideHeadType.SwordFish, GuideFinish);
	}

	private void GuideFinish()
	{
		GuidePointerCtrl.Inst.Hide();
		_guideManager.GuideFinish();
	}
}
