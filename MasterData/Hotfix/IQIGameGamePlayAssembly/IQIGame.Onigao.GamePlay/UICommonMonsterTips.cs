using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UICommonMonsterTips : UIBaseWindow
{
	protected class UIB_UICommonMonsterTips
	{
		public GameObject monsterHead { get; protected set; }

		public ExButtonBack button { get; protected set; }

		public GameObject monsterSkill { get; protected set; }

		public GameObject weakItem { get; protected set; }

		public ExText text_Name { get; protected set; }

		public ObjectBinding modelRenderStage { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("monsterHead", out var value);
			monsterHead = value;
			__binding.TryGetVariableValue<ExButtonBack>("button", out var value2);
			button = value2;
			__binding.TryGetVariableValue<GameObject>("monsterSkill", out var value3);
			monsterSkill = value3;
			__binding.TryGetVariableValue<GameObject>("weakItem", out var value4);
			weakItem = value4;
			__binding.TryGetVariableValue<ExText>("text_Name", out var value5);
			text_Name = value5;
			__binding.TryGetVariableValue<ObjectBinding>("modelRenderStage", out var value6);
			modelRenderStage = value6;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UICommonMonsterTips",
		layer = EUILayer.Normal
	};

	private BattleTeamPOD _monsterTeamPOD;

	private ListScrollAdapter<UIN_CommonMonsterHead> _monterHeadCells;

	private ListScrollAdapter<UIN_CommonImage> _weakItemCells;

	private ListScrollAdapter<UIN_CommonMonsterTipsSkill> _skillCells;

	private int _selectIndex;

	private IReadOnlyList<int> _weakTypes;

	private List<int> _skills = new List<int>();

	private int _monsterTeamGroupId;

	private int _monterId;

	private float _powerCoefficient;

	private SingleUIModelRTController _modelRTController;

	private Dictionary<GameObject, UIEntityViewHelper> _entityHelper = new Dictionary<GameObject, UIEntityViewHelper>();

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UICommonMonsterTips ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UICommonMonsterTips();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_monterHeadCells = InitListScroll<UIN_CommonMonsterHead>(ui.monsterHead, OnMonserHeadCellChanged);
		_monterHeadCells.InitSelector(UnitSelectType.ByExToggle, OnMonsterSelected);
		_weakItemCells = InitListScroll<UIN_CommonImage>(ui.weakItem, OnWeakItemCellChanged);
		_skillCells = InitListScroll<UIN_CommonMonsterTipsSkill>(ui.monsterSkill, OnSkillCellChanged);
		_modelRTController = new SingleUIModelRTController(ui.modelRenderStage);
		isLateUpdate = true;
	}

	protected override void OnShow(UIBaseData data)
	{
		if (data is UD_UICommonMonsterTips uD_UICommonMonsterTips)
		{
			_monsterTeamGroupId = uD_UICommonMonsterTips.monsterTeamGroupID;
			_monterId = uD_UICommonMonsterTips.montserId;
			_powerCoefficient = uD_UICommonMonsterTips.powerCoefficient;
		}
		RefreshView();
		_modelRTController.Enable();
	}

	protected override void OnHide()
	{
		_modelRTController.Disable();
		ClearModelAll();
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return UD_UICommonMonsterTips.Create(_monsterTeamGroupId, _monterId);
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

	protected override void OnLateUpdate()
	{
		base.OnLateUpdate();
		if (_modelRTController != null)
		{
			_modelRTController.LateUpdateRender();
		}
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

	private void OnSkillCellChanged(UIN_CommonMonsterTipsSkill cell, int index)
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
		_monsterTeamPOD = UnitFactory.CreateMonsterTeamPOD(monsterTeamID, _powerCoefficient);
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
		_ = battleUnitPOD.attrs[2];
		int configID = battleUnitPOD.configID;
		CfgMonster cfgMonster = TableCenter.monster.Get(configID);
		ui.text_Name.text = cfgMonster.Name;
		ShowBossEntity(cfgMonster);
		_weakTypes = cfgMonster.WeakType;
		_weakItemCells.RefillCells(_weakTypes.Count);
		_skills.Clear();
		for (int i = 0; i < cfgMonster.Skill.Count; i++)
		{
			int num = cfgMonster.Skill.get_Item(i);
			if (!string.IsNullOrEmpty(TableCenter.skill.Get(num).Name))
			{
				_skills.Add(num);
			}
		}
		_skillCells.RefillCells(_skills.Count);
	}

	private void ShowBossEntity(CfgMonster cfgMonster)
	{
		if (cfgMonster == null || string.IsNullOrEmpty(cfgMonster.UIModel))
		{
			RemoveModel(_modelRTController.modelParent.gameObject);
		}
		else
		{
			ShowModel(cfgMonster.UIModel_fullPath, _modelRTController.modelParent.gameObject, PlayIdle);
		}
	}

	private void PlayIdle(UIEntityView entity)
	{
		if ((bool)entity.animator)
		{
			entity.animator.SetBool(AnimationConst.Name_Idle, value: true);
		}
		int configID = _monsterTeamPOD.units.get_Item(_selectIndex).configID;
		CfgMonster cfgMonster = TableCenter.monster.Get(configID);
		float num = cfgMonster.InfoScale;
		if (num <= 0f)
		{
			num = 1f;
		}
		entity.transform.localScale = Vector3.one * num;
		if (cfgMonster.InfoPosition.Count > 1)
		{
			entity.transform.localPosition = new Vector3(cfgMonster.InfoPosition.get_Item(0), cfgMonster.InfoPosition.get_Item(1), 0f);
		}
		else
		{
			entity.transform.localPosition = Vector3.zero;
		}
	}

	private void ShowModel(string assetPath, GameObject parent, Action<UIEntityView> onLoaded = null)
	{
		if (!_entityHelper.TryGetValue(parent, out var value))
		{
			value = UIEntityViewHelper.NewFromPool();
			_entityHelper.set_Item(parent, value);
			value.Sync(onLoaded);
		}
		value.ShowModel(assetPath, parent);
	}

	private void RemoveModel(GameObject parent)
	{
		if (_entityHelper.TryGetValue(parent, out var value))
		{
			value.Put2Pool();
			_entityHelper.Remove(parent);
		}
	}

	private void ClearModelAll()
	{
		foreach (KeyValuePair<GameObject, UIEntityViewHelper> item in _entityHelper)
		{
			item.Value?.Put2Pool();
		}
		_entityHelper.Clear();
	}
}
