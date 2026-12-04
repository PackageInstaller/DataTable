using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_BattleHeroEquip : UIBaseNode
{
	protected class UIB_UIN_BattleHeroEquip
	{
		public GameObject equipAttributeMould { get; protected set; }

		public GameObject uIN_BattleDetailEquipItem { get; protected set; }

		public ExToggleGroup equipList { get; protected set; }

		public GameObject skillDescContent { get; protected set; }

		public GameObject skillDescMould { get; protected set; }

		public GameObject equipEmpty { get; protected set; }

		public GameObject equipInfo { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("equipAttributeMould", out var value);
			equipAttributeMould = value;
			__binding.TryGetVariableValue<GameObject>("uIN_BattleDetailEquipItem", out var value2);
			uIN_BattleDetailEquipItem = value2;
			__binding.TryGetVariableValue<ExToggleGroup>("equipList", out var value3);
			equipList = value3;
			__binding.TryGetVariableValue<GameObject>("skillDescContent", out var value4);
			skillDescContent = value4;
			__binding.TryGetVariableValue<GameObject>("skillDescMould", out var value5);
			skillDescMould = value5;
			__binding.TryGetVariableValue<GameObject>("equipEmpty", out var value6);
			equipEmpty = value6;
			__binding.TryGetVariableValue<GameObject>("equipInfo", out var value7);
			equipInfo = value7;
		}
	}

	private UIItemPool<UIN_BattleDetailEquipItem> _equipPool;

	private ListScrollAdapter<UIN_CommonAttribute> _attributeAdapter;

	private ListScrollAdapter<UIN_BattleDetailSkillDesc> _skillAdapter;

	private readonly List<ItemEquipmentData> _equips = new List<ItemEquipmentData>();

	private readonly List<(int, float)> _attributes = new List<(int, float)>();

	private readonly List<(string, string)> _skills = new List<(string, string)>();

	private ItemEquipmentData _curEquip;

	protected UIB_UIN_BattleHeroEquip ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_BattleHeroEquip();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_equipPool = new UIItemPool<UIN_BattleDetailEquipItem>(ui.uIN_BattleDetailEquipItem, belongWindow);
		_attributeAdapter = InitListScroll<UIN_CommonAttribute>(ui.equipAttributeMould, OnAttributeChanged);
		ui.skillDescMould.transform.SetParent(ui.skillDescContent.transform, worldPositionStays: false);
		_skillAdapter = InitListScroll<UIN_BattleDetailSkillDesc>(ui.skillDescMould, OnSkillChanged);
	}

	protected override void OnShow()
	{
		RefreshEquipCells();
		RefreshEquipDetailUI();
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
		ui.equipList.UnRegisterAllToggles();
		_equipPool.Dispose();
	}

	public void RefreshEquipList(IReadOnlyList<ItemEquipmentData> equips)
	{
		_equips.Clear();
		if (equips != null)
		{
			for (int i = 0; i < equips.Count; i++)
			{
				if (equips.get_Item(i) != null)
				{
					_equips.Add(equips.get_Item(i));
				}
			}
		}
		RefreshEquipCells();
	}

	private void RefreshEquipCells()
	{
		ui.equipList.UnRegisterAllToggles();
		_equipPool.HideAll();
		for (int i = 0; i < _equips.Count; i++)
		{
			UIN_BattleDetailEquipItem one = _equipPool.GetOne();
			one.toggle.isOn = false;
			one.Initialize(_equips.get_Item(i), SelectEquip, ui.equipList);
		}
		bool flag = _equipPool.activeCount > 0;
		ui.equipInfo.SetActive(flag);
		ui.equipEmpty.SetActive(!flag);
		if (flag)
		{
			_equipPool.listItems.get_Item(0).toggle.isOn = true;
			return;
		}
		_curEquip = null;
		ClearEquipDetail();
	}

	private void SelectEquip(ItemEquipmentData equip)
	{
		_curEquip = equip;
		_attributes.Clear();
		_skills.Clear();
		if (_curEquip == null)
		{
			RefreshEquipDetailUI();
			return;
		}
		UD_EquipInfo uD_EquipInfo = UD_EquipInfo.NewFromPool();
		uD_EquipInfo.Sync(UIEquipInfoTabType.Details, _curEquip, null);
		for (int i = 0; i < uD_EquipInfo.allAttributeCids.Count; i++)
		{
			int num = uD_EquipInfo.allAttributeCids.get_Item(i);
			_attributes.Add((num, uD_EquipInfo.GetAttributeValue(num)));
		}
		IReadOnlyList<int> skillIds = _curEquip.cfgStar.SkillIds;
		for (int j = 0; j + 1 < skillIds.Count; j += 2)
		{
			int num2 = skillIds.get_Item(j);
			int skillLv = skillIds.get_Item(j + 1);
			CfgSkill cfgSkill = TableCenter.skill.Get(num2);
			CfgSkillLevel cfg = TableCenter.skillLevel.GetCfg(num2, skillLv);
			_skills.Add((cfgSkill?.Name ?? string.Empty, cfg?.EffectText ?? string.Empty));
		}
		ClassPool<UD_EquipInfo>.Put(uD_EquipInfo);
		RefreshEquipDetailUI();
	}

	public void ClearEquipDetail()
	{
		_attributes.Clear();
		_skills.Clear();
		RefreshEquipDetailUI();
	}

	private void OnAttributeChanged(UIN_CommonAttribute item, int index)
	{
		var (attrCid, attrValue) = _attributes.get_Item(index);
		item.Show(attrCid, attrValue);
	}

	private void OnSkillChanged(UIN_BattleDetailSkillDesc item, int index)
	{
		var (name, desc) = _skills.get_Item(index);
		item.Refresh(name, desc);
	}

	private void RefreshEquipDetailUI()
	{
		_attributeAdapter.RefillCells(_attributes.Count);
		_skillAdapter.RefillCells(_skills.Count);
	}
}
