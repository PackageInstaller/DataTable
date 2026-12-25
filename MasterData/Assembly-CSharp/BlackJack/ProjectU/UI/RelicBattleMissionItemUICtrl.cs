using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RelicBattleMissionItemUICtrl : UIControllerBase
{
	private int m_configId;

	public Action<int, GameObject> ActionOnClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_clickButton;

	[AutoBind("./TitleGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./DaCheng", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_completeGo;

	[AutoBind("./IconGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_clickButton.OnClick.AddListener(OnItemClick);
	}

	public void UpdateView(int p1, bool p2)
	{
		m_configId = p1;
		ConfigDataBattleAchievementInfo configDataBattleAchievementInfo = ConfigDataLoader.Instance.GetConfigDataBattleAchievementInfo(p1);
		m_nameText.SetTextSafely(configDataBattleAchievementInfo.Name);
		m_descText.SetTextSafely(configDataBattleAchievementInfo.Desc);
		m_completeGo.SetActiveSafely(p2);
		ConfigDataRelicBattleAchieveEffectInfo configDataRelicBattleAchieveEffectInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleAchieveEffectInfo(configDataBattleAchievementInfo.ID);
		if (configDataRelicBattleAchieveEffectInfo != null)
		{
			m_iconImage.sprite = AssetUtility.GetSprite(configDataRelicBattleAchieveEffectInfo.Icon);
		}
	}

	private void OnItemClick()
	{
		if (ActionOnClick != null)
		{
			ActionOnClick(m_configId, gameObject);
		}
	}
}
