using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIBattleDetail : UIBaseWindow
{
	protected class UIB_UIBattleDetail
	{
		public ExToggleGroup button_Head { get; protected set; }

		public ExButtonBack button_Close { get; protected set; }

		public GameObject uIN_BattleHeroDetailHead { get; protected set; }

		public GameObject heroDetail { get; protected set; }

		public GameObject enemyDetail { get; protected set; }

		public ExCanvas panel_Left { get; protected set; }

		public GameObject hero_Detail { get; protected set; }

		public GameObject hero_Skill { get; protected set; }

		public ExToggle toggle_Team01 { get; protected set; }

		public ExToggle toggle_Team02 { get; protected set; }

		public ExToggle toggle_Hero01 { get; protected set; }

		public ExToggle toggle_Hero02 { get; protected set; }

		public ObjectBinding modelRenderStage { get; protected set; }

		public GameObject titleHero { get; protected set; }

		public GameObject titleEnemy { get; protected set; }

		public GameObject fx_Blue { get; protected set; }

		public GameObject fx_Red { get; protected set; }

		public GameObject parent3D { get; protected set; }

		public GameObject monster_Skill { get; protected set; }

		public GameObject monster_Detail { get; protected set; }

		public ExToggle toggle_MonsterSkill { get; protected set; }

		public ExToggle toggle_MonsterDetail { get; protected set; }

		public ExCanvas fX_RoldBG { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExToggleGroup>("button_Head", out var value);
			button_Head = value;
			__binding.TryGetVariableValue<ExButtonBack>("button_Close", out var value2);
			button_Close = value2;
			__binding.TryGetVariableValue<GameObject>("uIN_BattleHeroDetailHead", out var value3);
			uIN_BattleHeroDetailHead = value3;
			__binding.TryGetVariableValue<GameObject>("heroDetail", out var value4);
			heroDetail = value4;
			__binding.TryGetVariableValue<GameObject>("enemyDetail", out var value5);
			enemyDetail = value5;
			__binding.TryGetVariableValue<ExCanvas>("panel_Left", out var value6);
			panel_Left = value6;
			__binding.TryGetVariableValue<GameObject>("hero_Detail", out var value7);
			hero_Detail = value7;
			__binding.TryGetVariableValue<GameObject>("hero_Skill", out var value8);
			hero_Skill = value8;
			__binding.TryGetVariableValue<ExToggle>("toggle_Team01", out var value9);
			toggle_Team01 = value9;
			__binding.TryGetVariableValue<ExToggle>("toggle_Team02", out var value10);
			toggle_Team02 = value10;
			__binding.TryGetVariableValue<ExToggle>("toggle_Hero01", out var value11);
			toggle_Hero01 = value11;
			__binding.TryGetVariableValue<ExToggle>("toggle_Hero02", out var value12);
			toggle_Hero02 = value12;
			__binding.TryGetVariableValue<ObjectBinding>("modelRenderStage", out var value13);
			modelRenderStage = value13;
			__binding.TryGetVariableValue<GameObject>("titleHero", out var value14);
			titleHero = value14;
			__binding.TryGetVariableValue<GameObject>("titleEnemy", out var value15);
			titleEnemy = value15;
			__binding.TryGetVariableValue<GameObject>("fx_Blue", out var value16);
			fx_Blue = value16;
			__binding.TryGetVariableValue<GameObject>("fx_Red", out var value17);
			fx_Red = value17;
			__binding.TryGetVariableValue<GameObject>("parent3D", out var value18);
			parent3D = value18;
			__binding.TryGetVariableValue<GameObject>("monster_Skill", out var value19);
			monster_Skill = value19;
			__binding.TryGetVariableValue<GameObject>("monster_Detail", out var value20);
			monster_Detail = value20;
			__binding.TryGetVariableValue<ExToggle>("toggle_MonsterSkill", out var value21);
			toggle_MonsterSkill = value21;
			__binding.TryGetVariableValue<ExToggle>("toggle_MonsterDetail", out var value22);
			toggle_MonsterDetail = value22;
			__binding.TryGetVariableValue<ExCanvas>("fX_RoldBG", out var value23);
			fX_RoldBG = value23;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIBattleDetail",
		parentPath = "Battle",
		layer = EUILayer.Normal,
		isFullScreen = true,
		blurType = UIBlurType.Scene,
		blurDownSampling = 2
	};

	private Dictionary<GameObject, UIEntityViewHelper> _entityHelper = new Dictionary<GameObject, UIEntityViewHelper>();

	private readonly List<int> _displayUnitGuids = new List<int>();

	private int showTeamIndex = -1;

	private int _heroPageIndex;

	private int _monsterPageIndex;

	private Dictionary<long, ItemEquipmentData> equipCache = new Dictionary<long, ItemEquipmentData>();

	private UIItemPool<UIN_BattleDetailHead> _teamHeadPool;

	private UIN_BattleHeroDetail _heroDetail;

	private UIN_BattleHeroSkill _heroSkill;

	private UIN_BattleMonsterSkill _monsterSkill;

	private UIN_BattleMonsterDetail _monsterDetail;

	private SingleUIModelRTController _modelRTController;

	private UnitView _unit;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIBattleDetail ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void OnShow(UIBaseData data)
	{
		int num = 0;
		int roleID = 0;
		if (data is UD_BattleDetail uD_BattleDetail)
		{
			num = uD_BattleDetail.teamIndex;
			roleID = uD_BattleDetail.roleID;
		}
		showTeamIndex = -1;
		_heroPageIndex = 0;
		_monsterPageIndex = 0;
		ShowTeamByIndex(num, roleID);
		if (num == 0)
		{
			ui.toggle_Team01.isOn = true;
			ui.toggle_Hero01.isOn = true;
		}
		else
		{
			ui.toggle_Team02.isOn = true;
			ui.toggle_MonsterSkill.isOn = true;
		}
		ShowPage(0);
		_modelRTController.Enable();
	}

	protected override void OnHide()
	{
		_modelRTController.Disable();
		_teamHeadPool.HideAll();
		_displayUnitGuids.Clear();
		ClearModelAll();
	}

	protected override void BeforeInit()
	{
		ui = new UIB_UIBattleDetail();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_teamHeadPool = new UIItemPool<UIN_BattleDetailHead>(ui.uIN_BattleHeroDetailHead, this);
		_heroDetail = InitChildNode<UIN_BattleHeroDetail>(ui.hero_Detail);
		_heroSkill = InitChildNode<UIN_BattleHeroSkill>(ui.hero_Skill);
		_monsterSkill = InitChildNode<UIN_BattleMonsterSkill>(ui.monster_Skill);
		_monsterDetail = InitChildNode<UIN_BattleMonsterDetail>(ui.monster_Detail);
		_modelRTController = new SingleUIModelRTController(ui.modelRenderStage);
		isLateUpdate = true;
	}

	protected override void AddUGUIListener()
	{
		ui.toggle_Team01.onValueChanged.AddListener(OnClick_toggle_selfTeam);
		ui.toggle_Team02.onValueChanged.AddListener(OnClick_toggle_enemyTeam);
		ui.button_Close.onClick.AddListener(Close);
		ui.toggle_Hero01.onValueChanged.AddListener(OnToggleChanged_HeroDetail);
		ui.toggle_Hero02.onValueChanged.AddListener(OnToggleChanged_HeroSkill);
		ui.toggle_MonsterSkill.onValueChanged.AddListener(OnToggleChanged_MonsterSkill);
		ui.toggle_MonsterDetail.onValueChanged.AddListener(OnToggleChanged_MonsterDetail);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnShow()
	{
		base.OnShow();
		ParticleSystemRenderer[] componentsInChildren = ui.fx_Blue.GetComponentsInChildren<ParticleSystemRenderer>();
		foreach (ParticleSystemRenderer particleSystemRenderer in componentsInChildren)
		{
			if (particleSystemRenderer != null && particleSystemRenderer.enabled)
			{
				particleSystemRenderer.sortingLayerName = ui.fX_RoldBG.sortingLayerName;
				particleSystemRenderer.sortingOrder = ui.fX_RoldBG.sortingOrder;
			}
		}
		componentsInChildren = ui.fx_Red.GetComponentsInChildren<ParticleSystemRenderer>();
		foreach (ParticleSystemRenderer particleSystemRenderer2 in componentsInChildren)
		{
			if (particleSystemRenderer2 != null && particleSystemRenderer2.enabled)
			{
				particleSystemRenderer2.sortingLayerName = ui.fX_RoldBG.sortingLayerName;
				particleSystemRenderer2.sortingOrder = ui.fX_RoldBG.sortingOrder;
			}
		}
	}

	protected override void OnDispose()
	{
	}

	protected override void OnLateUpdate()
	{
		base.OnLateUpdate();
		if (_modelRTController != null)
		{
			_modelRTController.LateUpdateRender();
		}
	}

	private void OnClick_toggle_selfTeam(bool isOn)
	{
		if (isOn)
		{
			OnClick_DetailTeam(0);
		}
	}

	private void OnClick_toggle_enemyTeam(bool isOn)
	{
		if (isOn)
		{
			OnClick_DetailTeam(1);
		}
	}

	private void OnClick_DetailTeam(int teamIndex)
	{
		ShowTeamByIndex(teamIndex, 0);
	}

	private void OnToggleChanged_HeroDetail(bool active)
	{
		if (active && showTeamIndex == 0)
		{
			ShowPage(0);
		}
	}

	private void OnToggleChanged_HeroSkill(bool active)
	{
		if (active && showTeamIndex == 0)
		{
			ShowPage(1);
		}
	}

	private void OnToggleChanged_MonsterSkill(bool active)
	{
		if (active && showTeamIndex != 0)
		{
			ShowPage(0);
		}
	}

	private void OnToggleChanged_MonsterDetail(bool active)
	{
		if (active && showTeamIndex != 0)
		{
			ShowPage(1);
		}
	}

	private void ShowTeamByIndex(int teamIndex, int roleID)
	{
		if (showTeamIndex != teamIndex)
		{
			showTeamIndex = teamIndex;
			RefreshTeam(roleID);
			ui.fx_Red.SetActive(showTeamIndex == 0);
			ui.fx_Blue.SetActive(showTeamIndex == 1);
		}
	}

	private void RefreshTeam(int showRoleID)
	{
		bool flag = showTeamIndex == 0;
		BattleData data = Singleton<BattleManager>.Instance.ctrl.data;
		BattleTeamView battleTeamView = data.teams.get_Item(showTeamIndex);
		_displayUnitGuids.Clear();
		for (int i = 0; i < battleTeamView.units.Count; i++)
		{
			UnitView unitView = battleTeamView.units.get_Item(i);
			if (!(unitView is TotemView) && unitView.configID != 0)
			{
				_displayUnitGuids.Add(unitView.guid);
			}
		}
		int num = Math.Max(_teamHeadPool.activeCount, _displayUnitGuids.Count);
		int num2 = 0;
		int num3 = 0;
		while (num3 < num)
		{
			if (num3 >= _displayUnitGuids.Count)
			{
				if (num3 >= _teamHeadPool.activeCount)
				{
					break;
				}
				UIN_BattleDetailHead uIN_BattleDetailHead = _teamHeadPool.listItems.get_Item(num3);
				ui.button_Head.UnregisterToggle(uIN_BattleDetailHead.toggle);
				_teamHeadPool.HideOne(uIN_BattleDetailHead);
				continue;
			}
			int num4 = num3++;
			UIN_BattleDetailHead uIN_BattleDetailHead2;
			if (num4 >= _teamHeadPool.activeCount)
			{
				uIN_BattleDetailHead2 = _teamHeadPool.GetOne();
				uIN_BattleDetailHead2.RegisterButton(num4, ShowRole);
				ui.button_Head.RegisterToggle(uIN_BattleDetailHead2.toggle);
			}
			else
			{
				uIN_BattleDetailHead2 = _teamHeadPool.listItems.get_Item(num4);
			}
			int num5 = _displayUnitGuids.get_Item(num4);
			UnitView unit = data.GetUnit(num5);
			if (unit == null)
			{
				LogGame.LogError($"UIBattleDetail.RefreshTeam unit not found, guid = {num5}");
				return;
			}
			if (unit.configID == showRoleID)
			{
				num2 = num4;
			}
			bool flag2 = unit.unitType == EUnitType.Hero;
			uIN_BattleDetailHead2.Refresh(flag2, flag2 ? unit.skinID : unit.configID);
		}
		ui.heroDetail.SetActive(flag);
		ui.enemyDetail.SetActive(!flag);
		if (flag)
		{
			switch (_heroPageIndex)
			{
			case 0:
				ui.toggle_Hero01.isOn = true;
				break;
			case 1:
				ui.toggle_Hero02.isOn = true;
				break;
			}
			ShowPage(_heroPageIndex);
		}
		else
		{
			switch (_monsterPageIndex)
			{
			case 0:
				ui.toggle_MonsterSkill.isOn = true;
				break;
			case 1:
				ui.toggle_MonsterDetail.isOn = true;
				break;
			}
			ShowPage(_monsterPageIndex);
		}
		ui.titleHero.SetActive(flag);
		ui.titleEnemy.SetActive(!flag);
		if (num2 >= 0 && num2 < _teamHeadPool.activeCount)
		{
			ExToggle toggle = _teamHeadPool.listItems.get_Item(num2).toggle;
			if (toggle.isOn)
			{
				ShowRole(num2);
			}
			else
			{
				toggle.isOn = true;
			}
		}
	}

	private void ShowPage(int pageIndex)
	{
		if (showTeamIndex == 0)
		{
			_monsterSkill.Hide();
			_monsterDetail.Hide();
			_heroPageIndex = pageIndex;
			switch (pageIndex)
			{
			case 0:
				_heroDetail.Show();
				_heroSkill.Hide();
				break;
			case 1:
				_heroDetail.Hide();
				_heroSkill.Show();
				break;
			case 2:
				_heroDetail.Hide();
				_heroSkill.Hide();
				break;
			}
		}
		else
		{
			_heroDetail.Hide();
			_heroSkill.Hide();
			_monsterPageIndex = pageIndex;
			switch (pageIndex)
			{
			case 0:
				_monsterSkill.Show();
				_monsterDetail.Hide();
				break;
			case 1:
				_monsterSkill.Hide();
				_monsterDetail.Show();
				break;
			}
		}
	}

	private void ShowRole(int index)
	{
		if (index < 0 || index >= _displayUnitGuids.Count)
		{
			LogGame.LogError($"UIBattleDetail.ShowRole index out of range, index = {index}, count = {_displayUnitGuids.Count}");
			return;
		}
		bool flag = showTeamIndex == 0;
		int num = _displayUnitGuids.get_Item(index);
		UnitView unit = Singleton<BattleManager>.Instance.ctrl.data.GetUnit(num);
		if (unit == null)
		{
			LogGame.LogError($"UIBattleDetail.ShowRole unit not found, guid = {num}");
			return;
		}
		_unit = unit;
		string text = "";
		string text2 = "";
		if (unit.unitType == EUnitType.Hero)
		{
			CfgSkin cfgSkin = TableCenter.skin.Get(unit.skinID);
			text = (string.IsNullOrEmpty(cfgSkin.MiniL2D) ? string.Empty : cfgSkin.MiniL2D_fullPath);
			_ = cfgSkin.HeadIcon_fullPath;
			_ = cfgSkin.Name;
			text2 = cfgSkin.UIModel_fullPath;
		}
		else
		{
			CfgMonster cfgMonster = TableCenter.monster.Get(unit.configID);
			if (!string.IsNullOrEmpty(cfgMonster.MonsterPrefab))
			{
				text = cfgMonster.MonsterPrefab_fullPath;
			}
			_ = cfgMonster.MonsterHeadIcon_fullPath;
			text2 = cfgMonster.UIModel_fullPath;
			_ = cfgMonster.Name;
		}
		if (string.IsNullOrEmpty(text))
		{
			RemoveModel(ui.panel_Left.gameObject);
		}
		else
		{
			ShowModel(text, ui.panel_Left.gameObject);
		}
		ui.parent3D.SetActive(unit.unitType == EUnitType.Monster);
		if (unit.unitType == EUnitType.Monster)
		{
			if (!string.IsNullOrEmpty(text2))
			{
				ShowModel(text2, _modelRTController.modelParent.gameObject, OnMonsterModelLoaded);
			}
			else
			{
				RemoveModel(_modelRTController.modelParent.gameObject);
			}
		}
		if (flag)
		{
			_heroDetail.RefreshHeroDetail(_unit);
			RefreshHeroSkillData(unit);
		}
		else
		{
			RefreshMonsterData(unit);
		}
	}

	private void RefreshMonsterData(UnitView unit)
	{
		CfgMonster cfgMonster = TableCenter.monster.Get(unit.configID);
		SkillViewComponent component = unit.GetComponent<SkillViewComponent>(ETComponentType.SkillViewComponent);
		_monsterSkill.RefreshMonsterSkill(cfgMonster?.Name ?? string.Empty, unit.weaknessTypeList, component?.allSkills);
		_monsterDetail.RefreshMonsterDetail(unit);
	}

	private void RefreshHeroSkillData(UnitView unit)
	{
		List<SkillViewComponent.SkillView> list = ListPool<SkillViewComponent.SkillView>.Get();
		SkillViewComponent component = unit.GetComponent<SkillViewComponent>(ETComponentType.SkillViewComponent);
		if (component != null)
		{
			for (int i = 0; i < component.allSkills.Count; i++)
			{
				SkillViewComponent.SkillView skillView = component.allSkills.get_Item(i);
				CfgSkill cfgSkill = TableCenter.skill.Get(skillView.skillID);
				if (cfgSkill != null && cfgSkill.SkillSlot > 0)
				{
					list.Add(skillView);
				}
			}
		}
		_heroSkill.RefreshSkillList(list);
		ListPool<SkillViewComponent.SkillView>.Put(list);
	}

	private void ShowModel(string assetPath, GameObject parent, Action<UIEntityView> onLoaded = null)
	{
		if (!_entityHelper.TryGetValue(parent, out var value))
		{
			value = UIEntityViewHelper.NewFromPool();
			_entityHelper.set_Item(parent, value);
		}
		value.Sync(onLoaded);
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

	private void OnMonsterModelLoaded(UIEntityView entity)
	{
		if ((bool)entity.animator)
		{
			entity.animator.SetBool(AnimationConst.Name_BattleIdle, value: true);
		}
		if (_unit.unitType == EUnitType.Monster)
		{
			CfgMonster cfgMonster = TableCenter.monster.Get(_unit.configID);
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
	}
}
