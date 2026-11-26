using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.UI.Shop;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class GoodsCellSpecialGift : UIModule
{
	protected const string ON_CLICK = "onClick";

	protected const string IMG_ITEM1 = "img_item1";

	protected const string IMG_ITEM2 = "img_item2";

	protected const string TXT_DAY = "txt_day";

	protected const string ON_CLICK_ITEM1 = "onClick_item1";

	protected const string ON_CLICK_ITEM2 = "onClick_item2";

	protected const string INTERACTABLE_CELL_BTN = "interactable_cellBtn";

	protected const string TXT_COUNT1 = "txt_count1";

	protected const string TXT_COUNT2 = "txt_count2";

	protected const string ACTIVE_RED = "active_red";

	protected const string ON_READY_CLICK = "onReadyClick";

	protected const string ACTIVE_BUBBLE1 = "active_bubble1";

	protected const string ACTIVE_BUBBLE2 = "active_bubble2";

	protected const string TXT_BUBBLE1 = "txt_bubble1";

	protected const string TXT_BUBBLE2 = "txt_bubble2";

	protected const string ACTIVE_LIGHT1 = "active_light1";

	protected const string ACTIVE_LIGHT2 = "active_light2";

	protected const string ACTIVE_TAG1 = "active_tag1";

	protected const string ACTIVE_TAG2 = "active_tag2";

	protected const string IMG_TAG1 = "img_tag1";

	protected const string IMG_TAG2 = "img_tag2";

	protected LButtonBinderWrap<UnityAction> m_onClick;

	protected LImageBinderWrap<string> m_imgItem1;

	protected LImageBinderWrap<string> m_imgItem2;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDay;

	protected LButtonBinderWrap<UnityAction> m_onClickItem1;

	protected LButtonBinderWrap<UnityAction> m_onClickItem2;

	protected LButtonBinderWrapBool m_interactableCellBtn;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCount1;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCount2;

	protected GameObjectBinderWrapBool m_activeRed;

	protected LButtonBinderWrap<UnityAction> m_onReadyClick;

	protected GameObjectBinderWrapBool m_activeBubble1;

	protected GameObjectBinderWrapBool m_activeBubble2;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBubble1;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBubble2;

	protected GameObjectBinderWrapBool m_activeLight1;

	protected GameObjectBinderWrapBool m_activeLight2;

	protected GameObjectBinderWrapBool m_activeTag1;

	protected GameObjectBinderWrapBool m_activeTag2;

	protected LImageBinderWrap<string> m_imgTag1;

	protected LImageBinderWrap<string> m_imgTag2;

	protected const string ANIMATOR = "animator";

	protected Animator m_animator;

	private RewardData m_reward1;

	private RewardData m_reward2;

	private int m_day;

	private SpecialGiftState m_state;

	private bool m_isRequestingReward;

	private int m_stateHash = Animator.StringToHash("States");

	public override void BindComponent()
	{
		base.BindComponent();
		m_animator = bind.GetComponent<Animator>("animator");
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
		m_imgItem1 = new LImageBinderWrap<string>("img_item1", bind);
		m_imgItem2 = new LImageBinderWrap<string>("img_item2", bind);
		m_txtDay = new LTextMeshProUGUIBinderWrap<string>("txt_day", bind);
		m_onClickItem1 = new LButtonBinderWrap<UnityAction>("onClick_item1", bind);
		m_onClickItem2 = new LButtonBinderWrap<UnityAction>("onClick_item2", bind);
		m_interactableCellBtn = new LButtonBinderWrapBool("interactable_cellBtn", bind);
		m_txtCount1 = new LTextMeshProUGUIBinderWrap<string>("txt_count1", bind);
		m_txtCount2 = new LTextMeshProUGUIBinderWrap<string>("txt_count2", bind);
		m_activeRed = new GameObjectBinderWrapBool("active_red", bind);
		m_onReadyClick = new LButtonBinderWrap<UnityAction>("onReadyClick", bind);
		m_activeBubble1 = new GameObjectBinderWrapBool("active_bubble1", bind);
		m_activeBubble2 = new GameObjectBinderWrapBool("active_bubble2", bind);
		m_txtBubble1 = new LTextMeshProUGUIBinderWrap<string>("txt_bubble1", bind);
		m_txtBubble2 = new LTextMeshProUGUIBinderWrap<string>("txt_bubble2", bind);
		m_activeLight1 = new GameObjectBinderWrapBool("active_light1", bind);
		m_activeLight2 = new GameObjectBinderWrapBool("active_light2", bind);
		m_activeTag1 = new GameObjectBinderWrapBool("active_tag1", bind);
		m_activeTag2 = new GameObjectBinderWrapBool("active_tag2", bind);
		m_imgTag1 = new LImageBinderWrap<string>("img_tag1", bind);
		m_imgTag2 = new LImageBinderWrap<string>("img_tag2", bind);
	}

	public override void Created()
	{
		m_onClick.Add = OnClickSpecialGift;
		m_onClickItem1.Add = OnClickItem1;
		m_onClickItem2.Add = OnClickItem2;
		m_onReadyClick.Add = OnClickSpecialGift;
	}

	public override void OnClose()
	{
		m_onClick.Remove = OnClickSpecialGift;
		m_onClickItem1.Remove = OnClickItem1;
		m_onClickItem2.Remove = OnClickItem2;
		m_onReadyClick.Remove = OnClickSpecialGift;
	}

	public override void OnShow()
	{
		base.OnShow();
		ApplyStateVisual();
	}

	public void SetData(TDMallShopGiftpackLogin data, SpecialGiftState state = SpecialGiftState.Locked)
	{
		m_day = data.day;
		m_txtDay.Value = TDWordsTable.Get("ui_shop_giftpack_login_daytag", data.day);
		string text = data.reward ?? string.Empty;
		m_reward1 = RewardUtil.GetFirstRewardData(text);
		bool flag = m_reward1.itemType != 0 || m_reward1.itemId != 0;
		m_imgItem1.Value = (flag ? RewardUtil.GetRewardIcon(m_reward1) : string.Empty);
		m_txtCount1.Value = (flag ? m_reward1.itemNum.ToString() : string.Empty);
		m_reward2 = GetSecondRewardData(text);
		bool flag2 = m_reward2.itemType != 0 || m_reward2.itemId != 0;
		m_imgItem2.Value = (flag2 ? RewardUtil.GetRewardIcon(m_reward2) : string.Empty);
		m_txtCount2.Value = (flag2 ? m_reward2.itemNum.ToString() : string.Empty);
		m_state = state;
		RefreshRewardDecorations(data);
		m_isRequestingReward = false;
		ApplyStateVisual();
	}

	private void RefreshRewardDecorations(TDMallShopGiftpackLogin data)
	{
		bool flag = m_state != SpecialGiftState.Done;
		List<int> light = data.light;
		m_activeLight1.Value = flag && light != null && light.Contains(0);
		m_activeLight2.Value = flag && light != null && light.Contains(1);
		Dictionary<int, string> dict = new Dictionary<int, string>();
		if (!string.IsNullOrEmpty(data.bubble))
		{
			data.bubble.ToDict(ref dict);
		}
		bool flag2 = dict.TryGetValue(0, out var value) && !string.IsNullOrEmpty(value);
		bool flag3 = dict.TryGetValue(1, out var value2) && !string.IsNullOrEmpty(value2);
		m_activeBubble1.Value = flag & flag2;
		m_activeBubble2.Value = flag & flag3;
		m_txtBubble1.Value = (flag2 ? TDWordsTable.Get(value) : string.Empty);
		m_txtBubble2.Value = (flag3 ? TDWordsTable.Get(value2) : string.Empty);
		Dictionary<int, string> dict2 = new Dictionary<int, string>();
		if (!string.IsNullOrEmpty(data.tag))
		{
			data.tag.ToDict(ref dict2);
		}
		bool flag4 = dict2.TryGetValue(0, out var value3) && !string.IsNullOrEmpty(value3);
		bool flag5 = dict2.TryGetValue(1, out var value4) && !string.IsNullOrEmpty(value4);
		m_activeTag1.Value = flag4;
		m_activeTag2.Value = flag5;
		m_imgTag1.Value = (flag4 ? value3 : string.Empty);
		m_imgTag2.Value = (flag5 ? value4 : string.Empty);
	}

	private void ApplyStateVisual()
	{
		switch (m_state)
		{
		case SpecialGiftState.Ready:
			m_animator.SetInteger(m_stateHash, 1);
			break;
		case SpecialGiftState.Done:
			m_animator.SetInteger(m_stateHash, 2);
			break;
		default:
			m_animator.SetInteger(m_stateHash, 0);
			break;
		}
		m_activeRed.Value = m_state == SpecialGiftState.Ready;
		SetItemButtonsRaycastTarget(m_state != SpecialGiftState.Ready);
	}

	private void SetItemButtonsRaycastTarget(bool enabled)
	{
		if (m_onClickItem1.bindData.obj is LButton lButton && lButton.targetGraphic != null)
		{
			lButton.targetGraphic.raycastTarget = enabled;
		}
		if (m_onClickItem2.bindData.obj is LButton lButton2 && lButton2.targetGraphic != null)
		{
			lButton2.targetGraphic.raycastTarget = enabled;
		}
	}

	private static RewardData GetSecondRewardData(string rewardStr)
	{
		if (string.IsNullOrEmpty(rewardStr))
		{
			return default;
		}
		string[] array = rewardStr.Split('|');
		if (array.Length < 2)
		{
			return default;
		}
		List<int> resultList = new List<int>();
		array[1].ToListInt(ref resultList);
		if (resultList.Count < 3)
		{
			return default;
		}
		return new RewardData
		{
			itemType = resultList.get_Item(0),
			itemId = resultList.get_Item(1),
			itemNum = resultList.get_Item(2)
		};
	}

	private void OnClickItem1()
	{
		if (m_reward1.itemType != 0 || m_reward1.itemId != 0)
		{
			LuaShitManager.L_ItemTplManager.DoAction("showInfoTip", m_reward1.itemType, m_reward1.itemId);
		}
	}

	private void OnClickItem2()
	{
		if (m_reward2.itemType != 0 || m_reward2.itemId != 0)
		{
			LuaShitManager.L_ItemTplManager.DoAction("showInfoTip", m_reward2.itemType, m_reward2.itemId);
		}
	}

	private async void OnClickSpecialGift()
	{
		try
		{
			if (m_state == SpecialGiftState.Ready && !m_isRequestingReward)
			{
				m_isRequestingReward = true;
				await UniTask.Delay(600);
				StoreManager.GetStore<ShopStore>().ReqGetNovicePackReward((uint)m_day);
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}
}
