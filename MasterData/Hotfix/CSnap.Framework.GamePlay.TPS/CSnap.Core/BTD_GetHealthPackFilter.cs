using System.Collections;
using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Core;

[Name("吃血包过滤器", 0)]
[Category("行为树")]
public class BTD_GetHealthPackFilter : BT_Decorator
{
	[Name("Optional When Filtered", 0)]
	[Tooltip("If enabled, the Filter Decorator will return an Optional status when it is filtered. Otherwise it will return Failure.")]
	public bool inactiveWhenLimited = true;

	private float coolDownTime;

	private float currentTime;

	private bool isExecuting;

	protected override Status OnExecute(Component agent, IBlackboard blackboard)
	{
		if (decoratedConnection == null)
		{
			return Status.Optional;
		}
		if (currentTime > 0f)
		{
			if (!inactiveWhenLimited)
			{
				return Status.Failure;
			}
			return Status.Optional;
		}
		if (!isExecuting)
		{
			RoleAvatarInfoComponent component = Context.OwnerEntity.GetComponent<RoleAvatarInfoComponent, Game>();
			if (component != null)
			{
				AiRoleAttrTableInterface iConfigData = GameConfigManager.GetIConfigData<AiRoleAttrTableInterface>(Context.AttachedEntityWorld);
				float aIHpProbability = iConfigData.GetAIHpProbability(component.AiId);
				coolDownTime = iConfigData.GetAIHpCooldown(component.AiId);
				coolDownTime = 5f;
				if (RandomUtil.worldRandomFloat(0f, 1f) > aIHpProbability)
				{
					status = Status.Failure;
				}
			}
			if (status == Status.Failure)
			{
				StartCoroutine(Cooldown());
				return status;
			}
		}
		isExecuting = true;
		status = decoratedConnection.Execute(agent, blackboard);
		if (status == Status.Success || status == Status.Failure)
		{
			isExecuting = false;
			StartCoroutine(Cooldown());
		}
		return status;
	}

	private IEnumerator Cooldown()
	{
		for (currentTime = coolDownTime; currentTime > 0f; currentTime -= Time.deltaTime)
		{
			yield return null;
		}
	}
}
