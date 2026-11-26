using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageReward")]
public class pageReward : Page
{
	protected const string ON_CLICK_CLOSE = "onClick_close";

	protected const string SCROLL_RECT_REWARD = "scrollRectReward";

	protected const string GO_MASK = "goMask";

	protected const string SIZE_SCROLL = "size_scroll";

	protected const string TEXT_TITLE = "text_title";

	protected LButtonBinderWrap<UnityAction> m_onClickClose;

	protected LTableViewBinderWrapTable m_scrollRectReward;

	protected GameObjectBinderWrapBool m_goMask;

	protected RectTransformBinderWrapVector2 m_sizeScroll;

	protected LTextMeshProUGUIBinderWrap<string> m_textTitle;

	private UnityAction<GameObject, int, bool, CellBasicItemParams> m_scrollRectReward_CellBasicItemParams_action;

	private TableComponent<CellBasicItem> m_scrollRectRewardCellBasicItemParamsTable;

	protected const string NAVIGATION_BINDING = "navigationBinding";

	protected const string SCROLL_RECT_ANIM = "scrollRectAnim";

	protected const string REWARD_BLUR_BACKGROUND = "reward_BlurBackground";

	protected UINavigationBinding m_navigationBinding;

	protected LScrollRectAnim m_scrollRectAnim;

	protected LBlurBackground m_rewardBlurBackground;

	private const string TIMER_MASK = "mask";

	private const string TIMER_SCROLL_ANIM = "reward_scroll_anim";

	private const float MAX_SCROLL_WIDTH = 1595f;

	private const float ITEM_WIDTH = 212f;

	private const float SCROLL_HEIGHT = 250f;

	private TimerComponent m_timer;

	private List<CellBasicItemParams> m_rewardData = new List<CellBasicItemParams>();

	private Action m_callback;

	private bool m_rewardsNavEnable;

	private bool m_worldHiddenByBlur;

	private bool m_isClosed;

	private int m_hideWorldRequestId;

	private bool m_reloadRewardOnShow;

