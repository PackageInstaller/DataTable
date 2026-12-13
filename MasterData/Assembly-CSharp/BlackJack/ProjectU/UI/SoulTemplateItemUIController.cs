using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulTemplateItemUIController : UIControllerBase
{
	public Action<int> ActionOnTemplatePreview;

	[AutoBind("./SelectedImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectStateImg;

	[AutoBind("./Toggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_chooseToggle;

	public ButtonEx m_previewSelectBtn;

	[AutoBind("./HeadGroup/AvatarImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_playerHeaderImg;

	[AutoBind("./HeadGroup/QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_playerHeaderFrameImg;

	[AutoBind("./HeadGroup/LevelGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_playerLevel;

	[AutoBind("./HeadGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_playerName;

	[AutoBind("./HeadGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_templateName;

	[AutoBind("./HeadGroup/RefuseState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_discardState;

	[AutoBind("./HeadGroup/LockState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_lockState;

	[AutoBind("./HeadGroup/NoneState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_noneState;

	public int TemplateId { get; private set; }

	public bool IsChoose => m_chooseToggle.isOn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_previewSelectBtn.AddClickListener(OnPreviewSelect);
	}

	public void UpdateTemplate()
	{
		gameObject.SetActiveSafely(_1: true);
	}

	public void HideTemplate()
	{
		gameObject.SetActiveSafely(_1: false);
	}

	public void SetSelectState(bool _1)
	{
		m_selectStateImg.SetActive(_1);
	}

	public void SetToggleState(bool _1)
	{
		m_chooseToggle.isOn = _1;
	}

	private void OnPreviewSelect()
	{
		if (ActionOnTemplatePreview != null)
		{
			ActionOnTemplatePreview(TemplateId);
		}
	}
}
