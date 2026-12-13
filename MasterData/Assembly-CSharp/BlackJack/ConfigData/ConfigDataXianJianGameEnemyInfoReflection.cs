using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataXianJianGameEnemyInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataXianJianGameEnemyInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhWGlhbkppYW5HYW1lRW5lbXlJbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byKRAwofQ29uZmlnRGF0YVhpYW5KaWFuR2FtZUVu\r\n            ZW15SW5mbxIKCgJJRBgCIAEoBRIKCgJIcBgDIAEoBRINCgVTcGVlZBgEIAEo\r\n            BRJQChhYaWFuSmlhbktpbGxlZEVmZmVjdFR5cGUYBSABKA4yLi5CbGFja0ph\r\n            Y2suQ29uZmlnRGF0YS5YaWFuSmlhbktpbGxlZEVmZmVjdFR5cGUSIQoZWGlh\r\n            bkppYW5LaWxsZWRFZmZlY3RWYWx1ZRgGIAEoBRImCh5YaWFuSmlhbktpbGxl\r\n            ZEVmZmVjdFZhbHVlRXh0cmEYByADKAUSUAoYWGlhbkppYW5BcnJpdmVFZmZl\r\n            Y3RUeXBlGAggASgOMi4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuWGlhbkppYW5B\r\n            cnJpdmVFZmZlY3RUeXBlEiEKGVhpYW5KaWFuQXJyaXZlRWZmZWN0VmFsdWUY\r\n            CSADKAUSHgoWRmlyc3RDaGFuZ2VSb3V0ZVNlY29uZBgKIAEoBRIVCg1QcmVm\r\n            YWJSZXNQYXRoGAsgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataXianJianGameEnemyInfo), ConfigDataXianJianGameEnemyInfo.Parser, new string[10] { "ID", "Hp", "Speed", "XianJianKilledEffectType", "XianJianKilledEffectValue", "XianJianKilledEffectValueExtra", "XianJianArriveEffectType", "XianJianArriveEffectValue", "FirstChangeRouteSecond", "PrefabResPath" }, null, null, null)
		}));
	}
}
