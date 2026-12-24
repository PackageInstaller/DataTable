namespace Cfg.Systemstory
{
	public static class CfgSystemstoryReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgSystemstoryReflection()
		{
			string[] array = new string[17];
			array[ExprUtility.Multiply((-1691519837), (0))] = "Chpjb25mL2NmZ19zeXN0ZW1zdG9yeS5wcm90bxIPY2ZnLnN5c3RlbXN0b3J5";
			array[1] = "Gh9jb25mL2NmZ19zeXN0ZW1zdG9yeV9lbnVtLnByb3RvGh5jb25mL2NmZ19j";
			array[2] = "b21tb25jb25kaXRpb24ucHJvdG8ixgIKEkNTeXN0ZW1TdG9yeUNvbW1vbhIK";
			array[3] = "CgJJRBgBIAEoBRIwCgpNb2R1bGVUeXBlGAIgASgOMhwuY2ZnLnN5c3RlbXN0";
			array[4] = "b3J5LkVNb2R1bGVUeXBlEjIKC1N0b3J5SURUeXBlGAMgASgOMh0uY2ZnLnN5";
			array[5] = "c3RlbXN0b3J5LkVTdG9yeUlEVHlwZRIPCgdMb2dpY0lEGAQgASgFEg8KB1N0";
			array[6] = "b3J5SUQYBSABKAUSEAoIUHJpb3JpdHkYBiABKAUSQQoRU3RvcnlQbGF5YmFj";
			array[7] = "a1RpbWUYByABKAsyJi5jZmcuc3lzdGVtc3RvcnkuU3RvcnlQbGF5YmFja1Rp";
			array[8] = "bWVCYXNlEkcKEFVubG9ja0NvbmRpdGlvbnMYCCABKAsyLS5jZmcuY29tbW9u";
			array[9] = "Y29uZGl0aW9uLlN5c3RlbVN0b3J5Q29uZGl0aW9uQmFzZSKWAQoVU3RvcnlQ";
			array[10] = "bGF5YmFja1RpbWVCYXNlEj8KEUJlZm9yZUVudGVyTWFpblVJGAIgASgLMiIu";
			array[11] = "Y2ZnLnN5c3RlbXN0b3J5LkJlZm9yZUVudGVyTWFpblVJSAASMwoLQWZ0ZXJV";
			array[12] = "bmxvY2sYASABKAsyHC5jZmcuc3lzdGVtc3RvcnkuQWZ0ZXJVbmxvY2tIAEIH";
			array[13] = "CgV2YWx1ZSINCgtBZnRlclVubG9jayIzChFCZWZvcmVFbnRlck1haW5VSRIN";
			array[14] = "CgVMb2dpbhgBIAEoBRIPCgdMb2FkaW5nGAIgASgFIlEKE1RiU3lzdGVtU3Rv";
			array[ExprUtility.Xor((2145438344), (2145438343))] = "cnlDb21tb24SOgoJZGF0YV9saXN0GAEgAygLMiMuY2ZnLnN5c3RlbXN0b3J5";
			array[16] = "LkNTeXN0ZW1TdG9yeUNvbW1vbkICEABiBnByb3RvMw==";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[2];
			array3[0] = CfgSystemstoryEnumReflection.Descriptor;
			array3[1] = CfgCommonconditionReflection.Descriptor;
			GeneratedClrTypeInfo[] array4 = new GeneratedClrTypeInfo[5];
			int num = 0;
			System.Type typeFromHandle = typeof(CSystemStoryCommon);
			MessageParser<CSystemStoryCommon> parser = CSystemStoryCommon.Parser;
			string[] array5 = new string[8];
			array5[0] = "ID";
			array5[1] = "ModuleType";
			array5[2] = "StoryIDType";
			array5[3] = "LogicID";
			array5[4] = "StoryID";
			array5[5] = "Priority";
			array5[6] = "StoryPlaybackTime";
			array5[7] = "UnlockConditions";
			array4[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array5, null, null, null, null);
			int num2 = 1;
			System.Type typeFromHandle2 = typeof(StoryPlaybackTimeBase);
			MessageParser<StoryPlaybackTimeBase> parser2 = StoryPlaybackTimeBase.Parser;
			string[] array6 = new string[2];
			array6[ExprUtility.Multiply((-1691519837), (0))] = "BeforeEnterMainUI";
			array6[ExprUtility.Xor((-2097817526), (-2097817525))] = "AfterUnlock";
			string[] array7 = new string[1];
			array7[ExprUtility.Multiply((-1691519837), (0))] = "Value";
			array4[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array6, array7, null, null, null);
			array4[2] = new GeneratedClrTypeInfo(typeof(AfterUnlock), AfterUnlock.Parser, null, null, null, null, null);
			int num3 = 3;
			System.Type typeFromHandle3 = typeof(BeforeEnterMainUI);
			MessageParser<BeforeEnterMainUI> parser3 = BeforeEnterMainUI.Parser;
			string[] array8 = new string[2];
			array8[0] = "Login";
			array8[ExprUtility.Xor((-2097817526), (-2097817525))] = "Loading";
			array4[num3] = new GeneratedClrTypeInfo(typeFromHandle3, parser3, array8, null, null, null, null);
			int num4 = ExprUtility.Add((2018297415), (-2018297411));
			System.Type typeFromHandle4 = typeof(TbSystemStoryCommon);
			MessageParser<TbSystemStoryCommon> parser4 = TbSystemStoryCommon.Parser;
			string[] array9 = new string[ExprUtility.Xor((-2097817526), (-2097817525))];
			array9[ExprUtility.Multiply((-1691519837), (0))] = "DataList";
			array4[num4] = new GeneratedClrTypeInfo(typeFromHandle4, parser4, array9, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array4)));
		}
	}
}
