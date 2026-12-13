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
		m_descItemPrefab.SetActiveSafely(_1: false);
		m_equipBgPrefab.SetActiveSafely(_1: false);
		m_equipIconPrefab.SetActiveSafely(_1: false);
	}

	public override void Clear()
	{
		base.Clear();
		m_fabaoActor = null;
		EventOnCharUnuseFaBao = null;
		EventOnCharUseFaBao = null;
	}

	public void RefreshView(FaBaoActor _1, int _1, int _1 = 0, CharacterDetailDataType _1 = CharacterDetailDataType.Normal)
	{
		m_fabaoActor = _1;
		m_charId = _1;
		m_charType = _1;
		m_slotId = _1;
		m_fabaoOption = GetFaBaoOption(_1, _1, _1);
		RefreshFaBaoName();
		RefreshFaBaoDesc();
		RefreshCareerLimit();
		RefreshBtns();
	}

	private void RefreshFaBaoName()
	{
		if (m_fabaoActor != null && m_fabaoActor._0024AKd() != null)
		{
			ConfigDataFaBaoInfo configDataFaBaoInfo = m_fabaoActor._0024AKd();
			m_iconImg.sprite = AssetUtility.GetSprite(configDataFaBaoInfo.SmallIcon);
			m_nameTxt.text = ConfigDataUtils._0024kGb(configDataFaBaoInfo.NameStrKey);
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
			FaBaoUtility.GetFaBaoFuMoCharWeaponBuffDatas(m_fabaoActor._0024vjC(), list);
		}
		int i = 0;
		if (list != null)
		{
			for (; i < list.Count; i++)
			{
				GameObject orCreateDescItem = GetOrCreateDescItem(i);
				orCreateDescItem.SetActiveSafely(_1: true);
				SetBuffDesc(orCreateDescItem, list.get_Item(i));
			}
		}
		for (; i < m_descItems.Count; i++)
		{
			m_descItems.get_Item(i).SetActiveSafely(_1: false);
		}
	}

	private GameObject GetOrCreateDescItem(int _1)
	{
		if (_1 < m_descItems.Count)
		{
			return m_descItems.get_Item(_1);
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_descItemPrefab, m_descListViewContent.transform);
		m_descItems.Add(gameObject);
		return gameObject;
	}

	private void SetBuffDesc(GameObject _1, string _1)
	{
		Text component = _1.transform.Find("Text").GetComponent<Text>();
		if (component != null)
		{
			component.text = _1;
		}
	}

	private void RefreshCareerLimit()
	{
		List<CareerType> list = null;
		if (m_fabaoActor != null && m_fabaoActor._0024AKd() != null)
		{
			list = m_fabaoActor._0024AKd().CareerTypes;
		}
		int i = 0;
		if (list != null)
		{
			for (; i < list.Count; i++)
			{
				GetOrCreateCareerBg(i).SetActiveSafely(_1: true);
				GameObject orCreateCareerIcon = GetOrCreateCareerIcon(i);
				SetCareerIcon(orCreateCareerIcon, list.get_Item(i));
				orCreateCareerIcon.SetActiveSafely(_1: true);
			}
		}
		for (int j = i; j < m_careerBgs.Count; j++)
		{
			m_careerBgs.get_Item(j).SetActiveSafely(_1: false);
		}
		for (int k = i; k < m_careerIcons.Count; k++)
		{
			m_careerIcons.get_Item(k).SetActiveSafely(_1: false);
		}
	}

	private GameObject GetOrCreateCareerBg(int _1)
	{
		if (_1 < m_careerBgs.Count)
		{
			return m_careerBgs.get_Item(_1);
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_equipBgPrefab, m_equipBgRoot.transform);
		m_careerBgs.Add(gameObject);
		return gameObject;
	}

	private GameObject GetOrCreateCareerIcon(int _1)
	{
		if (_1 < m_careerIcons.Count)
		{
			return m_careerIcons.get_Item(_1);
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_equipIconPrefab, m_equipIconRoot.transform);
		m_careerIcons.Add(gameObject);
		return gameObject;
	}

	private void SetCareerIcon(GameObject _1, CareerType _1)
	{
		Image component = _1.transform.Find("IconImage").GetComponent<Image>();
		if (component != null)
		{
			FaBaoUtility.SetCareerIcon(component, _1);
		}
	}

	private void RefreshBtns()
	{
		if (m_fabaoOption == FaBaoOption.None)
		{
			m_confirmBtn.SetActiveSafely(_1: false);
		}
		else if (m_fabaoOption == FaBaoOption.Use)
		{
			m_confirmBtn.SetActiveSafely(_1: true);
			IStaticActor staticActor = GameStaticVar.gamePlayer._0024ahD(m_charId);
			if (FaBaoUtility.IsFaBaoFuMoForCareerOk(m_fabaoActor._0024vjC(), staticActor))
			{
				m_confirmBtnStateCtrl.SetToUIStateExtra("Bluelue", true);
			}
			else
			{
				m_confirmBtnStateCtrl.SetToUIStateExtra("Gray", true);
			}
		}
		else
		{
			m_confirmBtn.SetActiveSafely(_1: true);
			m_confirmBtnStateCtrl.SetToUIStateExtra("Red", true);
		}
	}

	private void OnConfirmBtnClick(UIControllerBase _1)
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

	private FaBaoOption GetFaBaoOption(FaBaoActor _1, int _1 = 0, int _1 = 0)
	{
		if (_1 == null || _1._0024AKd() == null)
		{
			return FaBaoOption.None;
		}
		if (_1 <= 0)
		{
			if (_1 > 0 && _1.FaBaoEnchantSlotGetEnchantEx(_1) > 0)
			{
				return FaBaoOption.Unuse;
			}
			return FaBaoOption.None;
		}
		int charWeaponUsingFaBao = CustomizedCharacterUIUtility.GetCharWeaponUsingFaBao(m_charType, _1, out var _);
		if (charWeaponUsingFaBao > 0 && charWeaponUsingFaBao != _1._0024vjC())
		{
			return FaBaoOption.None;
		}
		int _3;
		if (_1 > 0)
		{
			int num = _1.FaBaoEnchantSlotGetEnchantEx(_1);
			if (num == _1)
			{
				return FaBaoOption.Unuse;
			}
			if (num != 0)
			{
				return FaBaoOption.Unuse;
			}
			if (charWeaponUsingFaBao <= 0 && _1._0024DKd(_1, out _3))
			{
				return FaBaoOption.Use;
			}
			return FaBaoOption.None;
		}
		int num2 = 0;
		ConfigDataFaBaoInfo configDataFaBaoInfo = _1._0024AKd();
		for (int i = 0; i < configDataFaBaoInfo.EnchantSlots.Count; i++)
		{
			int num3 = _1.FaBaoEnchantSlotGetEnchantEx(configDataFaBaoInfo.EnchantSlots.get_Item(i));
			if (num3 == _1)
			{
				return FaBaoOption.Unuse;
			}
			if (num2 == 0 && num3 == 0 && _1._0024DKd(configDataFaBaoInfo.EnchantSlots.get_Item(i), out _3))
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

	private int GetFaBaoFirstEmptySlot(FaBaoActor _1)
	{
		if (_1 == null || _1._0024AKd() == null)
		{
			return 0;
		}
		ConfigDataFaBaoInfo configDataFaBaoInfo = _1._0024AKd();
		for (int i = 0; i < configDataFaBaoInfo.EnchantSlots.Count; i++)
		{
			if (_1.FaBaoEnchantSlotGetEnchantEx(configDataFaBaoInfo.EnchantSlots.get_Item(i)) <= 0 && _1._0024DKd(configDataFaBaoInfo.EnchantSlots.get_Item(i), out var _))
			{
				return configDataFaBaoInfo.EnchantSlots.get_Item(i);
			}
		}
		return 0;
	}

	private int GetCharUsingFaBaoSlotId(FaBaoActor _1, int _1)
	{
		if (_1 == null || _1._0024AKd() == null)
		{
			return 0;
		}
		if (_1 == 0)
		{
			return 0;
		}
		ConfigDataFaBaoInfo configDataFaBaoInfo = _1._0024AKd();
		for (int i = 0; i < configDataFaBaoInfo.EnchantSlots.Count; i++)
		{
			if (_1.FaBaoEnchantSlotGetEnchantEx(configDataFaBaoInfo.EnchantSlots.get_Item(i)) == _1)
			{
				return configDataFaBaoInfo.EnchantSlots.get_Item(i);
			}
		}
		return 0;
	}
}
