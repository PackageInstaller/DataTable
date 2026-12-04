using System;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public static class CdkReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static CdkReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChFtZXNzYWdlL2Nkay5wcm90bxILcHJvdG9fY3Ntc2ciHAoLQ1NfVXNlQ2RL" + "ZXkSDQoFY2RLZXkYASABKAkiIAoLU0NfVXNlQ2RLZXkSEQoJZXJyb3JDb2Rl" + "GAEgASgFQhZaFHB4L3Byb3RvL3Byb3RvX2NzbXNnYgZwcm90bzM="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(CS_UseCdKey), CS_UseCdKey.Parser, new string[1] { "CdKey" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_UseCdKey), SC_UseCdKey.Parser, new string[1] { "ErrorCode" }, null, null, null)
		}));
	}
}
