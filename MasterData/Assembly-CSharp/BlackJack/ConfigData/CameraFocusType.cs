using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum CameraFocusType
{
	[OriginalName("CameraFocusType_None")]
	CameraFocusType_None,
	[OriginalName("CameraFocusType_Self")]
	CameraFocusType_Self,
	[OriginalName("CameraFocusType_Target")]
	CameraFocusType_Target
}
