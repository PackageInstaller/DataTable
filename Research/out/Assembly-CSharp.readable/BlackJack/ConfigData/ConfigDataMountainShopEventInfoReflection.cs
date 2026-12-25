using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMountainShopEventInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMountainShopEventInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhTW91bnRhaW5TaG9wRXZlbnRJbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byKsAQofQ29uZmlnRGF0YU1vdW50YWluU2hvcEV2\r\n            ZW50SW5mbxIKCgJJRBgCIAEoBRIUCgxTZWxsUXVhbnRpdHkYAyABKAUSNwoF\r\n            SXRlbXMYBCADKAsyKC5CbGFja0phY2suQ29uZmlnRGF0YS5JdGVtSW5mb1dp\r\n            dGhXZWlnaHQSDgoGV2VpZ2h0GAUgASgFEg0KBUdyb3VwGAYgASgFEg8KB01v\r\n            ZGVsSWQYByABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMountainShopEventInfo), ConfigDataMountainShopEventInfo.Parser, new string[6] { "ID", "SellQuantity", "Items", "Weight", "Group", "ModelId" }, null, null, null)
		}));
	}
}
