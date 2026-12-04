#define LOG_PUBLISH
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Server;

[Name("Bot 寻找最近闪避点", 0)]
[Category("行为树/Bot")]
public class BTAT_PosTakeShelter : BT_ActionTask
{
	public BBParameter<Vector3> Position;

	public BBParameter<int> TargetEntityId;

	protected override void OnExecute()
	{
		base.OnExecute();
		Position.value = Vector3.zero;
		OriginalSceneConfigRecord_AiSpawnPoint originalSceneConfig = GameConfigManager.GetOriginalSceneConfig<OriginalSceneConfigRecord_AiSpawnPoint>(Context.AttachedEntityWorld, EModuleCfgType.AI);
		if (originalSceneConfig == null || originalSceneConfig.SceneAIDodgePointConfigs == null || originalSceneConfig.SceneAIDodgePointConfigs.Count == 0)
		{
			Log.Publish("[rose]缺少闪避点配置！！！");
			EndAction(success: false);
			return;
		}
		TransformPositionComponent component = Context.OwnerEntity.GetComponent<TransformPositionComponent, Game>();
		if (component == null)
		{
			Log.Publish("[rose]实体缺少 TransformPositionComponent！！！");
			EndAction(success: false);
			return;
		}
		float3 logicPosition = component.LogicPosition;
		float num = float.MaxValue;
		float3 sourcePosition = float3.zero;
		bool flag = false;
		float3? float5 = null;
		bool flag2 = false;
		if (TargetEntityId.value > 0)
		{
			Entity entity = Context.AttachedEntityWorld.GetEntity((uint)TargetEntityId.value);
			if (entity != null)
			{
				TransformPositionComponent component2 = entity.GetComponent<TransformPositionComponent, Game>();
				if (component2 != null)
				{
					float5 = component2.LogicPosition;
					flag2 = true;
				}
			}
		}
		foreach (SceneAIDodgePointConfig sceneAIDodgePointConfig in originalSceneConfig.SceneAIDodgePointConfigs)
		{
			if (sceneAIDodgePointConfig == null || sceneAIDodgePointConfig == null)
			{
				continue;
			}
			float3 float6 = sceneAIDodgePointConfig._Center.ToFloat3();
			int environmentCheckAllFlag = PhysicsLayerDefine.GetEnvironmentCheckAllFlag();
			if (flag2 && float5.HasValue)
			{
				ImpactInfo impactInfo = new ImpactInfo();
				if (!Context.AttachedEntityWorld.GetService<IPhysicsService>(EServiceType.PhysicsService).SingleLineCheck(Context.AttachedEntityWorld, float6, float5.Value, environmentCheckAllFlag, ref impactInfo))
				{
					continue;
				}
			}
			float num2 = math.distancesq(logicPosition, float6);
			if (num2 < num)
			{
				num = num2;
				sourcePosition = float6;
				flag = true;
			}
		}
		INavMeshService service = Context.AttachedEntityWorld.GetService<INavMeshService>(EServiceType.ServiceExtend7);
		if (flag && service.SamplePosition(sourcePosition, out var hitPosition))
		{
			Position.value = hitPosition.ToVector3();
			EndAction(success: true);
		}
		else
		{
			Log.Publish("[rose]未找到有效的闪避点位置！！！");
			EndAction(success: false);
		}
	}
}
