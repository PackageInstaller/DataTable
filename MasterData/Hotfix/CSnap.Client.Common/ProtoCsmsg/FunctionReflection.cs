using System;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public static class FunctionReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static FunctionReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChZtZXNzYWdlL2Z1bmN0aW9uLnByb3RvEgtwcm90b19jc21zZyJcChJTQ19G" + "dW5jdGlvbnNOb3RpZnkSGwoTdXNlck9wZW5lZEZ1bmN0aW9ucxgBIAMoBRIZ" + "ChFnbUNsb3NlZEZ1bmN0aW9ucxgCIAMoBRIOCgZ0aXBwZWQYAyADKAUiLgoS" + "U0NfRnVuY3Rpb25Ob3RPcGVuEgkKAWYYASABKAUSDQoFbXNnSWQYAiABKA0i" + "NwoaU0NfTm90aWZ5R21DbG9zZWRGdW5jdGlvbnMSGQoRZ21DbG9zZWRGdW5j" + "dGlvbnMYASADKAUiIgoVQ1NfRnVuY3Rpb25PcGVuVGlwcGVkEgkKAWYYASAB" + "KAUiFwoVU0NfRnVuY3Rpb25PcGVuVGlwcGVkQhZaFHB4L3Byb3RvL3Byb3Rv" + "X2NzbXNnYgZwcm90bzM="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[5]
		{
			new GeneratedClrTypeInfo(typeof(SC_FunctionsNotify), SC_FunctionsNotify.Parser, new string[3] { "UserOpenedFunctions", "GmClosedFunctions", "Tipped" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_FunctionNotOpen), SC_FunctionNotOpen.Parser, new string[2] { "F", "MsgId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_NotifyGmClosedFunctions), SC_NotifyGmClosedFunctions.Parser, new string[1] { "GmClosedFunctions" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_FunctionOpenTipped), CS_FunctionOpenTipped.Parser, new string[1] { "F" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_FunctionOpenTipped), SC_FunctionOpenTipped.Parser, null, null, null, null)
		}));
	}
}
