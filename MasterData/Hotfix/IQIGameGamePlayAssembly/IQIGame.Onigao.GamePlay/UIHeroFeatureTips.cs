using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIHeroFeatureTips : UIBaseWindow
{
	protected class UIB_UIHeroFeatureTips
	{
		public ExButton btn_Close { get; protected set; }

		public ExText textTitle { get; protected set; }

		public GameObject feature { get; protected set; }

		public ExText title1Text { get; protected set; }

		public ExText title1Desc { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btn_Close", out var value);
			btn_Close = value;
			__binding.TryGetVariableValue<ExText>("textTitle", out var value2);
			textTitle = value2;
			__binding.TryGetVariableValue<GameObject>("feature", out var value3);
			feature = value3;
			__binding.TryGetVariableValue<ExText>("title1Text", out var value4);
			title1Text = value4;
			__binding.TryGetVariableValue<ExText>("title1Desc", out var value5);
			title1Desc = value5;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIHeroFeatureTips",
		layer = EUILayer.Pop
	};

	private ListScrollAdapter<UIN_HeroFeatureOne> listFeature;

	private HeroData heroData;

	private List<UD_HereFeature> listDataHeroFreature;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIHeroFeatureTips ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIHeroFeatureTips();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		listFeature = InitListScroll<UIN_HeroFeatureOne>(ui.feature, OnFeatureChanged);
		ui.btn_Close.onClick.AddListener(Close);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		OnClearData();
	}

	protected override void OnDispose()
	{
	}

	private void OnClearData()
	{
		if (listDataHeroFreature != null)
		{
			foreach (UD_HereFeature item in listDataHeroFreature)
			{
				item.Put2Pool();
			}
		}
		listDataHeroFreature = null;
	}

	protected override void OnShow(UIBaseData data)
	{
		UD_HeroFeatureTip uD_HeroFeatureTip = data as UD_HeroFeatureTip;
		heroData = uD_HeroFeatureTip.heroData;
		if (heroData != null)
		{
			CfgHeroStar cfgStar = heroData.cfgStar;
			ui.title1Text.text = cfgStar.SkillName;
			ui.title1Desc.text = cfgStar.SkillEffectText;
			listDataHeroFreature = Singleton<HeroModule>.Instance.GetHeroFeatureCfgStars(heroData.cid, heroData.star);
			List<UD_HereFeature> list = listDataHeroFreature;
			listFeature.RefillCells(list.Count);
		}
	}

	private void OnFeatureChanged(UIN_HeroFeatureOne item, int index)
	{
		UD_HereFeature data = listDataHeroFreature.get_Item(index);
		item.Show(data);
	}
}
