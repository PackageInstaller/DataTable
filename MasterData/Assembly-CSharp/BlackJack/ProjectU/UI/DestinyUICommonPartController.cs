using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DestinyUICommonPartController : UIControllerBase
{
	public Action<int> OnSelectCharAction;

	private StaticActor m_curShowActor;

	private CharacterNameGroupPanel m_namePanelCtrl;

	private DestinyUIHeroListController m_heroLstCtrl;

	[AutoBind("./Margin/HeroListPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_panelHeroList;

	[AutoBind("./HeroNamePanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_panelHeroName;

	[AutoBind("./ItemGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtFetterPts;

	[AutoBind("./ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiBtnGroup;

	[AutoBind("./ButtonGroup/AstrologyButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_uiAstroBtn;

	[AutoBind("./ButtonGroup/FootprintButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_uiFootBtn;

	[AutoBind("./HeroListButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_uiHeroListBtn;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootUIState;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_uiBackBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_namePanelCtrl = GameObjectUtility.AddControllerToGameObject<CharacterNameGroupPanel>(m_panelHeroName);
		m_heroLstCtrl = GameObjectUtility.AddControllerToGameObject<DestinyUIHeroListController>(m_panelHeroList);
		m_heroLstCtrl.EventOnUpdateViewInListAndDetail += OnSelectChar;
		m_uiHeroListBtn.onClick.AddListener(OnShowHeroList);
	}

	public void Show(StaticActor _1)
	{
		m_namePanelCtrl.ShowCharacter(_1);
		m_curShowActor = _1;
		m_rootUIState.SetToUIStateExtra("ButtonGroup");
	}

	public void UpdateState()
	{
		GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (m_curShowActor != null)
		{
			m_txtFetterPts.text = m_curShowActor._0024LKd().ToString();
		}
	}

	public void OnShowHeroList()
	{
		m_rootUIState.SetToUIStateExtra("HeroList");
		m_heroLstCtrl.Show(m_curShowActor._0024MIC());
	}

	public void HideHeroList()
	{
		m_rootUIState.SetToUIStateExtra("ButtonGroup");
	}

	public void ToAstroState()
	{
		m_uiBtnGroup.SetToUIStateExtra("AstrologyFront");
	}

	public void ToFootPrintState()
	{
		m_uiBtnGroup.SetToUIStateExtra("FootprintFront");
	}

	private void OnSelectChar(int _1)
	{
		if (OnSelectCharAction != null)
		{
			OnSelectCharAction(_1);
		}
	}
}
