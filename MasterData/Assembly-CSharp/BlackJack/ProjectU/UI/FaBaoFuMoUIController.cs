using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaBaoFuMoUIController : UIControllerBase
{
	public class FabaoBufUIData
	{
		public int needFabaoLevel;

		public int enchantGroup;

		public List<int> buffIds;

		public string buffDescs;
	}

	private int m_currShowFaBaoBuf;

	private FaBaoActor m_fabaoActor;

	private List<FaBaoFuMoSlotUIData> m_slotDatas = new List<FaBaoFuMoSlotUIData>(3);

	private List<FaBaoFuMoSlotItemUIController> m_slotCtrls = new List<FaBaoFuMoSlotItemUIController>(3);

	private List<FabaoBufUIData> m_fabaoBufDatas = new List<FabaoBufUIData>();

	private List<FaBaoFuMoPropertyItemUIController> m_propertyItemCtrls = new List<FaBaoFuMoPropertyItemUIController>();

	private List<GameObject> m_careerIcons = new List<GameObject>(4);

	[AutoBind("./ItemGroup/Dummy1/ItemMagic", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slotPrefab;

	[AutoBind("./ItemGroup/Dummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slotDummy1;

	[AutoBind("./ItemGroup/Dummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slotDummy2;

	[AutoBind("./ItemGroup/Dummy3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slotDummy3;

	[AutoBind("./Properties", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propertyRoot;

	[AutoBind("./Properties/ActivateGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_activeStateCtrl;

	[AutoBind("./Properties/ActivateGroup/TextLock", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_unlockTipTxt;

	[AutoBind("./Properties/TextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_textGroup;

	[AutoBind("./Properties/TextGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propertyItemPrefab;

	[AutoBind("./Properties/Progress/Right", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rightBtn;

	[AutoBind("./Properties/Progress/Left", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_leftBtn;

	[AutoBind("./Properties/Progress/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numTxt;

	[AutoBind("./Properties/EquipGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_careerGroup;

	[AutoBind("./Properties/EquipGroup/LimitGroup/IconGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_careerIconRoot;

	[AutoBind("./Properties/EquipGroup/LimitGroup/IconGroup/JobImage1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_careerIconPrefab;

	private int currFaBaoLevel
	{
		get
		{
			if (m_fabaoActor == null)
			{
				return 0;
			}
			return m_fabaoActor._0024QOC();
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_leftBtn", OnLeftBtnClick);
		SetButtonClickListener("m_rightBtn", OnRightBtnClick);
		m_propertyItemPrefab.SetActiveSafely(p2: false);
		m_careerIconPrefab.SetActiveSafely(p2: false);
		InitSlotCtrls();
	}

	public override void Clear()
	{
		base.Clear();
		m_fabaoActor = null;
		m_slotDatas.Clear();
		for (int i = 0; i < m_slotCtrls.Count; i++)
		{
			m_slotCtrls.get_Item(i).Clear();
		}
		m_fabaoBufDatas.Clear();
		for (int j = 0; j < m_propertyItemCtrls.Count; j++)
		{
			m_propertyItemCtrls.get_Item(j).Clear();
		}
	}

	public void RefreshView(FaBaoActor p1)
	{
		m_fabaoActor = p1;
		UpdateData();
		m_currShowFaBaoBuf = GetPropertyArrayIndex(currFaBaoLevel);
		RefreshSlots();
		RefreshProperties();
		RefreshCareerGroup();
	}

	private void RefreshSlots()
	{
		for (int i = 0; i < m_slotCtrls.Count; i++)
		{
			if (i < m_slotDatas.Count)
			{
				m_slotCtrls.get_Item(i).Refresh(m_slotDatas.get_Item(i));
			}
			else
			{
				m_slotCtrls.get_Item(i).Refresh(null);
			}
		}
	}

	private void RefreshProperties()
	{
		int num = currFaBaoLevel;
		FabaoBufUIData fabaoBufUIData = ((m_currShowFaBaoBuf < m_fabaoBufDatas.Count) ? m_fabaoBufDatas.get_Item(m_currShowFaBaoBuf) : null);
		m_numTxt.text = $"{m_currShowFaBaoBuf + 1}/{m_fabaoBufDatas.Count}";
		if (fabaoBufUIData != null && num < fabaoBufUIData.needFabaoLevel)
		{
			m_activeStateCtrl.SetActiveSafely(p2: true);
			m_activeStateCtrl.SetToUIStateExtra("Lock", p2: true, p3: false);
			m_unlockTipTxt.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_FaBaoFuMoBuffNeedLevel), UIUtility.GetComplexChineseNumber(fabaoBufUIData.needFabaoLevel));
		}
		else if (fabaoBufUIData != null && GetPropertyArrayIndex(num) == m_currShowFaBaoBuf)
		{
			m_activeStateCtrl.SetActiveSafely(p2: true);
			m_activeStateCtrl.SetToUIStateExtra("Activate", p2: true, p3: false);
		}
		else
		{
			m_activeStateCtrl.SetActiveSafely(p2: false);
		}
		SetBufUI(fabaoBufUIData);
	}

	private void SetBufUI(FabaoBufUIData p1)
	{
		if (p1 == null || string.IsNullOrEmpty(p1.buffDescs))
		{
			for (int i = 0; i < m_propertyItemCtrls.Count; i++)
			{
				m_propertyItemCtrls.get_Item(i).SetActiveSafely(p2: false);
			}
			return;
		}
		string[] array = p1.buffDescs.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
		int j;
		for (j = 0; j < array.Length; j++)
		{
			FaBaoFuMoPropertyItemUIController orCreatePropertyCtrl = GetOrCreatePropertyCtrl(j);
			orCreatePropertyCtrl.SetActiveSafely(p2: true);
			orCreatePropertyCtrl.Refresh(array[j]);
		}
		for (; j < m_propertyItemCtrls.Count; j++)
		{
			m_propertyItemCtrls.get_Item(j).SetActiveSafely(p2: false);
		}
	}

	private void RefreshCareerGroup()
	{
		List<CareerType> list = null;
		if (m_fabaoActor != null && m_fabaoActor._0024Fqd() != null)
		{
			list = m_fabaoActor._0024Fqd().CareerTypes;
		}
		int i = 0;
		if (list != null)
		{
			for (; i < list.Count; i++)
			{
				GameObject orCreateCareerIcon = GetOrCreateCareerIcon(i);
				SetCareerIcon(orCreateCareerIcon, list.get_Item(i));
				orCreateCareerIcon.SetActiveSafely(p2: true);
			}
		}
		for (int j = i; j < m_careerIcons.Count; j++)
		{
			m_careerIcons.get_Item(j).SetActiveSafely(p2: false);
		}
	}

	private void SetCareerIcon(GameObject p1, CareerType p2)
	{
		Image component = p1.transform.Find("IconImage").GetComponent<Image>();
		if (component != null)
		{
			FaBaoUtility.SetCareerIcon(component, p2);
		}
	}

	private void OnEventSlotClick(FaBaoFuMoSlotItemUIController p1)
	{
		if (p1.data != null && p1.data.state != FaBaoFuMoSlotState.Used)
		{
			if (p1.data.state == FaBaoFuMoSlotState.UnlockAndEmpty)
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_FaBaoFuMoNeedGotoWeaponUI));
			}
			else if (p1.data.state == FaBaoFuMoSlotState.Locked)
			{
				int p2 = ((p1.data.slotCfg != null) ? p1.data.slotCfg.FaBaoLevel : 0);
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_FaBaoFuMoSlotNeedLevel), UIUtility.GetComplexChineseNumber(p2)));
			}
		}
	}

	private void OnLeftBtnClick(UIControllerBase p1)
	{
		if (m_currShowFaBaoBuf > 0)
		{
			m_currShowFaBaoBuf--;
			RefreshProperties();
		}
	}

	private void OnRightBtnClick(UIControllerBase p1)
	{
		if (m_currShowFaBaoBuf < m_fabaoBufDatas.Count - 1)
		{
			m_currShowFaBaoBuf++;
			RefreshProperties();
		}
	}

	private void InitSlotCtrls()
	{
		GameObject p = GameObjectInstanteUtil.Instantiate(m_slotPrefab, m_slotDummy2.transform);
		GameObject p2 = GameObjectInstanteUtil.Instantiate(m_slotPrefab, m_slotDummy3.transform);
		m_slotCtrls.Clear();
		m_slotCtrls.Add(CreateSlotCtrl(m_slotPrefab));
		m_slotCtrls.Add(CreateSlotCtrl(p));
		m_slotCtrls.Add(CreateSlotCtrl(p2));
	}

	private FaBaoFuMoSlotItemUIController CreateSlotCtrl(GameObject p1)
	{
		FaBaoFuMoSlotItemUIController faBaoFuMoSlotItemUIController = GameObjectUtility.AddControllerToGameObject<FaBaoFuMoSlotItemUIController>(p1);
		faBaoFuMoSlotItemUIController.EventOnClick = (Action<FaBaoFuMoSlotItemUIController>)Delegate.Combine(faBaoFuMoSlotItemUIController.EventOnClick, new Action<FaBaoFuMoSlotItemUIController>(OnEventSlotClick));
		return faBaoFuMoSlotItemUIController;
	}

	private FaBaoFuMoPropertyItemUIController GetOrCreatePropertyCtrl(int p1)
	{
		if (p1 < m_propertyItemCtrls.Count)
		{
			return m_propertyItemCtrls.get_Item(p1);
		}
		FaBaoFuMoPropertyItemUIController faBaoFuMoPropertyItemUIController = GameObjectUtility.AddControllerToGameObject<FaBaoFuMoPropertyItemUIController>(GameObjectInstanteUtil.Instantiate(m_propertyItemPrefab, m_textGroup.transform));
		faBaoFuMoPropertyItemUIController.Init();
		m_propertyItemCtrls.Add(faBaoFuMoPropertyItemUIController);
		return faBaoFuMoPropertyItemUIController;
	}

	private GameObject GetOrCreateCareerIcon(int p1)
	{
		if (p1 < m_careerIcons.Count)
		{
			return m_careerIcons.get_Item(p1);
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_careerIconPrefab, m_careerIconRoot.transform);
		m_careerIcons.Add(gameObject);
		return gameObject;
	}

	private void UpdateData()
	{
		UpdateSlotData();
		UpdatePropertyData();
	}

	private void UpdateSlotData()
	{
		if (m_fabaoActor == null || m_fabaoActor._0024Fqd() == null)
		{
			m_slotDatas.Clear();
		}
		else
		{
			FaBaoUtility.GetFaBaoFuMoSlotDatas(m_fabaoActor._0024qOC(), m_slotDatas);
		}
	}

	private void UpdatePropertyData()
	{
		m_fabaoBufDatas.Clear();
		if (m_fabaoActor == null)
		{
			return;
		}
		int num = m_fabaoActor._0024qOC();
		foreach (KeyValuePair<int, ConfigDataFaBaoLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataFaBaoLevelInfo())
		{
			if (item.Value.FaBaoId != num || string.IsNullOrEmpty(ConfigDataUtils._0024Shb(item.Value.EnchantBufDescsStrKey)))
			{
				continue;
			}
			int num2 = m_fabaoBufDatas.FindIndex((FabaoBufUIData p1) => p1.enchantGroup == item.Value.EnchantGroup);
			if (num2 >= 0)
			{
				if (item.Value.Level < m_fabaoBufDatas.get_Item(num2).needFabaoLevel)
				{
					m_fabaoBufDatas.get_Item(num2).needFabaoLevel = item.Value.Level;
					m_fabaoBufDatas.get_Item(num2).buffIds = item.Value.EnchantBufIds;
					m_fabaoBufDatas.get_Item(num2).buffDescs = ConfigDataUtils._0024Shb(item.Value.EnchantBufDescsStrKey);
				}
			}
			else
			{
				FabaoBufUIData fabaoBufUIData = new FabaoBufUIData();
				m_fabaoBufDatas.Add(fabaoBufUIData);
				fabaoBufUIData.needFabaoLevel = item.Value.Level;
				fabaoBufUIData.enchantGroup = item.Value.EnchantGroup;
				fabaoBufUIData.buffIds = item.Value.EnchantBufIds;
				fabaoBufUIData.buffDescs = ConfigDataUtils._0024Shb(item.Value.EnchantBufDescsStrKey);
			}
		}
		m_fabaoBufDatas.Sort(BuffDataSorter);
	}

	private int BuffDataSorter(FabaoBufUIData p1, FabaoBufUIData p2)
	{
		if (p2 == null)
		{
			return -1;
		}
		if (p1 == null)
		{
			return 1;
		}
		return p1.needFabaoLevel - p2.needFabaoLevel;
	}

	private int GetPropertyArrayIndex(int p1)
	{
		for (int num = m_fabaoBufDatas.Count - 1; num >= 0; num--)
		{
			if (p1 >= m_fabaoBufDatas.get_Item(num).needFabaoLevel)
			{
				return num;
			}
		}
		return 0;
	}
}
