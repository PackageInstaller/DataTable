using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ShareUIController : UIControllerBase
{
	[AutoBind("./TextGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lifepoety;

	[AutoBind("./TextGroup/Text2_1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cardheropoety1;

	[AutoBind("./TextGroup/Text2_2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cardheropoety2;

	[AutoBind("./TextGroup/Text3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_destinypoety;

	[AutoBind("./2DCodeImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_objQCode;

	[AutoBind("./PlayerInfoGroup/PlayerNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_PlayerName;

	[AutoBind("./LevelRoot/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_LevelTxt;

	[AutoBind("./PlayerInfoGroup/SeverText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_ServerTxt;

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Show(int _1)
	{
		m_PlayerName.text = PlayerContext.GamePlayer._0024tiD();
		m_ServerTxt.text = LoginUITask.GetCurrentSelectServerInfo().m_serverName;
		m_LevelTxt.text = PlayerContext.GamePlayer._0024uiD().ToString();
		m_lifepoety.SetActiveSafely(_1: false);
		m_cardheropoety1.SetActiveSafely(_1 == 2);
		m_cardheropoety2.SetActiveSafely(_1 == 2);
		m_destinypoety.SetActiveSafely(_1 == 3);
		m_objQCode.SetActiveSafely(Singleton<SDKProxy>.Instance.IsOfficalSDK());
	}

	public void ShowHeroCfg(ConfigDataCharacterInfo _1)
	{
		string[] array = ConfigDataUtils._0024MGb(_1.GetCharacterShowInfo().HeroPoetryStrKey).Split('|');
		if (array.Length != 0)
		{
			m_cardheropoety1.text = array[0];
		}
		if (array.Length > 1)
		{
			m_cardheropoety2.text = array[1];
		}
	}
}
