using System;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public static class ActivitySocialFissionReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ActivitySocialFissionReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CiBkYi9hY3Rpdml0eV9zb2NpYWxfZmlzc2lvbi5wcm90bxIIcHJvdG9fZGIi" + "ZgoKQmluZGVySW5mbxILCgN1aWQYASABKA0SGQoRc2luZ2xlQmF0dGxlQ291" + "bnQYAiABKAUSGwoTdG9nZXRoZXJCYXR0bGVDb3VudBgDIAEoBRITCgtoYXNS" + "ZXdhcmRlZBgEIAEoCCKfAQodVXNlckFjdGl2aXR5U29jaWFsRmlzc2lvbklu" + "Zm8SEgoKaW52aXRlQ29kZRgBIAEoCRIXCg9ib3VuZEludml0ZUNvZGUYAiAB" + "KAkSKQoLYmluZGVyVXNlcnMYAyADKAsyFC5wcm90b19kYi5CaW5kZXJJbmZv" + "EhIKCmNyZWF0ZVRpbWUYBCABKAMSEgoKYWN0aXZpdHlJZBgFIAEoBUITWhFw" + "eC9wcm90by9wcm90b19kYmIGcHJvdG8z"), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(BinderInfo), BinderInfo.Parser, new string[4] { "Uid", "SingleBattleCount", "TogetherBattleCount", "HasRewarded" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserActivitySocialFissionInfo), UserActivitySocialFissionInfo.Parser, new string[5] { "InviteCode", "BoundInviteCode", "BinderUsers", "CreateTime", "ActivityId" }, null, null, null)
		}));
	}
}
