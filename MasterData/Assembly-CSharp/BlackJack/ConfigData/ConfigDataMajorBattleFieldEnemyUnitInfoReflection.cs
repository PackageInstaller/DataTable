using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMajorBattleFieldEnemyUnitInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMajorBattleFieldEnemyUnitInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci1Db25maWdEYXRhTWFqb3JCYXR0bGVGaWVsZEVuZW15VW5pdEluZm8ucHJv\r\n            dG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnBy\r\n            b3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIrwBCidDb25maWdEYXRhTWFqb3JC\r\n            YXR0bGVGaWVsZEVuZW15VW5pdEluZm8SCgoCSUQYAiABKAUSPQoES2luZBgD\r\n            IAEoDjIvLkJsYWNrSmFjay5Db25maWdEYXRhLk1ham9yQmF0dGxlRmllbGRF\r\n            bmVteUtpbmQSRgoHTWVtYmVycxgEIAMoCzI1LkJsYWNrSmFjay5Db25maWdE\r\n            YXRhLk1ham9yQmF0dGxlRmllbGRFbmVteU1lbWJlckl0ZW1iBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMajorBattleFieldEnemyUnitInfo), ConfigDataMajorBattleFieldEnemyUnitInfo.Parser, new string[3] { "ID", "Kind", "Members" }, null, null, null)
		}));
	}
}
