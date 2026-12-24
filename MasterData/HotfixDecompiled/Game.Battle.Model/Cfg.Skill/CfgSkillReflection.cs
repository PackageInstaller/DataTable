namespace Cfg.Skill
{
	public static class CfgSkillReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgSkillReflection()
		{
			string[] array = new string[8];
			array[ExprUtility.Multiply((-1691519837), (0))] = "ChRjb25mL2NmZ19za2lsbC5wcm90bxIJY2ZnLnNraWxsGhljb25mL2NmZ19z";
			array[1] = "a2lsbF9lbnVtLnByb3RvGhtjb25mL2NmZ19wZXJmb3JtX2VudW0ucHJvdG8i";
			array[2] = "rgEKDUNEYW1hZ2VEZWZpbmUSCgoCSWQYASABKAUSDQoFU3R5bGUYAiABKAUS";
			array[3] = "EQoJQ2hhcmFjdGVyGAMgASgFEg4KBlBQQ29zdBgFIAEoEBIOCgZEYW1hZ2UY";
			array[4] = "BiABKBASDwoHTWFuYUFkZBgHIAEoEBIOCgZEbWdDbnQYCCABKAUSLgoLUGVy";
			array[5] = "Zm9ybVR5cGUYCSABKA4yGS5jZmcucGVyZm9ybS5FUGVyZm9ybVR5cGUiQQoO";
			array[6] = "VGJEYW1hZ2VEZWZpbmUSLwoJZGF0YV9saXN0GAEgAygLMhguY2ZnLnNraWxs";
			array[7] = "LkNEYW1hZ2VEZWZpbmVCAhAAYgZwcm90bzM=";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[2];
			array3[0] = CfgSkillEnumReflection.Descriptor;
			array3[ExprUtility.Xor((-2097817526), (-2097817525))] = CfgPerformEnumReflection.Descriptor;
			GeneratedClrTypeInfo[] array4 = new GeneratedClrTypeInfo[2];
			int num = 0;
			System.Type typeFromHandle = typeof(CDamageDefine);
			MessageParser<CDamageDefine> parser = Cfg.Skill.CDamageDefine.Parser;
			string[] array5 = new string[8];
			array5[0] = "Id";
			array5[1] = "Style";
			array5[2] = "Character";
			array5[3] = "PPCost";
			array5[ExprUtility.Add((2018297415), (-2018297411))] = "Damage";
			array5[5] = "ManaAdd";
			array5[6] = "DmgCnt";
			array5[7] = "PerformType";
			array4[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array5, null, null, null, null);
			int num2 = 1;
			System.Type typeFromHandle2 = typeof(TbDamageDefine);
			MessageParser<TbDamageDefine> parser2 = Cfg.Skill.TbDamageDefine.Parser;
			string[] array6 = new string[ExprUtility.Xor((-2097817526), (-2097817525))];
			array6[0] = "DataList";
			array4[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array6, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array4)));
		}
	}
}
