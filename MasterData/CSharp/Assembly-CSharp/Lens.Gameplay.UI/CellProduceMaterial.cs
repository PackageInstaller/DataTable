using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class CellProduceMaterial : UIModule
{
	public class ProductMaterialCellData
	{
		public int ItemType;

		public int ItemId;

		public int SingleNum;

		public int NeedNum;

		public int HadNum;

		public int ParentId;

		public int FromBuildId;

		public uint Guid;

		public Action ChangeCallback;
	}

	protected const string EMPTY_ACTIVE = "emptyActive";

	protected const string IMG_ICON_FILTER = "img_iconFilter";

	protected const string ANCHOR_POS = "anchorPos";

	protected const string SCALE_ICON_ROOT = "scale_iconRoot";

	protected const string POS_MAT_NUM = "pos_matNum";

	protected const string POS_BTN_RESET = "pos_btn_reset";

	protected const string CELL_ACTIVE = "cellActive";

	protected GameObjectBinderWrapBool m_emptyActive;

	protected LImageBinderWrap<string> m_imgIconFilter;

	protected RectTransformBinderWrapVector2 m_anchorPos;

	protected RectTransformBinderWrapVector3 m_scaleIconRoot;

	protected RectTransformBinderWrapVector2 m_posMatNum;

	protected RectTransformBinderWrapVector2 m_posBtnReset;

	protected GameObjectBinderWrapBool m_cellActive;

	protected const string RECT_CELL_ICON_CIRCLE = "rect_cellIconCircle";

	protected RectTransform m_rectCellIconCircle;

	private static readonly Vector3 ScaleAccessory = Vector3.one;

	private static readonly Vector3 ScaleNormal = new Vector3(0.68f, 0.68f, 0.68f);

	private static readonly Vector2 PosMatNumNormal = new Vector2(39f, -35f);

	private static readonly Vector2 PosBtnResetNormal = new Vector2(120.29f, 106.28f);

	private static readonly Vector2 PosMatNumAccessory = new Vector2(53.6f, -49.3f);

	private static readonly Vector2 PosBtnResetAccessory = new Vector2(129.5f, 124.1f);

	private static readonly Vector2 AccessoryLocalPos = new Vector2(-246.9f, 224.1f);

	private static readonly Vector2[] ViewIndex2LocalPos = new Vector2[4]
	{
		new Vector2(-284.6f, 203f),
		new Vector2(-220.2f, 71.3f),
		new Vector2(-42.1f, 33.9f),
		new Vector2(105.9f, 49.7f)
	};

	private CellIconCircle m_iconCircle;

	private readonly List<LSelectable> m_materialSelectables = new List<LSelectable>();

	private ProductMaterialCellData m_data;

	private Action m_changeCallback;

	public int ItemId => m_data?.ItemId ?? 0;

	public int ItemType => m_data?.ItemType ?? 0;

	public int SingleNum => m_data?.SingleNum ?? 0;

	public int HadNum => m_data?.HadNum ?? 0;

	public int NeedNum => m_data?.NeedNum ?? 0;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectCellIconCircle = bind.GetComponent<RectTransform>("rect_cellIconCircle");
		m_emptyActive = new GameObjectBinderWrapBool("emptyActive", bind);
		m_imgIconFilter = new LImageBinderWrap<string>("img_iconFilter", bind);
		m_anchorPos = new RectTransformBinderWrapVector2("anchorPos", bind);
		m_scaleIconRoot = new RectTransformBinderWrapVector3("scale_iconRoot", bind);
		m_posMatNum = new RectTransformBinderWrapVector2("pos_matNum", bind);
		m_posBtnReset = new RectTransformBinderWrapVector2("pos_btn_reset", bind);
		m_cellActive = new GameObjectBinderWrapBool("cellActive", bind);
	}

	public override void Created()
	{
		m_iconCircle = AddModule<CellIconCircle, GameObject>(this, m_rectCellIconCircle.gameObject);
		LSelectable[] componentsInChildren = gameObject.GetComponentsInChildren<LSelectable>(includeInactive: true);
		foreach (LSelectable lSelectable in componentsInChildren)
		{
			if (lSelectable.ShouldBeManaged())
			{
				m_materialSelectables.Add(lSelectable);
			}
		}
		RefreshNavigation(hasItem: false);
		m_emptyActive.Value = true;
		m_cellActive.Value = false;
		m_scaleIconRoot.Value = ScaleNormal;
		m_posBtnReset.Value = PosBtnResetNormal;
	}

	private void OnClickIcon(LuaTable table)
	{
		if (m_changeCallback != null)
		{
			m_changeCallback();
		}
		else if (m_data != null && m_data.ItemId > 0)
		{
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			luaTable.Set("parentId", m_data.ParentId);
			luaTable.Set("parentPageGuid", m_data.Guid);
			luaTable.Set("fromBuildId", m_data.FromBuildId);
			LuaShitManager.L_ItemTplManager.DoAction("showInfoTip", m_data.ItemType, m_data.ItemId, m_data.Guid, luaTable);
			luaTable.Dispose();
		}
	}

	private void OnClickTransform(LuaTable table)
	{
		m_changeCallback?.Invoke();
	}

	public void SetData(ProductMaterialCellData data)
	{
		m_data = data;
		Refresh();
		RefreshChangeCallback((ItemId > 0) ? data.ChangeCallback : null);
	}

	private void Refresh()
	{
		bool flag = m_data != null && m_data.ItemId > 0;
		RefreshNavigation(flag);
		m_cellActive.Value = flag;
		m_emptyActive.Value = !flag;
		m_iconCircle.SetBtnTransActive(flag);
		if (flag)
		{
			TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(m_data.ItemId);
			m_imgIconFilter.Value = GetFilterIcon(data);
			CellIconCircle.CellIconCircleParams param = new CellIconCircle.CellIconCircleParams
			{
				itemType = m_data.ItemType,
				itemId = m_data.ItemId,
				itemNum = m_data.NeedNum,
				itemReduceNum = m_data.HadNum,
				callback = OnClickIcon
			};
			m_iconCircle.SetGeneralContent(m_data.ItemType, m_data.ItemId, param);
		}
	}

	private void RefreshNavigation(bool hasItem)
	{
		foreach (LSelectable materialSelectable in m_materialSelectables)
		{
			materialSelectable.SetShouldBeManaged(hasItem);
			if (!hasItem)
			{
				materialSelectable.SetNavigation(enabled: false);
			}
		}
	}

	public void RefreshChangeCallback(Action changeCallback)
	{
		m_changeCallback = changeCallback;
		m_iconCircle.setBtnTransCallback((changeCallback != null) ? new Action<LuaTable>(OnClickTransform) : null);
		m_iconCircle.SetNoTip(changeCallback != null);
	}

	public void RefreshCellAnchorPos(int viewIndex)
	{
		int num = viewIndex - 1;
		m_anchorPos.Value = ((num >= 0 && num < ViewIndex2LocalPos.Length) ? ViewIndex2LocalPos[num] : Vector2.zero);
		m_scaleIconRoot.Value = ScaleNormal;
		m_posBtnReset.Value = PosBtnResetNormal;
	}

	public void RefreshCellAnchorPosAccessory()
	{
		m_anchorPos.Value = AccessoryLocalPos;
		m_scaleIconRoot.Value = ScaleAccessory;
		m_posBtnReset.Value = PosBtnResetAccessory;
		m_posMatNum.Value = new Vector2(PosMatNumAccessory.x, PosMatNumAccessory.y);
	}

	public bool IsSatisfy()
	{
		if (m_data != null && m_data.ItemId > 0)
		{
			return m_data.HadNum >= m_data.NeedNum;
		}
		return true;
	}

	private static string GetFilterIcon(TDCommonItem tpl)
	{
		if (tpl != null && tpl.filterIcon != null && tpl.filterIcon.Length != 0)
		{
			return tpl.filterIcon[0] ?? "";
		}
		return "";
	}
}
