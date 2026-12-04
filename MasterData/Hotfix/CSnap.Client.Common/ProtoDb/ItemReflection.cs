using System;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public static class ItemReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ItemReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Cg1kYi9pdGVtLnByb3RvEghwcm90b19kYiKmAQoESXRlbRIMCgRndWlkGAEg" + "ASgEEg0KBWNmZ0lkGAIgASgNEg0KBWNvdW50GAMgASgDEg0KBWlzTmV3GAQg" + "ASgIEg8KB2lzX2xvY2sYBSABKAgSDgoGZXhwaXJlGAYgASgDEi0KDWF1dG9n" + "cm93X2luZm8YByABKAsyFi5wcm90b19kYi5BdXRvZ3Jvd0l0ZW0SEwoLYXZh" + "aWxhYmxlQXQYCCABKAMioQMKCFVzZXJJdGVtEhwKBGl0ZW0YASADKAsyDi5w" + "cm90b19kYi5JdGVtEjoKDGhpc3RvcnlDb3VudBgCIAMoCzIkLnByb3RvX2Ri" + "LlVzZXJJdGVtLkhpc3RvcnlDb3VudEVudHJ5EhgKEGxhc3RXYXJuQ2FwQ2hl" + "Y2sYAyABKAMSPAoNaXRlbUlkV2FybkNhcBgEIAMoCzIlLnByb3RvX2RiLlVz" + "ZXJJdGVtLkl0ZW1JZFdhcm5DYXBFbnRyeRJACg9pdGVtVHlwZVdhcm5DYXAY" + "BSADKAsyJy5wcm90b19kYi5Vc2VySXRlbS5JdGVtVHlwZVdhcm5DYXBFbnRy" + "eRozChFIaXN0b3J5Q291bnRFbnRyeRILCgNrZXkYASABKAUSDQoFdmFsdWUY" + "AiABKAM6AjgBGjQKEkl0ZW1JZFdhcm5DYXBFbnRyeRILCgNrZXkYASABKAUS" + "DQoFdmFsdWUYAiABKAM6AjgBGjYKFEl0ZW1UeXBlV2FybkNhcEVudHJ5EgsK" + "A2tleRgBIAEoBRINCgV2YWx1ZRgCIAEoAzoCOAEiaAoMQXV0b2dyb3dJdGVt" + "EhQKDGxhc3RHcm93VGltZRgBIAEoAxIXCg9sYXN0R3Jvd01vZFRpbWUYAiAB" + "KAMSFwoPaW50ZXJ2YWxHcm93TnVtGAMgASgFEhAKCG1heENvdW50GAQgASgD" + "QhNaEXB4L3Byb3RvL3Byb3RvX2RiYgZwcm90bzM="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[3]
		{
			new GeneratedClrTypeInfo(typeof(Item), Item.Parser, new string[8] { "Guid", "CfgId", "Count", "IsNew", "IsLock", "Expire", "AutogrowInfo", "AvailableAt" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserItem), UserItem.Parser, new string[5] { "Item", "HistoryCount", "LastWarnCapCheck", "ItemIdWarnCap", "ItemTypeWarnCap" }, null, null, new GeneratedClrTypeInfo[3]),
			new GeneratedClrTypeInfo(typeof(AutogrowItem), AutogrowItem.Parser, new string[4] { "LastGrowTime", "LastGrowModTime", "IntervalGrowNum", "MaxCount" }, null, null, null)
		}));
	}
}
