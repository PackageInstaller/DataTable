using CSnap.Core;
using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public class BlockInputAreaTipPanelController : APanelController
{
	private MonoBlockInputAreaTipPanelController monoData;

	protected float ShowTime;

	public float MaxWidth = 100f;

	public float MaxWidthB = 100f;

	protected override void OnOpen()
	{
		base.OnOpen();
		AddUpdate();
	}

	protected override void OnClose()
	{
		base.OnClose();
		RemoveUpdate();
	}

	protected void ResetShowTime()
	{
		float num = (float)MonoSingleton<GameSettingManager>.Instance.s_BlockInputArea / 100f;
		float num2 = (float)MonoSingleton<GameSettingManager>.Instance.s_BlockInputAreaB / 100f;
		ShowTime = 1f;
		float y = monoData.imgLeftMask.rectTransform.sizeDelta.y;
		monoData.imgLeftMask.rectTransform.sizeDelta = new Vector2(MaxWidth * num, y);
		float y2 = monoData.imgRightMask.rectTransform.sizeDelta.y;
		monoData.imgRightMask.rectTransform.sizeDelta = new Vector2(MaxWidth * num, y2);
		float y3 = monoData.imgLeftUpMask.rectTransform.sizeDelta.y;
		monoData.imgLeftUpMask.rectTransform.sizeDelta = new Vector2(MaxWidthB * num2, y3);
		float y4 = monoData.imgLeftDownMask.rectTransform.sizeDelta.y;
		monoData.imgLeftDownMask.rectTransform.sizeDelta = new Vector2(MaxWidthB * num2, y4);
		float y5 = monoData.imgRightUpMask.rectTransform.sizeDelta.y;
		monoData.imgRightUpMask.rectTransform.sizeDelta = new Vector2(MaxWidthB * num2, y5);
		float y6 = monoData.imgRightDownMask.rectTransform.sizeDelta.y;
		monoData.imgRightDownMask.rectTransform.sizeDelta = new Vector2(MaxWidthB * num2, y6);
		if (!IsShow)
		{
			Show();
		}
	}

	protected override void OnShow()
	{
		base.OnShow();
	}

	protected override void OnHide()
	{
		base.OnHide();
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		CalShowTimeAndHide();
	}

	protected void CalShowTimeAndHide()
	{
		if (ShowTime > 0f)
		{
			ShowTime -= Time.deltaTime;
		}
		if (ShowTime <= 0f && IsShow)
		{
			Hide();
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBlockInputAreaTipPanelController>();
		}
	}

	protected override void AddListeners()
	{
		Signals.Get<OperationSettingBlockAreaTipSignal>().AddListener(ResetShowTime);
	}

	protected override void RemoveListeners()
	{
		Signals.Get<OperationSettingBlockAreaTipSignal>().RemoveListener(ResetShowTime);
	}
}
