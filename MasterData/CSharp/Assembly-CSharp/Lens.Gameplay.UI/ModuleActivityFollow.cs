using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.UI.Util;
using Lens.Gameplay.Utility;
using MJUnionSDK;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleActivityFollow : ModuleGameEvent_Base
{
	protected const string LIST_FOLLOW = "list_follow";

	protected const string TXT_FOLLOW = "txt_follow";

	protected const string ACTIVE_GOT = "active_got";

	protected const string ACITVE_BG = "acitve_bg";

	protected const string IMG_ICON = "img_icon";

	protected LListBinderModuleWrap<CellActivityFollowEntry> m_listFollow;

	protected LTextMeshProUGUIBinderWrap<string> m_txtFollow;

	protected GameObjectBinderWrapBool m_activeGot;

	protected GameObjectBinderWrapBool m_acitveBg;

	protected LImageBinderWrap<string> m_imgIcon;

	protected const string ICON = "icon";

	protected UIDarkenSafeHelper m_icon;

	private int m_actId;

	private int m_clickRewardId;

	private List<int> m_listData;

	private TDGameEventsFollowGroup m_followGroupData;

	private const int CONFIG_TYPE = 2;

	private const int MAX_CONFIG_NUM = 4;

	public override void BindComponent()
	{
		base.BindComponent();
		m_icon = bind.GetComponent<UIDarkenSafeHelper>("icon");
		m_listFollow = new LListBinderModuleWrap<CellActivityFollowEntry>("list_follow", bind, this);
		m_txtFollow = new LTextMeshProUGUIBinderWrap<string>("txt_follow", bind);
		m_activeGot = new GameObjectBinderWrapBool("active_got", bind);
		m_acitveBg = new GameObjectBinderWrapBool("acitve_bg", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listFollow.Dispose();
	}

	public override void OnOpen()
	{
		m_listFollow.SetOnAddAction(_OnListFollowAdd);
	}

	public override void OnClose()
	{
		m_listFollow.SetOnAddAction(null);
	}

	public override void SetActId(int actId, bool isRefresh)
	{
		m_actId = actId;
		_RefreshModule();
	}

	private void _RefreshModule()
	{
		m_acitveBg.Value = ResolutionUtility.CheckSuperWidthScreen();
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_actId);
		if (data == null)
		{
			return;
		}
		m_followGroupData = TDBaseTable<TDGameEventsFollowGroupTable, TDGameEventsFollowGroup, int>.GetData(data.systemId);
		if (m_followGroupData == null)
		{
			return;
		}
		if (m_listData == null)
		{
			m_listData = new List<int>();
		}
		m_listData.Clear();
		string platform = AppConfigManager.Platform.ToString();
		string channelCode = MJSDKManager.GetChannelCode();
		string subChannelCode = MJSDKManager.GetSubChannelCode();
		foreach (int item in m_followGroupData.showType)
		{
			TDGameEventsFollow data2 = TDBaseTable<TDGameEventsFollowTable, TDGameEventsFollow, int>.GetData(item);
			if (!(data2 == null) && data2.type == 2 && _GetIsNotBlackList(data2, platform, channelCode, subChannelCode))
			{
				m_listData.Add(item);
			}
		}
		while (m_listData.Count < 4)
		{
			m_listData.Add(0);
		}
		m_listFollow.Count = m_listData.Count;
		_RefreshReward();
	}

	private void _RefreshReward()
	{
		m_activeGot.Value = _GetIsReward();
		if (m_activeGot.Value)
		{
			m_icon.SetGray();
		}
		else
		{
			m_icon.ResetColors();
		}
		if (!(m_followGroupData != null) || m_followGroupData.followReward.Count <= 0)
		{
			return;
		}
		int num = m_followGroupData.followReward.get_Item(0);
		TDGameEventsReward data = TDBaseTable<TDGameEventsRewardTable, TDGameEventsReward, int>.GetData(num);
		if (!(data == null))
		{
			List<RewardData> list = DataUtil.ParseRewardConfig(data.rewardShow);
			if (list != null && list.Count != 0)
			{
				string rewardName = RewardUtil.GetRewardName(list.get_Item(0));
				m_imgIcon.Value = RewardUtil.GetRewardIcon(list.get_Item(0));
				m_clickRewardId = num;
				m_txtFollow.Value = string.Format(TDWordsTable.GetValue("ui_activity_follow_group01"), rewardName, list.get_Item(0).itemNum);
			}
		}
	}

	private bool _GetIsNotBlackList(TDGameEventsFollow followConfig, string platform, string channelCode, string subchannelCode)
	{
		List<List<string>> blackList = followConfig.GetBlackList();
		if (blackList.Count < 2)
		{
			return true;
		}
		foreach (List<string> item in blackList)
		{
			if (blackList.Count >= 2 && item.get_Item(0) == platform && item.get_Item(1) == channelCode && item.get_Item(2) == subchannelCode)
			{
				return false;
			}
		}
		return true;
	}

	private bool _GetIsReward()
	{
		return StoreManager.GetStore<GameEventStore>().GetGameEventDataByClass<GameEventData_Follow>()?.IsClaimed(2u) ?? false;
	}

	private void _OnListFollowAdd(GameObject go, int index, bool isAnim, CellActivityFollowEntry cell)
	{
		if (index >= 0 && index < m_listData.Count)
		{
			cell.SetConfigId(m_actId, m_clickRewardId, m_listData.get_Item(index), _RefreshReward);
		}
	}
}
