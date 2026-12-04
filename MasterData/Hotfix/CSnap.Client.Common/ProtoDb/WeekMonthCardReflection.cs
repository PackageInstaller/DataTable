using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoDb;

public static class WeekMonthCardReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static WeekMonthCardReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChhkYi93ZWVrX21vbnRoX2NhcmQucHJvdG8SCHByb3RvX2RiGiFvYmplY3Qv" + "d2Vla19tb250aF9jYXJkX2luZm8ucHJvdG8iWAoVVXNlcldlZWtNb250aENh" + "cmRJbmZvEi4KBWNhcmRzGAEgAygLMh8ucHJvdG9fb2JqZWN0LldlZWtNb250" + "aENhcmRJbmZvEg8KB2lzUG9wdXAYAiABKAhCE1oRcHgvcHJvdG8vcHJvdG9f" + "ZGJiBnByb3RvMw=="), new FileDescriptor[1] { WeekMonthCardInfoReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(UserWeekMonthCardInfo), UserWeekMonthCardInfo.Parser, new string[2] { "Cards", "IsPopup" }, null, null, null)
		}));
	}
}
