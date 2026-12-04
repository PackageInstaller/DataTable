using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoDb;

public static class ItemOutputMoniterReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ItemOutputMoniterReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChxkYi9pdGVtX291dHB1dF9tb25pdGVyLnByb3RvEghwcm90b19kYhohb2Jq" + "ZWN0L3dlZWtfbW9udGhfY2FyZF9pbmZvLnByb3RvIkMKDkl0ZW1PdXRwdXRJ" + "bmZvEg4KBml0ZW1JZBgBIAEoBRINCgVjb3VudBgCIAEoBRISCgp1cGRhdGVU" + "aW1lGAMgASgDIpQBChJVc2VySXRlbU91dHB1dEluZm8SNgoFaXRlbXMYASAD" + "KAsyJy5wcm90b19kYi5Vc2VySXRlbU91dHB1dEluZm8uSXRlbXNFbnRyeRpG" + "CgpJdGVtc0VudHJ5EgsKA2tleRgBIAEoBRInCgV2YWx1ZRgCIAEoCzIYLnBy" + "b3RvX2RiLkl0ZW1PdXRwdXRJbmZvOgI4AUITWhFweC9wcm90by9wcm90b19k" + "YmIGcHJvdG8z"), new FileDescriptor[1] { WeekMonthCardInfoReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(ItemOutputInfo), ItemOutputInfo.Parser, new string[3] { "ItemId", "Count", "UpdateTime" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserItemOutputInfo), UserItemOutputInfo.Parser, new string[1] { "Items" }, null, null, new GeneratedClrTypeInfo[1])
		}));
	}
}
