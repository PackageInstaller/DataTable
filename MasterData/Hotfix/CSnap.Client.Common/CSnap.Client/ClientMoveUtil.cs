using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public static class ClientMoveUtil
{
	public static void UpdateDriftPlatformInterpolation(World _world, Entity _entity, float currentTime, bool isRenderFrame = false)
	{
		if (!LevelUtils.ChecKWorldValid(_world))
		{
			return;
		}
		MoveRoadTargetComponent component = _entity.GetComponent<MoveRoadTargetComponent, Game>();
		if (component == null || (!component.Active && component.MoveStopTime < 0f))
		{
			return;
		}
		float num = math.lengthsq(component.CurVel);
		if (0f == num)
		{
			return;
		}
		ITransformView transformView = _entity.GetEntityActor<IEntityActor>() as ITransformView;
		float3 position = transformView.GetPosition();
		float3 float5 = component.TargetPos - position;
		if (Mathf.Approximately(math.lengthsq(float5), 0f))
		{
			return;
		}
		float3 float6 = math.normalize(float5);
		float3 float7 = float6 * math.dot(component.CurVel, float6);
		float3 targetPos = component.TargetPos;
		float num2 = -1f;
		if (!component.Active && component.MoveStopTime >= 0f)
		{
			num2 = 1f;
		}
		else
		{
			float num3 = currentTime - component.MoveStartTime;
			float3 float8 = ((!(num3 > component.MoveTotalTime)) ? (component.StartPos + component.CurVel * num3) : component.TargetPos);
			float3 x = float8 - position;
			num2 = ((!(math.dot(x, float5) < 0f)) ? math.clamp(math.lengthsq(x) / num, 1f, 2f) : math.clamp(1f - math.lengthsq(x) / num, 0.1f, 0.6f));
		}
		float3 float9 = position + float7 * num2 * _world.ConstantCommandFrameInterval;
		if (math.dot(targetPos - float9, component.CurVel) < 0f)
		{
			float9 = targetPos;
		}
		float3 float10 = new float3((float)(int)(float9.x * 100f) * 0.01f, (float)(int)(float9.y * 100f) * 0.01f, (float)(int)(float9.z * 100f) * 0.01f);
		if (isRenderFrame)
		{
			transformView.SetAvatarPosition(float10);
			return;
		}
		TransformPositionComponent component2 = _entity.GetComponent<TransformPositionComponent, Game>();
		if (component2 != null)
		{
			component2.LogicPosition = float10;
			_entity.ModifyComponent<TransformPositionComponent>(1);
			transformView.SetPosition(float10);
		}
	}
}
