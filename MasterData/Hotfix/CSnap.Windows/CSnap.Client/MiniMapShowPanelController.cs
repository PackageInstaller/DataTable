using System;
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay.MessageService;
using UnityEngine;
using UnityEngine.Rendering.Universal.Internal;

namespace CSnap.Client;

public class MiniMapShowPanelController : ABattlePanelController
{
	private MiniMapHandler _mapHandler;

	private MapStyle mMapStyle = MapStyle.MapMinimap;

	private float minScale = 0.8f;

	private float maxScale = 2.4f;

	private float curScale = 1f;

	private float rangeScale;

	private PinchScale pinchScale;

	[SerializeField]
	private float sensitivity = 1f;

	private float RealScale;

	private MonoMiniMapShowPanelController monoData;

	private EX_EarlyZUIUnit _exEarlyZuiUnit;

	private HudState _hudState = HudState.FullScreenHideUI | HudState.ShowBag;

	public float Sensitivity
	{
		get
		{
			return sensitivity;
		}
		set
		{
			sensitivity = value;
		}
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		MonoSingleton<UIViewManager>.Instance.SetHudState(HudState.ShowMiniMap, value: true);
		AddUpdate();
		_mapHandler = new MiniMapHandler(mMapStyle);
		_mapHandler.Init(monoData.transMask, monoData.transContent, monoData.transMap);
		_mapHandler.AddListeners();
		pinchScale = monoData.transMask.GetComponent<PinchScale>();
		rangeScale = maxScale - minScale;
		RealScale = 0f;
		LocalizationManager.Instance.TryGetLanguage(_mapHandler.SceneName, out var value);
		monoData.txtMapname.text = value;
		onBtnSliderMap(monoData.sliderZoom.value);
		_mapHandler.SetBoxCountChangeCallback(OnBoxCountChange);
		InTransitionBegin = (Action<IUIScreenController>)Delegate.Combine(InTransitionBegin, new Action<IUIScreenController>(SetEarlyZUIFalse));
		InTransitionFinished = (Action<IUIScreenController>)Delegate.Combine(InTransitionFinished, new Action<IUIScreenController>(SetEarlyZUITrue));
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null)
		{
			IMessageSystem service = world.GetService<IMessageSystem>("MessageService");
			service?.AddListenerCB(20001u, onBtnClose);
			service?.AddListenerCB(20002u, SetBtnSettingState);
		}
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
	}

	protected override void OnClose()
	{
		MonoSingleton<UIViewManager>.Instance.SetHudState(HudState.ShowMiniMap, value: false);
		RemoveUpdate();
		_mapHandler.RemoveListeners();
		_mapHandler.Shutdown();
		_mapHandler = null;
		InTransitionBegin = (Action<IUIScreenController>)Delegate.Remove(InTransitionBegin, new Action<IUIScreenController>(SetEarlyZUIFalse));
		InTransitionFinished = (Action<IUIScreenController>)Delegate.Remove(InTransitionFinished, new Action<IUIScreenController>(SetEarlyZUITrue));
		SetEarlyZUI(active: false);
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null)
		{
			IMessageSystem service = world.GetService<IMessageSystem>("MessageService");
			service?.RemoveListenerCB(20001u, onBtnClose);
			service?.RemoveListenerCB(20002u, SetBtnSettingState);
		}
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
	}

	public override void OnMonitoredHudStateChange()
	{
		if (!MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId))
		{
			onBtnClose();
		}
	}

	private void SetEarlyZUITrue(IUIScreenController screen)
	{
		SetEarlyZUI(active: true);
	}

	private void SetEarlyZUIFalse(IUIScreenController screen)
	{
		SetEarlyZUI(active: false);
	}

	private void SetEarlyZUI(bool active)
	{
		if (null != _exEarlyZuiUnit)
		{
			_exEarlyZuiUnit.enabled = active;
		}
		else if (TryGetComponent<EX_EarlyZUIUnit>(out _exEarlyZuiUnit))
		{
			_exEarlyZuiUnit.enabled = active;
		}
	}

	private void OnBoxCountChange(int max, int cur)
	{
		if (max == 0)
		{
			monoData.txtBoxNum.text = string.Empty;
			return;
		}
		monoData.txtBoxNum.SetText(796uL, cur, max);
	}

	protected override void OnBattleUpdate()
	{
		_mapHandler?.Update();
		if (pinchScale != null && pinchScale.GetPinchScale(out var scale) && scale != 1f)
		{
			float num = (scale - 1f) / rangeScale;
			monoData.sliderZoom.value += num;
		}
	}

	public void onBtnZoomIn()
	{
		monoData.sliderZoom.value = Mathf.Clamp01(monoData.sliderZoom.value + 0.1f);
	}

	public void onBtnZoomOut()
	{
		monoData.sliderZoom.value = Mathf.Clamp01(monoData.sliderZoom.value - 0.1f);
	}

	public void onBtnClose()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("MiniMapPanelController");
		MonoSingleton<UIViewManager>.Instance.CloseScreen("MiniMapShowPanelController");
	}

	public void SetBtnSettingState()
	{
		if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("SettingWindowController"))
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen("SettingWindowController");
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("SettingWindowController");
		}
	}

	public void onBtnSliderMap(float value)
	{
		curScale = Mathf.Clamp(minScale + value * rangeScale, minScale, maxScale);
		_mapHandler.SetMapScale(curScale);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = gameObject.GetComponent<MonoMiniMapShowPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnClose.onClick.AddListener(onBtnClose);
		monoData.btnZoomIn.onClick.AddListener(onBtnZoomIn);
		monoData.btnZoomOut.onClick.AddListener(onBtnZoomOut);
		monoData.sliderZoom.onValueChanged.AddListener(onBtnSliderMap);
	}

	protected override void RemoveListeners()
	{
		monoData.btnClose.onClick.RemoveListener(onBtnClose);
		monoData.btnZoomIn.onClick.RemoveListener(onBtnZoomIn);
		monoData.btnZoomOut.onClick.RemoveListener(onBtnZoomOut);
		monoData.sliderZoom.onValueChanged.RemoveListener(onBtnSliderMap);
	}
}
