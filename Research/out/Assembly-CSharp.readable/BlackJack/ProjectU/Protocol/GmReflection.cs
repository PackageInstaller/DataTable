using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class GmReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static GmReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CghHbS5wcm90bxIbQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sGhJDb21t\r\n            b25EZWZpbmUucHJvdG8iTgoNTmV3TWFycXVlZU50ZhI9CgxNYXJxdWV1ZUlu\r\n            Zm8YASABKAsyJy5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvTWFy\r\n            cXVlZWIGcHJvdG8z"), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(NewMarqueeNtf), NewMarqueeNtf.Parser, new string[1] { "MarqueueInfo" }, null, null, null)
		}));
	}
}
