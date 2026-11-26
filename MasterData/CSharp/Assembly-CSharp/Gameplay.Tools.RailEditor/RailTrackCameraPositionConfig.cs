using System;

namespace Gameplay.Tools.RailEditor;

[Serializable]
[ConfigPrefix("RailTrackCameraPosition_")]
public class RailTrackCameraPositionConfig : RailConfigBase
{
	public float pathPosition;

	public RailTrackCameraPositionConfig()
	{
		Type = ERailConfigType.RailTrackCameraPosition;
	}
}
