using System.Globalization;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellMailItem : UIModule
{
	protected const string ICON = "icon";

	protected const string TITLE = "title";

	protected const string TIME = "time";

	protected const string SENDER = "sender";

	protected const string NO_REWARD_UNREAD = "noRewardUnread";

	protected const string NO_REWARD_READ = "noRewardRead";

	protected const string ICON_ACT = "iconAct";

	protected const string SENDER_ALPHA = "senderAlpha";

	protected const string TIME_ALPHA = "timeAlpha";

	protected const string TITLE_ALPHA = "titleAlpha";

	protected const string NO_READ = "noRead";

	protected const string REWARD_MASK = "rewardMask";

	protected const string CAN_REWARD = "canReward";

	protected const string COLLECT_ICON_ACTIVE = "collectIconActive";

	protected const string READ_ACTIVE = "readActive";

	protected const string RED_DOT_ACTIVE = "redDotActive";

	protected const string UNSELECTED_BG_ACTIVE = "unselectedBgActive";

	protected const string SELECTED_BG_ACTIVE = "selectedBgActive";

	protected const string ON_CLICK_TOGGLE_BTN = "onClick_toggleBtn";

	protected LImageBinderWrap<string> m_icon;

	protected LTextMeshProUGUIBinderWrap<string> m_title;

	protected LTextMeshProUGUIBinderWrap<string> m_time;

	protected LTextMeshProUGUIBinderWrap<string> m_sender;

	protected GameObjectBinderWrapBool m_noRewardUnread;

	protected GameObjectBinderWrapBool m_noRewardRead;

	protected GameObjectBinderWrapBool m_iconAct;

	protected LTextMeshProUGUIBinderWrap<string> m_senderAlpha;

	protected LTextMeshProUGUIBinderWrap<string> m_timeAlpha;

	protected LTextMeshProUGUIBinderWrap<string> m_titleAlpha;

	protected GameObjectBinderWrapBool m_noRead;

	protected GameObjectBinderWrapBool m_rewardMask;

	protected GameObjectBinderWrapBool m_canReward;

	protected GameObjectBinderWrapBool m_collectIconActive;

	protected GameObjectBinderWrapBool m_readActive;

	protected GameObjectBinderWrapBool m_redDotActive;

	protected GameObjectBinderWrapBool m_unselectedBgActive;

	protected GameObjectBinderWrapBool m_selectedBgActive;

	protected LButtonBinderWrap<UnityAction> m_onClickToggleBtn;

	protected const string TRANS = "trans";

	protected RectTransform m_trans;

	public ulong m_guid;

	private bool _checkMark;

	public override void BindComponent()
	{
		base.BindComponent();
		m_trans = bind.GetComponent<RectTransform>("trans");
		m_icon = new LImageBinderWrap<string>("icon", bind);
		m_title = new LTextMeshProUGUIBinderWrap<string>("title", bind);
		m_time = new LTextMeshProUGUIBinderWrap<string>("time", bind);
		m_sender = new LTextMeshProUGUIBinderWrap<string>("sender", bind);
		m_noRewardUnread = new GameObjectBinderWrapBool("noRewardUnread", bind);
		m_noRewardRead = new GameObjectBinderWrapBool("noRewardRead", bind);
		m_iconAct = new GameObjectBinderWrapBool("iconAct", bind);
		m_senderAlpha = new LTextMeshProUGUIBinderWrap<string>("senderAlpha", bind);
		m_timeAlpha = new LTextMeshProUGUIBinderWrap<string>("timeAlpha", bind);
		m_titleAlpha = new LTextMeshProUGUIBinderWrap<string>("titleAlpha", bind);
		m_noRead = new GameObjectBinderWrapBool("noRead", bind);
		m_rewardMask = new GameObjectBinderWrapBool("rewardMask", bind);
		m_canReward = new GameObjectBinderWrapBool("canReward", bind);
		m_collectIconActive = new GameObjectBinderWrapBool("collectIconActive", bind);
		m_readActive = new GameObjectBinderWrapBool("readActive", bind);
		m_redDotActive = new GameObjectBinderWrapBool("redDotActive", bind);
		m_unselectedBgActive = new GameObjectBinderWrapBool("unselectedBgActive", bind);
		m_selectedBgActive = new GameObjectBinderWrapBool("selectedBgActive", bind);
		m_onClickToggleBtn = new LButtonBinderWrap<UnityAction>("onClick_toggleBtn", bind);
	}

	public override void Created()
	{
		m_onClickToggleBtn.Add = OnToggleBtnClick;
	}

	public override void OnClose()
	{
		base.OnClose();
		if (options is CellMailItemParams cellMailItemParams && cellMailItemParams.choiceComp != null)
		{
			RectTransform trans = GetTrans();
			if (cellMailItemParams.choiceComp.followTarget == trans)
			{
				cellMailItemParams.choiceComp.followTarget = null;
				cellMailItemParams.choiceComp.gameObject.SetActive(value: false);
			}
		}
	}

	private void OnToggleBtnClick()
	{
		if (parent is PageMail pageMail && options is CellMailItemParams cellMailItemParams)
		{
			pageMail.OnCellMailItemToggleBtnClick(cellMailItemParams.guid, GetTrans());
		}
	}

	public override void SetOptions(UIModuleOptions options)
	{
		base.SetOptions(options);
		if (options is CellMailItemParams cellMailItemParams)
		{
			m_guid = cellMailItemParams.guid;
		}
		Refresh();
	}

	public RectTransform GetTrans()
	{
		return m_trans;
	}

	public void Refresh()
	{
		if (!(options is CellMailItemParams cellMailItemParams) || cellMailItemParams.choiceComp == null)
		{
			return;
		}
		MailStore store = StoreManager.GetStore<MailStore>();
		if (!store.TryGetCachedMail(cellMailItemParams.guid, out var mail))
		{
			ClearInvalidMailView(cellMailItemParams);
			return;
		}
		if (!store.CheckMailEffectValid(mail))
		{
			ClearInvalidMailView(cellMailItemParams);
			return;
		}
		(bool, int, float) leftDayAndHour = TimeUtility.GetLeftDayAndHour(mail.m_effecttm + mail.m_createtm);
		if (!(leftDayAndHour.Item3 > 0f) && mail.m_effecttm != 0 && !mail.m_collect)
		{
			return;
		}
		string value = string.Empty;
		string empty = string.Empty;
		TDMail mailConfig = store.GetMailConfig(mail, "CellMailItem");
		string empty2 = string.Empty;
		if (mailConfig.rowOffset > 0 && (mailConfig.type == 1 || mailConfig.type == 4 || mailConfig.type == 3 || mailConfig.type == 6))
		{
			if (mailConfig.id == 20101 || mailConfig.id == 20102 || mailConfig.id == 20103)
			{
				if (mail.m_args != null && mail.m_args.Count >= 5)
				{
					string value2 = TDBaseTable<TDPetTable, TDPet, int>.GetData((int)mail.m_args.get_Item(3).attrId).name.value;
					value = string.Format(TDBaseTable<TDMailBonusCTable, TDMailBonusC, int>.GetData(mailConfig.title).words.value, value2);
				}
			}
			else if (mailConfig.id == 2)
			{
				if (mail.m_args.Count >= 2)
				{
					_ = mail.m_args.get_Item(0).strVal;
					int attrId = (int)mail.m_args.get_Item(1).attrId;
					if (attrId > 0)
					{
						string value3 = TDBaseTable<TDGmCustomizedtextListTable, TDGmCustomizedtextList, int>.GetData(attrId).functionName.value;
						value = string.Format(TDBaseTable<TDMailBonusCTable, TDMailBonusC, int>.GetData(mailConfig.title).words.value, value3, value3);
					}
					else
					{
						value = TDBaseTable<TDMailBonusCTable, TDMailBonusC, int>.GetData(mailConfig.title).words.value;
					}
				}
				else
				{
					value = TDBaseTable<TDMailBonusCTable, TDMailBonusC, int>.GetData(mailConfig.title).words.value;
				}
			}
			else
			{
				value = TDBaseTable<TDMailBonusCTable, TDMailBonusC, int>.GetData(mailConfig.title).words.value;
			}
			empty2 = TruncateUTF8(TDBaseTable<TDMailBonusCTable, TDMailBonusC, int>.GetData(mailConfig.name).words.value, 12).text;
		}
		else
		{
			value = mail.m_title;
			empty2 = TruncateUTF8(mail.m_senderId, 12).text;
		}
		empty = empty2;
		string value4 = string.Empty;
		if (leftDayAndHour.Item3 > 0f)
		{
			value4 = ((!leftDayAndHour.Item1) ? string.Format(TDWordsTable.GetValue("ui_colloect_hour_expire"), leftDayAndHour.Item2) : string.Format(TDWordsTable.GetValue("ui_colloect_day_expire"), leftDayAndHour.Item2));
			if (leftDayAndHour.Item3 < 3600f)
			{
				value4 = TDWordsTable.GetValue("ui_colloect_min_expire");
			}
		}
		RefreshReward(mail, out var _, out var icon, out var iconActive);
		bool value5 = !mail.m_read && !iconActive;
		bool value6 = mail.m_read && !iconActive;
		bool value7 = iconActive && mail.m_fetch;
		RectTransform trans = GetTrans();
		bool num = trans != null && trans.gameObject.activeInHierarchy;
		bool flag = StoreManager.GetStore<MailStore>().CheckedMail == mail.m_guid;
		if (!num)
		{
			if (cellMailItemParams.choiceComp.followTarget == trans)
			{
				cellMailItemParams.choiceComp.followTarget = null;
				cellMailItemParams.choiceComp.gameObject.SetActive(value: false);
			}
			return;
		}
		if (flag)
		{
			cellMailItemParams.choiceComp.followTarget = trans;
			cellMailItemParams.choiceComp.gameObject.SetActive(value: true);
		}
		else if (cellMailItemParams.choiceComp.followTarget == trans)
		{
			cellMailItemParams.choiceComp.followTarget = null;
			cellMailItemParams.choiceComp.gameObject.SetActive(value: false);
		}
		bool flag2 = !mail.m_read;
		bool value8 = mail.m_read;
		if (mail.m_reward != null && mail.m_reward.Count > 0)
		{
			foreach (Protocal.Cs.CommonItem item in mail.m_reward)
			{
				if (item.deadtime == 0 || !((double)item.deadtime < TimeUtility.Now))
				{
					flag2 = !mail.m_fetch;
					value8 = mail.m_fetch;
					break;
				}
			}
		}
		m_redDotActive.Value = flag2 && !mail.m_collect;
		_checkMark = flag;
		m_title.Value = value;
		m_titleAlpha.Value = value;
		m_icon.Value = icon;
		m_sender.Value = empty;
		m_senderAlpha.Value = empty;
		m_time.Value = value4;
		m_timeAlpha.Value = value4;
		m_noRead.Value = flag2;
		m_readActive.Value = value8;
		m_iconAct.Value = iconActive;
		m_canReward.Value = iconActive && !mail.m_collect;
		m_noRewardUnread.Value = value5;
		m_noRewardRead.Value = value6;
		m_rewardMask.Value = value7;
		m_collectIconActive.Value = mail.m_collect;
	}

	private void ClearInvalidMailView(CellMailItemParams cellMailItemParams)
	{
		RectTransform trans = GetTrans();
		if (cellMailItemParams.choiceComp.followTarget == trans)
		{
			cellMailItemParams.choiceComp.followTarget = null;
			cellMailItemParams.choiceComp.gameObject.SetActive(value: false);
		}
		_checkMark = false;
		m_title.Value = string.Empty;
		m_titleAlpha.Value = string.Empty;
		m_sender.Value = string.Empty;
		m_senderAlpha.Value = string.Empty;
		m_time.Value = string.Empty;
		m_timeAlpha.Value = string.Empty;
		m_icon.Value = string.Empty;
		m_redDotActive.Value = false;
		m_noRead.Value = false;
		m_readActive.Value = false;
		m_iconAct.Value = false;
		m_canReward.Value = false;
		m_noRewardUnread.Value = false;
		m_noRewardRead.Value = false;
		m_rewardMask.Value = false;
		m_collectIconActive.Value = false;
	}

	private void RefreshReward(MailItem mailItem, out Protocal.Cs.CommonItem reward, out string icon, out bool iconActive)
	{
		reward = null;
		icon = string.Empty;
		iconActive = false;
		if (mailItem.m_reward == null)
		{
			return;
		}
		for (int i = 0; i < mailItem.m_reward.Count; i++)
		{
			if (mailItem.m_reward.get_Item(i).deadtime != 0 && (double)mailItem.m_reward.get_Item(i).deadtime < TimeUtility.Now)
			{
				continue;
			}
			reward = mailItem.m_reward.get_Item(i);
			ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig((int)reward.itemtype, (int)reward.itemid);
			icon = itemConfig.icon;
			if (reward.itemtype == 5)
			{
				int petSpecialColor = GetPetSpecialColor(reward);
				if (petSpecialColor > 0)
				{
					TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData((int)reward.itemid);
					if (data != null)
					{
						icon = data.GetPetPixelIcon(petSpecialColor);
					}
				}
			}
			iconActive = true;
			if (reward != null)
			{
				break;
			}
		}
	}

	private static int GetPetSpecialColor(Protocal.Cs.CommonItem reward)
	{
		if (reward == null || reward.exts == null || reward.exts.Length <= 5)
		{
			return 0;
		}
		int num = (int)reward.exts[3];
		if (num != 1 && num != 3)
		{
			return 0;
		}
		int num2 = (int)reward.exts[5];
		if (num2 <= 0)
		{
			return 0;
		}
		return num2;
	}

	public (string text, bool truncated) TruncateUTF8(string str, int maxChars)
	{
		if (string.IsNullOrEmpty(str))
		{
			return (text: str, truncated: false);
		}
		StringInfo stringInfo = new StringInfo(str);
		if (stringInfo.LengthInTextElements <= maxChars)
		{
			return (text: str, truncated: false);
		}
		return (text: stringInfo.SubstringByTextElements(0, maxChars) + "...", truncated: true);
	}
}
