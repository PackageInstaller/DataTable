#define LOG_PUBLISH
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public class BlockInputPanelController : APanelController
{
	private MonoBlockInputPanelController monoData;

	public float MaxWidth = 100f;

	public float MaxWidthB = 100f;

	protected bool ShowRightTime;

	protected bool ShowLeftTime;

	protected void ResetArea()
	{
		float num = Mathf.Clamp01((float)MonoSingleton<GameSettingManager>.Instance.s_BlockInputArea / 100f);
		float num2 = Mathf.Clamp01((float)MonoSingleton<GameSettingManager>.Instance.s_BlockInputAreaB / 100f);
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
		Log.Publish($"[防误触]遮罩大小已经被修改。百分比:{num},最大遮罩宽度:{MaxWidth}. 左部遮罩尺寸{monoData.imgLeftMask.rectTransform.sizeDelta}-{monoData.imgLeftUpMask.rectTransform.sizeDelta}-{monoData.imgLeftDownMask.rectTransform.sizeDelta} " + $"右部遮罩尺寸{monoData.imgRightMask.rectTransform.sizeDelta}-{monoData.imgRightUpMask.rectTransform.sizeDelta}-{monoData.imgRightDownMask.rectTransform.sizeDelta}");
	}

	protected override void OnClose()
	{
		base.OnClose();
		RemoveUpdate();
		Log.Publish("[防误触]遮罩UI已经被关闭");
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		AddUpdate();
		ResetArea();
		ShowRightTime = true;
		ShowLeftTime = true;
		Log.Publish("[防误触]遮罩UI已经被开启");
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null && world.GetService<IInputService>(EServiceType.Input) is InputService_Mobile inputService_Mobile)
		{
			if (inputService_Mobile.HasRightInput())
			{
				ShowRightTime = true;
				ShowRightMask();
			}
			else if (IsShow)
			{
				ShowRightTime = false;
				HideRightMask();
			}
			if (inputService_Mobile.HasLeftInput())
			{
				ShowLeftTime = true;
				ShowLeftMask();
			}
			else if (IsShow)
			{
				ShowLeftTime = false;
				HideLeftMask();
			}
		}
	}

	protected void ShowLeftMask()
	{
		if (!(monoData == null) && !(monoData.imgLeftMask == null) && !(monoData.imgLeftDownMask == null) && !(monoData.imgLeftUpMask == null))
		{
			if (!monoData.imgLeftMask.gameObject.activeSelf)
			{
				monoData.imgLeftMask.gameObject.SetActive(value: true);
			}
			if (!monoData.imgLeftDownMask.gameObject.activeSelf)
			{
				monoData.imgLeftDownMask.gameObject.SetActive(value: true);
			}
			if (!monoData.imgLeftUpMask.gameObject.activeSelf)
			{
				monoData.imgLeftUpMask.gameObject.SetActive(value: true);
			}
		}
	}

	protected void ShowRightMask()
	{
		if (!(monoData == null) && !(monoData.imgRightMask == null) && !(monoData.imgRightDownMask == null) && !(monoData.imgRightUpMask == null))
		{
			if (!monoData.imgRightMask.gameObject.activeSelf)
			{
				monoData.imgRightMask.gameObject.SetActive(value: true);
			}
			if (!monoData.imgRightDownMask.gameObject.activeSelf)
			{
				monoData.imgRightDownMask.gameObject.SetActive(value: true);
			}
			if (!monoData.imgRightUpMask.gameObject.activeSelf)
			{
				monoData.imgRightUpMask.gameObject.SetActive(value: true);
			}
		}
	}

	protected void HideLeftMask()
	{
		if (!(monoData == null) && !(monoData.imgLeftMask == null))
		{
			if (monoData.imgLeftMask.gameObject.activeSelf)
			{
				monoData.imgLeftMask.gameObject.SetActive(value: false);
			}
			if (monoData.imgLeftDownMask.gameObject.activeSelf)
			{
				monoData.imgLeftDownMask.gameObject.SetActive(value: false);
			}
			if (monoData.imgLeftUpMask.gameObject.activeSelf)
			{
				monoData.imgLeftUpMask.gameObject.SetActive(value: false);
			}
		}
	}

	protected void HideRightMask()
	{
		if (!(monoData == null) && !(monoData.imgRightMask == null))
		{
			if (monoData.imgRightMask.gameObject.activeSelf)
			{
				monoData.imgRightMask.gameObject.SetActive(value: false);
			}
			if (monoData.imgRightDownMask.gameObject.activeSelf)
			{
				monoData.imgRightDownMask.gameObject.SetActive(value: false);
			}
			if (monoData.imgRightUpMask.gameObject.activeSelf)
			{
				monoData.imgRightUpMask.gameObject.SetActive(value: false);
			}
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBlockInputPanelController>();
		}
	}

	protected override void AddListeners()
	{
		Signals.Get<OperationSettingBlockAreaTipSignal>().AddListener(ResetArea);
	}

	protected override void RemoveListeners()
	{
		Signals.Get<OperationSettingBlockAreaTipSignal>().RemoveListener(ResetArea);
	}
}
