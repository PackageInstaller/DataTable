namespace Cfg.Storyarchive
{
	public static class CfgStoryarchiveEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgStoryarchiveEnumReflection()
		{
			string[] array = new string[0x7FE0CA88 ^ 2145438343];
			array[0] = "CiBjb25mL2NmZ19zdG9yeWFyY2hpdmVfZW51bS5wcm90bxIQY2ZnLnN0b3J5";
			array[1] = "YXJjaGl2ZSquAwoHVGFnVHlwZRIQCgxUYWdUeXBlX05vbmUQABIZChVUYWdU";
			array[2] = "eXBlX1BlcnNvbmFsU3RvcnkQARIiCh5UYWdUeXBlX1N0b3J5Q3VsdGl2YXRp";
			array[3] = "b25Db21tb24QAhIjCh9UYWdUeXBlX1N0b3J5Q3VsdGl2YXRpb25TcGVjaWFs";
			array[4] = "EAMSHwobVGFnVHlwZV9TdG9yeUN1bHRpdmF0aW9uRW5kEAQSHQoZVGFnVHlw";
			array[5] = "ZV9DdWx0aXZhdGlvbkNvbW1vbhAFEh4KGlRhZ1R5cGVfQ3VsdGl2YXRpb25T";
			array[6] = "cGVjaWFsEAYSGgoWVGFnVHlwZV9DdWx0aXZhdGlvbkVuZBAHEhgKFFRhZ1R5";
			array[7] = "cGVfSGVhbGluZ1N0b3J5EAgSGQoVVGFnVHlwZV9QcmVzc3VyZVN0b3J5EAkS";
			array[8] = "GQoVVGFnVHlwZV9QZXJzb25hbFN0YWdlEAoSFQoRVGFnVHlwZV9UZWFtU3Rh";
			array[9] = "Z2UQCxIXChNUYWdUeXBlX0Fzc2lzdFN0b3J5EAwSGAoUVGFnVHlwZV9JbnF1";
			array[10] = "aXJ5U3RvcnkQDRIXChNUYWdUeXBlX1N5c3RlbVN0b3J5EA4qpwEKDkRvcm1O";
			array[11] = "YXZpZ2F0aW9uEhcKE0Rvcm1OYXZpZ2F0aW9uX05vbmUQABIgChxEb3JtTmF2";
			array[12] = "aWdhdGlvbl9QZXJzb25hbFN0b3J5EAESIwofRG9ybU5hdmlnYXRpb25fU3Rv";
			array[13] = "cnlDdWx0aXZhdGlvbhACEhsKF0Rvcm1OYXZpZ2F0aW9uX01lbW9yaWVzEAMS";
			array[14] = "GAoURG9ybU5hdmlnYXRpb25fU3RhZ2UQBGIGcHJvdG8z";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			System.Type[] array4 = new System.Type[2];
			array4[0] = typeof(TagType);
			array4[1] = typeof(DormNavigation);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
