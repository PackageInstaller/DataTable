using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class AchievementReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static AchievementReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChhvYmplY3QvYWNoaWV2ZW1lbnQucHJvdG8SDHByb3RvX29iamVjdBoUb2Jq" + "ZWN0L21pc3Npb24ucHJvdG8iXAoLQWNoaWV2ZW1lbnQSCgoCaWQYASABKAUS" + "DgoGc3RhdHVzGAIgASgFEjEKCmNvbmRpdGlvbnMYAyADKAsyHS5wcm90b19v" + "YmplY3QuQ29uZGl0aW9uQ2xpZW50KjsKEkFDSElFVkVNRU5UX1NUQVRVUxII" + "CgRJTklUEAASDQoJQ09NUExFVEVEEAESDAoIUkVXQVJERUQQAkIXWhVweC9w" + "cm90by9wcm90b19vYmplY3RiBnByb3RvMw=="), new FileDescriptor[1] { MissionReflection.Descriptor }, new GeneratedClrTypeInfo(new Type[1] { typeof(ACHIEVEMENT_STATUS) }, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(Achievement), Achievement.Parser, new string[3] { "Id", "Status", "Conditions" }, null, null, null)
		}));
	}
}
