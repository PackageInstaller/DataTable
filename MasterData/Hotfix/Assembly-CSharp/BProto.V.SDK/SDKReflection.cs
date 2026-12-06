using System;
using Google.Protobuf.Reflection;

namespace BProto.V.SDK;

public static class SDKReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static SDKReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChRwcm90by9iYXNlL1NESy5wcm90bxIFbXNnX3YiKAoYU0RLX0NTX01vZGlm" + "eUFudGlBZGRpTXNnEgwKBHR5cGUYASABKAUiKAoYU0RLX1NDX05vdGlmeUFu" + "dGlBZGRpTXNnEgwKBHR5cGUYASABKAVCD6oCDEJQcm90by5WLlNES2IGcHJv" + "dG8z"), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(SDK_CS_ModifyAntiAddiMsg), SDK_CS_ModifyAntiAddiMsg.Parser, new string[1] { "Type" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SDK_SC_NotifyAntiAddiMsg), SDK_SC_NotifyAntiAddiMsg.Parser, new string[1] { "Type" }, null, null, null)
		}));
	}
}
