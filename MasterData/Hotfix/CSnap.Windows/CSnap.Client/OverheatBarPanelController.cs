using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public class OverheatBarPanelController : APanelController
{
	private MonoOverheatBarPanelController monoData;

	private IOccupyProgressProxy mLogicProxy;

	private HudState _hudState = HudState.ShowMiniMap | HudState.GameResultHideUI | HudState.PlotHideUI | HudState.TimelineHideUI;

	public Color MonsColor = new Color(1f, 111f / 255f, 111f / 255f, 1f);

	public List<Color> TeamColorList = new List<Color>
	{
		new Color(0.8f, 0.8f, 0.8f, 1f),
		new Color(92f / 255f, 200f / 255f, 252f / 255f, 1f)
	};

	public MonoOverheatBarPanelController MonoData => monoData;

	protected override void OnOpen()
	{
		base.OnOpen();
		AddUpdate();
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
		if (!InitLogicProxy())
		{
			CloseSelf();
		}
	}

	protected override void OnClose()
	{
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		if (mLogicProxy != null)
		{
			mLogicProxy.OnClose();
			mLogicProxy = null;
		}
		RemoveUpdate();
		base.OnClose();
	}

	private void CloseSelf()
	{
		MonoSingleton<UIViewManager>.Instance.CloseScreen("OverheatBarPanelController");
	}

	private bool InitLogicProxy()
	{
		if (mLogicProxy != null)
		{
			mLogicProxy.OnClose();
			mLogicProxy = null;
		}
		InteractOccupyUIParamData interactOccupyUIParamData = (InteractOccupyUIParamData)Data;
		if (1 == interactOccupyUIParamData.ProxyType)
		{
			mLogicProxy = new OccupyProgressProxy_HealthCount();
			return mLogicProxy.OnOpen(this, interactOccupyUIParamData);
		}
		if (2 == interactOccupyUIParamData.ProxyType)
		{
			mLogicProxy = new OccupyProgressProxy_OccupyValueNew();
			return mLogicProxy.OnOpen(this, interactOccupyUIParamData);
		}
		return false;
	}

	protected override void OnUpdate()
	{
		if (mLogicProxy == null)
		{
			CloseSelf();
		}
		if (!mLogicProxy.OnUpdate())
		{
			CloseSelf();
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

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoOverheatBarPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
