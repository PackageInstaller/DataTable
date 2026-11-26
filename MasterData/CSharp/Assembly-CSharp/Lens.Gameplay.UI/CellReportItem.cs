using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellReportItem : UIModule
{
	protected const string UID = "uid";

	protected const string TEXT_NO_SELECTED = "TextNoSelected";

	protected const string TEXT_SELECTED = "TextSelected";

	protected LTabItemBinderWrapInt m_uid;

	protected LTextMeshProUGUIBinderWrap<string> m_textNoSelected;

	protected LTextMeshProUGUIBinderWrap<string> m_textSelected;

	protected const string BUTTON = "button";

	protected const string CELL_REPORT_INFO = "cellReportInfo";

	protected const string TAB_ITEM = "tabItem";

	protected LButton m_button;

	protected Animator m_cellReportInfo;

	protected LTabItem m_tabItem;

	private static readonly int SelectAnimatorParameter = Animator.StringToHash("select");

	public override void BindComponent()
	{
		base.BindComponent();
		m_button = bind.GetComponent<LButton>("button");
		m_cellReportInfo = bind.GetComponent<Animator>("cellReportInfo");
		m_tabItem = bind.GetComponent<LTabItem>("tabItem");
		m_uid = new LTabItemBinderWrapInt("uid", bind);
		m_textNoSelected = new LTextMeshProUGUIBinderWrap<string>("TextNoSelected", bind);
		m_textSelected = new LTextMeshProUGUIBinderWrap<string>("TextSelected", bind);
	}

	public override void Created()
	{
		m_button.onClick.AddListener(OnClick);
		m_tabItem.onViewUpdate += OnTabUpdate;
	}

	public override void Destroy()
	{
		m_button.onClick.RemoveListener(OnClick);
		m_tabItem.onViewUpdate -= OnTabUpdate;
		base.Destroy();
	}

	public void SetData(int entryId)
	{
		string reasonName = PageReportPlayerSingle.GetReasonName(entryId);
		m_uid.Value = entryId;
		m_textSelected.Value = reasonName;
		m_textNoSelected.Value = reasonName;
		OnTabUpdate(m_tabItem.isOn);
	}

	private void OnTabUpdate(bool isSelected)
	{
		m_cellReportInfo.SetBool(SelectAnimatorParameter, isSelected);
	}

	private void OnClick()
	{
		m_tabItem.isOn = true;
	}
}
