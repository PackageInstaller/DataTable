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

	public void UpdateView(ArenaTopRankUserSummary _1, int _1)
	{
		m_switchState.SetToUIStateExtra((_1 % 2 == 1) ? "White" : "Normal");
		m_rankValue.text = _1.ToString();
		m_selfRankUIState.SetToUIStateExtra(ArenaHelper._0024fDb(_1), true);
		m_nameValue.text = _1.UserSummary.Name;
		UIUtility.SetPlayerNameplate(m_nameTagDummy, _1.UserSummary.EquipTitleId);
		m_levelValue.text = _1.UserSummary.Level.ToString();
		UIUtility.SetPlayerHeadIcon(_1.UserSummary, m_headIcon, m_rarityImage, m_headFrameDummy);
		m_integralValue.text = _1.ArenaPoints.ToString();
	}

	public void Init()
	{
		ScrollItemCtrl = gameObject.GetComponent<ScrollItemBaseUIController>();
		ScrollItemCtrl.Init(this);
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
	{
		if (ScrollItemCtrl == null)
		{
			ScrollItemCtrl = gameObject.GetComponent<ScrollItemBaseUIController>();
		}
		ScrollItemCtrl.EventOnUIItemNeedFill = _1;
	}
}
