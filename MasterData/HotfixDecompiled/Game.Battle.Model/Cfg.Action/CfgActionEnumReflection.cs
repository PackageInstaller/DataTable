namespace Cfg.Action
{
	public static class CfgActionEnumReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgActionEnumReflection()
		{
			string[] array = new string[34];
			array[ExprUtility.Multiply((-1691519837), (0))] = "Chpjb25mL2NmZ19hY3Rpb25fZW51bS5wcm90bxIKY2ZnLmFjdGlvbirzBAoL";
			array[1] = "RUFjdGlvblR5cGUSFAoQRUFjdGlvblR5cGVfTm9uZRAAEhQKEEVBY3Rpb25U";
			array[2] = "eXBlX0lkbGUQARITCg9FQWN0aW9uVHlwZV9SdW4QAhIcChhFQWN0aW9uVHlw";
			array[3] = "ZV9Ob3JtYWxBdHRhY2sQAxIUChBFQWN0aW9uVHlwZV9IdXJ0EAQSFQoRRUFj";
			array[ExprUtility.Add((2018297415), (-2018297411))] = "dGlvblR5cGVfU3RpZmYQBRIVChFFQWN0aW9uVHlwZV9GbG9hdBAGEhMKD0VB";
			array[5] = "Y3Rpb25UeXBlX0xpZRAHEhUKEUVBY3Rpb25UeXBlX0dldFVwEAgSFQoRRUFj";
			array[6] = "dGlvblR5cGVfRG9kZ2UQCRIVChFFQWN0aW9uVHlwZV9QYXJyeRAKEhYKEkVB";
			array[7] = "Y3Rpb25UeXBlX1NwcmludBALEh0KGUVBY3Rpb25UeXBlX1BlcmZvcm1BdHRh";
			array[8] = "Y2sQDBIbChdFQWN0aW9uVHlwZV9QZXJmb3JtSHVydBANEhQKEEVBY3Rpb25U";
			array[9] = "eXBlX0RlYWQQDhIcChhFQWN0aW9uVHlwZV9DaGFuZ2VBdGtOZXcQDxIcChhF";
			array[10] = "QWN0aW9uVHlwZV9DaGFuZ2VBdGtPbGQQEBIcChhFQWN0aW9uVHlwZV9DaGFu";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = "Z2VEZWZOZXcQERIcChhFQWN0aW9uVHlwZV9DaGFuZ2VEZWZPbGQQEhIcChhF";
			array[12] = "QWN0aW9uVHlwZV9CcmVha0RlZmVuc2UQExIbChdFQWN0aW9uVHlwZV9Gb3Jj";
			array[13] = "ZUNoYW5nZRAUEhkKFUVBY3Rpb25UeXBlX1N3b3JkUGxheRAVEhQKEEVBY3Rp";
			array[ExprUtility.Add((1343776737), (-1343776723))] = "b25UeXBlX0hvc3QQFhIZChVFQWN0aW9uVHlwZV9DcnVzaEh1cnQQFyqZAQoQ";
			array[0x7FE0CA88 ^ 2145438343] = "RUFjdGlvblN0YXRlVHlwZRImCiJFQWN0aW9uU3RhdGVUeXBlX0VNUFRZX1BM";
			array[16] = "QUNFSE9MREVSEAASGgoWRUFjdGlvblN0YXRlVHlwZV9FbXB0eRABEh0KGUVB";
			array[17] = "Y3Rpb25TdGF0ZVR5cGVfQ3V0c2NlbmUQAhIiCh5FQWN0aW9uU3RhdGVUeXBl";
			array[18] = "X0FuaW1hdGlvbkNsaXAQAyrkAQoMRUFjdGlvbkdyb3VwEiIKHkVBY3Rpb25H";
			array[19] = "cm91cF9FTVBUWV9QTEFDRUhPTERFUhAAEhsKF0VBY3Rpb25Hcm91cF9Mb2Nv";
			array[20] = "bW90aW9uEAESFgoSRUFjdGlvbkdyb3VwX1NraWxsEAISGAoURUFjdGlvbkdy";
			array[ExprUtility.Add((-225272162), (225272183))] = "b3VwX05wY1Nob3cQZRIYChNFQWN0aW9uR3JvdXBfQ2FtZXJhEMgBEhYKEUVB";
			array[22] = "Y3Rpb25Hcm91cF9Cb2R5EKwCEhYKEUVBY3Rpb25Hcm91cF9GYWNlEJADEhcK";
			array[23] = "EkVBY3Rpb25Hcm91cF9Nb3V0aBD0Ayq7AgoJRUZhY2VUeXBlEhgKFEVGYWNl";
			array[ExprUtility.Xor((-1461353317), (-1461353341))] = "VHlwZV9Ob3JtYWxJZGxlEAASGQoVRUZhY2VUeXBlX05vcm1hbFNwZWFrEAES";
			array[25] = "FwoTRUZhY2VUeXBlX0FuZ3J5SWRsZRACEhgKFEVGYWNlVHlwZV9BbmdyeVNw";
			array[ExprUtility.Add((2138361805), (-2138361779))] = "ZWFrEAMSGgoWRUZhY2VUeXBlX0FuZ3J5U3BlYWswMhAEEhUKEUVGYWNlVHlw";
			array[0x663CB294 ^ 1715253903] = "ZV9TYWRJZGxlEAUSFgoSRUZhY2VUeXBlX1NhZFNwZWFrEAYSGAoURUZhY2VU";
			array[28] = "eXBlX1NhZFNwZWFrMDIQBxIYChNFRmFjZVR5cGVfU21hbGxJZGxlEJQDEhkK";
			array[29] = "FEVGYWNlVHlwZV9TbWFsbFNwZWFrEJUDEhgKE0VGYWNlVHlwZV9DbG9zZUlk";
			array[ExprUtility.Xor((597055633), (597055631))] = "bGUQlgMSEgoNRUZhY2VUeXBlX0ZhdBCXAypuCg1DaGVja1RlYW1UeXBlEh0K";
			array[31] = "GUNoZWNrVGVhbVR5cGVfRml4ZWRMZWFkZXIQABIfChtDaGVja1RlYW1UeXBl";
			array[32] = "X0NvbXBsZXRlTWF0Y2gQARIdChlDaGVja1RlYW1UeXBlX0lnbm9yZU9yZGVy";
			array[33] = "EAJiBnByb3RvMw==";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[ExprUtility.Multiply((-1691519837), (0))];
			System.Type[] array4 = new System.Type[5];
			array4[0] = typeof(EActionType);
			array4[1] = typeof(EActionStateType);
			array4[2] = typeof(EActionGroup);
			array4[3] = typeof(EFaceType);
			array4[4] = typeof(CheckTeamType);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(array4, null, null)));
		}
	}
}
