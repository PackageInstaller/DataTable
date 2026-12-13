using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMountainEventNodeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMountainEventNodeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiVDb25maWdEYXRhTW91bnRhaW5FdmVudE5vZGVJbmZvLnByb3RvEhRCbGFj\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\n            RGF0YURlZmluZS5wcm90byL/AwofQ29uZmlnRGF0YU1vdW50YWluRXZlbnRO\n            b2RlSW5mbxIKCgJJRBgCIAEoBRIPCgdSZXdhcmRzGAMgAygFEjsKE05vcm1h\n            bERpYWxvZ1Jld2FyZHMYBCADKAsyHi5CbGFja0phY2suQ29uZmlnRGF0YS5J\n            dGVtSW5mbxI7ChNCZXR0ZXJEaWFsb2dSZXdhcmRzGAUgAygLMh4uQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEuSXRlbUluZm8SOQoRQmVzdERpYWxvZ1Jld2FyZHMY\n            BiADKAsyHi5CbGFja0phY2suQ29uZmlnRGF0YS5JdGVtSW5mbxIPCgdNb2Rl\n            bElkGAcgASgFEjkKBkV2ZW50MRgIIAMoCzIpLkJsYWNrSmFjay5Db25maWdE\n            YXRhLk1vdW50YWluRXZlbnRSYW5kb20SOQoGRXZlbnQyGAkgAygLMikuQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEuTW91bnRhaW5FdmVudFJhbmRvbRI5CgZFdmVu\n            dDMYCiADKAsyKS5CbGFja0phY2suQ29uZmlnRGF0YS5Nb3VudGFpbkV2ZW50\n            UmFuZG9tEgsKA0JHTRgLIAEoCRITCgtTd2VlcERyb3BJZBgMIAEoBRISCgpO\n            YW1lU3RyS2V5GA0gASgJEhIKCkRlc2NTdHJLZXkYDiABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMountainEventNodeInfo), ConfigDataMountainEventNodeInfo.Parser, new string[13]
			{
				"ID", "Rewards", "NormalDialogRewards", "BetterDialogRewards", "BestDialogRewards", "ModelId", "Event1", "Event2", "Event3", "BGM",
				"SweepDropId", "NameStrKey", "DescStrKey"
			}, null, null, null)
		}));
	}
}
