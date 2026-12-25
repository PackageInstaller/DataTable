using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ComposeEnchantFliterUIController : UIControllerBase
{
	private EnchantmentResonanceInfoFliter m_infoFliter;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./Panel/Detail/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_toggleGroup;

	[AutoBind("./Panel/Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeBtn;

	[AutoBind("./Panel/Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_confirmButton;

	[AutoBind("./Panel/Detail/ToggleGroup/Rarity/All", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_rarityAll;

	[AutoBind("./Panel/Detail/ToggleGroup/Rarity/SSR", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_raritySsr;

	[AutoBind("./Panel/Detail/ToggleGroup/Rarity/SR", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_raritySr;

	[AutoBind("./Panel/Detail/ToggleGroup/Rarity/R", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_rarityR;

	[AutoBind("./Panel/Detail/ToggleGroup/Rarity/N", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_rarityN;

	[AutoBind("./Panel/Detail/ToggleGroup/Position/All", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_equiptAll;

	[AutoBind("./Panel/Detail/ToggleGroup/Position/Head", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_equiptHead;

	[AutoBind("./Panel/Detail/ToggleGroup/Position/Body", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_equiptBody;

	[AutoBind("./Panel/Detail/ToggleGroup/Position/Waist", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_equiptwaist;

	[AutoBind("./Panel/Detail/ToggleGroup/Position/Hand", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_equiptHand;

	[AutoBind("./Panel/Detail/ToggleGroup/Formula/All", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_receiptAll;

	[AutoBind("./Panel/Detail/ToggleGroup/Formula/Formula", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_receiptHas;

	[AutoBind("./Panel/Detail/ToggleGroup/Formula/Material", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_receiptMat;

	[AutoBind("./Panel/Detail/ToggleGroup/Formula/NoFormula", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_receiptNo;

	public event Action<EnchantmentResonanceInfoFliter> EventOnConfrim;

	public void UpdateView(EnchantmentResonanceInfoFliter p1)
	{
		m_infoFliter = p1;
		m_panelStateCtrl.SetToUIStateExtra("Show");
		UpdateAllBtnState();
	}

	private void UpdateAllBtnState()
	{
		CommonUIStateController[] componentsInChildren = m_toggleGroup.GetComponentsInChildren<CommonUIStateController>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].SetToUIStateExtra("Unselect");
		}
		if (m_infoFliter.m_rarityAll)
		{
			SetSingleBtnState(m_rarityAll, m_infoFliter.m_rarityAll);
		}
		else
		{
			SetSingleBtnState(m_raritySsr, m_infoFliter.m_raritySSR);
			SetSingleBtnState(m_raritySr, m_infoFliter.m_raritySR);
			SetSingleBtnState(m_rarityR, m_infoFliter.m_rarityR);
			SetSingleBtnState(m_rarityN, m_infoFliter.m_rarityN);
		}
		if (m_infoFliter.m_characterEquipAll)
		{
			SetSingleBtnState(m_equiptAll, m_infoFliter.m_characterEquipAll);
		}
		else
		{
			SetSingleBtnState(m_equiptHead, m_infoFliter.m_characterCuirass);
			SetSingleBtnState(m_equiptBody, m_infoFliter.m_characterHelmet);
			SetSingleBtnState(m_equiptwaist, m_infoFliter.m_characterHangings);
			SetSingleBtnState(m_equiptHand, m_infoFliter.m_characterUtensil);
		}
		if (m_infoFliter.m_allRecipeInfo)
		{
			SetSingleBtnState(m_receiptAll, m_infoFliter.m_allRecipeInfo);
			return;
		}
		SetSingleBtnState(m_receiptMat, m_infoFliter.m_recipeMatEnough);
		SetSingleBtnState(m_receiptHas, m_infoFliter.m_hasRecipe);
		SetSingleBtnState(m_receiptNo, m_infoFliter.m_noReceipe);
	}

	private void SetSingleBtnState(Button p1, bool p2)
	{
		CommonUIStateController component = p1.GetComponent<CommonUIStateController>();
		if ((bool)component)
		{
			component.SetToUIStateExtra(p2 ? "Select" : "Unselect", p2: true);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_rarityAll.onClick.AddListener(() =>
		{
			SeRarity(p1: true, Rarity.Rarity_None);
		});
		m_raritySsr.onClick.AddListener(() =>
		{
			SeRarity(p1: false, Rarity.Rarity_SSR);
		});
		m_raritySr.onClick.AddListener(() =>
		{
			SeRarity(p1: false, Rarity.Rarity_SR);
		});
		m_rarityR.onClick.AddListener(() =>
		{
			SeRarity(p1: false, Rarity.Rarity_R);
		});
		m_rarityN.onClick.AddListener(() =>
		{
			SeRarity(p1: false, Rarity.Rarity_N);
		});
		m_equiptAll.onClick.AddListener(() =>
		{
			SetEquiptType(p1: true, CharacterEquipType.CharacterEquipType_Cuirass);
		});
		m_equiptHead.onClick.AddListener(() =>
		{
			SetEquiptType(p1: false, CharacterEquipType.CharacterEquipType_Cuirass);
		});
		m_equiptBody.onClick.AddListener(() =>
		{
			SetEquiptType(p1: false, CharacterEquipType.CharacterEquipType_Helmet);
		});
		m_equiptwaist.onClick.AddListener(() =>
		{
			SetEquiptType(p1: false, CharacterEquipType.CharacterEquipType_Hangings);
		});
		m_equiptHand.onClick.AddListener(() =>
		{
			SetEquiptType(p1: false, CharacterEquipType.CharacterEquipType_Utensil);
		});
		m_receiptAll.onClick.AddListener(OnReceiptAll);
		m_receiptMat.onClick.AddListener(OnReceiptMatEnough);
		m_receiptHas.onClick.AddListener(OnReceiptHas);
		m_receiptNo.onClick.AddListener(OnReceiptNo);
		m_closeBtn.onClick.AddListener(OnCloeCb);
		m_confirmButton.onClick.AddListener(OnConfirmCb);
	}

	private void SeRarity(bool p1, Rarity p2)
	{
		if (p1)
		{
			m_infoFliter.m_rarityAll = true;
			m_infoFliter.m_raritySSR = false;
			m_infoFliter.m_raritySR = false;
			m_infoFliter.m_rarityR = false;
			m_infoFliter.m_rarityN = false;
		}
		else
		{
			m_infoFliter.m_rarityAll = false;
			switch (p2)
			{
			case Rarity.Rarity_SSR:
				m_infoFliter.m_raritySSR = !m_infoFliter.m_raritySSR;
				break;
			case Rarity.Rarity_SR:
				m_infoFliter.m_raritySR = !m_infoFliter.m_raritySR;
				break;
			case Rarity.Rarity_R:
				m_infoFliter.m_rarityR = !m_infoFliter.m_rarityR;
				break;
			case Rarity.Rarity_N:
				m_infoFliter.m_rarityN = !m_infoFliter.m_rarityN;
				break;
			}
			if (!m_infoFliter.m_raritySSR && !m_infoFliter.m_raritySR && !m_infoFliter.m_rarityR && !m_infoFliter.m_rarityN)
			{
				m_infoFliter.m_rarityAll = true;
			}
		}
		UpdateAllBtnState();
	}

	private void SetEquiptType(bool p1, CharacterEquipType p2)
	{
		if (p1)
		{
			m_infoFliter.m_characterEquipAll = true;
			m_infoFliter.m_characterCuirass = false;
			m_infoFliter.m_characterHelmet = false;
			m_infoFliter.m_characterHangings = false;
			m_infoFliter.m_characterUtensil = false;
		}
		else
		{
			m_infoFliter.m_characterEquipAll = false;
			switch (p2)
			{
			case CharacterEquipType.CharacterEquipType_Cuirass:
				m_infoFliter.m_characterCuirass = !m_infoFliter.m_characterCuirass;
				break;
			case CharacterEquipType.CharacterEquipType_Helmet:
				m_infoFliter.m_characterHelmet = !m_infoFliter.m_characterHelmet;
				break;
			case CharacterEquipType.CharacterEquipType_Hangings:
				m_infoFliter.m_characterHangings = !m_infoFliter.m_characterHangings;
				break;
			case CharacterEquipType.CharacterEquipType_Utensil:
				m_infoFliter.m_characterUtensil = !m_infoFliter.m_characterUtensil;
				break;
			}
			if (!m_infoFliter.m_characterCuirass && !m_infoFliter.m_characterHelmet && !m_infoFliter.m_characterHangings && !m_infoFliter.m_characterUtensil)
			{
				m_infoFliter.m_characterEquipAll = true;
			}
		}
		UpdateAllBtnState();
	}

	private void OnReceiptAll()
	{
		m_infoFliter.m_allRecipeInfo = true;
		m_infoFliter.m_recipeMatEnough = false;
		m_infoFliter.m_hasRecipe = false;
		m_infoFliter.m_noReceipe = false;
		UpdateAllBtnState();
	}

	private void OnReceiptMatEnough()
	{
		m_infoFliter.m_allRecipeInfo = false;
		m_infoFliter.m_hasRecipe = true;
		m_infoFliter.m_recipeMatEnough = true;
		m_infoFliter.m_noReceipe = false;
		UpdateAllBtnState();
	}

	private void OnReceiptHas()
	{
		m_infoFliter.m_allRecipeInfo = false;
		m_infoFliter.m_noReceipe = false;
		m_infoFliter.m_hasRecipe = true;
		UpdateAllBtnState();
	}

	private void OnReceiptNo()
	{
		m_infoFliter.m_allRecipeInfo = false;
		m_infoFliter.m_hasRecipe = false;
		m_infoFliter.m_recipeMatEnough = false;
		m_infoFliter.m_noReceipe = true;
		UpdateAllBtnState();
	}

	private void OnCloeCb()
	{
		ClosePanel();
	}

	private void ClosePanel()
	{
		m_panelStateCtrl.SetToUIStateExtra("Close");
		m_panelStateCtrl.SetActiveSafely(p2: false);
	}

	private void OnConfirmCb()
	{
		ClosePanel();
		if (EventOnConfrim != null)
		{
			EventOnConfrim(m_infoFliter);
		}
	}
}
