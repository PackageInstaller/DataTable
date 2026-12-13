using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectRankItemUIController : ScrollItemBaseUIController
{
	[AutoBind("./SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_styleCtrl;

	[AutoBind("./NumState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_numCtrl;

	[AutoBind("./NumState/Num", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numTxt;

	[AutoBind("./NameTextState/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameTxt;

	[AutoBind("./Force/ForceNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_forceTxt;

	[AutoBind("./HeadGroup/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image CharImage;

	[AutoBind("./HeadGroup/CharBgImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image RarityImage;

	[AutoBind("./HeadGroup/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform FrameImage;

	[AutoBind("./HeadGroup/LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text LevelText;

	[AutoBind("./NameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_nameTagDummy;

	[AutoBind("./PlaqueDummy", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_plaqueDummy;

	public UserSummary Summary { get; private set; }

	public void UpdateView(SBSectRankListUserSummaryInfo _1)
	{
		Summary = _1?.UserSummary;
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null }) || _1 == null)
		{
			return;
		}
		m_styleCtrl.SetToUIStateExtra((ItemIndex % 2 == 0) ? "White" : "Empty");
		string text;
		if (ItemIndex != 0)
		{
			if (ItemIndex == 1)
			{
				text = "two";
			}
			else
			{
				text = ((ItemIndex == 2) ? "three" : "Num");
			}
		}
		else
		{
			text = "one";
		}
		m_numCtrl.SetToUIStateExtra(text);
		m_numTxt.text = (ItemIndex + 1).ToString();
		m_nameTxt.text = _1.UserSummary.Name;
		m_forceTxt.text = _1.Force.ToString();
		UIUtility.SetPlayerHead(_1.UserSummary, CharImage, RarityImage, FrameImage, _1: false);
		LevelText.text = _1.UserSummary.Level.ToString();
		UIUtility.SetPlayerNameplate(m_nameTagDummy, _1.UserSummary.EquipTitleId);
		SBSectHomeUIUtil.AttachPlaquePrefab(m_plaqueDummy, _1.UserSummary.SBSectPlaqueStyleId);
	}
}
