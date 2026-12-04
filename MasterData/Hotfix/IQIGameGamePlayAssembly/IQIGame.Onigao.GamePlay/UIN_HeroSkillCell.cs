using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_HeroSkillCell : UIBaseNode
{
	protected class UIB_UIN_HeroSkillCell
	{
		public ExText name { get; protected set; }

		public ExImage icon { get; protected set; }

		public ExText lv { get; protected set; }

		public GameObject lockRoot { get; protected set; }

		public GameObject lvRoot { get; protected set; }

		public ExButton btnMain { get; protected set; }

		public ExImage bg_02 { get; protected set; }

		public ExImage bg_01 { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("name", out var value);
			name = value;
			__binding.TryGetVariableValue<ExImage>("icon", out var value2);
			icon = value2;
			__binding.TryGetVariableValue<ExText>("lv", out var value3);
			lv = value3;
			__binding.TryGetVariableValue<GameObject>("lockRoot", out var value4);
			lockRoot = value4;
			__binding.TryGetVariableValue<GameObject>("lvRoot", out var value5);
			lvRoot = value5;
			__binding.TryGetVariableValue<ExButton>("btnMain", out var value6);
			btnMain = value6;
			__binding.TryGetVariableValue<ExImage>("bg_02", out var value7);
			bg_02 = value7;
			__binding.TryGetVariableValue<ExImage>("bg_01", out var value8);
			bg_01 = value8;
		}
	}

	private SkillBaseData _skillData;

	protected UIB_UIN_HeroSkillCell ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_HeroSkillCell();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.btnMain.AddClickEvent(OnClickBtnMain);
	}

	protected override void OnDispose()
	{
	}

	public void Show(SkillBaseData skillData)
	{
		_skillData = skillData;
		if (skillData != null)
		{
			Show();
			ui.lv.text = APIUIHeroInfo.GetSkillLevelStr(skillData.lv, skillData.isMaxLv);
			ui.lvRoot.SetActive(skillData.lv > 0);
			CfgSkill cfgData = skillData.cfgData;
			SetImageSprite(ui.icon, cfgData.Icon_fullPath);
			ui.lockRoot.SetActive(!skillData.isUnlock);
			ShowName("");
			if (cfgData.ElementType > 0)
			{
				SetImageSprite(ui.bg_01, APIUIBattle.GetSkillElementIcon(cfgData.ElementType));
				SetImageSprite(ui.bg_02, APIUIBattle.GetSkillElementIcon(cfgData.ElementType));
			}
			ui.bg_01.SetActive(1 << skillData.cfgData.SkillType != 8);
			ui.bg_02.SetActive(1 << skillData.cfgData.SkillType == 8);
		}
	}

	public void ShowName(string name)
	{
		ui.name.text = name;
	}

	private void OnClickBtnMain()
	{
		UD_SkillTip uData = UD_SkillTip.Create(_skillData);
		OpenUI<UISkillTip>(uData);
	}
}
