using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class BattleBanPickReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BattleBanPickReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChxvYmplY3QvYmF0dGxlX2Jhbl9waWNrLnByb3RvEgxwcm90b19vYmplY3Qa" + "EW9iamVjdC91c2VyLnByb3RvGhJvYmplY3QvdHJvb3AucHJvdG8iiwEKFFVz" + "ZXJCcEJhdHRsZVNob3dJbmZvEg0KBWluZGV4GAEgASgFEhQKDHBpY2tfcm9s" + "ZV9pZBgCIAEoBRINCgVpc19haRgDIAEoCBI/ChV1c2VyX2Jhc2Vfc2ltcGxl" + "X3Nob3cYByABKAsyIC5wcm90b19vYmplY3QuVXNlckJhc2VTaW1wbGVTaG93" + "IqgBChhVc2VyUmVhZHlFbnRlckJhdHRsZUluZm8SDAoEY2FtcBgBIAEoBRI/" + "ChV1c2VyX2Jhc2Vfc2ltcGxlX3Nob3cYAiABKAsyIC5wcm90b19vYmplY3Qu" + "VXNlckJhc2VTaW1wbGVTaG93Ej0KFHVzZXJfdHJvb3Bfc2hvd19iYXNlGAMg" + "ASgLMh8ucHJvdG9fb2JqZWN0LlVzZXJUcm9vcFNob3dCYXNlQhdaFXB4L3By" + "b3RvL3Byb3RvX29iamVjdGIGcHJvdG8z"), new FileDescriptor[2]
		{
			UserReflection.Descriptor,
			TroopReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(UserBpBattleShowInfo), UserBpBattleShowInfo.Parser, new string[4] { "Index", "PickRoleId", "IsAi", "UserBaseSimpleShow" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserReadyEnterBattleInfo), UserReadyEnterBattleInfo.Parser, new string[3] { "Camp", "UserBaseSimpleShow", "UserTroopShowBase" }, null, null, null)
		}));
	}
}
