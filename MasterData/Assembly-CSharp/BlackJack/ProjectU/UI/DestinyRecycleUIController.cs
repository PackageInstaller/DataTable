using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DestinyRecycleUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_blackBGButton;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_confirmButton;

	[AutoBind("./Detail/RemindText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_remindText;

	[AutoBind("./Detail/IconGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./Detail/IconGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText;

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	public void Hide()
	{
		gameObject.SetActiveSafely(_1: false);
	}

	public void UpdatePanel(int _1, int _1)
	{
		m_mainStateController.SetToUIStateExtra("Show");
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		m_iconImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		m_numText.text = _1.ToString();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	private void OnCloseCb()
	{
		Hide();
	}
}
