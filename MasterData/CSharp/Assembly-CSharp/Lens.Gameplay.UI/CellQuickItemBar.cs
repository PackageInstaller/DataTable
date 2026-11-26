using System;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellQuickItemBar : UIModule
{
	private RectTransform m_emptyRoot;

	private RectTransform m_itemRoot;

	private LDynamicModule m_cellIconBagDynamicModule;

	private LButton m_gamepadBtn;

	private const string BTN_NAME = "button";

	private int m_cellIndex;

	private int m_itemId;

	private int m_itemNum;

	private Action<int> m_onClickCellQuickItemBarCallback;

	private bool m_noTip;

	public LImage cdImg { get; private set; }

	private int m_shortcut => m_cellIndex + 1;

	private bool m_isEmpty => m_itemId == -1;

	private void InitBindComponents()
	{
		m_emptyRoot = bind.GetComponent<RectTransform>("emptyRoot");
		m_itemRoot = bind.GetComponent<RectTransform>("itemRoot");
		m_cellIconBagDynamicModule = bind.GetComponent<LDynamicModule>("cellIconBagDynamicModule");
		m_cellIconBagDynamicModule.AddToggleModuleDef("cellIconBag", "UI/CommonModules/cellIconBag");
		m_gamepadBtn = bind.GetComponent<LButton>("gamepadBtn");
		cdImg = bind.GetComponent<LImage>("cdImg");
	}

	private void DisposeBindComponents()
	{
		m_emptyRoot = null;
		m_itemRoot = null;
		m_cellIconBagDynamicModule = null;
		cdImg = null;
	}

	public int GetCellIndex()
	{
		return m_cellIndex;
	}

	private void ResetFields()
	{
		m_cellIndex = -1;
		m_itemId = -1;
		m_itemNum = -1;
		m_onClickCellQuickItemBarCallback = null;
		m_noTip = false;
	}

	public override void Created()
	{
		InitBindComponents();
		ResetFields();
		InitGamepad();
	}

	public override void OnClose()
	{
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
		base.OnClose();
	}

	public override void Destroy()
	{
		DisposeBindComponents();
		ResetFields();
		ClearGamepad();
		base.Destroy();
	}

	public void RefreshCell(int cellIndex, int itemId, int itemNum, Action<int> callback = null, bool noTip = true)
	{
		m_cellIndex = cellIndex;
		m_itemId = itemId;
		m_itemNum = itemNum;
		m_onClickCellQuickItemBarCallback = callback;
		m_noTip = noTip;
		m_emptyRoot.gameObject.TrySetActive(m_isEmpty);
		m_itemRoot.gameObject.TrySetActive(!m_isEmpty);
		m_cellIconBagDynamicModule.SetCurrentModuleByKey(this, "cellIconBag", ELPrefabLoadType.ForceSync, (CellIconBag cellIconBag) =>
		{
			UnityEngine.Object.Destroy(cellIconBag.uiBinding.GetBindComponent<RectTransform>("img_icon").GetComponent<CanvasGroup>());
			cellIconBag.scriptObject.DoAction("setContentActive", !m_isEmpty, LuaCallMode.Self);
			RectTransform component = cellIconBag.gameObject.GetComponent<RectTransform>();
			float num = m_itemRoot.rect.x / component.rect.x;
			component.localScale = new Vector3(num, num, 1f);
			if (!m_isEmpty)
			{
				cellIconBag.SetGeneralContent(3, m_itemId, m_itemNum, OnClickCellQuickItemBar, null, m_noTip);
			}
			cellIconBag.uiBinding.GetBindComponent<LButton>("button").SetShouldBeManaged(shouldBeNavigated: false);
		});
	}

	public void PlayFx(string animName)
	{
		(m_cellIconBagDynamicModule.GetCurrentUIModule() as CellIconBag)?.PlayFx(animName);
	}

	public void RefreshCdView(double cdRemain)
	{
		if (cdRemain <= 0.0)
		{
			cdImg.gameObject.TrySetActive(isActive: false);
			return;
		}
		cdImg.gameObject.TrySetActive(isActive: true);
		cdImg.fillAmount = (float)cdRemain / AzurWorld.QuickItemMgr.useQuickItemCD;
	}

	public void OnClickCellQuickItemBar()
	{
		m_onClickCellQuickItemBarCallback?.Invoke(m_cellIndex);
	}

	private void InitGamepad()
	{
		m_gamepadBtn.onSelected.AddListener(OnSelected);
		m_gamepadBtn.onDeselected.AddListener(OnDeselected);
	}

	private void ClearGamepad()
	{
		m_gamepadBtn.onSelected.RemoveListener(OnSelected);
		m_gamepadBtn.onDeselected.RemoveListener(OnDeselected);
	}

	private void OnSelected()
	{
		if (GetParentPage() is PageQuickItemBag pageQuickItemBag)
		{
			pageQuickItemBag.OnSelectedBeltCell(this);
		}
	}

	private void OnDeselected()
	{
		if (GetParentPage() is PageQuickItemBag pageQuickItemBag)
		{
			pageQuickItemBag.OnDeselectedBeltCell(this);
		}
	}

	public int GetItemId()
	{
		return m_itemId;
	}
}
