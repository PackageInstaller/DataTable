using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

internal abstract class TaiWuXiShuaiMainNodeUIControllerBase : UIControllerBase
{
	public Action<TaiWuXiShuaiMainNodeViewData> ActionOnClick;

	private const string StateNormal = "Normal";

	private const string StateLowCount = "LowCount";

	private const string StateEmpty = "Empty";

	private const string StateCompleted = "Completed";

	private const string StateReceivable = "Receivable";

	private RectTransform m_rectTransform;

	private TaiWuXiShuaiMainNodeViewData m_viewData;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_stateController;

	public TaiWuXiShuaiMainNodeViewData ViewData => m_viewData;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_rectTransform = transform as RectTransform;
		if (m_button != null)
		{
			m_button.onClick.AddListener(OnClick);
		}
	}

	public override void Clear()
	{
		if (m_button != null)
		{
			m_button.onClick.RemoveListener(OnClick);
		}
		ActionOnClick = null;
		base.Clear();
	}

	public void Refresh(TaiWuXiShuaiMainNodeViewData p1, bool p2, TaiWuMapGridComponent p3, RectTransform p4)
	{
		m_viewData = p1;
		TaiWuXiShuaiMainNodeDisplayState taiWuXiShuaiMainNodeDisplayState = p1?.GetDisplayState() ?? TaiWuXiShuaiMainNodeDisplayState.Locked;
		bool flag = IsVisible(p1, taiWuXiShuaiMainNodeDisplayState);
		gameObject.SetActiveSafely(flag);
		if (!flag)
		{
			return;
		}
		if (!PlaceToGrid(p3, p4))
		{
			gameObject.SetActiveSafely(p2: false);
			return;
		}
		if (m_button != null)
		{
			m_button.interactable = IsInteractable(taiWuXiShuaiMainNodeDisplayState);
		}
		SetState(GetStateName(taiWuXiShuaiMainNodeDisplayState));
		RefreshInternal(p1, taiWuXiShuaiMainNodeDisplayState, p2);
	}

	protected virtual bool IsVisible(TaiWuXiShuaiMainNodeViewData p1, TaiWuXiShuaiMainNodeDisplayState p2)
	{
		return p2 != TaiWuXiShuaiMainNodeDisplayState.Locked;
	}

	protected virtual bool IsInteractable(TaiWuXiShuaiMainNodeDisplayState p1)
	{
		return p1 != TaiWuXiShuaiMainNodeDisplayState.Locked;
	}

	protected virtual void RefreshInternal(TaiWuXiShuaiMainNodeViewData p1, TaiWuXiShuaiMainNodeDisplayState p2, bool p3)
	{
	}

	protected void SetState(string p1)
	{
		if (!(m_stateController == null) && !string.IsNullOrEmpty(p1) && m_stateController.GetUIStateDescByName(p1) != null)
		{
			m_stateController.SetToUIStateExtra(p1);
		}
	}

	private bool PlaceToGrid(TaiWuMapGridComponent p1, RectTransform p2)
	{
		if (m_viewData == null || p1 == null || p2 == null || m_rectTransform == null)
		{
			return false;
		}
		int linkageMapClientId = m_viewData.LinkageMapClientId;
		if (linkageMapClientId <= 0)
		{
			return false;
		}
		if (!p1.TryGetGridLocalPosition(linkageMapClientId, m_viewData.GridX, m_viewData.GridY, p2, out var p3))
		{
			return false;
		}
		m_rectTransform.anchoredPosition = p3;
		return true;
	}

	private void OnClick()
	{
		if ((!(m_button != null) || m_button.interactable) && m_viewData != null)
		{
			ActionOnClick?.Invoke(m_viewData);
		}
	}

	private static string GetStateName(TaiWuXiShuaiMainNodeDisplayState p1)
	{
		return p1 switch
		{
			TaiWuXiShuaiMainNodeDisplayState.LowCount => "LowCount", 
			TaiWuXiShuaiMainNodeDisplayState.Empty => "Empty", 
			TaiWuXiShuaiMainNodeDisplayState.Completed => "Completed", 
			TaiWuXiShuaiMainNodeDisplayState.Receivable => "Receivable", 
			_ => "Normal", 
		};
	}
}
