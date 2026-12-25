using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CliqueSecretItemUICtrl : UIControllerBase
{
	[AutoBind("./DescGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_CliqueSecretTxt;

	[AutoBind("./RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject rdMark;

	[AutoBind("./TitleGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_CliqueSecretNameTxt;

	[AutoBind("./TitleGroup/LabelBGImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_CliqueSecretLabelTxt;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiState;

	public void Show(ConfigDataCliqueSecret p1, bool p2 = false)
	{
		string text = ConfigDataUtils._0024Shb(p1.WordsStrKey);
		if (string.IsNullOrEmpty(text))
		{
			text = ConfigDataUtils._0024Shb(p1.WordsStrKey);
		}
		m_CliqueSecretTxt.text = text;
		m_CliqueSecretNameTxt.text = ConfigDataUtils._0024Shb(p1.NameStrKey);
		m_CliqueSecretLabelTxt.text = ConfigDataUtils._0024Shb(p1.TagStrKey);
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		bool flag = false;
		for (int i = 0; i < p1.EventIDs.Count; i++)
		{
			CliqueMissionInfo cliqueMissionInfo = projectUPlayerContext.GamePlayer._0024cwd(p1.EventIDs.get_Item(i));
			if (cliqueMissionInfo == null || cliqueMissionInfo.State != CliqueMissionState.GainReward)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			m_uiState.SetToUIStateExtra("Normal");
			if (IsNew(p1.ID))
			{
				rdMark.SetActiveSafely(p2: true);
				ClearNew(p1.ID);
			}
			else
			{
				rdMark.SetActiveSafely(p2: false);
			}
		}
		else
		{
			m_uiState.SetToUIStateExtra("Locked");
			rdMark.SetActiveSafely(p2: false);
		}
	}

	public static string CliqueSecretKey(int p1)
	{
		return "CliqueSecret" + p1;
	}

	private void ClearNew(int p1)
	{
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024ZaD(GameFunctionType.GameFunctionType_CliqueManual, p1);
	}

	public static bool IsNew(int p1)
	{
		return !(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024xaD(GameFunctionType.GameFunctionType_CliqueManual, p1);
	}
}
