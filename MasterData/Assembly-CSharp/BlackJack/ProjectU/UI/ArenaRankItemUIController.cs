using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArenaRankItemUIController : UIControllerBase
{
	[AutoBind("./NumState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selfRankUIState;

	[AutoBind("./SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_switchState;

	[AutoBind("./NumState/Rank", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rankValue;

	[AutoBind("./RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage;

	[AutoBind("./CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headIcon;

	[AutoBind("./CharImage/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_headFrameDummy;

	[AutoBind("./LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelValue;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameValue;

	[AutoBind("./NameTagDummy", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_nameTagDummy;

	[AutoBind("./IntegralValue", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_integralValue;

	public ScrollItemBaseUIController ScrollItemCtrl { get; set; }

	public void UpdateView(ArenaTopRankUserSummary p1, int p2)
	{
		m_switchState.SetToUIStateExtra((p2 % 2 == 1) ? "White" : "Normal");
		m_rankValue.text = p2.ToString();
		m_selfRankUIState.SetToUIStateExtra(ArenaHelper._0024meb(p2), p2: true);
		m_nameValue.text = p1.UserSummary.Name;
		UIUtility.SetPlayerNameplate(m_nameTagDummy, p1.UserSummary.EquipTitleId);
		m_levelValue.text = p1.UserSummary.Level.ToString();
		UIUtility.SetPlayerHeadIcon(p1.UserSummary, m_headIcon, m_rarityImage, m_headFrameDummy);
		m_integralValue.text = p1.ArenaPoints.ToString();
	}

	public void Init()
	{
		ScrollItemCtrl = gameObject.GetComponent<ScrollItemBaseUIController>();
		ScrollItemCtrl.Init(this);
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> p1)
	{
		if (ScrollItemCtrl == null)
		{
			ScrollItemCtrl = gameObject.GetComponent<ScrollItemBaseUIController>();
		}
		ScrollItemCtrl.EventOnUIItemNeedFill = p1;
	}
}
