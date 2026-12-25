using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataHomeTravelEventTextInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataHomeTravelEventTextInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhSG9tZVRyYXZlbEV2ZW50VGV4dEluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIosBCiFDb25maWdEYXRhSG9tZVRyYXZlbEV2\r\n            ZW50VGV4dEluZm8SCgoCSUQYAiABKAUSDgoGSWNvbklEGAMgASgFEgwKBERy\r\n            b3AYBCABKAUSDQoFRHJvcDEYBSABKAUSDQoFRHJvcDIYBiABKAUSDQoFRHJv\r\n            cDMYByABKAUSDwoHVGV4dExvYxgIIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHomeTravelEventTextInfo), ConfigDataHomeTravelEventTextInfo.Parser, new string[7] { "ID", "IconID", "Drop", "Drop1", "Drop2", "Drop3", "TextLoc" }, null, null, null)
		}));
	}
}
