using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class PopUpPackageReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static PopUpPackageReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChxtZXNzYWdlL3BvcF91cF9wYWNrYWdlLnByb3RvEgtwcm90b19jc21zZxob" + "b2JqZWN0L3BvcF91cF9wYWNrYWdlLnByb3RvIsMBChhTQ19Ob3RpZnlBbGxQ" + "b3BVcFBhY2thZ2USUwoPcG9wVXBQYWNrYWdlTWFwGAEgAygLMjoucHJvdG9f" + "Y3Ntc2cuU0NfTm90aWZ5QWxsUG9wVXBQYWNrYWdlLlBvcFVwUGFja2FnZU1h" + "cEVudHJ5GlIKFFBvcFVwUGFja2FnZU1hcEVudHJ5EgsKA2tleRgBIAEoBRIp" + "CgV2YWx1ZRgCIAEoCzIaLnByb3RvX29iamVjdC5Qb3BVcFBhY2thZ2U6AjgB" + "Ir0BChVTQ19Ob3RpZnlQb3BVcFBhY2thZ2USUAoPcG9wVXBQYWNrYWdlTWFw" + "GAEgAygLMjcucHJvdG9fY3Ntc2cuU0NfTm90aWZ5UG9wVXBQYWNrYWdlLlBv" + "cFVwUGFja2FnZU1hcEVudHJ5GlIKFFBvcFVwUGFja2FnZU1hcEVudHJ5EgsK" + "A2tleRgBIAEoBRIpCgV2YWx1ZRgCIAEoCzIaLnByb3RvX29iamVjdC5Qb3BV" + "cFBhY2thZ2U6AjgBIi8KEkNTX0J1eVBvcFVwUGFja2FnZRIKCgJpZBgBIAEo" + "BRINCgVjb3VudBgCIAEoBSJCChJTQ19CdXlQb3BVcFBhY2thZ2USEQoJZXJy" + "b3JDb2RlGAEgASgFEgoKAmlkGAIgASgFEg0KBWNvdW50GAMgASgFIiIKE0NT" + "X1JlYWRQb3BVcFBhY2thZ2USCwoDaWRzGAEgAygFQhZaFHB4L3Byb3RvL3By" + "b3RvX2NzbXNnYgZwcm90bzM="), new FileDescriptor[1] { ProtoObject.PopUpPackageReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[5]
		{
			new GeneratedClrTypeInfo(typeof(SC_NotifyAllPopUpPackage), SC_NotifyAllPopUpPackage.Parser, new string[1] { "PopUpPackageMap" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(SC_NotifyPopUpPackage), SC_NotifyPopUpPackage.Parser, new string[1] { "PopUpPackageMap" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(CS_BuyPopUpPackage), CS_BuyPopUpPackage.Parser, new string[2] { "Id", "Count" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_BuyPopUpPackage), SC_BuyPopUpPackage.Parser, new string[3] { "ErrorCode", "Id", "Count" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_ReadPopUpPackage), CS_ReadPopUpPackage.Parser, new string[1] { "Ids" }, null, null, null)
		}));
	}
}
