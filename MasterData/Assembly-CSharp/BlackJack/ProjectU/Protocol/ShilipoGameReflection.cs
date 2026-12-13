using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class ShilipoGameReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ShilipoGameReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChFTaGlsaXBvR2FtZS5wcm90bxIbQmxhY2tKYWNrLlByb2plY3RVLlByb3Rv\r\n            Y29sGhJDb21tb25EZWZpbmUucHJvdG8ixAEKFlNoaWxpcG9HYW1lQ29tcGxl\r\n            dGVSZXESXwoORW5lbXkyQ291bnRNYXAYASADKAsyRy5CbGFja0phY2suUHJv\r\n            amVjdFUuUHJvdG9jb2wuU2hpbGlwb0dhbWVDb21wbGV0ZVJlcS5FbmVteTJD\r\n            b3VudE1hcEVudHJ5EhIKCkluc3RhbmNlSWQYAiABKAMaNQoTRW5lbXkyQ291\r\n            bnRNYXBFbnRyeRILCgNrZXkYASABKAUSDQoFdmFsdWUYAiABKAU6AjgBIsAB\r\n            ChZTaGlsaXBvR2FtZUNvbXBsZXRlQWNrEg4KBlJlc3VsdBgBIAEoBRJfCg5F\r\n            bmVteTJDb3VudE1hcBgCIAMoCzJHLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90\r\n            b2NvbC5TaGlsaXBvR2FtZUNvbXBsZXRlQWNrLkVuZW15MkNvdW50TWFwRW50\r\n            cnkaNQoTRW5lbXkyQ291bnRNYXBFbnRyeRILCgNrZXkYASABKAUSDQoFdmFs\r\n            dWUYAiABKAU6AjgBYgZwcm90bzM="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(ShilipoGameCompleteReq), ShilipoGameCompleteReq.Parser, new string[2] { "Enemy2CountMap", "InstanceId" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(ShilipoGameCompleteAck), ShilipoGameCompleteAck.Parser, new string[2] { "Result", "Enemy2CountMap" }, null, null, new GeneratedClrTypeInfo[1])
		}));
	}
}
