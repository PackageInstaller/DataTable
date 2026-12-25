using System;
using Google.Protobuf.Reflection;

namespace BlackJack.LibClient;

public static class CCMSGReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static CCMSGReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CgtDQ01TRy5wcm90bxITQmxhY2tKYWNrLkxpYkNsaWVudCIpChRDQ01TR0Nv" + "bm5lY3Rpb25SZWFkeRIRCglNZXNzYWdlSWQYASABKAUiKwoWQ0NNU0dDb25u" + "ZWN0aW9uRmFpbHVyZRIRCglNZXNzYWdlSWQYASABKAUiKQoUQ0NNU0dDb25u" + "ZWN0aW9uQnJlYWsSEQoJTWVzc2FnZUlkGAEgASgFIkYKGkNDTVNHQ29ubmVj" + "dGlvblNlbmRGYWlsdXJlEhEKCU1lc3NhZ2VJZBgBIAEoBRIVCg1FeGNlcHRp" + "b25JbmZvGAIgASgJIkYKGkNDTVNHQ29ubmVjdGlvblJlY3ZGYWlsdXJlEhEK" + "CU1lc3NhZ2VJZBgBIAEoBRIVCg1FeGNlcHRpb25JbmZvGAIgASgJYgZwcm90" + "bzM="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[5]
		{
			new GeneratedClrTypeInfo(typeof(CCMSGConnectionReady), CCMSGConnectionReady.Parser, new string[1] { "MessageId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CCMSGConnectionFailure), CCMSGConnectionFailure.Parser, new string[1] { "MessageId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CCMSGConnectionBreak), CCMSGConnectionBreak.Parser, new string[1] { "MessageId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CCMSGConnectionSendFailure), CCMSGConnectionSendFailure.Parser, new string[2] { "MessageId", "ExceptionInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CCMSGConnectionRecvFailure), CCMSGConnectionRecvFailure.Parser, new string[2] { "MessageId", "ExceptionInfo" }, null, null, null)
		}));
	}
}
