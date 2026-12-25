using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TaiWuDialogChapterItemUIController : UIControllerBase
{
	public Action<TaiWuUnrealSeaNodeViewData, TaiWuDialogChapterItemUIController> EventOnClick;

	private const string StateDialog = "Dialog";

	private TaiWuUnrealSeaNodeViewData m_nodeData;

	private RectTransform m_rectTransform;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rootButton;

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_contentStateController;

	[AutoBind("./Root/SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectImage;

	[AutoBind("./Root/NameBG/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	public TaiWuUnrealSeaNodeViewData NodeData => m_nodeData;

	public RectTransform RectTransform => m_rectTransform;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_rectTransform = gameObject.GetComponent<RectTransform>();
		SetButtonClickListener("m_rootButton", OnRootButtonClick);
	}

	public override void Clear()
	{
		SetButtonClickListener("m_rootButton", null);
		base.Clear();
	}

	public void UpdateItem(TaiWuUnrealSeaNodeViewData p1, bool p2)
	{
		m_nodeData = p1;
		bool flag = p1 != null && p1.IsDialog && p1.IsVisible;
		gameObject.SetActiveSafely(flag);
		if (flag)
		{
			UpdateNodeTypeState();
			UpdateDisplayText(p1);
			UpdateSelectedState(p2);
		}
	}

	private void UpdateNodeTypeState()
	{
		TaiWuUnrealSeaUIUtility.SetState(m_contentStateController, "Dialog");
	}

	private void UpdateDisplayText(TaiWuUnrealSeaNodeViewData p1)
	{
		if (m_nameText != null)
		{
			m_nameText.text = p1.DisplayName;
		}
	}

	private void OnRootButtonClick(UIControllerBase p1)
	{
		if (m_nodeData != null && m_nodeData.IsDialog)
		{
			EventOnClick?.Invoke(m_nodeData, this);
		}
	}

	public void UpdateSelectedState(bool p1)
	{
		if (m_selectImage != null)
		{
			m_selectImage.SetActiveSafely(p1);
		}
	}
}
