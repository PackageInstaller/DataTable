using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Conditions;

[Category("✫ Blackboard")]
[Description("It's best to use the respective Condition for a type if existant since they support operations as well")]
public class CheckVariable<T> : ConditionTask
{
	private static EqualityComparer<T> _equalityComparer;

	[BlackboardOnly]
	public BBParameter<T> valueA;

	public BBParameter<T> valueB;

	private static EqualityComparer<T> equalityComparer => _equalityComparer ?? (_equalityComparer = EqualityComparer<T>.Default);

	protected override string info => valueA?.ToString() + " == " + valueB;

	protected override bool OnCheck()
	{
		if (typeof(Object).IsAssignableFrom(typeof(T)))
		{
			Object obj = valueA.value as Object;
			Object obj2 = valueB.value as Object;
			return (obj == null) ? (obj2 == null) : (obj == obj2);
		}
		return equalityComparer.Equals(valueA.value, valueB.value);
	}
}
