using System;
using Azur.Gameplay;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleSelectNumSlider : UIModule
{
	protected const string TXT_NUM = "txt_num";

	protected const string INTERACTABLE_BTN_ADD = "interactable_btn_add";

	protected const string INTERACTABLE_BTN_DECREASE = "interactable_btn_decrease";

	protected const string INTERACTABLE_BTN_MAX = "interactable_btn_max";

	protected const string CLICK_ADD = "Click_Add";

	protected const string CLICK_MAX = "Click_Max";

	protected const string CLICK_DEL = "Click_Del";

	protected const string CLICK_MIN = "Click_Min";

	protected LTextMeshProUGUIBinderWrap<string> m_txtNum;

	protected LButtonBinderWrapBool m_interactableBtnAdd;

	protected LButtonBinderWrapBool m_interactableBtnDecrease;

	protected LButtonBinderWrapBool m_interactableBtnMax;

	protected LButtonBinderWrap<UnityAction> m_clickAdd;

	protected LButtonBinderWrap<UnityAction> m_clickMax;

	protected LButtonBinderWrap<UnityAction> m_clickMin;

	protected LButtonBinderWrap<UnityAction> m_clickDel;

	protected const string NUM_SLIDER = "num_slider";

	protected LSlider m_numSlider;

	private int curNum;

	private int maxNum = 999;

	private int minNum = 1;

	public Action OnRefresh;

	private Action<int> m_numChangeCallback;

	private float m_lastSlideAudioTime;

	private const float SLIDE_AUDIO_INTERVAL = 0.1f;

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
		m_numSlider = bind.GetComponent<LSlider>("num_slider");
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("txt_num", bind);
		m_interactableBtnAdd = new LButtonBinderWrapBool("interactable_btn_add", bind);
		m_interactableBtnDecrease = new LButtonBinderWrapBool("interactable_btn_decrease", bind);
		m_interactableBtnMax = new LButtonBinderWrapBool("interactable_btn_max", bind);
		m_clickAdd = new LButtonBinderWrap<UnityAction>("Click_Add", bind);
		m_clickMax = new LButtonBinderWrap<UnityAction>("Click_Max", bind);
		m_clickDel = new LButtonBinderWrap<UnityAction>("Click_Del", bind);
		m_clickMin = new LButtonBinderWrap<UnityAction>("Click_Min", bind);
	}

	public override void Created()
	{
		m_clickAdd.Add = OnClickAdd;
		m_clickDel.Add = OnClickDel;
		m_clickMax.Add = OnClickMax;
		m_clickMin.Add = OnClickMin;
		m_numSlider.onValueChanged.AddListener(OnNumValueChanged);
	}

	public void OnNumValueChanged(float value)
	{
		curNum = Math.Clamp((int)value, MinNum, MaxNum);
		m_numSlider.SetValueWithoutNotify(curNum);
		m_numChangeCallback?.Invoke(curNum);
		OnRefresh?.Invoke();
		refreshBtnStatus();
		if (Time.unscaledTime - m_lastSlideAudioTime >= 0.1f)
		{
			m_lastSlideAudioTime = Time.unscaledTime;
			GameAudioManager.PlaySound("Play_SFX_System_UI_General_Slide_L1");
		}
	}

	public void initModule(Action<int> ValueChangeCallback, int max, int min = 1, int defaultSelectNum = 1)
	{
		minNum = min;
		maxNum = ((max <= 0) ? 1 : max);
		m_numChangeCallback = ValueChangeCallback;
		curNum = defaultSelectNum;
		m_numSlider.minValue = minNum;
		m_numSlider.maxValue = maxNum;
		m_numSlider.wholeNumbers = true;
		m_numSlider.value = defaultSelectNum;
		m_numSlider.direction = ((maxNum == 1) ? LSlider.Direction.RightToLeft : LSlider.Direction.LeftToRight);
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

	private void changeNum(int num)
	{
		curNum = Math.Clamp(num, minNum, maxNum);
		showNum();
		m_numChangeCallback?.Invoke(curNum);
	}

	private void showNum()
	{
		m_numSlider.SetValueWithoutNotify(curNum);
		refreshBtnStatus();
	}

	private void refreshBtnStatus()
	{
		m_interactableBtnAdd.Value = curNum < maxNum;
		m_interactableBtnDecrease.Value = curNum > minNum;
		m_interactableBtnMax.Value = curNum < maxNum;
	}

	private void OnClickAdd()
	{
		curNum = Math.Clamp(curNum + 1, MinNum, MaxNum);
		m_numSlider.SetValueWithoutNotify(curNum);
		m_numChangeCallback?.Invoke(curNum);
		OnRefresh?.Invoke();
		refreshBtnStatus();
	}

	private void OnClickDel()
	{
		curNum = Math.Clamp(curNum - 1, MinNum, MaxNum);
		m_numSlider.SetValueWithoutNotify(curNum);
		m_numChangeCallback?.Invoke(curNum);
		OnRefresh?.Invoke();
		refreshBtnStatus();
	}

	private void OnClickMax()
	{
		curNum = maxNum;
		m_numSlider.SetValueWithoutNotify(curNum);
		m_numChangeCallback?.Invoke(curNum);
		OnRefresh?.Invoke();
		refreshBtnStatus();
	}

	private void OnClickMin()
	{
		curNum = minNum;
		m_numSlider.SetValueWithoutNotify(curNum);
		m_numChangeCallback?.Invoke(curNum);
		OnRefresh?.Invoke();
		refreshBtnStatus();
	}
}
