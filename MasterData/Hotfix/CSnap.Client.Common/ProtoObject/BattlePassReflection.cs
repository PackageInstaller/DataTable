using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class BattlePassReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BattlePassReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChhvYmplY3QvYmF0dGxlX3Bhc3MucHJvdG8SDHByb3RvX29iamVjdCJoCgVC" + "UGFzcxINCgVsZXZlbBgBIAEoBRINCgVzdGFnZRgCIAEoBRILCgNleHAYAyAB" + "KAUSFwoPbGV2ZWxSZXdhcmRGbGFnGAQgAygFEhsKE2hpZ2hMZXZlbFJld2Fy" + "ZEZsYWcYBSADKAUiNAoEVGFzaxIKCgJpZBgBIAEoBRIQCghwcm9ncmVzcxgC" + "IAEoBRIOCgZzdGF0dXMYAyABKAVCF1oVcHgvcHJvdG8vcHJvdG9fb2JqZWN0" + "YgZwcm90bzM="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(BPass), BPass.Parser, new string[5] { "Level", "Stage", "Exp", "LevelRewardFlag", "HighLevelRewardFlag" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(Task), Task.Parser, new string[3] { "Id", "Progress", "Status" }, null, null, null)
		}));
	}
}
