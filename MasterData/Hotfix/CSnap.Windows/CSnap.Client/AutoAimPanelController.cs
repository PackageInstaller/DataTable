using CSnap.Core;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class AutoAimPanelController : InputBattleBasePanelController
{
	[Header("这个UI元素指定了自动瞄准框的大小形状")]
	[SerializeField]
	private RectTransform _autoAimUI;

	[SerializeField]
	private Animation _anim;

	[Header("在这里指定判定形状!!!!!")]
	[SerializeField]
	private EBtnShapeType _btnShapeType = EBtnShapeType.Box;

	private Vector2 cacheSize = Vector2.zero;

	private float refreshInterval = 10f;

	private float cacheRefreshTime;

	private HudState _hudState = HudState.Count | HudState.ShowMiniMap | HudState.GameResultHideUI | HudState.TimelineHideUI;

	protected override EPropertyEnum Property => EPropertyEnum.None;

	public override void SetUpUIRangeArea(bool setEnable = true)
	{
		MonoSingleton<UIViewManager>.Instance.GetWorld();
	}

	public Vector2 GetUIPos()
	{
		return GetScreenPos(_autoAimUI);
	}

	public Vector2 GetUISize()
	{
		return GetScreenSize(_autoAimUI);
	}

	protected override void OnBattleDelayOpen()
	{
		base.OnBattleDelayOpen();
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
		_anim.Play();
	}

	protected override void OnClose()
	{
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		base.OnClose();
	}

	protected override void OnBattleUpdate()
	{
		base.OnBattleUpdate();
		TryReadUIRangeArea();
		cacheRefreshTime += Time.deltaTime;
		if (cacheRefreshTime > refreshInterval)
		{
			cacheRefreshTime = 0f;
			if (AimHelperSettting.AimRangeUIInfos.TryGetValue(EAimRangeUI.AutoAim, out var value))
			{
				ReadUIRangeArea(value);
			}
		}
	}

	private void TryReadUIRangeArea()
	{
		if (AimHelperSettting.AimRangeUIInfos.TryGetValue(EAimRangeUI.AutoAim, out var value) && cacheSize != value.Size)
		{
			cacheSize = value.Size;
			ReadUIRangeArea(value);
		}
	}

	private void ReadUIRangeArea(UIRangeInfo info)
	{
		Vector3 localScale = transform.parent.localScale;
		float scaleFactor = MonoSingleton<UIViewManager>.Instance.GetScaleFactor();
		_autoAimUI.sizeDelta = info.Size / (localScale * scaleFactor);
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
}
