namespace Cfg.Unit
{
	public static class CfgUnitReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgUnitReflection()
		{
			string[] array = new string[ExprUtility.Xor((-2121671537), (-2121671549))];
			array[0] = "ChNjb25mL2NmZ191bml0LnByb3RvEghjZmcudW5pdBoYY29uZi9jZmdfdW5p";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = "dF9lbnVtLnByb3RvGhdjb25mL2NmZ190YWdfZW51bS5wcm90bxoYY29uZi9j";
			array[2] = "ZmdfY2hhcmFjdGVyLnByb3RvGhNjb25mL2NmZ19pdGVtLnByb3RvGhVjb25m";
			array[3] = "L2NmZ19wbGF5ZXIucHJvdG8izwIKBUNVbml0EjUKDUNOcGNDaGFyYWN0ZXIY";
			array[4] = "AiABKAsyHC5jZmcuY2hhcmFjdGVyLkNOcGNDaGFyYWN0ZXJIABIxCgtDQmF0";
			array[5] = "dGxlSXRlbRgDIAEoCzIaLmNmZy5jaGFyYWN0ZXIuQ0JhdHRsZUl0ZW1IABIp";
			array[6] = "CgdDUHVwcGV0GAQgASgLMhYuY2ZnLmNoYXJhY3Rlci5DUHVwcGV0SAASLwoK";
			array[7] = "Q0NoYXJhY3RlchgBIAEoCzIZLmNmZy5jaGFyYWN0ZXIuQ0NoYXJhY3RlckgA";
			array[8] = "Ei8KCkNTdG9yeUl0ZW0YBSABKAsyGS5jZmcuY2hhcmFjdGVyLkNTdG9yeUl0";
			array[9] = "ZW1IABImCgdDUGxheWVyGAcgASgLMhMuY2ZnLnBsYXllci5DUGxheWVySAAS";
			array[ExprUtility.Add((-201418147), (201418157))] = "HgoESXRlbRgGIAEoCzIOLmNmZy5pdGVtLkl0ZW1IAEIHCgV2YWx1ZWIGcHJv";
			array[11] = "dG8z";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[5];
			array3[ExprUtility.Multiply((-1691519837), (0))] = CfgUnitEnumReflection.Descriptor;
			array3[ExprUtility.Xor((-2097817526), (-2097817525))] = CfgTagEnumReflection.Descriptor;
			array3[2] = CfgCharacterReflection.Descriptor;
			array3[3] = CfgItemReflection.Descriptor;
			array3[4] = CfgPlayerReflection.Descriptor;
			GeneratedClrTypeInfo[] array4 = new GeneratedClrTypeInfo[1];
			int num = ExprUtility.Multiply((-1691519837), (0));
			System.Type typeFromHandle = typeof(CUnit);
			MessageParser<CUnit> parser = Cfg.Unit.CUnit.Parser;
			string[] array5 = new string[7];
			array5[0] = "CNpcCharacter";
			array5[1] = "CBattleItem";
			array5[2] = "CPuppet";
			array5[3] = "CCharacter";
			array5[4] = "CStoryItem";
			array5[5] = "CPlayer";
			array5[6] = "Item";
			string[] array6 = new string[1];
			array6[0] = "Value";
			array4[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array5, array6, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array4)));
		}
	}
}
