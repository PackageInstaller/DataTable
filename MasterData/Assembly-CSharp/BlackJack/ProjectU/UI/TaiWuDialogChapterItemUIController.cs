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

	public void UpdateItem(TaiWuUnrealSeaNodeViewData _1, bool _1)
	{
		m_nodeData = _1;
		bool flag = _1 != null && _1.IsDialog && _1.IsVisible;
		gameObject.SetActiveSafely(flag);
		if (flag)
		{
			UpdateNodeTypeState();
			UpdateDisplayText(_1);
			UpdateSelectedState(_1);
		}
	}

	private void UpdateNodeTypeState()
	{
		TaiWuUnrealSeaUIUtility.SetState(m_contentStateController, "Dialog");
	}

	private void UpdateDisplayText(TaiWuUnrealSeaNodeViewData _1)
	{
		if (m_nameText != null)
		{
			m_nameText.text = _1.DisplayName;
		}
	}

	private void OnRootButtonClick(UIControllerBase _1)
	{
		if (m_nodeData != null && m_nodeData.IsDialog)
		{
			EventOnClick?.Invoke(m_nodeData, this);
		}
	}

	public void UpdateSelectedState(bool _1)
	{
		if (m_selectImage != null)
		{
			m_selectImage.SetActiveSafely(_1);
		}
	}
}
