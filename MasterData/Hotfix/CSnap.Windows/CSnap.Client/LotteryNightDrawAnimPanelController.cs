using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;

namespace CSnap.Client;

public class LotteryNightDrawAnimPanelController : APanelController
{
	private MonoLotteryNightDrawAnimPanelController monoData;

	private const string Ani_In = "Ani_LotteryNightDrawAnimPanelController_In";

	private const string Ani_Sel = "Ani_LotteryNightDrawAnimPanelController_xuanzhong";

	private Animation _animItem;

	private int _inAnimEnd = 3;

	private int _selAnimEnd = 4;

	private Transform _curTrans;

	protected override void OnOpen()
	{
		if (_animItem == null)
		{
			_animItem = GetComponent<Animation>();
		}
		if (Data != null)
		{
			LotteryNightDrawParamData lotteryNightDrawParamData = Data as LotteryNightDrawParamData;
			_curTrans = lotteryNightDrawParamData.transform as RectTransform;
		}
		MonoSingleton<TimerManager>.Instance.AddTimer(OnTimeInAnimEnd, _inAnimEnd);
		MonoSingleton<TimerManager>.Instance.AddTimer(OnTimeSelAnimEnd, _selAnimEnd);
		_animItem.Play("Ani_LotteryNightDrawAnimPanelController_In");
		AudioManager.Instance.PostVFXEvent("play_ui_outside_luckycapsule_draw");
	}

	protected override void OnClose()
	{
	}

	private void OnTimeInAnimEnd()
	{
		if (_curTrans != null)
		{
			Vector2 vector = _curTrans.TransformPoint(_curTrans.position);
			Vector2 vector2 = transform.InverseTransformPoint(vector);
			monoData.transLight.localPosition = vector2;
		}
		_animItem.Play("Ani_LotteryNightDrawAnimPanelController_xuanzhong");
	}

	private void OnTimeSelAnimEnd()
	{
		Signals.Get<LotteryRefreshResources>().Dispatch();
		CloseUI();
		ModelFacade4All.GetModel<ModelItem>().SetQueuePopShow(needSuspend: false, ITEM_POPSHOW_REASON.Lottery);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoLotteryNightDrawAnimPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