	private void AddscrollRectRewardAction(GameObject go, int index, bool isAn, string type)
	{
		if (type == "cellBasicItem1")
		{
			m_scrollRectRewardCellBasicItemParamsTable.Spawn(go).SetDataContent(m_rewardData.get_Item(index), index);
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_navigationBinding = bind.GetComponent<UINavigationBinding>("navigationBinding");
		m_scrollRectAnim = bind.GetComponent<LScrollRectAnim>("scrollRectAnim");
		m_rewardBlurBackground = bind.GetComponent<LBlurBackground>("reward_BlurBackground");
		m_onClickClose = new LButtonBinderWrap<UnityAction>("onClick_close", bind);
		m_scrollRectReward = new LTableViewBinderWrapTable("scrollRectReward", bind);
		m_goMask = new GameObjectBinderWrapBool("goMask", bind);
		m_sizeScroll = new RectTransformBinderWrapVector2("size_scroll", bind);
		m_textTitle = new LTextMeshProUGUIBinderWrap<string>("text_title", bind);
		m_scrollRectRewardCellBasicItemParamsTable = AddComponent<TableComponent<CellBasicItem>>();
		m_scrollRectReward.SetOnAddAction(AddscrollRectRewardAction);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_scrollRectReward.Dispose();
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		m_onClickClose.Add = OnClickClose;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_reloadRewardOnShow = false;
		m_timer?.AddTimerOnce("reward_scroll_anim", (float _) =>
		{
			if (m_scrollRectAnim != null)
			{
				m_scrollRectAnim.globalDelay = 0f;
			}
		}, 0.7f);
		EventAdapter<EStoryEvent>.instance.RegisterEvent(EStoryEvent.StoryStart, OnStoryStart);
		if (options is pageRewardUIOptions pageRewardUIOptions2)
		{
			ApplyRewardOptions(pageRewardUIOptions2.useStaticBackground, pageRewardUIOptions2.title, pageRewardUIOptions2.itemList ?? pageRewardUIOptions2.rewardList, pageRewardUIOptions2.closeCallBack ?? pageRewardUIOptions2.callback);
		}
		else
		{
			if (!(options is LuaUIOptions { table: not null } luaUIOptions))
			{
				return;
			}
			bool useStaticBackground = true;
			if (luaUIOptions.table.ContainsKey("useStaticBackground"))
			{
				useStaticBackground = luaUIOptions.Get<bool>("useStaticBackground");
			}
			string title = (luaUIOptions.table.ContainsKey("title") ? luaUIOptions.Get<string>("title") : null);
			Action callback = null;
			if (luaUIOptions.table.ContainsKey("closeCallback"))
			{
				object obj = luaUIOptions.table.Get<object>("closeCallback");
				if (obj is Action action)
				{
					callback = action;
				}
				else
				{
					LuaFunction luaFunc = obj as LuaFunction;
					if (luaFunc != null)
					{
						callback = () =>
						{
							luaFunc.Call();
						};
					}
				}
			}
			List<CellBasicItemParams> list = null;
			if (luaUIOptions.table.ContainsKey("itemList"))
			{
				list = ParseLuaItemList(luaUIOptions.table.Get<object>("itemList"));
			}
			ApplyRewardOptions(useStaticBackground, title, list, callback);
		}
	}

	private void ApplyRewardOptions(bool useStaticBackground, string title, List<CellBasicItemParams> list, Action callback)
	{
		if (m_rewardBlurBackground != null)
		{
			m_rewardBlurBackground.RuntimeUpdateStaticBackgroundState(useStaticBackground);
		}
		m_callback = callback;
		m_goMask.Value = true;
		m_timer?.AddTimerOnce("mask", (float _) =>
		{
			m_goMask.Value = false;
		}, 0.8f);
		if (!string.IsNullOrEmpty(title) && !string.Equals(title, "0"))
		{
			m_textTitle.Value = title;
		}
		if (list != null)
		{
			RefreshReward(list);
		}
		if (useStaticBackground)
		{
			HideWorldAfterBlurCaptured().Forget();
		}
	}

	private async UniTask HideWorldAfterBlurCaptured()
	{
		m_isClosed = false;
		int requestId = ++m_hideWorldRequestId;
		await UniTask.WaitForEndOfFrame();
		if (!m_isClosed && requestId == m_hideWorldRequestId && !(AzurWorld.StoryMgr?.IsPlaying ?? false))
		{
			m_worldHiddenByBlur = true;
			UISceneManager.SetSceneVisibleTag(isActive: true, name);
			UISceneManager.SetSceneVisible();
		}
	}

	private void RestoreWorldIfHidden()
	{
		m_hideWorldRequestId++;
		if (m_worldHiddenByBlur)
		{
			m_worldHiddenByBlur = false;
			UISceneManager.SetSceneVisibleTag(isActive: false, name);
			UISceneManager.SetSceneVisible();
		}
	}

	private static List<CellBasicItemParams> ParseLuaItemList(object listObj)
	{
		if (listObj == null)
		{
			return null;
		}
		if (listObj is List<CellBasicItemParams> result)
		{
			return result;
		}
		if (!(listObj is LuaTable luaTable))
		{
			return null;
		}
		List<CellBasicItemParams> list = new List<CellBasicItemParams>(luaTable.Length);
		for (int i = 1; i <= luaTable.Length; i++)
		{
			if (!luaTable.ContainsKey(i))
			{
				continue;
			}
			object obj = luaTable.Get<object>(i);
			if (obj is CellBasicItemParams item)
			{
				list.Add(item);
			}
			else
			{
				if (!(obj is LuaTable luaTable2))
				{
					continue;
				}
				CellBasicItemParams cellBasicItemParams = new CellBasicItemParams();
				if (luaTable2.ContainsKey("guid"))
				{
					cellBasicItemParams.guid = luaTable2.Get<ulong>("guid");
				}
				if (luaTable2.ContainsKey("itemId"))
				{
					cellBasicItemParams.itemId = luaTable2.Get<int>("itemId");
				}
				if (luaTable2.ContainsKey("itemType"))
				{
					cellBasicItemParams.itemType = luaTable2.Get<int>("itemType");
				}
				if (cellBasicItemParams.guid == 0L && luaTable2.ContainsKey("guid"))
				{
					cellBasicItemParams.guid = (ulong)luaTable2.Get<int>("guid");
				}
				if (luaTable2.ContainsKey("itemNum"))
				{
					cellBasicItemParams.itemNum = luaTable2.Get<int>("itemNum");
				}
				else if (luaTable2.ContainsKey("itemnum"))
				{
					cellBasicItemParams.itemNum = luaTable2.Get<int>("itemnum");
				}
				else if (luaTable2.ContainsKey("txt_count"))
				{
					string text = luaTable2.Get<string>("txt_count");
					if (!string.IsNullOrEmpty(text) && int.TryParse(text, out var result2))
					{
						cellBasicItemParams.itemNum = result2;
					}
				}
				list.Add(cellBasicItemParams);
			}
		}
		return list;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_R3, OnNavFocusToggle);
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_Circle, OnNavFocusBack);
	}

	public override void OnHide()
	{
		base.OnHide();
		m_reloadRewardOnShow = m_scrollRectAnim != null && m_scrollRectAnim.HasUnfinishedAnimation;
	}

	public override void OnShow()
	{
		base.OnShow();
		if (m_reloadRewardOnShow)
		{
			m_reloadRewardOnShow = false;
			m_scrollRectReward.Value.ReloadData();
		}
	}

	public override void OnClose()
	{
		m_isClosed = true;
		RestoreWorldIfHidden();
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_R3, OnNavFocusToggle);
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_Circle, OnNavFocusBack);
		EventAdapter<EStoryEvent>.instance.UnregisterEvent(EStoryEvent.StoryStart, OnStoryStart);
		m_timer?.ClearTimer();
		base.OnClose();
		AudioManager.Play("Play_SFX_System_HUD_General_Item_Detail_Close");
		m_callback?.Invoke();
	}

	private void OnClickClose()
	{
		UIManager.Close(name);
	}

	private void OnNavFocusToggle(bool isPress)
	{
		if (UIManager.GetTopPage(EUIGroup.Stack) == this && !m_rewardsNavEnable)
		{
			m_rewardsNavEnable = !m_rewardsNavEnable;
			BottomGamepadCutsEventArgs arg = new BottomGamepadCutsEventArgs
			{
				moduleOrPageName = name,
				changeGroupName = (m_rewardsNavEnable ? "RewardsGroup" : "MainGroup")
			};
			ExternalManager.DispatchEvent(EExternalEventType.BottomGamepadCutsGroupChange, arg);
		}
	}

	private void OnNavFocusBack(bool isPress)
	{
		if (UIManager.GetTopPage(EUIGroup.Stack) == this && m_rewardsNavEnable)
		{
			m_rewardsNavEnable = !m_rewardsNavEnable;
			BottomGamepadCutsEventArgs arg = new BottomGamepadCutsEventArgs
			{
				moduleOrPageName = name,
				changeGroupName = (m_rewardsNavEnable ? "RewardsGroup" : "MainGroup")
			};
			ExternalManager.DispatchEvent(EExternalEventType.BottomGamepadCutsGroupChange, arg);
		}
	}

	private void OnStoryStart(EStoryEvent id, VarList args)
	{
		UIManager.Close(name);
	}

	private void RefreshReward(List<CellBasicItemParams> itemList)
	{
		if (itemList == null)
		{
			m_rewardData = new List<CellBasicItemParams>();
			m_scrollRectReward.Count = 0;
			return;
		}
		m_rewardData = new List<CellBasicItemParams>(itemList.Count);
		for (int i = 0; i < itemList.Count; i++)
		{
			CellBasicItemParams cellBasicItemParams = itemList.get_Item(i);
			cellBasicItemParams.limitType = 1;
			cellBasicItemParams.bShowLimitTxt = false;
			cellBasicItemParams.noReddot = true;
			cellBasicItemParams.qualityLineActive = true;
			m_rewardData.Add(cellBasicItemParams);
		}
		float x = Mathf.Min(1595f, 212f * (float)m_rewardData.Count);
		m_sizeScroll.Value = new Vector2(x, 250f);
		m_scrollRectReward.Count = m_rewardData.Count;
	}
}
