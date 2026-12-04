using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_BattleMonsterSkill : UIBaseNode
{
	protected class UIB_UIN_BattleMonsterSkill
	{
		public GameObject uIN_MonsterSkill { get; protected set; }

		public ExText text_lName { get; protected set; }

		public GameObject[] weaknessPoint { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("uIN_MonsterSkill", out var value);
			uIN_MonsterSkill = value;
			__binding.TryGetVariableValue<ExText>("text_lName", out var value2);
			text_lName = value2;
			Variable variableByName = __binding.GetVariableByName("weaknessPoint");
			weaknessPoint = new GameObject[variableByName?.arrayValueCount ?? 0];
			for (int i = 0; i < weaknessPoint.Length; i++)
			{
				weaknessPoint[i] = variableByName.variableArray.GetValue<GameObject>(i);
			}
		}
	}

	private ListScrollAdapter<UIN_BattleDetailMonsterSkill> _monsterSkillList;

	private readonly List<int> _weaknessTypes = new List<int>();

	private readonly List<(int skillID, int lv)> _skills = new List<(int, int)>();

	private string _monsterName;

	protected UIB_UIN_BattleMonsterSkill ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_BattleMonsterSkill();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_monsterSkillList = InitListScroll<UIN_BattleDetailMonsterSkill>(ui.uIN_MonsterSkill, OnMonsterSkillChanged);
	}

	protected override void OnShow()
	{
		RefreshMonsterUI();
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

	public void RefreshMonsterSkill(string monsterName, IReadOnlyList<int> weaknessTypes, IReadOnlyList<SkillViewComponent.SkillView> skills)
	{
		_monsterName = monsterName ?? string.Empty;
		_weaknessTypes.Clear();
		if (weaknessTypes != null)
		{
			for (int i = 0; i < weaknessTypes.Count; i++)
			{
				_weaknessTypes.Add(weaknessTypes.get_Item(i));
			}
		}
		_skills.Clear();
		if (skills != null)
		{
			for (int j = 0; j < skills.Count; j++)
			{
				SkillViewComponent.SkillView skillView = skills.get_Item(j);
				if (skillView != null)
				{
					CfgSkill cfgSkill = TableCenter.skill.Get(skillView.skillID);
					if (cfgSkill != null && !string.IsNullOrEmpty(cfgSkill.Name))
					{
						_skills.Add((skillView.skillID, skillView.lv));
					}
				}
			}
		}
		_skills.Sort(((int skillID, int lv) x, (int skillID, int lv) y) => x.skillID.CompareTo(y.skillID));
		RefreshMonsterUI();
	}

	private void RefreshMonsterUI()
	{
		ui.text_lName.text = _monsterName;
		for (int i = 0; i < ui.weaknessPoint.Length; i++)
		{
			ui.weaknessPoint[i].SetActive(_weaknessTypes.Contains(i + 1));
		}
		_monsterSkillList.RefillCells(_skills.Count);
	}

	private void OnMonsterSkillChanged(UIN_BattleDetailMonsterSkill item, int index)
	{
		(int, int) tuple = _skills.get_Item(index);
		item.Refresh(tuple.Item1, tuple.Item2);
	}
}
