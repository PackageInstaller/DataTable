using System;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellIconHomeBelt : UIModule
{
	public class ItemData
	{
		public int BuildId = -1;

		public int ItemId = -1;

		public int Num = -1;
	}

	private int m_viewIndex = -1;

	public Action OnClickCell;

	public Action OnEnterCell;

	public Action OnExitCell;

	public Action OnPressCell;

	private ItemData m_item;

	private int m_id = -1;

	private bool m_isEmpty = true;

	private CanvasGroup m_canvasGroup;

	private bool m_isSelected;

	private RectTransform m_noneTrans;

	private RectTransform m_contentTrans;

	private RectTransform m_selectTrans;

	private LImage m_iconImg;

	private LImage m_iconFilterImg;

	private LTextMeshProUGUI m_numText;

	private LImage m_colorImg;

	private RectTransform m_active0Trans;

	private LAnimation m_cellAnim;

	private RectTransform m_lockTrans;

	private LList m_starList;

	private LButton m_btn;

	private RectTransform m_button;

	private RectTransform m_shortKeyNode;

	public int ViewIndex => m_viewIndex;

	public ItemData Item => m_item;

	public bool IsSelectActive => m_selectTrans.gameObject.activeSelf;

	public override void Created()
	{
		InitBindComponents();
		m_canvasGroup = gameObject.GetComponent<CanvasGroup>();
		if (m_canvasGroup == null)
		{
			m_canvasGroup = gameObject.AddComponent<CanvasGroup>();
		}
	}

	public override void OnOpen()
	{
		RefreshByItem(m_item);
	}

	public override void OnClose()
	{
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
	}

	public void RefreshByItem(ItemData itemData)
	{
		if (bind == null)
		{
			return;
		}
		if (itemData == null)
		{
			itemData = new ItemData();
		}
		m_item = itemData;
		m_id = -1;
		m_iconFilterImg.LoadSprite("");
		m_colorImg.LoadSprite("");
		string conditionString = "";
		if (m_item.ItemId != -1)
		{
			m_id = m_item.ItemId;
			TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(m_id);
			if (data.filterIcon != null && data.filterIcon.Length != 0)
			{
				m_iconFilterImg.LoadSprite(data.filterIcon[0]);
			}
			else
			{
				m_iconFilterImg.LoadSprite("");
			}
			m_starList.totalCount = data.itemGrade;
			m_starList.ReloadData();
			TDHomeSeeds data2 = TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetData(data.subId);
			if (data2.cropUnlockCondition != null)
			{
				conditionString = data2.cropUnlockCondition;
			}
			if (data.icon == null || data.icon.Length == 0)
			{
				m_iconImg.LoadSprite("");
				MJLog.LogError("itemId:{0} 对应common_item表没有icon", m_item.ItemId);
			}
			else
			{
				m_iconImg.LoadSprite((data.icon.Length == 0) ? "" : data.icon[0]);
			}
			m_colorImg.LoadSprite($"UI/Atlas/HomeCrop/tex_homeplant_bg_rarity_{data.rarity}");
		}
		else if (m_item.BuildId != -1)
		{
			m_id = m_item.BuildId;
			m_iconImg.LoadSprite(TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(m_id).GetBuildIcon());
			m_starList.totalCount = 0;
			m_starList.ReloadData();
		}
		if (m_id != -1)
		{
			m_isEmpty = false;
			m_contentTrans.ActiveTrans(isActive: true);
			m_noneTrans.ActiveTrans(isActive: false);
			m_numText.text = m_item.Num.ToString();
			m_active0Trans.ActiveTrans(m_item.Num == 0);
			m_lockTrans.ActiveTrans(!WorldAdapter.CheckConditionIsComplete(conditionString, isGroup: true));
		}
		else
		{
			m_isEmpty = true;
			m_contentTrans.ActiveTrans(isActive: false);
			m_noneTrans.ActiveTrans(isActive: true);
		}
		RefreshSelect();
	}

	public bool IsEmpty()
	{
		return m_isEmpty;
	}

	public int GetId()
	{
		return m_id;
	}

	public void SetAlpha(float value)
	{
		if (m_canvasGroup != null)
		{
			m_canvasGroup.alpha = value;
		}
	}

	public GameObject GetRaycastGo()
	{
		if (bind == null)
		{
			return null;
		}
		return m_button.gameObject;
	}

	public void SetSelect(bool isSelected)
	{
		m_isSelected = isSelected;
		RefreshSelect();
	}

	public void RefreshSelect()
	{
		Transform transform = ((InputManager.IsEnableGamePad && m_isEmpty) ? m_contentTrans.parent : m_contentTrans);
		if (m_selectTrans.parent != transform)
		{
			m_selectTrans.SetParent(transform, worldPositionStays: false);
		}
		m_selectTrans.ActiveTrans(m_isSelected && (InputManager.IsEnableGamePad || !m_active0Trans.gameObject.activeSelf));
	}

	public void InvokeDragAni()
	{
		m_cellAnim.playAnimation = "anim_homebelt_icon_click";
		m_cellAnim.playAnimation = "";
	}

	public void InvokeContentAni()
	{
		m_cellAnim.playAnimation = "anim_homebelt_icon_unclick";
		m_cellAnim.playAnimation = "";
	}

	public void InvokeResetAni()
	{
		m_cellAnim.playAnimation = "anim_homebelt_icon_reset";
		m_cellAnim.playAnimation = "";
	}

	public void OnAdded(CellIconHomeBeltReloadData cellIconHomeBeltReloadData)
	{
		if (m_viewIndex != cellIconHomeBeltReloadData.ViewIndex)
		{
			RebuildSHortKeyFlag(cellIconHomeBeltReloadData.ViewIndex);
		}
		m_viewIndex = cellIconHomeBeltReloadData.ViewIndex;
		OnClickCell = cellIconHomeBeltReloadData.OnClickCell;
		OnEnterCell = cellIconHomeBeltReloadData.OnEnterCell;
		OnExitCell = cellIconHomeBeltReloadData.OnExitCell;
		OnPressCell = cellIconHomeBeltReloadData.OnPressCell;
	}

	private void RebuildSHortKeyFlag(int viewIndex)
	{
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
		LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, $"MainNumber{viewIndex}", 5, m_shortKeyNode, LuaCallMode.Self);
	}

	private void InitBindComponents()
	{
		m_noneTrans = bind.GetComponent<RectTransform>("noneTrans");
		m_contentTrans = bind.GetComponent<RectTransform>("contentTrans");
		m_selectTrans = bind.GetComponent<RectTransform>("selectTrans");
		m_iconImg = bind.GetComponent<LImage>("iconImg");
		m_iconFilterImg = bind.GetComponent<LImage>("iconFilterImg");
		m_numText = bind.GetComponent<LTextMeshProUGUI>("numText");
		m_colorImg = bind.GetComponent<LImage>("colorImg");
		m_active0Trans = bind.GetComponent<RectTransform>("active0Trans");
		m_cellAnim = bind.GetComponent<LAnimation>("cellAnim");
		m_lockTrans = bind.GetComponent<RectTransform>("lockTrans");
		m_starList = bind.GetComponent<LList>("starList");
		m_btn = bind.GetComponent<LButton>("btn");
		m_button = bind.GetComponent<RectTransform>("button");
		m_shortKeyNode = bind.GetComponent<RectTransform>("shortKeyNode");
		m_noneTrans.ActiveTrans(isActive: false);
		m_contentTrans.ActiveTrans(isActive: false);
		m_selectTrans.ActiveTrans(isActive: false);
		m_iconImg.LoadSprite("");
		m_iconFilterImg.LoadSprite("");
		m_numText.SetText("");
		m_colorImg.LoadSprite("");
		m_active0Trans.ActiveTrans(isActive: false);
		m_cellAnim.Stop();
		m_lockTrans.ActiveTrans(isActive: false);
		m_btn.onClick.AddListener(() =>
		{
			if (OnClickCell != null)
			{
				OnClickCell();
			}
		});
		m_btn.onPointerEnter.AddListener(() =>
		{
			if (OnEnterCell != null)
			{
				OnEnterCell();
			}
		});
		m_btn.onPointerExit.AddListener(() =>
		{
			if (OnExitCell != null)
			{
				OnExitCell();
			}
		});
		m_btn.onLongPress.AddListener(() =>
		{
			if (OnPressCell != null)
			{
				OnPressCell();
			}
		});
	}
}
