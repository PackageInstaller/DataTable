using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouPlateItemUIController : UIControllerBase
{
	public SBSectHuanShouCrystalInstance m_crystalInfo;

	public int m_index;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btn;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./NumGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_numGroup;

	[AutoBind("./NumGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selectImage;

	[AutoBind("./AddImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_addImage;

	public event Action<HuanShouPlateItemUIController, int> EventOnClick;

	public void ShowView(SBSectHuanShouCrystalInstance p1, int p2)
	{
		m_crystalInfo = p1;
		m_index = p2;
		SetAddActive(p1: true);
		if (p1 == null || p1._0024une() == 0)
		{
			m_stateCtrl.SetToUIStateExtra("None", p2: true);
			return;
		}
		m_stateCtrl.SetToUIStateExtra("OnlyIcon", p2: true);
		m_numGroup.SetActiveSafely(p2: true);
		m_numText.text = p1._0024Vne().ToString();
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1._0024une());
		m_iconImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
	}

	public void ShowView(SBSectHuanShouCrystalInfo p1)
	{
		if (p1 == null || p1.CrystalId == 0)
		{
			m_stateCtrl.SetToUIStateExtra("None", p2: true);
			return;
		}
		m_stateCtrl.SetToUIStateExtra("OnlyIcon", p2: true);
		m_numGroup.SetActiveSafely(p2: true);
		m_numText.text = ConfigDataSBSectHuanShouCrystalStrengthenInfo.GetLevelByExp(p1.TotalExp).ToString();
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1.CrystalId);
		m_iconImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
	}

	public void SetAddActive(bool p1)
	{
		m_addImage.SetActiveSafely(p1);
	}

	public void SetSelect(bool p1)
	{
		m_selectImage.SetActiveSafely(p1);
	}

	public void ShowChg()
	{
		m_stateCtrl.SetToUIStateExtra("Change");
	}

	public void ShowAni()
	{
		m_stateCtrl.SetToUIStateExtra("Show");
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnClick);
	}

	private void OnClick()
	{
		if (EventOnClick != null)
		{
			EventOnClick(this, m_index);
		}
	}
}
