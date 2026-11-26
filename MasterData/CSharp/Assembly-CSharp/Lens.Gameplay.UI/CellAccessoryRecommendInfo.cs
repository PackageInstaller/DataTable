using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellAccessoryRecommendInfo : UIModule
{
	private class AccessorySortData
	{
		public CellBasicItemParams item;

		public int rarity;

		public int positionId;

		public bool isPositionMatch;

		public int elementId;

		public bool isElementMatch;

		public int setId;
	}

	protected const string TXT_TITLE = "txt_title";

	protected const string LLIST_ACCESSORY = "llist_accessory";

	protected const string TXT_LEVEL_TITLE = "txt_levelTitle";

	protected const string BTN_SELECT_CLICK = "btn_SelectClick";

	protected const string BTN_LIGHT_CLICK = "btn_LightClick";

	protected const string GO_LIGHT_BTN = "go_LightBtn";

	protected const string TXT_SUIT_RECOMMEND = "txt_suitRecommend";

	protected const string MODULE_ACCESSOEY = "module_accessoey";

	protected const string GO_SELECT = "go_select";

	protected const string GO_SELECT_BTN = "go_SelectBtn";

	protected const string IMG_BG = "img_bg";

	protected const string ACTIVE_SUIT = "active_suit";

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected LListBinderModuleWrap<CellBasicItem> m_llistAccessory;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLevelTitle;

	protected LButtonBinderWrap<UnityAction> m_btnSelectClick;

	protected LButtonBinderWrap<UnityAction> m_btnLightClick;

	protected GameObjectBinderWrapBool m_goLightBtn;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSuitRecommend;

	protected UIBindingBinderWrap<CellBasicItem> m_moduleAccessoey;

	protected GameObjectBinderWrapBool m_goSelect;

	protected GameObjectBinderWrapBool m_goSelectBtn;

	protected LImageBinderWrap<string> m_imgBg;

	protected GameObjectBinderWrapBool m_activeSuit;

	protected const string BTN_BASIC1 = "btn_basic1";

	protected const string BTN_EQUIP = "btn_equip";

	protected LButton m_btnBasic1;

	protected LButton m_btnEquip;

	private List<CellBasicItemParams> accessoryList;

	private List<CellBasicItemParams> recommendList;

	private List<int> setList;

	private HeroData heroData;

	private int index;

	private TDAccessoryRecommend recommendData;

	private string suitRecommendTextFormat;

	private Dictionary<int, int> _elementIdCache = new Dictionary<int, int>();

	public bool IsSelected;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnBasic1 = bind.GetComponent<LButton>("btn_basic1");
		m_btnEquip = bind.GetComponent<LButton>("btn_equip");
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_llistAccessory = new LListBinderModuleWrap<CellBasicItem>("llist_accessory", bind, this);
		m_txtLevelTitle = new LTextMeshProUGUIBinderWrap<string>("txt_levelTitle", bind);
		m_btnSelectClick = new LButtonBinderWrap<UnityAction>("btn_SelectClick", bind);
		m_btnLightClick = new LButtonBinderWrap<UnityAction>("btn_LightClick", bind);
		m_goLightBtn = new GameObjectBinderWrapBool("go_LightBtn", bind);
		m_txtSuitRecommend = new LTextMeshProUGUIBinderWrap<string>("txt_suitRecommend", bind);
		m_moduleAccessoey = new UIBindingBinderWrap<CellBasicItem>("module_accessoey", bind, this);
		m_goSelect = new GameObjectBinderWrapBool("go_select", bind);
		m_goSelectBtn = new GameObjectBinderWrapBool("go_SelectBtn", bind);
		m_imgBg = new LImageBinderWrap<string>("img_bg", bind);
		m_activeSuit = new GameObjectBinderWrapBool("active_suit", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_llistAccessory.Dispose();
		m_moduleAccessoey.Dispose();
	}

	public override void Created()
	{
		m_btnSelectClick.Add = OnOpenSubContent;
		m_btnLightClick.Add = OnOpenSubContent;
		m_llistAccessory.SetOnAddAction(OnRefreshAccessory);
		if (m_btnEquip != null)
		{
			m_btnEquip.onSelected.AddListener(OnSelected);
			m_btnEquip.onDeselected.AddListener(OnDeselected);
		}
	}

	public override void Destroy()
	{
		if (m_btnEquip != null)
		{
			m_btnEquip.onSelected.RemoveListener(OnSelected);
			m_btnEquip.onDeselected.RemoveListener(OnDeselected);
		}
		base.Destroy();
		_elementIdCache.Clear();
	}

	private void OnOpenSubContent()
	{
		(parent as ModuleAccessoryRecommend).OnRefreshAccessoryState(index);
	}

	private void OnRefreshAccessory(GameObject obj, int index, bool flag, CellBasicItem cell)
	{
		RefreshCellAccessory(recommendList.get_Item(index + 1), cell);
	}

	private void RefreshCellAccessory(CellBasicItemParams data, CellBasicItem cell)
	{
		data.callback = (CellBasicItemParams cellBasicItemParams) =>
		{
			UIManager.Open("pageAccessoryInfoTipLarge", new PageAccessoryInfoTipLargeParams
			{
				guid = (int)cellBasicItemParams.guid,
				itemId = cellBasicItemParams.itemId,
				scrollToAccess = false
			});
		};
		cell.SetDataContent(data, index);
	}

	public void InitCell(TDAccessoryRecommend data, int posType, HeroData heroData, int index)
	{
		this.heroData = heroData;
		this.index = index;
		recommendData = data;
		setList = new List<int> { recommendData.recommend1, recommendData.recommend2, recommendData.recommend3, recommendData.recommend4, recommendData.recommend5 };
		string format = ((AzurWorld.playerMgr.myPlayerData.baseInfoData.level >= data.lv) ? "<color=#27ae89>{0}</color>" : "<color=#e55745>{0}</color>");
		m_txtTitle.Value = data.caseName.value.ToString();
		m_txtLevelTitle.Value = string.Format(format, data.lv);
		SetAccessoryList(setList, posType);
		InitSuitListContent();
	}

	public void OnRefreshNodeState(bool active)
	{
		m_goLightBtn.Value = active;
		m_goSelect.Value = active;
		m_goSelectBtn.Value = !active;
	}

	public void GetRecommendFilterData(out List<CellBasicItemParams> accessoryItems, out List<int> setIds)
	{
		accessoryItems = accessoryList;
		setIds = setList;
	}

	private void InitSuitListContent()
	{
		if (setList == null || setList.Count == 0)
		{
			return;
		}
		string value = string.Empty;
		bool flag = false;
		if (IsSameSet(out var setId))
		{
			TDAccessorySet data = TDBaseTable<TDAccessorySetTable, TDAccessorySet, int>.GetData(setId);
			if (suitRecommendTextFormat == null)
			{
				suitRecommendTextFormat = TDWordsTable.GetData("ui_accessory_recommend_text_2").words.value;
			}
			value = string.Format(suitRecommendTextFormat, data.name.value);
			flag = true;
		}
		else
		{
			flag = false;
		}
		m_activeSuit.Value = flag;
		m_imgBg.Value = (flag ? "UI/Texture/Accessory/tex_accessory_bg_reward_04.png" : "Assets/ResourcesAssets/UI/Texture/Accessory/tex_accessory_bg_reward_02.png");
		m_txtSuitRecommend.Value = value;
	}

	private bool IsSameSet(out int setId)
	{
		setId = -1;
		if (setList == null || setList.Count < 2)
		{
			return false;
		}
		for (int i = 1; i < setList.Count; i++)
		{
			TDAccessory data = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(setList.get_Item(i));
			if (data == null || data.setId == 0)
			{
				setId = -1;
				return false;
			}
			if (setId == -1)
			{
				setId = data.setId;
			}
			else if (setId != data.setId)
			{
				setId = -1;
				return false;
			}
		}
		return true;
	}

	private void SetAccessoryList(List<int> list, int posType)
	{
		accessoryList = new List<CellBasicItemParams>();
		recommendList = new List<CellBasicItemParams>();
		int num = 0;
		foreach (int item in list)
		{
			accessoryList.Add(new CellBasicItemParams
			{
				index = num++,
				itemType = 15,
				itemId = item
			});
		}
		SortAccessoryList(accessoryList, heroData.configId);
	}

	public void SortAccessoryList(List<CellBasicItemParams> accessoryList, int heroConfigId)
	{
		if (accessoryList == null || accessoryList.Count == 0)
		{
			return;
		}
		TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(heroConfigId);
		List<AccessorySortData> list = new List<AccessorySortData>();
		foreach (CellBasicItemParams accessory in accessoryList)
		{
			TDAccessory data2 = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(accessory.itemId);
			list.Add(new AccessorySortData
			{
				item = accessory,
				rarity = data2.rarity,
				positionId = data2.position,
				elementId = GetElementId(data2.elementAttr),
				setId = data2.setId
			});
		}
		foreach (AccessorySortData item in list)
		{
			item.isPositionMatch = item.positionId == data.position;
			item.isElementMatch = item.elementId != 0 && item.elementId == data.element;
		}
		recommendList.Clear();
		foreach (AccessorySortData item2 in list)
		{
			recommendList.Add(item2.item);
		}
		if (recommendList.Count > 0)
		{
			m_llistAccessory.Count = recommendList.Count - 1;
			RefreshCellAccessory(recommendList.get_Item(0), m_moduleAccessoey.Value);
		}
	}

	private int GetElementId(int elementAttr)
	{
		if (elementAttr == 0)
		{
			return 0;
		}
		if (_elementIdCache.TryGetValue(elementAttr, out var value))
		{
			return value;
		}
		List<TDAccessoryMain> tplsByGroupIdAndLevel = TDAccessoryMainTable.GetTplsByGroupIdAndLevel(elementAttr, 1);
		int num = ((tplsByGroupIdAndLevel != null && tplsByGroupIdAndLevel.Count > 0) ? tplsByGroupIdAndLevel.get_Item(0).attrType : 0);
		_elementIdCache.set_Item(elementAttr, num);
		return num;
	}

	public void SetupNav(bool canBeManaged)
	{
		foreach (KeyValuePair<GameObject, CellBasicItem> cell in m_llistAccessory.ModuleTable.GetCells())
		{
			cell.Value.SetQualityBtnBeNav(canBeManaged);
		}
	}

	private void OnSelected()
	{
		SetupNav(canBeManaged: false);
		IsSelected = true;
	}

	private void OnDeselected()
	{
		IsSelected = false;
	}
}
