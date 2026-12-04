using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_CommonHeroHead : UIBaseNode
{
	protected class UIB_UIN_CommonHeroHead
	{
		public ExImage frameQuality { get; protected set; }

		public ExImage imageIcon { get; protected set; }

		public GameObject starRoot { get; protected set; }

		public GameObject star { get; protected set; }

		public ExText textLv { get; protected set; }

		public GameObject classType { get; protected set; }

		public ExImage classTypeIcon { get; protected set; }

		public GameObject attributeType { get; protected set; }

		public ExImage attributeTypeIcon { get; protected set; }

		public GameObject tagWorking { get; protected set; }

		public GameObject tagUsed { get; protected set; }

		public GameObject gobjSelected { get; protected set; }

		public ExImage imageBg { get; protected set; }

		public ExToggle toggleHeroHead { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("frameQuality", out var value);
			frameQuality = value;
			__binding.TryGetVariableValue<ExImage>("imageIcon", out var value2);
			imageIcon = value2;
			__binding.TryGetVariableValue<GameObject>("starRoot", out var value3);
			starRoot = value3;
			__binding.TryGetVariableValue<GameObject>("star", out var value4);
			star = value4;
			__binding.TryGetVariableValue<ExText>("textLv", out var value5);
			textLv = value5;
			__binding.TryGetVariableValue<GameObject>("classType", out var value6);
			classType = value6;
			__binding.TryGetVariableValue<ExImage>("classTypeIcon", out var value7);
			classTypeIcon = value7;
			__binding.TryGetVariableValue<GameObject>("attributeType", out var value8);
			attributeType = value8;
			__binding.TryGetVariableValue<ExImage>("attributeTypeIcon", out var value9);
			attributeTypeIcon = value9;
			__binding.TryGetVariableValue<GameObject>("tagWorking", out var value10);
			tagWorking = value10;
			__binding.TryGetVariableValue<GameObject>("tagUsed", out var value11);
			tagUsed = value11;
			__binding.TryGetVariableValue<GameObject>("gobjSelected", out var value12);
			gobjSelected = value12;
			__binding.TryGetVariableValue<ExImage>("imageBg", out var value13);
			imageBg = value13;
			__binding.TryGetVariableValue<ExToggle>("toggleHeroHead", out var value14);
			toggleHeroHead = value14;
		}
	}

	private ListScrollAdapter<UIN_CommonDarkLight> _listStar;

	private int bigStar;

	protected UIB_UIN_CommonHeroHead ui { get; set; }

	public HeroData heroData { get; private set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_CommonHeroHead();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		ui.tagUsed.SetActive(value: false);
		ui.tagWorking.SetActive(value: false);
		_listStar = InitListScroll<UIN_CommonDarkLight>(ui.star, OnStarChanged);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnDispose()
	{
		bigStar = 0;
	}

	public void Show(HeroData heroData)
	{
		_Show(heroData);
	}

	private bool _Show(HeroData heroData)
	{
		this.heroData = heroData;
		if (heroData == null)
		{
			Hide();
			return false;
		}
		Show();
		ui.tagUsed.SetActive(value: false);
		ui.tagWorking.SetActive(value: false);
		CfgHero cfgData = heroData.cfgData;
		CfgSkin cfgSkin = heroData.cfgSkin;
		bigStar = heroData.cfgStar.BigStar;
		SetImageSprite(ui.imageIcon, cfgSkin.HeadIcon_fullPath);
		_listStar.RefillCells(5);
		SetLv(heroData.level);
		SetImageSprite(ui.classTypeIcon, APIUIHeroInfo.GetHeroClassTypeIcon(cfgData.HeroClass));
		SetImageSprite(ui.attributeTypeIcon, APIUIFormationPopup.GetHeroElementTypeIcon(heroData.cfgData.HeroElementType));
		(string, string) heroSmallCellBgByBigStar = APIUIHeroList.GetHeroSmallCellBgByBigStar(bigStar);
		if (!string.IsNullOrEmpty(heroSmallCellBgByBigStar.Item1))
		{
			SetImageSprite(ui.imageBg, heroSmallCellBgByBigStar.Item1);
			SetImageSprite(ui.frameQuality, heroSmallCellBgByBigStar.Item2);
		}
		gameObject.name = "CommonHeroHead_" + heroData.cid;
		return true;
	}

	public void ShowFormation(HeroData heroData, bool isStateCurrPos, bool isStateWorking)
	{
		if (_Show(heroData))
		{
			ShowFormationState(isStateCurrPos, isStateWorking);
		}
	}

	public void ShowFormationState(bool isStateCurrPos, bool isStateWorking)
	{
		ui.tagUsed.SetActive(isStateCurrPos);
		ui.tagWorking.SetActive(isStateWorking);
	}

	private void OnStarChanged(UIN_CommonDarkLight item, int index)
	{
		int num = index + 1;
		bool isLight = bigStar >= num;
		item.Show(isLight);
	}

	private void SetLv(int lv)
	{
		ui.textLv.text = lv.ToString();
	}

	public void SetSelected(bool selected)
	{
		ui.gobjSelected.SetActive(selected);
	}

	public void EnabledToggle(bool top)
	{
		ui.toggleHeroHead.enabled = top;
	}
}
