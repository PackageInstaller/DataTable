using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulAbyssNewHardFirstHalfAchievementItemUIController : UIControllerBase
{
	private int m_assistId;

	[AutoBind("./IconButton/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_icon;

	[AutoBind("./IconButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_iconButton;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./TextScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	private event Action<int, GameObject> EventOnButtonClick;

	public void Init(Action<int, GameObject> p1)
	{
		m_iconButton.onClick.RemoveListener(OnButtonClick);
		m_iconButton.onClick.AddListener(OnButtonClick);
		EventOnButtonClick = null;
		EventOnButtonClick = p1;
	}

	public void UpdateItem(AbyssChallengeRoundInfo p1, int p2, int p3)
	{
		ConfigDataAbysslChallengeAchieveAssistInfo configDataAbysslChallengeAchieveAssistInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeAchieveAssistInfo(p1.AchievementRandomEffects.get_Item(p3));
		m_assistId = configDataAbysslChallengeAchieveAssistInfo?.ID ?? 0;
		m_icon.sprite = AssetUtility.GetSprite(configDataAbysslChallengeAchieveAssistInfo?.Icon);
		bool flag = p1.FirstHalfAchievementIds.Contains(p2);
		m_stateCtrl.SetToUIStateExtra(flag ? "Completed" : "Normal");
		ConfigDataBattleAchievementInfo configDataBattleAchievementInfo = ConfigDataLoader.Instance.GetConfigDataBattleAchievementInfo(p2);
		m_nameText.text = ConfigDataUtils._0024Shb(configDataBattleAchievementInfo.NameStrKey);
		m_descText.SetTextSafely(configDataBattleAchievementInfo.Desc);
	}

	private void OnButtonClick()
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_assistId, gameObject);
		}
	}
}
