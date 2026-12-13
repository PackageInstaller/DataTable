using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleResultFriendInfoUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_switchStateCtrl;

	[AutoBind("./LevelTitleText/LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_reputationText;

	[AutoBind("./NameGroup/PlayerNameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_playerNameText;

	[AutoBind("./Pattern_Image", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_patternImage;

	[AutoBind("./HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_heroImage;

	[AutoBind("./FrameHead_Dummy", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_frameDummy;

	[AutoBind("./LevelImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_levelText;

	[AutoBind("./AddButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_addButton;

	private string m_userId;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_addButton.onClick.AddListener(OnAddBtnClicked);
	}

	public void UpdateView(BattleResultDataCollection _1)
	{
		if (_1.friendAidRewardInfo == null)
		{
			this.SetActiveSafely(_1: false);
			return;
		}
		m_userId = _1.friendAidRewardInfo.FriendUserId;
		UIUtility.SetPlayerHeadIcon(_1.friendAidRewardInfo.HeadIcon, m_heroImage, m_patternImage, m_frameDummy.transform);
		m_playerNameText.text = _1.friendAidRewardInfo.FriendUserName;
		m_levelText.text = _1.friendAidRewardInfo.CharLevel.ToString();
		if (_1.friendAidRewardInfo.IsFriend)
		{
			m_reputationText.text = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_FriendAssistanceFriendReward).ToString();
		}
		else
		{
			m_reputationText.text = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_FriendAssistanceStrangerReward).ToString();
		}
		m_mainStateCtrl.SetToUIStateExtra("Show");
		m_switchStateCtrl.SetToUIStateExtra(_1.friendAidRewardInfo.IsFriend ? "Friend" : "NotFriend");
	}

	private void OnAddBtnClicked()
	{
		FriendAddNetTask friendAddNetTask = new FriendAddNetTask(new List<string> { m_userId });
		friendAddNetTask.EventOnStop += (Task task) =>
		{
			FriendAddNetTask friendAddNetTask2 = task as FriendAddNetTask;
			if (friendAddNetTask2.Result == 0)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_Friend_InviteFriendSuccess);
				m_addButton.interactable = false;
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(friendAddNetTask2.Result);
			}
		};
		friendAddNetTask.Start();
	}
}
