using System;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public static class ActivityBpReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ActivityBpReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChRkYi9hY3Rpdml0eV9icC5wcm90bxIIcHJvdG9fZGIiPQoQVXNlckJwQWN0" + "aXZpdGllcxIpCgdicEluZm9zGAEgAygLMhgucHJvdG9fZGIuVXNlckFjdGl2" + "aXR5QnAi1gIKDlVzZXJBY3Rpdml0eUJwEg0KBWxldmVsGAEgASgFEgsKA2V4" + "cBgCIAEoBRIZChFhY2N1bXVsYXRlV2Vla0V4cBgDIAEoBRI8CgpnYWluUmVj" + "b2RlGAQgAygLMigucHJvdG9fZGIuVXNlckFjdGl2aXR5QnAuR2FpblJlY29k" + "ZUVudHJ5EhIKCmFjdGl2aXR5SWQYBSABKAUSPgoLbWFpbEZsYWdNYXAYBiAD" + "KAsyKS5wcm90b19kYi5Vc2VyQWN0aXZpdHlCcC5NYWlsRmxhZ01hcEVudHJ5" + "GkcKD0dhaW5SZWNvZGVFbnRyeRILCgNrZXkYASABKAUSIwoFdmFsdWUYAiAB" + "KAsyFC5wcm90b19kYi5BY3Rpdml0eUJwOgI4ARoyChBNYWlsRmxhZ01hcEVu" + "dHJ5EgsKA2tleRgBIAEoBRINCgV2YWx1ZRgCIAEoCDoCOAEiLwoKQWN0aXZp" + "dHlCcBIUCgxoYXNHYWluTGV2ZWwYASADKAUSCwoDb3duGAIgASgIQhNaEXB4" + "L3Byb3RvL3Byb3RvX2RiYgZwcm90bzM="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[3]
		{
			new GeneratedClrTypeInfo(typeof(UserBpActivities), UserBpActivities.Parser, new string[1] { "BpInfos" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserActivityBp), UserActivityBp.Parser, new string[6] { "Level", "Exp", "AccumulateWeekExp", "GainRecode", "ActivityId", "MailFlagMap" }, null, null, new GeneratedClrTypeInfo[2]),
			new GeneratedClrTypeInfo(typeof(ActivityBp), ActivityBp.Parser, new string[2] { "HasGainLevel", "Own" }, null, null, null)
		}));
	}
}
