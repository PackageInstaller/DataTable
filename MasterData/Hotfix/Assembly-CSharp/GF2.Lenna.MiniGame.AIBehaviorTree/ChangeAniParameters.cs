using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace GF2.Lenna.MiniGame.AIBehaviorTree;

[TaskCategory("MiniShootOnly")]
public class ChangeAniParameters : MiniAction
{
	public int valueType;

	public int intValue;

	public float floatValue;

	public bool boolValue;

	public string paName;

	private Animator ani;

	public override void OnStart()
	{
		base.OnStart();
	}

	public override TaskStatus OnUpdate()
	{
		if (ani == null)
		{
			ani = gameObject.GetComponent<Animator>();
		}
		if (valueType == 0)
		{
			ani.SetInteger(paName, intValue);
		}
		else if (valueType == 1)
		{
			ani.SetFloat(paName, floatValue);
		}
		else if (valueType == 2)
		{
			ani.SetBool(paName, boolValue);
		}
		else
		{
			ani.SetTrigger(paName);
		}
		return TaskStatus.Success;
	}

	public override void OnBehaviorComplete()
	{
		base.OnBehaviorComplete();
		ani = null;
	}
}
