using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSoundEffectReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSoundEffectReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            ChtDb25maWdEYXRhU291bmRFZmZlY3QucHJvdG8SFEJsYWNrSmFjay5Db25m\n            aWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVmaW5l\n            LnByb3RvIp4BChVDb25maWdEYXRhU291bmRFZmZlY3QSCgoCSUQYAiABKAUS\n            EgoKVW5pcXVlTmFtZRgDIAEoCRIRCglFdmVudE5hbWUYBCABKAkSEwoLU3Rh\n            dGVHcm91cHMYBSADKAkSEgoKU3RhdGVOYW1lcxgGIAMoCRIUCgxTd2l0Y2hH\n            cm91cHMYByADKAkSEwoLU3dpdGNoTmFtZXMYCCADKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSoundEffect), ConfigDataSoundEffect.Parser, new string[7] { "ID", "UniqueName", "EventName", "StateGroups", "StateNames", "SwitchGroups", "SwitchNames" }, null, null, null)
		}));
	}
}
