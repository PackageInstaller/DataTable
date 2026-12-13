using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMountainDialogEventInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMountainDialogEventInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhTW91bnRhaW5EaWFsb2dFdmVudEluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIukBCiFDb25maWdEYXRhTW91bnRhaW5EaWFs\r\n            b2dFdmVudEluZm8SCgoCSUQYAiABKAUSOQoEVHlwZRgDIAEoDjIrLkJsYWNr\r\n            SmFjay5Db25maWdEYXRhLk1vdW50YWluRXZlbnROb2RlVHlwZRIOCgZXZWln\r\n            aHQYBCABKAUSDQoFR3JvdXAYBSABKAUSOQoHRGlhbG9ncxgGIAMoCzIoLkJs\r\n            YWNrSmFjay5Db25maWdEYXRhLk1vdW50YWluRGlhbG9nSW5mbxIPCgdNb2Rl\r\n            bElkGAcgASgFEhIKClRleHRTdHJLZXkYCCABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMountainDialogEventInfo), ConfigDataMountainDialogEventInfo.Parser, new string[7] { "ID", "Type", "Weight", "Group", "Dialogs", "ModelId", "TextStrKey" }, null, null, null)
		}));
	}
}
