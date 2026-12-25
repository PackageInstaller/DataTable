using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum RiftSectionBehavieType
{
	[OriginalName("RiftSectionBehavieType_None")]
	RiftSectionBehavieType_None,
	[OriginalName("RiftSectionBehavieType_Scenario")]
	RiftSectionBehavieType_Scenario,
	[OriginalName("RiftSectionBehavieType_Event")]
	RiftSectionBehavieType_Event,
	[OriginalName("RiftSectionBehavieType_Hide")]
	RiftSectionBehavieType_Hide,
	[OriginalName("RiftSectionBehavieType_Show")]
	RiftSectionBehavieType_Show
}
