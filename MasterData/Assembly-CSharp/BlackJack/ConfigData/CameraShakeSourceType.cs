using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum CameraShakeSourceType
{
	[OriginalName("CameraShakeSourceType_Custom")]
	CameraShakeSourceType_Custom,
	[OriginalName("CameraShakeSourceType_BeHit")]
	CameraShakeSourceType_BeHit,
	[OriginalName("CameraShakeSourceType_Explore")]
	CameraShakeSourceType_Explore
}
