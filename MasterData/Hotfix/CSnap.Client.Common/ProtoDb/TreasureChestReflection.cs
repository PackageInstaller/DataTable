using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoDb;

public static class TreasureChestReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static TreasureChestReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChdkYi90cmVhc3VyZV9jaGVzdC5wcm90bxIIcHJvdG9fZGIaG29iamVjdC90" + "cmVhc3VyZV9jaGVzdC5wcm90byKcAgoNVHJlYXN1cmVDaGVzdBJGChl0aW1l" + "VHJlYXN1cmVDaGVzdFNsb3RMaXN0GAEgAygLMiMucHJvdG9fb2JqZWN0LlRp" + "bWVUcmVhc3VyZUNoZXN0U2xvdBJhCh10ZW1wb3JhcnlUaW1lVHJlYXN1cmVD" + "aGVzdE1hcBgCIAMoCzI6LnByb3RvX2RiLlRyZWFzdXJlQ2hlc3QuVGVtcG9y" + "YXJ5VGltZVRyZWFzdXJlQ2hlc3RNYXBFbnRyeRIaChJ1bmxvY2tDaGVzdElk" + "UXVldWUYAyADKAUaRAoiVGVtcG9yYXJ5VGltZVRyZWFzdXJlQ2hlc3RNYXBF" + "bnRyeRILCgNrZXkYASABKAUSDQoFdmFsdWUYAiABKAU6AjgBQhNaEXB4L3By" + "b3RvL3Byb3RvX2RiYgZwcm90bzM="), new FileDescriptor[1] { ProtoObject.TreasureChestReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(TreasureChest), TreasureChest.Parser, new string[3] { "TimeTreasureChestSlotList", "TemporaryTimeTreasureChestMap", "UnlockChestIdQueue" }, null, null, new GeneratedClrTypeInfo[1])
		}));
	}
}
