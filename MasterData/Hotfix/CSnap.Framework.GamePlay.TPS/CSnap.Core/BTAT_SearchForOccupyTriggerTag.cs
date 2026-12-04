using CSnap.Math;
using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Core;

[Name("获取占点内随机一个坐标", 0)]
[Category("行为树/Bot")]
public class BTAT_SearchForOccupyTriggerTag : BT_ActionTask
{
	public BBParameter<Vector3> Position;

	protected override void OnExecute()
	{
		Position.value = Vector3.zero;
		if (Context.OwnerEntity != null && BotUtility.SearchForOccupyTrigger(Context.AttachedEntityWorld, out var _, out var center, out var _, out var triggerRange) && GetRandomPositionInOccupy(center, triggerRange, out var hitPosition))
		{
			Position.value = hitPosition.ToVector3();
			EndAction(success: true);
		}
		else
		{
			EndAction(success: false);
		}
	}

	private bool GetRandomPositionInOccupy(float3 center, float3 triggerRange, out float3 hitPosition)
	{
		float num = RandomUtil.worldRandomFloat((0f - triggerRange.x) / 2f, triggerRange.x / 2f);
		float num2 = RandomUtil.worldRandomFloat((0f - triggerRange.z) / 2f, triggerRange.z / 2f);
		INavMeshService service = Context.AttachedEntityWorld.GetService<INavMeshService>(EServiceType.ServiceExtend7);
		if (service != null)
		{
			float3 sourcePosition = center;
			sourcePosition.x += num;
			sourcePosition.z += num2;
			if (service.SamplePosition(sourcePosition, out hitPosition))
			{
				return true;
			}
		}
		hitPosition = AIUtility.InvalidLocation;
		return false;
	}
}
