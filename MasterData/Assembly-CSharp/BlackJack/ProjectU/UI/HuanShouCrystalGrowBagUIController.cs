using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouCrystalGrowBagUIController : UIControllerBase
{
	public long selectCrystalInstanceId;

	public List<SBSectHuanShouCrystalInstance> chooseDecomposeCrystals;

	private List<SBSectHuanShouCrystalInstance> m_showCrystals;

	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./SortButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_filterBtn;

	[AutoBind("./SortButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_filterBtnStateCtrl;

	[AutoBind("./SortButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_filterBtnTxt;

	[AutoBind("./OrdertButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_sortBtn;

	[AutoBind("./OrdertButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_sortBtnStateCtrl;

	[AutoBind("./ScrollView1", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_bagScrollRect;

	[AutoBind("./ScrollView1", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_objPool;

	[AutoBind("./ScrollView1/Viewport/Content/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_crystalPrefab;

	public event Action<SBSectHuanShouCrystalInstance> EventOnSelectBagCrystal;

	public event Action EventOnShowCrystalGetWay;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_objPool.EventOnPoolObjectCreated += OnBagItemCreate;
		m_objPool.CreatePools();
		m_crystalPrefab.SetActiveSafely(p2: false);
	}

	public override void Clear()
	{
		base.Clear();
		EventOnSelectBagCrystal = null;
		EventOnShowCrystalGetWay = null;
		m_showCrystals = null;
	}

	public UIProcess GetUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshView(List<SBSectHuanShouCrystalInstance> p1, long p2, bool p3, HuanShouCrystalBagSorter p4, bool p5)
	{
		m_showCrystals = p1;
		selectCrystalInstanceId = p2;
		m_sortBtnStateCtrl.SetToUIStateExtra((p4 != null && p4.isAscending) ? "Up" : "Down");
		m_filterBtnStateCtrl.SetToUIStateExtra(p5 ? "Orange" : "Blue", p2: true);
		RefreshListView(p3);
	}

	public void RefreshListView(bool p1)
	{
		m_bagScrollRect.totalCount = ((m_showCrystals != null) ? Mathf.Max(m_showCrystals.Count + 4, 18) : 18);
		m_bagScrollRect.RefillCells((!p1) ? m_bagScrollRect.StartItemIndex : 0, p1);
	}

	private void OnFilterBtnClick(UIControllerBase p1)
	{
	}

	private void OnSortBtnClick(UIControllerBase p1)
	{
	}

	private void OnBagItemCreate(string p1, GameObject p2)
	{
		HuanShouCrystalGrowBagItemUIController huanShouCrystalGrowBagItemUIController = GameObjectUtility.AddControllerToGameObject<HuanShouCrystalGrowBagItemUIController>(p2);
		huanShouCrystalGrowBagItemUIController.EventOnUpdate += OnBagItemUpdate;
		huanShouCrystalGrowBagItemUIController.EventOnClick += OnBagItemClick;
	}

	private void OnBagItemUpdate(HuanShouCrystalGrowBagItemUIController p1)
	{
		if (!(p1 == null))
		{
			int num = ((m_showCrystals != null) ? m_showCrystals.Count : 0);
			if (p1.ItemIndex == num)
			{
				p1.SetAdd();
			}
			else if (p1.ItemIndex > num || p1.ItemIndex < 0)
			{
				p1.SetEmpty();
			}
			else
			{
				p1.Refresh(m_showCrystals.get_Item(p1.ItemIndex), selectCrystalInstanceId, IsCrystalChoosed(m_showCrystals.get_Item(p1.ItemIndex)));
			}
		}
	}

	private void OnBagItemClick(HuanShouCrystalGrowBagItemUIController p1)
	{
		if (p1 == null)
		{
			return;
		}
		int num = ((m_showCrystals != null) ? m_showCrystals.Count : 0);
		if (p1.ItemIndex == num)
		{
			if (EventOnShowCrystalGetWay != null)
			{
				EventOnShowCrystalGetWay();
			}
		}
		else if (p1.ItemIndex >= 0 && p1.ItemIndex < num)
		{
			SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = m_showCrystals.get_Item(p1.ItemIndex);
			selectCrystalInstanceId = sBSectHuanShouCrystalInstance?._0024vne() ?? 0;
			if (EventOnSelectBagCrystal != null)
			{
				EventOnSelectBagCrystal(sBSectHuanShouCrystalInstance);
			}
		}
	}

	private bool IsCrystalChoosed(SBSectHuanShouCrystalInstance p1)
	{
		if (p1 != null && chooseDecomposeCrystals != null)
		{
			return chooseDecomposeCrystals.Contains(p1);
		}
		return false;
	}
}
