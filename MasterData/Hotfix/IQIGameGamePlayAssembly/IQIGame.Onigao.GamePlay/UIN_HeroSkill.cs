using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_HeroSkill : UIBaseNode
{
	protected class UIB_UIN_HeroSkill
	{
		public GameObject skillRoot { get; protected set; }

		public GameObject currentSkillTips { get; protected set; }

		public GameObject upgrade { get; protected set; }

		public GameObject upgradeSkillTips { get; protected set; }

		public ExButton btnPreview { get; protected set; }

		public GameObject upNeed { get; protected set; }

		public GameObject commonItem { get; protected set; }

		public GameObject costMoney { get; protected set; }

		public ExButton btnUp { get; protected set; }

		public ExButtonBack btnBack { get; protected set; }

		public GameObject maxLv { get; protected set; }

		public GameObject notEnoughLvTip { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("skillRoot", out var value);
			skillRoot = value;
			__binding.TryGetVariableValue<GameObject>("currentSkillTips", out var value2);
			currentSkillTips = value2;
			__binding.TryGetVariableValue<GameObject>("upgrade", out var value3);
			upgrade = value3;
			__binding.TryGetVariableValue<GameObject>("upgradeSkillTips", out var value4);
			upgradeSkillTips = value4;
			__binding.TryGetVariableValue<ExButton>("btnPreview", out var value5);
			btnPreview = value5;
			__binding.TryGetVariableValue<GameObject>("upNeed", out var value6);
			upNeed = value6;
			__binding.TryGetVariableValue<GameObject>("commonItem", out var value7);
			commonItem = value7;
			__binding.TryGetVariableValue<GameObject>("costMoney", out var value8);
			costMoney = value8;
			__binding.TryGetVariableValue<ExButton>("btnUp", out var value9);
			btnUp = value9;
			__binding.TryGetVariableValue<ExButtonBack>("btnBack", out var value10);
			btnBack = value10;
			__binding.TryGetVariableValue<GameObject>("maxLv", out var value11);
			maxLv = value11;
			__binding.TryGetVariableValue<GameObject>("notEnoughLvTip", out var value12);
			notEnoughLvTip = value12;
		}
	}

	private PrearrangedListAdapter<UIN_HeroSkillUnit> irregularList;

	private UIN_HeroSkillUnit _preSelectedSkill;

	private UIN_CostMoney costMoney;

	private ListScrollAdapter<UIN_CostItem> costItems;

	private UIN_HeroSkillTips _currentSkillTip;

	private UIN_HeroSkillTips _upgradeSkillTip;

	private readonly SkillBaseData upgradeSkillPreview = SkillBaseData.NewInstance();

	private HeroData heroData;

	private HeroSkill heroSkill;

	private int selectIndexSkill = -1;

	protected UIB_UIN_HeroSkill ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_HeroSkill();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		irregularList = InitPrearrangedList<UIN_HeroSkillUnit>(ui.skillRoot, OnSkillChanged);
		_currentSkillTip = InitChildNode<UIN_HeroSkillTips>(ui.currentSkillTips);
		_upgradeSkillTip = InitChildNode<UIN_HeroSkillTips>(ui.upgradeSkillTips);
		costMoney = InitChildNode<UIN_CostMoney>(ui.costMoney);
		costItems = InitListScroll<UIN_CostItem>(ui.commonItem, OnCostItemChanged);
		ui.btnPreview.onClick.AddListener(OnClickPreview);
		ui.btnUp.onClick.AddListener(OnClickUp);
	}

	private void OnClickBack()
	{
		((UIHeroInfo)belongWindow).NavigateTo(UIHeroInfoTabType.Overview);
	}

	protected override void AddUGUIListener()
	{
		ui.btnBack.onClick.AddListener(OnClickBack);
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
		irregularList = null;
	}

	public void Show(HeroData data)
	{
		Show();
		SetData(data);
		ShowSkillList();
	}

	private void SetData(HeroData data)
	{
		heroData = data;
		OnSetDataInitSelectedSkill();
	}

	private void OnSetDataInitSelectedSkill()
	{
		selectIndexSkill = -1;
		for (int i = 0; i < APIUIHeroInfo.DefaultSkillCount; i++)
		{
			if (GetHeroSkillByIndex(i).cfgData.SkillSlot == APIUIHeroInfo.DefaultUpSkillSlot)
			{
				selectIndexSkill = i;
				break;
			}
		}
	}

	private HeroSkill GetHeroSkillByIndex(int index)
	{
		return heroData.skills.get_Item(heroData.cfgData.DefaultSkill.get_Item(index));
	}

	private void ShowSkillList()
	{
		int defaultSkillCount = APIUIHeroInfo.DefaultSkillCount;
		selectIndexSkill = ((selectIndexSkill != -1) ? selectIndexSkill : 0);
		_preSelectedSkill = null;
		irregularList.RefillCells(defaultSkillCount);
	}

	private void OnSkillChanged(UIN_HeroSkillUnit item, int index)
	{
		item.onClick = OnSkillClicked;
		item.Show(heroData, index);
		bool flag = index == selectIndexSkill;
		item.SetSelected(flag);
		if (flag)
		{
			_preSelectedSkill = item;
			ShowSelectdSkill(GetHeroSkillByIndex(index));
		}
	}

	private void OnSkillClicked(int index, UIN_HeroSkillUnit item)
	{
		if (selectIndexSkill != index)
		{
			_preSelectedSkill?.SetSelected(selected: false);
			item.SetSelected(selected: true);
			_preSelectedSkill = item;
			selectIndexSkill = index;
			ShowSelectdSkill(GetHeroSkillByIndex(index));
		}
	}

	private void ShowSelectdSkill(HeroSkill heroSkill)
	{
		this.heroSkill = heroSkill;
		ShowSkillBase();
		bool flag = IsCanUp();
		if (flag)
		{
			ShowSkillUp();
			ShowSkillUpCostMoney();
		}
		else
		{
			costMoney.Hide();
		}
		ui.btnPreview.SetActive(IsCanPreview());
		ui.upgrade.SetActive(flag);
		ui.maxLv.SetActive(heroSkill.isMaxLv);
		ui.upNeed.SetActive(flag);
		ui.notEnoughLvTip.SetActive(heroSkill.belongHero.level < heroSkill.cfgLv.UpNeedHeroLv);
	}

	private bool IsCanUp()
	{
		if (heroSkill.isUnlock)
		{
			return !heroSkill.isMaxLv;
		}
		return false;
	}

	private bool IsCanPreview()
	{
		if (heroSkill.lv == 1)
		{
			return !heroSkill.isMaxLv;
		}
		return true;
	}

	private void ShowSkillBase()
	{
		_currentSkillTip.Show(heroSkill);
	}

	private void ShowSkillUp()
	{
		bool active = IsCanUp() && heroSkill.belongHero.level >= heroSkill.cfgLv.UpNeedHeroLv;
		ui.btnUp.SetActive(active);
		int totalCount = heroSkill.cfgLv.Cost.Count / 2;
		costItems.RefillCells(totalCount);
		upgradeSkillPreview.Clear();
		upgradeSkillPreview.Sync(heroSkill.cid, heroSkill.lv + 1, heroSkill.isUnlock);
		_upgradeSkillTip.Show(upgradeSkillPreview);
	}

	private void ShowSkillUpCostMoney()
	{
		costMoney.Hide();
		if (heroSkill.cfgLv.GoldCost.Count > 0)
		{
			costMoney.Show(heroSkill.cfgLv.GoldCost.get_Item(0), heroSkill.cfgLv.GoldCost.get_Item(1));
		}
	}

	private void OnClickPreview()
	{
		UD_HeroSkillLvPreview uD_HeroSkillLvPreview = UD_HeroSkillLvPreview.NewFromPool();
		uD_HeroSkillLvPreview.Sync(heroData, heroSkill.cid);
		OpenUI<UISkillLvPreview>(uD_HeroSkillLvPreview);
	}

	private void OnClickUp()
	{
		if (!costMoney.CheckIsEnough())
		{
			return;
		}
		IReadOnlyList<int> cost = heroSkill.cfgLv.Cost;
		for (int i = 0; i < cost.Count; i += 2)
		{
			int num = cost.get_Item(i);
			int num2 = cost.get_Item(i + 1);
			if (Singleton<ItemModule>.Instance.GetNum(num) < num2)
			{
				CfgItem cfgItem = TableCenter.item.Get(num);
				NoticeModule.ShowNoticeNoCall(20010, cfgItem.Name);
				return;
			}
		}
		SendUp().Forget();
	}

	private async UniTaskVoid SendUp()
	{
		if ((await HeroModule.NetCore.CS_upSkill(heroData.cid, heroSkill.cid)).IsSuccess)
		{
			NoticeModule.ShowNoticeNoCall(APIUIHeroInfo.NoticeCid_SuccesUpHeroSkill);
			heroSkill.UpLv();
			if (isActive)
			{
				ShowSkillList();
			}
		}
	}

	private void OnCostItemChanged(UIN_CostItem item, int index)
	{
		int num = index * 2;
		int itemCid = heroSkill.cfgLv.Cost.get_Item(num);
		int numCost = heroSkill.cfgLv.Cost.get_Item(num + 1);
		item.Show(itemCid, numCost);
	}
}
