using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class StarShiftReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static StarShiftReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Cg9TdGFyU2hpZnQucHJvdG8SG0JsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2Nv\r\n            bBoSQ29tbW9uRGVmaW5lLnByb3RvYgZwcm90bzM="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, null));
	}
}
