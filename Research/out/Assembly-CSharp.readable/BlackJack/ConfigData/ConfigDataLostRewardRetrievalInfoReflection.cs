using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataLostRewardRetrievalInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataLostRewardRetrievalInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhTG9zdFJld2FyZFJldHJpZXZhbEluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIm8KIUNvbmZpZ0RhdGFMb3N0UmV3YXJkUmV0\r\n            cmlldmFsSW5mbxIKCgJJRBgCIAEoBRIYChBDb21tb25JdGVtUmV3YXJkGAMg\r\n            ASgFEhIKClBhaWRSZXdhcmQYBCABKAUSEAoIUGF5Q291bnQYBSABKAViBnBy\r\n            b3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataLostRewardRetrievalInfo), ConfigDataLostRewardRetrievalInfo.Parser, new string[4] { "ID", "CommonItemReward", "PaidReward", "PayCount" }, null, null, null)
		}));
	}
}
