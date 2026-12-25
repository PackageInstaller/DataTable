using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFacilitieStateInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFacilitieStateInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhRmFjaWxpdGllU3RhdGVJbmZvLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byL0BQocQ29uZmlnRGF0YUZhY2lsaXRpZVN0YXRlSW5m\r\n            bxIKCgJJRBgCIAEoBRI8Cg1UcmlnZ2VyRnVuY1RwGAMgASgOMiUuQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEuVHJpZ2dlckZ1bmNUeXBlEiQKHEZsdWVuY2VTY29w\r\n            ZUJ5QnVmUmFuZ2VUb0Zvcm0YBCABKAUSFAoMRmx1ZW5jZVNjb3BlGAUgASgF\r\n            EhoKElZhbGlkRmx1ZW5jZVRhcmdldBgGIAEoBRIUCgxGbHVlbmNlQnVmSWQY\r\n            ByABKAUSHgoWVHJpZ2dlclVzZUZsdWVuY2VTY29wZRgIIAEoCBITCgtUcmln\r\n            Z2VyQ2FtcBgJIAEoCBIYChBDYW5CZVNraWxsVGFyZ2V0GAogASgFEhEKCVZh\r\n            bGlkQ2FtcBgLIAMoBRIRCglWYWxpZFNpZ24YDCADKAUSEwoLVmFsaWRUYXJn\r\n            ZXQYDSABKAUSEgoKRHVyYWJpbGl0eRgOIAEoBRIUCgxUcmlnZ2VyQ291bnQY\r\n            DyABKAUSFgoOVHJpZ2dlclRvU3RhdGUYECABKAUSFQoNVmFuaXNoVG9TdGF0\r\n            ZRgRIAEoBRIQCghCdWZmTGlzdBgSIAMoBRIjChtLZWVwQnVmZkxpc3RXaGVu\r\n            Q2hhbmdlU3RhdGUYEyADKAUSEgoKR3JpZE1vZGlmeRgUIAEoBRIRCglBbmlt\r\n            YXRpb24YFSABKAkSFAoMQUlNb3ZlV2VpZ2h0GBYgASgFEhEKCUluVmlzaWJs\r\n            ZRgXIAEoCBIMCgRJY29uGBggASgJEhMKC0VmZmVjdFNjb3BlGBkgASgIEkQK\r\n            C0R5bmFtaWNUeXBlGBogASgOMi8uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuRmFj\r\n            aWxpdGllU3RhdGVEeW5hbWljVHlwZRIWCg5OYW1lRGVzY1N0cktleRgbIAEo\r\n            CRIWCg5CdWZmRGVzY1N0cktleRgcIAEoCRIZChFEZXNjRHluYW1pY1N0cktl\r\n            eRgdIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFacilitieStateInfo), ConfigDataFacilitieStateInfo.Parser, new string[28]
			{
				"ID", "TriggerFuncTp", "FluenceScopeByBufRangeToForm", "FluenceScope", "ValidFluenceTarget", "FluenceBufId", "TriggerUseFluenceScope", "TriggerCamp", "CanBeSkillTarget", "ValidCamp",
				"ValidSign", "ValidTarget", "Durability", "TriggerCount", "TriggerToState", "VanishToState", "BuffList", "KeepBuffListWhenChangeState", "GridModify", "Animation",
				"AIMoveWeight", "InVisible", "Icon", "EffectScope", "DynamicType", "NameDescStrKey", "BuffDescStrKey", "DescDynamicStrKey"
			}, null, null, null)
		}));
	}
}
