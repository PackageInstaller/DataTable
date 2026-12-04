using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class AvatarDecorationReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static AvatarDecorationReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Ch9tZXNzYWdlL2F2YXRhcl9kZWNvcmF0aW9uLnByb3RvEgtwcm90b19jc21z" + "Zxoeb2JqZWN0L2F2YXRhcl9kZWNvcmF0aW9uLnByb3RvGhNvYmplY3QvY29t" + "bW9uLnByb3RvIt8BChxTQ19Ob3RpZnlBbGxBdmF0YXJEZWNvcmF0aW9uEl8K" + "E2F2YXRhckRlY29yYXRpb25NYXAYASADKAsyQi5wcm90b19jc21zZy5TQ19O" + "b3RpZnlBbGxBdmF0YXJEZWNvcmF0aW9uLkF2YXRhckRlY29yYXRpb25NYXBF" + "bnRyeRpeChhBdmF0YXJEZWNvcmF0aW9uTWFwRW50cnkSCwoDa2V5GAEgASgF" + "EjEKBXZhbHVlGAIgASgLMiIucHJvdG9fb2JqZWN0LkF2YXRhckRlY29yYXRp" + "b25MaXN0OgI4ASKMAQocU0NfTm90aWZ5QWRkQXZhdGFyRGVjb3JhdGlvbhIa" + "ChJhdmF0YXJEZWNvcmF0aW9uSWQYASABKAUSDQoFSXNOZXcYAyABKAgSEgoK" + "ZXhwaXJlVGltZRgEIAEoAxITCgtsYXN0QWRkVGltZRgFIAEoBRIYChBleHBl" + "cmllbmNlQ2FyZElkGAYgASgFImQKF0NTX1dlYXJBdmF0YXJEZWNvcmF0aW9u" + "EhoKEmF2YXRhckRlY29yYXRpb25JZBgBIAEoBRINCgVpbmRleBgCIAEoBRIO" + "CgZyb2xlSWQYAyABKAUSDgoGcGFydElkGAQgASgFIncKF1NDX1dlYXJBdmF0" + "YXJEZWNvcmF0aW9uEhEKCWVycm9yQ29kZRgBIAEoBRIaChJhdmF0YXJEZWNv" + "cmF0aW9uSWQYAiABKAUSDQoFaW5kZXgYAyABKAUSDgoGcm9sZUlkGAQgASgF" + "Eg4KBnBhcnRJZBgFIAEoBSI7ChlDU19VbldlYXJBdmF0YXJEZWNvcmF0aW9u" + "Eg4KBnJvbGVJZBgBIAEoBRIOCgZwYXJ0SWQYAiABKAUiTgoZU0NfVW5XZWFy" + "QXZhdGFyRGVjb3JhdGlvbhIRCgllcnJvckNvZGUYASABKAUSDgoGcm9sZUlk" + "GAIgASgFEg4KBnBhcnRJZBgDIAEoBSJsCh5DU19SZXBsYWNlV2VhckF2YXRh" + "ckRlY29yYXRpb24SEQoJbmV3Um9sZUlkGAEgASgFEhEKCW5ld1BhcnRJZBgC" + "IAEoBRIRCglvbGRSb2xlSWQYAyABKAUSEQoJb2xkUGFydElkGAQgASgFIn8K" + "HlNDX1JlcGxhY2VXZWFyQXZhdGFyRGVjb3JhdGlvbhIRCgllcnJvckNvZGUY" + "ASABKAUSEQoJbmV3Um9sZUlkGAIgASgFEhEKCW5ld1BhcnRJZBgDIAEoBRIR" + "CglvbGRSb2xlSWQYBCABKAUSEQoJb2xkUGFydElkGAUgASgFItsBChxDU19D" + "YW5jZWxBdmF0YXJEZWNvcmF0aW9uUmVkEmMKFWF2YXRhckRlY29yYXRpb25J" + "ZE1hcBgBIAMoCzJELnByb3RvX2NzbXNnLkNTX0NhbmNlbEF2YXRhckRlY29y" + "YXRpb25SZWQuQXZhdGFyRGVjb3JhdGlvbklkTWFwRW50cnkaVgoaQXZhdGFy" + "RGVjb3JhdGlvbklkTWFwRW50cnkSCwoDa2V5GAEgASgFEicKBXZhbHVlGAIg" + "ASgLMhgucHJvdG9fb2JqZWN0LkFycmF5SW50MzI6AjgBIu4BChxTQ19DYW5j" + "ZWxBdmF0YXJEZWNvcmF0aW9uUmVkEhEKCWVycm9yQ29kZRgBIAEoBRJjChVh" + "dmF0YXJEZWNvcmF0aW9uSWRNYXAYAiADKAsyRC5wcm90b19jc21zZy5TQ19D" + "YW5jZWxBdmF0YXJEZWNvcmF0aW9uUmVkLkF2YXRhckRlY29yYXRpb25JZE1h" + "cEVudHJ5GlYKGkF2YXRhckRlY29yYXRpb25JZE1hcEVudHJ5EgsKA2tleRgB" + "IAEoBRInCgV2YWx1ZRgCIAEoCzIYLnByb3RvX29iamVjdC5BcnJheUludDMy" + "OgI4ASI+Ch9TQ19Ob3RpZnlFeHBpcmVBdmF0YXJEZWNvcmF0aW9uEhsKE2F2" + "YXRhckRlY29yYXRpb25JZHMYASADKAVCFloUcHgvcHJvdG8vcHJvdG9fY3Nt" + "c2diBnByb3RvMw=="), new FileDescriptor[2]
		{
			ProtoObject.AvatarDecorationReflection.Descriptor,
			CommonReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[11]
		{
			new GeneratedClrTypeInfo(typeof(SC_NotifyAllAvatarDecoration), SC_NotifyAllAvatarDecoration.Parser, new string[1] { "AvatarDecorationMap" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(SC_NotifyAddAvatarDecoration), SC_NotifyAddAvatarDecoration.Parser, new string[5] { "AvatarDecorationId", "IsNew", "ExpireTime", "LastAddTime", "ExperienceCardId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_WearAvatarDecoration), CS_WearAvatarDecoration.Parser, new string[4] { "AvatarDecorationId", "Index", "RoleId", "PartId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_WearAvatarDecoration), SC_WearAvatarDecoration.Parser, new string[5] { "ErrorCode", "AvatarDecorationId", "Index", "RoleId", "PartId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_UnWearAvatarDecoration), CS_UnWearAvatarDecoration.Parser, new string[2] { "RoleId", "PartId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_UnWearAvatarDecoration), SC_UnWearAvatarDecoration.Parser, new string[3] { "ErrorCode", "RoleId", "PartId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_ReplaceWearAvatarDecoration), CS_ReplaceWearAvatarDecoration.Parser, new string[4] { "NewRoleId", "NewPartId", "OldRoleId", "OldPartId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_ReplaceWearAvatarDecoration), SC_ReplaceWearAvatarDecoration.Parser, new string[5] { "ErrorCode", "NewRoleId", "NewPartId", "OldRoleId", "OldPartId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_CancelAvatarDecorationRed), CS_CancelAvatarDecorationRed.Parser, new string[1] { "AvatarDecorationIdMap" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(SC_CancelAvatarDecorationRed), SC_CancelAvatarDecorationRed.Parser, new string[2] { "ErrorCode", "AvatarDecorationIdMap" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(SC_NotifyExpireAvatarDecoration), SC_NotifyExpireAvatarDecoration.Parser, new string[1] { "AvatarDecorationIds" }, null, null, null)
		}));
	}
}
