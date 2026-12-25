using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum MultiDropFuncType
{
	[OriginalName("MultiDropFuncType_None")]
	MultiDropFuncType_None,
	[OriginalName("MultiDropFuncType_RiftNormal")]
	MultiDropFuncType_RiftNormal,
	[OriginalName("MultiDropFuncType_RiftHard")]
	MultiDropFuncType_RiftHard,
	[OriginalName("MultiDropFuncType_SpiritLight")]
	MultiDropFuncType_SpiritLight,
	[OriginalName("MultiDropFuncType_CreateLife")]
	MultiDropFuncType_CreateLife,
	[OriginalName("MultiDropFuncType_ExpInstance")]
	MultiDropFuncType_ExpInstance
}
