using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class SkillEffectiveContext : IReusableClass
{
	public Skill skill;

	public SkillPart part;

	public object param;

	public SelectParam selectParam;

	public EDamageType damageType;

	public int curEffectiveRespGuid;

	public bool notifyFirstEffectiveTargetSelected;

	public bool triggeredExecution;

	public readonly Dictionary<Unit, Dictionary<long, Dictionary<int, TAny>>> runtimeData = new Dictionary<Unit, Dictionary<long, Dictionary<int, TAny>>>();

	public readonly Dictionary<long, Dictionary<int, TAny>> runtimeWithoutTarget = new Dictionary<long, Dictionary<int, TAny>>();

	private SkillCorrect _correct;

	public SkillCorrect correct => _correct ?? (_correct = new SkillCorrect(this));

	public uint MaxStore => 20u;

	public void AddRuntimeData<T>(Unit target, long actionGuid, int index, T value)
	{
		if (!(value is LFloat) && !(value is bool))
		{
			LogicLog.LogError("只能添加lfloat或bool型");
			return;
		}
		Dictionary<long, Dictionary<int, TAny>> value2;
		if (target == null)
		{
			value2 = runtimeWithoutTarget;
		}
		else if (!runtimeData.TryGetValue(target, out value2))
		{
			value2 = new Dictionary<long, Dictionary<int, TAny>>();
			runtimeData.Add(target, value2);
		}
		if (!value2.TryGetValue(actionGuid, out var value3))
		{
			value3 = new Dictionary<int, TAny>();
			value2.Add(actionGuid, value3);
		}
		if (value3.TryGetValue(index, out var value4))
		{
			value4.Free();
		}
		TAny tAny = null;
		if (value is LFloat v)
		{
			tAny = TAnyHelper.NewAny(ETAnyType.LFloat);
			TAnyHelper.SetAny(tAny, v);
		}
		else if (value is bool v2)
		{
			tAny = TAnyHelper.NewAny(ETAnyType.Bool);
			TAnyHelper.SetAny(tAny, v2);
		}
		value3.set_Item(index, tAny);
	}

	public void OnReset()
	{
		skill = null;
		part = null;
		param = null;
		foreach (KeyValuePair<Unit, Dictionary<long, Dictionary<int, TAny>>> runtimeDatum in runtimeData)
		{
			foreach (KeyValuePair<long, Dictionary<int, TAny>> item in runtimeDatum.Value)
			{
				foreach (KeyValuePair<int, TAny> item2 in item.Value)
				{
					item2.Value.Free();
				}
			}
		}
		runtimeData.Clear();
		foreach (KeyValuePair<long, Dictionary<int, TAny>> item3 in runtimeWithoutTarget)
		{
			foreach (KeyValuePair<int, TAny> item4 in item3.Value)
			{
				item4.Value.Free();
			}
		}
		runtimeWithoutTarget.Clear();
		selectParam = null;
		_correct = null;
		damageType = EDamageType.None;
		curEffectiveRespGuid = 0;
		notifyFirstEffectiveTargetSelected = false;
		triggeredExecution = false;
	}
}
