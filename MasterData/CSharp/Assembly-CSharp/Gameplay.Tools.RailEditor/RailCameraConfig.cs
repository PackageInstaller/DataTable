using System;
using UnityEngine;

namespace Gameplay.Tools.RailEditor;

[Serializable]
[ConfigPrefix("CameraConfig_")]
public class RailCameraConfig : RailConfigBase
{
	public ERailCameraType cameraType;

	[SerializeReference]
	public RailCameraBase camConfig;

	public RailCameraConfig()
	{
		Type = ERailConfigType.RailCamera;
	}

	public void UpdateCameraConfig()
	{
		switch (cameraType)
		{
		case ERailCameraType.Normal:
			camConfig = new RailPovCameraConfig();
			break;
		case ERailCameraType.LookAt:
			camConfig = new RailLookAtCameraConfig();
			break;
		case ERailCameraType.Track:
			camConfig = new RailTrackCameraConfig();
			break;
		case ERailCameraType.MountParkour:
			camConfig = new RailPovCameraConfig();
			break;
		case ERailCameraType.TeleportGate:
			camConfig = new RailPovCameraConfig();
			break;
		}
	}
}
