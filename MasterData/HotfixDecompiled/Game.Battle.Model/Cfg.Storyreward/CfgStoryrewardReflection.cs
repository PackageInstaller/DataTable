namespace Cfg.Storyreward
{
	public static class CfgStoryrewardReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgStoryrewardReflection()
		{
			string[] array = new string[ExprUtility.Multiply((-1705688535), (-2088206810))];
			array[0] = "Chpjb25mL2NmZ19zdG9yeXJld2FyZC5wcm90bxIPY2ZnLnN0b3J5cmV3YXJk";
			array[1] = "GiBjb25mL2NmZ19pcF9jaGFyYWN0ZXJfZW51bS5wcm90byLhAgoKUmV3YXJk";
			array[2] = "QmFzZRI5Cg5DaGFuZ2VSZWxhdGlvbhgDIAEoCzIfLmNmZy5zdG9yeXJld2Fy";
			array[3] = "ZC5DaGFuZ2VSZWxhdGlvbkgAEj8KEUFkZE9yUmVtb3ZlU3RhdHVzGAQgASgL";
			array[4] = "MiIuY2ZnLnN0b3J5cmV3YXJkLkFkZE9yUmVtb3ZlU3RhdHVzSAASMQoKUmV3";
			array[5] = "YXJkTm9uZRgBIAEoCzIbLmNmZy5zdG9yeXJld2FyZC5SZXdhcmROb25lSAAS";
			array[6] = "MQoKQ2hhbmdlRmFucxgGIAEoCzIbLmNmZy5zdG9yeXJld2FyZC5DaGFuZ2VG";
			array[7] = "YW5zSAASLQoIQ2hhbmdlUFQYBSABKAsyGS5jZmcuc3RvcnlyZXdhcmQuQ2hh";
			array[8] = "bmdlUFRIABI5Cg5DaGFuZ2VQcmVzc3VyZRgCIAEoCzIfLmNmZy5zdG9yeXJl";
			array[9] = "d2FyZC5DaGFuZ2VQcmVzc3VyZUgAQgcKBXZhbHVlIgwKClJld2FyZE5vbmUi";
			array[10] = "aQoOQ2hhbmdlUHJlc3N1cmUSEwoLQ2hhbmdlVmFsdWUYASABKAUSEQoJU2hv";
			array[11] = "d09yZGVyGAIgASgFEi8KBElwSWQYAyABKA4yIS5jZmcuaXBfY2hhcmFjdGVy";
			array[12] = "LklQQ2hhcmFjdGVyRW51bSLDAQoOQ2hhbmdlUmVsYXRpb24SEwoLQ2hhbmdl";
			array[13] = "VmFsdWUYASABKAUSFgoORmlyc3RTaG93T3JkZXIYAiABKAUSNAoJRmlyc3RJ";
			array[ExprUtility.Add((1343776737), (-1343776723))] = "cElkGAMgASgOMiEuY2ZnLmlwX2NoYXJhY3Rlci5JUENoYXJhY3RlckVudW0S";
			array[0x7FE0CA88 ^ 2145438343] = "FwoPU2Vjb25kU2hvd09yZGVyGAQgASgFEjUKClNlY29uZElwSWQYBSABKA4y";
			array[16] = "IS5jZmcuaXBfY2hhcmFjdGVyLklQQ2hhcmFjdGVyRW51bSJ+ChFBZGRPclJl";
			array[17] = "bW92ZVN0YXR1cxIQCghTdGF0dXNJRBgBIAEoBRITCgtBZGRPclJlbW92ZRgC";
			array[18] = "IAEoCBIRCglTaG93T3JkZXIYAyABKAUSLwoESXBJZBgEIAEoDjIhLmNmZy5p";
			array[19] = "cF9jaGFyYWN0ZXIuSVBDaGFyYWN0ZXJFbnVtIh8KCENoYW5nZVBUEhMKC0No";
			array[20] = "YW5nZVZhbHVlGAEgASgFIiEKCkNoYW5nZUZhbnMSEwoLQ2hhbmdlVmFsdWUY";
			array[21] = "ASABKAViBnByb3RvMw==";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[1];
			array3[ExprUtility.Multiply((-1691519837), (0))] = CfgIpCharacterEnumReflection.Descriptor;
			GeneratedClrTypeInfo[] array4 = new GeneratedClrTypeInfo[7];
			int num = ExprUtility.Multiply((-1691519837), (0));
			System.Type typeFromHandle = typeof(RewardBase);
			MessageParser<RewardBase> parser = Cfg.Storyreward.RewardBase.Parser;
			string[] array5 = new string[6];
			array5[0] = "ChangeRelation";
			array5[ExprUtility.Xor((-2097817526), (-2097817525))] = "AddOrRemoveStatus";
			array5[2] = "RewardNone";
			array5[3] = "ChangeFans";
			array5[ExprUtility.Add((2018297415), (-2018297411))] = "ChangePT";
			array5[5] = "ChangePressure";
			string[] array6 = new string[1];
			array6[ExprUtility.Multiply((-1691519837), (0))] = "Value";
			array4[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array5, array6, null, null, null);
			array4[1] = new GeneratedClrTypeInfo(typeof(RewardNone), Cfg.Storyreward.RewardNone.Parser, null, null, null, null, null);
			int num2 = 2;
			System.Type typeFromHandle2 = typeof(ChangePressure);
			MessageParser<ChangePressure> parser2 = Cfg.Storyreward.ChangePressure.Parser;
			string[] array7 = new string[3];
			array7[ExprUtility.Multiply((-1691519837), (0))] = "ChangeValue";
			array7[1] = "ShowOrder";
			array7[2] = "IpId";
			array4[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array7, null, null, null, null);
			int num3 = 3;
			System.Type typeFromHandle3 = typeof(ChangeRelation);
			MessageParser<ChangeRelation> parser3 = Cfg.Storyreward.ChangeRelation.Parser;
			string[] array8 = new string[5];
			array8[ExprUtility.Multiply((-1691519837), (0))] = "ChangeValue";
			array8[1] = "FirstShowOrder";
			array8[2] = "FirstIpId";
			array8[3] = "SecondShowOrder";
			array8[ExprUtility.Add((2018297415), (-2018297411))] = "SecondIpId";
			array4[num3] = new GeneratedClrTypeInfo(typeFromHandle3, parser3, array8, null, null, null, null);
			int num4 = ExprUtility.Add((2018297415), (-2018297411));
			System.Type typeFromHandle4 = typeof(AddOrRemoveStatus);
			MessageParser<AddOrRemoveStatus> parser4 = Cfg.Storyreward.AddOrRemoveStatus.Parser;
			string[] array9 = new string[ExprUtility.Add((2018297415), (-2018297411))];
			array9[ExprUtility.Multiply((-1691519837), (0))] = "StatusID";
			array9[1] = "AddOrRemove";
			array9[2] = "ShowOrder";
			array9[3] = "IpId";
			array4[num4] = new GeneratedClrTypeInfo(typeFromHandle4, parser4, array9, null, null, null, null);
			int num5 = 5;
			System.Type typeFromHandle5 = typeof(ChangePT);
			MessageParser<ChangePT> parser5 = Cfg.Storyreward.ChangePT.Parser;
			string[] array10 = new string[1];
			array10[ExprUtility.Multiply((-1691519837), (0))] = "ChangeValue";
			array4[num5] = new GeneratedClrTypeInfo(typeFromHandle5, parser5, array10, null, null, null, null);
			int num6 = 6;
			System.Type typeFromHandle6 = typeof(ChangeFans);
			MessageParser<ChangeFans> parser6 = Cfg.Storyreward.ChangeFans.Parser;
			string[] array11 = new string[1];
			array11[ExprUtility.Multiply((-1691519837), (0))] = "ChangeValue";
			array4[num6] = new GeneratedClrTypeInfo(typeFromHandle6, parser6, array11, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array4)));
		}
	}
}
