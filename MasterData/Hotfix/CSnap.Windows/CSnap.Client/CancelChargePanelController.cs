using CSnap.Core;
using CustomGamePlay;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class CancelChargePanelController : InputBattleBasePanelController
{
	private MonoCancelChargePanelController monoData;

	private HudState _hudState = HudState.Count | HudState.ShowMiniMap | HudState.GameResultHideUI | HudState.TimelineHideUI;

	protected override EPropertyEnum Property => EPropertyEnum.None;

	public override void SetUpInputServiceArea(bool setEnable)
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null && world.GetService<IInputService>(EServiceType.Input) is InputService_Mobile inputService_Mobile)
		{
			inputService_Mobile.InitBtn(PlayerInputType.CancelCharge, GetBtnPos(), GetBtnSize(), setEnable);
		}
	}

	public override void SetUpInputServiceArea()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null && world.GetService<IInputService>(EServiceType.Input) is InputService_Mobile inputService_Mobile)
		{
			inputService_Mobile.InitBtn(PlayerInputType.CancelCharge, GetBtnPos(), GetBtnSize());
		}
	}

	public Vector2 GetBtnSize()
	{
		RectTransform trans = transform as RectTransform;
		return GetScreenSize(trans);
	}

	public Vector2 GetBtnPos()
	{
		RectTransform trans = transform as RectTransform;
		return GetScreenPos(trans);
	}

	protected override void OnBattleDelayOpen()
	{
		base.OnBattleDelayOpen();
		SetUpInputServiceArea(setEnable: true);
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
	}

	protected override void OnClose()
	{
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		base.OnClose();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoCancelChargePanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
