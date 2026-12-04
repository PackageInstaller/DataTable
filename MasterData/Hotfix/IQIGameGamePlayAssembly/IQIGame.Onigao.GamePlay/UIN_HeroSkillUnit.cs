using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_HeroSkillUnit : UIBaseNode
{
	protected class UIB_UIN_HeroSkillUnit
	{
		public ExImage icon { get; protected set; }

		public ExText lv { get; protected set; }

		public GameObject lockRoot { get; protected set; }

		public GameObject select { get; protected set; }

		public ExButton btnMain { get; protected set; }

		public ExImage bg_01 { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("icon", out var value);
			icon = value;
			__binding.TryGetVariableValue<ExText>("lv", out var value2);
			lv = value2;
			__binding.TryGetVariableValue<GameObject>("lockRoot", out var value3);
			lockRoot = value3;
			__binding.TryGetVariableValue<GameObject>("select", out var value4);
			select = value4;
			__binding.TryGetVariableValue<ExButton>("btnMain", out var value5);
			btnMain = value5;
			__binding.TryGetVariableValue<ExImage>("bg_01", out var value6);
			bg_01 = value6;
		}
	}

	private int _skillIndex;

	public Action<int, UIN_HeroSkillUnit> onClick;

	protected UIB_UIN_HeroSkillUnit ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_HeroSkillUnit();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		ui.btnMain.onClick.AddListener(OnClickSelf);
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
		onClick = null;
	}

	public void Show(HeroData heroData, int skillIndex)
	{
		_skillIndex = skillIndex;
		Show();
		SkillBaseData skillBaseData = heroData.skills.get_Item(heroData.cfgData.DefaultSkill.get_Item(skillIndex));
		ui.lv.text = APIUIHeroInfo.GetSkillLevelStr(skillBaseData.lv, skillBaseData.isMaxLv);
		SetImageSprite(ui.icon, skillBaseData.cfgData.Icon_fullPath);
		if (skillBaseData.cfgData.ElementType > 0)
		{
			SetImageSprite(ui.bg_01, APIUIBattle.GetSkillElementIcon(skillBaseData.cfgData.ElementType));
		}
		ui.lockRoot.SetActive(!skillBaseData.isUnlock);
		SetSelected(selected: false);
	}

	private void OnClickSelf()
	{
		onClick?.Invoke(_skillIndex, this);
	}

	public void SetSelected(bool selected)
	{
		ui.select.SetActive(selected);
	}
}
