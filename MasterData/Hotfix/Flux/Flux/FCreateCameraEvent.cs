using CustomGamePlay;

namespace Flux;

[FEvent("Camera/CreateCamera", typeof(FCameraTrack))]
public class FCreateCameraEvent : FEvent
{
	public CameraSpawnParam Param;
}
