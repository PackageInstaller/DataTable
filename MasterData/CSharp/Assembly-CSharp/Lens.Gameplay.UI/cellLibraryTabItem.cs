using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class cellLibraryTabItem : UIModule
{
	protected const string TXT_BOOK_GROUP_NAME = "txtBookGroupName";

	protected const string TXT_PROCRESS = "txtProcress";

	protected const string ON_CLICK = "onClick";

	protected const string TFM_SELECTED = "tfmSelected";

	protected const string TFM_UN_SELECTED = "tfmUnSelected";

	protected const string TXT_UN_SLE = "txtUnSle";

	protected const string ACTIVE_SELECTION = "active_selection";

	protected const string ACTIVE_UN_SELC = "active_UnSelc";

	protected const string ACTIVE_LINE_F = "active_lineF";

	protected const string ACTIVE_LINE_B = "active_lineB";

	protected LTextMeshProUGUIBinderWrap<string> m_txtBookGroupName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtProcress;

	protected LButtonBinderWrap<UnityAction> m_onClick;

	protected GameObjectBinderWrapBool m_tfmSelected;

	protected GameObjectBinderWrapBool m_tfmUnSelected;

	protected LTextMeshProUGUIBinderWrap<string> m_txtUnSle;

	protected GameObjectBinderWrapBool m_activeSelection;

	protected GameObjectBinderWrapBool m_activeUnSelc;

	protected GameObjectBinderWrapBool m_activeLineF;

	protected GameObjectBinderWrapBool m_activeLineB;

	private int m_id;

	private bool m_isFirst;

	private bool m_isLast;

	private Action<cellLibraryTabItem> m_callback;

	public int Id => m_id;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtBookGroupName = new LTextMeshProUGUIBinderWrap<string>("txtBookGroupName", bind);
		m_txtProcress = new LTextMeshProUGUIBinderWrap<string>("txtProcress", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
		m_tfmSelected = new GameObjectBinderWrapBool("tfmSelected", bind);
		m_tfmUnSelected = new GameObjectBinderWrapBool("tfmUnSelected", bind);
		m_txtUnSle = new LTextMeshProUGUIBinderWrap<string>("txtUnSle", bind);
		m_activeSelection = new GameObjectBinderWrapBool("active_selection", bind);
		m_activeUnSelc = new GameObjectBinderWrapBool("active_UnSelc", bind);
		m_activeLineF = new GameObjectBinderWrapBool("active_lineF", bind);
		m_activeLineB = new GameObjectBinderWrapBool("active_lineB", bind);
	}

	public override void Created()
	{
		bind.SetAction("onClick", OnClick);
	}

	public void SetData(int id, bool isFirst, bool isLast, Action<cellLibraryTabItem> callback)
	{
		m_id = id;
		m_isFirst = isFirst;
		m_isLast = isLast;
		m_callback = callback;
		RefreshView();
	}

	private void OnClick()
	{
		m_callback?.Invoke(this);
	}

	private void RefreshView()
	{
		TDLibraryBranch data = TDBaseTable<TDLibraryBranchTable, TDLibraryBranch, int>.GetData(m_id);
		if (!(data == null))
		{
			string val = data.name?.value ?? string.Empty;
			bind.SetString("txtBookGroupName", val);
			bind.SetString("txtUnSle", val);
		}
	}

	public void SetSelected(bool isSelected)
	{
		bind.SetBool("tfmSelected", isSelected);
		bind.SetBool("tfmUnSelected", !isSelected);
		bind.SetBool("active_selection", isSelected);
		bind.SetBool("active_UnSelc", !isSelected);
		if (!m_isFirst)
		{
			bind.SetBool("active_lineF", !isSelected);
		}
		if (!m_isLast)
		{
			bind.SetBool("active_lineB", !isSelected);
		}
	}
}
