using System;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class CellQuickItemBag : UIModule
{
	private LDynamicModule m_cellIconBagDynamicModule;

	private const string BTN_NAME = "button";

	private int m_cellIndex;

	private int m_itemId;

	private int m_itemNum;

	private Action<int> m_onClickCellQuickItemBagCallback;

	private bool m_noTip;

	private bool m_isInQuickItemBar;

	private bool m_isSelect;

	public LButton btn { get; private set; }

	private bool m_isEmpty => m_itemId == -1;

	private void InitBindComponents()
	{
		m_cellIconBagDynamicModule = bind.GetComponent<LDynamicModule>("cellIconBagDynamicModule");
		m_cellIconBagDynamicModule.AddToggleModuleDef("cellIconBag", "UI/CommonModules/cellIconBag");
	}

	private void DisposeBindComponents()
	{
		m_cellIconBagDynamicModule = null;
	}

	public int GetCellIndex()
	{
		return m_cellIndex;
	}

	public int GetItemId()
	{
		return m_itemId;
	}

	public bool GetIsInQuickItemBar()
	{
		return m_isInQuickItemBar;
	}

	private void ResetFields()
	{
		m_cellIndex = -1;
		m_itemId = -1;
		m_itemNum = -1;
		m_onClickCellQuickItemBagCallback = null;
		m_noTip = false;
		m_isInQuickItemBar = false;
		m_isSelect = false;
	}

	public override void Created()
	{
		InitBindComponents();
		ResetFields();
	}

	public override void OnClose()
	{
		DisposeBindComponents();
		ResetFields();
		ClearGamepad();
	}

	public void RefreshCell(int cellIndex, int itemId, int itemNum, Action<int> callback = null, bool noTip = true)
	{
		if (m_cellIndex != cellIndex || m_itemId != itemId || m_itemNum != itemNum)
		{
			m_cellIndex = cellIndex;
			m_itemId = itemId;
			m_itemNum = itemNum;
			m_onClickCellQuickItemBagCallback = callback;
			m_noTip = noTip;
			if (m_cellIconBagDynamicModule.currentModuleName != "cellIconBag")
			{
				m_cellIconBagDynamicModule.SetCurrentModuleByKey<CellIconBag>(this, "cellIconBag", ELPrefabLoadType.ForceSync, RefreshCellIconBag);
			}
			else
			{
				RefreshCellIconBag(m_cellIconBagDynamicModule.GetCurrentUIModule() as CellIconBag);
			}
		}
	}

	private void RefreshCellIconBag(CellIconBag cellIconBag)
	{
		UnityEngine.Object.Destroy(cellIconBag.uiBinding.GetBindComponent<RectTransform>("img_icon").GetComponent<CanvasGroup>());
		RectTransform component = cellIconBag.gameObject.GetComponent<RectTransform>();
		float num = gameObject.GetComponent<RectTransform>().rect.x / component.rect.x;
		component.localScale = new Vector3(num, num, 1f);
		if (!m_isEmpty)
		{
			cellIconBag.SetGeneralContent(3, m_itemId, m_itemNum, OnClickCellQuickItemBag, null, m_noTip);
		}
		else
		{
			cellIconBag.scriptObject.DoAction<int, LuaTable, LuaTable>("setGeneralContent", 24, null, null);
		}
		btn = cellIconBag.uiBinding.GetBindComponent<LButton>("button");
		btn.onSelected.RemoveListener(OnSelected);
		btn.onSelected.AddListener(OnSelected);
		btn.onDeselected.RemoveListener(OnDeselected);
		btn.onDeselected.AddListener(OnDeselected);
	}

	public void RefreshIsInQuickItemBar(bool isInQuickItemBar)
	{
		m_isInQuickItemBar = isInQuickItemBar;
		(m_cellIconBagDynamicModule.GetCurrentUIModule() as CellIconBag)?.SetReceiveActive(isInQuickItemBar);
	}

	public void SetSelect(bool isSelect)
	{
		if (m_isSelect != isSelect && !(m_cellIconBagDynamicModule.currentModuleName != "cellIconBag"))
		{
			m_isSelect = isSelect;
			(m_cellIconBagDynamicModule.GetCurrentUIModule() as CellIconBag)?.SetSelect(m_isSelect);
		}
	}

	public void PlayFx(string animName)
	{
		(m_cellIconBagDynamicModule.GetCurrentUIModule() as CellIconBag)?.PlayFx(animName);
	}

	public void OnClickCellQuickItemBag()
	{
		m_onClickCellQuickItemBagCallback?.Invoke(m_cellIndex);
	}

	private void ClearGamepad()
	{
		if ((bool)btn)
		{
			btn.onSelected.RemoveListener(OnSelected);
			btn.onDeselected.RemoveListener(OnDeselected);
		}
	}

	private void OnSelected()
	{
		if (GetParentPage() is PageQuickItemBag pageQuickItemBag)
		{
			pageQuickItemBag.OnSelectedBagCell(this);
		}
	}

	private void OnDeselected()
	{
		if (GetParentPage() is PageQuickItemBag pageQuickItemBag)
		{
			pageQuickItemBag.OnDeselectedBagCell(this);
		}
	}
}
