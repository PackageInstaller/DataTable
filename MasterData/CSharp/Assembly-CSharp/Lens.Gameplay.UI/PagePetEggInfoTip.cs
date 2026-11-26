using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PagePetEggInfoTip")]
public class PagePetEggInfoTip : Page, IEscSystem, IUISystem
{
	private const string TXT_EGG_NAME = "txtEggName";

	private const string VALUE_SCROLL_VIEW = "valueScrollView";

	private const string ACTIVE_INTRODUCTION = "activeIntroduction";

	private const string TXT_INTRODUCTION_TITLE_1 = "txtIntroductionTitle1";

	private const string TXT_INTRODUCTION_TITLE_2 = "txtIntroductionTitle2";

	private const string ACTIVE_PROBABILITY = "activeProbability";

	private const string LIST_PROBABILITY = "listProbability";

	private const string LIST_INTRODUCTION1 = "listLntroduction1";

	private const string LIST_INTRODUCTION2 = "listLntroduction2";

	private const string TAB_GROUP_SELECT = "tabGroupSelect";

	private const string TAB_GROUP_INDEX = "tabGroupIndex";

	private const string ON_CLICK_CLOSE = "onClickClose";

	private const string ON_CLICK_EMPTY = "onClickEmpty";

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private LScrollViewBinderWrapFloat m_scrollViewValue;

	private LListBinderModuleWrap<CellPetEggInfoProbability> m_probItemList;

	private LListBinderModuleWrap<CellPetEggInfoTxtItem> m_introduction1List;

	private LListBinderModuleWrap<CellPetEggInfoTxtItem> m_introduction2List;

	private GameObjectBinderWrapBool m_activeIntroduction;

	private LTextMeshProUGUIBinderWrap<string> m_txtIntroductionTitle1;

	private LTextMeshProUGUIBinderWrap<string> m_txtIntroductionTitle2;

	private GameObjectBinderWrapBool m_activeProbability;

	private LTabGroupBinderWrap<UnityAction<int>> m_tabGroupSelect;

	private LTabGroupBinderWrapInt m_tabGroupIndex;

	private LButtonBinderWrap<UnityAction> m_onClickClose;

	private LButtonBinderWrap<UnityAction> m_onClickEmpty;

	private PagePetEggInfoTipOption m_option;

	private int m_petEggId;

	private readonly List<CellPetEggInfoProbabilityParam> m_probValueList = new List<CellPetEggInfoProbabilityParam>();

	private readonly List<string> m_introduction1ValueList = new List<string>();

	private readonly List<string> m_introduction2ValueList = new List<string>();

	private const string GRP_CHANCE = "Chance";

	private const string GRP_INCUBATE = "Incubate";

