using System;
using Lens.Gameplay.Modules.BigWorld;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldEL2CTypeWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Utils.BeginObjectRegister(typeof(EL2CType), L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeof(EL2CType), L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeof(EL2CType), L, null, 17, 0, 0);
		Utils.RegisterObject(L, translator, -4, "GetOnMount", EL2CType.GetOnMount);
		Utils.RegisterObject(L, translator, -4, "GetOffMount", EL2CType.GetOffMount);
		Utils.RegisterObject(L, translator, -4, "GetMountFly", EL2CType.GetMountFly);
		Utils.RegisterObject(L, translator, -4, "GetMountGlide", EL2CType.GetMountGlide);
		Utils.RegisterObject(L, translator, -4, "GetOffMountFly", EL2CType.GetOffMountFly);
		Utils.RegisterObject(L, translator, -4, "SwitchHero", EL2CType.SwitchHero);
		Utils.RegisterObject(L, translator, -4, "ChangeWeapon", EL2CType.ChangeWeapon);
		Utils.RegisterObject(L, translator, -4, "AddWeapon", EL2CType.AddWeapon);
		Utils.RegisterObject(L, translator, -4, "RemoveWeapon", EL2CType.RemoveWeapon);
		Utils.RegisterObject(L, translator, -4, "HeroInheritElementExecute", EL2CType.HeroInheritElementExecute);
		Utils.RegisterObject(L, translator, -4, "HeroInheritElementDispose", EL2CType.HeroInheritElementDispose);
		Utils.RegisterObject(L, translator, -4, "HeroInheritElementSetLayer", EL2CType.HeroInheritElementSetLayer);
		Utils.RegisterObject(L, translator, -4, "EnterStory", EL2CType.EnterStory);
		Utils.RegisterObject(L, translator, -4, "ExitStory", EL2CType.ExitStory);
		Utils.RegisterObject(L, translator, -4, "RefreshShopShowState", EL2CType.RefreshShopShowState);
		Utils.RegisterObject(L, translator, -4, "ResetResonanceRecord", EL2CType.ResetResonanceRecord);
		Utils.RegisterFunc(L, -4, "__CastFrom", __CastFrom);
		Utils.EndClassRegister(typeof(EL2CType), L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CastFrom(IntPtr L)
	{
		ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
		LuaTypes luaTypes = LuaRef.lua_type(L, 1);
		switch (luaTypes)
		{
		case LuaTypes.LUA_TNUMBER:
			objectTranslator.PushLensGameplayModulesBigWorldEL2CType(L, (EL2CType)LuaRef.xlua_tointeger(L, 1));
			break;
		case LuaTypes.LUA_TSTRING:
			if (Lua.xlua_is_eq_str(L, 1, "GetOnMount"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEL2CType(L, EL2CType.GetOnMount);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "GetOffMount"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEL2CType(L, EL2CType.GetOffMount);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "GetMountFly"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEL2CType(L, EL2CType.GetMountFly);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "GetMountGlide"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEL2CType(L, EL2CType.GetMountGlide);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "GetOffMountFly"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEL2CType(L, EL2CType.GetOffMountFly);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "SwitchHero"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEL2CType(L, EL2CType.SwitchHero);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "ChangeWeapon"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEL2CType(L, EL2CType.ChangeWeapon);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "AddWeapon"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEL2CType(L, EL2CType.AddWeapon);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "RemoveWeapon"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEL2CType(L, EL2CType.RemoveWeapon);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "HeroInheritElementExecute"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEL2CType(L, EL2CType.HeroInheritElementExecute);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "HeroInheritElementDispose"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEL2CType(L, EL2CType.HeroInheritElementDispose);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "HeroInheritElementSetLayer"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEL2CType(L, EL2CType.HeroInheritElementSetLayer);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "EnterStory"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEL2CType(L, EL2CType.EnterStory);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "ExitStory"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEL2CType(L, EL2CType.ExitStory);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "RefreshShopShowState"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEL2CType(L, EL2CType.RefreshShopShowState);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "ResetResonanceRecord"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEL2CType(L, EL2CType.ResetResonanceRecord);
				break;
			}
			return Lua.luaL_error(L, "invalid string for Lens.Gameplay.Modules.BigWorld.EL2CType!");
		default:
			return Lua.luaL_error(L, "invalid lua type for Lens.Gameplay.Modules.BigWorld.EL2CType! Expect number or string, got + " + luaTypes);
		}
		return 1;
	}
}
