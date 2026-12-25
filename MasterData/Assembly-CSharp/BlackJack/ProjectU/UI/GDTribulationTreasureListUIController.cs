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

public class GDTribulationTreasureListUIController : UIControllerBase
{
	public Action<int> EventOnTreasureUse;

	private int m_entryId;

	private int m_selectCharId;

	private int m_selectTreasureId;

	private List<int> m_keys = new List<int>();

	private Dictionary<int, List<int>> m_treasureIds = new Dictionary<int, List<int>>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./FontGroup/LeftPart/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainButton;

	[AutoBind("./ListGroup/BookScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scroll;

	[AutoBind("./TopInfoGroup/Root/UnlockInfo/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_spPoint;

	[AutoBind("./TopInfoGroup/Root/UnlockInfo/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_spImage1;

	[AutoBind("./TopInfoGroup/Root/UnlockInfo1/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_spSpend;

	[AutoBind("./TopInfoGroup/Root/UnlockInfo1/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_spImage2;

	[AutoBind("./TopInfoGroup/Root/UnlockInfo", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_spPointBtn1;

	[AutoBind("./TopInfoGroup/Root/UnlockInfo1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_spPointBtn2;

	[AutoBind("./LeftGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_treasureIcon;

	[AutoBind("./LeftGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_treasureName;

	[AutoBind("./LeftGroup/ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_desc;

	[AutoBind("./LeftGroup/ButtonGroup/SoulButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_operateBtn;

	[AutoBind("./LeftGroup/ButtonGroup/SoulButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_operateState;

	[AutoBind("./LeftGroup/GoldGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_operatePrice;

	[AutoBind("./LeftGroup/GoldGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_spImage;

	[AutoBind("./Prefab", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_prefabParent;

	[AutoBind("./Prefab/MysteriousBookGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_groupPrefab;

	[AutoBind("./Prefab/BookItem", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemPrefab;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_operateBtn", OnTreasureUseBtnClick);
		m_desc.SetContentAutoData(new LinkClickAutoShowData(p1: false));
	}

	public UIProcess GetShowUIProcess()
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, "Show"));
	}

	public UIProcess GetCloseUIProcess()
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, "Close"));
	}

	public void UpdatePanel(int p1, int p2, bool p3)
	{
		m_entryId = p1;
		if (p3)
		{
			m_selectCharId = p2;
			m_selectTreasureId = 0;
			m_treasureIds.Clear();
			m_keys.Clear();
			int activityPassDay = GDTribulationSpUtil.GetActivityPassDay();
			ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1);
			List<int> list = ((configDataGDTribulationEntryInfo != null) ? configDataGDTribulationEntryInfo.TreasureIds : new List<int>());
			for (int i = 0; i < list.Count; i++)
			{
				ConfigDataGDTribulationTreasureInfo configDataGDTribulationTreasureInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationTreasureInfo(list.get_Item(i));
				if (configDataGDTribulationTreasureInfo != null && configDataGDTribulationTreasureInfo.Day <= activityPassDay)
				{
					int effectType = (int)configDataGDTribulationTreasureInfo.EffectType;
					if (!m_treasureIds.ContainsKey(effectType))
					{
						m_treasureIds.set_Item(effectType, new List<int>());
						m_keys.Add(effectType);
					}
					List<int> list2 = m_treasureIds.get_Item(effectType);
					if (!list2.Contains(configDataGDTribulationTreasureInfo.ID))
					{
						list2.Add(configDataGDTribulationTreasureInfo.ID);
					}
				}
			}
			foreach (KeyValuePair<int, List<int>> treasureId in m_treasureIds)
			{
				treasureId.Value.Sort();
			}
			m_keys.Sort();
		}
		UpdateTopSpCostInfo();
		UpdateTreasures();
		UpdateLeftPanel();
	}

	private void UpdateTopSpCostInfo()
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024zXd(m_entryId);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(gDTribulationEntryInfo.Config.SPItemID);
		if (configDataItemInfo != null && gDTribulationEntryInfo != null)
		{
			Image spImage = m_spImage1;
			Sprite sprite = (m_spImage2.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon));
			spImage.sprite = sprite;
			m_spPoint.text = GDTribulationSpUtil.GetSpCount(m_entryId).ToString();
			int sPCharacterCostPoint = GDTribulationSpUtil.GetSPCharacterCostPoint(m_entryId, m_selectCharId);
			m_spSpend.text = sPCharacterCostPoint.ToString();
		}
	}

	private void UpdateTreasures()
	{
		for (int i = 0; i < m_keys.Count; i++)
		{
			int num = m_keys.get_Item(i);
			if (i == 0 && m_selectTreasureId == 0)
			{
				m_selectTreasureId = m_treasureIds.get_Item(num).get_Item(0);
			}
			if (m_scroll.content.childCount <= i)
			{
				GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_groupPrefab.gameObject);
				GDTribulationTreasureGroupUIController gDTribulationTreasureGroupUIController = GameObjectUtility.AddControllerToGameObject<GDTribulationTreasureGroupUIController>(gameObject);
				gDTribulationTreasureGroupUIController.SetPrefab(m_itemPrefab.gameObject);
				gDTribulationTreasureGroupUIController.OnItemClick = OnTreasureItemClick;
				gameObject.transform.SetParent(m_scroll.content.transform, worldPositionStays: false);
			}
			m_scroll.content.GetChild(i).GetComponent<GDTribulationTreasureGroupUIController>().UpdateView(m_entryId, num, m_selectCharId, m_selectTreasureId, m_treasureIds.get_Item(num));
		}
	}

	private void UpdateLeftPanel()
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024zXd(m_entryId);
		ConfigDataGDTribulationTreasureInfo configDataGDTribulationTreasureInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationTreasureInfo(m_selectTreasureId);
		if (configDataGDTribulationTreasureInfo == null || gDTribulationEntryInfo == null)
		{
			return;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(gDTribulationEntryInfo.Config.SPItemID);
		m_spImage.sprite = ((configDataItemInfo != null) ? AssetUtility.GetSprite(configDataItemInfo.ItemIcon) : null);
		m_treasureIcon.sprite = AssetUtility.GetSprite(configDataGDTribulationTreasureInfo.Icon);
		m_treasureName.text = configDataGDTribulationTreasureInfo.TreasureName;
		m_desc.SetContentText(configDataGDTribulationTreasureInfo.TreasureDesc);
		bool flag = GDTribulationSpUtil.IsTreasureUnlock(m_selectTreasureId);
		bool flag2 = GDTribulationSpUtil.IsTreasureCareerRight(m_selectTreasureId, m_selectCharId);
		int num = gDTribulationEntryInfo._0024Cjb(m_selectTreasureId);
		bool flag3 = !flag || !flag2;
		m_operateBtn.interactable = !flag3;
		if (flag3)
		{
			m_operateState.SetToUIStateExtra("XieDaiGray");
			m_operatePrice.text = "0";
			return;
		}
		int num2 = GDTribulationSpUtil.GetSpCharacterInfo(m_entryId, m_selectCharId)?.TreasureIdEquiped ?? 0;
		ConfigDataGDTribulationTreasureInfo configDataGDTribulationTreasureInfo2 = ((num2 == 0) ? null : ConfigDataLoader.Instance.GetConfigDataGDTribulationTreasureInfo(num2));
		if (num == m_selectCharId)
		{
			m_operateState.SetToUIStateExtra("XieXia");
			m_operatePrice.text = UIUtility.AddColorTag("+" + configDataGDTribulationTreasureInfo.EquipNeedSp, "#00FF0C");
		}
		else if (num > 0)
		{
			m_operateState.SetToUIStateExtra("Replace");
			string text = (((configDataGDTribulationTreasureInfo2?.EquipNeedSp ?? 0) > 0) ? UIUtility.AddColorTag("+" + configDataGDTribulationTreasureInfo2.EquipNeedSp, "#00FF0C") : "0");
			m_operatePrice.text = text;
		}
		else
		{
			int num3 = ((configDataGDTribulationTreasureInfo2 == null) ? configDataGDTribulationTreasureInfo.EquipNeedSp : (configDataGDTribulationTreasureInfo.EquipNeedSp - configDataGDTribulationTreasureInfo2.EquipNeedSp));
			string text2 = ((num3 > 0) ? "-" : "+");
			text2 += Mathf.Abs(num3);
			m_operateState.SetToUIStateExtra("XieDai");
			m_operatePrice.text = UIUtility.AddColorTag(text2, (num3 > 0) ? "#FF000C" : "#00FF0C");
		}
	}

	private void OnTreasureItemClick(int p1, int p2)
	{
		m_selectTreasureId = p2;
		GDTribulationSpUtil.SetTreasureRedMap(m_entryId, p2);
		for (int i = 0; i < m_scroll.content.childCount; i++)
		{
			GDTribulationTreasureGroupUIController component = m_scroll.content.GetChild(i).GetComponent<GDTribulationTreasureGroupUIController>();
			if (null != component)
			{
				component.SelectTreasure(m_selectTreasureId);
			}
		}
		UpdateLeftPanel();
		UpdateTopSpCostInfo();
		if (!GDTribulationSpUtil.IsTreasureUnlock(p2) && EventOnTreasureUse != null)
		{
			EventOnTreasureUse(p2);
		}
		else if (!GDTribulationSpUtil.IsTreasureCareerRight(p2, m_selectCharId))
		{
			CommonUtility.ShowErrorCodeStringInfo(15269);
		}
	}

	private void OnTreasureUseBtnClick(UIControllerBase p1)
	{
		if (EventOnTreasureUse != null)
		{
			EventOnTreasureUse(m_selectTreasureId);
		}
	}
}
