using System;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleSelectNum : UIModule
{
	private const string TXT_NUM = "txt_num";

	private const string ON_EDIT_END_NUM = "onEditEnd_num";

	private const string INTERACTABLE_BTN_ADD = "interactable_btn_add";

	private const string INTERACTABLE_BTN_DECREASE = "interactable_btn_decrease";

	private const string INTERACTABLE_BTN_MAX = "interactable_btn_max";

	private const string INTERACTABLE_BTN_MIN = "interactable_btn_min";

	private const string CLICK_ADD = "Click_Add";

	private const string CLICK_MAX = "Click_Max";

	private const string CLICK_DEL = "Click_Del";

	private const string CLICK_MIN = "Click_Min";

	private const string CLICK_CONFIRM = "Click_confirm";

	private LTMPInputFieldBinderWrap<string> m_txtNum;

	private LTMPInputFieldBinderWrap<UnityAction<string>> m_onEditEndNum;

	private LButtonBinderWrapBool m_interactableBtnAdd;

	private LButtonBinderWrapBool m_interactableBtnDecrease;

	private LButtonBinderWrapBool m_interactableBtnMax;

	private LButtonBinderWrapBool m_interactableBtnMin;

	private LButtonBinderWrap<UnityAction> m_clickAdd;

	private LButtonBinderWrap<UnityAction> m_clickMax;

	private LButtonBinderWrap<UnityAction> m_clickDel;

	private LButtonBinderWrap<UnityAction> m_clickMin;

	private LButtonBinderWrap<UnityAction> m_clickConfirm;

	private int curNum;

	private int maxNum = 999;

	private int minNum = 1;

	private LTMPInputField input;

	public Action OnRefresh;

	private Action<int> m_numChangeCallback;

	private Action m_conFirmCallback;

	public int MaxNum
	{
		get
		{
			return maxNum;
		}
		set
		{
			maxNum = value;
		}
	}

	public int MinNum
	{
		get
		{
			return minNum;
		}
		set
		{
			minNum = value;
		}
	}

	public int Num
	{
		get
		{
			return curNum;
		}
		set
		{
			curNum = Math.Clamp(value, minNum, maxNum);
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtNum = new LTMPInputFieldBinderWrap<string>("txt_num", bind);
		m_onEditEndNum = new LTMPInputFieldBinderWrap<UnityAction<string>>("onEditEnd_num", bind);
		m_interactableBtnAdd = new LButtonBinderWrapBool("interactable_btn_add", bind);
		m_interactableBtnDecrease = new LButtonBinderWrapBool("interactable_btn_decrease", bind);
		m_interactableBtnMax = new LButtonBinderWrapBool("interactable_btn_max", bind);
		m_interactableBtnMin = new LButtonBinderWrapBool("interactable_btn_min", bind);
		m_clickAdd = new LButtonBinderWrap<UnityAction>("Click_Add", bind);
		m_clickMax = new LButtonBinderWrap<UnityAction>("Click_Max", bind);
		m_clickDel = new LButtonBinderWrap<UnityAction>("Click_Del", bind);
		m_clickMin = new LButtonBinderWrap<UnityAction>("Click_Min", bind);
		m_clickConfirm = new LButtonBinderWrap<UnityAction>("Click_confirm", bind);
	}

	public override void Created()
	{
		m_clickAdd.Add = OnClickAdd;
		m_clickDel.Add = OnClickDel;
		m_clickMin.Add = OnClickMin;
		m_clickMax.Add = OnClickMax;
		m_clickConfirm.Add = OnClickConfirm;
		m_onEditEndNum.Add = OnInputChanged;
		input = bind.Get<LTMPInputField>("txt_num");
		if (input != null)
		{
			input.onValueChanged.AddListener(OnValueChanged);
		}
	}

	public void initModule(Action<int> ValueChangeCallback, Action ConFirmCallBack, int max, int min = 1, int defaultSelectNum = 1)
	{
		minNum = min;
		maxNum = ((max <= 0) ? 1 : max);
		m_numChangeCallback = ValueChangeCallback;
		m_conFirmCallback = ConFirmCallBack;
		curNum = defaultSelectNum;
		if (curNum > maxNum)
		{
			changeNum(maxNum);
		}
		else if (curNum < minNum)
		{
			changeNum(minNum);
		}
		else
		{
			showNum();
		}
	}

	public void RefreshRange(int max, int min = 1)
	{
		minNum = min;
		maxNum = ((max <= 0) ? 1 : max);
		int num = curNum;
		curNum = Math.Clamp(curNum, minNum, maxNum);
		if (input != null && input.isFocused)
		{
			refreshBtnStatus();
		}
		else
		{
			showNum();
		}
		if (curNum != num)
		{
			m_numChangeCallback?.Invoke(curNum);
		}
	}

	private void changeNum(int num)
	{
		curNum = Math.Clamp(num, minNum, maxNum);
		showNum();
		m_numChangeCallback?.Invoke(curNum);
	}

	private void showNum()
	{
		if (input != null)
		{
			input.text = curNum.ToString();
		}
		refreshBtnStatus();
	}

	private void refreshBtnStatus()
	{
		m_interactableBtnAdd.Value = curNum < maxNum;
		m_interactableBtnDecrease.Value = curNum > minNum;
		m_interactableBtnMax.Value = curNum < maxNum;
		m_interactableBtnMin.Value = curNum > minNum;
	}

	private void OnInputChanged(string arg0)
	{
		int.TryParse(input.text, out curNum);
		curNum = Math.Clamp(curNum, MinNum, MaxNum);
		input.text = curNum.ToString();
		m_numChangeCallback?.Invoke(curNum);
		OnRefresh?.Invoke();
		refreshBtnStatus();
	}

	private void OnValueChanged(string text)
	{
		try
		{
			int value = text.ToInt();
			value = Math.Clamp(value, MinNum, MaxNum);
			input?.SetTextWithoutNotify(value.ToString());
		}
		catch (Exception ex)
		{
			MJLog.LogError(ex.ToString(), ELogModule.UIMgr);
		}
	}

	private void OnClickAdd()
	{
		curNum = Math.Clamp(curNum + 1, MinNum, MaxNum);
		input.text = curNum.ToString();
		m_numChangeCallback?.Invoke(curNum);
		OnRefresh?.Invoke();
		refreshBtnStatus();
	}

	private void OnClickDel()
	{
		curNum = Math.Clamp(curNum - 1, MinNum, MaxNum);
		input.text = curNum.ToString();
		m_numChangeCallback?.Invoke(curNum);
		OnRefresh?.Invoke();
		refreshBtnStatus();
	}

	private void OnClickMax()
	{
		curNum = maxNum;
		input.text = curNum.ToString();
		m_numChangeCallback?.Invoke(curNum);
		OnRefresh?.Invoke();
		refreshBtnStatus();
	}

	private void OnClickConfirm()
	{
		m_conFirmCallback?.Invoke();
	}

	private void OnClickMin()
	{
		curNum = minNum;
		input.text = curNum.ToString();
		m_numChangeCallback?.Invoke(curNum);
		OnRefresh?.Invoke();
		refreshBtnStatus();
	}
}
