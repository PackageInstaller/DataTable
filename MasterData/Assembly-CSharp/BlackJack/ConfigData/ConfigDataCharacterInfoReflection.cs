using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharacterInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharacterInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch1Db25maWdEYXRhQ2hhcmFjdGVySW5mby5wcm90bxIUQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\r\n            bmUucHJvdG8ikggKF0NvbmZpZ0RhdGFDaGFyYWN0ZXJJbmZvEgoKAklEGAIg\r\n            ASgFEhIKClZlcnNpb25UYWcYAyABKAUSLAoGUmFyaXR5GAQgASgOMhwuQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEuUmFyaXR5EjIKCUFjdG9yU2lnbhgFIAEoDjIf\r\n            LkJsYWNrSmFjay5Db25maWdEYXRhLkFjdG9yU2lnbhIwCgZDYXJlZXIYBiAB\r\n            KA4yIC5CbGFja0phY2suQ29uZmlnRGF0YS5DYXJlZXJUeXBlEjwKDkJsb29k\r\n            RnJhbWVUeXBlGAcgASgOMiQuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQmxvb2RG\r\n            cmFtZVR5cGUSMQoGR2VuZGVyGAggASgOMiEuQmxhY2tKYWNrLkNvbmZpZ0Rh\r\n            dGEuQWN0b3JHZW5kZXISMAoGRXRobmljGAkgASgOMiAuQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEuRXRobmljVHlwZRIwCgZDbGlxdWUYCiADKA4yIC5CbGFja0ph\r\n            Y2suQ29uZmlnRGF0YS5DbGlxdWVUeXBlEjAKCE1vdmVUeXBlGAsgASgOMh4u\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEuTW92ZVR5cGUSFwoPSW5pdEFjdGlvblZh\r\n            bHVlGAwgASgFEhIKCklzR2lhbnRpc20YDSABKAgSFQoNRGVmYXVsdEJ0TmFt\r\n            ZRgOIAEoCRITCgtEZWZhdWx0RmVhdBgPIAEoBRIaChJEZWZhdWx0T3VnaVNr\r\n            aWxsSWQYECABKAUSFwoPU3RhclNraWxsSWRMaXN0GBEgAygFEhYKDkluaGVy\r\n            ZW50QnVmSWRzGBIgAygFEhkKEUluaXROb3JtYWxTa2lsbElkGBMgASgFEhcK\r\n            D0luaXRTa2lsbElkTGlzdBgUIAMoBRIeChZJbml0UGFzc2l2ZVNraWxsSWRM\r\n            aXN0GBUgAygFEiIKGlByb3BlcnRpZXNUZW1wbGF0ZUdyb3VwSWRzGBYgAygF\r\n            EhAKCEluaXRTdGFyGBcgASgFEhoKEkRlZmF1bHRXZWFwb25HcmFkZRgYIAEo\r\n            BRIQCghTaGllbGRJZBgZIAEoBRIXCg9DaGFyYWN0ZXJTaG93SWQYGiABKAUS\r\n            SwoVU3VtbW9uT3ZlcnJpZGVTaG93SWRzGBsgAygLMiwuQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEuU3VtbW9uT3ZlcnJpZGVTaG93SW5mbxIVCg1DYW5ub3RIaXRC\r\n            YWNrGBwgASgIEhQKDENhbm5vdFJvdGF0ZRgdIAEoCBIaChJHb2REZW1vblNs\r\n            b3RJbmZvSUQYHiABKAUSEgoKTmFtZVN0cktleRgfIAEoCRIbChNDaGFyYWN0\r\n            ZXJEZXNjU3RyS2V5GCAgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterInfo), ConfigDataCharacterInfo.Parser, new string[31]
			{
				"ID", "VersionTag", "Rarity", "ActorSign", "Career", "BloodFrameType", "Gender", "Ethnic", "Clique", "MoveType",
				"InitActionValue", "IsGiantism", "DefaultBtName", "DefaultFeat", "DefaultOugiSkillId", "StarSkillIdList", "InherentBufIds", "InitNormalSkillId", "InitSkillIdList", "InitPassiveSkillIdList",
				"PropertiesTemplateGroupIds", "InitStar", "DefaultWeaponGrade", "ShieldId", "CharacterShowId", "SummonOverrideShowIds", "CannotHitBack", "CannotRotate", "GodDemonSlotInfoID", "NameStrKey",
				"CharacterDescStrKey"
			}, null, null, null)
		}));
	}
}
