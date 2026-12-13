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
		m_crystalPrefab.SetActiveSafely(_1: false);
	}

	public override void Clear()
	{
		base.Clear();
		EventOnSelectBagCrystal = null;
		EventOnShowCrystalGetWay = null;
		m_showCrystals = null;
	}

	public UIProcess GetUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshView(List<SBSectHuanShouCrystalInstance> _1, long _1, bool _1, HuanShouCrystalBagSorter _1, bool _1)
	{
		m_showCrystals = _1;
		selectCrystalInstanceId = _1;
		m_sortBtnStateCtrl.SetToUIStateExtra((_1 != null && _1.isAscending) ? "Up" : "Down");
		m_filterBtnStateCtrl.SetToUIStateExtra(_1 ? "Orange" : "Blue", true);
		RefreshListView(_1);
	}

	public void RefreshListView(bool _1)
	{
		m_bagScrollRect.totalCount = ((m_showCrystals != null) ? Mathf.Max(m_showCrystals.Count + 4, 18) : 18);
		m_bagScrollRect.RefillCells((!_1) ? m_bagScrollRect.StartItemIndex : 0, _1);
	}

	private void OnFilterBtnClick(UIControllerBase _1)
	{
	}

	private void OnSortBtnClick(UIControllerBase _1)
	{
	}

	private void OnBagItemCreate(string _1, GameObject _1)
	{
		HuanShouCrystalGrowBagItemUIController huanShouCrystalGrowBagItemUIController = GameObjectUtility.AddControllerToGameObject<HuanShouCrystalGrowBagItemUIController>(_1);
		huanShouCrystalGrowBagItemUIController.EventOnUpdate += OnBagItemUpdate;
		huanShouCrystalGrowBagItemUIController.EventOnClick += OnBagItemClick;
	}

	private void OnBagItemUpdate(HuanShouCrystalGrowBagItemUIController _1)
	{
		if (!(_1 == null))
		{
			int num = ((m_showCrystals != null) ? m_showCrystals.Count : 0);
			if (_1.ItemIndex == num)
			{
				_1.SetAdd();
			}
			else if (_1.ItemIndex > num || _1.ItemIndex < 0)
			{
				_1.SetEmpty();
			}
			else
			{
				_1.Refresh(m_showCrystals.get_Item(_1.ItemIndex), selectCrystalInstanceId, IsCrystalChoosed(m_showCrystals.get_Item(_1.ItemIndex)));
			}
		}
	}

	private void OnBagItemClick(HuanShouCrystalGrowBagItemUIController _1)
	{
		if (_1 == null)
		{
			return;
		}
		int num = ((m_showCrystals != null) ? m_showCrystals.Count : 0);
		if (_1.ItemIndex == num)
		{
			if (EventOnShowCrystalGetWay != null)
			{
				EventOnShowCrystalGetWay();
			}
		}
		else if (_1.ItemIndex >= 0 && _1.ItemIndex < num)
		{
			SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = m_showCrystals.get_Item(_1.ItemIndex);
			selectCrystalInstanceId = sBSectHuanShouCrystalInstance?._0024gme() ?? 0;
			if (EventOnSelectBagCrystal != null)
			{
				EventOnSelectBagCrystal(sBSectHuanShouCrystalInstance);
			}
		}
	}

	private bool IsCrystalChoosed(SBSectHuanShouCrystalInstance _1)
	{
		if (_1 != null && chooseDecomposeCrystals != null)
		{
			return chooseDecomposeCrystals.Contains(_1);
		}
		return false;
	}
}
