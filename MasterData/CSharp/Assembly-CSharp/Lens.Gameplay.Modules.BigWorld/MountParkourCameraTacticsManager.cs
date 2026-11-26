using Gameplay.Tools.RailEditor;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class MountParkourCameraTacticsManager : RailCameraTacticsBase
{
	public void ChangeFollowOffset(Vector3 offset)
	{
		if (!(transposer == null))
		{
			transposer.m_TrackedObjectOffset = offset;
		}
	}

	public void ChangeHorizontalAxisLimit(float minValue, float maxValue)
	{
		if (!(pov != null))
		{
			pov.m_HorizontalAxis.m_MinValue = minValue;
			pov.m_HorizontalAxis.m_MaxValue = maxValue;
		}
	}

	public void ChangeVerticalAxisLimit(float minValue, float maxValue)
	{
		if (!(pov != null))
		{
			pov.m_VerticalAxis.m_MinValue = minValue;
			pov.m_VerticalAxis.m_MaxValue = maxValue;
		}
	}

	public override void SetConfig(RailCameraBase camConfig)
	{
		if (camConfig is RailPovCameraConfig railPovCameraConfig)
		{
			SetCameraFov(railPovCameraConfig.fov);
			SetCameraDis(railPovCameraConfig.cameraDistance);
			ChangeFollowOffset(railPovCameraConfig.followOffset);
			ChangeHorizontalAxisLimit(railPovCameraConfig.horizonMin, railPovCameraConfig.horizonMax);
			ChangeVerticalAxisLimit(railPovCameraConfig.verticalMin, railPovCameraConfig.verticalMax);
		}
	}
}
