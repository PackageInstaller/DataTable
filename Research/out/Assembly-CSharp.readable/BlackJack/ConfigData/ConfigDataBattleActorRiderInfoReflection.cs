using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattleActorRiderInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattleActorRiderInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhQmF0dGxlQWN0b3JSaWRlckluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIq4CCh5Db25maWdEYXRhQmF0dGxlQWN0b3JSaWRl\r\n            ckluZm8SCgoCSUQYAiABKAUSEgoKUmlkZXJCdWZJZBgDIAEoBRIQCghTaGlC\r\n            dWZJZBgEIAEoBRIUCgxJbml0U2hpTGV2ZWwYBSABKAUSEwoLTWF4U2hpTGV2\r\n            ZWwYBiABKAUSIQoZTW92ZUxlbmd0aFRvR2V0U2hpSW5SaWRlchgHIAEoBRIk\r\n            ChxSZW1vdmVTaGlJblJpZGVyV2hlbkF0dGFja2VkGAggASgFEiMKG01vdmVM\r\n            ZW5ndGhUb0dldFNoaUluTm9SaWRlchgJIAEoBRIfChdHZXRPblJpZGVyQXR0\r\n            YWNoQnVmTGlzdBgKIAMoBRIgChhHZXRPZmZSaWRlckF0dGFjaEJ1Zkxpc3QY\r\n            CyADKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattleActorRiderInfo), ConfigDataBattleActorRiderInfo.Parser, new string[10] { "ID", "RiderBufId", "ShiBufId", "InitShiLevel", "MaxShiLevel", "MoveLengthToGetShiInRider", "RemoveShiInRiderWhenAttacked", "MoveLengthToGetShiInNoRider", "GetOnRiderAttachBufList", "GetOffRiderAttachBufList" }, null, null, null)
		}));
	}
}
