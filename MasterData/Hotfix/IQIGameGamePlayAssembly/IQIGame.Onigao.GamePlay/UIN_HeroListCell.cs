using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_HeroListCell : UIBaseNode
{
	protected class UIB_UIN_HeroListCell
	{
		public ExButton heroListCell { get; protected set; }

		public ExImage classTypeIcon { get; protected set; }

		public ExImage icon { get; protected set; }

		public GameObject baseInfo { get; protected set; }

		public GameObject lv { get; protected set; }

		public GameObject star { get; protected set; }

		public GameObject selectRoot { get; protected set; }

		public GameObject lockRoot { get; protected set; }

		public ExImage img_BG { get; protected set; }

		public ExImage img_BG2 { get; protected set; }

		public ExImage elementTypeIcon { get; protected set; }

		public DynamicRedDotComponent dynamicRedDot { get; protected set; }

		public GameObject content { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("heroListCell", out var value);
			heroListCell = value;
			__binding.TryGetVariableValue<ExImage>("classTypeIcon", out var value2);
			classTypeIcon = value2;
			__binding.TryGetVariableValue<ExImage>("icon", out var value3);
			icon = value3;
			__binding.TryGetVariableValue<GameObject>("baseInfo", out var value4);
			baseInfo = value4;
			__binding.TryGetVariableValue<GameObject>("lv", out var value5);
			lv = value5;
			__binding.TryGetVariableValue<GameObject>("star", out var value6);
			star = value6;
			__binding.TryGetVariableValue<GameObject>("selectRoot", out var value7);
			selectRoot = value7;
			__binding.TryGetVariableValue<GameObject>("lockRoot", out var value8);
			lockRoot = value8;
			__binding.TryGetVariableValue<ExImage>("img_BG", out var value9);
			img_BG = value9;
			__binding.TryGetVariableValue<ExImage>("img_BG2", out var value10);
			img_BG2 = value10;
			__binding.TryGetVariableValue<ExImage>("elementTypeIcon", out var value11);
			elementTypeIcon = value11;
			__binding.TryGetVariableValue<DynamicRedDotComponent>("dynamicRedDot", out var value12);
			dynamicRedDot = value12;
			__binding.TryGetVariableValue<GameObject>("content", out var value13);
			content = value13;
		}
	}

	private ListScrollAdapter<UIN_CommonDarkLight> listStar;

	private UIN_CommonTitleValue lvTitVal;

	private int heroTypeTab;

	public HeroData heroData { get; private set; }

	protected UIB_UIN_HeroListCell ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_HeroListCell();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		listStar = InitListScroll<UIN_CommonDarkLight>(ui.star, OnStarChanged);
		lvTitVal = InitChildNode<UIN_CommonTitleValue>(ui.lv);
		ui.heroListCell.onClick.AddListener(OnClickSelf);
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
		ui.dynamicRedDot.RemoveSelf();
	}

	public void Show(HeroData data, int heroTypeTab)
	{
		heroData = data;
		this.heroTypeTab = heroTypeTab;
		if (heroData == null)
		{
			return;
		}
		Show();
		CfgHero cfgData = heroData.cfgData;
		bool isGeted = heroData.isGeted;
		int skinCid = heroData.skinCid;
		CfgSkin cfgSkin = TableCenter.skin.Get(skinCid);
		SetImageSprite(ui.icon, cfgSkin.PortraitIcon_fullPath);
		SetImageSprite(ui.classTypeIcon, APIUIHeroInfo.GetHeroClassTypeIcon(cfgData.HeroClass));
		SetImageSprite(ui.elementTypeIcon, APIUIFormationPopup.GetHeroElementTypeIcon(cfgData.HeroElementType));
		listStar.RefillCells(0);
		lvTitVal.Hide();
		ui.heroListCell.text = Singleton<HeroModule>.Instance.GetHeroName(heroData);
		if (isGeted)
		{
			listStar.RefillCells(5);
			string levelLabelEN = APICommon.GetLevelLabelEN();
			string strValue = heroData.level.ToString();
			lvTitVal.Show(strValue, levelLabelEN);
		}
		ui.content.SetActive(isGeted);
		ui.lockRoot.SetActive(!isGeted);
		if (heroData.cfgStar != null)
		{
			(string, string) heroCellBgByBigStar = APIUIHeroList.GetHeroCellBgByBigStar(heroData.cfgStar.BigStar);
			if (!string.IsNullOrEmpty(heroCellBgByBigStar.Item1))
			{
				SetImageSprite(ui.img_BG, heroCellBgByBigStar.Item1);
				SetImageSprite(ui.img_BG2, heroCellBgByBigStar.Item2);
			}
		}
		else
		{
			LogGame.LogError($"英雄{heroData.cid}未找到星级配置");
		}
		if (heroData.isGeted)
		{
			ui.dynamicRedDot.Refresh(RedDotId.HeroItem, heroData.cid);
		}
		gameObject.name = "HeroListCell_" + heroData.cid;
	}

	private void OnStarChanged(UIN_CommonDarkLight item, int index)
	{
		int num = 5 - index;
		bool isLight = (heroData.cfgStar?.BigStar ?? 0) >= num;
		item.Show(isLight);
	}

	protected virtual void OnClickSelf()
	{
		UD_HeroInfo uData = UD_HeroInfo.NewFromPool().Sync(heroData, isShowList: true, heroTypeTab);
		OpenUI<UIHeroInfo>(uData);
	}
}
