namespace Vcm.Protocol
{
	public static class ModuleAchievementReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static ModuleAchievementReflection()
		{
			string[] array = new string[13];
			array[0] = "CiVtb2R1bGVfcHJvdG8vbW9kdWxlX2FjaGlldmVtZW50LnByb3RvEgx2Y20u";
			array[1] = "cHJvdG9jb2waEXBicF9vcHRpb25zLnByb3RvGhFjb21tb25fZGF0YS5wcm90";
			array[2] = "byIYChZab25lQWNoaWV2ZW1lbnRJbmZvUmVxIpoBChdab25lQWNoaWV2ZW1l";
			array[3] = "bnRJbmZvUmVzcBInCghyZXRfaW5mbxgBIAEoCzIVLnZjbS5wcm90b2NvbC5S";
			array[4] = "ZXRJbmZvEjcKDGFjaGlldmVfbGlzdBgCIAMoCzIhLnZjbS5wcm90b2NvbC5a";
			array[5] = "b25lQWNoaWV2ZW1lbnRJbmZvEh0KFXByb2dyZXNzX2F3YXJkX21heF9pZBgD";
			array[6] = "IAEoBSI0Chhab25lQWNoaWV2ZW1lbnRSZXdhcmRSZXESDAoEdHlwZRgBIAEo";
			array[7] = "BRIKCgJpZBgCIAEoBSLDAQoZWm9uZUFjaGlldmVtZW50UmV3YXJkUmVzcBIn";
			array[8] = "CghyZXRfaW5mbxgBIAEoCzIVLnZjbS5wcm90b2NvbC5SZXRJbmZvEgwKBHR5";
			array[9] = "cGUYAiABKAUSCgoCaWQYAyABKAUSMgoHYWNoaWV2ZRgEIAEoCzIhLnZjbS5w";
			array[ExprUtility.Add((-201418147), (201418157))] = "cm90b2NvbC5ab25lQWNoaWV2ZW1lbnRJbmZvEi8KDGF3YXJkX25vZml0eRgF";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = "IAEoCzIZLnZjbS5wcm90b2NvbC5Bd2FyZE5vdGlmeUIZkoIZFWNvbV9pbmNs";
			array[12] = "dWRlL2NvbV9kZWYuaGIGcHJvdG8z";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[2];
			array3[0] = PbpOptionsReflection.Descriptor;
			array3[1] = CommonDataReflection.Descriptor;
			GeneratedClrTypeInfo[] array4 = new GeneratedClrTypeInfo[4];
			array4[0] = new GeneratedClrTypeInfo(typeof(ZoneAchievementInfoReq), ZoneAchievementInfoReq.Parser, null, null, null, null, null);
			int num = 1;
			Type typeFromHandle = typeof(ZoneAchievementInfoResp);
			MessageParser<ZoneAchievementInfoResp> parser = ZoneAchievementInfoResp.Parser;
			string[] array5 = new string[3];
			array5[0] = "RetInfo";
			array5[1] = "AchieveList";
			array5[2] = "ProgressAwardMaxId";
			array4[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array5, null, null, null, null);
			int num2 = 2;
			Type typeFromHandle2 = typeof(ZoneAchievementRewardReq);
			MessageParser<ZoneAchievementRewardReq> parser2 = ZoneAchievementRewardReq.Parser;
			string[] array6 = new string[2];
			array6[0] = "Type";
			array6[1] = "Id";
			array4[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array6, null, null, null, null);
			int num3 = 3;
			Type typeFromHandle3 = typeof(ZoneAchievementRewardResp);
			MessageParser<ZoneAchievementRewardResp> parser3 = ZoneAchievementRewardResp.Parser;
			string[] array7 = new string[5];
			array7[0] = "RetInfo";
			array7[1] = "Type";
			array7[2] = "Id";
			array7[3] = "Achieve";
			array7[4] = "AwardNofity";
			array4[num3] = new GeneratedClrTypeInfo(typeFromHandle3, parser3, array7, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array4)));
		}
	}
}
