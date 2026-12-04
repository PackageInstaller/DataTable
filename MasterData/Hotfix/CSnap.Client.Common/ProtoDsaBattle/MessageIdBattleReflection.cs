using System;
using Google.Protobuf.Reflection;

namespace ProtoDsaBattle;

public static class MessageIdBattleReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static MessageIdBattleReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CiJkc2FfYmF0dGxlL21lc3NhZ2VfaWRfYmF0dGxlLnByb3RvEhBwcm90b19k" + "c2FfYmF0dGxlKuwBCgZNU0dfSUQSEgoOTVNHX0JhdHRsZU5vbmUQABIZChVN" + "U0dfQmF0dGxlU3RiSm9pblJvb20QZBIfChtNU0dfQmF0dGxlQnRzU2V0dGxl" + "bWVudERhdGEQZRIlCiFNU0dfQmF0dGxlQnRzVGhpbmtpbmdEYXRhQW5hbHlz" + "aXMQZhIqCiZNU0dfQmF0dGxlQnRzUGxheWVyVGVybWluYXRlU2V0dGxlbWVu" + "dBBnEiMKH01TR19CYXR0bGVCdHNSb29tRW50cnlGb3JiaWRkZW4QaBIaChZN" + "U0dfQmF0dGxlU3RiTGVhdmVSb29tEGlCG1oZcHgvcHJvdG8vcHJvdG9fZHNh" + "X2JhdHRsZWIGcHJvdG8z"), new FileDescriptor[0], new GeneratedClrTypeInfo(new Type[1] { typeof(MSG_ID) }, null));
	}
}
