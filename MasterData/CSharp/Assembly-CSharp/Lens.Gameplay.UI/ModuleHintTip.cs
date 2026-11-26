using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleHintTip : UIModule
{
	public struct SetDataOptions
	{
		public RectTransform targetUIRectTrans;

		public Vector2 localPosOffSet;

		public string topInfoString;

		public string contentString;
	}

	private RectTransform m_rectTransform;

	private LButton m_mobileCloseBtn;

	private LTextMeshProUGUI m_topInfoText;

	private LTextMeshProUGUI m_contentText;

	private RectTransform m_oriRootRectTrans;

	private RectTransform m_targetUIRectTrans;

	private Vector2 m_localPosOffset;

	private string m_topInfoString;

	private string m_contentString;

	private void InitBindComponents()
	{
		m_rectTransform = gameObject.GetComponent<RectTransform>();
		m_mobileCloseBtn = bind.GetComponent<LButton>("mobileCloseBtn");
		m_mobileCloseBtn.onClick.AddListener(OnClickMobileCloseBtn);
		m_topInfoText = bind.GetComponent<LTextMeshProUGUI>("topInfoText");
		m_contentText = bind.GetComponent<LTextMeshProUGUI>("contentText");
	}

	private void DisposeBindComponents()
	{
		m_rectTransform = null;
		m_mobileCloseBtn.onClick.RemoveListener(OnClickMobileCloseBtn);
		m_mobileCloseBtn = null;
		m_topInfoText = null;
		m_contentText = null;
	}

	public override void Created()
	{
		InitBindComponents();
		InitViewData();
	}

	public override void OnPreOpen()
	{
	}

	public override void OnClose()
	{
		DisposeViewData();
		DisposeBindComponents();
	}

	private void InitViewData()
	{
		m_oriRootRectTrans = gameObject.transform.parent.GetComponent<RectTransform>();
		m_targetUIRectTrans = null;
		m_localPosOffset = default;
		m_topInfoString = null;
		m_contentString = null;
	}

	private void DisposeViewData()
	{
		m_oriRootRectTrans = null;
		m_targetUIRectTrans = null;
		m_localPosOffset = default;
		m_topInfoString = null;
		m_contentString = null;
	}

	public void SetData(SetDataOptions setDataOptions)
	{
		m_targetUIRectTrans = setDataOptions.targetUIRectTrans;
		m_localPosOffset = setDataOptions.localPosOffSet;
		m_topInfoString = setDataOptions.topInfoString;
		m_contentString = setDataOptions.contentString;
	}

	public void RefreshView()
	{
		m_mobileCloseBtn.gameObject.TrySetActive(AppConfigManager.IsMobilePlatformForUI);
		m_topInfoText.text = m_topInfoString;
		m_contentText.text = m_contentString;
		RectTransform component = gameObject.GetComponent<RectTransform>();
		component.SetParent(m_targetUIRectTrans);
		component.anchoredPosition = m_localPosOffset;
		component.SetParent(m_oriRootRectTrans);
	}

	public void OnClickMobileCloseBtn()
	{
		SetModuleVisibility(isVisible: false);
	}

	public void SetModuleVisibility(bool isVisible)
	{
		m_rectTransform.ActiveTrans(isVisible);
	}

	public bool GetModuleVisibility()
	{
		return m_rectTransform.gameObject.activeSelf;
	}
}
