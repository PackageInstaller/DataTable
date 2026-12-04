using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_CommonHeroBustCell : UIBaseNode
{
	protected class UIB_UIN_CommonHeroBustCell
	{
		public ExImage imgPortrait { get; protected set; }

		public ExImage imgElementType { get; protected set; }

		public ExImage imgClassType { get; protected set; }

		public GameObject tagCurFormIndex { get; protected set; }

		public GameObject tagInFormation { get; protected set; }

		public ExText textName { get; protected set; }

		public ExText textLv { get; protected set; }

		public ExImage imgQuality { get; protected set; }

		public GameObject star { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("imgPortrait", out var value);
			imgPortrait = value;
			__binding.TryGetVariableValue<ExImage>("imgElementType", out var value2);
			imgElementType = value2;
			__binding.TryGetVariableValue<ExImage>("imgClassType", out var value3);
			imgClassType = value3;
			__binding.TryGetVariableValue<GameObject>("tagCurFormIndex", out var value4);
			tagCurFormIndex = value4;
			__binding.TryGetVariableValue<GameObject>("tagInFormation", out var value5);
			tagInFormation = value5;
			__binding.TryGetVariableValue<ExText>("textName", out var value6);
			textName = value6;
			__binding.TryGetVariableValue<ExText>("textLv", out var value7);
			textLv = value7;
			__binding.TryGetVariableValue<ExImage>("imgQuality", out var value8);
			imgQuality = value8;
			__binding.TryGetVariableValue<GameObject>("star", out var value9);
			star = value9;
		}
	}

	private ListScrollAdapter<UIN_CommonDarkLight> _listStar;

	private int _bigStar;

	protected UIB_UIN_CommonHeroBustCell ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_CommonHeroBustCell();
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

	public void Show(HeroData heroData, FormationPositionType posType = FormationPositionType.None)
	{
		Show();
		_bigStar = heroData.cfgStar.BigStar;
		string heroName = Singleton<HeroModule>.Instance.GetHeroName(heroData);
		RefreshView(heroData.cid, heroData.skinCid, heroData.star, heroName, heroData.level, posType);
	}

	public void Show(FormationHeroInfoPOD formationHeroInfo, FormationPositionType posType = FormationPositionType.None)
	{
		Show();
		CfgHero cfgHero = TableCenter.hero.Get(formationHeroInfo.cid);
		RefreshView(formationHeroInfo.cid, formationHeroInfo.skinCid, formationHeroInfo.star, cfgHero.Name, formationHeroInfo.level, posType);
	}

	private void RefreshView(int heroCid, int skinCid, int star, string name, int level, FormationPositionType posType = FormationPositionType.None)
	{
		CfgHero cfgHero = TableCenter.hero.Get(heroCid);
		CfgHeroStar cfg = TableCenter.heroStar.GetCfg(heroCid, star);
		CfgSkin cfgSkin = TableCenter.skin.Get(skinCid);
		_bigStar = cfg.BigStar;
		SetImageSprite(ui.imgPortrait, cfgSkin.FormationHeadIcon_fullPath);
		SetImageSprite(ui.imgElementType, APIUIFormationPopup.GetHeroElementTypeIcon(cfgHero.HeroElementType));
		SetImageSprite(ui.imgClassType, APIUIHeroInfo.GetHeroClassTypeIcon(cfgHero.HeroClass));
		SetImageSprite(ui.imgQuality, APIUIFormationPopup.GetFormationCellQualityImgByBigStar(cfg.BigStar));
		ui.textName.text = name;
		ui.textLv.text = APIUIFormation.GetHeroLvText(level);
		ui.tagCurFormIndex.SetActive(posType == FormationPositionType.RightOnThisPos);
		ui.tagInFormation.SetActive(posType == FormationPositionType.InFormation && posType != FormationPositionType.RightOnThisPos);
		_listStar.RefillCells(5);
		gameObject.name = "CommonHeroBustCell_" + heroCid;
	}

	private void OnStarChanged(UIN_CommonDarkLight item, int index)
	{
		item.Show(index < _bigStar);
	}
}
