namespace Vcm.Protocol
{
	public static class ModuleTaskReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor => descriptor;

		static ModuleTaskReflection()
		{
			string[] array = new string[ExprUtility.Multiply((-1698596379), (-1555418321))];
			array[0] = "Ch5tb2R1bGVfcHJvdG8vbW9kdWxlX3Rhc2sucHJvdG8SDHZjbS5wcm90b2Nv";
			array[1] = "bBoRcGJwX29wdGlvbnMucHJvdG8aEWNvbW1vbl9kYXRhLnByb3RvGhdjb25m";
			array[2] = "L2NmZ190YXNrY29uZi5wcm90byJYChhab25lVGFza0NsaWVudFRyaWdnZXJS";
			array[3] = "ZXESPAoTdGFza19jb25kaXRpb25fbGlzdBgBIAMoCzIfLmNmZy50YXNrY29u";
			array[ExprUtility.Add((2018297415), (-2018297411))] = "Zi5UYXNrQ29uZGl0aW9uQmFzZSJEChlab25lVGFza0NsaWVudFRyaWdnZXJS";
			array[5] = "ZXNwEicKCHJldF9pbmZvGAEgASgLMhUudmNtLnByb3RvY29sLlJldEluZm8i";
			array[6] = "JwoPWm9uZVRhc2tJbmZvUmVxEhQKDHRhc2tfaWRfbGlzdBgBIAMoBSJ2ChBa";
			array[7] = "b25lVGFza0luZm9SZXNwEicKCHJldF9pbmZvGAEgASgLMhUudmNtLnByb3Rv";
			array[8] = "Y29sLlJldEluZm8SOQoOdGFza19kYXRhX2xpc3QYAiADKAsyIS52Y20ucHJv";
			array[9] = "dG9jb2wuWm9uZVRhc2tEYXRhSXRlbU1zZ0IZkoIZFWNvbV9pbmNsdWRlL2Nv";
			array[10] = "bV9kZWYuaGIGcHJvdG8z";
			byte[] array2 = Convert.FromBase64String(string.Concat(array));
			FileDescriptor[] array3 = new FileDescriptor[3];
			array3[0] = PbpOptionsReflection.Descriptor;
			array3[1] = CommonDataReflection.Descriptor;
			array3[2] = CfgTaskconfReflection.Descriptor;
			GeneratedClrTypeInfo[] array4 = new GeneratedClrTypeInfo[4];
			int num = ExprUtility.Multiply((-1691519837), (0));
			Type typeFromHandle = typeof(ZoneTaskClientTriggerReq);
			MessageParser<ZoneTaskClientTriggerReq> parser = ZoneTaskClientTriggerReq.Parser;
			string[] array5 = new string[ExprUtility.Xor((-2097817526), (-2097817525))];
			array5[0] = "TaskConditionList";
			array4[num] = new GeneratedClrTypeInfo(typeFromHandle, parser, array5, null, null, null, null);
			int num2 = ExprUtility.Xor((-2097817526), (-2097817525));
			Type typeFromHandle2 = typeof(ZoneTaskClientTriggerResp);
			MessageParser<ZoneTaskClientTriggerResp> parser2 = ZoneTaskClientTriggerResp.Parser;
			string[] array6 = new string[1];
			array6[0] = "RetInfo";
			array4[num2] = new GeneratedClrTypeInfo(typeFromHandle2, parser2, array6, null, null, null, null);
			int num3 = 2;
			Type typeFromHandle3 = typeof(ZoneTaskInfoReq);
			MessageParser<ZoneTaskInfoReq> parser3 = ZoneTaskInfoReq.Parser;
			string[] array7 = new string[1];
			array7[ExprUtility.Multiply((-1691519837), (0))] = "TaskIdList";
			array4[num3] = new GeneratedClrTypeInfo(typeFromHandle3, parser3, array7, null, null, null, null);
			int num4 = 3;
			Type typeFromHandle4 = typeof(ZoneTaskInfoResp);
			MessageParser<ZoneTaskInfoResp> parser4 = ZoneTaskInfoResp.Parser;
			string[] array8 = new string[2];
			array8[0] = "RetInfo";
			array8[1] = "TaskDataList";
			array4[num4] = new GeneratedClrTypeInfo(typeFromHandle4, parser4, array8, null, null, null, null);
			descriptor = FileDescriptor.FromGeneratedCode((array2), (array3), (GeneratedClrTypeInfo)(new GeneratedClrTypeInfo(null, null, array4)));
		}
	}
}
