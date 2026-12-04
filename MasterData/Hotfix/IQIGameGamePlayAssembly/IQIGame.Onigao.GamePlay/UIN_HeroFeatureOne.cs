using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_HeroFeatureOne : UIBaseNode
{
	protected class UIB_UIN_HeroFeatureOne
	{
		public ExImage image { get; protected set; }

		public ExText textTitle { get; protected set; }

		public ExText textDesc { get; protected set; }

		public ExText conditionText { get; protected set; }

		public GameObject star { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("image", out var value);
			image = value;
			__binding.TryGetVariableValue<ExText>("textTitle", out var value2);
			textTitle = value2;
			__binding.TryGetVariableValue<ExText>("textDesc", out var value3);
			textDesc = value3;
			__binding.TryGetVariableValue<ExText>("conditionText", out var value4);
			conditionText = value4;
			__binding.TryGetVariableValue<GameObject>("star", out var value5);
			star = value5;
		}
	}

	private ListScrollAdapter<UIN_CommonDarkLight> _listStar;

	private UD_HereFeature _hereFeature;

	protected UIB_UIN_HeroFeatureOne ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_HeroFeatureOne();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_listStar = InitListScroll<UIN_CommonDarkLight>(ui.star, OnStarChanged);
	}

	public void Show(UD_HereFeature data)
	{
		_hereFeature = data;
		if (_hereFeature != null)
		{
			Show();
			CfgHeroStar cfgStar = _hereFeature.cfgStar;
			ui.textTitle.text = cfgStar.SkillName;
			ui.textDesc.text = cfgStar.ShowFeatureText;
			bool flag = !_hereFeature.isUnlock;
			ui.conditionText.text = (flag ? APIUIHeroInfo.GetFeatureUnlockStr(_hereFeature.nBigStarInCfg) : APIUIHeroInfo.GetFeatureUnlockedStr());
			_listStar.RefillCells(_hereFeature.nBigStarInCfg);
			SetImageSprite(ui.image, APIUIHeroInfo.GetHeroFeatureIcon(_hereFeature.cfgStar.Star));
		}
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void OnStarChanged(UIN_CommonDarkLight item, int index)
	{
		item.Show(isLight: true);
	}

	protected override void OnDispose()
	{
	}
}
