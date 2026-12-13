using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ChangeCampUIItemController : UIControllerBase
{
	public ConfigDataCampInfo m_config;

	private bool m_isLock;

	[AutoBind("./BG/PicImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_picImage;

	[AutoBind("./TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./PreparedText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_preparedText;

	[AutoBind("", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateController;

	[AutoBind("./LockGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lockText;

	public event Action<ChangeCampUIItemController> EventOnClick;

	public void ShowView(ConfigDataCampInfo _1, bool _1)
	{
		m_config = _1;
		m_isLock = !_1;
		ShowInternal();
	}

	public void SetSelect(bool _1)
	{
		m_stateController.SetToUIStateExtra(_1 ? "Selected" : "Unselected");
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_button.onClick.AddListener(OnClickCb);
	}

	private void ShowInternal()
	{
		m_picImage.sprite = AssetUtility.GetSprite(m_config.MimImage);
		m_preparedText.SetActiveSafely(m_config.ID == CommonLogicUtil.GetCurCampId());
		m_text.text = m_config.Name;
		m_stateController.SetToUIStateExtra(m_isLock ? "Lock" : "Unselected");
		if (m_isLock)
		{
			m_lockText.text = ConfigDataUtils._0024MGb(m_config.UnlockInfoStrKey);
		}
	}

	private void OnClickCb()
	{
		if (!m_isLock && EventOnClick != null)
		{
			EventOnClick(this);
		}
	}
}
