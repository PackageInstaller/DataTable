using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common.Components.Base;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class LianYaoOrderItemUI : UIControllerBase
{
	public RefineDemonOrder m_order;

	public DemonRefiningFurnace m_furnace;

	public List<Image> m_gemUIs = new List<Image>();

	public bool m_isInFurnace;

	public CommonUIStateController m_mainUiState;

	[AutoBind("./Progress", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_progressObj;

	[AutoBind("./Progress/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progressBar;

	[AutoBind("./DubleText", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_dubleText;

	[AutoBind("./SpecialText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_specialText;

	[AutoBind("./BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bGImage;

	[AutoBind("./IconGroup/HeadIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_demonImage;

	[AutoBind("./IconGroup/FrameImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_weaponImage;

	[AutoBind("./IconGroup/Icon1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_gem1;

	[AutoBind("./IconGroup/Icon2", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_gem2;

	[AutoBind("./IconGroup/Icon3", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_gem3;

	[AutoBind("./ShowState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_showState;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mainUiState = GetComponent<CommonUIStateController>();
		m_gemUIs.Add(m_gem1);
		m_gemUIs.Add(m_gem2);
		m_gemUIs.Add(m_gem3);
	}

	public void SetOrderData(RefineDemonOrder _1)
	{
		m_order = _1;
		m_furnace = null;
		m_isInFurnace = false;
		m_mainUiState.SetToUIStateExtra("Normal", true);
		m_mainUiState.SetToUIStateExtra("Warning", true);
		m_mainUiState.SetToUIStateExtra("Normal", true);
	}

	public void SetFurnaceItemData(DemonRefiningFurnace _1)
	{
		m_furnace = _1;
		m_order = null;
		m_isInFurnace = true;
		m_mainUiState.SetToUIStateExtra("Normal", true);
		m_mainUiState.SetToUIStateExtra("Warning", true);
		m_mainUiState.SetToUIStateExtra("Normal", true);
	}

	public void RefreshUI()
	{
		if (m_isInFurnace)
		{
			RefreshUiInFurnace();
		}
		else
		{
			RefreshUIInOrderList();
		}
	}

	public void PlayShowAnim()
	{
		m_showState.SetToUIStateExtra("Show");
	}

	private void RefreshUIInOrderList()
	{
		m_progressObj.SetActiveSafely(_1: true);
		m_dubleText.SetActiveSafely(m_order.m_isBonusOrder);
		m_specialText.SetActiveSafely(m_order.m_isConditionalOrder);
		m_bGImage.SetActiveSafely(_1: true);
		m_weaponImage.SetActiveSafely(_1: true);
		m_weaponImage.sprite = LianYaoHelper.GetMatIconById(m_order.m_requiredWeaponId);
		m_demonImage.SetActiveSafely(_1: true);
		m_demonImage.sprite = LianYaoHelper.GetMatIconById(m_order.m_requiredDemonId);
		for (int i = 0; i < m_gemUIs.Count; i++)
		{
			if (i < m_order.m_requiredGemIds.Count)
			{
				m_gemUIs.get_Item(i).SetActiveSafely(_1: true);
				m_gemUIs.get_Item(i).sprite = LianYaoHelper.GetMatIconById(m_order.m_requiredGemIds.get_Item(i));
			}
			else
			{
				m_gemUIs.get_Item(i).SetActiveSafely(_1: false);
			}
		}
	}

	private void RefreshUiInFurnace()
	{
		m_progressObj.SetActiveSafely(_1: false);
		m_dubleText.SetActiveSafely(_1: false);
		m_specialText.SetActiveSafely(_1: false);
		bool flag = m_furnace._0024XRc();
		m_bGImage.SetActiveSafely(!flag);
		m_weaponImage.SetActiveSafely(m_furnace.m_weaponId != 0);
		if (m_furnace.m_weaponId != 0)
		{
			m_weaponImage.sprite = LianYaoHelper.GetMatIconById(m_furnace.m_weaponId);
		}
		m_demonImage.SetActiveSafely(m_furnace.m_demonId != 0);
		if (m_furnace.m_demonId != 0)
		{
			m_demonImage.sprite = LianYaoHelper.GetMatIconById(m_furnace.m_demonId);
		}
		for (int i = 0; i < m_gemUIs.Count; i++)
		{
			if (i < m_furnace.m_gemIds.Count)
			{
				m_gemUIs.get_Item(i).SetActiveSafely(_1: true);
				m_gemUIs.get_Item(i).sprite = LianYaoHelper.GetMatIconById(m_furnace.m_gemIds.get_Item(i));
			}
			else
			{
				m_gemUIs.get_Item(i).SetActiveSafely(_1: false);
			}
		}
	}

	public void RefreshOrderProgressUI()
	{
		if (m_isInFurnace)
		{
			Debug.LogError("不是订单列表item");
			return;
		}
		m_progressObj.SetActiveSafely(_1: true);
		m_progressBar.fillAmount = Mathf.Clamp01(m_order._0024Rsc());
		switch (m_order._0024Ssc())
		{
		case 1:
			m_mainUiState.SetToUIStateExtra("Green", false, false);
			break;
		case 2:
			m_mainUiState.SetToUIStateExtra("Normal", false, false);
			break;
		default:
			m_mainUiState.SetToUIStateExtra("Warning", false, false);
			break;
		}
	}
}
