using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SelectCardUIShareCtrl : UIControllerBase
{
	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commonUIState;

	[AutoBind("./ShadowGroup/PlayerInfoGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_PlayerName;

	[AutoBind("./ShadowGroup/PlayerInfoGroup/ServerText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_ServerName;

	[AutoBind("./ShadowGroup/PlayerInfoGroup/LevelImage/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_LevelTxt;

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_PlayerName.text = PlayerContext.GamePlayer._0024vjD();
		m_ServerName.text = LoginUITask.GetCurrentSelectServerInfo().m_serverName;
		m_LevelTxt.text = PlayerContext.GamePlayer._0024wjD().ToString();
	}
}
