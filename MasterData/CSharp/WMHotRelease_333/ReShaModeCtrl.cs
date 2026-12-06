using System;
using System.Collections.Generic;
using UnityEngine;

public class ReShaModeCtrl : NormalModeCtrl
{
	private Dictionary<int, PassiveSkillCtrl> _passiveSkillDic = new Dictionary<int, PassiveSkillCtrl>();

	private List<SkillInfo> _tacticsSkill = new List<SkillInfo>();

	public ReShaModeCtrl()
	{
		BattleEventSystem.Inst.AddEventListener(0, OnRoundBegin, this);
		List<int> list = new List<int>();
		int activityIdByTypeChapter = LogicCache.GetActivityIdByTypeChapter((int)MapCtrl.inst.mapData.type, int.Parse(MapCtrl.inst.mapData.chapterId));
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> decisionByActivity = LogicCache.GetDecisionByActivity(activityIdByTypeChapter);
		if (!LocalPlayer.inst.model.ReshaDecisionList.ContainsKey(activityIdByTypeChapter))
		{
			return;
		}
		foreach (int item2 in LocalPlayer.inst.model.ReshaDecisionList.get_Item(activityIdByTypeChapter))
		{
			int item = int.Parse(decisionByActivity.get_Item(item2).get_Item("add_skill_id"));
			list.Add(item);
		}
		if (list.Count == 0)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			int skLv = 0;
			SkillInfo skillInfo = SkillInfoManager.inst.GetSkillInfo(SkillMode.Tactics, list.get_Item(i), skLv);
			if (skillInfo != null)
			{
				_tacticsSkill.Add(skillInfo.Clone());
			}
		}
	}

	private void StartTacticsSkill(SkillInfo skillInfo)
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
			passiveSkillCtrl.Init(null, skillInfo);
		}
	}

	private void OnRoundBegin(int id, IParam param)
	{
		BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
		if (battleRoundEvtParam.currentRound != 1)
		{
			return;
		}
		for (int i = 0; i < _tacticsSkill.Count; i++)
		{
			SkillInfo skillInfo = _tacticsSkill.get_Item(i);
			StartTacticsSkill(skillInfo);
		}
		foreach (KeyValuePair<int, PassiveSkillCtrl> item in _passiveSkillDic)
		{
			item.Value.Start(battleRoundEvtParam.PerformData);
		}
		LoadDecisionPanel();
	}

	private void LoadDecisionPanel()
	{
		if (LocalPlayer.inst.model.ReshaDecisionList.Count > 0)
		{
			ReShaDecisionPanelCtrl reShaDecisionPanelCtrl = ReShaDecisionPanelCtrl.Show();
			BattleUI.inst.ReShaDecisionPanelCtrl = reShaDecisionPanelCtrl;
			reShaDecisionPanelCtrl.Init();
		}
		else
		{
			BattleUI.inst.ReShaDecisionPanelCtrl = null;
		}
	}

	public override void OnDestroy()
	{
		BattleEventSystem.Inst.RemoveEventListener(0, OnRoundBegin, this);
		base.OnDestroy();
	}
}
