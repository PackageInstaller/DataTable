namespace Cfg.Story
{
	public static class CfgStoryEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgStoryEnumReflection()
		{
			string[] array = new string[ExprUtility.Add((2138361805), (-2138361779))];
			array[0] = "Chljb25mL2NmZ19zdG9yeV9lbnVtLnByb3RvEgljZmcuc3Rvcnkq6gUKCWNv";
			array[1] = "bmRpdGlvbhISCg5jb25kaXRpb25fTm9uZRAAEhQKEGNvbmRpdGlvbl9TQ1Rl";
			array[2] = "c3QQARIVChFjb25kaXRpb25fU0NUZXN0MhACEhkKFWNvbmRpdGlvbl9TY2hl";
			array[3] = "ZHVsZU51bRADEhMKD2NvbmRpdGlvbl9TTF9HVhAEEhcKE2NvbmRpdGlvbl9T";
			array[4] = "TF9CQVRUTEUQBRIXChNjb25kaXRpb25fU0xfU0NSSVBUEAYSIwofY29uZGl0";
			array[5] = "aW9uX1NMX1BSRVNTVVJFX0NIQVJBQ1RFUhAHEiIKHmNvbmRpdGlvbl9TTF9Q";
			array[6] = "UkVTU1VSRV9QT1NJVElPThAIEiMKH2NvbmRpdGlvbl9TTF9SRUxBVElPTl9D";
			array[7] = "SEFSQUNURVIQCRIiCh5jb25kaXRpb25fU0xfUkVMQVRJT05fUE9TSVRJT04Q";
			array[8] = "ChIfChtjb25kaXRpb25fU0xfUkVMQVhfUE9TSVRJT04QCxIgChxjb25kaXRp";
			array[9] = "b25fU0xfUkVMQVhfQ0hBUkFDVEVSEAwSIAocY29uZGl0aW9uX1NMX1NUQVRF";
			array[10] = "X0NIQVJBQ1RFUhANEh8KG2NvbmRpdGlvbl9TTF9TVEFURV9QT1NJVElPThAO";
			array[11] = "EhsKF2NvbmRpdGlvbl9TTF9URUFNX0NPVU5UEA8SIwofY29uZGl0aW9uX1NM";
			array[12] = "X1NDSEVEVUxFX0NIQVJBQ1RFUhAQEh4KGmNvbmRpdGlvbl9TTF9CQVRUTEVf";
			array[13] = "QVBQRUFSEBESGAoUY29uZGl0aW9uX1NMX0lOX1RFQU0QEhIcChhjb25kaXRp";
			array[ExprUtility.Add((1343776737), (-1343776723))] = "b25fU0xfSU5fUE9TSVRJT04QExIhCh1jb25kaXRpb25fU0xfQ1VSUkVOVF9J";
			array[0x7FE0CA88 ^ 2145438343] = "Tl9SQU5HRRAUEiIKHmNvbmRpdGlvbl9TTF9DVVJSRU5UX0NIQVJBQ1RPUhAV";
			array[16] = "EiAKHGNvbmRpdGlvbl9TTF9TVE9SWV9DSEFSQUNUT1IQFhIfChtjb25kaXRp";
			array[17] = "b25fU0xfQ1VSUkVOVF9PTl9EQVkQFypQCgtjb21wYXJlVHlwZRIVChFjb21w";
			array[18] = "YXJlVHlwZV9FcXVhbBAAEhQKEGNvbXBhcmVUeXBlX01vcmUQARIUChBjb21w";
			array[ExprUtility.Add((-603827156), (603827175))] = "YXJlVHlwZV9MZXNzEAIqUQoEdHlwZRINCgl0eXBlX05vbmUQABINCgl0eXBl";
			array[ExprUtility.Multiply((-875938825), (1760768908))] = "X1BMT1QQARIQCgx0eXBlX01FU1NBR0UQAhIZChV0eXBlX0VWRVJMQVNUX01F";
			array[ExprUtility.Add((-225272162), (225272183))] = "U1NBR0UQAyp8ChxhZnRlclN0b3J5Q29tbWFuZFRyaWdnZXJUeXBlEiwKKGFm";
			array[22] = "dGVyU3RvcnlDb21tYW5kVHJpZ2dlclR5cGVfQWxsU3RvcnlFbmQQABIuCiph";
			array[23] = "ZnRlclN0b3J5Q29tbWFuZFRyaWdnZXJUeXBlX0V2ZXJ5U3RvcnlFbmQQASox";
			array[24] = "Cghza2lwVHlwZRIRCg1za2lwVHlwZV9Ob25lEAASEgoOc2tpcFR5cGVfQ2xp";
			array[25] = "Y2sQAWIGcHJvdG8z";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			System.Type[] array4 = new System.Type[5];
			array4[ExprUtility.Multiply((-1691519837), (0))] = typeof(condition);
			array4[ExprUtility.Xor((-2097817526), (-2097817525))] = typeof(compareType);
			array4[2] = typeof(type);
			array4[3] = typeof(afterStoryCommandTriggerType);
			array4[4] = typeof(skipType);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
