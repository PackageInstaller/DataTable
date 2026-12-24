namespace Cfg.Script
{
	public static class CfgScriptEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgScriptEnumReflection()
		{
			string[] array = new string[33];
			array[0] = "Chpjb25mL2NmZ19zY3JpcHRfZW51bS5wcm90bxIKY2ZnLnNjcmlwdCqSAgoQ";
			array[1] = "RUNoZXNzQ2hlY2tSYW5nZRIZChVFQ2hlc3NDaGVja1JhbmdlX1NlbGYQABIY";
			array[2] = "ChRFQ2hlc3NDaGVja1JhbmdlX1JvdxABEhsKF0VDaGVzc0NoZWNrUmFuZ2Vf";
			array[3] = "Q29sdW1uEAISGQoVRUNoZXNzQ2hlY2tSYW5nZV9MaW5rEAMSHQoZRUNoZXNz";
			array[4] = "Q2hlY2tSYW5nZV9BbGxCb2FyZBAEEhgKFEVDaGVzc0NoZWNrUmFuZ2VfQWxs";
			array[5] = "EAUSGgoWRUNoZXNzQ2hlY2tSYW5nZV9TbGFzaBAGEhsKF0VDaGVzc0NoZWNr";
			array[6] = "UmFuZ2VfQXJvdW5kEAcSHwobRUNoZXNzQ2hlY2tSYW5nZV9PbkJ1ZmZDZWxs";
			array[7] = "EAgqfwoKRUJvYXJkQXJlYRIXChNFQm9hcmRBcmVhX0FsbEJvYXJkEAASFQoR";
			array[8] = "RUJvYXJkQXJlYV9DZW50ZXIQARITCg9FQm9hcmRBcmVhX0VkZ2UQAhIVChFF";
			array[9] = "Qm9hcmRBcmVhX0Nvcm5lchADEhUKEUVCb2FyZEFyZWFfTm9FZGdlEAQqpAEK";
			array[ExprUtility.Add((-201418147), (201418157))] = "D0VDaGVzc0NoZWNrVHlwZRIdChlFQ2hlc3NDaGVja1R5cGVfVG90YWxTdGFy";
			array[11] = "EAASGwoXRUNoZXNzQ2hlY2tUeXBlX01heFN0YXIQARIeChpFQ2hlc3NDaGVj";
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = "a1R5cGVfVG90YWxMZXZlbBACEhwKGEVDaGVzc0NoZWNrVHlwZV9NYXhMZXZl";
			array[13] = "bBADEhcKE0VDaGVzc0NoZWNrVHlwZV9DbnQQBCpeCg9FQ2hlY2tMb2dpY1R5";
			array[14] = "cGUSFwoTRUNoZWNrTG9naWNUeXBlX0FueRAAEhcKE0VDaGVja0xvZ2ljVHlw";
			array[0x7FE0CA88 ^ 2145438343] = "ZV9BbGwQARIZChVFQ2hlY2tMb2dpY1R5cGVfVG90YWwQAiqGAQoKRU93bmVy";
			array[16] = "VHlwZRIYChRFT3duZXJUeXBlX0NoYXJhY3RlchAAEhMKD0VPd25lclR5cGVf";
			array[17] = "VGVhbRABEhgKFEVPd25lclR5cGVfQWxsTWVtYmVyEAISGgoWRU93bmVyVHlw";
			array[18] = "ZV9PdGhlck1lbWJlchADEhMKD0VPd25lclR5cGVfTWFpbhAEKugBCg9FTnVt";
			array[19] = "ZXJpY0NtcFR5cGUSGQoVRU51bWVyaWNDbXBUeXBlX0VxdWFsEAASGwoXRU51";
			array[20] = "bWVyaWNDbXBUeXBlX0dyZWF0ZXIQARIYChRFTnVtZXJpY0NtcFR5cGVfTGVz";
			array[21] = "cxACEiAKHEVOdW1lcmljQ21wVHlwZV9QZXJDZW50RXF1YWwQAxIiCh5FTnVt";
			array[22] = "ZXJpY0NtcFR5cGVfUGVyQ2VudEdyZWF0ZXIQBBIfChtFTnVtZXJpY0NtcFR5";
			array[23] = "cGVfUGVyQ2VudExlc3MQBRIcChhFTnVtZXJpY0NtcFR5cGVfTXVsdGlwbGUQ";
			array[24] = "BipNCg9FUm91bmRDaGVja1R5cGUSHQoZRVJvdW5kQ2hlY2tUeXBlX0Zyb21T";
			array[25] = "dGFydBAAEhsKF0VSb3VuZENoZWNrVHlwZV9Gcm9tRW5kEAEqSQoQRUNoZWNr";
			array[ExprUtility.Add((2138361805), (-2138361779))] = "VW5pdFRhcmdldBIZChVFQ2hlY2tVbml0VGFyZ2V0X1NlbGYQABIaChZFQ2hl";
			array[0x663CB294 ^ 1715253903] = "Y2tVbml0VGFyZ2V0X0VuZW15EAEqNAoSRUNvbmRpdGlvblRhc2tUeXBlEh4K";
			array[28] = "GkVDb25kaXRpb25UYXNrVHlwZV9EZWZhdWx0EAAqpgEKD0VBY3Rpb25UYXNr";
			array[29] = "VHlwZRIpCiVFQWN0aW9uVGFza1R5cGVfQVRfTnVtZXJpY0Zvcm11bGFDYWxj";
			array[0x23965891 ^ 597055631] = "EAASHgoaRUFjdGlvblRhc2tUeXBlX0FUX0FkZEJ1ZmYQARIhCh1FQWN0aW9u";
			array[ExprUtility.Add((-883016648), (883016679))] = "VGFza1R5cGVfQVRfUmVtb3ZlQnVmZhACEiUKIUVBY3Rpb25UYXNrVHlwZV9B";
			array[32] = "VF9CYXR0bGVQb2ludFZmeBADYgZwcm90bzM=";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[0];
			System.Type[] array4 = new System.Type[10];
			array4[ExprUtility.Multiply((-1691519837), (0))] = typeof(EChessCheckRange);
			array4[1] = typeof(EBoardArea);
			array4[2] = typeof(EChessCheckType);
			array4[3] = typeof(ECheckLogicType);
			array4[4] = typeof(EOwnerType);
			array4[5] = typeof(ENumericCmpType);
			array4[6] = typeof(ERoundCheckType);
			array4[7] = typeof(ECheckUnitTarget);
			array4[8] = typeof(EConditionTaskType);
			array4[9] = typeof(EActionTaskType);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
