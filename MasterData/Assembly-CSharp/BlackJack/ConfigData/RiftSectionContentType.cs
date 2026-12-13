using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum RiftSectionContentType
{
	[OriginalName("RiftSectionContentType_None")]
	RiftSectionContentType_None,
	[OriginalName("RiftSectionContentType_Dialog")]
	RiftSectionContentType_Dialog,
	[OriginalName("RiftSectionContentType_Battle")]
	RiftSectionContentType_Battle
}
