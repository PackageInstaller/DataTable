using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFacilitieInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFacilitieInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch1Db25maWdEYXRhRmFjaWxpdGllSW5mby5wcm90bxIUQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\r\n            bmUucHJvdG8i1gMKF0NvbmZpZ0RhdGFGYWNpbGl0aWVJbmZvEgoKAklEGAIg\r\n            ASgFEg4KBlN0YXRlcxgDIAMoBRIQCghQcmlvcml0eRgEIAEoBRIQCghDYXRl\r\n            Z29yeRgFIAEoBRISCgpFbGFwc2VUdXJuGAYgASgFEg0KBVNpemVYGAcgASgF\r\n            Eg0KBVNpemVZGAggASgFEhoKEkdlbmVyYXRlQW5jaG9yVHlwZRgJIAEoBRIT\r\n            CgtDaGFyYWN0ZXJJRBgKIAEoBRIWCg5WYWxpZEdyaWRUeXBlcxgLIAMoBRIW\r\n            Cg5DYW5Ob3RPdmVycml0ZRgMIAEoBRIhChlDYW5Ob3RHcm93QXRUaGVGb290\r\n            T2ZDaGFyGA0gASgFEhIKCkRlYWRFZmZlY3QYDiADKAUSEQoJSW5WaXNpYmxl\r\n            GA8gASgIEhoKEkNhbkRlbGV0ZUJ5QnVmQ2FtcBgQIAEoBRIbChNTb3VTaGVu\r\n            U3BlbGxFZmZlY3RzGBEgAygFEhEKCUNhblJvdGF0ZRgSIAEoCBIiChpEaXNh\r\n            YmxlT3RoZXJTa2lsbFN0YWdlQnVmcxgTIAEoCBIWCg5OYW1lRGVzY1N0cktl\r\n            eRgUIAEoCRIWCg5CdWZmRGVzY1N0cktleRgVIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFacilitieInfo), ConfigDataFacilitieInfo.Parser, new string[20]
			{
				"ID", "States", "Priority", "Category", "ElapseTurn", "SizeX", "SizeY", "GenerateAnchorType", "CharacterID", "ValidGridTypes",
				"CanNotOverrite", "CanNotGrowAtTheFootOfChar", "DeadEffect", "InVisible", "CanDeleteByBufCamp", "SouShenSpellEffects", "CanRotate", "DisableOtherSkillStageBufs", "NameDescStrKey", "BuffDescStrKey"
			}, null, null, null)
		}));
	}
}
