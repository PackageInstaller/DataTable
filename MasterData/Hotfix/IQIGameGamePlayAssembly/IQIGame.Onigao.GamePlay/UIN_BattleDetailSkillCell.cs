using System;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_BattleDetailSkillCell : UIBaseNode
{
	protected class UIB_UIN_BattleDetailSkillCell
	{
		public ExImage icon { get; protected set; }

		public ExToggle skillCell { get; protected set; }

		public GameObject empty { get; protected set; }

		public GameObject skillItem { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("icon", out var value);
			icon = value;
			__binding.TryGetVariableValue<ExToggle>("skillCell", out var value2);
			skillCell = value2;
			__binding.TryGetVariableValue<GameObject>("empty", out var value3);
			empty = value3;
			__binding.TryGetVariableValue<GameObject>("skillItem", out var value4);
			skillItem = value4;
		}
	}

	public SkillViewComponent.SkillView skill;

	private Action<SkillViewComponent.SkillView> _onSelected;

	private ExToggleGroup _group;

	protected UIB_UIN_BattleDetailSkillCell ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public ExToggle toggle => ui.skillCell;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_BattleDetailSkillCell();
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
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		if ((bool)_group)
		{
			_group.UnregisterToggle(toggle);
		}
	}

	public void Initialize(Action<SkillViewComponent.SkillView> onSelected, ExToggleGroup group)
	{
		_onSelected = onSelected;
		toggle.isOn = false;
		toggle.onValueChanged.RemoveListener(OnSelect);
		toggle.onValueChanged.AddListener(OnSelect);
		_group = group;
		if ((bool)group)
		{
			toggle.group = group;
			group.RegisterToggle(toggle);
		}
	}

	public void Refresh(SkillViewComponent.SkillView skill, bool setIcon = true)
	{
		this.skill = skill;
		bool flag = skill != null;
		ui.empty.SetActive(!flag);
		ui.skillItem.SetActive(flag);
		if (skill != null)
		{
			CfgSkill cfgSkill = TableCenter.skill.Get(skill.skillID);
			if (cfgSkill != null && !string.IsNullOrEmpty(cfgSkill.Icon) && setIcon)
			{
				SetImageSprite(ui.icon, cfgSkill.Icon_fullPath);
			}
		}
	}

	private void OnSelect(bool active)
	{
		if (active)
		{
			_onSelected?.Invoke(skill);
		}
	}
}
