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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch1Db25maWdEYXRhQ2hhcmFjdGVySW5mby5wcm90bxIUQmxhY2tKYWNrLkNv\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\n            bmUucHJvdG8ikggKF0NvbmZpZ0RhdGFDaGFyYWN0ZXJJbmZvEgoKAklEGAIg\n            ASgFEhIKClZlcnNpb25UYWcYAyABKAUSLAoGUmFyaXR5GAQgASgOMhwuQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEuUmFyaXR5EjIKCUFjdG9yU2lnbhgFIAEoDjIf\n            LkJsYWNrSmFjay5Db25maWdEYXRhLkFjdG9yU2lnbhIwCgZDYXJlZXIYBiAB\n            KA4yIC5CbGFja0phY2suQ29uZmlnRGF0YS5DYXJlZXJUeXBlEjwKDkJsb29k\n            RnJhbWVUeXBlGAcgASgOMiQuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQmxvb2RG\n            cmFtZVR5cGUSMQoGR2VuZGVyGAggASgOMiEuQmxhY2tKYWNrLkNvbmZpZ0Rh\n            dGEuQWN0b3JHZW5kZXISMAoGRXRobmljGAkgASgOMiAuQmxhY2tKYWNrLkNv\n            bmZpZ0RhdGEuRXRobmljVHlwZRIwCgZDbGlxdWUYCiADKA4yIC5CbGFja0ph\n            Y2suQ29uZmlnRGF0YS5DbGlxdWVUeXBlEjAKCE1vdmVUeXBlGAsgASgOMh4u\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEuTW92ZVR5cGUSFwoPSW5pdEFjdGlvblZh\n            bHVlGAwgASgFEhIKCklzR2lhbnRpc20YDSABKAgSFQoNRGVmYXVsdEJ0TmFt\n            ZRgOIAEoCRITCgtEZWZhdWx0RmVhdBgPIAEoBRIaChJEZWZhdWx0T3VnaVNr\n            aWxsSWQYECABKAUSFwoPU3RhclNraWxsSWRMaXN0GBEgAygFEhYKDkluaGVy\n            ZW50QnVmSWRzGBIgAygFEhkKEUluaXROb3JtYWxTa2lsbElkGBMgASgFEhcK\n            D0luaXRTa2lsbElkTGlzdBgUIAMoBRIeChZJbml0UGFzc2l2ZVNraWxsSWRM\n            aXN0GBUgAygFEiIKGlByb3BlcnRpZXNUZW1wbGF0ZUdyb3VwSWRzGBYgAygF\n            EhAKCEluaXRTdGFyGBcgASgFEhoKEkRlZmF1bHRXZWFwb25HcmFkZRgYIAEo\n            BRIQCghTaGllbGRJZBgZIAEoBRIXCg9DaGFyYWN0ZXJTaG93SWQYGiABKAUS\n            SwoVU3VtbW9uT3ZlcnJpZGVTaG93SWRzGBsgAygLMiwuQmxhY2tKYWNrLkNv\n            bmZpZ0RhdGEuU3VtbW9uT3ZlcnJpZGVTaG93SW5mbxIVCg1DYW5ub3RIaXRC\n            YWNrGBwgASgIEhQKDENhbm5vdFJvdGF0ZRgdIAEoCBIaChJHb2REZW1vblNs\n            b3RJbmZvSUQYHiABKAUSEgoKTmFtZVN0cktleRgfIAEoCRIbChNDaGFyYWN0\n            ZXJEZXNjU3RyS2V5GCAgASgJYgZwcm90bzM="), new FileDescriptor[2]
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
