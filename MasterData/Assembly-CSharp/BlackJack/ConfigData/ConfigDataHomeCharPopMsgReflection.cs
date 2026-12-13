using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataHomeCharPopMsgReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataHomeCharPopMsgReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch5Db25maWdEYXRhSG9tZUNoYXJQb3BNc2cucHJvdG8SFEJsYWNrSmFjay5D\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\n            aW5lLnByb3RvInAKGENvbmZpZ0RhdGFIb21lQ2hhclBvcE1zZxIKCgJJRBgC\n            IAEoBRISCgpWZXJzaW9uVGFnGAMgASgFEhsKE0RlZlJhbmRvbURpYWxvZ3Vl\n            SUQYBCADKAUSFwoPQ2xpY2tEaWFsb2d1ZUlEGAUgAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHomeCharPopMsg), ConfigDataHomeCharPopMsg.Parser, new string[4] { "ID", "VersionTag", "DefRandomDialogueID", "ClickDialogueID" }, null, null, null)
		}));
	}
}
