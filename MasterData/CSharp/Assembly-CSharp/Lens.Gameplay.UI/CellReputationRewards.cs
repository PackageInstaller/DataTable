using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellReputationRewards : UIModule
{
	protected const string LIST_TAB = "listTab";

	protected const string TFM_CHECK = "tfmCheck";

	protected const string TXTLV = "txtlv";

	protected const string SELECT_BG = "selectBg";

	protected const string IMG_PEN = "img_pen";

	protected const string IMG_LOCK = "img_lock";

	protected LListBinderModuleWrap<CellReputationItem> m_listTab;

	protected GameObjectBinderWrapBool m_tfmCheck;

	protected LTextMeshProUGUIBinderWrap<string> m_txtlv;

	protected GameObjectBinderWrapBool m_selectBg;

	protected GameObjectBinderWrapBool m_imgPen;

	protected GameObjectBinderWrapBool m_imgLock;

	protected const string ANI_CELL_HOME_LEVEL_INFO = "ani_cellHomeLevelInfo";

	protected const string RECT_LIST_ITEM = "rect_list_item";

	protected const string IMG_LOCK_RECT = "img_lock_rect";

	protected const string LIST_ITEM_RECT = "list_item_rect";

	protected Animation m_aniCellHomeLevelInfo;

	protected RectTransform m_rectListItem;

	protected RectTransform m_imgLockRect;

	protected RectTransform m_listItemRect;

	private int m_forceId;

	private int m_reputationlevel;

	private TDReputationLevel m_tdReputationLevel;

	private List<(int type, int id)> m_unlockContentList;

	private Action<int, int, int, Vector3> m_cellReputationItemCallback;

	private bool m_isLvSatisfy;

	public override void BindComponent()
	{
		base.BindComponent();
		m_aniCellHomeLevelInfo = bind.GetComponent<Animation>("ani_cellHomeLevelInfo");
		m_rectListItem = bind.GetComponent<RectTransform>("rect_list_item");
		m_imgLockRect = bind.GetComponent<RectTransform>("img_lock_rect");
		m_listItemRect = bind.GetComponent<RectTransform>("list_item_rect");
		m_listTab = new LListBinderModuleWrap<CellReputationItem>("listTab", bind, this);
		m_tfmCheck = new GameObjectBinderWrapBool("tfmCheck", bind);
		m_txtlv = new LTextMeshProUGUIBinderWrap<string>("txtlv", bind);
		m_selectBg = new GameObjectBinderWrapBool("selectBg", bind);
		m_imgPen = new GameObjectBinderWrapBool("img_pen", bind);
		m_imgLock = new GameObjectBinderWrapBool("img_lock", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listTab.Dispose();
	}

	public override void Created()
	{
		m_unlockContentList = new List<(int, int)>();
		m_listTab.SetOnAddAction(OnRefreshCell);
	}

	public override void OnClose()
	{
		base.OnClose();
		m_cellReputationItemCallback = null;
	}

	private void OnRefreshCell(GameObject obj, int index, bool flag, CellReputationItem cell)
	{
		if (index >= 0 && index < m_unlockContentList.Count)
		{
			var (type, id) = m_unlockContentList.get_Item(index);
			cell.SetData(id, type, OnCellReputationItemCallback);
		}
	}

	private void OnCellReputationItemCallback(int id, int type, Vector3 pos)
	{
		if (m_cellReputationItemCallback != null)
		{
			m_cellReputationItemCallback(m_reputationlevel, id, type, pos);
		}
	}

	public void SetData(TDReputationLevel tdReputationLevel, Action<int, int, int, Vector3> callback)
	{
		m_tdReputationLevel = tdReputationLevel;
		m_forceId = tdReputationLevel.reputationId;
		m_cellReputationItemCallback = callback;
		RefreshCell();
	}

	public void RefreshCell()
	{
		if (!(m_tdReputationLevel == null))
		{
			int level = ReputationStore.GetStore().GetReputationItemById(m_forceId).Level;
			int num = (m_reputationlevel = m_tdReputationLevel.reputationlevel);
			bool flag = (m_isLvSatisfy = level >= num);
			m_txtlv.Value = num.ToString();
			m_tfmCheck.Value = flag;
			if (flag && level == num)
			{
				m_imgPen.Value = true;
				m_selectBg.Value = true;
				m_imgLock.Value = false;
			}
			else if (flag)
			{
				m_imgPen.Value = false;
				m_selectBg.Value = false;
				m_imgLock.Value = false;
			}
			else
			{
				m_imgPen.Value = false;
				m_selectBg.Value = false;
				m_imgLock.Value = true;
			}
			m_unlockContentList = m_tdReputationLevel.GetAllUnlockContent();
			m_listTab.Count = m_unlockContentList.Count;
		}
	}

	public void ClearSelect()
	{
		if (bind == null)
		{
			return;
		}
		foreach (CellReputationItem item in m_listTab.ModuleTable)
		{
			item.SetSelected(isSelected: false);
		}
	}

	public void SetSelected(int level, int rewardId)
	{
		if (bind == null)
		{
			return;
		}
		foreach (CellReputationItem item in m_listTab.ModuleTable)
		{
			item.SetSelected(m_reputationlevel == level && item.GetId() == rewardId);
		}
	}
}
