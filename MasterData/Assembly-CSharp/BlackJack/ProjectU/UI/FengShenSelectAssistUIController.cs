using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FengShenSelectAssistUIController : UIControllerBase
{
	private int m_assistCharId;

	private GameObjectPool<FengShenSelectAssistItemUIController> m_heroPool = new GameObjectPool<FengShenSelectAssistItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Detail/SelectOneHeroText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_tipTxt;

	[AutoBind("./Detail/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleTxt;

	[AutoBind("./Detail/SelectButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_selectBtn;

	[AutoBind("./Detail/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Detail/ScrollView/Viewport/Content/Item", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_item;

	public int AssistCharId
	{
		get
		{
			return m_assistCharId;
		}
		private set
		{
			m_assistCharId = value;
			m_tipTxt.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_FengShenTip1), (m_assistCharId > 0) ? "1/1" : "0/1");
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_heroPool.Setup(m_item, m_content);
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	public void UpdatePanel()
	{
		AssistCharId = 0;
		m_selectBtn.GetComponent<UIGraphicGrayComponent>().SetGrayState(_1: true);
		m_selectBtn.interactable = false;
		FengShenRoundInfo roundInfo = FengShenGameUtil.GetRoundInfo();
		ConfigDataFengShenAssistListInfo assistListConfig = FengShenGameUtil.GetAssistListConfig();
		if (assistListConfig == null)
		{
			return;
		}
		bool  = false;
		for (int i = 0; i < assistListConfig.SelectList.Count; i++)
		{
			FengShenSelectAssistItemUIController fengShenSelectAssistItemUIController = m_heroPool.Refresh(i, out );
			if ()
			{
				fengShenSelectAssistItemUIController.EventOnClick += SelectHero;
			}
			StaticActor staticActor = GameStaticVar.gamePlayer._0024Jwd(assistListConfig.SelectList.get_Item(i), roundInfo.Round, roundInfo.TeamLevel) as StaticActor;
			fengShenSelectAssistItemUIController.SetHeroInfo(new CharacterShowInfo(staticActor, _1: true));
			fengShenSelectAssistItemUIController.SelectHeroInfo(null);
		}
		m_heroPool.DeactiveFrom(assistListConfig.SelectList.Count);
		m_titleTxt.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_FengShenTip2), UIUtility.GetSingleChineseNumber(roundInfo.Loop + 1));
	}

	private void SelectHero(CharacterShowInfo _1)
	{
		AssistCharId = _1.m_confInfo.ID;
		List<FengShenSelectAssistItemUIController> list = m_heroPool.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			list.get_Item(i).SelectHeroInfo(_1);
		}
		m_selectBtn.GetComponent<UIGraphicGrayComponent>().SetGrayState(_1: false);
		m_selectBtn.interactable = true;
	}
}
