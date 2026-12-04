using System;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public static class DbReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static DbReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CgtkYi9kYi5wcm90bxIIcHJvdG9fZGIiXwoGREJEYXRhEigKBGRhdGEYASAD" + "KAsyGi5wcm90b19kYi5EQkRhdGEuRGF0YUVudHJ5GisKCURhdGFFbnRyeRIL" + "CgNrZXkYASABKAkSDQoFdmFsdWUYAiABKAw6AjgBIkAKBkRCQXJncxIoCghh" + "cmdzVHlwZRgBIAEoDjIWLnByb3RvX2RiLkRCX0FSR1NfVFlQRRIMCgRhcmdz" + "GAIgASgMInwKDUxEX0RCT3BlcmF0b3ISDAoEZmNJZBgBIAEoBBILCgNzcWwY" + "AiABKAkSIQoCb3AYAyABKA4yFS5wcm90b19kYi5EQl9PUEVSQVRPUhIeCgRh" + "cmdzGAQgAygLMhAucHJvdG9fZGIuREJBcmdzEg0KBW1vZElkGAUgASgEIk0K" + "DURMX0RCT3BlcmF0b3ISDAoEZmNJZBgBIAEoBBIeCgRkYXRhGAIgAygLMhAu" + "cHJvdG9fZGIuREJEYXRhEg4KBmVyck1zZxgDIAEoCSp4CgtEQl9PUEVSQVRP" + "UhIOCgpEQl9PUF9OT05FEAASEAoMREJfT1BfU0VMRUNUEAESEAoMREJfT1Bf" + "SU5TRVJUEAISEAoMREJfT1BfVVBEQVRFEAMSEAoMREJfT1BfREVMRVRFEAQS" + "EQoNREJfT1BfUkVQTEFDRRAFKnUKDERCX0FSR1NfVFlQRRIOCgpEX0FfVF9O" + "T05FEAASDQoJRF9BX1RfSU5UEAESEAoMRF9BX1RfQklHSU5UEAISEQoNRF9B" + "X1RfVkFSQ0hBUhADEg4KCkRfQV9UX0JMT0IQBBIRCg1EX0FfVF9GTE9BVDY0" + "EAVCE1oRcHgvcHJvdG8vcHJvdG9fZGJiBnByb3RvMw=="), new FileDescriptor[0], new GeneratedClrTypeInfo(new Type[2]
		{
			typeof(DB_OPERATOR),
			typeof(DB_ARGS_TYPE)
		}, new GeneratedClrTypeInfo[4]
		{
			new GeneratedClrTypeInfo(typeof(DBData), DBData.Parser, new string[1] { "Data" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(DBArgs), DBArgs.Parser, new string[2] { "ArgsType", "Args" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(LD_DBOperator), LD_DBOperator.Parser, new string[5] { "FcId", "Sql", "Op", "Args", "ModId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(DL_DBOperator), DL_DBOperator.Parser, new string[3] { "FcId", "Data", "ErrMsg" }, null, null, null)
		}));
	}
}
