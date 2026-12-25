using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleRelicBattleMissionUICtrl : UIControllerBase
{
	private Action m_endAction;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_blackBGButton;

	[AutoBind("./Root/PanelGroup/EffectDetail/ItemGroup/TitleGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./Root/PanelGroup/EffectDetail/ItemGroup/ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_descText;

	[AutoBind("./Root/PanelGroup/EffectDetail/ItemGroup/IconGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_iconImage;

	[AutoBind("./Root/PanelGroup/ClickDetail/ItemGroup/TitleGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_effectNameText;

	[AutoBind("./Root/PanelGroup/ClickDetail/ItemGroup/EffectImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_effectImage;

	[AutoBind("./Root/PanelGroup/ClickDetail/ItemGroup/ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_effectDescText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_blackBGButton.onClick.AddListener(OnCloseClick);
	}

	public void ShowOrHideUI(bool p1, int p2, Action p3)
	{
		TriggerEndAction();
		if (!p1)
		{
			m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
			return;
		}
		m_endAction = p3;
		m_mainStateCtrl.SetToUIStateExtra("Show", p2: false, p3: false);
		ConfigDataBattleAchievementInfo configDataBattleAchievementInfo = ConfigDataLoader.Instance.GetConfigDataBattleAchievementInfo(p2);
		ConfigDataRelicBattleAchieveEffectInfo configDataRelicBattleAchieveEffectInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleAchieveEffectInfo(p2);
		if (configDataRelicBattleAchieveEffectInfo != null)
		{
			m_nameText.SetTextSafely(configDataBattleAchievementInfo.Name);
			m_descText.SetTextSafely(configDataBattleAchievementInfo.Desc);
			Sprite sprite = AssetUtility.GetSprite(configDataRelicBattleAchieveEffectInfo.Icon);
			m_iconImage.sprite = sprite;
			m_effectImage.sprite = sprite;
			m_effectNameText.SetTextSafely(configDataRelicBattleAchieveEffectInfo.Name);
			m_effectDescText.SetTextSafely(configDataRelicBattleAchieveEffectInfo.Desc);
		}
	}

	private void OnCloseClick()
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
		TriggerEndAction();
	}

	private void TriggerEndAction()
	{
		if (m_endAction != null)
		{
			Action endAction = m_endAction;
			m_endAction = null;
			endAction();
		}
	}
}
