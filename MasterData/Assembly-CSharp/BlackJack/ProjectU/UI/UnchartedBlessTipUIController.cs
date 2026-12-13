using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class UnchartedBlessTipUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_closeBtn;

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	private RectTransform m_rootRect;

	public Action actionOnCloseEnd;

	private Rect m_initRect;

	private bool m_canClick;

	private const float m_marginBottom = 30f;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.onClick.AddListener(OnCloseBtnClicked);
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_rootRect);
		m_initRect = m_rootRect.rect;
	}

	private void OnCloseBtnClicked()
	{
		if (m_canClick)
		{
			m_canClick = false;
			m_mainStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, OnCloseEnd);
		}
	}

	private void OnCloseEnd(bool _1)
	{
		if (actionOnCloseEnd != null)
		{
			actionOnCloseEnd();
		}
	}

	public void UpdateView(RectTransform _1)
	{
		m_canClick = true;
		m_mainStateCtrl.SetToUIStateExtra("Show");
		Camera uiSceneGroup1Camera = SceneManager.Instance.m_uiSceneGroup1Camera;
		Vector3 worldPoint = _1.parent.TransformPoint(_1.localPosition + new Vector3((0f - _1.rect.width) / 2f, _1.rect.height / 2f, 0f));
		Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(uiSceneGroup1Camera, worldPoint);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(m_rootRect.parent as RectTransform, screenPoint, uiSceneGroup1Camera, out var localPoint);
		Vector3 localPosition = default;
		float b = (0f - (transform as RectTransform).rect.height) / 2f + m_initRect.height / 2f + 30f;
		localPosition.y = Mathf.Max(localPoint.y - m_initRect.height / 2f, b);
		localPosition.x = localPoint.x - m_initRect.width / 2f;
		m_rootRect.localPosition = localPosition;
	}
}
