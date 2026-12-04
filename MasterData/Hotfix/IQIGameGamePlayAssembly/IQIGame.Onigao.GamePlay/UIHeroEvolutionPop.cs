using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIHeroEvolutionPop : UIBaseWindow
{
	protected class UIB_UIHeroEvolutionPop
	{
		public ExButton btnClose { get; protected set; }

		public ExRawImage imageStar { get; protected set; }

		public GameObject starCurrCell { get; protected set; }

		public GameObject starOldCell { get; protected set; }

		public GameObject feature { get; protected set; }

		public ExText featureName { get; protected set; }

		public ExText featureDesc { get; protected set; }

		public GameObject attributeMouldGrowth { get; protected set; }

		public GameObject attributeMouldBase { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnClose", out var value);
			btnClose = value;
			__binding.TryGetVariableValue<ExRawImage>("imageStar", out var value2);
			imageStar = value2;
			__binding.TryGetVariableValue<GameObject>("starCurrCell", out var value3);
			starCurrCell = value3;
			__binding.TryGetVariableValue<GameObject>("starOldCell", out var value4);
			starOldCell = value4;
			__binding.TryGetVariableValue<GameObject>("feature", out var value5);
			feature = value5;
			__binding.TryGetVariableValue<ExText>("featureName", out var value6);
			featureName = value6;
			__binding.TryGetVariableValue<ExText>("featureDesc", out var value7);
			featureDesc = value7;
			__binding.TryGetVariableValue<GameObject>("attributeMouldGrowth", out var value8);
			attributeMouldGrowth = value8;
			__binding.TryGetVariableValue<GameObject>("attributeMouldBase", out var value9);
			attributeMouldBase = value9;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIHeroEvolutionPop",
		layer = EUILayer.Pop
	};

	private ListScrollAdapter<UIN_CommonAttribute> baseAttrs;

	private ListScrollAdapter<UIN_CommonAttribute> growthAttrs;

	private ListScrollAdapter<UIN_CommonImage> oldStars;

	private ListScrollAdapter<UIN_CommonImage> currStars;

	private HeroData heroData;

	private CfgHeroStar cfgHeroStar;

	private CfgHeroStar lastCfgHeroStar;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIHeroEvolutionPop ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIHeroEvolutionPop();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		baseAttrs = InitListScroll<UIN_CommonAttribute>(ui.attributeMouldBase, OnAttrChanged);
		growthAttrs = InitListScroll<UIN_CommonAttribute>(ui.attributeMouldGrowth, OnGrowthAttrChanged);
		oldStars = InitListScroll<UIN_CommonImage>(ui.starOldCell, OnOldStarChanged);
		currStars = InitListScroll<UIN_CommonImage>(ui.starCurrCell, OnCurrStarChanged);
	}

	protected override void OnShow(UIBaseData data)
	{
		UD_HeroEvolutionPop uD_HeroEvolutionPop = data as UD_HeroEvolutionPop;
		SetData(uD_HeroEvolutionPop.heroData);
		ShowView();
	}

	protected override void OnHide()
	{
		ClearData();
	}

	protected override void AddUGUIListener()
	{
		ui.btnClose.onClick.AddListener(OnClickBtnClose);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void OnClickBtnClose()
	{
		Close();
	}

	private void ClearData()
	{
		heroData = null;
		cfgHeroStar = null;
		lastCfgHeroStar = null;
	}

	private void SetData(HeroData data)
	{
		heroData = data;
		int cid = heroData.cid;
		int star = heroData.star;
		cfgHeroStar = heroData.cfgStar;
		lastCfgHeroStar = TableCenter.heroStar.GetCfg(cid, star - 1);
	}

	private void ShowView()
	{
		ShowStarIcon();
		ShowOldStars();
		ShowCurrStars();
		ShowFeature();
		ShowBaseAttributes();
		ShowGrouthAttributes();
	}

	private void ShowStarIcon()
	{
		CfgSkin cfgSkin = heroData.cfgSkin;
		SetRawImageTexture(ui.imageStar, cfgSkin.UIHeroEvolutionPop_fullPath);
	}

	private void ShowOldStars()
	{
		CfgHeroStar cfgHeroStar = TableCenter.heroStar.MaxCfg(heroData.cid);
		oldStars.RefillCells(Mathf.Min(5, cfgHeroStar.BigStar));
	}

	private void OnOldStarChanged(UIN_CommonImage item, int index)
	{
		int star = lastCfgHeroStar.Star;
		item.SetImage(PathConstant.GetHeroStarImagePath(APIUIHeroInfo.GetHeroStarImages(star)[index]));
	}

	private void ShowCurrStars()
	{
		CfgHeroStar cfgHeroStar = TableCenter.heroStar.MaxCfg(heroData.cid);
		currStars.RefillCells(Mathf.Min(5, cfgHeroStar.BigStar));
	}

	private void OnCurrStarChanged(UIN_CommonImage item, int index)
	{
		int star = cfgHeroStar.Star;
		item.SetImage(PathConstant.GetHeroStarImagePath(APIUIHeroInfo.GetHeroStarImages(star)[index]));
	}

	private void ShowFeature()
	{
		bool isShowFeature = cfgHeroStar.IsShowFeature;
		if (isShowFeature)
		{
			ui.featureName.text = cfgHeroStar.SkillName;
			ui.featureDesc.text = cfgHeroStar.SkillEffectText;
		}
		ui.feature.SetActive(isShowFeature);
	}

	private void ShowBaseAttributes()
	{
		CfgHeroStar cfgHeroStar = this.cfgHeroStar;
		baseAttrs.RefillCells(cfgHeroStar.AttTypes.Count);
	}

	private void OnAttrChanged(UIN_CommonAttribute item, int index)
	{
		CfgHeroStar cfgHeroStar = this.cfgHeroStar;
		int attrCid = cfgHeroStar.AttTypes.get_Item(index);
		int num = cfgHeroStar.AttValues.get_Item(index);
		int num2 = lastCfgHeroStar.AttValues.get_Item(index);
		int num3 = num - num2;
		int num4 = num - num3;
		item.Show(attrCid, num4);
		int colorIndex = -1;
		if (num4 < num)
		{
			colorIndex = 1;
		}
		else if (num4 > num)
		{
			colorIndex = 0;
		}
		item.ShowCompare(num, colorIndex);
	}

	private void ShowGrouthAttributes()
	{
		CfgHeroStar cfgHeroStar = this.cfgHeroStar;
		growthAttrs.RefillCells(cfgHeroStar.AttTypes.Count);
	}

	private void OnGrowthAttrChanged(UIN_CommonAttribute item, int index)
	{
		CfgHeroStar cfgHeroStar = this.cfgHeroStar;
		int attrCid = cfgHeroStar.AttTypes.get_Item(index);
		float num = lastCfgHeroStar.DeltaAttrValues.get_Item(index);
		float num2 = cfgHeroStar.DeltaAttrValues.get_Item(index);
		item.Show(attrCid, num, 0f, isGrow: true);
		int colorIndex = -1;
		if (num < num2)
		{
			colorIndex = 1;
		}
		else if (num > num2)
		{
			colorIndex = 0;
		}
		item.ShowCompare(num2, colorIndex, isGrow: true);
	}
}
