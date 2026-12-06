using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class GuideTrainScript1017
{
	private GridVector _tigerPos = new GridVector(4, 4);

	private GuideScriptManager _guideManager;

	private string[] _keys;

	private Vector2 _outPos;

	private Vector2 _inPos;

	private bool _isAdd;

	private int _index;

	private GameObject _arror;

	public void Start(string[] keys)
	{
		_keys = keys;
		GuideScriptManager.Init();
		_guideManager = GuideScriptManager.Inst;
		BattleEventSystem.Inst.AddEventListener(10, OnBattleBegin, this);
		BattleEventSystem.Inst.AddEventListener(66, OnBattleEnd, this);
	}

	private void OnBattleBegin(int id, IParam param)
	{
		_guideManager.ShowScreenClickMask();
		_guideManager.ScreenMask.SetActive(value: false);
		BattleUnitIcons.inst.SetIconsClickState(canClick: false);
		BattleUI.inst.SelectUnitUIAnim.HideSelfSkillAndIdleBtns();
		_outPos = new Vector2(350f, 280f);
		_inPos = new Vector2(-355f, 280f);
		_arror = Common.AddChild(BattleUI.inst.transform, Define.UIEffect_GuideArror).gameObject;
		_arror.transform.localPosition = new Vector3(-326f, 150f, 0f);
		BattleEventSystem.Inst.RemoveEventListener(10, OnBattleBegin, this);
		if (RoundManager.inst.CurRound == 1 && RoundManager.inst.IsPlayerTurn)
		{
			ShowTip(_keys[_index]);
		}
		BattleEventSystem.Inst.RemoveEventListener(10, OnBattleBegin, this);
	}

	private void OnBattleEnd(int id, IParam param)
	{
		BattleEventSystem.Inst.RemoveEventListener(66, OnBattleEnd, this);
	}

	private void ShowTip(string key)
	{
		if (!_isAdd)
		{
			GuidePointerCtrl.Inst.ShowTip(new List<string> { WMClientLanguage.GetString(key) }, needMask: true, AnchorType.Right, _outPos, GuideHeadType.M3lee, () =>
			{
				if (_index >= _keys.Length)
				{
					Object.Destroy(_arror);
				}
				else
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
				if (_index >= _keys.Length)
				{
					Object.Destroy(_arror);
				}
				else
				{
					ShowTip(_keys[_index]);
				}
			});
		}
		_index++;
		Debug.LogError(_index);
		Debug.LogError(_keys.Length);
	}
}
