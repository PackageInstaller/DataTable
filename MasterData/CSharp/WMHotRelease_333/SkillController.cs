using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class SkillController
{
	private BaseUnitCtrl _armyCtrl;

	private BaseUnitView _armyView;

	private BaseUnitModel _armyModel;

	private Dictionary<int, ActiveSkillCtrl> _activeSkillDic = new Dictionary<int, ActiveSkillCtrl>();

	private Dictionary<int, PassiveSkillCtrl> _passiveSkillDic = new Dictionary<int, PassiveSkillCtrl>();

	private ActiveSkillCtrl _chargeSkill;

	private SkillInfo _inWarningSkill;

	public SkillInfo inWarningSkill
	{
		[CompilerGenerated]
		get
		{
			return _inWarningSkill;
		}
	}

	public SkillController(BaseUnitCtrl unit)
	{
		_armyCtrl = unit;
		_armyView = unit.view;
		_armyModel = unit.model;
	}

	public void InitSkill()
	{
		CreateActiveSkill();
		OnIssuePassiveSkill();
		OnIssueSpecialitySkill();
	}

	private void CreateActiveSkill()
	{
		List<SkillInfo> activeSkill = _armyModel.ActiveSkill;
		for (int i = 0; i < activeSkill.Count; i++)
		{
			SkillInfo skillInfo = activeSkill.get_Item(i);
			CreateActiveSkill(skillInfo);
		}
		if (_armyModel.CommandSkill != null)
		{
			SkillInfo commandSkill = _armyModel.CommandSkill;
			CreateActiveSkill(commandSkill);
		}
	}

	public ActiveSkillCtrl CreateActiveSkill(SkillInfo skillInfo)
	{
		if (_activeSkillDic.ContainsKey(skillInfo.ID))
		{
			return _activeSkillDic.get_Item(skillInfo.ID);
		}
		Type type = Type.GetType(skillInfo.skBase.SkillLogic);
		if (type == null)
		{
			Debug.LogError("技能配置错误,id:" + skillInfo.ID + "  SkillLogic:" + skillInfo.skBase.SkillLogic);
			return null;
		}
		if (!(Activator.CreateInstance(type) is ActiveSkillCtrl activeSkillCtrl))
		{
			return null;
		}
		activeSkillCtrl.Init(skillInfo, _armyCtrl);
		_activeSkillDic.Add(skillInfo.ID, activeSkillCtrl);
		if (_chargeSkill == null && activeSkillCtrl.CDCtrl is SkillChargeCtrl)
		{
			_chargeSkill = activeSkillCtrl;
		}
		return activeSkillCtrl;
	}

	public ActiveSkillCtrl GetActiveSkill(int skillId)
	{
		if (!_activeSkillDic.ContainsKey(skillId))
		{
			return null;
		}
		return _activeSkillDic.get_Item(skillId);
	}

	public ActiveSkillCtrl GetChargeSkill()
	{
		return _chargeSkill;
	}

	public void SetSkillReady(int skillId)
	{
		_activeSkillDic.get_Item(skillId).SetSkillReady();
	}

	public void SetSkillReadyDebug(int skillId)
	{
		_activeSkillDic.get_Item(skillId).SetSkillReadyDebug();
	}

	public bool GetSkillIsReady(int skillId)
	{
		return SkillLogicHelper.GetSkillIsReady(_activeSkillDic.get_Item(skillId));
	}

	public int GetSkillCD(int skillId)
	{
		return SkillLogicHelper.GetSKillCD(_activeSkillDic.get_Item(skillId));
	}

	public void OnBattleStart(PerformData performData)
	{
		foreach (KeyValuePair<int, ActiveSkillCtrl> item in _activeSkillDic)
		{
			item.Value.Start(performData);
		}
		foreach (KeyValuePair<int, PassiveSkillCtrl> item2 in _passiveSkillDic)
		{
			item2.Value.Start(performData);
		}
		foreach (KeyValuePair<string, int> kitPo in _armyModel.KitPos)
		{
			int value = kitPo.Value;
			string text = LogicCache.DicKitConfig.get_Item(value).get_Item("buffId");
			if (!string.IsNullOrEmpty(text))
			{
				StatusData statusData = new StatusData();
				statusData.Id = int.Parse(text);
				statusData.TargetIsSelf = true;
				RawAddBuffCommand.CreateAndExcute(performData, _armyCtrl, _armyCtrl, statusData);
			}
		}
	}

	private void OnIssuePassiveSkill()
	{
		if (_armyModel.PassiveSkill != null)
		{
			SkillInfo passiveSkill = _armyModel.PassiveSkill;
			StartPassiveOrSpecialitySkill(passiveSkill);
		}
	}

	private void OnIssueSpecialitySkill()
	{
		if (_armyModel.TacticsSkill != null)
		{
			for (int i = 0; i < _armyModel.TacticsSkill.Count; i++)
			{
				SkillInfo skillInfo = _armyModel.TacticsSkill.get_Item(i);
				StartPassiveOrSpecialitySkill(skillInfo);
			}
		}
	}

	private void StartPassiveOrSpecialitySkill(SkillInfo skillInfo)
	{
		Type type = Type.GetType(skillInfo.skBase.SkillLogic);
		if (type == null)
		{
			Debug.LogError("技能配置错误,id:" + skillInfo.ID + "  SkillLogic:" + skillInfo.skBase.SkillLogic);
		}
		else if (!(Activator.CreateInstance(type) is PassiveSkillCtrl passiveSkillCtrl))
		{
			Debug.LogError("没找到技能代码,id:" + skillInfo.ID + "  SkillLogic:" + skillInfo.skBase.SkillLogic);
		}
		else
		{
			_passiveSkillDic.Add(skillInfo.ID, passiveSkillCtrl);
			passiveSkillCtrl.Init(_armyCtrl, skillInfo);
		}
	}

	public PassiveSkillCtrl GetPassiveSkill(int skillId)
	{
		if (!_passiveSkillDic.ContainsKey(skillId))
		{
			return null;
		}
		return _passiveSkillDic.get_Item(skillId);
	}

	public Dictionary<int, ActiveSkillCtrl> GetAllActiveSkill()
	{
		return _activeSkillDic;
	}

	public Dictionary<int, PassiveSkillCtrl> GetAllPassivSkill()
	{
		return _passiveSkillDic;
	}

	public void OnDead(PerformData performData)
	{
		foreach (KeyValuePair<int, PassiveSkillCtrl> item in _passiveSkillDic)
		{
			item.Value.Disable(performData);
		}
	}

	public void OnClear()
	{
		foreach (KeyValuePair<int, ActiveSkillCtrl> item in _activeSkillDic)
		{
			item.Value.Clear();
		}
		foreach (KeyValuePair<int, PassiveSkillCtrl> item2 in _passiveSkillDic)
		{
			item2.Value.Clear();
		}
		_activeSkillDic.Clear();
		_passiveSkillDic.Clear();
	}

	public void OnDisable(PerformData performData)
	{
		foreach (KeyValuePair<int, PassiveSkillCtrl> item in _passiveSkillDic)
		{
			item.Value.Disable(performData);
		}
	}

	public void NotifySkillWithWarning(SkillInfo skillInfo, bool inWarning)
	{
		if (inWarning)
		{
			_inWarningSkill = skillInfo;
		}
		else
		{
			_inWarningSkill = null;
		}
	}
}
