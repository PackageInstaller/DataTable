using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataStrangeMazeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataStrangeMazeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch9Db25maWdEYXRhU3RyYW5nZU1hemVJbmZvLnByb3RvEhRCbGFja0phY2su\r\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\r\n            ZmluZS5wcm90byLmAgoZQ29uZmlnRGF0YVN0cmFuZ2VNYXplSW5mbxIKCgJJ\r\n            RBgCIAEoBRISCgpBY3Rpdml0eUlkGAMgASgFEhEKCUtleUl0ZW1JZBgEIAEo\r\n            BRIwCglLZXlFdmVudHMYBSADKAsyHS5CbGFja0phY2suQ29uZmlnRGF0YS5J\r\n            bnRQYWlyEhgKEEJvc3NFdmVudEdyb3VwSWQYBiABKAUSEgoKV29ybGRNYXBJ\r\n            ZBgHIAEoBRJAChNCb3NzTm9ybWFsRXZlbnRJbmZvGAggAygLMiMuQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEuV2F5QW5kRXZlbnRJZBI1Cg5VbkxvY2tlZEV2ZW50\r\n            cxgJIAMoCzIdLkJsYWNrSmFjay5Db25maWdEYXRhLkludFBhaXISEQoJU2hv\r\n            d0l0ZW1zGAogAygFEhMKC1RpdGxlU3RyS2V5GAsgASgJEhUKDUNvbnRlbnRT\r\n            dHJLZXkYDCABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataStrangeMazeInfo), ConfigDataStrangeMazeInfo.Parser, new string[11]
			{
				"ID", "ActivityId", "KeyItemId", "KeyEvents", "BossEventGroupId", "WorldMapId", "BossNormalEventInfo", "UnLockedEvents", "ShowItems", "TitleStrKey",
				"ContentStrKey"
			}, null, null, null)
		}));
	}
}
