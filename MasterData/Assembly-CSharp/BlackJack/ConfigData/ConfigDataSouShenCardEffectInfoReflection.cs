using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenCardEffectInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenCardEffectInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhU291U2hlbkNhcmRFZmZlY3RJbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byJqCh9Db25maWdEYXRhU291U2hlbkNhcmRFZmZl\r\n            Y3RJbmZvEgoKAklEGAIgASgFEg8KB0VmZmVjdHMYAyADKAUSDwoHQmluZFRh\r\n            ZxgEIAEoBRIZChFEZXNjcmlwdGlvblN0cktleRgFIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenCardEffectInfo), ConfigDataSouShenCardEffectInfo.Parser, new string[4] { "ID", "Effects", "BindTag", "DescriptionStrKey" }, null, null, null)
		}));
	}
}
