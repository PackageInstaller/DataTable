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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CixDb25maWdEYXRhVGVhcmxlc3NHYXRlQ29sbGVjdGlvblNlcmllcy5wcm90\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8idQomQ29uZmlnRGF0YVRlYXJsZXNz\n            R2F0ZUNvbGxlY3Rpb25TZXJpZXMSCgoCSUQYAiABKAUSGQoRQ29tcGxldGVD\n            b25kaXRpb24YAyABKAUSEAoISXRlbUxpc3QYBCADKAUSEgoKTmFtZVN0cktl\n            eRgFIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateCollectionSeries), ConfigDataTearlessGateCollectionSeries.Parser, new string[4] { "ID", "CompleteCondition", "ItemList", "NameStrKey" }, null, null, null)
		}));
	}
}
