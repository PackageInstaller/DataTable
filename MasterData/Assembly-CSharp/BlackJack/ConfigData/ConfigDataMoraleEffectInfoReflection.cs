using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMoraleEffectInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMoraleEffectInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiBDb25maWdEYXRhTW9yYWxlRWZmZWN0SW5mby5wcm90bxIUQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\r\n            ZWZpbmUucHJvdG8i/gEKGkNvbmZpZ0RhdGFNb3JhbGVFZmZlY3RJbmZvEgoK\r\n            AklEGAIgASgFEhAKCEl0ZW1JbmZvGAMgAygFEgsKA0VmeBgEIAEoCRINCgVQ\r\n            b2ludBgFIAMoBRISCgpSaWdodFBvaW50GAYgAygFEhIKClN0YXJ0UG9pbnQY\r\n            ByABKAUSNgoIU2hvd0luZm8YCCADKAsyJC5CbGFja0phY2suQ29uZmlnRGF0\r\n            YS5Nb3JhbGVTaG93SW5mbxIRCglCYXNlUG9pbnQYCSABKAUSMwoFU3RhdGUY\r\n            CiADKAsyJC5CbGFja0phY2suQ29uZmlnRGF0YS5Nb3JhbGVTaG93SW5mb2IG\r\n            cHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMoraleEffectInfo), ConfigDataMoraleEffectInfo.Parser, new string[9] { "ID", "ItemInfo", "Efx", "Point", "RightPoint", "StartPoint", "ShowInfo", "BasePoint", "State" }, null, null, null)
		}));
	}
}
