using Azur.Gameplay.UI;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellSubmitItemCS : UIModule
{
	private const string ACTIVE_EMPTY = "activeEmpty";

	private const string ACTIVE_SELECT_NUM = "activeSelectNum";

	private const string TXT_SELECT_NUM = "txtSelectNum";

	private const string ACTIVE_MASK = "activeMask";

	private const string ACTIVE_ADD = "activeAdd";

	private const string ACTIVE_SELECT_NUM_BG = "activeSelectNumBg";

	private const string ON_CLICK_REMOVE = "OnClickRemove";

	private const string ACTIVE_BASIC_CELL = "activeBasicCell";

	private const string BASIC_CELL = "BasicCell";

	private GameObjectBinderWrapBool m_activeEmpty;

	private GameObjectBinderWrapBool m_activeSelectNum;

	private LTextMeshProUGUIBinderWrap<string> m_txtSelectNum;

	private GameObjectBinderWrapBool m_activeMask;

	private GameObjectBinderWrapBool m_activeAdd;

	private GameObjectBinderWrapBool m_activeSelectNumBg;

	private LButtonBinderWrap<UnityAction> m_onClickRemove;

	private GameObjectBinderWrapBool m_activeBasicCell;

	private UIBindingBinderWrap<CellBasicItem> m_basicCell;

	private const string GO_ROOT = "go_root";

	private RectTransform m_goRoot;

	public CellSubmitItemParams m_data;

	public bool m_select;

	public int m_selectNum;

	public int m_curCount;

	private TableComponent<CellAccessoryStar> m_AccessoryStarComp;

	public override void BindComponent()
	{
		base.BindComponent();
		m_goRoot = bind.GetComponent<RectTransform>("go_root");
		m_activeEmpty = new GameObjectBinderWrapBool("activeEmpty", bind);
		m_activeSelectNum = new GameObjectBinderWrapBool("activeSelectNum", bind);
		m_txtSelectNum = new LTextMeshProUGUIBinderWrap<string>("txtSelectNum", bind);
		m_activeMask = new GameObjectBinderWrapBool("activeMask", bind);
		m_activeAdd = new GameObjectBinderWrapBool("activeAdd", bind);
		m_activeSelectNumBg = new GameObjectBinderWrapBool("activeSelectNumBg", bind);
		m_onClickRemove = new LButtonBinderWrap<UnityAction>("OnClickRemove", bind);
		m_activeBasicCell = new GameObjectBinderWrapBool("activeBasicCell", bind);
		m_basicCell = new UIBindingBinderWrap<CellBasicItem>("BasicCell", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_basicCell.Dispose();
	}

	public override void Created()
	{
		m_onClickRemove.Add = OnBtnRemove;
	}

	public override void OnClose()
	{
	}

	private void resetData()
	{
	}

	public void refreshView(CellSubmitItemParams data)
	{
		m_data = data;
		m_data.itemShowType = 2;
		refresh(data);
		setSelectedCount(m_data.cellItemNum, m_data.cellItemMaxNum);
	}

	public void refresh(CellSubmitItemParams data)
	{
		m_data = data;
		if (m_data.itemShowType == 1)
		{
			m_basicCell.Value.SetDataContent(null, -1);
			m_activeBasicCell.Value = true;
			m_activeSelectNum.Value = false;
		}
		else if (m_data.itemShowType == 2)
		{
			m_activeBasicCell.Value = true;
			m_activeSelectNum.Value = data.isSelect;
			CellBasicItemParams data2 = new CellBasicItemParams
			{
				itemId = m_data.itemId,
				itemType = m_data.itemType,
				guid = (ulong)m_data.guid,
				noReddot = true,
				callback = clickCallback,
				selectCallback = OnBtnSelect,
				deselectCallback = OnBtnDeselect
			};
			m_basicCell.Value.SetDataContent(data2, -1);
		}
		else if (m_data.itemShowType == 3)
		{
			m_activeBasicCell.Value = true;
			CellBasicItemParams data3 = new CellBasicItemParams
			{
				itemId = m_data.itemId,
				itemType = m_data.itemType,
				guid = (ulong)m_data.guid
			};
			m_basicCell.Value.SetDataContent(data3, -1);
		}
		else if (m_data.itemShowType == 5)
		{
			m_select = false;
			m_activeSelectNum.Value = true;
			m_activeBasicCell.Value = true;
			m_activeEmpty.Value = false;
			m_basicCell.Value.SetDataContent(null, -1);
		}
	}

	public void setCurCount(int curCount)
	{
		if (m_data.itemShowType == 2)
		{
			return;
		}
		m_curCount = curCount;
		if (m_data.needCount != 0)
		{
			if (m_curCount < m_data.needCount)
			{
				m_basicCell.Value.SetNumInfo($"<color=#ff878f>{m_curCount}</color>/{m_data.needCount}");
			}
			else
			{
				m_basicCell.Value.SetNumInfo($"<color=#ff878f>{m_curCount}</color>/{m_data.needCount}");
			}
		}
	}

	public void setSelectedCount(int curSelectedNum, int maxNum)
	{
		m_basicCell.Value.SetNumInfo($"{curSelectedNum}/{maxNum}");
		m_data.cellItemNum = curSelectedNum;
		m_data.cellItemMaxNum = maxNum;
		m_txtSelectNum.Value = "";
		m_activeSelectNum.Value = curSelectedNum != 0;
		m_activeSelectNumBg.Value = curSelectedNum != 0;
	}

	public int setSelect(bool select, int num, int needCount)
	{
		m_select = select;
		m_activeSelectNum.Value = true;
		if (select)
		{
			if (num != 0)
			{
				num = math.min(m_data.itemNum, num);
				if (needCount > 0)
				{
					m_activeSelectNum.Value = false;
					m_activeSelectNumBg.Value = false;
					m_basicCell.Value.SetNumInfo($"{num}/{m_data.itemNum}");
				}
				else
				{
					m_activeSelectNum.Value = true;
					m_activeSelectNumBg.Value = true;
					m_txtSelectNum.Value = num.ToString();
				}
			}
			else
			{
				m_activeSelectNumBg.Value = false;
			}
			return num;
		}
		if (m_data.itemNum != 0)
		{
			m_basicCell.Value.SetNumInfo(m_data.itemNum.ToString());
		}
		m_selectNum = 0;
		m_activeSelectNum.Value = false;
		return 0;
	}

	public int getSelectNum()
	{
		return m_selectNum;
	}

	public UIBindingBinderWrap<CellBasicItem> getCellIcon()
	{
		return m_basicCell;
	}

	public void setSummitItemCount(int curCount)
	{
		m_curCount = curCount;
		if (m_data.needCount != 0)
		{
			if (m_curCount < m_data.needCount)
			{
				m_basicCell.Value.SetNumInfo($"<color=#ff878f>{m_curCount}</color>/{m_data.needCount}");
			}
			else
			{
				m_basicCell.Value.SetNumInfo($"{m_curCount}/{m_data.needCount}");
			}
		}
		else
		{
			m_basicCell.Value.SetNumInfo(m_curCount.ToString());
		}
		if (m_data.itemShowType == 5)
		{
			m_data.itemId = 0;
		}
	}

	public void setCount(int selectCount, int needCount)
	{
		if (m_data.itemShowType == 3)
		{
			setSummitItemCount(selectCount);
		}
		else if (m_data.itemShowType == 2)
		{
			setSelect(selectCount > 0, selectCount, needCount);
		}
	}

	public int getCount()
	{
		if (m_data.itemShowType == 3)
		{
			return getCurCount();
		}
		if (m_data.itemShowType == 2)
		{
			return m_selectNum;
		}
		return 0;
	}

	public int getCurCount()
	{
		return m_curCount;
	}

	public int getSelectId()
	{
		return m_data.guid;
	}

	public GameObject getRaycastGo()
	{
		return m_goRoot.gameObject;
	}

	public bool getActive()
	{
		return m_activeSelectNum.Value;
	}

	public int getItemId()
	{
		return m_data.itemId;
	}

	public void clickCallback(CellBasicItemParams data)
	{
		if (m_data != null && m_data.callback != null)
		{
			m_data.callback(this);
		}
	}

	public void OnBtnRemove()
	{
		if (m_data != null && m_data.removeCallback != null)
		{
			m_data.removeCallback(this);
		}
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
