using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataYunShanRepeatInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataYunShanRepeatInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiFDb25maWdEYXRhWXVuU2hhblJlcGVhdEluZm8ucHJvdG8SFEJsYWNrSmFj\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\n            RGVmaW5lLnByb3RvIs0CChtDb25maWdEYXRhWXVuU2hhblJlcGVhdEluZm8S\n            CgoCSUQYAiABKAUSDQoFTGV2ZWwYAyABKAUSDAoEQXJlYRgEIAEoBRITCgtQ\n            cmVVbmxvY2tJZBgFIAEoBRIVCg1CYXR0bGVTY2VuZUlkGAYgASgFEg4KBklz\n            TG9vcBgHIAEoCBITCgtTd2VlcEl0ZW1JZBgIIAEoBRIWCg5GaXJzdFVzZUVu\n            ZXJneRgJIAEoBRIRCglVc2VFbmVyZ3kYCiABKAUSEwoLRmlyc3REcm9wSWQY\n            CyABKAUSDgoGRHJvcElkGAwgASgFEhYKDkZpcnN0UGxheWVyRXhwGA0gASgF\n            EhEKCVBsYXllckV4cBgOIAEoBRIUCgxGaXJzdENoYXJFeHAYDyABKAUSDwoH\n            Q2hhckV4cBgQIAEoBRISCgpOYW1lU3RyS2V5GBEgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataYunShanRepeatInfo), ConfigDataYunShanRepeatInfo.Parser, new string[16]
			{
				"ID", "Level", "Area", "PreUnlockId", "BattleSceneId", "IsLoop", "SweepItemId", "FirstUseEnergy", "UseEnergy", "FirstDropId",
				"DropId", "FirstPlayerExp", "PlayerExp", "FirstCharExp", "CharExp", "NameStrKey"
			}, null, null, null)
		}));
	}
}
