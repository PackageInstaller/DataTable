using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_BattleHeroSkill : UIBaseNode
{
	protected class UIB_UIN_BattleHeroSkill
	{
		public ExToggleGroup skillCellList { get; protected set; }

		public ExText text_SkillName { get; protected set; }

		public GameObject SkillCostParent { get; protected set; }

		public ExText text_SkillType { get; protected set; }

		public GameObject skillCell1 { get; protected set; }

		public GameObject skillCell2 { get; protected set; }

		public GameObject skillCell3 { get; protected set; }

		public GameObject skillCell4 { get; protected set; }

		public GameObject passiveSkillCell { get; protected set; }

		public GameObject equipCell { get; protected set; }

		public ExImage icon { get; protected set; }

		public GameObject tagItem { get; protected set; }

		public GameObject uIN_BattleSkillDescItem { get; protected set; }

		public ExHrefText skillDesc { get; protected set; }

		public GameObject panel_02 { get; protected set; }

		public GameObject none { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExToggleGroup>("skillCellList", out var value);
			skillCellList = value;
			__binding.TryGetVariableValue<ExText>("text_SkillName", out var value2);
			text_SkillName = value2;
			__binding.TryGetVariableValue<GameObject>("SkillCostParent", out var value3);
			SkillCostParent = value3;
			__binding.TryGetVariableValue<ExText>("text_SkillType", out var value4);
			text_SkillType = value4;
			__binding.TryGetVariableValue<GameObject>("skillCell1", out var value5);
			skillCell1 = value5;
			__binding.TryGetVariableValue<GameObject>("skillCell2", out var value6);
			skillCell2 = value6;
			__binding.TryGetVariableValue<GameObject>("skillCell3", out var value7);
			skillCell3 = value7;
			__binding.TryGetVariableValue<GameObject>("skillCell4", out var value8);
			skillCell4 = value8;
			__binding.TryGetVariableValue<GameObject>("passiveSkillCell", out var value9);
			passiveSkillCell = value9;
			__binding.TryGetVariableValue<GameObject>("equipCell", out var value10);
			equipCell = value10;
			__binding.TryGetVariableValue<ExImage>("icon", out var value11);
			icon = value11;
			__binding.TryGetVariableValue<GameObject>("tagItem", out var value12);
			tagItem = value12;
			__binding.TryGetVariableValue<GameObject>("uIN_BattleSkillDescItem", out var value13);
			uIN_BattleSkillDescItem = value13;
			__binding.TryGetVariableValue<ExHrefText>("skillDesc", out var value14);
			skillDesc = value14;
			__binding.TryGetVariableValue<GameObject>("panel_02", out var value15);
			panel_02 = value15;
			__binding.TryGetVariableValue<GameObject>("none", out var value16);
			none = value16;
		}
	}

	private readonly List<SkillViewComponent.SkillView> _skills = new List<SkillViewComponent.SkillView>();

	private SkillViewComponent.SkillView _curSkill;

	private UIN_BattleDetailSkillCell _selectedSkillCell;

	private UIN_BattleDetailSkillCell _skill1;

	private UIN_BattleDetailSkillCell _skill2;

	private UIN_BattleDetailSkillCell _skill3;

	private UIN_BattleDetailSkillCell _skill4;

	private UIN_BattleDetailSkillCell _passiveSkillCell;

	private UIN_BattleDetailSkillCell _equipCell;

	private ListScrollAdapter<UIN_BattleSkillDescItem> _descList;

	private ListScrollAdapter<UIN_BattleDetailSkillTagItem> _tagList;

	private const int SkillNum = 7;

	private SkillViewComponent.SkillView[] _slots = new SkillViewComponent.SkillView[7];

	private List<int> _skillTags = new List<int>();

	private List<(string, string)> _skillDesc = new List<(string, string)>();

	protected UIB_UIN_BattleHeroSkill ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_BattleHeroSkill();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_skill1 = InitChildNode<UIN_BattleDetailSkillCell>(ui.skillCell1, showFollowParent: true);
		_skill2 = InitChildNode<UIN_BattleDetailSkillCell>(ui.skillCell2, showFollowParent: true);
		_skill3 = InitChildNode<UIN_BattleDetailSkillCell>(ui.skillCell3, showFollowParent: true);
		_skill4 = InitChildNode<UIN_BattleDetailSkillCell>(ui.skillCell4, showFollowParent: true);
		_passiveSkillCell = InitChildNode<UIN_BattleDetailSkillCell>(ui.passiveSkillCell, showFollowParent: true);
		_equipCell = InitChildNode<UIN_BattleDetailSkillCell>(ui.equipCell, showFollowParent: true);
		_descList = InitListScroll<UIN_BattleSkillDescItem>(ui.uIN_BattleSkillDescItem, OnSkillDescChanged);
		_tagList = InitListScroll<UIN_BattleDetailSkillTagItem>(ui.tagItem, OnSkillTagChanged);
		_skill1.Initialize(SelectSkill, ui.skillCellList);
		_skill2.Initialize(SelectSkill, ui.skillCellList);
		_skill3.Initialize(SelectSkill, ui.skillCellList);
		_skill4.Initialize(SelectSkill, ui.skillCellList);
		_passiveSkillCell.Initialize(SelectSkill, ui.skillCellList);
		_equipCell.Initialize(SelectSkill, ui.skillCellList);
		ui.skillCellList.allowSwitchOff = false;
	}

	protected override void OnShow()
	{
		RefreshSkillCells();
		RefreshSkillDetailUI();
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
		ui.skillCellList.UnRegisterAllToggles();
	}

	public void RefreshSkillList(IReadOnlyList<SkillViewComponent.SkillView> skills)
	{
		_skills.Clear();
		if (skills != null)
		{
			for (int i = 0; i < skills.Count; i++)
			{
				if (skills.get_Item(i) != null)
				{
					_skills.Add(skills.get_Item(i));
				}
			}
		}
		RefreshSkillCells();
	}

	private void RefreshSkillCells()
	{
		BattleClientUtil.GetSkillSlotData(_skills, _slots);
		_skill1.Refresh(_slots[0]);
		_skill2.Refresh(_slots[1]);
		_skill3.Refresh(_slots[2]);
		_skill4.Refresh(_slots[3]);
		_passiveSkillCell.Refresh(_slots[5], setIcon: false);
		_equipCell.Refresh(_slots[6], setIcon: false);
		_skill1.toggle.SetIsOnWithoutNotify(value: false);
		_skill2.toggle.SetIsOnWithoutNotify(value: false);
		_skill3.toggle.SetIsOnWithoutNotify(value: false);
		_skill4.toggle.SetIsOnWithoutNotify(value: false);
		_passiveSkillCell.toggle.SetIsOnWithoutNotify(value: false);
		_equipCell.toggle.SetIsOnWithoutNotify(value: false);
		_selectedSkillCell = null;
		_curSkill = null;
		SelectSkill(_slots[0]);
	}

	private void SelectSkill(SkillViewComponent.SkillView skill)
	{
		bool flag = skill != null;
		ui.panel_02.SetActive(flag);
		ui.none.SetActive(!flag);
		if (skill == null)
		{
			_curSkill = null;
			if (_selectedSkillCell != null)
			{
				_selectedSkillCell.toggle.SetIsOnWithoutNotify(value: false);
				_selectedSkillCell = null;
			}
			RefreshSkillDetailUI();
			return;
		}
		UIN_BattleDetailSkillCell skillCell = GetSkillCell(skill);
		_curSkill = skill;
		if (_selectedSkillCell != skillCell)
		{
			if (_selectedSkillCell != null)
			{
				_selectedSkillCell.toggle.SetIsOnWithoutNotify(value: false);
			}
			_selectedSkillCell = skillCell;
		}
		skillCell?.toggle.SetIsOnWithoutNotify(value: true);
		RefreshSkillDetailUI();
	}

	private void RefreshSkillDetailUI()
	{
		if (_curSkill == null)
		{
			ui.text_SkillType.text = string.Empty;
			ui.text_SkillName.text = string.Empty;
			_descList.RefillCells(0);
			return;
		}
		CfgSkill cfgSkill = TableCenter.skill.Get(_curSkill.skillID);
		if (cfgSkill == null)
		{
			SelectSkill(null);
			return;
		}
		CfgSkillLevel cfg = TableCenter.skillLevel.GetCfg(_curSkill.skillID, _curSkill.lv, getLv1IfNotFound: true);
		ui.text_SkillType.text = APIUIHeroInfo.GetStrSkillType(cfgSkill.SkillType);
		ui.text_SkillName.text = cfgSkill.Name;
		SetImageSprite(ui.icon, cfgSkill.Icon_fullPath);
		ui.skillDesc.text = cfg.EffectText;
		_skillDesc.Clear();
		int key;
		if (_curSkill.norCd > 0)
		{
			List<(string, string)> skillDesc = _skillDesc;
			string skillCdDesc = APIUIBattle.SkillCdDesc;
			key = _curSkill.norCd;
			skillDesc.Add((skillCdDesc, key.ToString()));
		}
		if (_curSkill.cost > 0)
		{
			_skillDesc.Add((APIUIBattle.SkillCostDesc, _curSkill.cost.ToString()));
		}
		if (cfgSkill.WeaknessHit > 0)
		{
			List<(string, string)> skillDesc2 = _skillDesc;
			string skillWeakDesc = APIUIBattle.SkillWeakDesc;
			key = cfgSkill.WeaknessHit;
			skillDesc2.Add((skillWeakDesc, key.ToString()));
		}
		if (TableCenter.skillDesc.SkillIdMap.TryGetValue(_curSkill.skillID, out var value))
		{
			foreach (KeyValuePair<int, int> item2 in value)
			{
				item2.Deconstruct(out key, out var value2);
				int num = key;
				int key2 = value2;
				int num2 = num - 1;
				if (cfg.SkillVar.Count <= num2)
				{
					continue;
				}
				int num3 = cfg.SkillVar.get_Item(num2);
				if (num3 != 0)
				{
					CfgSkillDesc cfgSkillDesc = TableCenter.skillDesc.Get(key2);
					value2 = cfgSkillDesc.ValueType;
					string text;
					switch (value2)
					{
					case 1:
						text = ((float)num3 / 100f).ToString("0") + "%";
						break;
					case 2:
						text = ((float)num3 / 100f).ToString("0.0") + "%";
						break;
					case 3:
						text = ((float)num3 / 100f).ToString("0.00") + "%";
						break;
					default:
						key = num3 / 10000;
						text = key.ToString();
						break;
					}
					string item = text;
					_skillDesc.Add((cfgSkillDesc.Desc, item));
				}
			}
		}
		ui.SkillCostParent.SetActive(_skillDesc.Count > 0);
		_descList.RefillCells(_skillDesc.Count);
		_skillTags.Clear();
		foreach (int item3 in cfgSkill.SkillTag)
		{
			if (TableCenter.skillTag.DataMap.TryGetValue(item3, out var _))
			{
				_skillTags.Add(item3);
			}
		}
		_tagList.RefillCells(_skillTags.Count);
	}

	private UIN_BattleDetailSkillCell GetSkillCell(SkillViewComponent.SkillView skill)
	{
		if (skill == null)
		{
			return null;
		}
		if (_skill1.skill == skill)
		{
			return _skill1;
		}
		if (_skill2.skill == skill)
		{
			return _skill2;
		}
		if (_skill3.skill == skill)
		{
			return _skill3;
		}
		if (_skill4.skill == skill)
		{
			return _skill4;
		}
		if (_passiveSkillCell.skill == skill)
		{
			return _passiveSkillCell;
		}
		if (_equipCell.skill == skill)
		{
			return _equipCell;
		}
		return null;
	}

	private void OnSkillDescChanged(UIN_BattleSkillDescItem item, int index)
	{
		item.SetData(_skillDesc.get_Item(index));
	}

	private void OnSkillTagChanged(UIN_BattleDetailSkillTagItem item, int index)
	{
		CfgSkillTag cfgSkillTag = TableCenter.skillTag.Get(_skillTags.get_Item(index));
		item.SetTag(cfgSkillTag.Desc);
	}
}
