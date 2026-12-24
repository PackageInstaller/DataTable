namespace Cfg.Player
{
	public static class CfgPlayerReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgPlayerReflection()
		{
			byte[] array = Convert.FromBase64String("ChVjb25mL2NmZ19wbGF5ZXIucHJvdG8SCmNmZy5wbGF5ZXIaF2NvbmYvY2Zn" + "X3RhZ19lbnVtLnByb3RvIlsKB0NQbGF5ZXISCgoCaWQYASABKAUSIQoEdGFn" + "cxgCIAMoDjIPLmNmZy50YWcuRVRhZ0lkQgIQABITCgtlZGl0b3JfbmFtZRgD" + "IAEoCRIMCgRuYW1lGAYgASgJYgZwcm90bzM=");
			FileDescriptor[] array2 = new FileDescriptor[1];
			array2[ExprUtility.Multiply((-1691519837), (0))] = CfgTagEnumReflection.Descriptor;
			GeneratedClrTypeInfo[] array3 = new GeneratedClrTypeInfo[1];
			int num = 0;
			System.Type typeFromHandle = typeof(CPlayer);
			MessageParser<CPlayer> parser = Cfg.Player.CPlayer.Parser;
			string[] array4 = new string[ExprUtility.Add((2018297415), (-2018297411))];
			array4[ExprUtility.Multiply((-1691519837), (0))] = "Id";
			array4[1] = "Tags";
			array4[2] = "EditorName";
			array4[3] = "Name";
			array3[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array4, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array), (array2), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array3)));
		}
	}
}
