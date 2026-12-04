#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Server;

[Name("Bot 大小龙传出坐标点", 0)]
[Category("行为树/Bot")]
public class BTAT_PosOutDragonArea : BT_ActionTask
{
	public BBParameter<Vector3> Position;

	protected override void OnExecute()
	{
		Position.value = Vector3.zero;
		IAnyOfMatcher matcher = Matcher.AnyOfTags(1009);
		Entity[] entities = Context.AttachedEntityWorld.GetContexts().GetContext<Game>().GetEntities(matcher);
		World attachedEntityWorld = Context.AttachedEntityWorld;
		BoundaryListenerComponent boundaryListenerComponent = null;
		Entity[] array = entities;
		foreach (Entity entity in array)
		{
			InteractModelDataComponent component = entity.GetComponent<InteractModelDataComponent, Game>();
			if (component != null && component.InstanceXls != null && (component.InstanceXls.SubType == 20 || component.InstanceXls.SubType == 21))
			{
				BoundaryListenerComponent component2 = entity.GetComponent<BoundaryListenerComponent, Game>();
				if (component2.InBoundaryList.Contains(Context.OwnerEntity.ID))
				{
					boundaryListenerComponent = component2;
					break;
				}
			}
		}
		if (boundaryListenerComponent == null)
		{
			EndAction(success: false);
		}
		List<float3> list = new List<float3>();
		List<Entity> list2 = new List<Entity>();
		array = entities;
		foreach (Entity entity2 in array)
		{
			InteractModelDataComponent component3 = entity2.GetComponent<InteractModelDataComponent, Game>();
			if (component3 != null && component3.InstanceXls.SubType == 5)
			{
				InteractNetDataComponent component4 = entity2.GetComponent<InteractNetDataComponent, Game>();
				if (component4 != null && boundaryListenerComponent.SampleCalcInBoundaryMathematically(attachedEntityWorld, component4.position) && !boundaryListenerComponent.SampleCalcInBoundaryMathematically(attachedEntityWorld, component4.TargetPos))
				{
					list.Add(component4.position);
					list2.Add(entity2);
				}
			}
		}
		if (list.Count > 0)
		{
			float num = float.MaxValue;
			float3 float5 = float3.zero;
			Entity entity3 = null;
			TransformPositionComponent component5 = Context.OwnerEntity.GetComponent<TransformPositionComponent, Game>();
			for (int j = 0; j < list.Count; j++)
			{
				float num2 = math.distancesq(component5.LogicPosition, list.get_Item(j));
				if (num2 < num)
				{
					num = num2;
					float5 = list.get_Item(j);
					entity3 = list2.get_Item(j);
				}
			}
			INavMeshService service = Context.AttachedEntityWorld.GetService<INavMeshService>(EServiceType.ServiceExtend7);
			if (service.SamplePosition(float5, out var hitPosition))
			{
				Position.value = hitPosition.ToVector3();
				EndAction(success: true);
				return;
			}
			float num3 = entity3.GetComponent<BoundaryListenerComponent, Game>().HalfExtents.x * 0.8f;
			float3 sourcePosition = float5 + float3.forward * num3;
			if (service.SamplePosition(sourcePosition, out var hitPosition2))
			{
				Position.value = hitPosition2.ToVector3();
				EndAction(success: true);
				return;
			}
			float3 sourcePosition2 = float5 - float3.forward * num3;
			if (service.SamplePosition(sourcePosition2, out var hitPosition3))
			{
				Position.value = hitPosition3.ToVector3();
				EndAction(success: true);
			}
			else
			{
				Log.Error("[rose]传出点不在可行走区域！！！");
				EndAction(success: false);
			}
		}
		else
		{
			Log.Error("[rose] 没有找到出龙坑传送点！！！");
			EndAction(success: false);
		}
	}
}
