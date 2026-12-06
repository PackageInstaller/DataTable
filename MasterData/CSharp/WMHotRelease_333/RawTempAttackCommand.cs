using System;
using System.Collections.Generic;
using UnityEngine;

public class RawTempAttackCommand : RawPerformCommand
{
	private BaseUnitCtrl _attacker;

	private BaseUnitCtrl _target;

	private List<BaseSkillLogic> _logicList = new List<BaseSkillLogic>();

	public static void CreateAndExcute(PerformData performData, BaseUnitCtrl attacker, BaseUnitCtrl target)
	{
		RawTempAttackCommand battleData = BattleDataPool.Inst.GetBattleData<RawTempAttackCommand>();
		battleData.Init(attacker, target);
		battleData.PreExcute(performData);
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	private void Init(BaseUnitCtrl attacker, BaseUnitCtrl target)
	{
		_attacker = attacker;
		_target = target;
		InitLogic();
	}

	public override void Clear()
	{
		base.Clear();
		_attacker = null;
		_target = null;
		_logicList.Clear();
	}

	public override void PreExcute(PerformData performData)
	{
		NodeInputData battleData = BattleDataPool.Inst.GetBattleData<NodeInputData>();
		battleData.Attacker = _attacker;
		battleData.Target = _target;
		for (int i = 0; i < _logicList.Count; i++)
		{
			_logicList.get_Item(i).Excute(performData, battleData);
		}
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	private void InitLogic()
	{
		TextAsset textAsset = WMResources.Load<TextAsset>("SkillAsset/templogic.txt");
		string[] array = textAsset.text.Split("\n".get_Chars(0));
		Stack<Dictionary<string, object>> stack = new Stack<Dictionary<string, object>>();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		stack.Push(dictionary);
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			if (!string.IsNullOrEmpty(text) && !text.StartsWith("//") && !text.StartsWith("{"))
			{
				string[] array2 = text.Split(' ');
				if (array2.Length == 2)
				{
					stack.Peek().Add(array2[0], array2[1]);
					continue;
				}
				if (text.StartsWith("}"))
				{
					stack.Pop();
					continue;
				}
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				stack.Peek().Add(text, dictionary2);
				stack.Push(dictionary2);
			}
		}
		Dictionary<string, object> dictionary3 = dictionary.get_Item("node_arr") as Dictionary<string, object>;
		foreach (KeyValuePair<string, object> item in dictionary3)
		{
			SkillPerformData skillPerformData = new SkillPerformData(item.Value, -1, -1, SkillType.None);
			BaseSkillLogic baseSkillLogic = Activator.CreateInstance(Type.GetType(skillPerformData.SkillPerformName)) as BaseSkillLogic;
			baseSkillLogic.Init(skillPerformData, _attacker, null);
			_logicList.Add(baseSkillLogic);
		}
	}
}
