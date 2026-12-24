namespace Cfg.Assist
{
	public static class CfgAssistEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgAssistEnumReflection()
		{
			string[] array = new string[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = "Chpjb25mL2NmZ19hc3Npc3RfZW51bS5wcm90bxIKY2ZnLmFzc2lzdCqcAQoO";
			array[1] = "Q2FyZFJhcml0eUVudW0SFwoTQ2FyZFJhcml0eUVudW1fTm9uZRAAEhoKFkNh";
			array[2] = "cmRSYXJpdHlFbnVtX1JBUklUWU4QARIaChZDYXJkUmFyaXR5RW51bV9SQVJJ";
			array[3] = "VFlSEAISGwoXQ2FyZFJhcml0eUVudW1fUkFSSVRZU1IQAxIcChhDYXJkUmFy";
			array[4] = "aXR5RW51bV9SQVJJVFlTU1IQBGIGcHJvdG8z";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			System.Type[] array4 = new System.Type[1];
			array4[ExprUtility.Multiply((-1691519837), (0))] = typeof(CardRarityEnum);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
