using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFengShenEffectGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFengShenEffectGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhRmVuZ1NoZW5FZmZlY3RHcm91cEluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIuMBCiFDb25maWdEYXRhRmVuZ1NoZW5FZmZl\r\n            Y3RHcm91cEluZm8SCgoCSUQYAiABKAUSEQoJRWZmZWN0SWRzGAMgAygFEh0K\r\n            FUlzVHJhaW5pbmdFZmZlY3RHcm91cBgEIAEoCBIMCgRJY29uGAUgASgJEiwK\r\n            BlJhcml0eRgGIAEoDjIcLkJsYWNrSmFjay5Db25maWdEYXRhLlJhcml0eRIQ\r\n            CghTaG93VHlwZRgHIAEoBRIYChBFZmZlY3ROYW1lU3RyS2V5GAggASgJEhgK\r\n            EEVmZmVjdERlc2NTdHJLZXkYCSABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFengShenEffectGroupInfo), ConfigDataFengShenEffectGroupInfo.Parser, new string[8] { "ID", "EffectIds", "IsTrainingEffectGroup", "Icon", "Rarity", "ShowType", "EffectNameStrKey", "EffectDescStrKey" }, null, null, null)
		}));
	}
}
