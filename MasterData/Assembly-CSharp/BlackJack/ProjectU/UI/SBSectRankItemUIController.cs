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

	public void UpdateView(SBSectRankListUserSummaryInfo p1)
	{
		Summary = p1?.UserSummary;
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null }) || p1 == null)
		{
			return;
		}
		m_styleCtrl.SetToUIStateExtra((ItemIndex % 2 == 0) ? "White" : "Empty");
		string p2;
		if (ItemIndex != 0)
		{
			if (ItemIndex == 1)
			{
				p2 = "two";
			}
			else
			{
				p2 = ((ItemIndex == 2) ? "three" : "Num");
			}
		}
		else
		{
			p2 = "one";
		}
		m_numCtrl.SetToUIStateExtra(p2);
		m_numTxt.text = (ItemIndex + 1).ToString();
		m_nameTxt.text = p1.UserSummary.Name;
		m_forceTxt.text = p1.Force.ToString();
		UIUtility.SetPlayerHead(p1.UserSummary, CharImage, RarityImage, FrameImage, p5: false);
		LevelText.text = p1.UserSummary.Level.ToString();
		UIUtility.SetPlayerNameplate(m_nameTagDummy, p1.UserSummary.EquipTitleId);
		SBSectHomeUIUtil.AttachPlaquePrefab(m_plaqueDummy, p1.UserSummary.SBSectPlaqueStyleId);
	}
}
