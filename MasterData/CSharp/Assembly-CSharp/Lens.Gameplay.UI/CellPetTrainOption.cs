using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellPetTrainOption : UIModule
{
	protected const string BTN_OPTION = "btn_option";

	protected const string GO_SELECTED = "go_selected";

	protected const string GO_LOCK = "go_lock";

	protected const string GO_RATE = "go_rate";

	protected const string IMG_ATTR_ICON = "img_attrIcon";

	protected const string TXT_ATTR_NAME = "txt_attrName";

	protected const string TXT_RATE_RESULT = "txt_rateResult";

	protected const string ACTIVE_UNSELECT = "active_unSelect";

	protected const string IMG_ICON_SELECTED_2 = "img_iconSelected2";

	protected const string GO_RECOMMEND = "go_recommend";

	protected const string GO_MAX = "go_max";

	protected const string GO_REDDOT = "go_reddot";

	protected const string CTRL_RATE = "ctrl_rate";

	protected const string TMP_RESULT = "tmp_result";

	protected LButtonBinderWrap<UnityAction> m_btnOption;

	protected GameObjectBinderWrapBool m_goSelected;

	protected GameObjectBinderWrapBool m_goLock;

	protected GameObjectBinderWrapBool m_goRate;

	protected LImageBinderWrap<string> m_imgAttrIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtAttrName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRateResult;

	protected GameObjectBinderWrapBool m_activeUnSelect;

	protected LImageBinderWrap<string> m_imgIconSelected2;

	protected GameObjectBinderWrapBool m_goRecommend;

	protected GameObjectBinderWrapBool m_goMax;

	protected GameObjectBinderWrapBool m_goReddot;

	protected LUIStateController m_ctrlRate;

	protected LTextMeshProUGUI m_tmpResult;

	private const int LOW_RATE_MAX = 40;

	private static readonly Vector2[] s_blendByButton = new Vector2[6]
	{
		new Vector2(0f, 1f),
		new Vector2(1f, 0.5f),
		new Vector2(1f, -0.5f),
		new Vector2(0f, -1f),
		new Vector2(-1f, -0.5f),
		new Vector2(-1f, 0.5f)
	};

	public readonly string[] m_outlineColorList = new string[5] { "#51b94e", "#37a7b1", "#618bcf", "#de6089", "#de6089" };

	private Action<int> m_clickCallback;

	private UIMousePositionAnimatorDriver m_mousePosDriver;

	private bool m_isRecommend;

	private bool m_isMax;

	private bool m_reddotActive;

	public EPetTrainOptionState State { get; private set; }

	public bool IsSelected { get; private set; }

	public int OptionIndex { get; private set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnOption = new LButtonBinderWrap<UnityAction>("btn_option", bind);
		m_goSelected = new GameObjectBinderWrapBool("go_selected", bind);
		m_goLock = new GameObjectBinderWrapBool("go_lock", bind);
		m_goRate = new GameObjectBinderWrapBool("go_rate", bind);
		m_imgAttrIcon = new LImageBinderWrap<string>("img_attrIcon", bind);
		m_txtAttrName = new LTextMeshProUGUIBinderWrap<string>("txt_attrName", bind);
		m_txtRateResult = new LTextMeshProUGUIBinderWrap<string>("txt_rateResult", bind);
		m_imgIconSelected2 = new LImageBinderWrap<string>("img_iconSelected2", bind);
		m_activeUnSelect = new GameObjectBinderWrapBool("active_unSelect", bind);
		m_goRecommend = new GameObjectBinderWrapBool("go_recommend", bind);
		m_goMax = new GameObjectBinderWrapBool("go_max", bind);
		m_goReddot = new GameObjectBinderWrapBool("go_reddot", bind);
		m_ctrlRate = bind.GetComponent<LUIStateController>("ctrl_rate");
		m_tmpResult = bind.GetComponent<LTextMeshProUGUI>("tmp_result");
	}

	public void SetReddotActive(bool active)
	{
		m_reddotActive = active;
		m_goReddot.Value = active && !m_isMax;
	}

	public override void Created()
	{
		m_btnOption.Add = OnClick;
		if (m_ctrlRate != null)
		{
			m_ctrlRate.Bind(bind);
		}
	}

	public void Init(int optionIndex, Action<int> clickCallback, UIMousePositionAnimatorDriver mousePosDriver = null)
	{
		OptionIndex = optionIndex;
		m_clickCallback = clickCallback;
		m_mousePosDriver = mousePosDriver;
	}

	public void SetAttrInfo(string iconPath, string attrName)
	{
		m_imgAttrIcon.Value = iconPath;
		m_imgIconSelected2.Value = iconPath;
		m_txtAttrName.Value = attrName;
	}

	public void SetState(EPetTrainOptionState state, string rateText = "", int percent = 100)
	{
		State = state;
		int rateCtrlStatus = GetRateCtrlStatus(percent);
		ColorUtility.TryParseHtmlString(m_outlineColorList[rateCtrlStatus], out var color);
		switch (state)
		{
		case EPetTrainOptionState.Disabled:
			m_goLock.Value = !m_isMax;
			m_goRate.Value = false;
			m_goSelected.Value = false;
			m_activeUnSelect.Value = true;
			break;
		case EPetTrainOptionState.Trainable:
			m_goLock.Value = false;
			m_goRate.Value = false;
			m_txtRateResult.Value = rateText;
			m_tmpResult.style.outlineColor = color;
			m_tmpResult.RefreshStyle();
			m_ctrlRate.ChangeStatus(rateCtrlStatus);
			break;
		case EPetTrainOptionState.Guaranteed:
			m_goLock.Value = false;
			m_goRate.Value = false;
			m_txtRateResult.Value = rateText;
			m_tmpResult.style.outlineColor = color;
			m_tmpResult.RefreshStyle();
			m_ctrlRate.ChangeStatus(rateCtrlStatus);
			break;
		}
		RefreshMaxState();
	}

	public int GetRateCtrlStatus(int percent)
	{
		foreach (KeyValuePair<int, TDPetTrainTips> item in TDBaseTable<TDPetTrainTipsTable, TDPetTrainTips, int>.GetInstance())
		{
			TDPetTrainTips value = item.Value;
			if (percent >= value.probabilityMin && percent <= value.probabilityMax)
			{
				return value.id;
			}
		}
		return 1;
	}

	public void ClearState()
	{
		State = EPetTrainOptionState.Disabled;
		IsSelected = false;
		m_goSelected.Value = false;
		m_activeUnSelect.Value = true;
		m_goLock.Value = false;
		m_goRate.Value = false;
		RefreshMaxState();
	}

	public void SetSelected(bool selected)
	{
		bool flag = IsSelected != selected;
		IsSelected = selected;
		m_goSelected.Value = selected;
		if (selected & flag)
		{
			ApplyOutsideRadarBlend();
		}
		m_activeUnSelect.Value = !selected;
	}

	public void SetRecommond(bool isRecommond)
	{
		m_isRecommend = isRecommond;
		RefreshRecommendState();
	}

	public void SetMax(bool isMax)
	{
		m_isMax = isMax;
		RefreshMaxState();
		m_goLock.Value = !isMax;
		RefreshRecommendState();
	}

	private void RefreshMaxState()
	{
		m_goMax.Value = m_isMax;
		m_goReddot.Value = m_reddotActive && !m_isMax;
	}

	private void RefreshRecommendState()
	{
		m_goRecommend.Value = m_isRecommend && !m_isMax;
	}

	private void OnClick()
	{
		bool isSelected = IsSelected;
		m_clickCallback?.Invoke(OptionIndex);
		if (IsSelected)
		{
			ApplyOutsideRadarBlend();
		}
		else if (isSelected)
		{
			m_mousePosDriver?.RestoreDefaultOutsideBlend();
		}
	}

	private void ApplyOutsideRadarBlend()
	{
		if (!(m_mousePosDriver == null) && OptionIndex >= 0 && OptionIndex < s_blendByButton.Length)
		{
			Vector2 vector = s_blendByButton[OptionIndex];
			m_mousePosDriver.SetOutsideBlend(vector.x, vector.y);
		}
	}
}
