using System;
using Google.Protobuf.Reflection;

namespace ProtoDsamsg;

public static class MessageIdReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static MessageIdReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChRkc2EvbWVzc2FnZV9pZC5wcm90bxIMcHJvdG9fZHNhbXNnKqMCCgZNU0df" + "SUQSDAoITVNHX05vbmUQABIQCgxNU0dfQnRzTG9naW4QARIQCgxNU0dfQnRz" + "SGVhcnQQAhIbChdNU0dfQnRzRm9yYmlkQ3JlYXRlUm9vbRADEhEKDU1TR19C" + "dHNRdWl0RHMQBBIWChJNU0dfQnRzRGVzdHJveVJvb20QBRIVChFNU0dfU3Ri" + "Q3JlYXRlUm9vbRAGEhUKEU1TR19CdHNDcmVhdGVSb29tEAcSEwoPTVNHX1N0" + "YkpvaW5Sb29tEAgSEwoPTVNHX0J0c0pvaW5Sb29tEAkSFAoQTVNHX0J0c0xl" + "YXZlUm9vbRAKEhUKEU1TR19TdGJLaWNrUGxheWVyEAsSGgoWTVNHX1N0YkNy" + "ZWF0ZVJvb21FeHRyYRAMQhdaFXB4L3Byb3RvL3Byb3RvX2RzYW1zZ2IGcHJv" + "dG8z"), new FileDescriptor[0], new GeneratedClrTypeInfo(new Type[1] { typeof(MSG_ID) }, null));
	}
}
