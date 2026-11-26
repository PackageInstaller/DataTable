using System;
using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.UI;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIModStoreWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(ModStore);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 16, 2, 2);
		Utils.RegisterFunc(L, -3, "SyncPlayerPresetWardrobeInfos", _m_SyncPlayerPresetWardrobeInfos);
		Utils.RegisterFunc(L, -3, "SyncPlayerPresetClothesInfos", _m_SyncPlayerPresetClothesInfos);
		Utils.RegisterFunc(L, -3, "ReqUploadPresetWardrobeInfo", _m_ReqUploadPresetWardrobeInfo);
		Utils.RegisterFunc(L, -3, "ReqUploadPresetClothesInfo", _m_ReqUploadPresetClothesInfo);
		Utils.RegisterFunc(L, -3, "ReqUpdatePlayerWardrobeData", _m_ReqUpdatePlayerWardrobeData);
		Utils.RegisterFunc(L, -3, "GetHeadTexFilePath", _m_GetHeadTexFilePath);
		Utils.RegisterFunc(L, -3, "GetCaptureInfo", _m_GetCaptureInfo);
		Utils.RegisterFunc(L, -3, "GetNewWardrobeInfo", _m_GetNewWardrobeInfo);
		Utils.RegisterFunc(L, -3, "SetPresetWardrobeInfos", _m_SetPresetWardrobeInfos);
		Utils.RegisterFunc(L, -3, "GetPresetWardrobeInfosBySex", _m_GetPresetWardrobeInfosBySex);
		Utils.RegisterFunc(L, -3, "GetFirstEmptyPresetIdBySex", _m_GetFirstEmptyPresetIdBySex);
		Utils.RegisterFunc(L, -3, "SetPresetClothesInfos", _m_SetPresetClothesInfos);
		Utils.RegisterFunc(L, -3, "GetPresetClothesInfosBySex", _m_GetPresetClothesInfosBySex);
		Utils.RegisterFunc(L, -3, "ClearCache", _m_ClearCache);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "Clear", _m_Clear);
		Utils.RegisterFunc(L, -2, "fPresetWardrobeInfos", _g_get_fPresetWardrobeInfos);
		Utils.RegisterFunc(L, -2, "mresetWardrobeInfos", _g_get_mresetWardrobeInfos);
		Utils.RegisterFunc(L, -1, "fPresetWardrobeInfos", _s_set_fPresetWardrobeInfos);
		Utils.RegisterFunc(L, -1, "mresetWardrobeInfos", _s_set_mresetWardrobeInfos);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 3, 0, 0);
		Utils.RegisterFunc(L, -4, "TrySendStatisticPointRoleFaceRcmd", _m_TrySendStatisticPointRoleFaceRcmd_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPresetColorStrs", _m_GetPresetColorStrs_xlua_st_);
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
				ModStore o = new ModStore();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.ModStore constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncPlayerPresetWardrobeInfos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModStore modStore = (ModStore)objectTranslator.FastGetCSObj(L, 1);
			int errCode = LuaRef.xlua_tointeger(L, 2);
			PresetWardrobeInfo wInfo = (PresetWardrobeInfo)objectTranslator.GetObject(L, 3, typeof(PresetWardrobeInfo));
			modStore.SyncPlayerPresetWardrobeInfos(errCode, wInfo);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncPlayerPresetClothesInfos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModStore modStore = (ModStore)objectTranslator.FastGetCSObj(L, 1);
			int errCode = LuaRef.xlua_tointeger(L, 2);
			PresetClothesInfo cInfo = (PresetClothesInfo)objectTranslator.GetObject(L, 3, typeof(PresetClothesInfo));
			modStore.SyncPlayerPresetClothesInfos(errCode, cInfo);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqUploadPresetWardrobeInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModStore modStore = (ModStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<WardrobeInfo>(L, 2) && objectTranslator.Assignable<Action<int>>(L, 3))
			{
				WardrobeInfo wInfo = (WardrobeInfo)objectTranslator.GetObject(L, 2, typeof(WardrobeInfo));
				Action<int> callback = objectTranslator.GetDelegate<Action<int>>(L, 3);
				modStore.ReqUploadPresetWardrobeInfo(wInfo, callback);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<WardrobeInfo>(L, 2))
			{
				WardrobeInfo wInfo2 = (WardrobeInfo)objectTranslator.GetObject(L, 2, typeof(WardrobeInfo));
				modStore.ReqUploadPresetWardrobeInfo(wInfo2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.ModStore.ReqUploadPresetWardrobeInfo!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqUploadPresetClothesInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModStore modStore = (ModStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<ClothesInfo>(L, 2) && objectTranslator.Assignable<Action<int>>(L, 3))
			{
				ClothesInfo cInfo = (ClothesInfo)objectTranslator.GetObject(L, 2, typeof(ClothesInfo));
				Action<int> callback = objectTranslator.GetDelegate<Action<int>>(L, 3);
				modStore.ReqUploadPresetClothesInfo(cInfo, callback);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<ClothesInfo>(L, 2))
			{
				ClothesInfo cInfo2 = (ClothesInfo)objectTranslator.GetObject(L, 2, typeof(ClothesInfo));
				modStore.ReqUploadPresetClothesInfo(cInfo2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.ModStore.ReqUploadPresetClothesInfo!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqUpdatePlayerWardrobeData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModStore modStore = (ModStore)objectTranslator.FastGetCSObj(L, 1);
			WardrobeInfo wInfo = (WardrobeInfo)objectTranslator.GetObject(L, 2, typeof(WardrobeInfo));
			Action<int, bool> callback = objectTranslator.GetDelegate<Action<int, bool>>(L, 3);
			modStore.ReqUpdatePlayerWardrobeData(wInfo, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHeadTexFilePath(IntPtr L)
	{
		try
		{
			ModStore modStore = (ModStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string name = Lua.lua_tostring(L, 2);
			string headTexFilePath = modStore.GetHeadTexFilePath(name);
			Lua.lua_pushstring(L, headTexFilePath);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCaptureInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModStore modStore = (ModStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && objectTranslator.Assignable<AvatarData>(L, 2) && objectTranslator.Assignable<Dictionary<string, string>>(L, 3) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				AvatarData avatarData = (AvatarData)objectTranslator.GetObject(L, 2, typeof(AvatarData));
				Dictionary<string, string> urlData = (Dictionary<string, string>)objectTranslator.GetObject(L, 3, typeof(Dictionary<string, string>));
				string presetUrl = Lua.lua_tostring(L, 4);
				int presetId = LuaRef.xlua_tointeger(L, 5);
				WardrobeInfo captureInfo = modStore.GetCaptureInfo(avatarData, urlData, presetUrl, presetId);
				objectTranslator.Push(L, captureInfo);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<AvatarData>(L, 2) && objectTranslator.Assignable<Dictionary<string, string>>(L, 3) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TSTRING))
			{
				AvatarData avatarData2 = (AvatarData)objectTranslator.GetObject(L, 2, typeof(AvatarData));
				Dictionary<string, string> urlData2 = (Dictionary<string, string>)objectTranslator.GetObject(L, 3, typeof(Dictionary<string, string>));
				string presetUrl2 = Lua.lua_tostring(L, 4);
				WardrobeInfo captureInfo2 = modStore.GetCaptureInfo(avatarData2, urlData2, presetUrl2);
				objectTranslator.Push(L, captureInfo2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.ModStore.GetCaptureInfo!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNewWardrobeInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModStore modStore = (ModStore)objectTranslator.FastGetCSObj(L, 1);
			WardrobeInfo oriWardrobeInfo = (WardrobeInfo)objectTranslator.GetObject(L, 2, typeof(WardrobeInfo));
			WardrobeInfo newWardrobeInfo = modStore.GetNewWardrobeInfo(oriWardrobeInfo);
			objectTranslator.Push(L, newWardrobeInfo);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TrySendStatisticPointRoleFaceRcmd_xlua_st_(IntPtr L)
	{
		try
		{
			ModStore.TrySendStatisticPointRoleFaceRcmd((AvatarData)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(AvatarData)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPresetWardrobeInfos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModStore modStore = (ModStore)objectTranslator.FastGetCSObj(L, 1);
			List<WardrobeInfo> presetWardrobeInfos = (List<WardrobeInfo>)objectTranslator.GetObject(L, 2, typeof(List<WardrobeInfo>));
			modStore.SetPresetWardrobeInfos(presetWardrobeInfos);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPresetWardrobeInfosBySex(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModStore modStore = (ModStore)objectTranslator.FastGetCSObj(L, 1);
			int sex = LuaRef.xlua_tointeger(L, 2);
			IReadOnlyDictionary<int, PlayerWardrobeData> presetWardrobeInfosBySex = modStore.GetPresetWardrobeInfosBySex(sex);
			objectTranslator.PushAny(L, presetWardrobeInfosBySex);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFirstEmptyPresetIdBySex(IntPtr L)
	{
		try
		{
			ModStore modStore = (ModStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int sex = LuaRef.xlua_tointeger(L, 2);
			int firstEmptyPresetIdBySex = modStore.GetFirstEmptyPresetIdBySex(sex);
			LuaRef.xlua_pushinteger(L, firstEmptyPresetIdBySex);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPresetClothesInfos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModStore modStore = (ModStore)objectTranslator.FastGetCSObj(L, 1);
			List<ClothesInfo> presetClothesInfos = (List<ClothesInfo>)objectTranslator.GetObject(L, 2, typeof(List<ClothesInfo>));
			modStore.SetPresetClothesInfos(presetClothesInfos);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPresetClothesInfosBySex(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModStore modStore = (ModStore)objectTranslator.FastGetCSObj(L, 1);
			int sex = LuaRef.xlua_tointeger(L, 2);
			int clothId = LuaRef.xlua_tointeger(L, 3);
			IReadOnlyDictionary<int, PresetClothColorData> presetClothesInfosBySex = modStore.GetPresetClothesInfosBySex(sex, clothId);
			objectTranslator.PushAny(L, presetClothesInfosBySex);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearCache(IntPtr L)
	{
		try
		{
			((ModStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearCache();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			((ModStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Initialize();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Clear(IntPtr L)
	{
		try
		{
			((ModStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPresetColorStrs_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int clothId = LuaRef.xlua_tointeger(L, 1);
			objectTranslator.Get(L, 2, out PresetClothColorData v);
			List<string> presetColorStrs = ModStore.GetPresetColorStrs(clothId, v);
			objectTranslator.Push(L, presetColorStrs);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fPresetWardrobeInfos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModStore modStore = (ModStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, modStore.fPresetWardrobeInfos);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mresetWardrobeInfos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModStore modStore = (ModStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, modStore.mresetWardrobeInfos);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_fPresetWardrobeInfos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((ModStore)objectTranslator.FastGetCSObj(L, 1)).fPresetWardrobeInfos = (Dictionary<int, PlayerWardrobeData>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, PlayerWardrobeData>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_mresetWardrobeInfos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((ModStore)objectTranslator.FastGetCSObj(L, 1)).mresetWardrobeInfos = (Dictionary<int, PlayerWardrobeData>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, PlayerWardrobeData>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
