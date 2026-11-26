using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleMapExplorationInfo_Top : UIModule
{
	protected const string M_TITLE = "m_title";

	protected const string M_IMG_FILL_AMOUNT = "m_ImgFillAmount";

	protected const string M_PROCESS_TEXT = "m_processText";

	protected const string SUMMY_LIST = "summy_list";

	protected const string M_PROCESS_SLIDER = "m_processSlider";

	protected const string ONCLICK_LEFT = "onclick_left";

	protected const string ONCLICK_RIGHT = "onclick_right";

	protected const string GO_PROGRESS_EXP = "go_progressExp";

	protected LTextMeshProUGUIBinderWrap<string> m_mTitle;

	protected LImageBinderWrapFloat m_mImgFillAmount;

	protected LTextMeshProUGUIBinderWrap<string> m_mProcessText;

	protected LListBinderModuleWrap<cellExplorationSummary> m_summyList;

	protected LSliderBinderWrapFloat m_mProcessSlider;

	protected LButtonBinderWrap<UnityAction> m_onclickLeft;

	protected LButtonBinderWrap<UnityAction> m_onclickRight;

	protected GameObjectBinderWrapBool m_goProgressExp;

	private readonly List<MapExplorationSummaryCellData> m_summaryItems = new List<MapExplorationSummaryCellData>();

	private Action m_onSwitchPrevArea;

	private Action m_onSwitchNextArea;

	private bool m_areaSwitchBound;

	public override void BindComponent()
	{
		base.BindComponent();
		m_mTitle = new LTextMeshProUGUIBinderWrap<string>("m_title", bind);
		m_mImgFillAmount = new LImageBinderWrapFloat("m_ImgFillAmount", bind);
		m_mProcessText = new LTextMeshProUGUIBinderWrap<string>("m_processText", bind);
		m_summyList = new LListBinderModuleWrap<cellExplorationSummary>("summy_list", bind, this);
		m_mProcessSlider = new LSliderBinderWrapFloat("m_processSlider", bind);
		m_onclickLeft = new LButtonBinderWrap<UnityAction>("onclick_left", bind);
		m_onclickRight = new LButtonBinderWrap<UnityAction>("onclick_right", bind);
		m_goProgressExp = new GameObjectBinderWrapBool("go_progressExp", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_summyList.Dispose();
	}

	public override void Created()
	{
		m_summyList.SetOnAddAction(OnAddSummaryCell);
	}

	public void InitAreaSwitch(Action onPrev, Action onNext)
	{
		if (!m_areaSwitchBound)
		{
			m_onclickLeft.Add = OnClickLeft;
			m_onclickRight.Add = OnClickRight;
			m_areaSwitchBound = true;
		}
		m_onSwitchPrevArea = onPrev;
		m_onSwitchNextArea = onNext;
	}

	private void OnClickLeft()
	{
		m_onSwitchPrevArea?.Invoke();
	}

	private void OnClickRight()
	{
		m_onSwitchNextArea?.Invoke();
	}

	public void SetPageData(MapExplorationInfoPageData data)
	{
		m_summaryItems.Clear();
		if (data != null)
		{
			m_summaryItems.AddRange(data.SummaryItems);
		}
		m_mTitle.Value = data?.Title ?? string.Empty;
		bool flag = !string.IsNullOrEmpty(data?.ProgressPercentText);
		m_mImgFillAmount.Value = (flag ? data.ProgressFill : 0f);
		m_mProcessSlider.Value = (flag ? data.ProgressFill : 0f);
		m_mProcessText.Value = (flag ? data.ProgressPercentText : string.Empty);
		m_summyList.Count = m_summaryItems.Count;
		m_goProgressExp.Value = m_mProcessSlider.Value > 0f;
	}

	private void OnAddSummaryCell(GameObject go, int index, bool isReload, cellExplorationSummary cell)
	{
		if (cell != null && index >= 0 && index < m_summaryItems.Count)
		{
			cell.SetDataContent(m_summaryItems.get_Item(index), index);
			cell.HasShowLine(index != m_summaryItems.Count - 1);
		}
	}
}
