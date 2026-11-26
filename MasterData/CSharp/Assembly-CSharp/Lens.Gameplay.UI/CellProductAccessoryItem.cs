using System;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class CellProductAccessoryItem : UIModule
{
	protected const string ACTIVE_RECOMMEND = "active_recommend";

	protected const string ACTIVE_GLOD_FLOW = "active_glodFlow";

	protected const string ACTIVE_PURPLE_FLOW = "active_purpleFlow";

	protected const string BTN_CLICK = "btn_click";

	protected GameObjectBinderWrapBool m_activeRecommend;

	protected GameObjectBinderWrapBool m_activeGlodFlow;

	protected GameObjectBinderWrapBool m_activePurpleFlow;

	protected LButtonBinderWrap<UnityAction> m_btnClick;

	protected const string CELL_ICON_CIRCLE = "cellIconCircle";

	protected RectTransform m_cellIconCircle;

	private int m_locateItemId;

	private int m_itemId;

	private int m_itemType;

	private bool m_isRecommend;

	private Action<int, int> m_clickCallback;

	private Action<int, int> m_changeCallback;

	private CellIconCircle m_cellIconCircleComp;

	public override void BindComponent()
	{
		base.BindComponent();
		m_cellIconCircle = bind.GetComponent<RectTransform>("cellIconCircle");
		m_activeRecommend = new GameObjectBinderWrapBool("active_recommend", bind);
		m_activeGlodFlow = new GameObjectBinderWrapBool("active_glodFlow", bind);
		m_activePurpleFlow = new GameObjectBinderWrapBool("active_purpleFlow", bind);
		m_btnClick = new LButtonBinderWrap<UnityAction>("btn_click", bind);
	}

	public override void Created()
	{
		m_cellIconCircleComp = AddModule<CellIconCircle, GameObject>(this, m_cellIconCircle.gameObject);
		m_btnClick.Add = OnClickItem;
	}

	public override void OnClose()
	{
		base.OnClose();
		m_clickCallback = null;
		m_changeCallback = null;
	}

	public void SetClickCallback(Action<int, int> callback)
	{
		m_clickCallback = callback;
	}

	public void SetCellData(RewardData data, int itemId, bool isRecommend = false, Action<int, int> callback = null)
	{
		m_itemId = data.itemId;
		m_itemType = data.itemType;
		m_clickCallback = callback;
		SetRecommend(isRecommend);
		SetLocateState(itemId);
		RefreshCellBasicItem(data);
	}

	public void RefreshCellBasicItem(RewardData data)
	{
		if (bind != null)
		{
			CellIconCircle.CellIconCircleParams cellIconCircleParams = new CellIconCircle.CellIconCircleParams();
			cellIconCircleParams.itemType = data.itemType;
			cellIconCircleParams.itemId = data.itemId;
			cellIconCircleParams.itemNum = data.itemNum;
			cellIconCircleParams.hideReduceNum = true;
			cellIconCircleParams.noTip = false;
			m_cellIconCircleComp.SetGeneralContent(data.itemType, data.itemId, cellIconCircleParams);
			int quality = AzurWorld.ItemMgr.getItemConfig(cellIconCircleParams.itemType, cellIconCircleParams.itemId).quality;
			m_activeGlodFlow.Value = quality == 4;
			m_activePurpleFlow.Value = quality == 3;
		}
	}

	public void SetGeneralContent(CellIconCircle.CellIconCircleParams param)
	{
		m_itemId = param.itemId;
		m_itemType = param.itemType;
		SetRecommend(isRecommend: false);
		SetLocateState(-1);
		m_cellIconCircleComp.SetGeneralContent(param.itemType, param.itemId, param);
	}

	private void OnClickItem()
	{
		if (m_clickCallback != null)
		{
			m_clickCallback(m_itemId, m_itemType);
		}
	}

	public void SetLocateState(int itemId)
	{
		m_locateItemId = itemId;
	}

	public void SetRecommend(bool isRecommend)
	{
		m_isRecommend = isRecommend;
		if (bind != null)
		{
			m_activeRecommend.Value = isRecommend;
		}
	}

	public void SetSelected(bool isSelected)
	{
		if (bind != null)
		{
			CellIconCircle.STATE state = ((!isSelected) ? CellIconCircle.STATE.NORMAL : CellIconCircle.STATE.SELECTED);
			m_cellIconCircleComp.RefreshState(state);
		}
	}

	public void SetChangeCallback(Action<int, int> changeCallback)
	{
		m_changeCallback = changeCallback;
		m_cellIconCircleComp.SetBtnTransActive(changeCallback != null);
		if (changeCallback != null)
		{
			m_cellIconCircleComp.setBtnTransCallback((LuaTable cellIconCircle) =>
			{
				if (m_changeCallback != null)
				{
					m_changeCallback(m_itemId, m_itemType);
				}
			});
		}
		else
		{
			m_cellIconCircleComp.setBtnTransCallback(null);
		}
	}

	public void SetBtnTransActive(bool isBtnTransActive)
	{
		m_cellIconCircleComp.SetBtnTransActive(isBtnTransActive);
	}

	public int GetItemId()
	{
		return m_itemId;
	}

	public int GetItemType()
	{
		return m_itemType;
	}
}
