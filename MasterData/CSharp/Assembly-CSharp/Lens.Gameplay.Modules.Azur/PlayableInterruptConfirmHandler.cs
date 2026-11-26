using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Gameplay.Manager.UIManager;
using Lens.Framework;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;

namespace Lens.Gameplay.Modules.Azur;

public class PlayableInterruptConfirmHandler
{
	private PlayableUnitManager m_Owner;

	private PlayableUnit m_PendingUnit;

	private Action<PlayableUnit, bool> m_PendingRefuseCallback;

	private Action m_PendingBeforeStartRequest;

	public void Init(PlayableUnitManager owner)
	{
		m_Owner = owner;
	}

	public void Dispose()
	{
		InvokePendingRefuseCallback();
		m_Owner = null;
	}

	public void ShowInterruptConfirm(PlayableUnit newUnit, Action<PlayableUnit, bool> onRefuseOrFail, Action onBeforeStartRequest = null)
	{
		InvokePendingRefuseCallback();
		m_PendingUnit = newUnit;
		m_PendingRefuseCallback = onRefuseOrFail;
		m_PendingBeforeStartRequest = onBeforeStartRequest;
		PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
		pageCommonTipParams.txtTitle = TDWordsTable.GetValue("ui_worldgame_playable_interrupt_title");
		pageCommonTipParams.txtContent = TDWordsTable.GetValue("ui_worldgame_playable_interrupt_desc");
		pageCommonTipParams.hideCancel = false;
		pageCommonTipParams.txtCancel = TDWordsTable.GetValue("ui_worldgame_playable_interrupt_cancel");
		pageCommonTipParams.txtConfirm = TDWordsTable.GetValue("ui_worldgame_playable_interrupt_confirm");
		pageCommonTipParams.confirmCallback = OnConfirm;
		pageCommonTipParams.cancelCallback = OnCancel;
		pageCommonTipParams.closeCallback = OnCancel;
		pageCommonTipParams.pageClosedCallback = OnPageClosed;
		pageCommonTipParams.autoClose = onBeforeStartRequest == null;
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	private void OnConfirm()
	{
		StartConfirmedPlayable().Forget();
	}

	private async UniTask StartConfirmedPlayable()
	{
		PlayableUnit unit = m_PendingUnit;
		Action<PlayableUnit, bool> refuseCallback = m_PendingRefuseCallback;
		Action onBeforeStartRequest = m_PendingBeforeStartRequest;
		ClearPendingState();
		if (unit != null && m_Owner != null)
		{
			if (onBeforeStartRequest != null)
			{
				Page page = UIManager.GetPage(UIPageName.pageCommonTip);
				UIManager.Close(UIPageName.pageCommonTip);
				await UniTask.WaitUntil((this, page), IsConfirmPageClosed);
			}
			if (m_Owner == null)
			{
				refuseCallback?.Invoke(unit, arg2: false);
			}
			else if (!m_Owner.TryStartPlayable(unit, onBeforeStartRequest))
			{
				refuseCallback?.Invoke(unit, arg2: false);
			}
		}
	}

	private static bool IsConfirmPageClosed((PlayableInterruptConfirmHandler handler, Page page) state)
	{
		if (state.handler.m_Owner != null && state.page != null && !(state.page.gameObject == null))
		{
			return state.page.status == EUIStatus.None;
		}
		return true;
	}

	private void OnCancel()
	{
		InvokePendingRefuseCallback(byCancel: true);
	}

	private void OnPageClosed()
	{
		InvokePendingRefuseCallback(byCancel: true);
	}

	private void InvokePendingRefuseCallback(bool byCancel = false)
	{
		Action<PlayableUnit, bool> pendingRefuseCallback = m_PendingRefuseCallback;
		PlayableUnit pendingUnit = m_PendingUnit;
		ClearPendingState();
		pendingRefuseCallback?.Invoke(pendingUnit, byCancel);
	}

	private void ClearPendingState()
	{
		m_PendingUnit = null;
		m_PendingRefuseCallback = null;
		m_PendingBeforeStartRequest = null;
	}
}
