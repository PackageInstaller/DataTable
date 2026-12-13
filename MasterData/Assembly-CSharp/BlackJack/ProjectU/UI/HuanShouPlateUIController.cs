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

	public static HuanShouPlateUIController CreateItemIcon(Transform _1, ConfigDataSBSectHuanShouCrystalPlateInfo _1)
	{
		string text = HuanShouUtils.HuanShouBigItemPreab;
		if (_1 != null && !string.IsNullOrEmpty(_1.BigPrefab))
		{
			text = _1.BigPrefab;
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(text), _1, _1: false);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		return GameObjectUtility.AddControllerToGameObject<HuanShouPlateUIController>(gameObject);
	}

	public void ShowView(SBSectHuanShouCrystalPlanInfo _1, bool _1 = true)
	{
		m_plateInfo = _1;
		m_stateCtrl.SetToUIStateExtra(_1 ? "Big" : "Small");
		if (m_plateInfo == null)
		{
			Debug.LogError("in HuanShouPlateUIController, get conf error !!!");
		}
		else
		{
			ShowInternal();
		}
	}

	public void ShowView(int _1, bool _1 = true)
	{
		m_plateConf = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalPlateInfo(_1);
		m_stateCtrl.SetToUIStateExtra(_1 ? "Big" : "Small");
		if (m_plateConf == null)
		{
			Debug.LogError("in HuanShouPlateUIController, get conf error !!!");
			return;
		}
		m_centerSlotCtrl.SetToUIStateExtra("None");
		m_numGroup.SetActiveSafely(_1: false);
		for (int i = 0; i < m_itemLst.Count; i++)
		{
			m_itemLst.get_Item(i).ShowView(null, i + 1);
		}
	}

	public void ShowView(SBSectHuanShouSnapshotInfo _1, bool _1 = true)
	{
		m_stateCtrl.SetToUIStateExtra(_1 ? "Big" : "Small");
		if (_1 == null)
		{
			Debug.LogError("in HuanShouPlateUIController, get conf error !!!");
			return;
		}
		SBSectHuanShouCrystalInfo sBSectHuanShouCrystalInfo = ((_1.CrystalSlotSnapshots.Count > 0) ? _1.CrystalSlotSnapshots.get_Item(0) : null);
		ShowCenter(sBSectHuanShouCrystalInfo);
		for (int i = 0; i < m_itemLst.Count; i++)
		{
			HuanShouPlateItemUIController huanShouPlateItemUIController = m_itemLst.get_Item(i);
			if (i < _1.CrystalSlotSnapshots.Count - 1)
			{
				huanShouPlateItemUIController.SetActiveSafely(_1: true);
				SBSectHuanShouCrystalInfo sBSectHuanShouCrystalInfo2 = ((_1.CrystalSlotSnapshots.Count > i) ? _1.CrystalSlotSnapshots.get_Item(i + 1) : null);
				huanShouPlateItemUIController.ShowView(sBSectHuanShouCrystalInfo2);
			}
			else
			{
				huanShouPlateItemUIController.ShowView(null);
			}
		}
	}

	public void SetIndexSel(int _1)
	{
		int num = _1 - 1;
		for (int i = 0; i < m_itemLst.Count; i++)
		{
			m_itemLst.get_Item(i).SetSelect(num == i);
		}
		m_selectImage.SetActiveSafely(_1 == 0);
	}

	public void SetIndexChangeState(int _1)
	{
		int num = _1 - 1;
		for (int i = 0; i < m_itemLst.Count; i++)
		{
			HuanShouPlateItemUIController huanShouPlateItemUIController = m_itemLst.get_Item(i);
			if (num == i)
			{
				huanShouPlateItemUIController.ShowChg();
			}
		}
		if (_1 == 0)
		{
			m_centerSlotCtrl.SetToUIStateExtra("Change");
		}
	}

	public void SetIndexAni(int _1)
	{
		int num = _1 - 1;
		for (int i = 0; i < m_itemLst.Count; i++)
		{
			HuanShouPlateItemUIController huanShouPlateItemUIController = m_itemLst.get_Item(i);
			if (num == i)
			{
				huanShouPlateItemUIController.ShowAni();
			}
		}
		if (_1 == 0)
		{
			m_centerSlotCtrl.SetToUIStateExtra("Show");
		}
	}

	public void SetAllAddVisible(bool _1)
	{
		m_centerAddImage.SetActiveSafely(_1);
		foreach (HuanShouPlateItemUIController item in m_itemLst)
		{
			item.SetAddActive(_1);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		for (int i = 1; i <= 4; i++)
		{
			GameObject gameObject = UIUtility.FindChildGameObject(m_rootCtrl.gameObject, "Slot" + i, _1: false);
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

	private void CtrlOnEventOnClick(HuanShouPlateItemUIController _1, int _1)
	{
		ClickIndexSlot(_1.m_index);
	}

	private void ShowCenter(SBSectHuanShouCrystalInstance _1)
	{
		ShowCenterAdd(_1: true);
		if (_1 == null)
		{
			m_centerSlotCtrl.SetToUIStateExtra("None");
			m_numGroup.SetActiveSafely(_1: false);
			return;
		}
		m_centerSlotCtrl.SetToUIStateExtra("OnlyIcon", true);
		m_numGroup.SetActiveSafely(_1: true);
		m_numText.text = _1._0024UFe().ToString();
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1._0024tFe());
		m_iconImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
	}

	private void ShowCenter(SBSectHuanShouCrystalInfo _1)
	{
		if (_1 == null)
		{
			m_centerSlotCtrl.SetToUIStateExtra("None");
			m_numGroup.SetActiveSafely(_1: false);
			return;
		}
		m_centerSlotCtrl.SetToUIStateExtra("OnlyIcon", true);
		m_numGroup.SetActiveSafely(_1: true);
		m_numText.text = ConfigDataSBSectHuanShouCrystalStrengthenInfo.GetLevelByExp(_1.TotalExp).ToString();
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.CrystalId);
		m_iconImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
	}

	private void ShowCenterAdd(bool _1)
	{
		m_centerAddImage.SetActiveSafely(_1);
	}

	private void ShowInternal()
	{
		m_plateConf = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalPlateInfo(m_plateInfo.PlateId);
		long num = ((m_plateInfo.SlotCrystalIdList.Count > 0) ? m_plateInfo.SlotCrystalIdList.get_Item(0) : 0);
		SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = GameStaticVar.gamePlayer._0024RXD(num);
		ShowCenter(sBSectHuanShouCrystalInstance);
		for (int i = 0; i < m_itemLst.Count; i++)
		{
			HuanShouPlateItemUIController huanShouPlateItemUIController = m_itemLst.get_Item(i);
			if (i < m_plateInfo.SlotCrystalIdList.Count - 1)
			{
				huanShouPlateItemUIController.SetActiveSafely(_1: true);
				long num2 = m_plateInfo.SlotCrystalIdList.get_Item(i + 1);
				SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance2 = GameStaticVar.gamePlayer._0024RXD(num2);
				huanShouPlateItemUIController.ShowView(sBSectHuanShouCrystalInstance2, i + 1);
			}
			else
			{
				huanShouPlateItemUIController.ShowView(null, i + 1);
			}
		}
	}

	private void ClickIndexSlot(int _1)
	{
		if (EventOnClick != null)
		{
			EventOnClick(m_plateInfo, _1);
		}
	}
}
