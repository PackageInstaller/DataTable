using UnityEngine;

namespace Gameplay.Modules.BigWorld.Entity.Common.NetWork.Component;

public class AnimParamInfo
{
	public bool dirty;

	public int paramHash;

	public string paramName;

	public int paramType;

	public int valInt;

	public float valFloat;

	public bool valBool;

	public bool valTrigger;

	public void PopulateParam(AnimatorControllerParameter param, Animator animator)
	{
		switch (param.type)
		{
		default:
			_ = 9;
			break;
		case AnimatorControllerParameterType.Bool:
		{
			bool flag = animator.GetBool(paramHash);
			if (valBool != flag)
			{
				valBool = flag;
				dirty = true;
			}
			break;
		}
		case AnimatorControllerParameterType.Int:
		{
			int integer = animator.GetInteger(paramHash);
			if (valInt != integer)
			{
				valInt = integer;
				dirty = true;
			}
			break;
		}
		case AnimatorControllerParameterType.Float:
		{
			float b = animator.GetFloat(paramHash);
			if (!Mathf.Approximately(valFloat, b))
			{
				valFloat = b;
				dirty = true;
			}
			break;
		}
		case (AnimatorControllerParameterType)2:
			break;
		}
	}
}
