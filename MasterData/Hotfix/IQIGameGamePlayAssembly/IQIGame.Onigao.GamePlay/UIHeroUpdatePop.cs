using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIHeroUpdatePop : UIBaseWindow
{
	protected class UIB_UIHeroUpdatePop
	{
		public ExButton btnClose { get; protected set; }

		public ExText lvValue { get; protected set; }

		public ExText lvNextValue { get; protected set; }

		public GameObject gobjLevelCap { get; protected set; }

		public GameObject gobjLevelUp { get; protected set; }

		public GameObject gobjAattributeTip { get; protected set; }

		public GameObject gobjAttribute { get; protected set; }

		public GameObject gobjUnlockSkill { get; protected set; }

		public GameObject gobjUnlockSkin { get; protected set; }

		public ExImage iconSkill { get; protected set; }

		public ExImage iconSkin { get; protected set; }

		public ExText textSkil { get; protected set; }

		public ExText textSkin { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnClose", out var value);
			btnClose = value;
			__binding.TryGetVariableValue<ExText>("lvValue", out var value2);
			lvValue = value2;
			__binding.TryGetVariableValue<ExText>("lvNextValue", out var value3);
			lvNextValue = value3;
			__binding.TryGetVariableValue<GameObject>("gobjLevelCap", out var value4);
			gobjLevelCap = value4;
			__binding.TryGetVariableValue<GameObject>("gobjLevelUp", out var value5);
			gobjLevelUp = value5;
			__binding.TryGetVariableValue<GameObject>("gobjAattributeTip", out var value6);
			gobjAattributeTip = value6;
			__binding.TryGetVariableValue<GameObject>("gobjAttribute", out var value7);
			gobjAttribute = value7;
			__binding.TryGetVariableValue<GameObject>("gobjUnlockSkill", out var value8);
			gobjUnlockSkill = value8;
			__binding.TryGetVariableValue<GameObject>("gobjUnlockSkin", out var value9);
			gobjUnlockSkin = value9;
			__binding.TryGetVariableValue<ExImage>("iconSkill", out var value10);
			iconSkill = value10;
			__binding.TryGetVariableValue<ExImage>("iconSkin", out var value11);
			iconSkin = value11;
			__binding.TryGetVariableValue<ExText>("textSkil", out var value12);
			textSkil = value12;
			__binding.TryGetVariableValue<ExText>("textSkin", out var value13);
			textSkin = value13;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIHeroUpdatePop",
		layer = EUILayer.Normal
	};

	private ListScrollAdapter<UIN_HeroUpLevelAttribute> upAttribues;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIHeroUpdatePop ui { get; set; }

	private UD_HeroUpLv uiData => _data as UD_HeroUpLv;

	protected override void BeforeInit()
	{
		ui = new UIB_UIHeroUpdatePop();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		upAttribues = InitListScroll<UIN_HeroUpLevelAttribute>(ui.gobjAttribute, OnAtributeChanged);
		ui.btnClose.onClick.AddListener(Close);
	}

	protected override void OnShow(UIBaseData data)
	{
		if (uiData != null)
		{
			ShowCommon();
			if (uiData.isUpAwaken)
			{
				ShowUpHeroAwakenLevel();
			}
			else
			{
				ShowUpHeroLevel();
			}
		}
	}

	protected override void OnHide()
	{
	}

	protected override void OnDispose()
	{
	}

	private void ShowCommon()
	{
		int num = (uiData.isUpAwaken ? uiData.heroData.level : uiData.lastLv);
		int num2 = (uiData.isUpAwaken ? uiData.heroData.maxLv : uiData.heroData.level);
		ui.lvValue.text = num.ToString();
		ui.lvNextValue.text = num2.ToString();
		ui.gobjLevelCap.SetActive(uiData.isUpAwaken);
		ui.gobjLevelUp.SetActive(!uiData.isUpAwaken);
		ui.gobjAattributeTip.SetActive(value: false);
		ui.gobjUnlockSkill.SetActive(value: false);
		ui.gobjUnlockSkin.SetActive(value: false);
	}

	private void ShowUpHeroLevel()
	{
		int totalCount = APIUIHeroInfo.UpLevelShowAttributeIds.Length;
		upAttribues.RefillCells(totalCount);
		ui.gobjAattributeTip.SetActive(value: true);
	}

	private void OnAtributeChanged(UIN_HeroUpLevelAttribute item, int index)
	{
		int num = APIUIHeroInfo.UpLevelShowAttributeIds[index];
		int attributeValue = uiData.GetAttributeValue(index);
		int attr = uiData.heroData.GetAttr(num);
		item.Show(num, attributeValue, attr);
	}

	private void ShowUpHeroAwakenLevel()
	{
		CfgHeroAwaken cfgAwaken = uiData.heroData.cfgAwaken;
		ShowUnlockSkin(cfgAwaken);
		ShowUnlockSkill(cfgAwaken);
	}

	private void ShowUnlockSkin(CfgHeroAwaken cfgAwaken)
	{
		int unlockHeroSkin = cfgAwaken.UnlockHeroSkin;
		bool flag = unlockHeroSkin > 0;
		if (flag)
		{
			CfgSkin cfgSkin = TableCenter.skin.Get(unlockHeroSkin);
			SetImageSprite(ui.iconSkin, cfgSkin.HeadIcon_fullPath);
			ui.textSkin.text = cfgSkin.Name;
		}
		ui.gobjUnlockSkin.SetActive(flag);
	}

	private void ShowUnlockSkill(CfgHeroAwaken cfgAwaken)
	{
		_ = cfgAwaken.UnlockHomelandSkillID;
		bool active = false;
		ui.gobjUnlockSkin.SetActive(active);
	}
}
