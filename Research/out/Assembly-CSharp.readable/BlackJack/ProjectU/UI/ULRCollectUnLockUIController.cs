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

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, p1 ? "Show" : "Close"));
	}

	public void UpdatePanel(ULRBoxInfo p1, ConfigDataULRBoxOtherInfo p2)
	{
		m_text.text = p1.BoxConf.Name;
		int p3 = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_ULRGuideUnlockId);
		m_goButton.SetActiveSafely(GameStaticVar.gamePlayer._0024yJD(p3));
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}
