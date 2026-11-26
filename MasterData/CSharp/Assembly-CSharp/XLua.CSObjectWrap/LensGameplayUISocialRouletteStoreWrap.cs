using System;
using System.Collections.Generic;
using Lens.Gameplay.UI;
using Protocal.Cs;
using UnityEngine.Events;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUISocialRouletteStoreWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(SocialRouletteStore);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 14, 0, 0);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "Clear", _m_Clear);
		Utils.RegisterFunc(L, -3, "GetBagDatasByType", _m_GetBagDatasByType);
		Utils.RegisterFunc(L, -3, "GetAllBagDatas", _m_GetAllBagDatas);
		Utils.RegisterFunc(L, -3, "GetSocialRouletteWheels", _m_GetSocialRouletteWheels);
		Utils.RegisterFunc(L, -3, "GetSocialRouletteWheelByIndex", _m_GetSocialRouletteWheelByIndex);
		Utils.RegisterFunc(L, -3, "IsOnSocialRouletteWheelById", _m_IsOnSocialRouletteWheelById);
		Utils.RegisterFunc(L, -3, "OnSocket_6580", _m_OnSocket_6580);
		Utils.RegisterFunc(L, -3, "OnSocket_6583", _m_OnSocket_6583);
		Utils.RegisterFunc(L, -3, "Req_UpdateEmotionsWheel", _m_Req_UpdateEmotionsWheel);
		Utils.RegisterFunc(L, -3, "Req_PlayEmotion", _m_Req_PlayEmotion);
		Utils.RegisterFunc(L, -3, "Res_PlayEmotion", _m_Res_PlayEmotion);
		Utils.RegisterFunc(L, -3, "SetCurrentIndex", _m_SetCurrentIndex);
		Utils.RegisterFunc(L, -3, "SetSocialRouletteData", _m_SetSocialRouletteData);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 4, 0, 0);
		Utils.RegisterFunc(L, -4, "GetReddotLocalRecord", _m_GetReddotLocalRecord_xlua_st_);
		Utils.RegisterObject(L, translator, -4, "maxCount", 8);
		Utils.RegisterObject(L, translator, -4, "initIndex", 1);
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
				SocialRouletteStore o = new SocialRouletteStore();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.SocialRouletteStore constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			((SocialRouletteStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Initialize();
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
			((SocialRouletteStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBagDatasByType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SocialRouletteStore socialRouletteStore = (SocialRouletteStore)objectTranslator.FastGetCSObj(L, 1);
			int type = LuaRef.xlua_tointeger(L, 2);
			List<SocialRouletteBagData> bagDatasByType = socialRouletteStore.GetBagDatasByType(type);
			objectTranslator.Push(L, bagDatasByType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllBagDatas(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<SocialRouletteBagData> allBagDatas = ((SocialRouletteStore)objectTranslator.FastGetCSObj(L, 1)).GetAllBagDatas();
			objectTranslator.Push(L, allBagDatas);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSocialRouletteWheels(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Dictionary<uint, SocialRouletteWheelData> socialRouletteWheels = ((SocialRouletteStore)objectTranslator.FastGetCSObj(L, 1)).GetSocialRouletteWheels();
			objectTranslator.Push(L, socialRouletteWheels);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSocialRouletteWheelByIndex(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SocialRouletteStore socialRouletteStore = (SocialRouletteStore)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			SocialRouletteWheelData socialRouletteWheelByIndex = socialRouletteStore.GetSocialRouletteWheelByIndex(index);
			objectTranslator.Push(L, socialRouletteWheelByIndex);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsOnSocialRouletteWheelById(IntPtr L)
	{
		try
		{
			SocialRouletteStore socialRouletteStore = (SocialRouletteStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint id = LuaRef.xlua_touint(L, 2);
			bool value = socialRouletteStore.IsOnSocialRouletteWheelById(id);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetReddotLocalRecord_xlua_st_(IntPtr L)
	{
		try
		{
			string reddotLocalRecord = SocialRouletteStore.GetReddotLocalRecord();
			Lua.lua_pushstring(L, reddotLocalRecord);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSocket_6580(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SocialRouletteStore socialRouletteStore = (SocialRouletteStore)objectTranslator.FastGetCSObj(L, 1);
			int errorCode = LuaRef.xlua_tointeger(L, 2);
			SCPlayerSocialEmoticonsSync rsp = (SCPlayerSocialEmoticonsSync)objectTranslator.GetObject(L, 3, typeof(SCPlayerSocialEmoticonsSync));
			socialRouletteStore.OnSocket_6580(errorCode, rsp);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSocket_6583(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SocialRouletteStore socialRouletteStore = (SocialRouletteStore)objectTranslator.FastGetCSObj(L, 1);
			int errorCode = LuaRef.xlua_tointeger(L, 2);
			SCNotifyEmoticon rsp = (SCNotifyEmoticon)objectTranslator.GetObject(L, 3, typeof(SCNotifyEmoticon));
			socialRouletteStore.OnSocket_6583(errorCode, rsp);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Req_UpdateEmotionsWheel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SocialRouletteStore socialRouletteStore = (SocialRouletteStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<UnityAction>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				UnityAction callback = objectTranslator.GetDelegate<UnityAction>(L, 2);
				bool deleteAll = LuaRef.lua_toboolean(L, 3);
				socialRouletteStore.Req_UpdateEmotionsWheel(callback, deleteAll);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<UnityAction>(L, 2))
			{
				UnityAction callback2 = objectTranslator.GetDelegate<UnityAction>(L, 2);
				socialRouletteStore.Req_UpdateEmotionsWheel(callback2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.SocialRouletteStore.Req_UpdateEmotionsWheel!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Req_PlayEmotion(IntPtr L)
	{
		try
		{
			SocialRouletteStore socialRouletteStore = (SocialRouletteStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint index = LuaRef.xlua_touint(L, 2);
			socialRouletteStore.Req_PlayEmotion(index);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Res_PlayEmotion(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SocialRouletteStore socialRouletteStore = (SocialRouletteStore)objectTranslator.FastGetCSObj(L, 1);
			int errorCode = LuaRef.xlua_tointeger(L, 2);
			object msgData = objectTranslator.GetObject(L, 3, typeof(object));
			socialRouletteStore.Res_PlayEmotion(errorCode, msgData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCurrentIndex(IntPtr L)
	{
		try
		{
			SocialRouletteStore socialRouletteStore = (SocialRouletteStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint currentIndex = LuaRef.xlua_touint(L, 2);
			socialRouletteStore.SetCurrentIndex(currentIndex);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSocialRouletteData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SocialRouletteStore socialRouletteStore = (SocialRouletteStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<UnityAction>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				uint index = LuaRef.xlua_touint(L, 2);
				uint id = LuaRef.xlua_touint(L, 3);
				UnityAction callback = objectTranslator.GetDelegate<UnityAction>(L, 4);
				bool deleteAll = LuaRef.lua_toboolean(L, 5);
				socialRouletteStore.SetSocialRouletteData(index, id, callback, deleteAll);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<UnityAction>(L, 4))
			{
				uint index2 = LuaRef.xlua_touint(L, 2);
				uint id2 = LuaRef.xlua_touint(L, 3);
				UnityAction callback2 = objectTranslator.GetDelegate<UnityAction>(L, 4);
				socialRouletteStore.SetSocialRouletteData(index2, id2, callback2);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				uint index3 = LuaRef.xlua_touint(L, 2);
				uint id3 = LuaRef.xlua_touint(L, 3);
				socialRouletteStore.SetSocialRouletteData(index3, id3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.SocialRouletteStore.SetSocialRouletteData!");
	}
}
