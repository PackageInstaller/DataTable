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
				return m_crystal._0024zne() != null;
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
		m_costItemDummyPrefab.SetActiveSafely(p2: false);
		SetButtonClickListener("m_smeltBtn", OnSmeltBtnClick);
		SetButtonClickListener("m_discardBtn", OnDiscardBtnClick);
		SetButtonClickListener("m_saveBtn", OnSaveBtnClick);
		m_smeltItemCtrls[0] = InitSmeltItem(m_entry1, p2: false);
		m_smeltItemCtrls[1] = InitSmeltItem(m_entry2, p2: false);
		m_smeltItemCtrls[2] = InitSmeltItem(m_entry3, p2: false);
		m_smeltItemCtrls[3] = InitSmeltItem(m_entry4, p2: false);
		m_c2cCtrlA = InitSmeltItem(m_c2cEntryA, p2: false);
		m_c2cCtrlB = InitSmeltItem(m_c2cEntryB, p2: false);
		m_t2tCtrlA = InitSmeltItem(m_t2tEntryA, p2: true);
		m_t2tCtrlB = InitSmeltItem(m_t2tEntryB, p2: true);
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

	public UIProcess GetUIProcess(bool p1, bool p2 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, p1 ? "Show" : "Close", p3: false, p2);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshView(SBSectHuanShouCrystalInstance p1)
	{
		m_crystal = p1;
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
			if (m_crystal._0024zne().SlotIdx == 4)
			{
				m_panelStateCtrl.SetToUIStateExtra("Group2", p2: true);
			}
			else
			{
				m_panelStateCtrl.SetToUIStateExtra("Group3", p2: true);
			}
		}
		else
		{
			m_panelStateCtrl.SetToUIStateExtra("Group1", p2: true);
		}
		RefreshAbilitys();
		RefreshBtnGroup();
		RefreshMaterials();
	}

	private void RefreshAbilitys()
	{
		if (hasPendingTerm)
		{
			SBSectHuanShouCrystalTermInfo sBSectHuanShouCrystalTermInfo = m_crystal._0024zne();
			SBSectHuanShouCrystalTermInfo p = null;
			List<SBSectHuanShouCrystalTermInfo> list = m_crystal._0024Yne();
			if (list != null)
			{
				for (int i = 0; i < list.Count; i++)
				{
					if (list.get_Item(i).SlotIdx == sBSectHuanShouCrystalTermInfo.SlotIdx)
					{
						p = list.get_Item(i);
						break;
					}
				}
			}
			if (sBSectHuanShouCrystalTermInfo.SlotIdx == 4)
			{
				m_t2tCtrlA.RefreshForSmelting(3, p2: true, p);
				m_t2tCtrlB.RefreshForSmelting(3, p2: false, sBSectHuanShouCrystalTermInfo);
			}
			else
			{
				m_c2cCtrlA.RefreshForSmelting(sBSectHuanShouCrystalTermInfo.SlotIdx - 1, p2: true, p);
				m_c2cCtrlB.RefreshForSmelting(sBSectHuanShouCrystalTermInfo.SlotIdx - 1, p2: false, sBSectHuanShouCrystalTermInfo);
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
			m_btnGroupStateCtrl.SetToUIStateExtra("2Buttons", p2: true);
		}
		else
		{
			m_btnGroupStateCtrl.SetToUIStateExtra("1Button", p2: true);
			m_smeltBtnStateCtrl.SetToUIStateExtra(CanSmelt() ? "Normal" : "Gray", p2: true);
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
			CommonItemIconUIController commonItemIconUIController = CommonItemIconUIController.CreateItemIcon(GameObjectInstanteUtil.Instantiate(m_costItemDummyPrefab, m_costGroup.transform, p3: false).transform, null);
			commonItemIconUIController.Init();
			commonItemIconUIController.RegisterItemClickEvent(OnSmeltMaterialClick);
			m_materialCtrls.Add(commonItemIconUIController);
		}
		for (int j = 0; j < m_materialCtrls.Count; j++)
		{
			if (j < num)
			{
				long itemNum = BagUtilty.GetItemNum(smeltCostMaterials.get_Item(j).ItemId, smeltCostMaterials.get_Item(j).ItemType);
				m_materialCtrls.get_Item(j).transform.parent.SetActiveSafely(p2: true);
				m_materialCtrls.get_Item(j).SetItemInfo(smeltCostMaterials.get_Item(j));
				m_materialCtrls.get_Item(j).SetItemCountStr(UIUtility.GetNumberStr((int)itemNum, smeltCostMaterials.get_Item(j).Count));
			}
			else
			{
				m_materialCtrls.get_Item(j).transform.parent.SetActiveSafely(p2: false);
			}
		}
	}

	private void OnLibraryBtnClick(UIControllerBase p1)
	{
	}

	private void OnSmeltBtnClick(UIControllerBase p1)
	{
		if (!CanSmelt(p1: true))
		{
			return;
		}
		new SBSectHuanShouCrystalSmeltReqNetTask(m_crystal._0024vne(), m_selectIndex + 1).Send((SBSectHuanShouCrystalSmeltReqNetTask sBSectHuanShouCrystalSmeltReqNetTask) =>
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

	private void OnDiscardBtnClick(UIControllerBase p1)
	{
		if (m_crystal == null)
		{
			return;
		}
		long crystalInsId = m_crystal._0024vne();
		HuanShouMessageBoxUITask.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_SBSectMsg6), () =>
		{
			new SBSectHuanShouCrystalConfirmSmeltReqNetTask(crystalInsId, p2: false).Send((SBSectHuanShouCrystalConfirmSmeltReqNetTask sBSectHuanShouCrystalConfirmSmeltReqNetTask) =>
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

	private void OnSaveBtnClick(UIControllerBase p1)
	{
		if (m_crystal == null)
		{
			return;
		}
		new SBSectHuanShouCrystalConfirmSmeltReqNetTask(m_crystal._0024vne(), p2: true).Send((SBSectHuanShouCrystalConfirmSmeltReqNetTask sBSectHuanShouCrystalConfirmSmeltReqNetTask) =>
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

	private void OnEventEntrySelect(HuanShouCrystalSmeltItemUIController p1)
	{
		if (p1.index == m_selectIndex)
		{
			m_selectIndex = -1;
		}
		else
		{
			if (!IsSmeltSlotUnlock(p1.index))
			{
				return;
			}
			m_selectIndex = p1.index;
		}
		RefreshRightPanel();
	}

	private void OnSmeltMaterialClick(UIControllerBase p1)
	{
		CommonItemIconUIController commonItemIconUIController = p1 as CommonItemIconUIController;
		if (commonItemIconUIController != null)
		{
			ShowItemGetPath(commonItemIconUIController.ItemType, commonItemIconUIController.ItemId, commonItemIconUIController.ItemCount);
		}
	}

	private HuanShouCrystalSmeltItemUIController InitSmeltItem(GameObject p1, bool p2)
	{
		HuanShouCrystalSmeltItemUIController huanShouCrystalSmeltItemUIController = GameObjectUtility.AddControllerToGameObject<HuanShouCrystalSmeltItemUIController>(p1);
		huanShouCrystalSmeltItemUIController.Init(p2);
		huanShouCrystalSmeltItemUIController.EventOnSelect += OnEventEntrySelect;
		return huanShouCrystalSmeltItemUIController;
	}

	private bool CanSmelt(bool p1 = false)
	{
		if (m_crystal == null)
		{
			if (p1)
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_SBSectMsg8));
			}
			return false;
		}
		if (m_selectIndex < 0)
		{
			return false;
		}
		if (!IsCrystalEvolveStageCanSmelt(p1))
		{
			return false;
		}
		if (!IsSmeltSlotUnlock(m_selectIndex, p1))
		{
			return false;
		}
		if (!IsSmeltNeedMaterialEnough(p1))
		{
			return false;
		}
		return true;
	}

	private bool IsCrystalEvolveStageCanSmelt(bool p1 = false)
	{
		if (m_crystal == null)
		{
			return false;
		}
		int num = m_crystal._0024wne() + 1;
		int num2 = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_SBSectHuanShouCrystalReforgeEvolveReq) + 1;
		if (num < num2)
		{
			if (p1)
			{
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SBSectHuanShouCrystalReforgeNeedEvolveStage), UIUtility.GetComplexChineseNumber(num2)));
			}
			return false;
		}
		return true;
	}

	private bool IsSmeltSlotUnlock(int p1, bool p2 = false)
	{
		if (m_crystal == null)
		{
			return false;
		}
		if (!m_crystal._0024Zne(p1 + 1))
		{
			if (p2)
			{
				TipWindowUITask.ShowTipWindow(13581, TipWindowUITask.TipType.Normal);
			}
			return false;
		}
		return true;
	}

	private bool IsSmeltNeedMaterialEnough(bool p1 = false)
	{
		List<ItemInfo> smeltCostMaterials = GetSmeltCostMaterials(m_selectIndex);
		if (smeltCostMaterials != null)
		{
			for (int i = 0; i < smeltCostMaterials.Count; i++)
			{
				if (GameStaticVar.gamePlayer._0024viD(smeltCostMaterials.get_Item(i)))
				{
					continue;
				}
				if (p1)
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

	private List<ItemInfo> GetSmeltCostMaterials(int p1)
	{
		if (p1 < 0)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalTermSlotInfo(p1 + 1)?.ReforgeCost;
	}

	private void ShowItemGetPath(ItemType p1, int p2, int p3)
	{
		if (EventOnShowItemGetPath != null)
		{
			EventOnShowItemGetPath(p1, p2, p3);
		}
	}
}
