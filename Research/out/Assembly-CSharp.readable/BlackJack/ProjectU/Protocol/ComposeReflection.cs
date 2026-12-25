using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class ComposeReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ComposeReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Cg1Db21wb3NlLnByb3RvEhtCbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wa\r\n            EkNvbW1vbkRlZmluZS5wcm90byJKCgxEZWNvbXBvc2VSZXESOgoFSXRlbXMY\r\n            ASADKAsyKy5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvQmFnSXRl\r\n            bUluZm8inAEKDERlY29tcG9zZUFjaxIOCgZSZXN1bHQYASABKAUSOgoFSXRl\r\n            bXMYAiADKAsyKy5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvQmFn\r\n            SXRlbUluZm8SQAoLT3V0cHV0SXRlbXMYAyADKAsyKy5CbGFja0phY2suUHJv\r\n            amVjdFUuUHJvdG9jb2wuUHJvQmFnSXRlbUluZm8iMQoOQ29tcG9zZUl0ZW1S\r\n            ZXESEAoIUmVjaXBlSWQYASABKAUSDQoFQ291bnQYAiABKAUigwEKDkNvbXBv\r\n            c2VJdGVtQWNrEg4KBlJlc3VsdBgBIAEoBRIQCghSZWNpcGVJZBgCIAEoBRIN\r\n            CgVDb3VudBgDIAEoBRJACgtPdXRwdXRJdGVtcxgEIAMoCzIrLkJsYWNrSmFj\r\n            ay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYWdJdGVtSW5mbyIxCg9Ucmlwb2RT\r\n            ZWxlY3RSZXESDgoGUG9vbElkGAEgASgFEg4KBlNpbmdsZRgCIAEoCCKFAgoP\r\n            VHJpcG9kU2VsZWN0QWNrEg4KBlJlc3VsdBgBIAEoBRIOCgZQb29sSWQYAiAB\r\n            KAUSDgoGU2luZ2xlGAMgASgIEkAKC05vcm1hbEl0ZW1zGAQgAygLMisuQmxh\r\n            Y2tKYWNrLlByb2plY3RVLlByb3RvY29sLlByb0JhZ0l0ZW1JbmZvEkAKC0Jl\r\n            dHRlckl0ZW1zGAUgAygLMisuQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29s\r\n            LlByb0JhZ0l0ZW1JbmZvEj4KCUJlc3RJdGVtcxgGIAMoCzIrLkJsYWNrSmFj\r\n            ay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYWdJdGVtSW5mbyI+ChBTb3VsRGVj\r\n            b21wb3NlUmVxEhAKCFJhcml0aWVzGAEgAygFEhgKEElzQ29udGFpbkRpc2Nh\r\n            cmQYAiABKAgiTgoQU291bERlY29tcG9zZUFjaxIOCgZSZXN1bHQYASABKAUS\r\n            EAoIUmFyaXRpZXMYAiADKAUSGAoQSXNDb250YWluRGlzY2FyZBgDIAEoCCIW\r\n            ChRDbGVhcldlYXBvblJlY2lwZVJlcSJiChRDbGVhcldlYXBvblJlY2lwZUFj\r\n            axIOCgZSZXN1bHQYASABKAUSOgoFSXRlbXMYAiADKAsyKy5CbGFja0phY2su\r\n            UHJvamVjdFUuUHJvdG9jb2wuUHJvQmFnSXRlbUluZm9iBnByb3RvMw=="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[10]
		{
			new GeneratedClrTypeInfo(typeof(DecomposeReq), DecomposeReq.Parser, new string[1] { "Items" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(DecomposeAck), DecomposeAck.Parser, new string[3] { "Result", "Items", "OutputItems" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ComposeItemReq), ComposeItemReq.Parser, new string[2] { "RecipeId", "Count" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ComposeItemAck), ComposeItemAck.Parser, new string[4] { "Result", "RecipeId", "Count", "OutputItems" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TripodSelectReq), TripodSelectReq.Parser, new string[2] { "PoolId", "Single" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TripodSelectAck), TripodSelectAck.Parser, new string[6] { "Result", "PoolId", "Single", "NormalItems", "BetterItems", "BestItems" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SoulDecomposeReq), SoulDecomposeReq.Parser, new string[2] { "Rarities", "IsContainDiscard" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SoulDecomposeAck), SoulDecomposeAck.Parser, new string[3] { "Result", "Rarities", "IsContainDiscard" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ClearWeaponRecipeReq), ClearWeaponRecipeReq.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(ClearWeaponRecipeAck), ClearWeaponRecipeAck.Parser, new string[2] { "Result", "Items" }, null, null, null)
		}));
	}
}
