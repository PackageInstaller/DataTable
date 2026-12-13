using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ULRCollectUnLockUIController : UIControllerBase
{
	private GameObject m_gameObj;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Name/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./GoButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_goButton;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_blackBGButton;

	[AutoBind("./BlackBGButton/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_backButton;

	[AutoBind("./IconDummy/LinshiImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_linshiImage;

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	public void UpdatePanel(ULRBoxInfo _1, ConfigDataULRBoxOtherInfo _1)
	{
		m_text.text = _1.BoxConf.Name;
		int num = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_ULRGuideUnlockId);
		m_goButton.SetActiveSafely(GameStaticVar.gamePlayer._0024XDD(num));
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}
