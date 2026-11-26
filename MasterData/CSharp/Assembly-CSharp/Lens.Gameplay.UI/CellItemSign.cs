using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class CellItemSign : UIModule
{
	public class Const
	{
		public static string img_rewardIcon = "img_rewardIcon";

		public static string text_rewardNum = "text_rewardNum";

		public static string go_lock = "go_lock";

		public static string text_hasGet = "text_hasGet";

		public static string onClick_sign = "onClick_sign";

		public static string onClick_reward = "onClick_reward";

		public static string sizeDelta_icon = "sizeDelta_icon";

		public static Dictionary<int, Dictionary<string, string>> Date2NumberConfig = new Dictionary<int, Dictionary<string, string>>
		{
			{
				1,
				new Dictionary<string, string>
				{
					{ "arabic", "01" },
					{ "english", "ONE" }
				}
			},
			{
				2,
				new Dictionary<string, string>
				{
					{ "arabic", "02" },
					{ "english", "TWO" }
				}
			},
			{
				3,
				new Dictionary<string, string>
				{
					{ "arabic", "03" },
					{ "english", "THREE" }
				}
			},
			{
				4,
				new Dictionary<string, string>
				{
					{ "arabic", "04" },
					{ "english", "FOUR" }
				}
			}
		};
	}

	private int m_index;

	private int m_itemType;

	private int m_itemId;

	private bool m_isCanReceive;

	private bool m_isLocked;

	private bool m_oldIsCanReceive;

	private bool m_oldIsLocked;

	private bool m_isHasPlayedStatusAnim;

	private TimerComponent m_timerComponent;

	private RectTransform m_rootRectTrans;

	private RectTransform m_rootRectTrans_multi;

	private Animation m_cellAnimation;

	private RectTransform m_specialRingRectTrans;

	private LTextMeshProUGUI m_dateText;

	private LTextMeshProUGUI m_dateText_multi;

	private LImage m_iconImg;

	private RectTransform m_normalBgRectTrans;

	private RectTransform m_normalBgRectTrans_multi;

	private RectTransform m_canReceiveBgRectTrans;

	private RectTransform m_canReceiveBgRectTrans_multi;

	private RectTransform m_canReceiveCircleRectTrans;

	private RectTransform m_canReceiveCircleRectTrans_multi;

	private LButton m_lockBtn;

	private LButton m_lockBtn_multi;

	private LButton m_signBtn_multi;

	private LList m_cellMultiRewardList;

	private TableComponent<CellMultiRewardOfCellItemSign> m_cellMultiRewardTableComponent;

	private bool m_isFirstShow = true;

	private bool m_isMultiReward;

	private bool m_isCurNeedPlayFinishAnim;

	private LButton m_rewardBtn;

	public Action OnRewardButtonsInteractableChanged;

	private TDGameEventsDayAttendance m_tdGameEventsAttendance;

	private LuaTable m_itemTplManager = LuaShitManager.GetTable("L_ItemTplManager");

	private List<List<int>> m_rewardEntries;

	public override void OnClose()
	{
		m_timerComponent?.ClearTimer();
		m_timerComponent = null;
		m_rootRectTrans = null;
		m_rootRectTrans_multi = null;
		m_rewardEntries = null;
		m_itemTplManager = null;
		m_tdGameEventsAttendance = default;
		m_lockBtn.onClick.RemoveAllListeners();
		m_lockBtn = null;
		m_lockBtn_multi.onClick.RemoveAllListeners();
		m_lockBtn_multi = null;
		m_signBtn_multi.onClick.RemoveAllListeners();
		m_signBtn_multi = null;
		if (m_cellMultiRewardList != null)
		{
			LList cellMultiRewardList = m_cellMultiRewardList;
			cellMultiRewardList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(cellMultiRewardList.onAddHandler, new Action<GameObject, int, bool>(OnAddCellMultiReward));
		}
		m_cellMultiRewardList = null;
		m_cellMultiRewardTableComponent?.Clear();
		m_cellMultiRewardTableComponent = null;
		m_normalBgRectTrans = null;
		m_normalBgRectTrans_multi = null;
		m_canReceiveBgRectTrans = null;
		m_canReceiveBgRectTrans_multi = null;
		m_canReceiveCircleRectTrans = null;
		m_canReceiveCircleRectTrans_multi = null;
		m_canReceiveCircleRectTrans = null;
		m_canReceiveCircleRectTrans_multi = null;
		m_iconImg = null;
		m_dateText = null;
		m_dateText_multi = null;
		m_specialRingRectTrans = null;
		m_cellAnimation = null;
		OnRewardButtonsInteractableChanged = null;
		m_rewardBtn = null;
	}

	public override void Created()
	{
		m_timerComponent = AddComponent<TimerComponent>();
		bind.SetString(Const.text_rewardNum, string.Empty);
		string value = TDWordsTable.GetValue("ui_novicetask_alreadyreceived");
		bind.SetString(Const.text_hasGet, value);
		m_rootRectTrans = bind.GetComponent<RectTransform>("rootRectTrans");
		m_rootRectTrans_multi = bind.GetComponent<RectTransform>("rootRectTrans_multi");
		m_cellAnimation = bind.GetComponent<Animation>("cellAnimation");
		m_specialRingRectTrans = bind.GetComponent<RectTransform>("specialRingRectTrans");
		m_dateText = bind.GetComponent<LTextMeshProUGUI>("dateText");
		m_dateText_multi = bind.GetComponent<LTextMeshProUGUI>("dateText_multi");
		m_iconImg = bind.GetComponent<LImage>("iconImg");
		m_normalBgRectTrans = bind.GetComponent<RectTransform>("normalBgRectTrans");
		m_normalBgRectTrans_multi = bind.GetComponent<RectTransform>("normalBgRectTrans_multi");
		m_canReceiveBgRectTrans = bind.GetComponent<RectTransform>("canReceiveBgRectTrans");
		m_canReceiveBgRectTrans_multi = bind.GetComponent<RectTransform>("canReceiveBgRectTrans_multi");
		m_canReceiveCircleRectTrans = bind.GetComponent<RectTransform>("canReceiveCircleRectTrans");
		m_canReceiveCircleRectTrans_multi = bind.GetComponent<RectTransform>("canReceiveCircleRectTrans_multi");
		m_canReceiveCircleRectTrans = bind.GetComponent<RectTransform>("canReceiveCircleRectTrans");
		m_canReceiveCircleRectTrans_multi = bind.GetComponent<RectTransform>("canReceiveCircleRectTrans_multi");
		bind.SetAction(Const.onClick_sign, OnClickCellItemSign);
		bind.SetAction(Const.onClick_reward, OnClickCellItemSignReward);
		m_lockBtn = bind.GetComponent<LButton>("lockBtn");
		m_lockBtn_multi = bind.GetComponent<LButton>("lockBtn_multi");
		m_signBtn_multi = bind.GetComponent<LButton>("signBtn_multi");
		m_signBtn_multi.onClick.AddListener(OnClickCellItemSign);
		m_cellMultiRewardList = bind.GetComponent<LList>("multiRewardList");
		m_cellMultiRewardList.onAddHandler = OnAddCellMultiReward;
		m_cellMultiRewardTableComponent = AddComponent<TableComponent<CellMultiRewardOfCellItemSign>>();
		m_rewardBtn = m_iconImg.GetComponent<LButton>();
	}

	public override void OnHide()
	{
		AnimationState currentPlayingAnimationState = GetCurrentPlayingAnimationState();
		if (!(currentPlayingAnimationState == null))
		{
			currentPlayingAnimationState.time = currentPlayingAnimationState.length;
			m_cellAnimation.Sample();
			currentPlayingAnimationState.enabled = false;
		}
	}

	public void Refresh(int eventTplId, bool isCanReceive, bool isLocked, int index)
	{
		m_tdGameEventsAttendance = TDBaseTable<TDGameEventsDayAttendanceTable, TDGameEventsDayAttendance, int>.GetData(eventTplId);
		m_oldIsCanReceive = m_isCanReceive;
		m_oldIsLocked = m_isLocked;
		m_isCanReceive = isCanReceive;
		m_isLocked = isLocked;
		m_index = index;
		m_rewardEntries = TDGameEventsDayAttendanceTable.GetRewardEntries(eventTplId);
		m_isMultiReward = m_rewardEntries != null && m_rewardEntries.Count > 1;
		if (m_oldIsLocked != m_isLocked)
		{
			SetRewardButtonsInteractable(!m_isLocked);
		}
		m_rootRectTrans.gameObject.SetActive(!m_isMultiReward);
		m_rootRectTrans_multi.gameObject.SetActive(m_isMultiReward);
		if (m_isMultiReward)
		{
			RefreshCellItemSignViewOfMultiReward();
		}
		else
		{
			RefreshCellItemSignViewOfSingleReward();
		}
	}

	private void OnClickCellItemSign()
	{
		ClickCellItemSignParams clickCellItemSignParams = new ClickCellItemSignParams
		{
			IsCanReceiveReward = m_isCanReceive,
			ClickedCellItemSignIndex = m_index
		};
		EventAdapter<EPageActivityNDaySignEvent>.GetInstance().DispatchEvent(EPageActivityNDaySignEvent.ClickCellItemSign, VarList.Get() < clickCellItemSignParams);
		clickCellItemSignParams.Dispose();
	}

	private void OnClickCellItemSignReward()
	{
		ClickCellItemSignRewardParams clickCellItemSignRewardParams = new ClickCellItemSignRewardParams
		{
			ClickedCellItemSignIndex = m_index,
			IsCanReceiveReward = m_isCanReceive,
			ItemType = m_itemType,
			ItemId = m_itemId
		};
		EventAdapter<EPageActivityNDaySignEvent>.GetInstance().DispatchEvent(EPageActivityNDaySignEvent.ClickCellItemSignReward, VarList.Get() < clickCellItemSignRewardParams);
		clickCellItemSignRewardParams.Dispose();
	}

	public void PlayCellAnimation(string animationName)
	{
		m_cellAnimation?.Play(animationName);
	}

	public float GetAnimClipLength(string clipName)
	{
		return m_cellAnimation.GetClip(clipName).length;
	}

	private void RefreshCellItemSignViewOfSingleReward()
	{
		m_normalBgRectTrans.gameObject.SetActive(!m_isCanReceive);
		m_canReceiveBgRectTrans.gameObject.SetActive(m_isCanReceive);
		m_canReceiveCircleRectTrans.gameObject.SetActive(m_isCanReceive);
		if (!m_isCurNeedPlayFinishAnim)
		{
			m_lockBtn.gameObject.SetActive(m_isLocked);
		}
		List<int> list = m_rewardEntries.get_Item(0);
		m_itemType = list.get_Item(0);
		m_itemId = list.get_Item(1);
		int num = list.get_Item(2);
		LuaTable luaTable = m_itemTplManager.DoFunc<int, int, LuaTable>("getItemConfig", m_itemType, m_itemId);
		bind.SetString(Const.text_rewardNum, $"x{num}");
		if (m_itemType == 1)
		{
			bind.SetString(Const.img_rewardIcon, luaTable.Get<string>("icon_small"));
			m_iconImg.SetNativeSize();
		}
		else if (m_itemType == 9)
		{
			TDSoulessence tpl = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(m_itemId, showErrorTips: false);
			string avatarTexture = TDSoulessenceTable.GetAvatarTexture(ref tpl, 0);
			m_iconImg.LoadSprite(avatarTexture);
		}
		else
		{
			bind.SetString(Const.img_rewardIcon, luaTable.Get<string>("icon"));
		}
		List<float> list2 = m_tdGameEventsAttendance.iconScale;
		if (list2 == null)
		{
			list2 = new List<float>();
		}
		float x = list2.SafeGetDataSlient(0, 1f);
		float y = list2.SafeGetDataSlient(1, 1f);
		m_iconImg.rectTransform.localScale = new Vector3(x, y, 1f);
		List<float> list3 = m_tdGameEventsAttendance.iconOffset;
		if (list3 == null)
		{
			list3 = new List<float>();
		}
		float x2 = list3.SafeGetDataSlient(0, 0f);
		float y2 = list3.SafeGetDataSlient(1, 0f);
		m_iconImg.rectTransform.anchoredPosition = new Vector2(x2, y2);
		int special = m_tdGameEventsAttendance.special;
		m_specialRingRectTrans.gameObject.SetActive(special == 1);
		int date = m_tdGameEventsAttendance.date;
		string text = ((date < 10) ? $"0{date}" : date.ToString());
		m_dateText.text = text;
		ColorUtility.TryParseHtmlString(m_isCanReceive ? "#B59A7E" : "#7C9C8E", out var color);
		m_dateText.color = color;
	}

	private void RefreshCellItemSignViewOfMultiReward()
	{
		m_normalBgRectTrans_multi.gameObject.SetActive(!m_isCanReceive);
		m_canReceiveBgRectTrans_multi.gameObject.SetActive(m_isCanReceive);
		m_canReceiveCircleRectTrans_multi.gameObject.SetActive(m_isCanReceive);
		if (!m_isCurNeedPlayFinishAnim)
		{
			m_lockBtn_multi.gameObject.SetActive(m_isLocked);
		}
		m_cellMultiRewardList.totalCount = ((m_rewardEntries != null) ? m_rewardEntries.Count : 0);
		m_cellMultiRewardList.ReloadData();
		int date = m_tdGameEventsAttendance.date;
		string text = ((date < 10) ? $"0{date}" : date.ToString());
		m_dateText_multi.text = text;
		ColorUtility.TryParseHtmlString(m_isCanReceive ? "#B59A7E" : "#7C9C8E", out var color);
		m_dateText_multi.color = color;
	}

	private void OnAddCellMultiReward(GameObject go, int index, bool isAnim)
	{
		CellMultiRewardOfCellItemSign cellMultiRewardOfCellItemSign = m_cellMultiRewardTableComponent.Spawn(go, index);
		if (m_rewardEntries != null && index >= 0 && index < m_rewardEntries.Count)
		{
			List<int> list = m_rewardEntries.get_Item(index);
			int num = list.get_Item(0);
			int num2 = list.get_Item(1);
			int itemNum = list.get_Item(2);
			LuaTable itemConfigLuaTable = m_itemTplManager.DoFunc<int, int, LuaTable>("getItemConfig", num, num2);
			CellMultiRewardOfCellItemSignData cellMultiRewardOfCellItemSignData = new CellMultiRewardOfCellItemSignData
			{
				ClickedCellItemSignIndex = m_index,
				IsCanReceiveReward = m_isCanReceive,
				ItemId = num2,
				ItemType = num,
				ItemNum = itemNum,
				ItemConfigLuaTable = itemConfigLuaTable,
				TdGameEventsDayAttendance = m_tdGameEventsAttendance
			};
			cellMultiRewardOfCellItemSign.RefreshData(cellMultiRewardOfCellItemSignData);
			cellMultiRewardOfCellItemSign.RefreshView();
		}
	}

	public void PlayCellStatusAnim()
	{
		if (CheckIsCanPlayCellStatusAnim())
		{
			if (m_isLocked)
			{
				PlayCellAnimation("anim_cellitemsign_recevied");
			}
			else if (m_isCanReceive)
			{
				PlayCellAnimation("anim_cellitemsign_canrecevie");
			}
			else
			{
				PlayCellAnimation("anim_cellitemsign_in");
			}
			m_isHasPlayedStatusAnim = true;
		}
	}

	private bool CheckIsCanPlayCellStatusAnim()
	{
		if (!m_isHasPlayedStatusAnim)
		{
			return true;
		}
		if (!m_oldIsCanReceive && m_isCanReceive)
		{
			return true;
		}
		return false;
	}

	public bool IsPlayingAnim()
	{
		return m_cellAnimation.isPlaying;
	}

	public void SetIsCurNeedPlayFinishAnim(bool isCurNeedPlayFinishAnim)
	{
		m_isCurNeedPlayFinishAnim = isCurNeedPlayFinishAnim;
	}

	public void SetLockImgActiveForFinishAnim()
	{
		if (m_isMultiReward)
		{
			m_lockBtn_multi.transform.ActiveTrans(isActive: true);
		}
		else
		{
			m_lockBtn.transform.ActiveTrans(isActive: true);
		}
	}

	private AnimationState GetCurrentPlayingAnimationState()
	{
		if (!m_cellAnimation.isPlaying)
		{
			return null;
		}
		foreach (AnimationState item in m_cellAnimation)
		{
			if (m_cellAnimation.IsPlaying(item.name))
			{
				return item;
			}
		}
		return null;
	}

	private void SetRewardButtonsInteractable(bool interactable)
	{
		if (m_isMultiReward)
		{
			for (int i = 0; i < m_cellMultiRewardTableComponent.Count(); i++)
			{
				m_cellMultiRewardTableComponent.GetCellByIndex(i)?.SetButtonInteractable(interactable);
			}
		}
		else if (m_rewardBtn != null)
		{
			m_rewardBtn.interactable = interactable;
		}
		OnRewardButtonsInteractableChanged?.Invoke();
	}
}
