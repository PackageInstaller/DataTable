using CSnap.Core;
using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public class TreasureBoxoTipPanelController : APanelController
{
	private MonoTreasureBoxoTipPanelController monoData;

	private uint m_timerId;

	[SerializeField]
	private float DelayCloseTime = 4f;

	protected override void OnOpen()
	{
		if (Data != null && Data is CommmonIntParamData)
		{
			CommmonIntParamData commmonIntParamData = Data as CommmonIntParamData;
			InitView(commmonIntParamData.value);
		}
		MonoSingleton<UIViewManager>.Instance.SetHudState(HudState.ScanHideUI, value: true);
	}

	protected override void OnClose()
	{
		MonoSingleton<UIViewManager>.Instance.SetHudState(HudState.ScanHideUI, value: false);
		ClearTimer();
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		ClearTimer();
	}

	private void InitView(int txtId)
	{
		monoData.txtDesc.SetText((ulong)txtId);
		ClearTimer();
		m_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(CloseScreen, DelayCloseTime);
	}

	private void CloseScreen()
	{
		CloseRequest(this);
	}

	private void ClearTimer()
	{
		if (m_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(m_timerId);
			m_timerId = 0u;
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoTreasureBoxoTipPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
