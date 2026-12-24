namespace Cfg.Popup
{
	public static class CfgPopupReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static CfgPopupReflection()
		{
			string[] array = new string[ExprUtility.Add((-603827156), (603827175))];
			array[0] = "ChRjb25mL2NmZ19wb3B1cC5wcm90bxIJY2ZnLnBvcHVwIpwDCglGYWNlUGhv";
			array[1] = "dG8SCgoCSUQYASABKAUSDwoHR3JvdXBJRBgCIAEoBRIMCgR0eXBlGAMgASgF";
			array[2] = "EhcKCmJlZ2luX3RpbWUYBCABKANIAIgBARIVCghlbmRfdGltZRgFIAEoA0gB";
			array[3] = "iAEBEhgKEHJvbGVfbG9naW5fYmVnaW4YBiABKAUSFgoOcm9sZV9sb2dpbl9l";
			array[4] = "bmQYByABKAUSDgoGY2Fuc2h1GAggASgJEhMKC21haW5IZWFkaW5nGAkgASgF";
			array[5] = "EhYKDmV4cGxhbmF0b3J5VHh0GAogASgFEg8KB3R4dF9OdW0YCyABKAUSDgoG";
			array[6] = "c2tpcElEGAwgASgFEhAKCHNraXBMaW5rGA0gASgJEhUKDXNraXBQYXJhbWV0";
			array[7] = "ZXIYDiABKAUSFAoMc2h1dERvd25UeXBlGA8gASgFEhAKCHByaW9yaXR5GBAg";
			array[8] = "ASgFEhAKCGJ0bkltYWdlGBEgASgJEg4KBnByZWZhYhgSIAEoCRIVCg1hY3Rp";
			array[9] = "dml0eVN0eWxlGBMgASgFQg0KC19iZWdpbl90aW1lQgsKCV9lbmRfdGltZSKe";
			array[10] = "AQoMVHJpZ2dlclNoZWV0EgoKAklEGAEgASgFEg8KB0d1aWRlSUQYAiABKAUS";
			array[11] = "GAoQQ29uZGl0aW9uR3JvdXBJRBgDIAEoBRIkChxDb21wb3VuZENvbmRpdGlv";
			array[12] = "bmFsTG9naWNUeXBlGAQgASgFEjEKDkZhY2VQaG90b1NoZWV0GAUgASgLMhku";
			array[13] = "Y2ZnLnBvcHVwLkZhY2VQaG90b1NoZWV0Il4KDkZhY2VQaG90b1NoZWV0EhAK";
			array[14] = "CFRhc2tUeXBlGAEgASgFEhIKClBhcmFtZXRlcjEYAiABKAUSEgoKUGFyYW1l";
			array[0x7FE0CA88 ^ 2145438343] = "dGVyMhgDIAEoBRISCgpQYXJhbWV0ZXIzGAQgASgFIjoKC1RiRmFjZVBob3Rv";
			array[16] = "EisKCWRhdGFfbGlzdBgBIAMoCzIULmNmZy5wb3B1cC5GYWNlUGhvdG9CAhAA";
			array[17] = "IkAKDlRiVHJpZ2dlclNoZWV0Ei4KCWRhdGFfbGlzdBgBIAMoCzIXLmNmZy5w";
			array[18] = "b3B1cC5UcmlnZ2VyU2hlZXRCAhAAYgZwcm90bzM=";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[ExprUtility.Multiply((-1691519837), (0))];
			GeneratedClrTypeInfo[] array4 = new GeneratedClrTypeInfo[5];
			int num = ExprUtility.Multiply((-1691519837), (0));
			System.Type typeFromHandle = typeof(FacePhoto);
			MessageParser<FacePhoto> parser = Cfg.Popup.FacePhoto.Parser;
			string[] array5 = new string[ExprUtility.Add((-603827156), (603827175))];
			array5[ExprUtility.Multiply((-1691519837), (0))] = "ID";
			array5[1] = "GroupID";
			array5[2] = "Type";
			array5[3] = "BeginTime";
			array5[ExprUtility.Add((2018297415), (-2018297411))] = "EndTime";
			array5[5] = "RoleLoginBegin";
			array5[6] = "RoleLoginEnd";
			array5[7] = "Canshu";
			array5[8] = "MainHeading";
			array5[9] = "ExplanatoryTxt";
			array5[10] = "TxtNum";
			array5[ExprUtility.Multiply((-1698596379), (-1555418321))] = "SkipID";
			array5[12] = "SkipLink";
			array5[13] = "SkipParameter";
			array5[14] = "ShutDownType";
			array5[0x7FE0CA88 ^ 2145438343] = "Priority";
			array5[16] = "BtnImage";
			array5[17] = "Prefab";
			array5[18] = "ActivityStyle";
			string[] array6 = new string[2];
			array6[0] = "BeginTime";
			array6[1] = "EndTime";
			array4[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array5, array6, null, null, null);
			int num2 = 1;
			System.Type typeFromHandle2 = typeof(TriggerSheet);
			MessageParser<TriggerSheet> parser2 = TriggerSheet.Parser;
			string[] array7 = new string[5];
			array7[0] = "ID";
			array7[ExprUtility.Xor((-2097817526), (-2097817525))] = "GuideID";
			array7[2] = "ConditionGroupID";
			array7[3] = "CompoundConditionalLogicType";
			array7[4] = "FacePhotoSheet";
			array4[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array7, null, null, null, null);
			int num3 = 2;
			System.Type typeFromHandle3 = typeof(FacePhotoSheet);
			MessageParser<FacePhotoSheet> parser3 = FacePhotoSheet.Parser;
			string[] array8 = new string[4];
			array8[0] = "TaskType";
			array8[ExprUtility.Xor((-2097817526), (-2097817525))] = "Parameter1";
			array8[2] = "Parameter2";
			array8[3] = "Parameter3";
			array4[num3] = new GeneratedClrTypeInfo(typeFromHandle3, parser3, array8, null, null, null, null);
			int num4 = 3;
			System.Type typeFromHandle4 = typeof(TbFacePhoto);
			MessageParser<TbFacePhoto> parser4 = Cfg.Popup.TbFacePhoto.Parser;
			string[] array9 = new string[1];
			array9[0] = "DataList";
			array4[num4] = new GeneratedClrTypeInfo(typeFromHandle4, parser4, array9, null, null, null, null);
			int num5 = 4;
			System.Type typeFromHandle5 = typeof(TbTriggerSheet);
			MessageParser<TbTriggerSheet> parser5 = TbTriggerSheet.Parser;
			string[] array10 = new string[1];
			array10[0] = "DataList";
			array4[num5] = new GeneratedClrTypeInfo(typeFromHandle5, parser5, array10, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array4)));
		}
	}
}
