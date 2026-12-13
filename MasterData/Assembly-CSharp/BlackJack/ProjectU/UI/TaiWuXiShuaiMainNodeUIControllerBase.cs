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

	public void Refresh(TaiWuXiShuaiMainNodeViewData _1, bool _1, TaiWuMapGridComponent _1, RectTransform _1)
	{
		m_viewData = _1;
		TaiWuXiShuaiMainNodeDisplayState taiWuXiShuaiMainNodeDisplayState = _1?.GetDisplayState() ?? TaiWuXiShuaiMainNodeDisplayState.Locked;
		bool flag = IsVisible(_1, taiWuXiShuaiMainNodeDisplayState);
		gameObject.SetActiveSafely(flag);
		if (!flag)
		{
			return;
		}
		if (!PlaceToGrid(_1, _1))
		{
			gameObject.SetActiveSafely(_1: false);
			return;
		}
		if (m_button != null)
		{
			m_button.interactable = IsInteractable(taiWuXiShuaiMainNodeDisplayState);
		}
		SetState(GetStateName(taiWuXiShuaiMainNodeDisplayState));
		RefreshInternal(_1, taiWuXiShuaiMainNodeDisplayState, _1);
	}

	protected virtual bool IsVisible(TaiWuXiShuaiMainNodeViewData _1, TaiWuXiShuaiMainNodeDisplayState _1)
	{
		return _1 != TaiWuXiShuaiMainNodeDisplayState.Locked;
	}

	protected virtual bool IsInteractable(TaiWuXiShuaiMainNodeDisplayState _1)
	{
		return _1 != TaiWuXiShuaiMainNodeDisplayState.Locked;
	}

	protected virtual void RefreshInternal(TaiWuXiShuaiMainNodeViewData _1, TaiWuXiShuaiMainNodeDisplayState _1, bool _1)
	{
	}

	protected void SetState(string _1)
	{
		if (!(m_stateController == null) && !string.IsNullOrEmpty(_1) && m_stateController.GetUIStateDescByName(_1) != null)
		{
			m_stateController.SetToUIStateExtra(_1);
		}
	}

	private bool PlaceToGrid(TaiWuMapGridComponent _1, RectTransform _1)
	{
		if (m_viewData == null || _1 == null || _1 == null || m_rectTransform == null)
		{
			return false;
		}
		int linkageMapClientId = m_viewData.LinkageMapClientId;
		if (linkageMapClientId <= 0)
		{
			return false;
		}
		if (!_1.TryGetGridLocalPosition(linkageMapClientId, m_viewData.GridX, m_viewData.GridY, _1, out var _2))
		{
			return false;
		}
		m_rectTransform.anchoredPosition = _2;
		return true;
	}

	private void OnClick()
	{
		if ((!(m_button != null) || m_button.interactable) && m_viewData != null)
		{
			ActionOnClick?.Invoke(m_viewData);
		}
	}

	private static string GetStateName(TaiWuXiShuaiMainNodeDisplayState _1)
	{
		return _1 switch
		{
			TaiWuXiShuaiMainNodeDisplayState.LowCount => "LowCount", 
			TaiWuXiShuaiMainNodeDisplayState.Empty => "Empty", 
			TaiWuXiShuaiMainNodeDisplayState.Completed => "Completed", 
			TaiWuXiShuaiMainNodeDisplayState.Receivable => "Receivable", 
			_ => "Normal", 
		};
	}
}
