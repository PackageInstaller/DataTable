using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;
using LFloatMath.Math;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class SkillViewComponent : TComponent
{
	public class SkillView : IReusableClass, ISkill, IFormulaSkill
	{
		private UnitView _unit;

		private TargetSelect _mainTargetSelect;

		private int _cd;

		private int _norCd;

		public int skillID;

		public int cost;

		public int lv;

		public int executeCount;

		public int maxExecuteCount;

		public ESkillType skillType;

		public SkillView baseSkill;

		public int cd
		{
			get
			{
				return baseSkill?.cd ?? _cd;
			}
			set
			{
				if (baseSkill != null)
				{
					baseSkill.cd = value;
				}
				else
				{
					_cd = value;
				}
			}
		}

		public int norCd
		{
			get
			{
				return baseSkill?.norCd ?? _norCd;
			}
			set
			{
				if (baseSkill != null)
				{
					baseSkill.norCd = value;
				}
				else
				{
					_norCd = value;
				}
			}
		}

		int IFormulaSkill.skillId => skillID;

		int IFormulaSkill.level => lv;

		public uint MaxStore => 10u;

		public TargetSelect GetMainTargetSelect()
		{
			if (_mainTargetSelect != null)
			{
				return _mainTargetSelect;
			}
			if (_unit == null)
			{
				return null;
			}
			List<SkillEffectiveConfig> list = (SkillFactory.GetConfig(skillID)?.parts?.FindLast((SkillPartConfig rPart) => rPart.partType == 1))?.effectives;
			TargetSelectConfig targetSelectConfig = ((list == null || list.Count <= 0) ? null : list.get_Item(0)?.target);
			if (targetSelectConfig == null)
			{
				return null;
			}
			_mainTargetSelect = TargetSelectFactory.CreateTargetSelect(_unit, (ETargetSelectType)targetSelectConfig.type, targetSelectConfig, targetSelectConfig.customConfig);
			return _mainTargetSelect;
		}

		internal void ReleaseTargetSelect()
		{
			_mainTargetSelect?.Free();
			_mainTargetSelect = null;
			_unit = null;
		}

		public void OnReset()
		{
			ReleaseTargetSelect();
			_cd = 0;
			_norCd = 0;
			baseSkill = null;
			skillID = 0;
			cost = 0;
			lv = 0;
			executeCount = 0;
			maxExecuteCount = 0;
			skillType = ESkillType.None;
			baseSkill = null;
		}

		public static SkillView Create(UnitView rUnit, int skillID, int lv, SkillView baseSkill = null)
		{
			SkillView skillView = ClassPool<SkillView>.Get();
			skillView._unit = rUnit;
			skillView.skillID = skillID;
			skillView.lv = lv;
			CfgSkill cfgSkill = TableCenter.skill.Get(skillID);
			skillView.cost = cfgSkill.SPCost;
			skillView.cd = cfgSkill.InitialCoolDown;
			skillView.norCd = cfgSkill.GetSkillCd(lv);
			skillView.executeCount = 0;
			skillView.maxExecuteCount = cfgSkill.BattleSkillCount;
			skillView.skillType = (ESkillType)(1 << cfgSkill.SkillType);
			skillView.baseSkill = baseSkill;
			return skillView;
		}
	}

	public UnitView unit;

	private UnitViewComponent _view;

	private readonly TargetSelectIndicatorEntry _indicatorEntry = new TargetSelectIndicatorEntry();

	public List<SkillView> allSkills = new List<SkillView>();

	public Dictionary<int, SkillView> skillMap = new Dictionary<int, SkillView>();

	public SkillView[] slotSkills = new SkillView[5];

	private List<int> _skillOrder = new List<int>();

	private bool _hasComboSkill;

	private bool _skillDirty = true;

	public Vector3 targetSelectPosition
	{
		get
		{
			if (!(_indicatorEntry.trans != null))
			{
				return _view?.position ?? Vector3.zero;
			}
			return _indicatorEntry.trans.localPosition;
		}
	}

	public Vector3 targetSelectForward
	{
		get
		{
			if (!(_indicatorEntry.trans != null))
			{
				return _view?.forward ?? Vector3.forward;
			}
			return _indicatorEntry.trans.forward;
		}
	}

	public bool hasTargetSelectInput => curSkill != 0;

	public TargetSelectIndicatorEntry indicatorEntry => _indicatorEntry;

	public int curSkill { get; private set; }

	public UnitView selectUnit => _indicatorEntry.selectedUnit;

	public bool hasComboSkill
	{
		get
		{
			if (_skillDirty)
			{
				_skillDirty = false;
				for (int i = 0; i < allSkills.Count; i++)
				{
					if (allSkills.get_Item(i).skillType == ESkillType.ComboSkill)
					{
						_hasComboSkill = true;
						break;
					}
				}
			}
			return _hasComboSkill;
		}
	}

	protected override void OnDispose()
	{
		_indicatorEntry.Dispose();
		foreach (SkillView allSkill in allSkills)
		{
			ClassPool<SkillView>.Put(allSkill);
		}
		allSkills.Clear();
		skillMap.Clear();
		Array.Clear(slotSkills, 0, slotSkills.Length);
		unit = null;
	}

	public override void OnCreate(TEntity entity)
	{
		unit = entity as UnitView;
	}

	public void Initialize(Dictionary<int, int> skillMap)
	{
		_indicatorEntry.Initialize(unit, Singleton<BattleManager>.Instance.ctrl.collisionCtrl);
		foreach (KeyValuePair<int, int> item in skillMap)
		{
			SkillView skillView = SkillView.Create(unit, item.Key, item.Value);
			allSkills.Add(skillView);
			this.skillMap.Add(skillView.skillID, skillView);
		}
		_skillDirty = true;
		_view = unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent);
	}

	public bool TryGetSkill(int skillId, out SkillView skill)
	{
		return skillMap.TryGetValue(skillId, out skill);
	}

	public void OnEnable()
	{
		ResetSkillCastList();
	}

	public void ResetSkillCastList()
	{
		for (int i = 0; i < slotSkills.Length; i++)
		{
			slotSkills[i] = null;
		}
		for (int j = 0; j < allSkills.Count; j++)
		{
			SkillView skillView = allSkills.get_Item(j);
			CfgSkill cfgSkill = TableCenter.skill.Get(skillView.skillID);
			if (cfgSkill == null)
			{
				continue;
			}
			int num = cfgSkill.SkillSlot - 1;
			int skillSlotPriiority = cfgSkill.SkillSlotPriiority;
			if (num >= 0 && num < slotSkills.Length)
			{
				SkillView skillView2 = slotSkills[num];
				int num2 = -1;
				if (skillView2 != null)
				{
					num2 = TableCenter.skill.Get(skillView2.skillID).SkillSlotPriiority;
				}
				if (num2 < skillSlotPriiority)
				{
					slotSkills[num] = skillView;
				}
			}
			if (1 << cfgSkill.SkillType != 32)
			{
				continue;
			}
			PetViewComponent component = unit.GetComponent<PetViewComponent>(ETComponentType.PetViewComponent);
			if (component != null && component.petID > 0)
			{
				if (skillView.executeCount >= skillView.maxExecuteCount)
				{
					slotSkills[4] = null;
				}
				else
				{
					slotSkills[4] = skillView;
				}
			}
		}
	}

	public void SetSkillOrder(List<int> skillOrder)
	{
		_skillOrder = skillOrder;
		MsgDispatcher.Broadcast(MsgEventType.BattleView_SkillOrder, unit);
	}

	public int GetOrderPreviewRound()
	{
		BattleRenderContrller ctrl = Singleton<BattleManager>.Instance.ctrl;
		int realRound = ctrl.data.realRound;
		if (realRound <= 0)
		{
			return 0;
		}
		if (!ctrl.turnCtrl.beforeQueue.Contains(unit))
		{
			return realRound;
		}
		return realRound + 1;
	}

	public int GetOrderSkill(int roundNum)
	{
		if (roundNum > 0 && _skillOrder.Count > 0)
		{
			return _skillOrder.get_Item((roundNum - 1) % _skillOrder.Count);
		}
		return -1;
	}

	public override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		_indicatorEntry.UpdateSelection();
	}

	public void ShowSelect(int skillID, Vector3 dir)
	{
		if (skillID == 0)
		{
			return;
		}
		if (curSkill == 0)
		{
			switch (TableCenter.skill.Get(skillID).CameraType)
			{
			case 1:
				Singleton<BattleManager>.Instance.ctrl.cameraCtrl.SetCameraState(EBattleCameraState.Mid);
				break;
			case 2:
				Singleton<BattleManager>.Instance.ctrl.cameraCtrl.SetCameraState(EBattleCameraState.Far);
				break;
			default:
				Singleton<BattleManager>.Instance.ctrl.cameraCtrl.SetCameraState(EBattleCameraState.Main);
				break;
			}
			if (unit.unitType == EUnitType.Hero)
			{
				CfgSkin cfgSkin = TableCenter.skin.Get(unit.skinID);
				if (cfgSkin.BattleBubbleSkill.Count > 0)
				{
					int num = -1;
					for (int i = 0; i < slotSkills.Length; i++)
					{
						if (slotSkills[i].skillID == skillID)
						{
							num = i;
							break;
						}
					}
					if (num >= 0 && cfgSkin.BattleBubbleSkill.Count > num)
					{
						Singleton<BattleManager>.Instance.ctrl.bubbleController.ShowBubble(cfgSkin.BattleBubbleSkill.get_Item(num), unit);
					}
				}
			}
			SkillPartConfig skillPartConfig = SkillFactory.GetConfig(skillID).parts.Find((SkillPartConfig x) => x.partType == 1);
			if (skillPartConfig != null && skillPartConfig.effectives.Count > 0)
			{
				curSkill = skillID;
				TargetSelectConfig target = skillPartConfig.effectives.get_Item(0).target;
				_indicatorEntry.Begin(target, skillID, dir);
				MsgDispatcher.Broadcast(MsgEventType.BattleView_SkillSelect, unit, skillID, arg3: true);
			}
		}
		else if (skillID == curSkill)
		{
			_indicatorEntry.Refresh(dir);
		}
	}

	public void CancelSelect(int skillID)
	{
		if (skillID == curSkill)
		{
			curSkill = 0;
			MsgDispatcher.Broadcast(MsgEventType.BattleView_SkillSelect, unit, skillID, arg3: false);
		}
		_indicatorEntry.Clear();
	}

	public bool HasSelectedTarget()
	{
		if (selectUnit == null)
		{
			return _indicatorEntry.HasCollisionHit();
		}
		return true;
	}

	public void AddSkill(int skillID, int lv, int inheritedSkill)
	{
		if (!skillMap.TryGetValue(skillID, out var value))
		{
			skillMap.TryGetValue(inheritedSkill, out var value2);
			value = SkillView.Create(unit, skillID, lv, value2);
			allSkills.Add(value);
			skillMap.Add(skillID, value);
		}
		CfgSkill cfgSkill = TableCenter.skill.Get(skillID);
		int num = cfgSkill.SkillSlot - 1;
		int skillSlotPriiority = cfgSkill.SkillSlotPriiority;
		if (num >= 0 && num < slotSkills.Length)
		{
			if (slotSkills[num] != null)
			{
				if (TableCenter.skill.Get(slotSkills[num].skillID).SkillSlotPriiority < skillSlotPriiority)
				{
					slotSkills[num] = value;
				}
			}
			else
			{
				slotSkills[num] = value;
			}
		}
		_skillDirty = true;
	}

	public void RemoveSkill(int nSkillID)
	{
		if (!skillMap.Remove(nSkillID, out var value))
		{
			return;
		}
		allSkills.Remove(value);
		value.ReleaseTargetSelect();
		CfgSkill cfgSkill = TableCenter.skill.Get(nSkillID);
		int num = ((cfgSkill != null) ? (cfgSkill.SkillSlot - 1) : 0);
		int num2 = -1;
		if (num >= 0 && num < slotSkills.Length && slotSkills[num].skillID == nSkillID)
		{
			for (int i = 0; i < allSkills.Count; i++)
			{
				SkillView skillView = allSkills.get_Item(i);
				CfgSkill cfgSkill2 = TableCenter.skill.Get(skillView.skillID);
				if (cfgSkill2.SkillSlot - 1 == num && cfgSkill2.SkillSlotPriiority > num2)
				{
					slotSkills[i] = skillView;
					num2 = cfgSkill2.SkillSlotPriiority;
				}
			}
		}
		_skillDirty = true;
	}

	public void OnCast(int nSkillID)
	{
		SkillView skillView = skillMap.get_Item(nSkillID);
		if (skillView.norCd > 0)
		{
			skillView.cd = skillView.norCd;
		}
	}

	public void OnRoundStart()
	{
		foreach (SkillView allSkill in allSkills)
		{
			if (allSkill.cd > 0 && allSkill.baseSkill == null)
			{
				allSkill.cd--;
			}
		}
	}

	public int SkillSpCost(SkillView skill)
	{
		if (skill.cost > 0)
		{
			return skill.cost;
		}
		return TableCenter.skill.Get(skill.skillID)?.SPCost ?? 0;
	}

	public bool SkillCanCast(SkillView skill, out int nCD)
	{
		if (skill == null)
		{
			nCD = -1;
			return false;
		}
		nCD = skill.cd;
		ESkillType skillType = skill.skillType;
		if ((skillType == ESkillType.Skill || skillType == ESkillType.BigSkill || skillType == ESkillType.ComboSkill || skillType == ESkillType.PetSkill) && unit.GetComponent<CustomPropertyViewComponent>(ETComponentType.CustomPropertyViewComponent).GetProperty<int>(ECustomProperty.ForbidSkill) > 0)
		{
			return false;
		}
		bool flag = nCD <= 0;
		int skillID = skill.skillID;
		CfgSkill cfgSkill = TableCenter.skill.Get(skillID);
		if (cfgSkill.Passive)
		{
			return false;
		}
		int num = SkillSpCost(skill);
		if (num > 0)
		{
			LFloat lFloat = unit.GetComponent<AttributeViewComponent>(ETComponentType.AttributeViewComponent).Get(EAttributeType.SP);
			flag = flag && num <= lFloat;
		}
		int costLimit = cfgSkill.CostLimit;
		if (costLimit > 0)
		{
			flag = flag && Formula.Calculate<bool>(costLimit, unit, null, skill);
		}
		if (skill.maxExecuteCount > 0)
		{
			flag = flag && skill.executeCount < skill.maxExecuteCount;
		}
		return flag;
	}
}
