using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.DataStruct;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulFilterItemCtrl : UIControllerBase, IPointerClickHandler, IEventSystemHandler
{
	private List<ConfigDataSoulSuhunMaterialReplaceInfo> m_replaceItems;

	private List<int> m_templateIds = new List<int>(3);

	private SoulFilterSuHunReplateItemCtrl m_replaceItemCtrl1;

	private SoulFilterSuHunReplateItemCtrl m_replaceItemCtrl2;

	public Action<ConfigDataSoulSuitInfo> onsel;

	public Action<ConfigDataSoulSuitInfo> onWatch;

	public ConfigDataSoulSuitInfo Cfg;

	public int m_iCount;

	public bool IsCount0Clickable;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_state;

	[AutoBind("./SoulItem/ItemIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgItem;

	[AutoBind("./SoulItem/SoulLightImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_matImg;

	[AutoBind("./SoulItem", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemstate;

	[AutoBind("./DescGroup/InfoItem1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_suitTxt1;

	[AutoBind("./DescGroup/InfoItem2/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_suitTxt2;

	[AutoBind("./CountGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_CountTxt;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_NameTxt;

	[AutoBind("./ChooseGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_preChooseImg;

	[AutoBind("./ChooseBlueGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_chooseImg;

	[AutoBind("./MaterialsGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_suHunGroup;

	[AutoBind("./MaterialsGroup/CostGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_suHunReplace1;

	[AutoBind("./MaterialsGroup/CostGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_suHunReplace2;

	[AutoBind("./WatchButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_watchButton;

	public float Height
	{
		get
		{
			LayoutElement component = GetComponent<LayoutElement>();
			if (component != null && component.preferredHeight > 0f)
			{
				return component.preferredHeight;
			}
			return (transform as RectTransform).rect.height;
		}
	}

	public void OnPointerClick(PointerEventData _1)
	{
		if ((m_iCount != 0 || IsCount0Clickable) && onsel != null)
		{
			onsel(Cfg);
		}
	}

	public void Show(WeaponInfo _1, ConfigDataSoulSuitInfo _1, List<SoulItemInfo> _1)
	{
		m_NameTxt.text = ConfigDataUtils._0024kGb(_1.NameStrKey);
		m_suitTxt1.text = ConfigDataUtils._0024kGb(_1.TweDesStrKey);
		m_suitTxt2.text = ConfigDataUtils._0024kGb(_1.ThreeDesStrKey);
		m_imgItem.sprite = AssetUtility.GetAsset<Sprite>(_1.Icon);
		m_suHunGroup.SetActiveSafely(_1: false);
		m_templateIds.Clear();
		_ = GameManager.Instance.PlayerContext;
		m_iCount = 0;
		if (_1 != null)
		{
			foreach (SoulItemInfo item in _1)
			{
				if (SoulItemListFilterController.IsMatchSoulName(item, _1))
				{
					if (!m_templateIds.Contains(item.Config.BaseTemplateId))
					{
						m_templateIds.Add(item.Config.BaseTemplateId);
					}
					m_iCount++;
				}
			}
		}
		m_CountTxt.text = m_iCount.ToString();
		Cfg = _1;
		if (m_iCount == 0)
		{
			m_state.SetToUIStateExtra("Grey");
		}
		else
		{
			m_state.SetToUIStateExtra("Normal");
		}
		m_matImg.SetActiveSafely(_1: false);
		if (_1 != null)
		{
			switch (SoulUIUtil.GetSoulItemState(_1, _1))
			{
			case SoulUIUtil.SoulsItemState.Tong:
				m_itemstate.SetToUIStateExtra("Tong");
				break;
			case SoulUIUtil.SoulsItemState.Recommend:
				m_itemstate.SetToUIStateExtra("Jian");
				break;
			default:
				m_itemstate.SetToUIStateExtra("Normal");
				break;
			}
		}
	}

	public void Select(bool _1, bool _1)
	{
		m_preChooseImg.SetActiveSafely(_1);
		m_chooseImg.SetActiveSafely(_1);
	}

	public void ShowSuhunReplaceMaterial()
	{
		if (m_templateIds.Count < 1)
		{
			return;
		}
		if (m_replaceItems == null)
		{
			m_replaceItems = new List<ConfigDataSoulSuhunMaterialReplaceInfo>();
		}
		m_replaceItems.Clear();
		foreach (int templateId in m_templateIds)
		{
			Dictionary<int, List<ConfigDataSoulSuhunMaterialReplaceInfo>> allMaterialReplaceInfos = ConfigDataSoulSuhunMaterialReplaceInfo.GetAllMaterialReplaceInfos(templateId);
			if (allMaterialReplaceInfos == null || allMaterialReplaceInfos.Count <= 0)
			{
				continue;
			}
			foreach (KeyValuePair<int, List<ConfigDataSoulSuhunMaterialReplaceInfo>> item in allMaterialReplaceInfos)
			{
				foreach (ConfigDataSoulSuhunMaterialReplaceInfo item2 in item.Value)
				{
					if (!m_replaceItems.Contains(item2))
					{
						m_replaceItems.Add(item2);
					}
				}
			}
		}
		m_replaceItems.Sort((ConfigDataSoulSuhunMaterialReplaceInfo configDataSoulSuhunMaterialReplaceInfo2, ConfigDataSoulSuhunMaterialReplaceInfo configDataSoulSuhunMaterialReplaceInfo) => configDataSoulSuhunMaterialReplaceInfo.Priority - configDataSoulSuhunMaterialReplaceInfo2.Priority);
		int count = m_replaceItems.Count;
		int num = 0;
		for (int num2 = 0; num2 < 2 && num2 < count; num2++)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(m_replaceItems.get_Item(num2).ID);
			if (configDataItemInfo != null)
			{
				long itemNum = BagUtilty.GetItemNum(configDataItemInfo.ID, configDataItemInfo.ItemType);
				if (itemNum > 0)
				{
					num++;
					((num == 1) ? m_replaceItemCtrl1 : m_replaceItemCtrl2).Show(configDataItemInfo.ID, configDataItemInfo.ItemType, (int)itemNum);
				}
			}
		}
		m_suHunGroup.SetActiveSafely(num > 0);
		m_suHunReplace1.SetActiveSafely(num > 0);
		m_suHunReplace2.SetActiveSafely(num > 1);
	}

	protected override void OnBindFiledsCompleted()
	{
		m_replaceItemCtrl1 = GameObjectUtility.AddControllerToGameObject<SoulFilterSuHunReplateItemCtrl>(m_suHunReplace1);
		m_replaceItemCtrl2 = GameObjectUtility.AddControllerToGameObject<SoulFilterSuHunReplateItemCtrl>(m_suHunReplace2);
		m_watchButton.AddClickListener(() =>
		{
			if (onWatch != null)
			{
				onWatch(Cfg);
			}
		});
	}
}
