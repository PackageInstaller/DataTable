using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateCollectionSeriesReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateCollectionSeriesReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CixDb25maWdEYXRhVGVhcmxlc3NHYXRlQ29sbGVjdGlvblNlcmllcy5wcm90\r\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\r\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8idQomQ29uZmlnRGF0YVRlYXJsZXNz\r\n            R2F0ZUNvbGxlY3Rpb25TZXJpZXMSCgoCSUQYAiABKAUSGQoRQ29tcGxldGVD\r\n            b25kaXRpb24YAyABKAUSEAoISXRlbUxpc3QYBCADKAUSEgoKTmFtZVN0cktl\r\n            eRgFIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateCollectionSeries), ConfigDataTearlessGateCollectionSeries.Parser, new string[4] { "ID", "CompleteCondition", "ItemList", "NameStrKey" }, null, null, null)
		}));
	}
}
