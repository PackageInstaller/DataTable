using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class PopUpPackageReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static PopUpPackageReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChtvYmplY3QvcG9wX3VwX3BhY2thZ2UucHJvdG8SDHByb3RvX29iamVjdCJM" + "CgxQb3BVcFBhY2thZ2USCgoCaWQYASABKAUSEgoKdW5sb2NrVGltZRgCIAEo" + "AxINCgVjb3VudBgDIAEoBRINCgVpc05ldxgEIAEoCEIXWhVweC9wcm90by9w" + "cm90b19vYmplY3RiBnByb3RvMw=="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(PopUpPackage), PopUpPackage.Parser, new string[4] { "Id", "UnlockTime", "Count", "IsNew" }, null, null, null)
		}));
	}
}
