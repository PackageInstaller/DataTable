using CfgTable;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class AnimatorGoActiveReset : StateMachineBehaviour
{
	public bool isShowByParam;

	public ComparisonType comparisonType;

	public int paramId;

	public float targetValue;

	public bool showOnMeetCondition;

	public int[] hideObjectIndex;

	private EntityAnimEventRecevier _entityAnimDriver;

	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		HideObjects(animator);
	}

	public void ForceExit(Animator animator)
	{
		HideObjects(animator);
	}

	private void HideObjects(Animator animator)
	{
		if (_entityAnimDriver == null)
		{
			_entityAnimDriver = animator.GetComponent<EntityAnimEventRecevier>();
			if (_entityAnimDriver == null)
			{
				return;
			}
		}
		if (hideObjectIndex != null)
		{
			for (int i = 0; i < hideObjectIndex.Length; i++)
			{
				int index = hideObjectIndex[i];
				_entityAnimDriver.DeactiveObject(index);
			}
		}
	}

	public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (!isShowByParam)
		{
			return;
		}
		if (_entityAnimDriver == null)
		{
			_entityAnimDriver = animator.GetComponent<EntityAnimEventRecevier>();
			if (_entityAnimDriver == null)
			{
				return;
			}
		}
		float paramValue = GetParamValue(animator, paramId);
		bool flag = CompareValue(paramValue, targetValue, comparisonType);
		bool flag2 = (flag && showOnMeetCondition) || (!flag && !showOnMeetCondition);
		for (int i = 0; i < hideObjectIndex.Length; i++)
		{
			int index = hideObjectIndex[i];
			if (flag2)
			{
				_entityAnimDriver.ActiveObject(index);
			}
			else
			{
				_entityAnimDriver.DeactiveObject(index);
			}
		}
	}

	private float GetParamValue(Animator animator, int paramId)
	{
		if (paramId == AnimationConst.Param_Speed)
		{
			return animator.GetFloat(paramId);
		}
		return 0f;
	}

	private bool CompareValue(float currentValue, float specifiedValue, ComparisonType comparison)
	{
		switch (comparison)
		{
		case ComparisonType.GreaterEqual:
			return currentValue >= specifiedValue;
		case ComparisonType.LessEqual:
			return currentValue <= specifiedValue;
		case ComparisonType.NotEqual:
			return currentValue != specifiedValue;
		case ComparisonType.Equal:
			return currentValue == specifiedValue;
		case ComparisonType.GreaterThan:
			return currentValue > specifiedValue;
		case ComparisonType.LessThan:
			return currentValue < specifiedValue;
		default:
			LogGame.LogError($"Unsupported comparison : {comparison}");
			return false;
		}
	}
}
