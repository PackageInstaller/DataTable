using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameMissionIconItemUIController : UIControllerBase
{
	public Action<int> ActionOnMissionItemBtnClick;

	private int m_missionId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_iconState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_missionItemBtn;

	[AutoBind("./Group/ItemIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_missionIcon;

	[AutoBind("./Group/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_missionName;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_missionItemBtn.AddClickListener(OnMissionItemBtnClick);
	}

	public void FillInfo(int p1, BotGameMissionIconState p2 = BotGameMissionIconState.Normal)
	{
		m_missionId = p1;
		ConfigDataBotGameMissionInfo configDataBotGameMissionInfo = ConfigDataLoader.Instance.GetConfigDataBotGameMissionInfo(p1);
		if (configDataBotGameMissionInfo != null)
		{
			m_iconState.SetToUIStateExtra(p2.ToString());
			m_missionName.SetTextSafely(configDataBotGameMissionInfo.MissionTitle);
			if (!string.IsNullOrEmpty(configDataBotGameMissionInfo.Icon))
			{
				m_missionIcon.SetSpriteSafely(AssetUtility.GetAsset<Sprite>(configDataBotGameMissionInfo.Icon));
			}
		}
	}

	private void OnMissionItemBtnClick()
	{
		ActionOnMissionItemBtnClick?.Invoke(m_missionId);
	}
}
