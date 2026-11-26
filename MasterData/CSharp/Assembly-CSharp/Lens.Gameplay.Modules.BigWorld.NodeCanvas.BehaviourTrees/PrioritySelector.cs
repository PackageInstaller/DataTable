using System;
using System.Collections.Generic;
using System.Linq;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization.FullSerializer;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;

[Category("Composites")]
[Description("执行权重最高的子节点，如果该子节点失败，继续执行下一个权重最高的子节点直至成功，或者全部失败。\n\n每个子分支通过数个Consideration提供一个Desire，也就是权值。Desire结果为所有Consideration取平均。\nConsideration由Input和曲线组成，提供权值计算。")]
[Icon("Priority", false, "")]
[Color("b3ff7f")]
[fsMigrateVersions(new Type[] { typeof(PrioritySelector_0) })]
public class PrioritySelector : BTComposite, IMigratable<PrioritySelector_0>, IMigratable
{
	[Serializable]
	public class Desire
	{
		[fsIgnoreInBuild]
		public string name;

		[fsIgnoreInBuild]
		public bool foldout;

		public List<Consideration> considerations = new List<Consideration>();

		public Consideration AddConsideration(IBlackboard bb)
		{
			Consideration consideration = new Consideration(bb);
			considerations.Add(consideration);
			return consideration;
		}

		public void RemoveConsideration(Consideration consideration)
		{
			considerations.Remove(consideration);
		}

		public float GetCompoundUtility()
		{
			float num = 0f;
			for (int i = 0; i < considerations.Count; i++)
			{
				num += considerations.get_Item(i).utility;
			}
			return num / (float)considerations.Count;
		}
	}

	[Serializable]
	public class Consideration
	{
		public BBParameter<float> input;

		public BBParameter<AnimationCurve> function;

		public float utility
		{
			get
			{
				if (function.value == null)
				{
					return input.value;
				}
				return function.value.Evaluate(input.value);
			}
		}

		public Consideration(IBlackboard blackboard)
		{
			input = new BBParameter<float>
			{
				value = 1f,
				bb = blackboard
			};
			function = new BBParameter<AnimationCurve>
			{
				bb = blackboard
			};
		}
	}

	[Tooltip("If enabled, will continously evaluate utility weights and execute the child with the highest one accordingly. In this mode child return status does not matter.")]
	public bool dynamic;

	[AutoSortWithChildrenConnections]
	public List<Desire> desires;

	private Connection[] orderedConnections;

	private int current;

	void IMigratable<PrioritySelector_0>.Migrate(PrioritySelector_0 model)
	{
		desires = new List<Desire>();
		foreach (BBParameter<float> priority in model.priorities)
		{
			Desire desire = new Desire();
			desires.Add(desire);
			desire.AddConsideration(graphBlackboard).input = priority;
		}
	}

	public override void OnChildConnected(int index)
	{
		if (desires == null)
		{
			desires = new List<Desire>();
		}
		if (desires.Count < outConnections.Count)
		{
			desires.Insert(index, new Desire());
		}
	}

	public override void OnChildDisconnected(int index)
	{
		desires.RemoveAt(index);
	}

	protected override Status OnExecute(Component agent, IBlackboard blackboard)
	{
		if (dynamic)
		{
			float num = float.NegativeInfinity;
			int num2 = 0;
			for (int i = 0; i < outConnections.Count; i++)
			{
				float compoundUtility = desires.get_Item(i).GetCompoundUtility();
				if (compoundUtility > num)
				{
					num = compoundUtility;
					num2 = i;
				}
			}
			if (num2 != current)
			{
				outConnections.get_Item(current).Reset();
				current = num2;
			}
			return outConnections.get_Item(current).Execute(agent, blackboard);
		}
		if (status == Status.Resting)
		{
			orderedConnections = outConnections.OrderBy((Connection c) => desires.get_Item(outConnections.IndexOf(c)).GetCompoundUtility()).ToArray();
		}
		int num3 = orderedConnections.Length;
		while (num3-- > 0)
		{
			status = orderedConnections[num3].Execute(agent, blackboard);
			if (status == Status.Success)
			{
				return Status.Success;
			}
			if (status == Status.Running)
			{
				current = num3;
				return Status.Running;
			}
		}
		return Status.Failure;
	}

	protected override void OnReset()
	{
		current = 0;
	}
}
