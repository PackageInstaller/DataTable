using System;
using System.Collections.Generic;
using CSnap.Core;
using UnityEngine;

namespace CSnap.Server;

[Serializable]
public class EnvQueryTestDot : EnvQueryTest
{
	[Serializable]
	public enum EEnvDirModeForLineA
	{
		FromTargetToEachItem,
		FromEachItemToTarget
	}

	[Serializable]
	public enum EEnvDirModeForLineB
	{
		DirectionVector_Forward,
		DirectionVector_Backward,
		DirectionVector_Right,
		DirectionVector_Left,
		TwoPoints
	}

	[BBParam("开启前后方向均可通过")]
	public bool AbsoluteValue;

	[BBParam("A方向模式")]
	public EEnvDirModeForLineA DirectionA;

	[BBParam("目标Transform")]
	[SerializeField]
	private Transform Target;

	[BBParam("B方向模式")]
	public EEnvDirModeForLineB DirectionB;

	[SerializeField]
	[BBParam("B方向模式GameObject")]
	private GameObject DirectionVectorObj;

	[SerializeField]
	[BBParam("B方向模式TwoPoints-LineFrom")]
	private Transform LineFrom;

	[SerializeField]
	[BBParam("B方向模式TwoPoints-LineTo")]
	private Transform LineTo;

	[SerializeField]
	[BBParam("角度限制")]
	private float AngleDegressLimit = 180f;

	[SerializeField]
	[BBParam("强制角度内当前测试分数为1")]
	private bool ForceInAngleScoreEqualOne;

	public override EnvQueryTest Clone()
	{
		return null;
	}

	public override void InjectBBParam(Dictionary<string, FAIDynamicParam> nameValueDic)
	{
		base.InjectBBParam(nameValueDic);
		LineFrom = EQSHelper.GetValueFromBBParam<Transform>("LineFrom", nameValueDic);
		LineTo = EQSHelper.GetValueFromBBParam<Transform>("LineTo", nameValueDic);
		AngleDegressLimit = EQSHelper.GetValueFromBBParam<float>("AngleDegressLimit", nameValueDic);
		ForceInAngleScoreEqualOne = EQSHelper.GetValueFromBBParam<bool>("ForceInAngleScoreEqualOne", nameValueDic);
		AbsoluteValue = EQSHelper.GetValueFromBBParam<bool>("AbsoluteValue", nameValueDic);
		DirectionA = EQSHelper.GetValueFromBBParam<EEnvDirModeForLineA>("DirectionA", nameValueDic);
		Target = EQSHelper.GetValueFromBBParam<Transform>("Target", nameValueDic);
		DirectionB = EQSHelper.GetValueFromBBParam<EEnvDirModeForLineB>("DirectionB", nameValueDic);
		DirectionVectorObj = EQSHelper.GetValueFromBBParam<GameObject>("DirectionVectorObj", nameValueDic);
	}

	private void OverrideScoreStep(List<EnvQueryItem> envQueryItems, Comparison<EnvQueryItem> comparison, int currentTest)
	{
		envQueryItems.Sort(comparison);
		int num = 0;
		foreach (EnvQueryItem envQueryItem in envQueryItems)
		{
			num++;
			envQueryItem.TestResults.set_Item(currentTest, (float)num);
		}
	}

	public override void RunTest(int currentTest, List<EnvQueryItem> envQueryItems, World world)
	{
		Vector3 lhs = Vector3.zero;
		Vector3 rhs = Vector3.zero;
		float num = 0f;
		if (IsActive && Target != null && envQueryItems != null)
		{
			foreach (EnvQueryItem envQueryItem in envQueryItems)
			{
				lhs.Set(0f, 0f, 0f);
				rhs.Set(0f, 0f, 0f);
				num = 0f;
				if (DirectionA == EEnvDirModeForLineA.FromTargetToEachItem)
				{
					lhs = (envQueryItem.GetWorldPosition() - Target.position).normalized;
				}
				else if (DirectionA == EEnvDirModeForLineA.FromEachItemToTarget)
				{
					lhs = (Target.position - envQueryItem.GetWorldPosition()).normalized;
				}
				if (DirectionB == EEnvDirModeForLineB.TwoPoints && LineFrom != null && LineTo != null)
				{
					rhs = (LineTo.position - LineFrom.position).normalized;
				}
				else if (DirectionB == EEnvDirModeForLineB.DirectionVector_Forward && DirectionVectorObj != null)
				{
					rhs = DirectionVectorObj.transform.forward;
				}
				else if (DirectionB == EEnvDirModeForLineB.DirectionVector_Backward && DirectionVectorObj != null)
				{
					rhs = -DirectionVectorObj.transform.forward;
				}
				else if (DirectionB == EEnvDirModeForLineB.DirectionVector_Right && DirectionVectorObj != null)
				{
					rhs = DirectionVectorObj.transform.right;
				}
				else if (DirectionB == EEnvDirModeForLineB.DirectionVector_Left && DirectionVectorObj != null)
				{
					rhs = -DirectionVectorObj.transform.right;
				}
				num = Vector3.Dot(lhs, rhs);
				float num2 = Mathf.Acos(num);
				if (AbsoluteValue)
				{
					num2 = Mathf.Abs(num2) * 57.29578f;
				}
				if (num2 <= AngleDegressLimit)
				{
					if (ForceInAngleScoreEqualOne)
					{
						envQueryItem.TestResults.set_Item(currentTest, 1f);
					}
					else
					{
						envQueryItem.TestResults.set_Item(currentTest, num);
					}
				}
				else
				{
					envQueryItem.TestResults.set_Item(currentTest, 0f);
				}
			}
			return;
		}
		foreach (EnvQueryItem envQueryItem2 in envQueryItems)
		{
			envQueryItem2.TestResults.set_Item(currentTest, 0f);
		}
	}
}
