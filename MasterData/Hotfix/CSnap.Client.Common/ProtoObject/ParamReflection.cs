using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class ParamReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ParamReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChJvYmplY3QvcGFyYW0ucHJvdG8SDHByb3RvX29iamVjdCJsCglVc2VyUGFy" + "YW0SMQoFcGFyYW0YASADKAsyIi5wcm90b19vYmplY3QuVXNlclBhcmFtLlBh" + "cmFtRW50cnkaLAoKUGFyYW1FbnRyeRILCgNrZXkYASABKAUSDQoFdmFsdWUY" + "AiABKAM6AjgBIo0BCg9Vc2VyUGFyYW1PcmlnaW4SRQoMb3JpZ2luMlZhbHVl" + "GAEgAygLMi8ucHJvdG9fb2JqZWN0LlVzZXJQYXJhbU9yaWdpbi5PcmlnaW4y" + "VmFsdWVFbnRyeRozChFPcmlnaW4yVmFsdWVFbnRyeRILCgNrZXkYASABKAUS" + "DQoFdmFsdWUYAiABKAM6AjgBKkoKClVTRVJfUEFSQU0SDAoIVV9QX05vbmUQ" + "ABIbChdVX1BfU1RPUkVfUkVGUkVTSF9DT1VOVBABEhEKC1VfUF9ERUZBVUxU" + "EOH7cypICgxQQVJBTV9PUklHSU4SCwoHUE9fTk9ORRAAEhMKD1BPX1VzZXJf" + "REVGQVVMVBABEhYKElBPX1dFRUtfTU9OVEhfQ0FSRBACQhdaFXB4L3Byb3Rv" + "L3Byb3RvX29iamVjdGIGcHJvdG8z"), new FileDescriptor[0], new GeneratedClrTypeInfo(new Type[2]
		{
			typeof(USER_PARAM),
			typeof(PARAM_ORIGIN)
		}, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(UserParam), UserParam.Parser, new string[1] { "Param" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(UserParamOrigin), UserParamOrigin.Parser, new string[1] { "Origin2Value" }, null, null, new GeneratedClrTypeInfo[1])
		}));
	}
}
