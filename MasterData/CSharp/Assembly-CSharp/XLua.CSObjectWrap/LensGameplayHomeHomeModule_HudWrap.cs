using System;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur.WorldHud;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayHomeHomeModule_HudWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(HomeModule_Hud);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 10, 0, 0);
		Utils.RegisterFunc(L, -3, "OnHomeBuildingUpgradeConditionComplete", _m_OnHomeBuildingUpgradeConditionComplete);
		Utils.RegisterFunc(L, -3, "ShowOrHideAllHomeBuildingHud", _m_ShowOrHideAllHomeBuildingHud);
		Utils.RegisterFunc(L, -3, "OnRegisterHud", _m_OnRegisterHud);
		Utils.RegisterFunc(L, -3, "OnRegisterPetCaressFavorUpHud", _m_OnRegisterPetCaressFavorUpHud);
		Utils.RegisterFunc(L, -3, "RefreshPetEatHud", _m_RefreshPetEatHud);
		Utils.RegisterFunc(L, -3, "RemoveHomePetEat", _m_RemoveHomePetEat);
		Utils.RegisterFunc(L, -3, "SetHomePetEatVisible", _m_SetHomePetEatVisible);
		Utils.RegisterFunc(L, -3, "OnRegisterPetSatietyHud", _m_OnRegisterPetSatietyHud);
		Utils.RegisterFunc(L, -3, "OnUnRegisterHud", _m_OnUnRegisterHud);
		Utils.RegisterFunc(L, -3, "OnHadHudUuid", _m_OnHadHudUuid);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (LuaRef.lua_gettop(L) == 1)
			{
				HomeModule_Hud o = new HomeModule_Hud();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeModule_Hud constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnHomeBuildingUpgradeConditionComplete(IntPtr L)
	{
		try
		{
			HomeModule_Hud homeModule_Hud = (HomeModule_Hud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int buildingId = LuaRef.xlua_tointeger(L, 2);
			homeModule_Hud.OnHomeBuildingUpgradeConditionComplete(buildingId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowOrHideAllHomeBuildingHud(IntPtr L)
	{
		try
		{
			HomeModule_Hud homeModule_Hud = (HomeModule_Hud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool isShow = LuaRef.lua_toboolean(L, 2);
			homeModule_Hud.ShowOrHideAllHomeBuildingHud(isShow);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnRegisterHud(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Hud homeModule_Hud = (HomeModule_Hud)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out AttachInfo v);
			objectTranslator.Get(L, 3, out WorldHudDefine.EWorldHudType v2);
			CommonToken userToken = (CommonToken)objectTranslator.GetObject(L, 4, typeof(CommonToken));
			int value = homeModule_Hud.OnRegisterHud(v, v2, userToken);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnRegisterPetCaressFavorUpHud(IntPtr L)
	{
		try
		{
			HomeModule_Hud homeModule_Hud = (HomeModule_Hud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong petGuid = LuaRef.lua_touint64(L, 2);
			uint favorUp = LuaRef.xlua_touint(L, 3);
			homeModule_Hud.OnRegisterPetCaressFavorUpHud(petGuid, favorUp);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshPetEatHud(IntPtr L)
	{
		try
		{
			HomeModule_Hud homeModule_Hud = (HomeModule_Hud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong petGuid = LuaRef.lua_touint64(L, 2);
			string icon = Lua.lua_tostring(L, 3);
			string text = Lua.lua_tostring(L, 4);
			homeModule_Hud.RefreshPetEatHud(petGuid, icon, text);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveHomePetEat(IntPtr L)
	{
		try
		{
			HomeModule_Hud homeModule_Hud = (HomeModule_Hud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong petGuid = LuaRef.lua_touint64(L, 2);
			homeModule_Hud.RemoveHomePetEat(petGuid);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetHomePetEatVisible(IntPtr L)
	{
		try
		{
			HomeModule_Hud homeModule_Hud = (HomeModule_Hud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong petGuid = LuaRef.lua_touint64(L, 2);
			bool visible = LuaRef.lua_toboolean(L, 3);
			homeModule_Hud.SetHomePetEatVisible(petGuid, visible);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnRegisterPetSatietyHud(IntPtr L)
	{
		try
		{
			HomeModule_Hud homeModule_Hud = (HomeModule_Hud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong petGuid = LuaRef.lua_touint64(L, 2);
			uint satiety = LuaRef.xlua_touint(L, 3);
			homeModule_Hud.OnRegisterPetSatietyHud(petGuid, satiety);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnUnRegisterHud(IntPtr L)
	{
		try
		{
			HomeModule_Hud homeModule_Hud = (HomeModule_Hud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int uuid = LuaRef.xlua_tointeger(L, 2);
				bool usePool = LuaRef.lua_toboolean(L, 3);
				homeModule_Hud.OnUnRegisterHud(uuid, usePool);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int uuid2 = LuaRef.xlua_tointeger(L, 2);
				homeModule_Hud.OnUnRegisterHud(uuid2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeModule_Hud.OnUnRegisterHud!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnHadHudUuid(IntPtr L)
	{
		try
		{
			HomeModule_Hud homeModule_Hud = (HomeModule_Hud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int uuid = LuaRef.xlua_tointeger(L, 2);
			bool value = homeModule_Hud.OnHadHudUuid(uuid);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
