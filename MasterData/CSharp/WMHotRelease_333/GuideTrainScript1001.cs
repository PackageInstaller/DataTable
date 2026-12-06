using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class GuideTrainScript1001
{
	private GuideScriptManager _guideManager;

	private string[] _keys;

	private Vector2 _outPos;

	private Vector2 _inPos;

	private bool _isAdd;

	private int _index;

	public void Start(string[] keys)
	{
		_keys = keys;
		GuideScriptManager.Init();
		_guideManager = GuideScriptManager.Inst;
		BattleEventSystem.Inst.AddEventListener(0, OnBattleBegin, this);
		BattleEventSystem.Inst.AddEventListener(66, OnBattleEnd, this);
	}

	private void OnBattleBegin(int id, IParam param)
	{
		_guideManager.ShowScreenClickMask();
		_guideManager.ScreenMask.SetActive(value: false);
		_outPos = new Vector2(350f, 280f);
		_inPos = new Vector2(-355f, 280f);
		if (RoundManager.inst.CurRound == 1)
		{
			ShowTip(_keys[_index]);
		}
		BattleEventSystem.Inst.RemoveEventListener(10, OnBattleBegin, this);
	}

	private void OnBattleEnd(int id, IParam param)
	{
		HideClickMask();
	}

	private void HideClickMask()
	{
		BattleEventSystem.Inst.RemoveEventListener(66, OnBattleEnd, this);
	}

	private void ShowTip(string key)
	{
		if (!_isAdd)
		{
			GuidePointerCtrl.Inst.ShowTip(new List<string> { WMClientLanguage.GetString(key) }, needMask: true, AnchorType.Right, _outPos, GuideHeadType.M3lee, () =>
			{
				if (_index < _keys.Length)
				{
					ShowTip(_keys[_index]);
				}
			});
			GuidePointerCtrl.Inst.tipRect.transform.DOLocalMoveX(GuidePointerCtrl.Inst.tipRect.transform.localPosition.x - 705f, 0.5f).SetEase(Ease.OutCubic);
			_isAdd = true;
		}
		else
		{
			GuidePointerCtrl.Inst.ShowTip(new List<string> { WMClientLanguage.GetString(key) }, needMask: true, AnchorType.Right, _inPos, GuideHeadType.M3lee, () =>
			{
				if (_index < _keys.Length)
				{
					ShowTip(_keys[_index]);
				}
			});
		}
		_index++;
	}
}
