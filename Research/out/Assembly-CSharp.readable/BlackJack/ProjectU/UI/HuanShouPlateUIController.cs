using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouPlateUIController : UIControllerBase
{
	public Action<SBSectHuanShouCrystalPlanInfo, int> EventOnClick;

	private SBSectHuanShouCrystalPlanInfo m_plateInfo;

	private ConfigDataSBSectHuanShouCrystalPlateInfo m_plateConf;

	private List<HuanShouPlateItemUIController> m_itemLst = new List<HuanShouPlateItemUIController>();

	public const int m_slotMaxCount = 4;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootCtrl;

	[AutoBind("./Root/CenterSlot", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_centerSlot;

	[AutoBind("./Root/CenterSlot", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_centerSlotCtrl;

	[AutoBind("./Root/CenterSlot/NumGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText;

	[AutoBind("./Root/CenterSlot/SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selectImage;

	[AutoBind("./Root/CenterSlot/NumGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_numGroup;

	[AutoBind("./Root/CenterSlot/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./Root/CenterSlot/AddImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_centerAddImage;

	public static HuanShouPlateUIController CreateItemIcon(Transform p1, ConfigDataSBSectHuanShouCrystalPlateInfo p2)
	{
		string p3 = HuanShouUtils.HuanShouBigItemPreab;
		if (p2 != null && !string.IsNullOrEmpty(p2.BigPrefab))
		{
			p3 = p2.BigPrefab;
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(p3), p1, p3: false);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		return GameObjectUtility.AddControllerToGameObject<HuanShouPlateUIController>(gameObject);
	}

	public void ShowView(SBSectHuanShouCrystalPlanInfo p1, bool p2 = true)
	{
		m_plateInfo = p1;
		m_stateCtrl.SetToUIStateExtra(p2 ? "Big" : "Small");
		if (m_plateInfo == null)
		{
			Debug.LogError("in HuanShouPlateUIController, get conf error !!!");
		}
		else
		{
			ShowInternal();
		}
	}

	public void ShowView(int p1, bool p2 = true)
	{
		m_plateConf = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalPlateInfo(p1);
		m_stateCtrl.SetToUIStateExtra(p2 ? "Big" : "Small");
		if (m_plateConf == null)
		{
			Debug.LogError("in HuanShouPlateUIController, get conf error !!!");
			return;
		}
		m_centerSlotCtrl.SetToUIStateExtra("None");
		m_numGroup.SetActiveSafely(p2: false);
		for (int i = 0; i < m_itemLst.Count; i++)
		{
			m_itemLst.get_Item(i).ShowView(null, i + 1);
		}
	}

	public void ShowView(SBSectHuanShouSnapshotInfo p1, bool p2 = true)
	{
		m_stateCtrl.SetToUIStateExtra(p2 ? "Big" : "Small");
		if (p1 == null)
		{
			Debug.LogError("in HuanShouPlateUIController, get conf error !!!");
			return;
		}
		SBSectHuanShouCrystalInfo p3 = ((p1.CrystalSlotSnapshots.Count > 0) ? p1.CrystalSlotSnapshots.get_Item(0) : null);
		ShowCenter(p3);
		for (int i = 0; i < m_itemLst.Count; i++)
		{
			HuanShouPlateItemUIController huanShouPlateItemUIController = m_itemLst.get_Item(i);
			if (i < p1.CrystalSlotSnapshots.Count - 1)
			{
				huanShouPlateItemUIController.SetActiveSafely(p2: true);
				SBSectHuanShouCrystalInfo p4 = ((p1.CrystalSlotSnapshots.Count > i) ? p1.CrystalSlotSnapshots.get_Item(i + 1) : null);
				huanShouPlateItemUIController.ShowView(p4);
			}
			else
			{
				huanShouPlateItemUIController.ShowView(null);
			}
		}
	}

	public void SetIndexSel(int p1)
	{
		int num = p1 - 1;
		for (int i = 0; i < m_itemLst.Count; i++)
		{
			m_itemLst.get_Item(i).SetSelect(num == i);
		}
		m_selectImage.SetActiveSafely(p1 == 0);
	}

	public void SetIndexChangeState(int p1)
	{
		int num = p1 - 1;
		for (int i = 0; i < m_itemLst.Count; i++)
		{
			HuanShouPlateItemUIController huanShouPlateItemUIController = m_itemLst.get_Item(i);
			if (num == i)
			{
				huanShouPlateItemUIController.ShowChg();
			}
		}
		if (p1 == 0)
		{
			m_centerSlotCtrl.SetToUIStateExtra("Change");
		}
	}

	public void SetIndexAni(int p1)
	{
		int num = p1 - 1;
		for (int i = 0; i < m_itemLst.Count; i++)
		{
			HuanShouPlateItemUIController huanShouPlateItemUIController = m_itemLst.get_Item(i);
			if (num == i)
			{
				huanShouPlateItemUIController.ShowAni();
			}
		}
		if (p1 == 0)
		{
			m_centerSlotCtrl.SetToUIStateExtra("Show");
		}
	}

	public void SetAllAddVisible(bool p1)
	{
		m_centerAddImage.SetActiveSafely(p1);
		foreach (HuanShouPlateItemUIController item in m_itemLst)
		{
			item.SetAddActive(p1);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		for (int i = 1; i <= 4; i++)
		{
			GameObject gameObject = UIUtility.FindChildGameObject(m_rootCtrl.gameObject, "Slot" + i, p3: false);
			if (!(gameObject == null))
			{
				HuanShouPlateItemUIController huanShouPlateItemUIController = GameObjectUtility.AddControllerToGameObject<HuanShouPlateItemUIController>(gameObject);
				huanShouPlateItemUIController.EventOnClick += CtrlOnEventOnClick;
				m_itemLst.Add(huanShouPlateItemUIController);
			}
		}
		m_centerSlot.onClick.AddListener(() =>
		{
			ClickIndexSlot(0);
		});
	}

	private void CtrlOnEventOnClick(HuanShouPlateItemUIController p1, int p2)
	{
		ClickIndexSlot(p1.m_index);
	}

	private void ShowCenter(SBSectHuanShouCrystalInstance p1)
	{
		ShowCenterAdd(p1: true);
		if (p1 == null)
		{
			m_centerSlotCtrl.SetToUIStateExtra("None");
			m_numGroup.SetActiveSafely(p2: false);
			return;
		}
		m_centerSlotCtrl.SetToUIStateExtra("OnlyIcon", p2: true);
		m_numGroup.SetActiveSafely(p2: true);
		m_numText.text = p1._0024Vne().ToString();
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1._0024une());
		m_iconImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
	}

	private void ShowCenter(SBSectHuanShouCrystalInfo p1)
	{
		if (p1 == null)
		{
			m_centerSlotCtrl.SetToUIStateExtra("None");
			m_numGroup.SetActiveSafely(p2: false);
			return;
		}
		m_centerSlotCtrl.SetToUIStateExtra("OnlyIcon", p2: true);
		m_numGroup.SetActiveSafely(p2: true);
		m_numText.text = ConfigDataSBSectHuanShouCrystalStrengthenInfo.GetLevelByExp(p1.TotalExp).ToString();
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1.CrystalId);
		m_iconImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
	}

	private void ShowCenterAdd(bool p1)
	{
		m_centerAddImage.SetActiveSafely(p1);
	}

	private void ShowInternal()
	{
		m_plateConf = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalPlateInfo(m_plateInfo.PlateId);
		long p = ((m_plateInfo.SlotCrystalIdList.Count > 0) ? m_plateInfo.SlotCrystalIdList.get_Item(0) : 0);
		SBSectHuanShouCrystalInstance p2 = GameStaticVar.gamePlayer._0024yee(p);
		ShowCenter(p2);
		for (int i = 0; i < m_itemLst.Count; i++)
		{
			HuanShouPlateItemUIController huanShouPlateItemUIController = m_itemLst.get_Item(i);
			if (i < m_plateInfo.SlotCrystalIdList.Count - 1)
			{
				huanShouPlateItemUIController.SetActiveSafely(p2: true);
				long p3 = m_plateInfo.SlotCrystalIdList.get_Item(i + 1);
				SBSectHuanShouCrystalInstance p4 = GameStaticVar.gamePlayer._0024yee(p3);
				huanShouPlateItemUIController.ShowView(p4, i + 1);
			}
			else
			{
				huanShouPlateItemUIController.ShowView(null, i + 1);
			}
		}
	}

	private void ClickIndexSlot(int p1)
	{
		if (EventOnClick != null)
		{
			EventOnClick(m_plateInfo, p1);
		}
	}
}
