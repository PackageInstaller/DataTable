using System;
using Azur.Gameplay.Modules.AzurSystem;
using Lens.Gameplay.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIAnnouncementMetaDataWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(AnnouncementMetaData);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 3, 0, 0);
		Utils.RegisterFunc(L, -3, "GetTitle", _m_GetTitle);
		Utils.RegisterFunc(L, -3, "GetContent", _m_GetContent);
		Utils.RegisterFunc(L, -3, "GetLanguage", _m_GetLanguage);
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
			if (LuaRef.lua_gettop(L) == 2 && objectTranslator.Assignable<AnnouncementRespondMetaData>(L, 2))
			{
				AnnouncementMetaData o = new AnnouncementMetaData((AnnouncementRespondMetaData)objectTranslator.GetObject(L, 2, typeof(AnnouncementRespondMetaData)));
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.AnnouncementMetaData constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTitle(IntPtr L)
	{
		try
		{
			string title = ((AnnouncementMetaData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetTitle();
			Lua.lua_pushstring(L, title);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetContent(IntPtr L)
	{
		try
		{
			string content = ((AnnouncementMetaData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetContent();
			Lua.lua_pushstring(L, content);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLanguage(IntPtr L)
	{
		try
		{
			string language = ((AnnouncementMetaData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetLanguage();
			Lua.lua_pushstring(L, language);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
