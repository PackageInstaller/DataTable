using System;
using DG.Tweening;
using UnityEngine;

public class DEffect_MoveView : MonoBehaviour
{
	[Header("移动的界面")]
	public GameObject uiObj_moveView;

	[Header("移动方向")]
	public MoveDir moveDir;

	[Header("初始离中心点距离")]
	public int startDistance;

	[Header("结束时离中心点距离")]
	public int finishDistance;

	private bool _isVertical;

	private bool _isForward;

	private void Awake()
	{
		_isVertical = (int)moveDir / 2 == 0;
		_isForward = (int)moveDir % 2 == 0;
		uiObj_moveView.transform.localPosition = (_isVertical ? new Vector2(0f, _isForward ? (-startDistance) : startDistance) : new Vector2(_isForward ? (-startDistance) : startDistance, 0f));
	}

	private void OnEnable()
	{
		Vector2 vector = (_isVertical ? new Vector2(0f, _isForward ? (-finishDistance) : finishDistance) : new Vector2(_isForward ? (-finishDistance) : finishDistance, 0f));
		DOTween.To(() => uiObj_moveView.transform.localPosition, (Vector3 a) =>
		{
			uiObj_moveView.transform.localPosition = a;
		}, new Vector3(vector.x, vector.y, 0f), 0.3f);
	}

	public void FinishDone(Action action)
	{
		Vector2 vector = (_isVertical ? new Vector2(0f, _isForward ? (-startDistance) : startDistance) : new Vector2(_isForward ? (-startDistance) : startDistance, 0f));
		DOTween.To(() => uiObj_moveView.transform.localPosition, (Vector3 a) =>
		{
			uiObj_moveView.transform.localPosition = a;
		}, new Vector3(vector.x, vector.y, 0f), 0.3f).OnComplete(action.Invoke);
	}
}
