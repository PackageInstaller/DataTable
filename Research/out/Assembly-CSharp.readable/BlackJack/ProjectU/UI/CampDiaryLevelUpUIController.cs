using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CampDiaryLevelUpUIController : UIControllerBase
{
	private readonly ProjectUPlayerContext m_playerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	[AutoBind("./Detail/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_clickButton;

	[AutoBind("./Detail/TeamLevelGroup/AfterText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_afterText;

	[AutoBind("./Detail/TeamLevelGroup/BeforeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_beforeText;

	[AutoBind("./Detail/TeamLevelGroup/CharIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charImage;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bgButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	public event Action EventOnClose;

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ShowView()
	{
		string headIconNameByHeadIcon = UIUtility.GetHeadIconNameByHeadIcon(m_playerContext.GamePlayer._0024yjD(), 0L);
		m_charImage.sprite = AssetUtility.GetSprite(headIconNameByHeadIcon);
		m_beforeText.text = (m_playerContext.GamePlayer._0024wmD() - 1).ToString();
		m_afterText.text = m_playerContext.GamePlayer._0024wmD().ToString();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_clickButton.onClick.AddListener(OnCloseCb);
		m_bgButton.onClick.AddListener(OnCloseCb);
	}

	private void OnCloseCb()
	{
		if (EventOnClose != null)
		{
			EventOnClose();
		}
	}
}
