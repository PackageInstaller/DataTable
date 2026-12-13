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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiJDb25maWdEYXRhRmFjaWxpdGllU3RhdGVJbmZvLnByb3RvEhRCbGFja0ph\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\n            YURlZmluZS5wcm90byKuBQocQ29uZmlnRGF0YUZhY2lsaXRpZVN0YXRlSW5m\n            bxIKCgJJRBgCIAEoBRI8Cg1UcmlnZ2VyRnVuY1RwGAMgASgOMiUuQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEuVHJpZ2dlckZ1bmNUeXBlEiQKHEZsdWVuY2VTY29w\n            ZUJ5QnVmUmFuZ2VUb0Zvcm0YBCABKAUSFAoMRmx1ZW5jZVNjb3BlGAUgASgF\n            EhoKElZhbGlkRmx1ZW5jZVRhcmdldBgGIAEoBRIUCgxGbHVlbmNlQnVmSWQY\n            ByABKAUSHgoWVHJpZ2dlclVzZUZsdWVuY2VTY29wZRgIIAEoCBITCgtUcmln\n            Z2VyQ2FtcBgJIAEoCBIYChBDYW5CZVNraWxsVGFyZ2V0GAogASgFEhEKCVZh\n            bGlkQ2FtcBgLIAMoBRIRCglWYWxpZFNpZ24YDCADKAUSEwoLVmFsaWRUYXJn\n            ZXQYDSABKAUSEgoKRHVyYWJpbGl0eRgOIAEoBRIUCgxUcmlnZ2VyQ291bnQY\n            DyABKAUSFgoOVHJpZ2dlclRvU3RhdGUYECABKAUSFQoNVmFuaXNoVG9TdGF0\n            ZRgRIAEoBRIQCghCdWZmTGlzdBgSIAMoBRIjChtLZWVwQnVmZkxpc3RXaGVu\n            Q2hhbmdlU3RhdGUYEyADKAUSEgoKR3JpZE1vZGlmeRgUIAEoBRIRCglBbmlt\n            YXRpb24YFSABKAkSFAoMQUlNb3ZlV2VpZ2h0GBYgASgFEhEKCUluVmlzaWJs\n            ZRgXIAEoCBIMCgRJY29uGBggASgJEhMKC0VmZmVjdFNjb3BlGBkgASgIEhYK\n            Dk5hbWVEZXNjU3RyS2V5GBogASgJEhYKDkJ1ZmZEZXNjU3RyS2V5GBsgASgJ\n            EhkKEURlc2NEeW5hbWljU3RyS2V5GBwgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFacilitieStateInfo), ConfigDataFacilitieStateInfo.Parser, new string[27]
			{
				"ID", "TriggerFuncTp", "FluenceScopeByBufRangeToForm", "FluenceScope", "ValidFluenceTarget", "FluenceBufId", "TriggerUseFluenceScope", "TriggerCamp", "CanBeSkillTarget", "ValidCamp",
				"ValidSign", "ValidTarget", "Durability", "TriggerCount", "TriggerToState", "VanishToState", "BuffList", "KeepBuffListWhenChangeState", "GridModify", "Animation",
				"AIMoveWeight", "InVisible", "Icon", "EffectScope", "NameDescStrKey", "BuffDescStrKey", "DescDynamicStrKey"
			}, null, null, null)
		}));
	}
}
