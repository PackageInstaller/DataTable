using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UITowerMonsterTips : UIBaseWindow
{
	protected class UIB_UITowerMonsterTips
	{
		public GameObject monsterHead { get; protected set; }

		public ExButtonBack button { get; protected set; }

		public GameObject monsterSkill { get; protected set; }

		public ExText text_Num { get; protected set; }

		public GameObject weakItem { get; protected set; }

		public ExText text_Name { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("monsterHead", out var value);
			monsterHead = value;
			__binding.TryGetVariableValue<ExButtonBack>("button", out var value2);
			button = value2;
			__binding.TryGetVariableValue<GameObject>("monsterSkill", out var value3);
			monsterSkill = value3;
			__binding.TryGetVariableValue<ExText>("text_Num", out var value4);
			text_Num = value4;
			__binding.TryGetVariableValue<GameObject>("weakItem", out var value5);
			weakItem = value5;
			__binding.TryGetVariableValue<ExText>("text_Name", out var value6);
			text_Name = value6;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UITowerMonsterTips",
		layer = EUILayer.Normal
	};

	private BattleTeamPOD _monsterTeamPOD;

	private ListScrollAdapter<UIN_CommonMonsterHead> _monterHeadCells;

	private ListScrollAdapter<UIN_CommonImage> _weakItemCells;

	private ListScrollAdapter<UIN_TowerMonsterTipsSkill> _skillCells;

	private int _selectIndex;

	private IReadOnlyList<int> _weakTypes;

	private List<int> _skills = new List<int>();

	private int _monsterTeamGroupId;

	private int _monterId;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UITowerMonsterTips ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UITowerMonsterTips();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_monterHeadCells = InitListScroll<UIN_CommonMonsterHead>(ui.monsterHead, OnMonserHeadCellChanged);
		_monterHeadCells.InitSelector(UnitSelectType.ByExToggle, OnMonsterSelected);
		_weakItemCells = InitListScroll<UIN_CommonImage>(ui.weakItem, OnWeakItemCellChanged);
		_skillCells = InitListScroll<UIN_TowerMonsterTipsSkill>(ui.monsterSkill, OnSkillCellChanged);
	}

	protected override void OnShow(UIBaseData data)
	{
		if (data is UD_TowerMonsterTips uD_TowerMonsterTips)
		{
			_monsterTeamGroupId = uD_TowerMonsterTips.monsterTeamGroupID;
			_monterId = uD_TowerMonsterTips.montserId;
		}
		RefreshView();
	}

	protected override void OnHide()
	{
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return UD_TowerMonsterTips.Create(_monsterTeamGroupId, _monterId);
	}

	protected override void AddUGUIListener()
	{
		ui.button.onClick.AddListener(OnButtonClick);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		_skills.Clear();
	}

	private void OnButtonClick()
	{
		Close();
	}

	private void OnWeakItemCellChanged(UIN_CommonImage cell, int index)
	{
		string weakNessIcon = APIUIBattle.GetWeakNessIcon((EWeaknessType)_weakTypes.get_Item(index));
		cell.SetImage(weakNessIcon);
	}

	private void OnMonserHeadCellChanged(UIN_CommonMonsterHead cell, int index)
	{
		BattleUnitPOD battleUnitPOD = _monsterTeamPOD.units.get_Item(index);
		cell.Show(battleUnitPOD.configID);
	}

	private void OnMonsterSelected(int index, UIN_CommonMonsterHead node, bool isOn)
	{
		if (isOn)
		{
			_selectIndex = index;
			RefreshSelectMonster();
		}
	}

	private void OnSkillCellChanged(UIN_TowerMonsterTipsSkill cell, int index)
	{
		cell.Show(_skills.get_Item(index));
	}

	private void RefreshView()
	{
		if (_monsterTeamGroupId <= 0)
		{
			return;
		}
		CfgMonsterTeamGroup cfgMonsterTeamGroup = TableCenter.monsterTeamGroup.Get(_monsterTeamGroupId);
		if (cfgMonsterTeamGroup.MonsterTeamID.Count > 1)
		{
			LogGame.LogWarning($"MonsterteamGroup 表 id = {_monsterTeamGroupId}; 怪物队伍配置有误，怪物队伍长度超过1");
		}
		int monsterTeamID = cfgMonsterTeamGroup.MonsterTeamID.get_Item(0);
		_monsterTeamPOD = UnitFactory.CreateMonsterTeamPOD(monsterTeamID);
		_selectIndex = 0;
		if (_monterId > 0)
		{
			_selectIndex = _monsterTeamPOD.units.FindIndex((BattleUnitPOD unit) => unit.configID == _monterId);
		}
		_monterHeadCells.RefillCells(_monsterTeamPOD.units.Count, _selectIndex);
	}

	private void RefreshSelectMonster()
	{
		BattleUnitPOD battleUnitPOD = _monsterTeamPOD.units.get_Item(_selectIndex);
		int num = battleUnitPOD.attrs[2];
		ui.text_Num.text = num.ToString();
		int configID = battleUnitPOD.configID;
		CfgMonster cfgMonster = TableCenter.monster.Get(configID);
		ui.text_Name.text = cfgMonster.Name;
		_weakTypes = cfgMonster.WeakType;
		_weakItemCells.RefillCells(_weakTypes.Count);
		_skills.Clear();
		for (int i = 0; i < cfgMonster.Skill.Count; i++)
		{
			int num2 = cfgMonster.Skill.get_Item(i);
			if (!string.IsNullOrEmpty(TableCenter.skill.Get(num2).Name))
			{
				_skills.Add(num2);
			}
		}
		_skillCells.RefillCells(_skills.Count);
	}
}
