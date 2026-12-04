using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoDb;

public static class PopUpPackageReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static PopUpPackageReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChdkYi9wb3BfdXBfcGFja2FnZS5wcm90bxIIcHJvdG9fZGIaG29iamVjdC9w" + "b3BfdXBfcGFja2FnZS5wcm90byLPAwoQVXNlclBvcFVwUGFja2FnZRJICg9w" + "b3BVcFBhY2thZ2VNYXAYASADKAsyLy5wcm90b19kYi5Vc2VyUG9wVXBQYWNr" + "YWdlLlBvcFVwUGFja2FnZU1hcEVudHJ5ElAKE2dyb3VwVHJpZ2dlclRpbWVN" + "YXAYAiADKAsyMy5wcm90b19kYi5Vc2VyUG9wVXBQYWNrYWdlLkdyb3VwVHJp" + "Z2dlclRpbWVNYXBFbnRyeRJSChRwYWNrYWdlQWRkVHJpZ2dlck1hcBgDIAMo" + "CzI0LnByb3RvX2RiLlVzZXJQb3BVcFBhY2thZ2UuUGFja2FnZUFkZFRyaWdn" + "ZXJNYXBFbnRyeRpSChRQb3BVcFBhY2thZ2VNYXBFbnRyeRILCgNrZXkYASAB" + "KAUSKQoFdmFsdWUYAiABKAsyGi5wcm90b19vYmplY3QuUG9wVXBQYWNrYWdl" + "OgI4ARo6ChhHcm91cFRyaWdnZXJUaW1lTWFwRW50cnkSCwoDa2V5GAEgASgF" + "Eg0KBXZhbHVlGAIgASgDOgI4ARo7ChlQYWNrYWdlQWRkVHJpZ2dlck1hcEVu" + "dHJ5EgsKA2tleRgBIAEoBRINCgV2YWx1ZRgCIAEoCDoCOAFCE1oRcHgvcHJv" + "dG8vcHJvdG9fZGJiBnByb3RvMw=="), new FileDescriptor[1] { ProtoObject.PopUpPackageReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(UserPopUpPackage), UserPopUpPackage.Parser, new string[3] { "PopUpPackageMap", "GroupTriggerTimeMap", "PackageAddTriggerMap" }, null, null, new GeneratedClrTypeInfo[3])
		}));
	}
}
