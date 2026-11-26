using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework.UI;

namespace Lens.Gameplay.UI;

public class ModuleShopAnimTestPanel : UIModule
{
	private const string ON_CLICK_Test = "onClick_test";

	private const string L_GRID_VIEW_GOODS = "goodsList";

	private LButton m_onclickTest;

	private LGridView m_gridViewGoods;

	private TableComponent<TestAnimatorCell> m_tableComponent;

	private ModuleShopModel m_shopModel;

	private readonly List<string> m_animStateNames = new List<string>();

	private bool isOpenTest;

	public override void BindComponent()
	{
		base.BindComponent();
		m_onclickTest = bind.GetComponent<LButton>("onClick_test");
		m_gridViewGoods = bind.GetComponent<LGridView>("goodsList");
		m_tableComponent = AddComponent<TableComponent<TestAnimatorCell>>();
		if (m_gridViewGoods != null)
		{
			LGridView gridViewGoods = m_gridViewGoods;
			gridViewGoods.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(gridViewGoods.cellOnUseDelegate, new CellOnUseDelegate(OnAddGoodsCell));
		}
	}

	public override void UnBindComponent()
	{
		if (m_shopModel != null)
		{
			ModuleShopModel shopModel = m_shopModel;
			shopModel.OnModelLoaded = (Action)Delegate.Remove(shopModel.OnModelLoaded, new Action(OnModelLoadedRefresh));
		}
		if (m_gridViewGoods != null)
		{
			LGridView gridViewGoods = m_gridViewGoods;
			gridViewGoods.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(gridViewGoods.cellOnUseDelegate, new CellOnUseDelegate(OnAddGoodsCell));
		}
		base.UnBindComponent();
	}

	public override void Created()
	{
		m_onclickTest.onClick.AddListener(OnClickTest);
		m_gridViewGoods.gameObject.SetActive(value: false);
	}

	public void OnClickTest()
	{
		isOpenTest = !isOpenTest;
		m_gridViewGoods.gameObject.SetActive(isOpenTest);
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshAnimList();
	}

	public void SetShopModel(ModuleShopModel shopModel)
	{
		if (m_shopModel != null)
		{
			ModuleShopModel shopModel2 = m_shopModel;
			shopModel2.OnModelLoaded = (Action)Delegate.Remove(shopModel2.OnModelLoaded, new Action(OnModelLoadedRefresh));
		}
		m_shopModel = shopModel;
		if (m_shopModel != null)
		{
			ModuleShopModel shopModel3 = m_shopModel;
			shopModel3.OnModelLoaded = (Action)Delegate.Combine(shopModel3.OnModelLoaded, new Action(OnModelLoadedRefresh));
			if (m_shopModel.GetAllAnimStateNames().Count > 0)
			{
				RefreshAnimList();
			}
		}
	}

	private void OnModelLoadedRefresh()
	{
		RefreshAnimList();
	}

	public override void OnClose()
	{
		base.OnClose();
		if (m_shopModel != null)
		{
			ModuleShopModel shopModel = m_shopModel;
			shopModel.OnModelLoaded = (Action)Delegate.Remove(shopModel.OnModelLoaded, new Action(OnModelLoadedRefresh));
		}
	}

	private void RefreshAnimList()
	{
		if (m_shopModel != null && !(m_gridViewGoods == null))
		{
			m_animStateNames.Clear();
			m_animStateNames.AddRange(m_shopModel.GetAllAnimStateNames());
			if (m_animStateNames.Count != 0)
			{
				m_gridViewGoods.totalCount = m_animStateNames.Count;
				m_gridViewGoods.ReloadData();
			}
		}
	}

	private void OnAddGoodsCell(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		TestAnimatorCell testAnimatorCell = m_tableComponent.Spawn(cell.gameObject, id);
		if (id < m_animStateNames.Count)
		{
			string animName = m_animStateNames.get_Item(id);
			testAnimatorCell.SetData(animName, (string anim) =>
			{
				m_shopModel?.PlayAnim(anim);
			});
		}
		m_gridViewGoods.SetTableComponent(bAdd: true, id, testAnimatorCell);
	}
}
