using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_SkillDetail : UIBase
{
	private static int _MAX_USE_ITEMS = 3;

	[Header("顶部技能详情")]
	public UILabel uiLabel_branchTipRootDetail;

	public UI2DSprite uiSprite_bottomIcon;

	public UI2DSprite uiSprite_bottomLevelBg;

	public UILabel uiLabel_bottomLevel;

	public UILabel uiLabel_bottomName;

	public UILabel uiLabel_bottomType;

	public GameObject[] arrObj_skillCD = new GameObject[2];

	public UILabel[] arrLabel_skillCD = new UILabel[2];

	[Header("底部升级消耗")]
	public Transform trans_bottomUp;

	public UIGrid grid_cost;

	public UIComponent_item[] arrComp_costItems = new UIComponent_item[_MAX_USE_ITEMS];

	public GameObject uiObj_unlockCondition;

	public GameObject uiObj_cantUpgradeTipNode;

	public UILabel uiLabel_cantUpgrade;

	public UILabel uiLabel_costCoin;

	public UINode_Coin uINode_Coin;

	public DEffect_Toggle toggle_preview;

	public UI2DSprite sprite_toggle;

	public UIController uIController;

	private int _buddyLevel;

	private bool _costEnough = true;

	private int _skillLevel;

	private Ctrl_SkillUpgrade _ctrl_skill;

	private bool isIncludeNext;

	private GameData_Skill _gameDataSkill;

	private Skill _skill;

	private GameData_SkillLevel _curSkillLevel;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SkillUpgrade_UpdateSkillTip>(CallBack_UpdateSkillTip);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Skill_SetBuddyLevel>(CallBack_SetBuddyLevel);
		_ctrl_skill = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_SkillUpgrade>();
		_ctrl_skill.RP_InitCharacterInfo();
		isIncludeNext = GLMisc.CheckTagNotValid("UI_SkillDetail_ShowPreview");
		UpdatePreviewToggle();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SkillUpgrade_UpdateSkillTip>(CallBack_UpdateSkillTip);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Skill_SetBuddyLevel>(CallBack_SetBuddyLevel);
	}

	public void CB_ClickLevelUp()
	{
		if (!_costEnough)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Localization.Get("UI_SkillDetail_NotEnough"),
				string.Empty
			});
		}
		else
		{
			_ctrl_skill.RP_Proto_skillLevelUp(null);
		}
	}

	public override void BackRefreshUI()
	{
		base.BackRefreshUI();
		if (_curSkillLevel != null)
		{
			RefreshSkillLevelTipInfo(_curSkillLevel);
		}
	}

	private void CallBack_UpdateSkillTip(GameData_Skill skillData, Skill skill, bool isOut)
	{
		if (skillData != null && skill != null)
		{
			_skill = skill;
			_gameDataSkill = skillData;
			RefreshSkillTipInfo(skillData, skill, isOut);
		}
	}

	private void CallBack_SetBuddyLevel(int buddylevel)
	{
		_buddyLevel = buddylevel;
	}

	private void RefreshSkillTipInfo(GameData_Skill skillData, Skill skill, bool isOut)
	{
		List<GameData_SkillLevel> skillLevels = DataMisc.GetSkillLevels(skillData.ID);
		if (MonoSingleton<UIAtlasMgr>.Valid())
		{
			uiSprite_bottomIcon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Skill.GetSprite(skillData.icon);
		}
		uiLabel_bottomName.text = skillData.name;
		string text = skill.RawLevel + ((skill.AwakenLevelUp > 0) ? CommonColor.WColor("+" + skill.AwakenLevelUp, "d0ff95") : string.Empty);
		uiLabel_bottomLevel.text = text;
		_skillLevel = skill.RawLevel;
		RefreshSkillDetail();
		GLMisc.SetText(uiLabel_bottomType, GLMisc.GetSkillTypeText(skillData.showType));
		if (((skillData.showType == 6 || skillData.showType == 7 || skillLevels.Count <= skill.RawLevel) | isOut) && (skillData.showType == 6 || skillData.showType == 7))
		{
			GLMisc.SetActive(uiSprite_bottomLevelBg, in_enable: false);
			GLMisc.SetActive(uiLabel_bottomLevel, in_enable: false);
		}
		GLMisc.SetActive(trans_bottomUp, in_enable: false);
		RefreshSkillCdInfo(skillLevels, skill.RawLevel);
		uIController.Switch(0);
		if (skill.RawLevel == 0 || skillLevels.Count == 0)
		{
			return;
		}
		if (skill.RawLevel > skillLevels.Count)
		{
			uIController.Switch(1);
			return;
		}
		GLMisc.SetActive(trans_bottomUp, in_enable: true);
		if (skillLevels.get_Item(skill.RawLevel - 1).charLevel > _buddyLevel)
		{
			GLMisc.SetActive(uiObj_cantUpgradeTipNode, in_enable: true);
			GLMisc.SetActive(uiObj_unlockCondition, in_enable: false);
			uiLabel_cantUpgrade.text = Localization.Get("CS_AutoExportText53") + skillLevels.get_Item(skill.RawLevel - 1).charLevel + Localization.Get("CS_AutoExportText54");
		}
		else
		{
			GLMisc.SetActive(uiObj_unlockCondition, in_enable: true);
			GLMisc.SetActive(uiObj_cantUpgradeTipNode, in_enable: false);
		}
		GameData_SkillLevel curSkillLevel = skillLevels.get_Item(skill.RawLevel - 1);
		RefreshSkillLevelTipInfo(curSkillLevel);
	}

	private void RefreshSkillCdInfo(List<GameData_SkillLevel> skillLevels, int rawLevel)
	{
		if (skillLevels == null)
		{
			return;
		}
		int num = ((rawLevel > 0) ? (rawLevel - 1) : 0);
		if (num >= skillLevels.Count)
		{
			num = skillLevels.Count - 1;
		}
		GLMisc.SetActive(arrObj_skillCD, in_enable: false);
		string[] array = skillLevels.get_Item(num).tag.Split('|');
		if (array == null || array.Length == 0)
		{
			return;
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != null && array[i] != "")
			{
				GLMisc.SetActive(arrObj_skillCD[i], in_enable: true);
				arrLabel_skillCD[i].text = array[i];
			}
		}
	}

	private void RefreshSkillLevelTipInfo(GameData_SkillLevel curSkillLevel)
	{
		_curSkillLevel = curSkillLevel;
		if (string.IsNullOrEmpty(curSkillLevel.costItems))
		{
			return;
		}
		List<VecInt2> list = GLMisc.ParseMultiVec2FromStr_noCache(curSkillLevel.costItems);
		if (list.Count <= 0)
		{
			return;
		}
		_costEnough = true;
		int num = 0;
		GLMisc.HideAllChild(grid_cost.transform);
		uINode_Coin.RefreshCoin(2);
		for (int i = 0; i < list.Count; i++)
		{
			int x = list.get_Item(i).x;
			int y = list.get_Item(i).y;
			int myItemNumber = DataMisc.GetMyItemNumber(x);
			if (x != 2)
			{
				GameData_Item _itemData = Singleton<DataHub>.Get().GetData<GameData_Item>(x);
				GLMisc.SetActive(arrComp_costItems[num], in_enable: true);
				arrComp_costItems[num].RefreshData(_itemData, (GameObject obj) =>
				{
					CommonUI.ShowCommonItemTips(_itemData);
				});
				arrComp_costItems[num].RefreshColorCount(myItemNumber, y);
				num++;
			}
			else
			{
				GLMisc.SetText(uiLabel_costCoin, (myItemNumber < y) ? CommonColor.WRed(y) : y.ToString());
			}
			if (myItemNumber < y)
			{
				_costEnough = false;
			}
		}
		grid_cost.Reposition();
	}

	private void RefreshSkillDetail()
	{
		if (_gameDataSkill != null && _skill != null)
		{
			DataMisc.GetSkillLevels(_gameDataSkill.ID);
			bool isMax = _skill.RawLevelWithAwake >= 12;
			uiLabel_branchTipRootDetail.text = "[FFFFFF]" + GLMisc.ParseSkillEffectText(_skill.RawLevelWithAwake, _gameDataSkill.descEffect, isIncludeNext, isMax) + "[-]";
		}
	}

	public void CB_ClickNextLevelPreview()
	{
		isIncludeNext = !isIncludeNext;
		UpdatePreviewToggle();
		if (isIncludeNext)
		{
			GLMisc.SetTagNotValid("UI_SkillDetail_ShowPreview");
		}
		else
		{
			GLMisc.SetTagVaild("UI_SkillDetail_ShowPreview");
		}
		RefreshSkillDetail();
	}

	private void UpdatePreviewToggle()
	{
		toggle_preview.SwitchTo(isIncludeNext ? 1 : 0);
		if (isIncludeNext)
		{
			GLMisc.SetColor(sprite_toggle, CommonColor.C_FF8560);
		}
		else
		{
			GLMisc.SetColor(sprite_toggle, CommonColor.C_FFFFFF);
		}
	}
}
