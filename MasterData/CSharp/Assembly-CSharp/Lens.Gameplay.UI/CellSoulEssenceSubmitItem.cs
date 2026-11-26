using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellSoulEssenceSubmitItem : UIModule
{
	protected const string MODULE_CELLBASIC_ITEM = "module_CellbasicItem";

	protected const string TXT_SEL_NUM = "txt_selNum";

	protected const string ACTIVE_EMPTY = "active_empty";

	protected const string ACTIVE_CONTENT = "active_content";

	protected const string ACTIVE_SELECT = "active_select";

	protected const string UP_REDUCE_BTN = "up_reduceBtn";

	protected const string CLICK_ADD = "click_add";

	protected const string CLICK_REDUCE_BTN = "click_reduceBtn";

	protected const string LONG_PRESS_REDUCE_BTN = "longPress_reduceBtn";

	protected UIBindingBinderWrap<CellBasicItem> m_moduleCellbasicItem;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSelNum;

	protected GameObjectBinderWrapBool m_activeEmpty;

	protected GameObjectBinderWrapBool m_activeContent;

	protected GameObjectBinderWrapBool m_activeSelect;

	protected LButtonBinderWrap<UnityAction> m_upReduceBtn;

	protected LButtonBinderWrap<UnityAction> m_clickAdd;

	protected LButtonBinderWrap<UnityAction> m_clickReduceBtn;

	protected LButtonBinderWrap<UnityAction> m_longPressReduceBtn;

	protected const string DARKSAFER = "darksafer";

	protected const string CELL_SOUL_ESSENCE_SUBMIT_ITEM = "cellSoulEssenceSubmitItem";

	protected UIDarkenSafeHelper m_darksafer;

	protected RectTransform m_cellSoulEssenceSubmitItem;

	private CellSoulEssenceSubmitItemParams m_data;

	private int m_index;

	private TimerComponent m_longPressTimer;

	private const string MAIN_LONG_PRESS_TIMER = "SoulEssenceSubmitItemMainLongPress";

	private const string REDUCE_LONG_PRESS_TIMER = "SoulEssenceSubmitItemReduceLongPress";

	private const string REDUCE_LONG_PRESS_DELAY_TIMER = "SoulEssenceSubmitItemReduceLongPressDelay";

	private const float LongPressAccelerateDelay = 2f;

	private const float ReduceLongPressDelay = 0.4f;

	private static readonly float LongPressStepInterval1 = LoadStepInterval("ITEM_NUM_CHANGE_SPEED_01", 0.05f);

	private static readonly float LongPressStepInterval2 = LoadStepInterval("ITEM_NUM_CHANGE_SPEED_02", 0.025f);

	private float m_longPressHoldTime;

	private float m_longPressSinceLastStep;

	private bool m_reduceLongPressFired;

	private const int SoulEssenceStackDisplayCommonItemId = 1810011;

	public CellSoulEssenceSubmitItemParams Data => m_data;

	public override void BindComponent()
	{
		base.BindComponent();
		m_darksafer = bind.GetComponent<UIDarkenSafeHelper>("darksafer");
		m_cellSoulEssenceSubmitItem = bind.GetComponent<RectTransform>("cellSoulEssenceSubmitItem");
		m_moduleCellbasicItem = new UIBindingBinderWrap<CellBasicItem>("module_CellbasicItem", bind, this);
		m_txtSelNum = new LTextMeshProUGUIBinderWrap<string>("txt_selNum", bind);
		m_activeEmpty = new GameObjectBinderWrapBool("active_empty", bind);
		m_activeContent = new GameObjectBinderWrapBool("active_content", bind);
		m_activeSelect = new GameObjectBinderWrapBool("active_select", bind);
		m_upReduceBtn = new LButtonBinderWrap<UnityAction>("up_reduceBtn", bind);
		m_clickAdd = new LButtonBinderWrap<UnityAction>("click_add", bind);
		m_clickReduceBtn = new LButtonBinderWrap<UnityAction>("click_reduceBtn", bind);
		m_longPressReduceBtn = new LButtonBinderWrap<UnityAction>("longPress_reduceBtn", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleCellbasicItem.Dispose();
	}

	private static float LoadStepInterval(string gameKey, float fallback)
	{
		TDGame data = TDGameTable.GetData(gameKey);
		if (data.IsEmpty())
		{
			return fallback;
		}
		float floatVal = data.floatVal;
		if (!(floatVal > 0f))
		{
			return fallback;
		}
		return floatVal;
	}

	public override void Created()
	{
		m_longPressTimer = AddComponent<TimerComponent>();
		m_clickAdd.Add = OnClickAddBtn;
		m_clickReduceBtn.Add = OnClickReduceBtn;
		m_longPressReduceBtn.Add = OnLongPressReduceBtn;
		m_upReduceBtn.Add = OnUpReduceBtn;
	}

	public void Refresh(CellSoulEssenceSubmitItemParams data, int index)
	{
		StopMainLongPress();
		StopReduceLongPress();
		m_reduceLongPressFired = false;
		m_data = data;
		m_index = index;
		if (data == null)
		{
			return;
		}
		m_activeEmpty.Value = data.empty;
		m_activeContent.Value = !data.empty;
		ApplyGrayDisplay(data.bGrayDisplay);
		int itemType = data.itemType;
		int itemId = data.itemId;
		ulong guid = (ulong)data.guid;
		int itemNum = data.itemNum;
		if (data.bSoulEssenceStack)
		{
			itemType = 3;
			itemId = 1810011;
			guid = 0uL;
		}
		else if (data.itemType == 9)
		{
			itemNum = 0;
		}
		CellBasicItemParams cellBasicItemParams = new CellBasicItemParams
		{
			itemType = itemType,
			itemId = itemId,
			guid = guid,
			itemNum = itemNum,
			noReddot = true,
			noTip = true,
			qualityLineActive = true,
			selectCallback = OnBtnSelect,
			deselectCallback = OnBtnDeselect
		};
		if (data.bMuti)
		{
			cellBasicItemParams.callback = (CellBasicItemParams _) =>
			{
				OnClickMainBtn();
			};
			cellBasicItemParams.longPressCallback = (CellBasicItemParams _) =>
			{
				OnLongPressMainBtn();
			};
			cellBasicItemParams.upCallback = (CellBasicItemParams _) =>
			{
				OnUpMainBtn();
			};
		}
		else
		{
			cellBasicItemParams.callback = (CellBasicItemParams _) =>
			{
				OnClickMainBtn();
			};
		}
		m_moduleCellbasicItem.Value.SetDataContent(cellBasicItemParams, -1);
		UpdateSelectView();
	}

	protected virtual void ApplyGrayDisplay(bool gray)
	{
		if (gray)
		{
			m_darksafer.SetGray();
		}
		else
		{
			m_darksafer.ResetColors();
		}
	}

	private void OnClickMainBtn()
	{
		StopMainLongPress();
		if (!m_data.bSoulEssenceStack)
		{
			if (m_data.itemType == 9 && m_data.itemSelectNum == 1)
			{
				ApplySelectChange(-1);
			}
			else
			{
				ApplySelectChange(1);
			}
		}
	}

	private void OnLongPressMainBtn()
	{
		StopMainLongPress();
		StopReduceLongPress();
		if (!m_data.bSoulEssenceStack && ApplySelectChange(1) && !IsSelectNumMax())
		{
			BeginContinuousChange("SoulEssenceSubmitItemMainLongPress", 1, IsSelectNumMax);
		}
	}

	private void OnUpMainBtn()
	{
		StopMainLongPress();
	}

	private void BeginContinuousChange(string timerKey, int delta, Func<bool> stopWhen)
	{
		m_longPressHoldTime = 0f;
		m_longPressSinceLastStep = 0f;
		m_longPressTimer.RemoveTimer(timerKey);
		m_longPressTimer.AddTimer(timerKey, (float deltaTime) =>
		{
			m_longPressHoldTime += deltaTime;
			m_longPressSinceLastStep += deltaTime;
			float num = ((m_longPressHoldTime >= 2f) ? LongPressStepInterval2 : LongPressStepInterval1);
			if (!(m_longPressSinceLastStep < num))
			{
				m_longPressSinceLastStep -= num;
				if (!ApplySelectChange(delta) || (stopWhen != null && stopWhen()))
				{
					m_longPressTimer.RemoveTimer(timerKey);
				}
			}
		});
	}

	public void OnClickAddBtn()
	{
		if (m_data != null)
		{
			if (m_data.selectDeltaFunc != null)
			{
				ApplySelectChange(1);
			}
			else
			{
				m_data.clickAddBtnCallback?.Invoke();
			}
		}
	}

	public void OnClickReduceBtn()
	{
		StopReduceLongPress();
		StopMainLongPress();
		if (m_reduceLongPressFired)
		{
			m_reduceLongPressFired = false;
		}
		else if (m_data != null && m_data.itemSelectNum > 0)
		{
			ApplySelectChange(-1);
		}
	}

	public void OnLongPressReduceBtn()
	{
		StopMainLongPress();
		if (m_longPressTimer != null && m_longPressTimer.FindTimer("SoulEssenceSubmitItemReduceLongPress"))
		{
			return;
		}
		StopReduceLongPress();
		if (m_data != null && m_data.bMuti && m_data.itemSelectNum > 0 && ApplySelectChange(-1))
		{
			m_reduceLongPressFired = true;
			BeginContinuousChange("SoulEssenceSubmitItemReduceLongPress", -1, () => m_data == null || m_data.itemSelectNum <= 0);
		}
	}

	public void OnDownReduceBtn()
	{
		StopReduceLongPress();
		StopMainLongPress();
		m_reduceLongPressFired = false;
		if (m_data == null || m_data.itemSelectNum <= 0 || !ApplySelectChange(-1))
		{
			return;
		}
		if (m_clickReduceBtn.bindData.obj is LButton lButton)
		{
			lButton.TryPlayAudio(lButton.m_triggerAudioType);
		}
		if (!m_data.bMuti)
		{
			return;
		}
		m_longPressTimer.AddTimerOnce("SoulEssenceSubmitItemReduceLongPressDelay", (float _) =>
		{
			if (m_data != null && m_data.itemSelectNum > 0)
			{
				m_reduceLongPressFired = true;
				BeginContinuousChange("SoulEssenceSubmitItemReduceLongPress", -1, () => m_data == null || m_data.itemSelectNum <= 0);
			}
		}, 0.4f);
	}

	public void OnUpReduceBtn()
	{
		StopReduceLongPress();
	}

	private bool ApplySelectChange(int delta)
	{
		if (m_data == null || m_data.selectDeltaFunc == null)
		{
			return false;
		}
		if (delta < 0 && !m_data.empty && m_data.itemSelectNum <= 0)
		{
			return false;
		}
		if (!m_data.selectDeltaFunc(m_index, delta))
		{
			return false;
		}
		UpdateSelectView();
		return true;
	}

	private bool IsSelectNumMax()
	{
		if (m_data == null || m_data.itemNum <= 0)
		{
			return false;
		}
		return m_data.itemSelectNum >= GetMaxSelectNum();
	}

	private int GetMaxSelectNum()
	{
		if (m_data != null)
		{
			return Mathf.Max(0, m_data.itemNum);
		}
		return 0;
	}

	private void StopMainLongPress()
	{
		m_longPressTimer?.RemoveTimer("SoulEssenceSubmitItemMainLongPress");
	}

	private void StopReduceLongPress()
	{
		m_longPressTimer?.RemoveTimer("SoulEssenceSubmitItemReduceLongPress");
		m_longPressTimer?.RemoveTimer("SoulEssenceSubmitItemReduceLongPressDelay");
	}

	public void UpdateSelectView()
	{
		if (m_data == null)
		{
			m_activeSelect.Value = false;
			m_txtSelNum.Value = string.Empty;
			return;
		}
		bool flag = m_data.itemSelectNum > 0;
		bool flag2 = flag && m_data.bMuti;
		m_activeSelect.Value = flag;
		m_txtSelNum.Value = (flag2 ? m_data.itemSelectNum.ToString() : string.Empty);
	}

	private void OnBtnSelect()
	{
		m_data?.selectCallback?.Invoke(this);
	}

	private void OnBtnDeselect()
	{
		m_data?.deselectCallback?.Invoke(this);
	}
}
