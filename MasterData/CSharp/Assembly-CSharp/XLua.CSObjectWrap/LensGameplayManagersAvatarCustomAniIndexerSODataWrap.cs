using System;
using Azur.Core.MMap;
using Lens.Gameplay.Managers.Avatar;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayManagersAvatarCustomAniIndexerSODataWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(CustomAniIndexerSOData);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 7, 0, 0);
		Utils.RegisterFunc(L, -3, "FromSource", _m_FromSource);
		Utils.RegisterFunc(L, -3, "CalculateBytesLength", _m_CalculateBytesLength);
		Utils.RegisterFunc(L, -3, "ToBytes", _m_ToBytes);
		Utils.RegisterFunc(L, -3, "FromBytes", _m_FromBytes);
		Utils.RegisterFunc(L, -3, "GetBaseAniClipPath", _m_GetBaseAniClipPath);
		Utils.RegisterFunc(L, -3, "GetAniClipPath", _m_GetAniClipPath);
		Utils.RegisterFunc(L, -3, "GetFaceAniClipPath", _m_GetFaceAniClipPath);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 1, 0);
		Utils.RegisterFunc(L, -2, "Instance", _g_get_Instance);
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
				CustomAniIndexerSOData o = new CustomAniIndexerSOData();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.Avatar.CustomAniIndexerSOData constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FromSource(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CustomAniIndexerSOData customAniIndexerSOData = (CustomAniIndexerSOData)objectTranslator.FastGetCSObj(L, 1);
			object sourceObj = objectTranslator.GetObject(L, 2, typeof(object));
			customAniIndexerSOData.FromSource(sourceObj);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CalculateBytesLength(IntPtr L)
	{
		try
		{
			int value = ((CustomAniIndexerSOData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateBytesLength();
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ToBytes(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CustomAniIndexerSOData customAniIndexerSOData = (CustomAniIndexerSOData)objectTranslator.FastGetCSObj(L, 1);
			IMemoryWriter writer = (IMemoryWriter)objectTranslator.GetObject(L, 2, typeof(IMemoryWriter));
			customAniIndexerSOData.ToBytes(writer);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FromBytes(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CustomAniIndexerSOData customAniIndexerSOData = (CustomAniIndexerSOData)objectTranslator.FastGetCSObj(L, 1);
			IMemoryReader reader = (IMemoryReader)objectTranslator.GetObject(L, 2, typeof(IMemoryReader));
			customAniIndexerSOData.FromBytes(reader);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBaseAniClipPath(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CustomAniIndexerSOData customAniIndexerSOData = (CustomAniIndexerSOData)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<VString>(L, 2))
			{
				objectTranslator.Get(L, 2, out VString v);
				VString baseAniClipPath = customAniIndexerSOData.GetBaseAniClipPath(v);
				objectTranslator.Push(L, baseAniClipPath);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string fullAniName = Lua.lua_tostring(L, 2);
				string baseAniClipPath2 = customAniIndexerSOData.GetBaseAniClipPath(fullAniName);
				Lua.lua_pushstring(L, baseAniClipPath2);
				return 1;
			}
			if (num == 5 && objectTranslator.Assignable<VString>(L, 2) && objectTranslator.Assignable<VString>(L, 3) && objectTranslator.Assignable<VString>(L, 4) && objectTranslator.Assignable<VString>(L, 5))
			{
				objectTranslator.Get(L, 2, out VString v2);
				objectTranslator.Get(L, 3, out VString v3);
				objectTranslator.Get(L, 4, out VString v4);
				objectTranslator.Get(L, 5, out VString v5);
				VString baseAniClipPath3 = customAniIndexerSOData.GetBaseAniClipPath(v2, v3, v4, v5);
				objectTranslator.Push(L, baseAniClipPath3);
				return 1;
			}
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 5) || LuaRef.lua_type(L, 5) == LuaTypes.LUA_TSTRING))
			{
				string raceType = Lua.lua_tostring(L, 2);
				string matchNum = Lua.lua_tostring(L, 3);
				string aniName = Lua.lua_tostring(L, 4);
				string suffix = Lua.lua_tostring(L, 5);
				string baseAniClipPath4 = customAniIndexerSOData.GetBaseAniClipPath(raceType, matchNum, aniName, suffix);
				Lua.lua_pushstring(L, baseAniClipPath4);
				return 1;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TSTRING))
			{
				string raceType2 = Lua.lua_tostring(L, 2);
				string matchNum2 = Lua.lua_tostring(L, 3);
				string aniName2 = Lua.lua_tostring(L, 4);
				string baseAniClipPath5 = customAniIndexerSOData.GetBaseAniClipPath(raceType2, matchNum2, aniName2);
				Lua.lua_pushstring(L, baseAniClipPath5);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.Avatar.CustomAniIndexerSOData.GetBaseAniClipPath!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAniClipPath(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CustomAniIndexerSOData customAniIndexerSOData = (CustomAniIndexerSOData)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<VString>(L, 2))
			{
				objectTranslator.Get(L, 2, out VString v);
				VString aniClipPath = customAniIndexerSOData.GetAniClipPath(v);
				objectTranslator.Push(L, aniClipPath);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string fullAniName = Lua.lua_tostring(L, 2);
				string aniClipPath2 = customAniIndexerSOData.GetAniClipPath(fullAniName);
				Lua.lua_pushstring(L, aniClipPath2);
				return 1;
			}
			if (num == 6 && objectTranslator.Assignable<VString>(L, 2) && objectTranslator.Assignable<VString>(L, 3) && objectTranslator.Assignable<VString>(L, 4) && objectTranslator.Assignable<VString>(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6))
			{
				objectTranslator.Get(L, 2, out VString v2);
				objectTranslator.Get(L, 3, out VString v3);
				objectTranslator.Get(L, 4, out VString v4);
				objectTranslator.Get(L, 5, out VString v5);
				bool ignoreCase = LuaRef.lua_toboolean(L, 6);
				VString aniClipPath3 = customAniIndexerSOData.GetAniClipPath(v2, v3, v4, v5, ignoreCase);
				objectTranslator.Push(L, aniClipPath3);
				return 1;
			}
			if (num == 5 && objectTranslator.Assignable<VString>(L, 2) && objectTranslator.Assignable<VString>(L, 3) && objectTranslator.Assignable<VString>(L, 4) && objectTranslator.Assignable<VString>(L, 5))
			{
				objectTranslator.Get(L, 2, out VString v6);
				objectTranslator.Get(L, 3, out VString v7);
				objectTranslator.Get(L, 4, out VString v8);
				objectTranslator.Get(L, 5, out VString v9);
				VString aniClipPath4 = customAniIndexerSOData.GetAniClipPath(v6, v7, v8, v9);
				objectTranslator.Push(L, aniClipPath4);
				return 1;
			}
			if (num == 6 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 5) || LuaRef.lua_type(L, 5) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6))
			{
				string raceType = Lua.lua_tostring(L, 2);
				string matchNum = Lua.lua_tostring(L, 3);
				string aniName = Lua.lua_tostring(L, 4);
				string suffix = Lua.lua_tostring(L, 5);
				bool ignoreCase2 = LuaRef.lua_toboolean(L, 6);
				string aniClipPath5 = customAniIndexerSOData.GetAniClipPath(raceType, matchNum, aniName, suffix, ignoreCase2);
				Lua.lua_pushstring(L, aniClipPath5);
				return 1;
			}
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 5) || LuaRef.lua_type(L, 5) == LuaTypes.LUA_TSTRING))
			{
				string raceType2 = Lua.lua_tostring(L, 2);
				string matchNum2 = Lua.lua_tostring(L, 3);
				string aniName2 = Lua.lua_tostring(L, 4);
				string suffix2 = Lua.lua_tostring(L, 5);
				string aniClipPath6 = customAniIndexerSOData.GetAniClipPath(raceType2, matchNum2, aniName2, suffix2);
				Lua.lua_pushstring(L, aniClipPath6);
				return 1;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TSTRING))
			{
				string raceType3 = Lua.lua_tostring(L, 2);
				string matchNum3 = Lua.lua_tostring(L, 3);
				string aniName3 = Lua.lua_tostring(L, 4);
				string aniClipPath7 = customAniIndexerSOData.GetAniClipPath(raceType3, matchNum3, aniName3);
				Lua.lua_pushstring(L, aniClipPath7);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.Avatar.CustomAniIndexerSOData.GetAniClipPath!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFaceAniClipPath(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CustomAniIndexerSOData customAniIndexerSOData = (CustomAniIndexerSOData)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<VString>(L, 2))
			{
				objectTranslator.Get(L, 2, out VString v);
				VString faceAniClipPath = customAniIndexerSOData.GetFaceAniClipPath(v);
				objectTranslator.Push(L, faceAniClipPath);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string fullAniName = Lua.lua_tostring(L, 2);
				string faceAniClipPath2 = customAniIndexerSOData.GetFaceAniClipPath(fullAniName);
				Lua.lua_pushstring(L, faceAniClipPath2);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<VString>(L, 2) && objectTranslator.Assignable<VString>(L, 3) && objectTranslator.Assignable<VString>(L, 4))
			{
				objectTranslator.Get(L, 2, out VString v2);
				objectTranslator.Get(L, 3, out VString v3);
				objectTranslator.Get(L, 4, out VString v4);
				VString faceAniClipPath3 = customAniIndexerSOData.GetFaceAniClipPath(v2, v3, v4);
				objectTranslator.Push(L, faceAniClipPath3);
				return 1;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TSTRING))
			{
				string raceType = Lua.lua_tostring(L, 2);
				string matchNum = Lua.lua_tostring(L, 3);
				string aniName = Lua.lua_tostring(L, 4);
				string faceAniClipPath4 = customAniIndexerSOData.GetFaceAniClipPath(raceType, matchNum, aniName);
				Lua.lua_pushstring(L, faceAniClipPath4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.Avatar.CustomAniIndexerSOData.GetFaceAniClipPath!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Instance(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, CustomAniIndexerSOData.Instance);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
