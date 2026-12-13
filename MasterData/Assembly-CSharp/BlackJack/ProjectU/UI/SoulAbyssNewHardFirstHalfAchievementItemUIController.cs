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

	public void Init(Action<int, GameObject> _1)
	{
		m_iconButton.onClick.RemoveListener(OnButtonClick);
		m_iconButton.onClick.AddListener(OnButtonClick);
		EventOnButtonClick = null;
		EventOnButtonClick = _1;
	}

	public void UpdateItem(AbyssChallengeRoundInfo _1, int _1, int _1)
	{
		ConfigDataAbysslChallengeAchieveAssistInfo configDataAbysslChallengeAchieveAssistInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeAchieveAssistInfo(_1.AchievementRandomEffects.get_Item(_1));
		m_assistId = configDataAbysslChallengeAchieveAssistInfo?.ID ?? 0;
		m_icon.sprite = AssetUtility.GetSprite(configDataAbysslChallengeAchieveAssistInfo?.Icon);
		bool flag = _1.FirstHalfAchievementIds.Contains(_1);
		m_stateCtrl.SetToUIStateExtra(flag ? "Completed" : "Normal");
		ConfigDataBattleAchievementInfo configDataBattleAchievementInfo = ConfigDataLoader.Instance.GetConfigDataBattleAchievementInfo(_1);
		m_nameText.text = ConfigDataUtils._0024kGb(configDataBattleAchievementInfo.NameStrKey);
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
