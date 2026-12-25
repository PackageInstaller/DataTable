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

public class CharacterWeaponFaBaoTipUIController : UIControllerBase
{
	public enum FaBaoOption
	{
		None,
		Use,
		Unuse
	}

	public Action<int, FaBaoActor, int> EventOnCharUseFaBao;

	public Action<int, FaBaoActor, int> EventOnCharUnuseFaBao;

	private int m_charId;

	private CharacterDetailDataType m_charType;

	private int m_slotId;

	private FaBaoActor m_fabaoActor;

	private FaBaoOption m_fabaoOption;

	private List<GameObject> m_descItems = new List<GameObject>(3);

	private List<GameObject> m_careerBgs = new List<GameObject>(4);

	private List<GameObject> m_careerIcons = new List<GameObject>(4);

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./Detail/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameTxt;

	[AutoBind("./Detail/IconGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImg;

	[AutoBind("./Detail/EquipGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_equipGroup;

	[AutoBind("./Detail/EquipGroup/LimitGroup/BGImages", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_equipBgRoot;

	[AutoBind("./Detail/EquipGroup/LimitGroup/BGImages/PatterImage1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_equipBgPrefab;

	[AutoBind("./Detail/EquipGroup/LimitGroup/IconGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_equipIconRoot;

	[AutoBind("./Detail/EquipGroup/LimitGroup/IconGroup/JobImage1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_equipIconPrefab;

	[AutoBind("./Detail/TextDetail", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_descListView;

	[AutoBind("./Detail/TextDetail/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_descListViewContent;

	[AutoBind("./Detail/TextDetail/Viewport/Content/TextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_descItemPrefab;

	[AutoBind("./Detail/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_btnGroup;

	[AutoBind("./Detail/ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmBtn;

	[AutoBind("./Detail/ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_confirmBtnStateCtrl;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_confirmBtn", OnConfirmBtnClick);
		m_descItemPrefab.SetActiveSafely(p2: false);
		m_equipBgPrefab.SetActiveSafely(p2: false);
		m_equipIconPrefab.SetActiveSafely(p2: false);
	}

	public override void Clear()
	{
		base.Clear();
		m_fabaoActor = null;
		EventOnCharUnuseFaBao = null;
		EventOnCharUseFaBao = null;
	}

	public void RefreshView(FaBaoActor p1, int p2, int p3 = 0, CharacterDetailDataType p4 = CharacterDetailDataType.Normal)
	{
		m_fabaoActor = p1;
		m_charId = p2;
		m_charType = p4;
		m_slotId = p3;
		m_fabaoOption = GetFaBaoOption(p1, p2, p3);
		RefreshFaBaoName();
		RefreshFaBaoDesc();
		RefreshCareerLimit();
		RefreshBtns();
	}

	private void RefreshFaBaoName()
	{
		if (m_fabaoActor != null && m_fabaoActor._0024Fqd() != null)
		{
			ConfigDataFaBaoInfo configDataFaBaoInfo = m_fabaoActor._0024Fqd();
			m_iconImg.sprite = AssetUtility.GetSprite(configDataFaBaoInfo.SmallIcon);
			m_nameTxt.text = ConfigDataUtils._0024Shb(configDataFaBaoInfo.NameStrKey);
		}
		else
		{
			m_iconImg.sprite = null;
			m_nameTxt.text = string.Empty;
		}
	}

	private void RefreshFaBaoDesc()
	{
		List<string> list = null;
		if (m_fabaoActor != null)
		{
			list = new List<string>(3);
			FaBaoUtility.GetFaBaoFuMoCharWeaponBuffDatas(m_fabaoActor._0024qOC(), list);
		}
		int i = 0;
		if (list != null)
		{
			for (; i < list.Count; i++)
			{
				GameObject orCreateDescItem = GetOrCreateDescItem(i);
				orCreateDescItem.SetActiveSafely(p2: true);
				SetBuffDesc(orCreateDescItem, list.get_Item(i));
			}
		}
		for (; i < m_descItems.Count; i++)
		{
			m_descItems.get_Item(i).SetActiveSafely(p2: false);
		}
	}

	private GameObject GetOrCreateDescItem(int p1)
	{
		if (p1 < m_descItems.Count)
		{
			return m_descItems.get_Item(p1);
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_descItemPrefab, m_descListViewContent.transform);
		m_descItems.Add(gameObject);
		return gameObject;
	}

	private void SetBuffDesc(GameObject p1, string p2)
	{
		Text component = p1.transform.Find("Text").GetComponent<Text>();
		if (component != null)
		{
			component.text = p2;
		}
	}

	private void RefreshCareerLimit()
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
				GetOrCreateCareerBg(i).SetActiveSafely(p2: true);
				GameObject orCreateCareerIcon = GetOrCreateCareerIcon(i);
				SetCareerIcon(orCreateCareerIcon, list.get_Item(i));
				orCreateCareerIcon.SetActiveSafely(p2: true);
			}
		}
		for (int j = i; j < m_careerBgs.Count; j++)
		{
			m_careerBgs.get_Item(j).SetActiveSafely(p2: false);
		}
		for (int k = i; k < m_careerIcons.Count; k++)
		{
			m_careerIcons.get_Item(k).SetActiveSafely(p2: false);
		}
	}

	private GameObject GetOrCreateCareerBg(int p1)
	{
		if (p1 < m_careerBgs.Count)
		{
			return m_careerBgs.get_Item(p1);
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_equipBgPrefab, m_equipBgRoot.transform);
		m_careerBgs.Add(gameObject);
		return gameObject;
	}

	private GameObject GetOrCreateCareerIcon(int p1)
	{
		if (p1 < m_careerIcons.Count)
		{
			return m_careerIcons.get_Item(p1);
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_equipIconPrefab, m_equipIconRoot.transform);
		m_careerIcons.Add(gameObject);
		return gameObject;
	}

	private void SetCareerIcon(GameObject p1, CareerType p2)
	{
		Image component = p1.transform.Find("IconImage").GetComponent<Image>();
		if (component != null)
		{
			FaBaoUtility.SetCareerIcon(component, p2);
		}
	}

	private void RefreshBtns()
	{
		if (m_fabaoOption == FaBaoOption.None)
		{
			m_confirmBtn.SetActiveSafely(p2: false);
		}
		else if (m_fabaoOption == FaBaoOption.Use)
		{
			m_confirmBtn.SetActiveSafely(p2: true);
			IStaticActor p = GameStaticVar.gamePlayer._0024snD(m_charId);
			if (FaBaoUtility.IsFaBaoFuMoForCareerOk(m_fabaoActor._0024qOC(), p))
			{
				m_confirmBtnStateCtrl.SetToUIStateExtra("Bluelue", p2: true);
			}
			else
			{
				m_confirmBtnStateCtrl.SetToUIStateExtra("Gray", p2: true);
			}
		}
		else
		{
			m_confirmBtn.SetActiveSafely(p2: true);
			m_confirmBtnStateCtrl.SetToUIStateExtra("Red", p2: true);
		}
	}

	private void OnConfirmBtnClick(UIControllerBase p1)
	{
		if (m_fabaoOption == FaBaoOption.Use)
		{
			if (EventOnCharUseFaBao != null)
			{
				if (m_slotId > 0)
				{
					EventOnCharUseFaBao(m_charId, m_fabaoActor, m_slotId);
				}
				else
				{
					EventOnCharUseFaBao(m_charId, m_fabaoActor, GetFaBaoFirstEmptySlot(m_fabaoActor));
				}
			}
		}
		else if (m_fabaoOption == FaBaoOption.Unuse)
		{
			if (EventOnCharUnuseFaBao != null)
			{
				if (m_slotId > 0)
				{
					EventOnCharUnuseFaBao(m_charId, m_fabaoActor, m_slotId);
				}
				else
				{
					EventOnCharUnuseFaBao(m_charId, m_fabaoActor, GetCharUsingFaBaoSlotId(m_fabaoActor, m_charId));
				}
			}
		}
		else
		{
			RefreshBtns();
		}
	}

	private FaBaoOption GetFaBaoOption(FaBaoActor p1, int p2 = 0, int p3 = 0)
	{
		if (p1 == null || p1._0024Fqd() == null)
		{
			return FaBaoOption.None;
		}
		if (p2 <= 0)
		{
			if (p3 > 0 && p1.FaBaoEnchantSlotGetEnchantEx(p3) > 0)
			{
				return FaBaoOption.Unuse;
			}
			return FaBaoOption.None;
		}
		int charWeaponUsingFaBao = CustomizedCharacterUIUtility.GetCharWeaponUsingFaBao(m_charType, p2, out var _);
		if (charWeaponUsingFaBao > 0 && charWeaponUsingFaBao != p1._0024qOC())
		{
			return FaBaoOption.None;
		}
		int p5;
		if (p3 > 0)
		{
			int num = p1.FaBaoEnchantSlotGetEnchantEx(p3);
			if (num == p2)
			{
				return FaBaoOption.Unuse;
			}
			if (num != 0)
			{
				return FaBaoOption.Unuse;
			}
			if (charWeaponUsingFaBao <= 0 && p1._0024Iqd(p3, out p5))
			{
				return FaBaoOption.Use;
			}
			return FaBaoOption.None;
		}
		int num2 = 0;
		ConfigDataFaBaoInfo configDataFaBaoInfo = p1._0024Fqd();
		for (int i = 0; i < configDataFaBaoInfo.EnchantSlots.Count; i++)
		{
			int num3 = p1.FaBaoEnchantSlotGetEnchantEx(configDataFaBaoInfo.EnchantSlots.get_Item(i));
			if (num3 == p2)
			{
				return FaBaoOption.Unuse;
			}
			if (num2 == 0 && num3 == 0 && p1._0024Iqd(configDataFaBaoInfo.EnchantSlots.get_Item(i), out p5))
			{
				num2 = configDataFaBaoInfo.EnchantSlots.get_Item(i);
			}
		}
		if (num2 > 0)
		{
			return FaBaoOption.Use;
		}
		return FaBaoOption.None;
	}

	private int GetFaBaoFirstEmptySlot(FaBaoActor p1)
	{
		if (p1 == null || p1._0024Fqd() == null)
		{
			return 0;
		}
		ConfigDataFaBaoInfo configDataFaBaoInfo = p1._0024Fqd();
		for (int i = 0; i < configDataFaBaoInfo.EnchantSlots.Count; i++)
		{
			if (p1.FaBaoEnchantSlotGetEnchantEx(configDataFaBaoInfo.EnchantSlots.get_Item(i)) <= 0 && p1._0024Iqd(configDataFaBaoInfo.EnchantSlots.get_Item(i), out var _))
			{
				return configDataFaBaoInfo.EnchantSlots.get_Item(i);
			}
		}
		return 0;
	}

	private int GetCharUsingFaBaoSlotId(FaBaoActor p1, int p2)
	{
		if (p1 == null || p1._0024Fqd() == null)
		{
			return 0;
		}
		if (p2 == 0)
		{
			return 0;
		}
		ConfigDataFaBaoInfo configDataFaBaoInfo = p1._0024Fqd();
		for (int i = 0; i < configDataFaBaoInfo.EnchantSlots.Count; i++)
		{
			if (p1.FaBaoEnchantSlotGetEnchantEx(configDataFaBaoInfo.EnchantSlots.get_Item(i)) == p2)
			{
				return configDataFaBaoInfo.EnchantSlots.get_Item(i);
			}
		}
		return 0;
	}
}
