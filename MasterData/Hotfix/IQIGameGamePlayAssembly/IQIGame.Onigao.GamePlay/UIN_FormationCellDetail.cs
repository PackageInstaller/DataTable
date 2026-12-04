using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_FormationCellDetail : UIBaseNode
{
	protected class UIB_UIN_FormationCellDetail
	{
		public ExRawImage imgPortrait { get; protected set; }

		public ExText textRoleName { get; protected set; }

		public ExImage imgQuality { get; protected set; }

		public GameObject star { get; protected set; }

		public ExText textLv { get; protected set; }

		public ExImage attributeTypeIcon { get; protected set; }

		public ExImage classTypeIcon { get; protected set; }

		public ExText textFightPower { get; protected set; }

		public RectTransform model3DRoot { get; protected set; }

		public GameObject empty { get; protected set; }

		public GameObject info { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExRawImage>("imgPortrait", out var value);
			imgPortrait = value;
			__binding.TryGetVariableValue<ExText>("textRoleName", out var value2);
			textRoleName = value2;
			__binding.TryGetVariableValue<ExImage>("imgQuality", out var value3);
			imgQuality = value3;
			__binding.TryGetVariableValue<GameObject>("star", out var value4);
			star = value4;
			__binding.TryGetVariableValue<ExText>("textLv", out var value5);
			textLv = value5;
			__binding.TryGetVariableValue<ExImage>("attributeTypeIcon", out var value6);
			attributeTypeIcon = value6;
			__binding.TryGetVariableValue<ExImage>("classTypeIcon", out var value7);
			classTypeIcon = value7;
			__binding.TryGetVariableValue<ExText>("textFightPower", out var value8);
			textFightPower = value8;
			__binding.TryGetVariableValue<RectTransform>("model3DRoot", out var value9);
			model3DRoot = value9;
			__binding.TryGetVariableValue<GameObject>("empty", out var value10);
			empty = value10;
			__binding.TryGetVariableValue<GameObject>("info", out var value11);
			info = value11;
		}
	}

	private ListScrollAdapter<UIN_CommonDarkLight> _listStar;

	private HeroData _heroData;

	protected UIB_UIN_FormationCellDetail ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_FormationCellDetail();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_listStar = InitListScroll<UIN_CommonDarkLight>(ui.star, OnStarChanged);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(HeroData heroData, UIN_FormationSoulCell.ShowMode mode, UIEntityViewHelper entityHelper)
	{
		Show();
		_heroData = heroData;
		ui.info.SetActive(heroData != null);
		ui.empty.SetActive(heroData == null);
		if (heroData != null)
		{
			if (mode == UIN_FormationSoulCell.ShowMode.Type2D)
			{
				SetRawImageTexture(ui.imgPortrait, heroData.cfgSkin.FormationPortraitIcon_fullPath);
			}
			else
			{
				entityHelper.ShowModel(heroData.cfgSkin.UIModel_fullPath, ui.model3DRoot);
			}
			ui.textRoleName.text = Singleton<HeroModule>.Instance.GetHeroName(heroData);
			SetImageSprite(ui.classTypeIcon, APIUIHeroInfo.GetHeroClassTypeIcon(heroData.cfgData.HeroClass));
			SetImageSprite(ui.attributeTypeIcon, APIUIFormationPopup.GetHeroElementTypeIcon(heroData.cfgData.HeroElementType));
			SetImageSprite(ui.imgQuality, APIUIFormationPopup.GetFormationCellQualityImgByBigStar(heroData.cfgStar.BigStar));
			ui.textLv.text = APIUIFormation.GetHeroLvText(heroData.level);
			ui.textFightPower.text = APIUIFormation.GetHeroFightPowerText(heroData.fightPower);
			_listStar.RefillCells(5);
		}
	}

	private void OnStarChanged(UIN_CommonDarkLight item, int index)
	{
		item.Show(index < _heroData.cfgStar.BigStar);
	}
}
