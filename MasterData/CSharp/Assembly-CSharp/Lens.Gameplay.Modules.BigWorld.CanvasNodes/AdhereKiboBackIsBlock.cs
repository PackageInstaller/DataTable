using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("固守类奇波归巢点是否被其他奇波抢占", 0)]
[Category("KiBo")]
public class AdhereKiboBackIsBlock : ConditionTask
{
	[Name("归巢坐标", 0)]
	public BBParameter<Vector3> targetPos;

	[Range(0f, 1f)]
	[Name("密度阈值", 0)]
	public BBParameter<float> densityThreshold = 0.5f;

	private float density;

	private float maxDensity;

	private List<EntityHandle> kibos;

	private List<Vector3> movePos;

	private float continueStuckTime;

	private Vector3 lastContinueStuckPos;

	protected override string info => $"当前密度是:{density},  最大密度是：{maxDensity}";

	protected override void OnEnable()
	{
		base.OnEnable();
		if (movePos == null)
		{
			movePos = new List<Vector3>(2)
			{
				Vector3.zero,
				Vector3.zero
			};
			continueStuckTime = 0f;
		}
		else if (Vector3.Distance(lastContinueStuckPos.toXZ(), entity.entity.data.transform.position.toXZ()) > 1f && continueStuckTime > 1f)
		{
			continueStuckTime = 0f;
		}
	}

	protected override void OnDisable()
	{
		if (continueStuckTime > 1f)
		{
			lastContinueStuckPos = entity.entity.data.transform.position;
		}
		base.OnDisable();
	}

	protected override bool OnCheck()
	{
		Vector3 position = entity.entity.transform.position;
		bool flag = false;
		movePos.set_Item(0, movePos.get_Item(1));
		movePos.set_Item(1, position);
		flag = !(Vector3.Distance(movePos.get_Item(0).toXZ(), movePos.get_Item(1).toXZ()) / entity.entity.deltaTimeFrame > 0.5f);
		float radius = entity.GetEntity<AliveEntity>().characterMovement.radius;
		float num = Vector3.Distance(position.toXZ(), targetPos.value.toXZ());
		if (num <= radius || !flag)
		{
			return true;
		}
		if (kibos == null)
		{
			kibos = new List<EntityHandle>();
		}
		else
		{
			kibos.Clear();
		}
		EntityManager.GetKiBoList(kibos);
		float num2 = 0f;
		foreach (EntityHandle kibo in kibos)
		{
			AliveEntity aliveEntity = kibo.GetEntity<AliveEntity>();
			float radius2 = aliveEntity.characterMovement.radius;
			float num3 = Vector3.Distance(aliveEntity.transform.position.toXZ(), targetPos.value.toXZ());
			if (num3 >= num + radius2)
			{
				num2 += 0f;
				continue;
			}
			if (num3 + radius2 <= num)
			{
				num2 += MathF.PI * radius2 * radius2;
				continue;
			}
			float num4 = MathF.PI * radius2 * radius2 * (1f - num3 * num3 / ((radius2 + num) * (radius2 + num)));
			num2 += num4;
		}
		float num5 = num2 / (MathF.PI * num * num);
		density = num5;
		float num6 = 1f;
		if (continueStuckTime > 1f)
		{
			num6 = Mathf.Pow(0.5f, (int)continueStuckTime);
		}
		maxDensity = Mathf.Max(0.15f, 0.9069f * densityThreshold.value * num6);
		bool flag2 = density < maxDensity;
		if (flag2)
		{
			continueStuckTime += entity.entity.deltaTimeFrame;
		}
		return flag2;
	}
}
