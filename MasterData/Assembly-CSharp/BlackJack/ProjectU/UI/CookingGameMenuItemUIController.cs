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
			if (!PlayerPrefs.HasKey($"{GameStaticVar.gamePlayer._0024PeD()}_{m_foodCfg.ID}"))
			{
				PlayerPrefs.SetInt($"{GameStaticVar.gamePlayer._0024PeD()}_{m_foodCfg.ID}", 1);
				Singleton<RedPointSystem>.Instance._0024Lpb(m_redPoint.msTreeNodeName, 0);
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

	public void UpdateView(ConfigDataFoodInfo _1, CookingHomeBuilding _1)
	{
		if (_1 != null)
		{
			m_foodCfg = _1;
			m_state.SetToUIStateExtra("Normal");
			if (_1.IsPreciousUnlockedDelicious(_1.ID))
			{
				m_specialItemState.SetToUIStateExtra("Show");
			}
			else
			{
				m_specialItemState.SetToUIStateExtra("Grey");
			}
			m_titleText.text = ConfigDataUtils._0024kGb(_1.DishNameStrKey);
			string itemIcon = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.ID).ItemIcon;
			m_iconImage.sprite = AssetUtility.GetSprite(itemIcon);
			m_proficiencyText.text = $"{_1.GetFoodKnackCount(_1.ID)}%";
			UpdateEnergyText(_1, _1);
			UpdateMaterials(_1.Materials);
			UpdateRedPoint();
		}
	}

	public void InitItemIconController(Action<UIControllerBase> _1 = null)
	{
		m_itemList.Clear();
		CommonItemIconUIController item = UIUtility.AttachCommonItemIconCtrl(m_itemDummy1.transform, _1: true, _1: false, _1);
		CommonItemIconUIController item2 = UIUtility.AttachCommonItemIconCtrl(m_itemDummy2.transform, _1: true, _1: false, _1);
		CommonItemIconUIController item3 = UIUtility.AttachCommonItemIconCtrl(m_itemDummy3.transform, _1: true, _1: false, _1);
		CommonItemIconUIController item4 = UIUtility.AttachCommonItemIconCtrl(m_itemDummy4.transform, _1: true, _1: false, _1);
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

	private void UpdateEnergyText(ConfigDataFoodInfo _1, CookingHomeBuilding _1)
	{
		int normalEnergyVal = _1.NormalEnergyVal;
		m_energyText.text = normalEnergyVal.ToString();
	}

	private void UpdateMaterials(List<ItemInfo> _1)
	{
		for (int i = 0; i < m_itemList.Count; i++)
		{
			if (i >= _1.Count)
			{
				m_itemList.get_Item(i).SetActiveSafely(_1: false);
				m_countPairList.get_Item(i).SetActiveSafely(_1: false);
				continue;
			}
			m_countPairList.get_Item(i).SetActiveSafely(_1: true);
			m_countPairList.get_Item(i).transform.SetAsLastSibling();
			ItemInfo itemInfo = _1.get_Item(i);
			m_itemList.get_Item(i).SetItemInfo(itemInfo, _1: false);
			int num = GameStaticVar.gamePlayer._0024nOd(itemInfo.ItemType, itemInfo.ItemId);
			Math.Min(num, 99);
			int count = itemInfo.Count;
			string text = string.Format((num >= count) ? s_normalNeedHasPairFormat : s_lackNeedHasPairFormat, num, count);
			m_decorationList.get_Item(i).UpdateDecoration(text, num < count);
		}
	}

	private void UpdateRedPoint()
	{
		m_redPoint._0024dpb(0, m_foodCfg.ID.ToString());
		m_redPoint._0024cpb();
	}
}