	public override void BindComponent()
	{
		base.BindComponent();
		m_scrollViewValue = new LScrollViewBinderWrapFloat("valueScrollView", bind);
		m_probItemList = new LListBinderModuleWrap<CellPetEggInfoProbability>("listProbability", bind, this);
		m_introduction1List = new LListBinderModuleWrap<CellPetEggInfoTxtItem>("listLntroduction1", bind, this);
		m_introduction2List = new LListBinderModuleWrap<CellPetEggInfoTxtItem>("listLntroduction2", bind, this);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txtEggName", bind);
		m_activeIntroduction = new GameObjectBinderWrapBool("activeIntroduction", bind);
		m_txtIntroductionTitle1 = new LTextMeshProUGUIBinderWrap<string>("txtIntroductionTitle1", bind);
		m_txtIntroductionTitle2 = new LTextMeshProUGUIBinderWrap<string>("txtIntroductionTitle2", bind);
		m_activeProbability = new GameObjectBinderWrapBool("activeProbability", bind);
		m_tabGroupSelect = new LTabGroupBinderWrap<UnityAction<int>>("tabGroupSelect", bind);
		m_tabGroupIndex = new LTabGroupBinderWrapInt("tabGroupIndex", bind);
		m_onClickClose = new LButtonBinderWrap<UnityAction>("onClickClose", bind);
		m_onClickEmpty = new LButtonBinderWrap<UnityAction>("onClickEmpty", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_probItemList.Dispose();
	}

	public override void Created()
	{
		m_probItemList.SetOnAddAction(OnProbabilityRefresh);
		m_introduction1List.SetOnAddAction(OnIntroduction1Refresh);
		m_introduction2List.SetOnAddAction(OnIntroduction2Refresh);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		CheckNPCShopStaus(isShow: true);
		if (options is PagePetEggInfoTipOption pagePetEggInfoTipOption)
		{
			m_petEggId = pagePetEggInfoTipOption.petEggId;
		}
		else if (options is LuaUIOptions luaUIOptions)
		{
			m_petEggId = luaUIOptions.table.Get<int>("petEggId");
		}
		m_tabGroupSelect.Add = OnTabSelected;
		m_onClickEmpty.Add = OnClickToClose;
		m_onClickClose.Add = OnClickToClose;
		RefreshPageData();
		m_tabGroupIndex.Value = 0;
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public override void OnClose()
	{
		m_onClickClose.Remove = OnClickToClose;
		m_onClickEmpty.Remove = OnClickToClose;
		CheckNPCShopStaus(isShow: false);
		base.OnClose();
	}

	private void CheckNPCShopStaus(bool isShow)
	{
		if (UIManager.IsPageShowed("pageShop"))
		{
			NewCameraTacticsBase tactics = CameraManager.GetTactics(ECameraType.NpcShop);
			if (tactics != null)
			{
				tactics.cineMachineCamera.enabled = !isShow;
			}
		}
	}

	private void RefreshPageData()
	{
		TDEggProbList data = TDBaseTable<TDEggProbListTable, TDEggProbList, int>.GetData(TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetData(m_petEggId).probList);
		TDEggPoolitem data2 = TDBaseTable<TDEggPoolitemTable, TDEggPoolitem, int>.GetData(m_petEggId);
		int item = data.probability_R4 + data.probability_R5;
		int item2 = data.probability_R1 + data.probability_R2 + data.probability_R3;
		m_probValueList.Clear();
		(int, int)[] array = new (int, int)[4]
		{
			(data.probability_SSR, data2.kipopool1),
			(data.probability_SR, data2.kipopool2),
			(item, data2.kipopool3),
			(item2, data2.kipopool4)
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (probValue, num) = array[i];
			if (TDBaseTable<TDEggPooltypeTable, TDEggPooltype, int>.GetData(num).poolTypeProb.Count > 0)
			{
				m_probValueList.Add(new CellPetEggInfoProbabilityParam(probValue, num));
			}
		}
		m_probItemList.Count = m_probValueList.Count;
		m_txtIntroductionTitle1.Value = TDWordsTable.GetValue("ui_egg_text_title1");
		m_txtIntroductionTitle2.Value = TDWordsTable.GetValue("ui_egg_text_title2");
		m_introduction1ValueList.Clear();
		string[] array2 = TDWordsTable.GetValue("ui_egg_text_details1").Split('·');
		for (int j = 1; j < array2.Length; j++)
		{
			m_introduction1ValueList.Add(array2[j]);
		}
		m_introduction1List.Count = m_introduction1ValueList.Count;
		m_introduction2ValueList.Clear();
		string[] array3 = TDWordsTable.GetValue("ui_egg_text_details2").Split('·');
		for (int k = 1; k < array3.Length; k++)
		{
			m_introduction2ValueList.Add(array3[k]);
		}
		m_introduction2List.Count = m_introduction2ValueList.Count;
	}

	private void OnTabSelected(int tabIndex)
	{
		bool flag = tabIndex == 0;
		m_activeIntroduction.Value = !flag;
		m_activeProbability.Value = flag;
		m_scrollViewValue.Value = 1f;
		new Dictionary<int, string>();
		if ((bool)inputActionBinding)
		{
			inputActionBinding.SetBottomCutsGroupInitName(flag ? "Chance" : "Incubate", "Default", bDispatchEvent: true);
		}
	}

	private void OnProbabilityRefresh(GameObject go, int index, bool isAnim, CellPetEggInfoProbability cell)
	{
		if (cell != null && index >= 0 && index < m_probValueList.Count)
		{
			cell.SetData(m_probValueList.get_Item(index));
		}
	}

	private void OnIntroduction1Refresh(GameObject go, int index, bool isAnim, CellPetEggInfoTxtItem cell)
	{
		if (cell != null && index >= 0 && index < m_introduction1ValueList.Count)
		{
			cell.SetData(m_introduction1ValueList.get_Item(index));
		}
	}

	private void OnIntroduction2Refresh(GameObject go, int index, bool isAnim, CellPetEggInfoTxtItem cell)
	{
		if (cell != null && index >= 0 && index < m_introduction2ValueList.Count)
		{
			cell.SetData(m_introduction2ValueList.get_Item(index));
		}
	}

	private void OnClickToClose()
	{
		UIManager.Close(name);
	}

	public void OnEsc()
	{
		OnClickToClose();
	}
}
