using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class HuanShouCrystalSmeltUIController : UIControllerBase
{
	private int m_selectIndex;

	public HuanShouCrystalGrowCrystalUIController m_crystalCtrl;

	private SBSectHuanShouCrystalInstance m_crystal;

	private HuanShouCrystalSmeltItemUIController m_c2cCtrlA;

	private HuanShouCrystalSmeltItemUIController m_c2cCtrlB;

	private HuanShouCrystalSmeltItemUIController m_t2tCtrlA;

	private HuanShouCrystalSmeltItemUIController m_t2tCtrlB;

	private HuanShouCrystalSmeltItemUIController[] m_smeltItemCtrls = new HuanShouCrystalSmeltItemUIController[4];

	private List<CommonItemIconUIController> m_materialCtrls = new List<CommonItemIconUIController>(3);

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./RightGroup/VocabularyPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./RightGroup/VocabularyPanel/TopTitleGroup/SearchButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_libraryBtn;

	[AutoBind("./RightGroup/VocabularyPanel/BottomGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_btnGroupStateCtrl;

	[AutoBind("./RightGroup/VocabularyPanel/BottomGroup/MeltButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_smeltBtn;

	[AutoBind("./RightGroup/VocabularyPanel/BottomGroup/MeltButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_smeltBtnStateCtrl;

	[AutoBind("./RightGroup/VocabularyPanel/BottomGroup/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_discardBtn;

	[AutoBind("./RightGroup/VocabularyPanel/BottomGroup/SaveResultButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_saveBtn;

	[AutoBind("./RightGroup/VocabularyPanel/BottomGroup/LayoutGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_costGroup;

	[AutoBind("./RightGroup/VocabularyPanel/BottomGroup/LayoutGroup/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_costItemDummyPrefab;

	[AutoBind("./RightGroup/VocabularyPanel/Group1/BasicVocabularyItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_entry1;

	[AutoBind("./RightGroup/VocabularyPanel/Group1/AdvancedVocabularyItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_entry2;

	[AutoBind("./RightGroup/VocabularyPanel/Group1/HighLevelVocabularyItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_entry3;

	[AutoBind("./RightGroup/VocabularyPanel/Group1/TopVocabularyItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_entry4;

	[AutoBind("./RightGroup/VocabularyPanel/Group2/TopVocabularyItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_t2tEntryA;

	[AutoBind("./RightGroup/VocabularyPanel/Group2/TopVocabularyItem2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_t2tEntryB;

	[AutoBind("./RightGroup/VocabularyPanel/Group3/TopItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_c2cEntryA;

	[AutoBind("./RightGroup/VocabularyPanel/Group3/BottomItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_c2cEntryB;

	public bool hasPendingTerm
	{
		get
		{
			if (m_crystal != null)
			{
				return m_crystal._0024yFe() != null;
			}
			return false;
		}
	}

	public event Action<SBSectHuanShouCrystalInstance> EventOnSmelt;

	public event Action<SBSectHuanShouCrystalInstance> EventOnDiscard;

	public event Action<SBSectHuanShouCrystalInstance> EventOnSave;

	public event Action<ItemType, int, int> EventOnShowItemGetPath;

	public event Action EventOnRefreshCrystal;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_costItemDummyPrefab.SetActiveSafely(_1: false);
		SetButtonClickListener("m_smeltBtn", OnSmeltBtnClick);
		SetButtonClickListener("m_discardBtn", OnDiscardBtnClick);
		SetButtonClickListener("m_saveBtn", OnSaveBtnClick);
		m_smeltItemCtrls[0] = InitSmeltItem(m_entry1, _1: false);
		m_smeltItemCtrls[1] = InitSmeltItem(m_entry2, _1: false);
		m_smeltItemCtrls[2] = InitSmeltItem(m_entry3, _1: false);
		m_smeltItemCtrls[3] = InitSmeltItem(m_entry4, _1: false);
		m_c2cCtrlA = InitSmeltItem(m_c2cEntryA, _1: false);
		m_c2cCtrlB = InitSmeltItem(m_c2cEntryB, _1: false);
		m_t2tCtrlA = InitSmeltItem(m_t2tEntryA, _1: true);
		m_t2tCtrlB = InitSmeltItem(m_t2tEntryB, _1: true);
	}

	public override void Clear()
	{
		base.Clear();
		EventOnSmelt = null;
		EventOnDiscard = null;
		EventOnSave = null;
		EventOnShowItemGetPath = null;
		EventOnRefreshCrystal = null;
		m_crystal = null;
		for (int i = 0; i < m_smeltItemCtrls.Length; i++)
		{
			if (m_smeltItemCtrls[i] != null)
			{
				m_smeltItemCtrls[i].Clear();
			}
		}
	}

	public UIProcess GetUIProcess(bool _1, bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, _1 ? "Show" : "Close", _1: false, _1);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshView(SBSectHuanShouCrystalInstance _1)
	{
		m_crystal = _1;
		if (m_selectIndex > 0 && !IsSmeltSlotUnlock(m_selectIndex))
		{
			m_selectIndex = 0;
		}
		RefreshCenter();
		RefreshRightPanel();
	}

	private void RefreshCenter()
	{
		if (EventOnRefreshCrystal != null)
		{
			EventOnRefreshCrystal();
		}
	}

	private void RefreshRightPanel()
	{
		if (hasPendingTerm)
		{
			if (m_crystal._0024yFe().SlotIdx == 4)
			{
				m_panelStateCtrl.SetToUIStateExtra("Group2", true);
			}
			else
			{
				m_panelStateCtrl.SetToUIStateExtra("Group3", true);
			}
		}
		else
		{
			m_panelStateCtrl.SetToUIStateExtra("Group1", true);
		}
		RefreshAbilitys();
		RefreshBtnGroup();
		RefreshMaterials();
	}

	private void RefreshAbilitys()
	{
		if (hasPendingTerm)
		{
			SBSectHuanShouCrystalTermInfo sBSectHuanShouCrystalTermInfo = m_crystal._0024yFe();
			SBSectHuanShouCrystalTermInfo sBSectHuanShouCrystalTermInfo2 = null;
			List<SBSectHuanShouCrystalTermInfo> list = m_crystal._0024XFe();
			if (list != null)
			{
				for (int i = 0; i < list.Count; i++)
				{
					if (list.get_Item(i).SlotIdx == sBSectHuanShouCrystalTermInfo.SlotIdx)
					{
						sBSectHuanShouCrystalTermInfo2 = list.get_Item(i);
						break;
					}
				}
			}
			if (sBSectHuanShouCrystalTermInfo.SlotIdx == 4)
			{
				m_t2tCtrlA.RefreshForSmelting(3, _1: true, sBSectHuanShouCrystalTermInfo2);
				m_t2tCtrlB.RefreshForSmelting(3, _1: false, sBSectHuanShouCrystalTermInfo);
			}
			else
			{
				m_c2cCtrlA.RefreshForSmelting(sBSectHuanShouCrystalTermInfo.SlotIdx - 1, _1: true, sBSectHuanShouCrystalTermInfo2);
				m_c2cCtrlB.RefreshForSmelting(sBSectHuanShouCrystalTermInfo.SlotIdx - 1, _1: false, sBSectHuanShouCrystalTermInfo);
			}
			return;
		}
		for (int j = 0; j < m_smeltItemCtrls.Length; j++)
		{
			if (!(m_smeltItemCtrls[j] == null))
			{
				m_smeltItemCtrls[j].RefreshForList(j, m_crystal);
				m_smeltItemCtrls[j].SetSelect(j == m_selectIndex);
			}
		}
	}

	private void RefreshBtnGroup()
	{
		if (hasPendingTerm)
		{
			m_btnGroupStateCtrl.SetToUIStateExtra("2Buttons", true);
		}
		else
		{
			m_btnGroupStateCtrl.SetToUIStateExtra("1Button", true);
			m_smeltBtnStateCtrl.SetToUIStateExtra(CanSmelt() ? "Normal" : "Gray", true);
		}
		m_libraryBtn.SetActiveSafely(m_crystal != null);
	}

	private void RefreshMaterials()
	{
		if (hasPendingTerm)
		{
			return;
		}
		List<ItemInfo> smeltCostMaterials = GetSmeltCostMaterials(m_selectIndex);
		int num = smeltCostMaterials?.Count ?? 0;
		int num2 = num - m_materialCtrls.Count;
		for (int i = 0; i < num2; i++)
		{
			CommonItemIconUIController commonItemIconUIController = CommonItemIconUIController.CreateItemIcon(GameObjectInstanteUtil.Instantiate(m_costItemDummyPrefab, m_costGroup.transform, _1: false).transform, null);
			commonItemIconUIController.Init();
			commonItemIconUIController.RegisterItemClickEvent(OnSmeltMaterialClick);
			m_materialCtrls.Add(commonItemIconUIController);
		}
		for (int j = 0; j < m_materialCtrls.Count; j++)
		{
			if (j < num)
			{
				long itemNum = BagUtilty.GetItemNum(smeltCostMaterials.get_Item(j).ItemId, smeltCostMaterials.get_Item(j).ItemType);
				m_materialCtrls.get_Item(j).transform.parent.SetActiveSafely(_1: true);
				m_materialCtrls.get_Item(j).SetItemInfo(smeltCostMaterials.get_Item(j));
				m_materialCtrls.get_Item(j).SetItemCountStr(UIUtility.GetNumberStr((int)itemNum, smeltCostMaterials.get_Item(j).Count));
			}
			else
			{
				m_materialCtrls.get_Item(j).transform.parent.SetActiveSafely(_1: false);
			}
		}
	}

	private void OnLibraryBtnClick(UIControllerBase _1)
	{
	}

	private void OnSmeltBtnClick(UIControllerBase _1)
	{
		if (!CanSmelt(_1: true))
		{
			return;
		}
		new SBSectHuanShouCrystalSmeltReqNetTask(m_crystal._0024uFe(), m_selectIndex + 1).Send((SBSectHuanShouCrystalSmeltReqNetTask sBSectHuanShouCrystalSmeltReqNetTask) =>
		{
			if (sBSectHuanShouCrystalSmeltReqNetTask.Result == 0)
			{
				Action action = () =>
				{
					RefreshRightPanel();
					if (EventOnSmelt != null)
					{
						EventOnSmelt(m_crystal);
					}
				};
				if (m_crystalCtrl != null)
				{
					m_crystalCtrl.PlaySmeltAnim();
				}
				action();
			}
		});
	}

	private void OnDiscardBtnClick(UIControllerBase _1)
	{
		if (m_crystal == null)
		{
			return;
		}
		long crystalInsId = m_crystal._0024uFe();
		HuanShouMessageBoxUITask.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SBSectMsg6), () =>
		{
			new SBSectHuanShouCrystalConfirmSmeltReqNetTask(crystalInsId, _1: false).Send((SBSectHuanShouCrystalConfirmSmeltReqNetTask sBSectHuanShouCrystalConfirmSmeltReqNetTask) =>
			{
				if (sBSectHuanShouCrystalConfirmSmeltReqNetTask.Result == 0)
				{
					RefreshRightPanel();
					if (EventOnDiscard != null)
					{
						EventOnDiscard(m_crystal);
					}
				}
			});
		}, null);
	}

	private void OnSaveBtnClick(UIControllerBase _1)
	{
		if (m_crystal == null)
		{
			return;
		}
		new SBSectHuanShouCrystalConfirmSmeltReqNetTask(m_crystal._0024uFe(), _1: true).Send((SBSectHuanShouCrystalConfirmSmeltReqNetTask sBSectHuanShouCrystalConfirmSmeltReqNetTask) =>
		{
			if (sBSectHuanShouCrystalConfirmSmeltReqNetTask.Result == 0)
			{
				RefreshRightPanel();
				if (EventOnSave != null)
				{
					EventOnSave(m_crystal);
				}
			}
		});
	}

	private void OnEventEntrySelect(HuanShouCrystalSmeltItemUIController _1)
	{
		if (_1.index == m_selectIndex)
		{
			m_selectIndex = -1;
		}
		else
		{
			if (!IsSmeltSlotUnlock(_1.index))
			{
				return;
			}
			m_selectIndex = _1.index;
		}
		RefreshRightPanel();
	}

	private void OnSmeltMaterialClick(UIControllerBase _1)
	{
		CommonItemIconUIController commonItemIconUIController = _1 as CommonItemIconUIController;
		if (commonItemIconUIController != null)
		{
			ShowItemGetPath(commonItemIconUIController.ItemType, commonItemIconUIController.ItemId, commonItemIconUIController.ItemCount);
		}
	}

	private HuanShouCrystalSmeltItemUIController InitSmeltItem(GameObject _1, bool _1)
	{
		HuanShouCrystalSmeltItemUIController huanShouCrystalSmeltItemUIController = GameObjectUtility.AddControllerToGameObject<HuanShouCrystalSmeltItemUIController>(_1);
		huanShouCrystalSmeltItemUIController.Init(_1);
		huanShouCrystalSmeltItemUIController.EventOnSelect += OnEventEntrySelect;
		return huanShouCrystalSmeltItemUIController;
	}

	private bool CanSmelt(bool _1 = false)
	{
		if (m_crystal == null)
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SBSectMsg8));
			}
			return false;
		}
		if (m_selectIndex < 0)
		{
			return false;
		}
		if (!IsCrystalEvolveStageCanSmelt(_1))
		{
			return false;
		}
		if (!IsSmeltSlotUnlock(m_selectIndex, _1))
		{
			return false;
		}
		if (!IsSmeltNeedMaterialEnough(_1))
		{
			return false;
		}
		return true;
	}

	private bool IsCrystalEvolveStageCanSmelt(bool _1 = false)
	{
		if (m_crystal == null)
		{
			return false;
		}
		int num = m_crystal._0024vFe() + 1;
		int num2 = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_SBSectHuanShouCrystalReforgeEvolveReq) + 1;
		if (num < num2)
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SBSectHuanShouCrystalReforgeNeedEvolveStage), UIUtility.GetComplexChineseNumber(num2)));
			}
			return false;
		}
		return true;
	}

	private bool IsSmeltSlotUnlock(int _1, bool _1 = false)
	{
		if (m_crystal == null)
		{
			return false;
		}
		if (!m_crystal._0024YFe(_1 + 1))
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(13581, TipWindowUITask.TipType.Normal);
			}
			return false;
		}
		return true;
	}

	private bool IsSmeltNeedMaterialEnough(bool _1 = false)
	{
		List<ItemInfo> smeltCostMaterials = GetSmeltCostMaterials(m_selectIndex);
		if (smeltCostMaterials != null)
		{
			for (int i = 0; i < smeltCostMaterials.Count; i++)
			{
				if (GameStaticVar.gamePlayer._0024UcD(smeltCostMaterials.get_Item(i)))
				{
					continue;
				}
				if (_1)
				{
					if (smeltCostMaterials.get_Item(i).ItemType == ItemType.ItemType_Currency)
					{
						TipWindowUITask.ShowTipWindow(2008, TipWindowUITask.TipType.Normal);
					}
					else
					{
						TipWindowUITask.ShowTipWindow(3002, TipWindowUITask.TipType.Normal);
					}
				}
				return false;
			}
		}
		return true;
	}

	private List<ItemInfo> GetSmeltCostMaterials(int _1)
	{
		if (_1 < 0)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalTermSlotInfo(_1 + 1)?.ReforgeCost;
	}

	private void ShowItemGetPath(ItemType _1, int _1, int _1)
	{
		if (EventOnShowItemGetPath != null)
		{
			EventOnShowItemGetPath(_1, _1, _1);
		}
	}
}
