using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class CustomizedCharacterReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static CustomizedCharacterReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChlDdXN0b21pemVkQ2hhcmFjdGVyLnByb3RvEhtCbGFja0phY2suUHJvamVj\r\n            dFUuUHJvdG9jb2waEkNvbW1vbkRlZmluZS5wcm90byJOCh9Qcm9DdXN0b21p\r\n            emVkQ2hhcmFjdGVyRXF1aXBJbmZvEhEKCUVxdWlwVHlwZRgBIAEoBRIYChBT\r\n            Y3JvbGxJbnN0YW5jZUlkGAIgASgDIt0BChpQcm9DdXN0b21pemVkQ2hhcmFj\r\n            dGVySW5mbxIOCgZDaGFySWQYASABKAUSHgoWU2VsZWN0ZWRBY3RpdmVTa2ls\r\n            bElkcxgCIAMoBRIfChdTZWxlY3RlZFBhc3NpdmVTa2lsbElkcxgDIAMoBRIc\r\n            ChRTb3VsU3RvbmVJbnN0YW5jZUlkcxgEIAMoAxJQCgpFcXVpcEluZm9zGAUg\r\n            AygLMjwuQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlByb0N1c3RvbWl6\r\n            ZWRDaGFyYWN0ZXJFcXVpcEluZm8iHQobQ3VzdG9taXplZENoYXJhY3RlckVu\r\n            dGVyUmVxIpABChtDdXN0b21pemVkQ2hhcmFjdGVyRW50ZXJBY2sSDgoGUmVz\r\n            dWx0GAEgASgFEhIKCkZpcnN0RW50ZXIYAiABKAgSTQoMUFZQQ2hhckxpc3Rz\r\n            GAMgAygLMjcuQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlByb0N1c3Rv\r\n            bWl6ZWRDaGFyYWN0ZXJJbmZvIiAKHkN1c3RvbWl6ZWRDaGFyYWN0ZXJQbGFu\r\n            Q29weVJlcSJ/Ch5DdXN0b21pemVkQ2hhcmFjdGVyUGxhbkNvcHlBY2sSDgoG\r\n            UmVzdWx0GAEgASgFEk0KDFBWUENoYXJMaXN0cxgCIAMoCzI3LkJsYWNrSmFj\r\n            ay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9DdXN0b21pemVkQ2hhcmFjdGVySW5m\r\n            byIdChtDdXN0b21pemVkQ2hhcmFjdGVyTGVhdmVSZXEiLQobQ3VzdG9taXpl\r\n            ZENoYXJhY3RlckxlYXZlQWNrEg4KBlJlc3VsdBgBIAEoBSJkCh1DdXN0b21p\r\n            emVkQ2hhclVuRXF1aXBTa2lsbFJlcRIOCgZDaGFySWQYASABKAUSDwoHU2tp\r\n            bGxJZBgCIAEoBRIOCgZBY3RpdmUYAyABKAgSEgoKRnJvbUJhdHRsZRgEIAEo\r\n            CCJ0Ch1DdXN0b21pemVkQ2hhclVuRXF1aXBTa2lsbEFjaxIOCgZSZXN1bHQY\r\n            ASABKAUSDgoGQ2hhcklkGAIgASgFEg8KB1NraWxsSWQYAyABKAUSDgoGQWN0\r\n            aXZlGAQgASgIEhIKCkZyb21CYXR0bGUYBSABKAgiYgobQ3VzdG9taXplZENo\r\n            YXJFcXVpcFNraWxsUmVxEg4KBkNoYXJJZBgBIAEoBRIPCgdTa2lsbElkGAIg\r\n            ASgFEg4KBkFjdGl2ZRgDIAEoCBISCgpGcm9tQmF0dGxlGAQgASgIInIKG0N1\r\n            c3RvbWl6ZWRDaGFyRXF1aXBTa2lsbEFjaxIOCgZSZXN1bHQYASABKAUSDgoG\r\n            Q2hhcklkGAIgASgFEg8KB1NraWxsSWQYAyABKAUSDgoGQWN0aXZlGAQgASgI\r\n            EhIKCkZyb21CYXR0bGUYBSABKAgiSAocQ3VzdG9taXplZENoYXJFcXVpcFNj\r\n            cm9sbFJlcRIOCgZDaGFySWQYASABKAUSGAoQU2Nyb2xsSW5zdGFuY2VJZBgC\r\n            IAEoAyJYChxDdXN0b21pemVkQ2hhckVxdWlwU2Nyb2xsQWNrEg4KBlJlc3Vs\r\n            dBgBIAEoBRIOCgZDaGFySWQYAiABKAUSGAoQU2Nyb2xsSW5zdGFuY2VJZBgD\r\n            IAEoAyJDCh5DdXN0b21pemVkQ2hhclVuRXF1aXBTY3JvbGxSZXESDgoGQ2hh\r\n            cklkGAEgASgFEhEKCUVxdWlwVHlwZRgCIAEoBSJTCh5DdXN0b21pemVkQ2hh\r\n            clVuRXF1aXBTY3JvbGxBY2sSDgoGUmVzdWx0GAEgASgFEg4KBkNoYXJJZBgC\r\n            IAEoBRIRCglFcXVpcFR5cGUYAyABKAUiVwoaQ3VzdG9taXplZENoYXJFcXVp\r\n            cFNvdWxSZXESDgoGQ2hhcklkGAEgASgFEhYKDlNvdWxJbnN0YW5jZUlkGAIg\r\n            ASgDEhEKCVNsb3RJbmRleBgDIAEoBSJnChpDdXN0b21pemVkQ2hhckVxdWlw\r\n            U291bEFjaxIOCgZSZXN1bHQYASABKAUSDgoGQ2hhcklkGAIgASgFEhYKDlNv\r\n            dWxJbnN0YW5jZUlkGAMgASgDEhEKCVNsb3RJbmRleBgEIAEoBSJGChxDdXN0\r\n            b21pemVkQ2hhclVuRXF1aXBTb3VsUmVxEg4KBkNoYXJJZBgBIAEoBRIWCg5T\r\n            b3VsSW5zdGFuY2VJZBgCIAEoAyJWChxDdXN0b21pemVkQ2hhclVuRXF1aXBT\r\n            b3VsQWNrEg4KBlJlc3VsdBgBIAEoBRIOCgZDaGFySWQYAiABKAUSFgoOU291\r\n            bEluc3RhbmNlSWQYAyABKANiBnByb3RvMw=="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[20]
		{
			new GeneratedClrTypeInfo(typeof(ProCustomizedCharacterEquipInfo), ProCustomizedCharacterEquipInfo.Parser, new string[2] { "EquipType", "ScrollInstanceId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProCustomizedCharacterInfo), ProCustomizedCharacterInfo.Parser, new string[5] { "CharId", "SelectedActiveSkillIds", "SelectedPassiveSkillIds", "SoulStoneInstanceIds", "EquipInfos" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CustomizedCharacterEnterReq), CustomizedCharacterEnterReq.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(CustomizedCharacterEnterAck), CustomizedCharacterEnterAck.Parser, new string[3] { "Result", "FirstEnter", "PVPCharLists" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CustomizedCharacterPlanCopyReq), CustomizedCharacterPlanCopyReq.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(CustomizedCharacterPlanCopyAck), CustomizedCharacterPlanCopyAck.Parser, new string[2] { "Result", "PVPCharLists" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CustomizedCharacterLeaveReq), CustomizedCharacterLeaveReq.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(CustomizedCharacterLeaveAck), CustomizedCharacterLeaveAck.Parser, new string[1] { "Result" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CustomizedCharUnEquipSkillReq), CustomizedCharUnEquipSkillReq.Parser, new string[4] { "CharId", "SkillId", "Active", "FromBattle" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CustomizedCharUnEquipSkillAck), CustomizedCharUnEquipSkillAck.Parser, new string[5] { "Result", "CharId", "SkillId", "Active", "FromBattle" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CustomizedCharEquipSkillReq), CustomizedCharEquipSkillReq.Parser, new string[4] { "CharId", "SkillId", "Active", "FromBattle" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CustomizedCharEquipSkillAck), CustomizedCharEquipSkillAck.Parser, new string[5] { "Result", "CharId", "SkillId", "Active", "FromBattle" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CustomizedCharEquipScrollReq), CustomizedCharEquipScrollReq.Parser, new string[2] { "CharId", "ScrollInstanceId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CustomizedCharEquipScrollAck), CustomizedCharEquipScrollAck.Parser, new string[3] { "Result", "CharId", "ScrollInstanceId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CustomizedCharUnEquipScrollReq), CustomizedCharUnEquipScrollReq.Parser, new string[2] { "CharId", "EquipType" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CustomizedCharUnEquipScrollAck), CustomizedCharUnEquipScrollAck.Parser, new string[3] { "Result", "CharId", "EquipType" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CustomizedCharEquipSoulReq), CustomizedCharEquipSoulReq.Parser, new string[3] { "CharId", "SoulInstanceId", "SlotIndex" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CustomizedCharEquipSoulAck), CustomizedCharEquipSoulAck.Parser, new string[4] { "Result", "CharId", "SoulInstanceId", "SlotIndex" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CustomizedCharUnEquipSoulReq), CustomizedCharUnEquipSoulReq.Parser, new string[2] { "CharId", "SoulInstanceId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CustomizedCharUnEquipSoulAck), CustomizedCharUnEquipSoulAck.Parser, new string[3] { "Result", "CharId", "SoulInstanceId" }, null, null, null)
		}));
	}
}
