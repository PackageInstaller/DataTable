using CSnap.Core;
using CustomGamePlay;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class AutoRunPanelController : InputBattleBasePanelController
{
	[SerializeField]
	private RectTransform AutoRunButtonArea;

	protected override EPropertyEnum Property => EPropertyEnum.None;

	protected override void OnBattleDelayOpen()
	{
		base.OnBattleDelayOpen();
		AutoRunPanelSignal(bValue: false, Vector2.zero);
	}

	protected override void OnClose()
	{
		base.OnClose();
	}

	public override void SetUpInputServiceArea(bool setEnable)
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null && world.GetService<IInputService>(EServiceType.Input) is InputService_Mobile inputService_Mobile)
		{
			inputService_Mobile.InitBtn(PlayerInputType.AutoRunButton, GetAutoRunPos(), GetAutoRunSize(), setEnable);
		}
	}

	public override void SetUpInputServiceArea()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null && world.GetService<IInputService>(EServiceType.Input) is InputService_Mobile inputService_Mobile)
		{
			inputService_Mobile.InitBtn(PlayerInputType.AutoRunButton, GetAutoRunPos(), GetAutoRunSize());
		}
	}

	public Vector2 GetAutoRunSize()
	{
		return GetScreenSize(AutoRunButtonArea);
	}

	public Vector2 GetAutoRunPos()
	{
		return GetScreenPos(AutoRunButtonArea);
	}

	private void AutoRunPanelSignal(bool bValue, Vector2 initPos)
	{
		if (AutoRunButtonArea != null)
		{
			AutoRunButtonArea.gameObject.SetActive(bValue);
			if (bValue)
			{
				RectTransformUtility.ScreenPointToLocalPointInRectangle(transform as RectTransform, initPos, MonoSingleton<UIViewManager>.Instance.GetUICamera(), out var localPoint);
				AutoRunButtonArea.anchoredPosition = localPoint + new Vector2(0f, 100f);
			}
		}
		SetUpInputServiceArea(bValue);
	}
}
