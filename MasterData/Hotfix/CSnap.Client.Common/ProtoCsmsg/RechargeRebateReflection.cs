using System;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public static class RechargeRebateReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static RechargeRebateReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Ch1tZXNzYWdlL3JlY2hhcmdlX3JlYmF0ZS5wcm90bxILcHJvdG9fY3Ntc2ci" + "EwoRQ1NfUmVjaGFyZ2VSZWJhdGUiPwoRU0NfUmVjaGFyZ2VSZWJhdGUSFwoP" + "cGFpZFJlY2hhcmdlSWRzGAEgAygFEhEKCXJlc2V0VGltZRgCIAEoA0IWWhRw" + "eC9wcm90by9wcm90b19jc21zZ2IGcHJvdG8z"), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(CS_RechargeRebate), CS_RechargeRebate.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_RechargeRebate), SC_RechargeRebate.Parser, new string[2] { "PaidRechargeIds", "ResetTime" }, null, null, null)
		}));
	}
}
