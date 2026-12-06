using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class BattleNewMonsterInfoCtrl : HotBehaviour
{
	public GameObject Group;

	public VerticalLayoutGroup LayoutGroup;

	public GameObject StopBtn;

	public CanvasGroup Panel;

	public RectTransform PanelSize;

	public Image Progress;

	public GameObject Suspend;

	public GameObject GoOn;

	public float WaitTime = 1.5f;

	private Sequence _sq;

	private bool _sqPause;

	private CallBackVoid _closeCB;

	private List<BattleMonsterInfoItemCtrl> _infoItems = new List<BattleMonsterInfoItemCtrl>();

	private static BattleNewMonsterInfoCtrl inst;

	private static List<string> hasShowInfoMonsterIds = new List<string>();

	private Coroutine _showAnimCoroutine;

	public static BattleNewMonsterInfoCtrl Inst()
	{
		if (inst == null)
		{
			inst = LogicUtils.AddChild<BattleNewMonsterInfoCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/Battle/BattleUI/BattleNewMonsterInfoPanel", -1, string.Empty, isSetSizeZero: false);
			Common.InitFullRect(inst.transform);
		}
		return inst;
	}

	public void Show(CallBackVoid cb)
	{
		inst.InitAndRefresh(MapCtrl.inst.mapData.monsterInfo, MapCtrl.inst.mapData.monsterIsNew, cb);
		BattleEventSystem.Inst.AddEventListener(118, OnUnitEntry, this);
	}

	private void InitAndRefresh(string monsterInfo, string monsterIsNew = "1", CallBackVoid cb = null)
	{
		_closeCB = cb;
		string[] array = monsterInfo.Split(';');
		string[] array2 = monsterIsNew.Split(';');
		for (int i = 0; i < array2.Length; i++)
		{
			if (!(array2[i] != "1"))
			{
				hasShowInfoMonsterIds.Add(array[i]);
				BattleMonsterInfoItemCtrl battleMonsterInfoItemCtrl = BattleMonsterInfoItemCtrl.Show(Group);
				battleMonsterInfoItemCtrl.Init(array[i]);
				_infoItems.Add(battleMonsterInfoItemCtrl);
				if (i == array2.Length - 1)
				{
					battleMonsterInfoItemCtrl.Line.SetActive(value: false);
				}
			}
		}
		if (_infoItems.Count == 0)
		{
			OnHided();
			return;
		}
		if (_showAnimCoroutine != null)
		{
			StopCoroutine(_showAnimCoroutine);
		}
		_showAnimCoroutine = StartCoroutine(WaitAndShowAnimation());
	}

	private IEnumerator WaitAndShowAnimation()
	{
		yield return new WaitForEndOfFrame();
		if (_infoItems.Count < 5)
		{
			float num = 0f;
			foreach (BattleMonsterInfoItemCtrl infoItem in _infoItems)
			{
				num += infoItem.ReturnItemHeight();
			}
			PanelSize.sizeDelta = new Vector2(PanelSize.sizeDelta.x, num + LayoutGroup.spacing * (float)(_infoItems.Count - 1) + 90f);
		}
		else if (_infoItems.Count >= 5)
		{
			PanelSize.sizeDelta = new Vector2(PanelSize.sizeDelta.x, 1031f);
		}
		ShowAnimation();
	}

	public void ShowAnimation()
	{
		Vector2 vector = Panel.transform.localPosition;
		_sq = DOTween.Sequence();
		_sq.Append(Panel.transform.DOLocalMoveX(vector.x - 583f, 0.3f));
		_sq.Join(Panel.DOFade(1f, 0.3f));
		StopBtn.SetActive(value: true);
		_sq.AppendInterval(WaitTime);
		_sq.Join(Progress.DOFillAmount(0f, WaitTime));
		_sq.Append(Panel.DOFade(0f, 0.3f));
		_sq.Join(Panel.transform.DOLocalMoveX(vector.x, 0.3f));
		_sq.OnComplete(() =>
		{
			StopBtn.SetActive(value: false);
			OnHided();
			_sq.Kill();
		});
	}

	private void OnUnitEntry(int eventId, IParam param)
	{
		BattleRoleEnterEvtPerformParam battleRoleEnterEvtPerformParam = param as BattleRoleEnterEvtPerformParam;
		if (LogicCache.DicMonsterConfig.ContainsKey(battleRoleEnterEvtPerformParam.CardId) && !hasShowInfoMonsterIds.Contains(battleRoleEnterEvtPerformParam.CardId.ToString()))
		{
			InitAndRefresh(battleRoleEnterEvtPerformParam.CardId.ToString());
		}
	}

	public void OnClickPauseAnimation()
	{
		if (_sqPause)
		{
			_sqPause = false;
			Suspend.SetActive(value: true);
			GoOn.SetActive(value: false);
			_sq.Play();
		}
		else
		{
			_sqPause = true;
			Suspend.SetActive(value: false);
			GoOn.SetActive(value: true);
			_sq.Pause();
		}
	}

	private void OnHided()
	{
		Progress.fillAmount = 1f;
		Common.ClearChilds(Group.transform);
		_infoItems.Clear();
		if (_closeCB != null)
		{
			_closeCB();
		}
	}

	private void OnDestroy()
	{
		hasShowInfoMonsterIds.Clear();
	}
}
