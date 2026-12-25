using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameResidentRwdItemUICtrl : UIControllerBase
{
	[AutoBind("./ItemDummy/IconDummy", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_iconDummy;

	[AutoBind("./Text1", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./Text2", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_infoText;

	public void UpdateInfo(int p1)
	{
		ConfigDataBotGameResidentRewardInfo configDataBotGameResidentRewardInfo = ConfigDataLoader.Instance.GetConfigDataBotGameResidentRewardInfo(p1);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataBotGameResidentRewardInfo.RewardItemId);
		m_nameText.SetTextSafely(configDataItemInfo.ItemName);
		m_infoText.SetTextSafely(configDataBotGameResidentRewardInfo.Desc);
		CommonItemIconUIController.CreateItemIcon(m_iconDummy, new BagItem(configDataItemInfo.ItemType, configDataItemInfo.ID), p3: false, p4: true);
	}
}
