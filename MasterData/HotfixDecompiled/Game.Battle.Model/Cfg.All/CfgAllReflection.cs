namespace Cfg.All
{
	public static class CfgAllReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgAllReflection()
		{
			byte[] array = Convert.FromBase64String("ChJjb25mL2NmZ19hbGwucHJvdG8SB2NmZy5hbGwiHwoHVmVjdG9yMhIJCgF4" + "GAEgASgCEgkKAXkYAiABKAIiKgoHVmVjdG9yMxIJCgF4GAEgASgCEgkKAXkY" + "AiABKAISCQoBehgDIAEoAiI1CgdWZWN0b3I0EgkKAXgYASABKAISCQoBeRgC" + "IAEoAhIJCgF6GAMgASgCEgkKAXcYBCABKAJiBnByb3RvMw==");
			FileDescriptor[] array2 = new FileDescriptor[0];
			GeneratedClrTypeInfo[] array3 = new GeneratedClrTypeInfo[3];
			int num = ExprUtility.Multiply((-1691519837), (0));
			System.Type typeFromHandle = typeof(Vector2);
			MessageParser<Vector2> parser = Cfg.All.Vector2.Parser;
			string[] array4 = new string[2];
			array4[0] = "X";
			array4[1] = "Y";
			array3[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array4, null, null, null, null);
			int num2 = 1;
			System.Type typeFromHandle2 = typeof(Vector3);
			MessageParser<Vector3> parser2 = Cfg.All.Vector3.Parser;
			string[] array5 = new string[3];
			array5[0] = "X";
			array5[1] = "Y";
			array5[2] = "Z";
			array3[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array5, null, null, null, null);
			int num3 = 2;
			System.Type typeFromHandle3 = typeof(Vector4);
			MessageParser<Vector4> parser3 = Cfg.All.Vector4.Parser;
			string[] array6 = new string[4];
			array6[0] = "X";
			array6[1] = "Y";
			array6[2] = "Z";
			array6[3] = "W";
			array3[num3] = new GeneratedClrTypeInfo(typeFromHandle3, parser3, array6, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array), (array2), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array3)));
		}
	}
}
