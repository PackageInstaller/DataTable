using System;
using System.Threading;
using Azur.Gameplay.PlayerModule;
using Cysharp.Threading.Tasks;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.BigWorld;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayPlayerModuleAvatarManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(AvatarManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 7, 0, 0);
		Utils.RegisterFunc(L, -3, "GetSelfData", _m_GetSelfData);
		Utils.RegisterFunc(L, -3, "GetOtherData", _m_GetOtherData);
		Utils.RegisterFunc(L, -3, "GetDefaultData", _m_GetDefaultData);
		Utils.RegisterFunc(L, -3, "SetAvatar", _m_SetAvatar);
		Utils.RegisterFunc(L, -3, "SetAvatarUIPreviewWithLoadStateNames", _m_SetAvatarUIPreviewWithLoadStateNames);
		Utils.RegisterFunc(L, -3, "SetAvatarWithoutClothes", _m_SetAvatarWithoutClothes);
		Utils.RegisterFunc(L, -3, "ReleaseAvatarController", _m_ReleaseAvatarController);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 9, 2, 2);
		Utils.RegisterFunc(L, -4, "ColorStringToInt", _m_ColorStringToInt_xlua_st_);
		Utils.RegisterFunc(L, -4, "ColorIntToString", _m_ColorIntToString_xlua_st_);
		Utils.RegisterFunc(L, -4, "RGBToInt", _m_RGBToInt_xlua_st_);
		Utils.RegisterFunc(L, -4, "IntToRGB", _m_IntToRGB_xlua_st_);
		Utils.RegisterFunc(L, -4, "SilkIntToFloat", _m_SilkIntToFloat_xlua_st_);
		Utils.RegisterFunc(L, -4, "SilkFloatToInt", _m_SilkFloatToInt_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetLowerBound", _m_GetLowerBound_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetUpperBound", _m_GetUpperBound_xlua_st_);
		Utils.RegisterFunc(L, -2, "MaxSilkVal", _g_get_MaxSilkVal);
		Utils.RegisterFunc(L, -2, "DefaultSilkVal", _g_get_DefaultSilkVal);
		Utils.RegisterFunc(L, -1, "MaxSilkVal", _s_set_MaxSilkVal);
		Utils.RegisterFunc(L, -1, "DefaultSilkVal", _s_set_DefaultSilkVal);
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
				AvatarManager o = new AvatarManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.AvatarManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSelfData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarData selfData = ((AvatarManager)objectTranslator.FastGetCSObj(L, 1)).GetSelfData();
			objectTranslator.Push(L, selfData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetOtherData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarManager avatarManager = (AvatarManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isint64(L, 2)) && objectTranslator.Assignable<CancellationToken>(L, 3))
			{
				long playerId = LuaRef.lua_toint64(L, 2);
				objectTranslator.Get(L, 3, out CancellationToken v);
				UniTask<AvatarData> otherData = avatarManager.GetOtherData(playerId, v);
				objectTranslator.Push(L, otherData);
				return 1;
			}
			if (num == 4 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isint64(L, 2)) && objectTranslator.Assignable<Action<AvatarData>>(L, 3) && objectTranslator.Assignable<CancellationToken>(L, 4))
			{
				long playerId2 = LuaRef.lua_toint64(L, 2);
				Action<AvatarData> callback = objectTranslator.GetDelegate<Action<AvatarData>>(L, 3);
				objectTranslator.Get(L, 4, out CancellationToken v2);
				avatarManager.GetOtherData(playerId2, callback, v2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.AvatarManager.GetOtherData!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDefaultData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarManager avatarManager = (AvatarManager)objectTranslator.FastGetCSObj(L, 1);
			int sex = LuaRef.xlua_tointeger(L, 2);
			AvatarData defaultData = avatarManager.GetDefaultData(sex);
			objectTranslator.Push(L, defaultData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAvatar(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarManager avatarManager = (AvatarManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && objectTranslator.Assignable<IModel>(L, 2) && objectTranslator.Assignable<AvatarData>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<AnimatorControllerType>(L, 5))
			{
				IModel model = (IModel)objectTranslator.GetObject(L, 2, typeof(IModel));
				AvatarData avatarData = (AvatarData)objectTranslator.GetObject(L, 3, typeof(AvatarData));
				int heroConfigId = LuaRef.xlua_tointeger(L, 4);
				objectTranslator.Get(L, 5, out AnimatorControllerType v);
				AvatarController o = avatarManager.SetAvatar(model, avatarData, heroConfigId, v);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<IModel>(L, 2) && objectTranslator.Assignable<AvatarData>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				IModel model2 = (IModel)objectTranslator.GetObject(L, 2, typeof(IModel));
				AvatarData avatarData2 = (AvatarData)objectTranslator.GetObject(L, 3, typeof(AvatarData));
				int heroConfigId2 = LuaRef.xlua_tointeger(L, 4);
				AvatarController o2 = avatarManager.SetAvatar(model2, avatarData2, heroConfigId2);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 5 && objectTranslator.Assignable<BiologyAvatar>(L, 2) && objectTranslator.Assignable<AvatarData>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<AnimatorControllerType>(L, 5))
			{
				BiologyAvatar biologyAvatar = (BiologyAvatar)objectTranslator.GetObject(L, 2, typeof(BiologyAvatar));
				AvatarData avatarData3 = (AvatarData)objectTranslator.GetObject(L, 3, typeof(AvatarData));
				int heroConfigId3 = LuaRef.xlua_tointeger(L, 4);
				objectTranslator.Get(L, 5, out AnimatorControllerType v2);
				AvatarController o3 = avatarManager.SetAvatar(biologyAvatar, avatarData3, heroConfigId3, v2);
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<BiologyAvatar>(L, 2) && objectTranslator.Assignable<AvatarData>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				BiologyAvatar biologyAvatar2 = (BiologyAvatar)objectTranslator.GetObject(L, 2, typeof(BiologyAvatar));
				AvatarData avatarData4 = (AvatarData)objectTranslator.GetObject(L, 3, typeof(AvatarData));
				int heroConfigId4 = LuaRef.xlua_tointeger(L, 4);
				AvatarController o4 = avatarManager.SetAvatar(biologyAvatar2, avatarData4, heroConfigId4);
				objectTranslator.Push(L, o4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.AvatarManager.SetAvatar!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAvatarUIPreviewWithLoadStateNames(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarManager avatarManager = (AvatarManager)objectTranslator.FastGetCSObj(L, 1);
			IModel model = (IModel)objectTranslator.GetObject(L, 2, typeof(IModel));
			AvatarData avatarData = (AvatarData)objectTranslator.GetObject(L, 3, typeof(AvatarData));
			int heroConfigId = LuaRef.xlua_tointeger(L, 4);
			string[] loadStateNames = (string[])objectTranslator.GetObject(L, 5, typeof(string[]));
			AvatarController o = avatarManager.SetAvatarUIPreviewWithLoadStateNames(model, avatarData, heroConfigId, loadStateNames);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAvatarWithoutClothes(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarManager avatarManager = (AvatarManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && objectTranslator.Assignable<IModel>(L, 2) && objectTranslator.Assignable<AvatarData>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<AnimatorControllerType>(L, 5))
			{
				IModel model = (IModel)objectTranslator.GetObject(L, 2, typeof(IModel));
				AvatarData avatarData = (AvatarData)objectTranslator.GetObject(L, 3, typeof(AvatarData));
				int heroConfigId = LuaRef.xlua_tointeger(L, 4);
				objectTranslator.Get(L, 5, out AnimatorControllerType v);
				AvatarController o = avatarManager.SetAvatarWithoutClothes(model, avatarData, heroConfigId, v);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<IModel>(L, 2) && objectTranslator.Assignable<AvatarData>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				IModel model2 = (IModel)objectTranslator.GetObject(L, 2, typeof(IModel));
				AvatarData avatarData2 = (AvatarData)objectTranslator.GetObject(L, 3, typeof(AvatarData));
				int heroConfigId2 = LuaRef.xlua_tointeger(L, 4);
				AvatarController o2 = avatarManager.SetAvatarWithoutClothes(model2, avatarData2, heroConfigId2);
				objectTranslator.Push(L, o2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.AvatarManager.SetAvatarWithoutClothes!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReleaseAvatarController(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarManager avatarManager = (AvatarManager)objectTranslator.FastGetCSObj(L, 1);
			AvatarController ctrl = (AvatarController)objectTranslator.GetObject(L, 2, typeof(AvatarController));
			avatarManager.ReleaseAvatarController(ctrl);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ColorStringToInt_xlua_st_(IntPtr L)
	{
		try
		{
			int value = AvatarManager.ColorStringToInt(Lua.lua_tostring(L, 1));
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ColorIntToString_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				int colorInt = LuaRef.xlua_tointeger(L, 1);
				bool includeHashPrefix = LuaRef.lua_toboolean(L, 2);
				string str = AvatarManager.ColorIntToString(colorInt, includeHashPrefix);
				Lua.lua_pushstring(L, str);
				return 1;
			}
			if (num == 1 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1))
			{
				string str2 = AvatarManager.ColorIntToString(LuaRef.xlua_tointeger(L, 1));
				Lua.lua_pushstring(L, str2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.AvatarManager.ColorIntToString!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RGBToInt_xlua_st_(IntPtr L)
	{
		try
		{
			byte r = (byte)LuaRef.xlua_tointeger(L, 1);
			byte g = (byte)LuaRef.xlua_tointeger(L, 2);
			byte b = (byte)LuaRef.xlua_tointeger(L, 3);
			int value = AvatarManager.RGBToInt(r, g, b);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IntToRGB_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			(byte, byte, byte) tuple = AvatarManager.IntToRGB(LuaRef.xlua_tointeger(L, 1));
			objectTranslator.Push(L, tuple);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SilkIntToFloat_xlua_st_(IntPtr L)
	{
		try
		{
			float num = AvatarManager.SilkIntToFloat(LuaRef.xlua_tointeger(L, 1));
			LuaRef.lua_pushnumber(L, num);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SilkFloatToInt_xlua_st_(IntPtr L)
	{
		try
		{
			int value = AvatarManager.SilkFloatToInt((float)LuaRef.lua_tonumber(L, 1));
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLowerBound_xlua_st_(IntPtr L)
	{
		try
		{
			float lowerBound = AvatarManager.GetLowerBound();
			LuaRef.lua_pushnumber(L, lowerBound);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetUpperBound_xlua_st_(IntPtr L)
	{
		try
		{
			float upperBound = AvatarManager.GetUpperBound();
			LuaRef.lua_pushnumber(L, upperBound);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_MaxSilkVal(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, AvatarManager.MaxSilkVal);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DefaultSilkVal(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, AvatarManager.DefaultSilkVal);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_MaxSilkVal(IntPtr L)
	{
		try
		{
			AvatarManager.MaxSilkVal = (float)LuaRef.lua_tonumber(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_DefaultSilkVal(IntPtr L)
	{
		try
		{
			AvatarManager.DefaultSilkVal = LuaRef.xlua_tointeger(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
