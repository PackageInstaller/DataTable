using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataAbyssReappearContentReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataAbyssReappearContentReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiRDb25maWdEYXRhQWJ5c3NSZWFwcGVhckNvbnRlbnQucHJvdG8SFEJsYWNr\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\n            YXRhRGVmaW5lLnByb3RvIscBCh5Db25maWdEYXRhQWJ5c3NSZWFwcGVhckNv\n            bnRlbnQSCgoCSUQYAiABKAUSEgoKQWN0aXZpdHlJZBgDIAEoBRITCgtMZXZl\n            bElkTGlzdBgEIAMoBRIdChVVcENoYXJhY3RlckluZm9JZExpc3QYBSADKAUS\n            DgoGQm9zc0lkGAYgASgFEkEKFkRhbWFnZUV2YWx1YXRlSW5mb0xpc3QYByAD\n            KAsyIS5CbGFja0phY2suQ29uZmlnRGF0YS5EYW1hZ2VTdGFnZWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataAbyssReappearContent), ConfigDataAbyssReappearContent.Parser, new string[6] { "ID", "ActivityId", "LevelIdList", "UpCharacterInfoIdList", "BossId", "DamageEvaluateInfoList" }, null, null, null)
		}));
	}
}
