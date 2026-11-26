using System;
using System.Collections.Generic;
using Azur.Gameplay.Modules.AzurSystem;
using Lens.Gameplay.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIAnnouncementResponeDataInfoWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(AnnouncementResponeDataInfo);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 1, 1, 1);
		Utils.RegisterFunc(L, -3, "GetAnnouncementMetaData", _m_GetAnnouncementMetaData);
		Utils.RegisterFunc(L, -2, "announcementMetaDataList", _g_get_announcementMetaDataList);
		Utils.RegisterFunc(L, -1, "announcementMetaDataList", _s_set_announcementMetaDataList);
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
			if (LuaRef.lua_gettop(L) == 2 && objectTranslator.Assignable<AnnouncementRespondDataInfo>(L, 2))
			{
				AnnouncementResponeDataInfo o = new AnnouncementResponeDataInfo((AnnouncementRespondDataInfo)objectTranslator.GetObject(L, 2, typeof(AnnouncementRespondDataInfo)));
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.AnnouncementResponeDataInfo constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAnnouncementMetaData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnnouncementResponeDataInfo announcementResponeDataInfo = (AnnouncementResponeDataInfo)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string language = Lua.lua_tostring(L, 2);
				AnnouncementMetaData announcementMetaData = announcementResponeDataInfo.GetAnnouncementMetaData(language);
				objectTranslator.Push(L, announcementMetaData);
				return 1;
			}
			if (num == 1)
			{
				AnnouncementMetaData announcementMetaData2 = announcementResponeDataInfo.GetAnnouncementMetaData();
				objectTranslator.Push(L, announcementMetaData2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.AnnouncementResponeDataInfo.GetAnnouncementMetaData!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_announcementMetaDataList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnnouncementResponeDataInfo announcementResponeDataInfo = (AnnouncementResponeDataInfo)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, announcementResponeDataInfo.announcementMetaDataList);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_announcementMetaDataList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AnnouncementResponeDataInfo)objectTranslator.FastGetCSObj(L, 1)).announcementMetaDataList = (Dictionary<string, AnnouncementMetaData>)objectTranslator.GetObject(L, 2, typeof(Dictionary<string, AnnouncementMetaData>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
