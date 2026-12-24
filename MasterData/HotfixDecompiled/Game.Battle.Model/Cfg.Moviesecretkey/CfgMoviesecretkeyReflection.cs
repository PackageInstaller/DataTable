namespace Cfg.Moviesecretkey
{
	public static class CfgMoviesecretkeyReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgMoviesecretkeyReflection()
		{
			string[] array = new string[8];
			array[0] = "Ch1jb25mL2NmZ19tb3ZpZXNlY3JldGtleS5wcm90bxISY2ZnLm1vdmllc2Vj";
			array[1] = "cmV0a2V5IjYKDENQYXRoV2l0aEtleRISCgpNT1ZJRV9QQVRIGAEgASgJEhIK";
			array[2] = "ClNFQ1JFVF9LRVkYAiABKAkiOQoOQ1N0b3J5V2l0aFBhdGgSEAoIU1RPUllf";
			array[3] = "SUQYASABKAUSFQoJUEFUSF9MSVNUGAIgAygJQgIQACJICg1UYlBhdGhXaXRo";
			array[4] = "S2V5EjcKCWRhdGFfbGlzdBgBIAMoCzIgLmNmZy5tb3ZpZXNlY3JldGtleS5D";
			array[5] = "UGF0aFdpdGhLZXlCAhAAIkwKD1RiU3RvcnlXaXRoUGF0aBI5CglkYXRhX2xp";
			array[6] = "c3QYASADKAsyIi5jZmcubW92aWVzZWNyZXRrZXkuQ1N0b3J5V2l0aFBhdGhC";
			array[7] = "AhAAYgZwcm90bzM=";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			GeneratedClrTypeInfo[] array4 = new GeneratedClrTypeInfo[ExprUtility.Add((2018297415), (-2018297411))];
			int num = 0;
			System.Type typeFromHandle = typeof(CPathWithKey);
			MessageParser<CPathWithKey> parser = CPathWithKey.Parser;
			string[] array5 = new string[2];
			array5[0] = "MOVIEPATH";
			array5[1] = "SECRETKEY";
			array4[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array5, null, null, null, null);
			int num2 = ExprUtility.Xor((-2097817526), (-2097817525));
			System.Type typeFromHandle2 = typeof(CStoryWithPath);
			MessageParser<CStoryWithPath> parser2 = CStoryWithPath.Parser;
			string[] array6 = new string[2];
			array6[0] = "STORYID";
			array6[1] = "PATHLIST";
			array4[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array6, null, null, null, null);
			int num3 = 2;
			System.Type typeFromHandle3 = typeof(TbPathWithKey);
			MessageParser<TbPathWithKey> parser3 = TbPathWithKey.Parser;
			string[] array7 = new string[1];
			array7[0] = "DataList";
			array4[num3] = new GeneratedClrTypeInfo(typeFromHandle3, parser3, array7, null, null, null, null);
			int num4 = 3;
			System.Type typeFromHandle4 = typeof(TbStoryWithPath);
			MessageParser<TbStoryWithPath> parser4 = TbStoryWithPath.Parser;
			string[] array8 = new string[1];
			array8[0] = "DataList";
			array4[num4] = new GeneratedClrTypeInfo(typeFromHandle4, parser4, array8, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array4)));
		}
	}
}
