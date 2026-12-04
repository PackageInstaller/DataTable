using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_HeroUpAwake : UIBaseNode
{
	protected class UIB_UIN_HeroUpAwake
	{
		public ExButton btnAwaken { get; protected set; }

		public ExButton btnBack { get; protected set; }

		public ExText textName { get; protected set; }

		public ExText textLvCurr { get; protected set; }

		public ExText textLvNext { get; protected set; }

		public GameObject imageLvNext { get; protected set; }

		public GameObject costMoney { get; protected set; }

		public ExText textCurrState { get; protected set; }

		public GameObject costItem { get; protected set; }

		public GameObject attributeMould { get; protected set; }

		public GameObject attributePanel { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnAwaken", out var value);
			btnAwaken = value;
			__binding.TryGetVariableValue<ExButton>("btnBack", out var value2);
			btnBack = value2;
			__binding.TryGetVariableValue<ExText>("textName", out var value3);
			textName = value3;
			__binding.TryGetVariableValue<ExText>("textLvCurr", out var value4);
			textLvCurr = value4;
			__binding.TryGetVariableValue<ExText>("textLvNext", out var value5);
			textLvNext = value5;
			__binding.TryGetVariableValue<GameObject>("imageLvNext", out var value6);
			imageLvNext = value6;
			__binding.TryGetVariableValue<GameObject>("costMoney", out var value7);
			costMoney = value7;
			__binding.TryGetVariableValue<ExText>("textCurrState", out var value8);
			textCurrState = value8;
			__binding.TryGetVariableValue<GameObject>("costItem", out var value9);
			costItem = value9;
			__binding.TryGetVariableValue<GameObject>("attributeMould", out var value10);
			attributeMould = value10;
			__binding.TryGetVariableValue<GameObject>("attributePanel", out var value11);
			attributePanel = value11;
		}
	}

	private UIN_CostMoney costMoney;

	private ListScrollAdapter<UIN_CostItem> costItems;

	private HeroData heroData;

	private int lvInit;

	private int lvCurr;

	private int lvMax;

	private bool isMaxAwakenLv;

	private int heroLv;

	private int maxHeroLv;

	private bool isMaxHeroLv;

	private CfgHeroAwaken cfgHeroAwaken;

	private CfgHeroAwaken nextCfgHeroAwaken;

	private int cntCostItems;

	private ListScrollAdapter<UIN_CommonAttribute> _attrs;

	private Dictionary<int, int> _dicAttrCid2Value = new Dictionary<int, int>();

	private List<int> _listAttrCid = new List<int>();

	protected UIB_UIN_HeroUpAwake ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_HeroUpAwake();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		costMoney = InitChildNode<UIN_CostMoney>(ui.costMoney);
		costItems = InitListScroll<UIN_CostItem>(ui.costItem, OnCostItemChanged);
		_attrs = InitListScroll<UIN_CommonAttribute>(ui.attributeMould, OnAttributeChanged);
		ui.btnAwaken.onClick.AddListener(OnClickBtnAwaken);
		ui.btnBack.onClick.AddListener(OnClickBtnBack);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		heroData = null;
	}

	protected override void OnDispose()
	{
		costMoney = null;
		costItems = null;
	}

	public void Show(HeroData heroData)
	{
		SetData(heroData);
		Show();
		ViewShow();
	}

	private void OnClickBtnAwaken()
	{
		for (int i = 0; i < cfgHeroAwaken.Cost.Count; i += 2)
		{
			int cid = cfgHeroAwaken.Cost.get_Item(i);
			int num = cfgHeroAwaken.Cost.get_Item(i + 1);
			if (Singleton<ItemModule>.Instance.GetNum(cid) < num)
			{
				NoticeModule.ShowNoticeNoCall(20086);
				return;
			}
		}
		if (!costMoney.CheckIsEnough(isTip: false))
		{
			NoticeModule.ShowNoticeNoCall(20086);
		}
		else
		{
			SendUpAwakenLvAsync().Forget();
		}
	}

	private async UniTaskVoid SendUpAwakenLvAsync()
	{
		CNetHero.AwakenResultData awakenResultData = await HeroModule.NetCore.CS_awaken(heroData.cid);
		if (awakenResultData.IsSuccess)
		{
			Singleton<HeroModule>.Instance.UpHeroByPOD(awakenResultData.heroPOD);
			UD_HeroUpLv uData = UD_HeroUpLv.NewFromPool().SyncUpAwakenLevel(heroData, lvInit);
			OpenUI<UIHeroUpdatePop>(uData);
			OnClickBtnBack();
		}
	}

	private void OnClickBtnBack()
	{
		if (parentNode is UIN_HeroUpdate uIN_HeroUpdate)
		{
			uIN_HeroUpdate.ViewDefault();
		}
	}

	private void SetData(HeroData data)
	{
		heroData = data;
		OnSetData();
	}

	private void OnSetData()
	{
		lvInit = heroData.awakenLevel;
		lvMax = heroData.maxAwakenLv;
		isMaxAwakenLv = lvMax <= lvInit;
		heroLv = heroData.level;
		maxHeroLv = heroData.maxLv;
		isMaxHeroLv = maxHeroLv <= heroLv;
	}

	private void SetCurrAwakenLv(int awakenLv)
	{
		awakenLv = ((awakenLv == lvMax) ? (lvMax - 1) : awakenLv);
		lvCurr = awakenLv;
		cfgHeroAwaken = heroData.GetCfgHeroAwaken(awakenLv);
		nextCfgHeroAwaken = null;
		if (awakenLv >= 0 && awakenLv < lvMax)
		{
			nextCfgHeroAwaken = heroData.GetCfgHeroAwaken(awakenLv + 1);
		}
		InitShowAttrs();
		cntCostItems = cfgHeroAwaken.Cost.Count / 2;
	}

	private void ViewShow()
	{
		if (heroData != null)
		{
			SetCurrAwakenLv(lvInit);
			ViewCurr();
		}
	}

	private void ViewCurr()
	{
		bool flag = lvCurr == lvInit && isMaxHeroLv && !isMaxAwakenLv;
		bool flag2 = lvCurr < lvInit || isMaxAwakenLv;
		bool flag3 = !flag && (flag2 || lvCurr < lvMax);
		int maxHeroLevel = cfgHeroAwaken.MaxHeroLevel;
		int num = nextCfgHeroAwaken?.MaxHeroLevel ?? 0;
		ui.textLvCurr.text = maxHeroLevel.ToString();
		ui.textLvNext.text = num.ToString();
		ShowCostMoney(flag2);
		ShowCostItem(flag2);
		ui.textCurrState.SetActive(flag3);
		if (flag3)
		{
			ui.textCurrState.text = APIUIHeroInfo.GetStrUpHeroAwakenCondition(maxHeroLevel, flag2);
		}
		ui.btnAwaken.SetActive(flag);
		ui.btnBack.SetActive(flag3);
		ui.textName.text = APIUIHeroInfo.ConvertRoman1To5(lvCurr + 1);
	}

	private void ShowCostMoney(bool isFinish)
	{
		if ((cfgHeroAwaken.GoldCost.Count < 2) | isFinish)
		{
			costMoney.Hide();
		}
		else
		{
			costMoney.Show(cfgHeroAwaken.GoldCost.get_Item(0), cfgHeroAwaken.GoldCost.get_Item(1));
		}
	}

	private void ShowCostItem(bool isFinish)
	{
		costItems.RefillCells(cntCostItems);
	}

	private void OnCostItemChanged(UIN_CostItem item, int index)
	{
		int itemCid = 0;
		int numCost = 0;
		if (index < cntCostItems)
		{
			CfgHeroAwaken cfgHeroAwaken = this.cfgHeroAwaken;
			int num = index * 2;
			itemCid = cfgHeroAwaken.Cost.get_Item(num);
			numCost = cfgHeroAwaken.Cost.get_Item(num + 1);
		}
		item.Show(itemCid, numCost);
	}

	private void InitShowAttrs()
	{
		Dictionary<int, int> dictionary = DictionaryPool<int, int>.Get();
		Dictionary<int, int> dictionary2 = DictionaryPool<int, int>.Get();
		_dicAttrCid2Value.Clear();
		_listAttrCid.Clear();
		if (cfgHeroAwaken != null)
		{
			for (int i = 0; i < cfgHeroAwaken.AttType.Count; i++)
			{
				int key = cfgHeroAwaken.AttType.get_Item(i);
				int num = cfgHeroAwaken.AttValue.get_Item(i);
				dictionary.TryGetValue(key, out var value);
				value += num;
				dictionary.set_Item(key, value);
			}
		}
		if (nextCfgHeroAwaken != null)
		{
			for (int j = 0; j < nextCfgHeroAwaken.AttType.Count; j++)
			{
				int key2 = nextCfgHeroAwaken.AttType.get_Item(j);
				int num2 = nextCfgHeroAwaken.AttValue.get_Item(j);
				dictionary2.TryGetValue(key2, out var value2);
				value2 += num2;
				dictionary2.set_Item(key2, value2);
			}
		}
		foreach (KeyValuePair<int, int> item in dictionary2)
		{
			int num3 = item.Value;
			if (dictionary.TryGetValue(item.Key, out var value3))
			{
				num3 -= value3;
			}
			if (num3 > 0)
			{
				_dicAttrCid2Value.set_Item(item.Key, num3);
			}
		}
		_listAttrCid.AddRange(_dicAttrCid2Value.Keys);
		if (_listAttrCid.Count > 0)
		{
			_attrs.RefillCells(_listAttrCid.Count);
		}
		else
		{
			ui.attributePanel.SetActive(value: false);
		}
		DictionaryPool<int, int>.Put(dictionary);
		DictionaryPool<int, int>.Put(dictionary2);
	}

	private void OnAttributeChanged(UIN_CommonAttribute item, int index)
	{
		int num = _listAttrCid.get_Item(index);
		int num2 = _dicAttrCid2Value.get_Item(num);
		item.Show(num, num2);
	}
}
