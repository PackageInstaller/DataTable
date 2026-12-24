namespace Cfg.Video
{
	public static class CfgVideoReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgVideoReflection()
		{
			string[] array = new string[11];
			array[0] = "ChRjb25mL2NmZ192aWRlby5wcm90bxIJY2ZnLnZpZGVvIkQKE0NEdW5nZW9u";
			array[1] = "V2l0aFZpZGVvSWQSEgoKRFVOR0VPTl9JRBgBIAEoBRIZCg1WSURFT19JRF9M";
			array[2] = "SVNUGAIgAygFQgIQASJAChFDU3RvcnlXaXRoVmlkZW9JZBIQCghTVE9SWV9J";
			array[3] = "RBgBIAEoBRIZCg1WSURFT19JRF9MSVNUGAIgAygFQgIQASI3Cg9DVmlkZW9J";
			array[4] = "ZFdpdGhLZXkSEAoIVklERU9fSUQYASABKAUSEgoKU0VDUkVUX0tFWRgCIAEo";
			array[5] = "CSJNChRUYkR1bmdlb25XaXRoVmlkZW9JZBI1CglkYXRhX2xpc3QYASADKAsy";
			array[6] = "Hi5jZmcudmlkZW8uQ0R1bmdlb25XaXRoVmlkZW9JZEICEAAiSQoSVGJTdG9y";
			array[7] = "eVdpdGhWaWRlb0lkEjMKCWRhdGFfbGlzdBgBIAMoCzIcLmNmZy52aWRlby5D";
			array[8] = "U3RvcnlXaXRoVmlkZW9JZEICEAAiRQoQVGJWaWRlb0lkV2l0aEtleRIxCglk";
			array[9] = "YXRhX2xpc3QYASADKAsyGi5jZmcudmlkZW8uQ1ZpZGVvSWRXaXRoS2V5QgIQ";
			array[ExprUtility.Add((-201418147), (201418157))] = "AGIGcHJvdG8z";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[ExprUtility.Multiply((-1691519837), (0))];
			GeneratedClrTypeInfo[] array4 = new GeneratedClrTypeInfo[6];
			int num = 0;
			System.Type typeFromHandle = typeof(CDungeonWithVideoId);
			MessageParser<CDungeonWithVideoId> parser = CDungeonWithVideoId.Parser;
			string[] array5 = new string[2];
			array5[0] = "DUNGEONID";
			array5[1] = "VIDEOIDLIST";
			array4[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array5, null, null, null, null);
			int num2 = 1;
			System.Type typeFromHandle2 = typeof(CStoryWithVideoId);
			MessageParser<CStoryWithVideoId> parser2 = CStoryWithVideoId.Parser;
			string[] array6 = new string[2];
			array6[0] = "STORYID";
			array6[1] = "VIDEOIDLIST";
			array4[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array6, null, null, null, null);
			int num3 = 2;
			System.Type typeFromHandle3 = typeof(CVideoIdWithKey);
			MessageParser<CVideoIdWithKey> parser3 = CVideoIdWithKey.Parser;
			string[] array7 = new string[2];
			array7[0] = "VIDEOID";
			array7[1] = "SECRETKEY";
			array4[num3] = new GeneratedClrTypeInfo(typeFromHandle3, parser3, array7, null, null, null, null);
			int num4 = 3;
			System.Type typeFromHandle4 = typeof(TbDungeonWithVideoId);
			MessageParser<TbDungeonWithVideoId> parser4 = TbDungeonWithVideoId.Parser;
			string[] array8 = new string[1];
			array8[ExprUtility.Multiply((-1691519837), (0))] = "DataList";
			array4[num4] = new GeneratedClrTypeInfo(typeFromHandle4, parser4, array8, null, null, null, null);
			int num5 = 4;
			System.Type typeFromHandle5 = typeof(TbStoryWithVideoId);
			MessageParser<TbStoryWithVideoId> parser5 = TbStoryWithVideoId.Parser;
			string[] array9 = new string[1];
			array9[0] = "DataList";
			array4[num5] = new GeneratedClrTypeInfo(typeFromHandle5, parser5, array9, null, null, null, null);
			int num6 = 5;
			System.Type typeFromHandle6 = typeof(TbVideoIdWithKey);
			MessageParser<TbVideoIdWithKey> parser6 = TbVideoIdWithKey.Parser;
			string[] array10 = new string[1];
			array10[ExprUtility.Multiply((-1691519837), (0))] = "DataList";
			array4[num6] = new GeneratedClrTypeInfo(typeFromHandle6, parser6, array10, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array4)));
		}
	}
}
