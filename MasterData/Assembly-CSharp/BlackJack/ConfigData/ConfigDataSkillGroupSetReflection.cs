using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSkillGroupSetReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSkillGroupSetReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch1Db25maWdEYXRhU2tpbGxHcm91cFNldC5wcm90bxIUQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\r\n            bmUucHJvdG8iXwoXQ29uZmlnRGF0YVNraWxsR3JvdXBTZXQSCgoCSUQYAiAB\r\n            KAUSOAoOU2tpbGxHcm91cExpc3QYAyADKA4yIC5CbGFja0phY2suQ29uZmln\r\n            RGF0YS5Ta2lsbEdyb3VwYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSkillGroupSet), ConfigDataSkillGroupSet.Parser, new string[2] { "ID", "SkillGroupList" }, null, null, null)
		}));
	}
}
