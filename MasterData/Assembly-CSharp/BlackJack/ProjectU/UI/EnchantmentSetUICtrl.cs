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

public class EnchantmentSetUICtrl : UIControllerBase
{
	public const int m_enchantmentSetNum = 3;

	public const int m_equipTypeMaxNum = 4;

	public int m_index;

	private List<CharacterEquipInfo> m_curCharEquipInfo;

	private List<JewelryPlanInfo> m_enchantmentSetList;

	private UIItemList<CharacterEquipmentItemUIController> m_equipGroupList = new UIItemList<CharacterEquipmentItemUIController>();

	private UIItemList<CommonItemIconUIController> m_equipSetList = new UIItemList<CommonItemIconUIController>();

	private List<CommonUIStateController> m_allNumberStates = new List<CommonUIStateController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_state;

	[AutoBind("./Detail/TopGroup/EquipGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_equipGroup;

	[AutoBind("./Detail/Mask/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemGroup;

	[AutoBind("./Detail/TopGroup/SaveProgramButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_saveProgramButton;

	[AutoBind("./Detail/ApplyButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_applyButton;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_closeButton;

	[AutoBind("./Detail/DownGroup/LeftButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_leftButton;

	[AutoBind("./Detail/DownGroup/RightButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_rightButton;

	[AutoBind("./Detail/DownGroup/SequenceGroup/1", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_first;

	[AutoBind("./Detail/DownGroup/SequenceGroup/1", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_firstState;

	[AutoBind("./Detail/DownGroup/SequenceGroup/2", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_second;

	[AutoBind("./Detail/DownGroup/SequenceGroup/2", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_secondState;

	[AutoBind("./Detail/DownGroup/SequenceGroup/3", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_third;

	[AutoBind("./Detail/DownGroup/SequenceGroup/3", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_thirdState;

	public UIProcess CreateUIProcess(string p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_state, p1);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject p = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_equiptItemResPath));
		GameObject p2 = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
		m_equipGroupList.Create(m_equipGroup, m_equipGroup.transform, p, 10);
		m_equipSetList.Create(m_itemGroup, m_itemGroup.transform, p2, 10);
		m_allNumberStates.Add(m_firstState);
		m_allNumberStates.Add(m_secondState);
		m_allNumberStates.Add(m_thirdState);
		m_leftButton.onClick.AddListener(() =>
		{
			if (m_index != 0)
			{
				m_index--;
				UpdateEnchantmentSet(m_index);
			}
		});
		m_rightButton.onClick.AddListener(() =>
		{
			if (m_index != 2)
			{
				m_index++;
				UpdateEnchantmentSet(m_index);
			}
		});
		m_first.onClick.AddListener(() =>
		{
			UpdateEnchantmentSet(0);
		});
		m_second.onClick.AddListener(() =>
		{
			UpdateEnchantmentSet(1);
		});
		m_third.onClick.AddListener(() =>
		{
			UpdateEnchantmentSet(2);
		});
	}

	public void UpdateView(List<CharacterEquipInfo> p1, List<JewelryPlanInfo> p2)
	{
		m_curCharEquipInfo = p1;
		p2.Sort(new JewelryPlanSorter());
		m_enchantmentSetList = p2;
		m_equipGroupList.ClearItem();
		for (int i = 0; i < 4; i++)
		{
			CharacterEquipmentItemUIController characterEquipmentItemUIController = m_equipGroupList.CreateItem();
			if (i < p1.Count)
			{
				CharacterEquipInfo p3 = p1.get_Item(i);
				characterEquipmentItemUIController.ShowScrollInfo(p3);
				characterEquipmentItemUIController.EventOnEquiptIconClick -= OnEnchantmentIconClicked;
				characterEquipmentItemUIController.EventOnEquiptIconClick += OnEnchantmentIconClicked;
			}
		}
		JewelryPlanInfo enchantmentSetByIndex = GetEnchantmentSetByIndex(m_index);
		RefreshEnchantmentContent(enchantmentSetByIndex);
		UpdateSequenceBtnState(m_index);
	}

	public void UpdateEnchantmentSet(int p1)
	{
		if (p1 >= 0)
		{
			m_index = p1;
			UpdateSequenceBtnState(p1);
			JewelryPlanInfo enchantmentSetByIndex = GetEnchantmentSetByIndex(p1);
			RefreshEnchantmentContent(enchantmentSetByIndex);
		}
	}

	public JewelryPlanInfo GetCurSelectedEnchantmentSet()
	{
		return GetEnchantmentSetByIndex(m_index);
	}

	public List<CharacterEquipInfo> GetCurCharEquipInfo()
	{
		return m_curCharEquipInfo;
	}

	public int GetCurSelectedSetIndex()
	{
		return m_index;
	}

	private void OnEnchantmentIconClicked(CharacterEquipmentItemUIController p1)
	{
		CharacterEquipInfo info = p1.m_info;
		if (info.ScrollId != 0)
		{
			int charId = info.CharId;
			StaticActor p2 = GameStaticVar.gamePlayer._0024snD(charId) as StaticActor;
			EnchantmentTipUITask.StartUITask(info, EnchantmentTipMode.TipMode, p1.gameObject, null, null, p2);
			UpdateCharEnchantmentFrame(info);
		}
	}

	private void UpdateCharEnchantmentFrame(CharacterEquipInfo p1)
	{
		foreach (CharacterEquipmentItemUIController showItem in m_equipGroupList.GetShowItemList())
		{
			bool p2 = ((showItem.m_info != null) ? showItem.m_info.ScrollId : 0) == p1.ScrollId;
			showItem.ShowFrame(p2);
		}
	}

	private void RefreshEnchantmentContent(JewelryPlanInfo p1)
	{
		m_equipSetList.ClearItem();
		if (p1 == null)
		{
			SpawnEmptyItems();
			return;
		}
		for (int i = 0; i < 4; i++)
		{
			CommonItemIconUIController commonItemIconUIController = m_equipSetList.CreateItem();
			commonItemIconUIController.RegisterDefaultItemClick();
			int[] jewelryIds = p1.m_jewelryIds;
			if (jewelryIds[i] != 0)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(jewelryIds[i]);
				commonItemIconUIController.SetItemInfo(configDataItemInfo);
			}
			else
			{
				commonItemIconUIController.SetNoItemInfo();
			}
		}
	}

	private void SpawnEmptyItems()
	{
		for (int i = 0; i < 4; i++)
		{
			CommonItemIconUIController commonItemIconUIController = m_equipSetList.CreateItem();
			commonItemIconUIController.RegisterDefaultItemClick();
			commonItemIconUIController.SetNoItemInfo();
		}
	}

	private void UpdateSequenceBtnState(int p1)
	{
		for (int i = 0; i < m_allNumberStates.Count; i++)
		{
			m_allNumberStates.get_Item(i).SetToUIStateExtra((p1 == i) ? "Selected" : "Unselected");
		}
	}

	private JewelryPlanInfo GetEnchantmentSetByIndex(int p1)
	{
		foreach (JewelryPlanInfo enchantmentSet in m_enchantmentSetList)
		{
			if (enchantmentSet.m_index == p1)
			{
				return enchantmentSet;
			}
		}
		return null;
	}
}
