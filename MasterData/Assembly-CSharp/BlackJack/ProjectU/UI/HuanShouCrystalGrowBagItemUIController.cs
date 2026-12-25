using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouCrystalGrowBagItemUIController : UIControllerBase
{
	private int m_itemIndex;

	private SBSectHuanShouCrystalInstance m_crystal;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemBtn;

	[AutoBind("./ActivateBG/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImg;

	[AutoBind("./ActivateBG/AmountGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelTxt;

	[AutoBind("./ActivateBG/OrderGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stageNumStateCtrl;

	[AutoBind("./ActivateBG/ResetGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_resetTagRoot;

	[AutoBind("./ActivateBG/NewImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_newTagObj;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectObj;

	public SBSectHuanShouCrystalInstance crystal => m_crystal;

	public int ItemIndex => m_itemIndex;

	public event Action<HuanShouCrystalGrowBagItemUIController> EventOnUpdate;

	public event Action<HuanShouCrystalGrowBagItemUIController> EventOnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_itemBtn", OnItemBtnClick);
		SetButtonClickListener("m_buffBtn", OnItemBtnClick);
		PoolObject component = GetComponent<PoolObject>();
		if (component != null)
		{
			component.EventOnScrollCellIndex += ScrollCellIndex;
		}
	}

	public override void Clear()
	{
		base.Clear();
		m_crystal = null;
		EventOnUpdate = null;
		EventOnClick = null;
	}

	public void SetSelect(bool p1)
	{
		m_selectObj.SetActiveSafely(p1);
	}

	public void Refresh(SBSectHuanShouCrystalInstance p1, long p2, bool p3)
	{
		m_crystal = p1;
		m_rootStateCtrl.SetToUIStateExtra(p3 ? "Select" : "Activate", p2: true);
		RefreshIcon();
		RefreshLevel();
		RefreshStage();
		RefreshResetTag();
		RefreshNewTag();
		SetSelect(p1 != null && p1._0024vne() == p2);
	}

	public void SetEmpty()
	{
		m_crystal = null;
		m_rootStateCtrl.SetToUIStateExtra("Empty", p2: true);
		SetSelect(p1: false);
	}

	public void SetAdd()
	{
		m_crystal = null;
		m_rootStateCtrl.SetToUIStateExtra("Inactivate", p2: true);
		SetSelect(p1: false);
	}

	private void RefreshIcon()
	{
		string p = string.Empty;
		if (m_crystal != null)
		{
			ConfigDataSBSectHuanShouCrystalInfo configDataSBSectHuanShouCrystalInfo = m_crystal._0024Une();
			if (configDataSBSectHuanShouCrystalInfo != null)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataSBSectHuanShouCrystalInfo.ID);
				if (configDataItemInfo != null)
				{
					p = configDataItemInfo.ItemIcon;
				}
			}
		}
		m_iconImg.SetSpriteSafely(p);
	}

	private void RefreshLevel()
	{
		int num = ((m_crystal != null) ? m_crystal._0024Vne() : 0);
		m_levelTxt.text = num.ToString();
	}

	private void RefreshStage()
	{
		int num = ((m_crystal == null) ? 1 : (m_crystal._0024wne() + 1));
		m_stageNumStateCtrl.SetToUIStateExtra(num.ToString());
	}

	private void RefreshResetTag()
	{
		m_resetTagRoot.SetActiveSafely(m_crystal != null && m_crystal._0024yne());
	}

	private void RefreshNewTag()
	{
		m_newTagObj.SetActiveSafely(p2: false);
	}

	private void OnItemBtnClick(UIControllerBase p1)
	{
		if (EventOnClick != null)
		{
			EventOnClick(this);
		}
	}

	private void ScrollCellIndex(int p1)
	{
		m_itemIndex = p1;
		if (EventOnUpdate != null)
		{
			EventOnUpdate(this);
		}
	}
}
