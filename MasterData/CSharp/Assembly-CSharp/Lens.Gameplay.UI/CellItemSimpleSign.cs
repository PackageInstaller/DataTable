using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellItemSimpleSign : UIModule
{
	protected const string ROOT = "root";

	protected const string IMG_NORMAL_NODE = "img_normalNode";

	protected const string IMG_CAN_RECEIVE_NODE = "img_canReceiveNode";

	protected const string TEXT_DAY = "text_day";

	protected const string IMG_ICON = "img_icon";

	protected const string TEXT_NUM = "text_num";

	protected const string BUTTON_SIGN = "button_sign";

	protected const string IMG_LOCK_NODE = "img_lockNode";

	protected const string IMG_GET = "img_get";

	protected const string BUTTON_SIGN_HOVER = "button_signHover";

	protected GameObjectBinderWrapBool m_root;

	protected GameObjectBinderWrapBool m_imgNormalNode;

	protected GameObjectBinderWrapBool m_imgCanReceiveNode;

	protected LTextMeshProUGUIBinderWrap<string> m_textDay;

	protected LImageBinderWrap<string> m_imgIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_textNum;

	protected LButtonBinderWrap<UnityAction> m_buttonSign;

	protected GameObjectBinderWrapBool m_imgLockNode;

	protected GameObjectBinderWrapBool m_imgGet;

	protected LButtonBinderWrap<UnityAction> m_buttonSignHover;

	protected const string ANIMATION = "animation";

	protected const string TEXT_STATE = "text_state";

	protected Animation m_animation;

	protected LTextMeshProUGUI m_textState;

	private const string NormalColor = "#8b6f7b";

	private const string IsReceivedColor = "#9f9f9f";

	private List<RewardData> m_rewards;

	private GameEventRewardState m_state;

	public override void BindComponent()
	{
		base.BindComponent();
		m_animation = bind.GetComponent<Animation>("animation");
		m_textState = bind.GetComponent<LTextMeshProUGUI>("text_state");
		m_root = new GameObjectBinderWrapBool("root", bind);
		m_imgNormalNode = new GameObjectBinderWrapBool("img_normalNode", bind);
		m_imgCanReceiveNode = new GameObjectBinderWrapBool("img_canReceiveNode", bind);
		m_textDay = new LTextMeshProUGUIBinderWrap<string>("text_day", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_textNum = new LTextMeshProUGUIBinderWrap<string>("text_num", bind);
		m_buttonSign = new LButtonBinderWrap<UnityAction>("button_sign", bind);
		m_imgLockNode = new GameObjectBinderWrapBool("img_lockNode", bind);
		m_imgGet = new GameObjectBinderWrapBool("img_get", bind);
		m_buttonSignHover = new LButtonBinderWrap<UnityAction>("button_signHover", bind);
	}

	public override void Created()
	{
		m_buttonSign.Add = OnClick_CheckSignRewardTip;
		m_buttonSignHover.Add = OnHoverSign;
	}

	public override void OnClose()
	{
		m_buttonSign.Remove = OnClick_CheckSignRewardTip;
		m_buttonSignHover.Remove = OnHoverSign;
	}

	public void SetData(GameEventRewardState state)
	{
		m_state = state;
		RefreshView();
		RefreshState();
	}

	protected virtual void RefreshView()
	{
		TDGameEventsReward data = TDBaseTable<TDGameEventsRewardTable, TDGameEventsReward, int>.GetData(m_state.reward_id);
		m_rewards = DataUtil.ParseRewardConfig(data.rewardShow);
		if (m_rewards != null && m_rewards.Count > 0)
		{
			RewardData data2 = m_rewards.get_Item(0);
			m_imgIcon.Value = RewardUtil.GetRewardIcon(data2);
			m_textNum.Value = $"x{data2.itemNum}";
		}
		string[] array = data.finishCondition.Split('|');
		if (array.Length > 2)
		{
			m_textDay.Value = array[2].PadLeft(2, '0');
		}
		else
		{
			m_textDay.Value = string.Empty;
		}
	}

	private void RefreshState()
	{
		switch (m_state.reward_state)
		{
		case ActivityRewardState.ArsFinish:
			m_imgNormalNode.Value = false;
			m_imgCanReceiveNode.Value = true;
			m_imgLockNode.Value = false;
			m_imgGet.Value = true;
			m_textState.transform.ActiveTrans(isActive: false);
			break;
		case ActivityRewardState.ArsRewarded:
			m_imgNormalNode.Value = true;
			m_imgCanReceiveNode.Value = false;
			m_imgLockNode.Value = true;
			m_imgGet.Value = false;
			m_textState.transform.ActiveTrans(isActive: true);
			m_textState.text = GameUtil.FillColor(TDWordsTable.GetValue("ui_day_attendance_2d_receive2"), "#9f9f9f");
			break;
		default:
			m_imgNormalNode.Value = true;
			m_imgCanReceiveNode.Value = false;
			m_imgLockNode.Value = false;
			m_imgGet.Value = false;
			m_textState.transform.ActiveTrans(isActive: true);
			m_textState.text = GameUtil.FillColor(TDWordsTable.GetValue("ui_day_attendance_2d_receive0"), "#8b6f7b");
			break;
		}
	}

	private void OnClick_CheckSignRewardTip()
	{
		if (m_state.reward_state != ActivityRewardState.ArsFinish)
		{
			if (m_rewards != null && m_rewards.Count > 0)
			{
				RewardData rewardData = m_rewards.get_Item(0);
				LuaShitManager.L_ItemTplManager.DoAction("showInfoTip", rewardData.itemType, rewardData.itemId);
			}
			return;
		}
		AudioManager.Play("Play_SFX_System_UI_Event_SignInReward_Claim");
		int reward_group_id = m_state.reward_group_id;
		StoreManager.GetStore<GameEventStore>().TryGetGameEventData(reward_group_id, out var gameEventData);
		if (gameEventData == null)
		{
			return;
		}
		List<GameEventRewardState> allRewardStates = gameEventData.GetAllRewardStates();
		List<uint> list = new List<uint>();
		foreach (GameEventRewardState item in allRewardStates)
		{
			if (item.reward_state == ActivityRewardState.ArsFinish)
			{
				list.Add((uint)item.reward_id);
			}
		}
		if (list.Count != 0)
		{
			StoreManager.GetStore<GameEventStore>().ActivityRewardGet(list.ToArray(), (uint)reward_group_id);
		}
	}

	private void OnHoverSign()
	{
		AudioManager.Play("Play_SFX_System_UI_Event_SignInReward_Glance");
	}
}
