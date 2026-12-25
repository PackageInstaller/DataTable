using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattlePlacementController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController StateCtrl;

	[AutoBind("./Detail/InfoGroup/InfoGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_panelStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx BlackBGButton;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx CloseButton;

	[AutoBind("./Detail/InfoGroup/JobInfoScrollView/Viewport/Content/IronGuardGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject Guard;

	[AutoBind("./Detail/InfoGroup/JobInfoScrollView/Viewport/Content/KnightGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject Swordsman;

	[AutoBind("./Detail/InfoGroup/JobInfoScrollView/Viewport/Content/YufengGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject Assassin;

	[AutoBind("./Detail/InfoGroup/JobInfoScrollView/Viewport/Content/FeatherGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject Rogue;

	[AutoBind("./Detail/InfoGroup/JobInfoScrollView/Viewport/Content/CurseMasterGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject Warlock;

	[AutoBind("./Detail/InfoGroup/JobInfoScrollView/Viewport/Content/ZhuYouGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject Physician;

	[AutoBind("./Detail/InfoGroup/JobInfoScrollView/Viewport/Content/DoujiangGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject Melee;

	[AutoBind("./Detail/InfoGroup/JobInfoScrollView/Viewport/Content/PoJunGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject Rider;

	[AutoBind("./Detail/InfoGroup/FightTipsScrollView/Viewport/Content/RestraintGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject Battle_Tip1;

	[AutoBind("./Detail/InfoGroup/FightTipsScrollView/Viewport/Content/GuardGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject Battle_Tip2;

	[AutoBind("./Detail/InfoGroup/FightTipsScrollView/Viewport/Content/TerrainGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject Battle_Tip3;

	[AutoBind("./Detail/InfoGroup/FightTipsScrollView/Viewport/Content/EventGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject Battle_Tip4;

	[AutoBind("./Detail/InfoGroup/FightTipsScrollView/Viewport/Content/MeleeLongRangeGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject Battle_Tip5;

	[AutoBind("./Detail/InfoGroup/InfoGroup/TopToggleGroup/RestraintTipsToggle", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_actorSignTabButton;

	[AutoBind("./Detail/InfoGroup/InfoGroup/TopToggleGroup/JobInfoToggle", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_careerTabButton;

	[AutoBind("./Detail/InfoGroup/InfoGroup/TopToggleGroup/FightTipsToggle", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_fightTabButton;

	public void UpdateView()
	{
		StateCtrl.SetToUIStateExtra("Show");
		ConfigDataBattleCareerExplainInfo explainInfo = GetExplainInfo(BattleCareerExplainType.BattleCareerExplainType_Guard);
		SetTitleAndDesc(explainInfo, Guard);
		ConfigDataBattleCareerExplainInfo explainInfo2 = GetExplainInfo(BattleCareerExplainType.BattleCareerExplainType_Swordsman);
		SetTitleAndDesc(explainInfo2, Swordsman);
		ConfigDataBattleCareerExplainInfo explainInfo3 = GetExplainInfo(BattleCareerExplainType.BattleCareerExplainType_Assassin);
		SetTitleAndDesc(explainInfo3, Assassin);
		ConfigDataBattleCareerExplainInfo explainInfo4 = GetExplainInfo(BattleCareerExplainType.BattleCareerExplainType_Rogue);
		SetTitleAndDesc(explainInfo4, Rogue);
		ConfigDataBattleCareerExplainInfo explainInfo5 = GetExplainInfo(BattleCareerExplainType.BattleCareerExplainType_Warlock);
		SetTitleAndDesc(explainInfo5, Warlock);
		ConfigDataBattleCareerExplainInfo explainInfo6 = GetExplainInfo(BattleCareerExplainType.BattleCareerExplainType_Physician);
		SetTitleAndDesc(explainInfo6, Physician);
		ConfigDataBattleCareerExplainInfo explainInfo7 = GetExplainInfo(BattleCareerExplainType.BattleCareerExplainType_Rider);
		SetTitleAndDesc(explainInfo7, Rider);
		ConfigDataBattleCareerExplainInfo explainInfo8 = GetExplainInfo(BattleCareerExplainType.BattleCareerExplainType_Melee);
		SetTitleAndDesc(explainInfo8, Melee);
		ConfigDataBattleCareerExplainInfo explainInfo9 = GetExplainInfo(BattleCareerExplainType.BattleCareerExplainType_Battle_Tip1);
		SetTitleAndDesc(explainInfo9, Battle_Tip1);
		ConfigDataBattleCareerExplainInfo explainInfo10 = GetExplainInfo(BattleCareerExplainType.BattleCareerExplainType_Battle_Tip2);
		SetTitleAndDesc(explainInfo10, Battle_Tip2);
		ConfigDataBattleCareerExplainInfo explainInfo11 = GetExplainInfo(BattleCareerExplainType.BattleCareerExplainType_Battle_Tip3);
		SetTitleAndDesc(explainInfo11, Battle_Tip3);
		ConfigDataBattleCareerExplainInfo explainInfo12 = GetExplainInfo(BattleCareerExplainType.BattleCareerExplainType_Battle_Tip4);
		SetTitleAndDesc(explainInfo12, Battle_Tip4);
		ConfigDataBattleCareerExplainInfo explainInfo13 = GetExplainInfo(BattleCareerExplainType.BattleCareerExplainType_Battle_Tip5);
		SetTitleAndDesc(explainInfo13, Battle_Tip5);
	}

	public void SetPanelState(string p1)
	{
		m_panelStateCtrl.SetToUIStateExtra(p1);
	}

	public UIProcess CreateUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(StateCtrl, "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	private ConfigDataBattleCareerExplainInfo GetExplainInfo(BattleCareerExplainType p1)
	{
		foreach (KeyValuePair<int, ConfigDataBattleCareerExplainInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBattleCareerExplainInfo())
		{
			if (item.Value.Type == p1)
			{
				return item.Value;
			}
		}
		return null;
	}

	private void SetTitleAndDesc(ConfigDataBattleCareerExplainInfo p1, GameObject p2)
	{
		if (p1 != null && !(null == p2))
		{
			p2.transform.Find("InfoText").GetComponent<Text>().text = ConfigDataUtils._0024Shb(p1.DescribleStrKey);
			p2.transform.Find("TitleGroup/TitleText").GetComponent<Text>().text = ConfigDataUtils._0024Shb(p1.TitleStrKey);
		}
	}
}
