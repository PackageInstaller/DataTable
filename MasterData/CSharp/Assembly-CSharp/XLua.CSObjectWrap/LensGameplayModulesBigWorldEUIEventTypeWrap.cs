using System;
using Lens.Gameplay.Modules.BigWorld;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldEUIEventTypeWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Utils.BeginObjectRegister(typeof(EUIEventType), L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeof(EUIEventType), L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeof(EUIEventType), L, null, 19, 0, 0);
		Utils.RegisterObject(L, translator, -4, "SwitchEnergyChange", EUIEventType.SwitchEnergyChange);
		Utils.RegisterObject(L, translator, -4, "SwitchCD", EUIEventType.SwitchCD);
		Utils.RegisterObject(L, translator, -4, "UnderControlWarning", EUIEventType.UnderControlWarning);
		Utils.RegisterObject(L, translator, -4, "EntityAvatarChange", EUIEventType.EntityAvatarChange);
		Utils.RegisterObject(L, translator, -4, "SkillNotice", EUIEventType.SkillNotice);
		Utils.RegisterObject(L, translator, -4, "WeakBreakNotice", EUIEventType.WeakBreakNotice);
		Utils.RegisterObject(L, translator, -4, "ChangePetPuzzleActive", EUIEventType.ChangePetPuzzleActive);
		Utils.RegisterObject(L, translator, -4, "PetPuzzleSkillOver", EUIEventType.PetPuzzleSkillOver);
		Utils.RegisterObject(L, translator, -4, "CameraLookAtNotice", EUIEventType.CameraLookAtNotice);
		Utils.RegisterObject(L, translator, -4, "AttackAlertNotice", EUIEventType.AttackAlertNotice);
		Utils.RegisterObject(L, translator, -4, "PetCatchNotice", EUIEventType.PetCatchNotice);
		Utils.RegisterObject(L, translator, -4, "MultiSkillNotice", EUIEventType.MultiSkillNotice);
		Utils.RegisterObject(L, translator, -4, "SkillStopNotice", EUIEventType.SkillStopNotice);
		Utils.RegisterObject(L, translator, -4, "SkillEventNotice", EUIEventType.SkillEventNotice);
		Utils.RegisterObject(L, translator, -4, "KiBoVersusCostChange", EUIEventType.KiBoVersusCostChange);
		Utils.RegisterObject(L, translator, -4, "SwitchSkillNotice", EUIEventType.SwitchSkillNotice);
		Utils.RegisterObject(L, translator, -4, "Countermeasures", EUIEventType.Countermeasures);
		Utils.RegisterObject(L, translator, -4, "FightStateChange", EUIEventType.FightStateChange);
		Utils.RegisterFunc(L, -4, "__CastFrom", __CastFrom);
		Utils.EndClassRegister(typeof(EUIEventType), L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CastFrom(IntPtr L)
	{
		ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
		LuaTypes luaTypes = LuaRef.lua_type(L, 1);
		switch (luaTypes)
		{
		case LuaTypes.LUA_TNUMBER:
			objectTranslator.PushLensGameplayModulesBigWorldEUIEventType(L, (EUIEventType)LuaRef.xlua_tointeger(L, 1));
			break;
		case LuaTypes.LUA_TSTRING:
			if (Lua.xlua_is_eq_str(L, 1, "SwitchEnergyChange"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEUIEventType(L, EUIEventType.SwitchEnergyChange);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "SwitchCD"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEUIEventType(L, EUIEventType.SwitchCD);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "UnderControlWarning"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEUIEventType(L, EUIEventType.UnderControlWarning);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "EntityAvatarChange"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEUIEventType(L, EUIEventType.EntityAvatarChange);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "SkillNotice"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEUIEventType(L, EUIEventType.SkillNotice);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "WeakBreakNotice"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEUIEventType(L, EUIEventType.WeakBreakNotice);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "ChangePetPuzzleActive"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEUIEventType(L, EUIEventType.ChangePetPuzzleActive);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "PetPuzzleSkillOver"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEUIEventType(L, EUIEventType.PetPuzzleSkillOver);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "CameraLookAtNotice"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEUIEventType(L, EUIEventType.CameraLookAtNotice);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "AttackAlertNotice"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEUIEventType(L, EUIEventType.AttackAlertNotice);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "PetCatchNotice"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEUIEventType(L, EUIEventType.PetCatchNotice);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "MultiSkillNotice"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEUIEventType(L, EUIEventType.MultiSkillNotice);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "SkillStopNotice"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEUIEventType(L, EUIEventType.SkillStopNotice);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "SkillEventNotice"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEUIEventType(L, EUIEventType.SkillEventNotice);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "KiBoVersusCostChange"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEUIEventType(L, EUIEventType.KiBoVersusCostChange);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "SwitchSkillNotice"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEUIEventType(L, EUIEventType.SwitchSkillNotice);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "Countermeasures"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEUIEventType(L, EUIEventType.Countermeasures);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "FightStateChange"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEUIEventType(L, EUIEventType.FightStateChange);
				break;
			}
			return Lua.luaL_error(L, "invalid string for Lens.Gameplay.Modules.BigWorld.EUIEventType!");
		default:
			return Lua.luaL_error(L, "invalid lua type for Lens.Gameplay.Modules.BigWorld.EUIEventType! Expect number or string, got + " + luaTypes);
		}
		return 1;
	}
}
