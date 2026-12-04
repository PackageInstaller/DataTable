using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class TipsReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static TipsReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChJtZXNzYWdlL3RpcHMucHJvdG8SC3Byb3RvX2NzbXNnGhNvYmplY3QvY29t" + "bW9uLnByb3RvIkEKDFNDX05vdGlmeVRpcBIKCgJpZBgBIAEoBRIlCgZwYXJh" + "bXMYAiADKAsyFS5wcm90b19vYmplY3QuVGlwc1BhbUIWWhRweC9wcm90by9w" + "cm90b19jc21zZ2IGcHJvdG8z"), new FileDescriptor[1] { CommonReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(SC_NotifyTip), SC_NotifyTip.Parser, new string[2] { "Id", "Params" }, null, null, null)
		}));
	}
}
