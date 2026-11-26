using System;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using LitJson;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellActivityFollowEntry : UIModule
{
	protected const string IMG_ICON = "img_icon";

	protected const string TXT_FOLLOW = "txt_follow";

	protected const string ON_CLICK_GOTO = "on_click_goto";

	protected const string ACTIVE_FOLLOW = "active_follow";

	protected const string ACTIVE_EMPTY = "active_empty";

	protected LImageBinderWrap<string> m_imgIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtFollow;

	protected LButtonBinderWrap<UnityAction> m_onClickGoto;

	protected GameObjectBinderWrapBool m_activeFollow;

	protected GameObjectBinderWrapBool m_activeEmpty;

	private int m_actId;

	private int m_clickRewardId;

	private int m_configId;

	private Action m_onReciveReward;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtFollow = new LTextMeshProUGUIBinderWrap<string>("txt_follow", bind);
		m_onClickGoto = new LButtonBinderWrap<UnityAction>("on_click_goto", bind);
		m_activeFollow = new GameObjectBinderWrapBool("active_follow", bind);
		m_activeEmpty = new GameObjectBinderWrapBool("active_empty", bind);
	}

	public override void Created()
	{
	}

	public override void OnOpen()
	{
		m_onClickGoto.Add = _OnClickGoto;
	}

	public override void OnClose()
	{
		m_onClickGoto.Remove = _OnClickGoto;
	}

	public void SetConfigId(int actId, int clickRewardId, int configId, Action action)
	{
		m_actId = actId;
		m_clickRewardId = clickRewardId;
		m_configId = configId;
		m_onReciveReward = action;
		_RefreshCell();
	}

	private void _RefreshCell()
	{
		m_activeEmpty.Value = m_configId == 0;
		m_activeFollow.Value = m_configId != 0;
		if (m_configId != 0)
		{
			TDGameEventsFollow data = TDBaseTable<TDGameEventsFollowTable, TDGameEventsFollow, int>.GetData(m_configId);
			if (!(data == null))
			{
				m_imgIcon.Value = data.icon[0];
				m_txtFollow.Value = data.name.ToString();
			}
		}
	}

	private void _OnClickGoto()
	{
		TDGameEventsFollow data = TDBaseTable<TDGameEventsFollowTable, TDGameEventsFollow, int>.GetData(m_configId);
		if (data == null)
		{
			return;
		}
		UIUtil.OpenCommonWebView(data.sdk.ToString());
		JsonData jsonData = new JsonData();
		jsonData.set_Item("activity_id", (JsonData)m_actId);
		jsonData.set_Item("sub_follow_id", (JsonData)m_configId);
		GameUtil.LogEvent("client_subscribe", jsonData);
		GameEventStore store = StoreManager.GetStore<GameEventStore>();
		GameEventData_Follow followStore = store.GetGameEventDataByClass<GameEventData_Follow>();
		if (followStore != null && !followStore.IsClaimed((uint)data.type))
		{
			TimerMgr.instance.Once((float _) =>
			{
				followStore.Req_ActivityFollowClick((uint)m_actId, (uint)m_configId, m_onReciveReward);
			}, 2f);
		}
	}
}
