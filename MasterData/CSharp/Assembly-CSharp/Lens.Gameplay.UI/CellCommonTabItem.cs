using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellCommonTabItem : UIModule
{
	protected const string TXT_SELECT_NAME = "txt_selectName";

	protected const string TXT_UN_SELECT_NAME = "txt_unSelectName";

	protected const string TAB_ID = "tabId";

	protected const string ACTIVE_LOCK = "active_lock";

	protected const string BTN_CLICK_BLOCK = "btn_clickBlock";

	protected LTextMeshProUGUIBinderWrap<string> m_txtSelectName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtUnSelectName;

	protected LTabItemBinderWrapInt m_tabId;

	protected GameObjectBinderWrapBool m_activeLock;

	protected LButtonBinderWrap<UnityAction> m_btnClickBlock;

	protected const string REDDOT_NORMAL = "reddotNormal";

	protected RectTransform m_reddotNormal;

	private UnityAction<int> m_onClickBlock;

	private int m_Id;

	public override void BindComponent()
	{
		base.BindComponent();
		m_reddotNormal = bind.GetComponent<RectTransform>("reddotNormal");
		m_txtSelectName = new LTextMeshProUGUIBinderWrap<string>("txt_selectName", bind);
		m_txtUnSelectName = new LTextMeshProUGUIBinderWrap<string>("txt_unSelectName", bind);
		m_tabId = new LTabItemBinderWrapInt("tabId", bind);
		m_activeLock = new GameObjectBinderWrapBool("active_lock", bind);
		m_btnClickBlock = new LButtonBinderWrap<UnityAction>("btn_clickBlock", bind);
	}

	public override void Created()
	{
		m_btnClickBlock.Add = OnClick_block;
	}

	public override void OnClose()
	{
		m_btnClickBlock.Remove = OnClick_block;
	}

	public void InitCell(CellCommonTabData param = null)
	{
		m_txtSelectName.Value = param.txt_selectName;
		m_txtUnSelectName.Value = param.txt_unSelectName;
		m_activeLock.Value = param.isLockShow;
		m_tabId.Value = param.tabId;
		m_onClickBlock = param.callback_clickBlock;
		m_Id = param.tabId;
		if (param.redDotKey != null)
		{
			LuaShitManager.L_ReddotManager.DoAction("registerReddot", m_reddotNormal.gameObject, param.redDotKey);
		}
	}

	public void AddClickLockListener(UnityAction<int> callback)
	{
		m_onClickBlock = callback;
	}

	private void OnClick_block()
	{
		if (m_onClickBlock != null)
		{
			m_onClickBlock(m_Id);
		}
	}
}
