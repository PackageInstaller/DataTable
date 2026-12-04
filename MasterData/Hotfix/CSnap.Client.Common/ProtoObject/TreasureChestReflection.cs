using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class TreasureChestReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static TreasureChestReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChtvYmplY3QvdHJlYXN1cmVfY2hlc3QucHJvdG8SDHByb3RvX29iamVjdCK4" + "AgoZVGltZVRyZWFzdXJlQ2hlc3RTbG90TGlzdBJGChl0aW1lVHJlYXN1cmVD" + "aGVzdFNsb3RMaXN0GAEgAygLMiMucHJvdG9fb2JqZWN0LlRpbWVUcmVhc3Vy" + "ZUNoZXN0U2xvdBJxCh10ZW1wb3JhcnlUaW1lVHJlYXN1cmVDaGVzdE1hcBgC" + "IAMoCzJKLnByb3RvX29iamVjdC5UaW1lVHJlYXN1cmVDaGVzdFNsb3RMaXN0" + "LlRlbXBvcmFyeVRpbWVUcmVhc3VyZUNoZXN0TWFwRW50cnkSGgoSdW5sb2Nr" + "Q2hlc3RJZFF1ZXVlGAMgAygFGkQKIlRlbXBvcmFyeVRpbWVUcmVhc3VyZUNo" + "ZXN0TWFwRW50cnkSCwoDa2V5GAEgASgFEg0KBXZhbHVlGAIgASgFOgI4ASJh" + "ChVUaW1lVHJlYXN1cmVDaGVzdFNsb3QSFwoPdHJlYXN1cmVDaGVzdElkGAEg" + "ASgFEhEKCXN0YXJ0VGltZRgCIAEoAxIKCgJpZBgDIAEoBRIQCghpc1VubG9j" + "axgEIAEoCEIXWhVweC9wcm90by9wcm90b19vYmplY3RiBnByb3RvMw=="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(TimeTreasureChestSlotList), TimeTreasureChestSlotList.Parser, new string[3] { "TimeTreasureChestSlotList_", "TemporaryTimeTreasureChestMap", "UnlockChestIdQueue" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(TimeTreasureChestSlot), TimeTreasureChestSlot.Parser, new string[4] { "TreasureChestId", "StartTime", "Id", "IsUnlock" }, null, null, null)
		}));
	}
}
