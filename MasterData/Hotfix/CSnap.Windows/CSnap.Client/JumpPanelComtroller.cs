using CSnap.Core;
using CustomGamePlay;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class JumpPanelComtroller : InputBattleBasePanelController
{
	private MonoJumpPanelComtroller monoData;

	private HudState _hudState = HudState.Count | HudState.ShowMiniMap | HudState.GameResultHideUI | HudState.TimelineHideUI;

	protected override EPropertyEnum Property => EPropertyEnum.BlockJumpLabel;

	public override void SetUpInputServiceArea(bool setEnable)
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null && world.GetService<IInputService>(EServiceType.Input) is InputService_Mobile inputService_Mobile)
		{
			inputService_Mobile.InitBtn(PlayerInputType.JumpButton, GetJumpBtnPos(), GetJumpBtnSize(), setEnable);
		}
	}

	public override void SetUpInputServiceArea()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null && world.GetService<IInputService>(EServiceType.Input) is InputService_Mobile inputService_Mobile)
		{
			inputService_Mobile.InitBtn(PlayerInputType.JumpButton, GetJumpBtnPos(), GetJumpBtnSize());
		}
	}

	public Vector2 GetJumpBtnSize()
	{
		RectTransform trans = transform as RectTransform;
		return GetScreenSize(trans);
	}

	public Vector2 GetJumpBtnPos()
	{
		RectTransform trans = transform as RectTransform;
		return GetScreenPos(trans);
	}

	protected override void OnBattleDelayOpen()
	{
		base.OnBattleDelayOpen();
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
	}

	protected override void OnClose()
	{
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		base.OnClose();
	}

	protected override void OnMobileDownInputSignal(int iBtnIdx)
	{
		if (iBtnIdx == 4)
		{
			monoData.selectableContent.SetState(UISelectable.UIState.Pressed);
		}
	}

	protected override void OnMobileUpInputSignal(int iBtnIdx)
	{
		if (iBtnIdx == 4)
		{
			monoData.selectableContent.SetState(UISelectable.UIState.Normal);
		}
	}

	public override void OnMonitoredHudStateChange()
	{
		if (!MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId))
		{
			Hide();
		}
		else
		{
			Show();
		}
	}

	protected override void Refresh()
	{
		base.Refresh();
	}

	protected override void OnForbiddenChange(bool bForbidden)
	{
		if (bForbidden)
		{
			monoData.imgForbiden.enabled = true;
		}
		else
		{
			monoData.imgForbiden.enabled = false;
		}
		UIUtils.SetImageAlpha(monoData.imgIcon, bForbidden ? 0.15f : 1f);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoJumpPanelComtroller>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
