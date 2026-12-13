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

public class GDTribulationSpListUIController : UIControllerBase
{
	private int m_entryId;

	private ConfigDataItemInfo m_itemCnf;

	private List<int> m_characterIds = new List<int>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainButton;

	[AutoBind("./PlayerCurrency/Currency", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_currencyBtn;

	[AutoBind("./PlayerCurrency/Currency/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_currencyIcon;

	[AutoBind("./PlayerCurrency/Currency/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_currencyTxt;

	[AutoBind("./DetailGroup/Detail/ScrollViewPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GDTribulationSpScrollRect m_scroll;

	[AutoBind("./Prefab/HeroItem", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_prefab;

	public event Action<ItemType, int> EventOnOpenItemGetPathTask;

	public event Action<int> EventOnCharClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_currencyBtn", OnCurrencyBtnClick);
	}

	public UIProcess GetShowUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, "Show"));
	}

	public UIProcess GetCloseUIProcess()
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, "Close"));
	}

	public void UpdatePanel(int _1, bool _1)
	{
		m_entryId = _1;
		if (_1)
		{
			m_characterIds.Clear();
			ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1);
			m_itemCnf = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataGDTribulationEntryInfo.SPItemID);
			SetCurrencyImage(m_currencyIcon);
			int showCharacterCount = GDTribulationSpUtil.GetShowCharacterCount(m_entryId);
			for (int i = 0; i < showCharacterCount; i++)
			{
				int item = configDataGDTribulationEntryInfo.SPCharSetupCfg.SPCharIds.get_Item(i);
				m_characterIds.Add(item);
			}
			int showEmptyCount = GDTribulationSpUtil.GetShowEmptyCount(m_entryId);
			for (int j = 0; j < showEmptyCount; j++)
			{
				m_characterIds.Add(0);
			}
		}
		BagItem bagItem = GameStaticVar.gamePlayer._0024KcD<BagItem>(m_itemCnf.ItemType, m_itemCnf.ID);
		m_currencyTxt.SetTextSafely((bagItem != null) ? bagItem.m_count.ToString() : "0");
		HorizontalLayoutGroup component = m_scroll.content.GetComponent<HorizontalLayoutGroup>();
		float num = 0f;
		for (int k = 0; k < m_characterIds.Count; k++)
		{
			GDTribulationSpListItemUIController gDTribulationSpListItemUIController = ((m_scroll.content.childCount > k) ? m_scroll.content.GetChild(k).GetComponent<GDTribulationSpListItemUIController>() : null);
			if (null == gDTribulationSpListItemUIController)
			{
				GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_prefab.gameObject);
				gameObject.transform.SetParent(m_scroll.content.transform, worldPositionStays: false);
				gDTribulationSpListItemUIController = GameObjectUtility.AddControllerToGameObject<GDTribulationSpListItemUIController>(gameObject);
				gDTribulationSpListItemUIController.SetButtonClickListener("m_button", OnCharItemClick);
				gDTribulationSpListItemUIController.SetButtonClickListener("m_currencyBtn", OnCurrencyBtnClick);
				SetCurrencyImage(gDTribulationSpListItemUIController.m_currencyIcon);
			}
			int num2 = m_characterIds.get_Item(k);
			gDTribulationSpListItemUIController.UpdateChar(m_entryId, num2);
			if (num2 == 0)
			{
				num += gDTribulationSpListItemUIController.GetComponent<RectTransform>().rect.width;
				num += component.spacing;
			}
		}
		if (num > float.Epsilon)
		{
			num += (float)component.padding.right;
			num -= component.spacing;
			num = Mathf.Max(0f, num);
		}
		m_scroll.EmptyItemTotalWidth = num;
	}

	public void DestroyPainting()
	{
		for (int i = 0; i < m_scroll.content.childCount; i++)
		{
			GDTribulationSpListItemUIController component = m_scroll.content.GetChild(i).GetComponent<GDTribulationSpListItemUIController>();
			if (null != component)
			{
				component.DestroyPainting();
			}
		}
	}

	private void OnCharItemClick(UIControllerBase _1)
	{
		GDTribulationSpListItemUIController gDTribulationSpListItemUIController = _1 as GDTribulationSpListItemUIController;
		GDTribulationSpUtil.SetCharRedMap(m_entryId, gDTribulationSpListItemUIController.CharId);
		gDTribulationSpListItemUIController.UpdateNew();
		if (EventOnCharClick != null)
		{
			EventOnCharClick(gDTribulationSpListItemUIController.CharId);
		}
	}

	private void OnCurrencyBtnClick(UIControllerBase _1)
	{
		if (EventOnOpenItemGetPathTask != null && m_itemCnf != null)
		{
			EventOnOpenItemGetPathTask(m_itemCnf.ItemType, m_itemCnf.ID);
		}
	}

	private void SetCurrencyImage(Image _1)
	{
		if (m_itemCnf != null && null != _1)
		{
			_1.sprite = AssetUtility.GetSprite(m_itemCnf.ItemIcon);
		}
	}
}
