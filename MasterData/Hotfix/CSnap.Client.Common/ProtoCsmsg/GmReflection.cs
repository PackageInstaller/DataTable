using System;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public static class GmReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static GmReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChBtZXNzYWdlL2dtLnByb3RvEgtwcm90b19jc21zZyIdCgxDU19HTUNvbW1h" + "bmQSDQoFcGFyYW0YASABKAkiLgoMU0NfR01Db21tYW5kEhEKCWVycm9yQ29k" + "ZRgBIAEoBRILCgNtc2cYAiABKAkiKAoVU0NfR01Ob3RpZnlTZXJ2ZXJUaW1l" + "Eg8KB25vd1RpbWUYASABKANCFloUcHgvcHJvdG8vcHJvdG9fY3Ntc2diBnBy" + "b3RvMw=="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[3]
		{
			new GeneratedClrTypeInfo(typeof(CS_GMCommand), CS_GMCommand.Parser, new string[1] { "Param" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_GMCommand), SC_GMCommand.Parser, new string[2] { "ErrorCode", "Msg" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_GMNotifyServerTime), SC_GMNotifyServerTime.Parser, new string[1] { "NowTime" }, null, null, null)
		}));
	}
}
