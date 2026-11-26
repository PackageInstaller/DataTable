using Azur.Gameplay.Log;
using Azur.Gameplay.PhysicsSimulation;
using Lens.Framework;
using UnityEngine;

namespace Azur.Gameplay.Range;

public static class RangeCreateDataFactory
{
	public static BaseRangeCreateData MakeCreateData(Vector3 position, Quaternion rotation, RangeData data)
	{
		if (data == null)
		{
			MJLog.LogError("Make RangeCreateData Failed. No Valid Data.", ELogModule.World);
			return null;
		}
		BaseRangeCreateData baseRangeCreateData;
		switch (data.rangeType)
		{
		case ERangeType.Sphere:
		{
			SphereRangeCreateData sphereRangeCreateData = ClassManager.Get<SphereRangeCreateData>();
			sphereRangeCreateData.radius = data.radius;
			baseRangeCreateData = sphereRangeCreateData;
			break;
		}
		case ERangeType.Capsule:
		{
			CapsuleRangeCreateData capsuleRangeCreateData = ClassManager.Get<CapsuleRangeCreateData>();
			capsuleRangeCreateData.radius = data.radius;
			capsuleRangeCreateData.height = data.height;
			capsuleRangeCreateData.axisDirection = data.axisDirection;
			baseRangeCreateData = capsuleRangeCreateData;
			break;
		}
		case ERangeType.Box:
		{
			BoxRangeCreateData boxRangeCreateData = ClassManager.Get<BoxRangeCreateData>();
			boxRangeCreateData.boxSize = data.boxSize;
			baseRangeCreateData = boxRangeCreateData;
			break;
		}
		default:
			MJLog.LogError("Make RangeCreateData Failed. No Valid Data.", ELogModule.World);
			return null;
		}
		baseRangeCreateData.position = position;
		baseRangeCreateData.rotation = rotation;
		return baseRangeCreateData;
	}
}
