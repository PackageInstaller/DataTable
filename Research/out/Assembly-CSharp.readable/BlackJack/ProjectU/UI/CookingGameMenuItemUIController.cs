using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CookingGameMenuItemUIController : UIControllerBase
{
	public ConfigDataFoodInfo m_foodCfg;

	private static readonly string s_normalNeedHasPairFormat = "{0}/{1}";

	private static readonly string s_lackNeedHasPairFormat = "<color=#FF6969FF>{0}/</color>{1}";

	private List<CommonItemIconUIController> m_itemList = new List<CommonItemIconUIController>();

	private List<GameObject> m_countPairList = new List<GameObject>();

	private List<GameObject> m_itemDummyList = new List<GameObject>();

	private List<CookingMaterialDecoration> m_decorationList = new List<CookingMaterialDecoration>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_state;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_iconImage;

	[AutoBind("./ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemDummy1;

	[AutoBind("./ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemDummy2;

	[AutoBind("./ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemDummy3;

	[AutoBind("./ItemDummy4", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemDummy4;

	[AutoBind("./ItemDummy1/ValueGroup", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_needHasCountPair1;

	[AutoBind("./ItemDummy2/ValueGroup", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_needHasCountPair2;

	[AutoBind("./ItemDummy3/ValueGroup", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_needHasCountPair3;

	[AutoBind("./ItemDummy4/ValueGroup", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_needHasCountPair4;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_titleText;

	[AutoBind("./Spicalitem", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_specialItemState;

	[AutoBind("./Spicalitem", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_specialItemBtn;

	[AutoBind("./Spicalitem", AutoBindAttribute.InitState.NotInit, false)]
	private RedPointComponent m_redPoint;

	[AutoBind("./BGImages/ProficiencyGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_proficiencyText;

	[AutoBind("./EnergyGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_energyText;

	public event Action<CookingGameMenuItemUIController> EventOnItemClicked;

	public event Action<CookingGameMenuItemUIController> EventOnSecretRecipeIconClicked;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemButton.onClick.AddListener(() =>
		{
			if (EventOnItemClicked != null)
			{
				EventOnItemClicked(this);
			}
		});
		m_specialItemBtn.onClick.AddListener(() =>
		{
			if (!PlayerPrefs.HasKey($"{GameStaticVar.gamePlayer._0024qkD()}_{m_foodCfg.ID}"))
			{
				PlayerPrefs.SetInt($"{GameStaticVar.gamePlayer._0024qkD()}_{m_foodCfg.ID}", 1);
				Singleton<RedPointSystem>.Instance._0024WPb(m_redPoint.msTreeNodeName, 0);
			}
			if (EventOnSecretRecipeIconClicked != null)
			{
				EventOnSecretRecipeIconClicked(this);
			}
		});
		m_countPairList.Add(m_needHasCountPair1);
		m_countPairList.Add(m_needHasCountPair2);
		m_countPairList.Add(m_needHasCountPair3);
		m_countPairList.Add(m_needHasCountPair4);
		foreach (GameObject countPair in m_countPairList)
		{
			CookingMaterialDecoration item = GameObjectUtility.AddControllerToGameObject<CookingMaterialDecoration>(countPair);
			m_decorationList.Add(item);
		}
		m_itemDummyList.Add(m_itemDummy1);
		m_itemDummyList.Add(m_itemDummy2);
		m_itemDummyList.Add(m_itemDummy3);
		m_itemDummyList.Add(m_itemDummy4);
	}

	public void UpdateView(ConfigDataFoodInfo p1, CookingHomeBuilding p2)
	{
		if (p1 != null)
		{
			m_foodCfg = p1;
			m_state.SetToUIStateExtra("Normal");
			if (p2.IsPreciousUnlockedDelicious(p1.ID))
			{
				m_specialItemState.SetToUIStateExtra("Show");
			}
			else
			{
				m_specialItemState.SetToUIStateExtra("Grey");
			}
			m_titleText.text = ConfigDataUtils._0024Shb(p1.DishNameStrKey);
			string itemIcon = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1.ID).ItemIcon;
			m_iconImage.sprite = AssetUtility.GetSprite(itemIcon);
			m_proficiencyText.text = $"{p2.GetFoodKnackCount(p1.ID)}%";
			UpdateEnergyText(p1, p2);
			UpdateMaterials(p1.Materials);
			UpdateRedPoint();
		}
	}

	public void InitItemIconController(Action<UIControllerBase> p1 = null)
	{
		m_itemList.Clear();
		CommonItemIconUIController item = UIUtility.AttachCommonItemIconCtrl(m_itemDummy1.transform, p2: true, p3: false, p1);
		CommonItemIconUIController item2 = UIUtility.AttachCommonItemIconCtrl(m_itemDummy2.transform, p2: true, p3: false, p1);
		CommonItemIconUIController item3 = UIUtility.AttachCommonItemIconCtrl(m_itemDummy3.transform, p2: true, p3: false, p1);
		CommonItemIconUIController item4 = UIUtility.AttachCommonItemIconCtrl(m_itemDummy4.transform, p2: true, p3: false, p1);
		m_itemList.Add(item);
		m_itemList.Add(item2);
		m_itemList.Add(item3);
		m_itemList.Add(item4);
	}

	public void SetSelectState()
	{
		m_state.SetToUIStateExtra("Selected");
	}

	public void SetNormalState()
	{
		m_state.SetToUIStateExtra("Normal");
	}

	private void UpdateEnergyText(ConfigDataFoodInfo p1, CookingHomeBuilding p2)
	{
		int normalEnergyVal = p1.NormalEnergyVal;
		m_energyText.text = normalEnergyVal.ToString();
	}

	private void UpdateMaterials(List<ItemInfo> p1)
	{
		for (int i = 0; i < m_itemList.Count; i++)
		{
			if (i >= p1.Count)
			{
				m_itemList.get_Item(i).SetActiveSafely(p2: false);
				m_countPairList.get_Item(i).SetActiveSafely(p2: false);
				continue;
			}
			m_countPairList.get_Item(i).SetActiveSafely(p2: true);
			m_countPairList.get_Item(i).transform.SetAsLastSibling();
			ItemInfo itemInfo = p1.get_Item(i);
			m_itemList.get_Item(i).SetItemInfo(itemInfo, p2: false);
			int num = GameStaticVar.gamePlayer._0024tud(itemInfo.ItemType, itemInfo.ItemId);
			Math.Min(num, 99);
			int count = itemInfo.Count;
			string p2 = string.Format((num >= count) ? s_normalNeedHasPairFormat : s_lackNeedHasPairFormat, num, count);
			m_decorationList.get_Item(i).UpdateDecoration(p2, num < count);
		}
	}

	private void UpdateRedPoint()
	{
		m_redPoint._0024oPb(0, m_foodCfg.ID.ToString());
		m_redPoint._0024nPb();
	}
}
