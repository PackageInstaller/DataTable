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

	public void SetSelect(bool _1)
	{
		m_selectObj.SetActiveSafely(_1);
	}

	public void Refresh(SBSectHuanShouCrystalInstance _1, long _1, bool _1)
	{
		m_crystal = _1;
		m_rootStateCtrl.SetToUIStateExtra(_1 ? "Select" : "Activate", true);
		RefreshIcon();
		RefreshLevel();
		RefreshStage();
		RefreshResetTag();
		RefreshNewTag();
		SetSelect(_1 != null && _1._0024uFe() == _1);
	}

	public void SetEmpty()
	{
		m_crystal = null;
		m_rootStateCtrl.SetToUIStateExtra("Empty", true);
		SetSelect(_1: false);
	}

	public void SetAdd()
	{
		m_crystal = null;
		m_rootStateCtrl.SetToUIStateExtra("Inactivate", true);
		SetSelect(_1: false);
	}

	private void RefreshIcon()
	{
		string text = string.Empty;
		if (m_crystal != null)
		{
			ConfigDataSBSectHuanShouCrystalInfo configDataSBSectHuanShouCrystalInfo = m_crystal._0024TFe();
			if (configDataSBSectHuanShouCrystalInfo != null)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataSBSectHuanShouCrystalInfo.ID);
				if (configDataItemInfo != null)
				{
					text = configDataItemInfo.ItemIcon;
				}
			}
		}
		m_iconImg.SetSpriteSafely(text);
	}

	private void RefreshLevel()
	{
		int num = ((m_crystal != null) ? m_crystal._0024UFe() : 0);
		m_levelTxt.text = num.ToString();
	}

	private void RefreshStage()
	{
		int num = ((m_crystal == null) ? 1 : (m_crystal._0024vFe() + 1));
		m_stageNumStateCtrl.SetToUIStateExtra(num.ToString());
	}

	private void RefreshResetTag()
	{
		m_resetTagRoot.SetActiveSafely(m_crystal != null && m_crystal._0024xFe());
	}

	private void RefreshNewTag()
	{
		m_newTagObj.SetActiveSafely(_1: false);
	}

	private void OnItemBtnClick(UIControllerBase _1)
	{
		if (EventOnClick != null)
		{
			EventOnClick(this);
		}
	}

	private void ScrollCellIndex(int _1)
	{
		m_itemIndex = _1;
		if (EventOnUpdate != null)
		{
			EventOnUpdate(this);
		}
	}
}
