using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharacterKillEffectInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharacterKillEffectInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CidDb25maWdEYXRhQ2hhcmFjdGVyS2lsbEVmZmVjdEluZm8ucHJvdG8SFEJs\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\n            dWJEYXRhRGVmaW5lLnByb3RvIq4ECiFDb25maWdEYXRhQ2hhcmFjdGVyS2ls\n            bEVmZmVjdEluZm8SCgoCSUQYAiABKAUSPAoOS2lsbEVmZmVjdFR5cGUYAyAB\n            KA4yJC5CbGFja0phY2suQ29uZmlnRGF0YS5LaWxsRWZmZWN0VHlwZRIUCgxV\n            bmxvY2tJdGVtSWQYBCABKAUSFAoMTWF4U2xvdENvdW50GAUgASgFEhcKD0Rl\n            Y29tcG9zZURyb3BJZBgGIAEoBRIXCg9EZWNvbXBvc2VNYWlsSWQYByABKAUS\n            NwoPU2VsbEluR2lmdEluZm9zGAggAygLMh4uQmxhY2tKYWNrLkNvbmZpZ0Rh\n            dGEuR2lmdEluZm8SFwoPT3duZXJDaGFySWRMaXN0GAkgAygFEgwKBEljb24Y\n            CiABKAkSEwoLRWZ4Q29uZmlnSWQYCyABKAUSJQodV2FpdFRpbWVCZWZvcmVT\n            Y2VuZURlYWRFZmZlY3QYDCABKAUSKgoiV2FpdFRpbWVCZWZvcmVTY2VuZURl\n            YWRBY3RvclJlbW92ZRgNIAEoBRIeChZLaWxsRWZmZWN0RHVyYXRpb25UaW1l\n            GA4gASgFEhcKD1Nob3dUaW1laW5lUGF0aBgPIAEoCRISCgpJc0NoYW1waW9u\n            GBAgASgFEhIKCk5hbWVTdHJLZXkYESABKAkSGwoTVW5Mb2NrRGVzVGV4dFN0\n            cktleRgSIAEoCRIbChNWZXJ0aWNhbExhYmVsU3RyS2V5GBMgASgJYgZwcm90\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterKillEffectInfo), ConfigDataCharacterKillEffectInfo.Parser, new string[18]
			{
				"ID", "KillEffectType", "UnlockItemId", "MaxSlotCount", "DecomposeDropId", "DecomposeMailId", "SellInGiftInfos", "OwnerCharIdList", "Icon", "EfxConfigId",
				"WaitTimeBeforeSceneDeadEffect", "WaitTimeBeforeSceneDeadActorRemove", "KillEffectDurationTime", "ShowTimeinePath", "IsChampion", "NameStrKey", "UnLockDesTextStrKey", "VerticalLabelStrKey"
			}, null, null, null)
		}));
	}
}
