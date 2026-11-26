using System;
using Azur.Gameplay.Table;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayTableTDSoulessenceWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TDSoulessence);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 1, 0, 36, 1);
		Utils.RegisterFunc(L, -4, "__eq", __EqMeta);
		Utils.RegisterFunc(L, -2, "id", _g_get_id);
		Utils.RegisterFunc(L, -2, "name", _g_get_name);
		Utils.RegisterFunc(L, -2, "rarity", _g_get_rarity);
		Utils.RegisterFunc(L, -2, "validProfession", _g_get_validProfession);
		Utils.RegisterFunc(L, -2, "gradeItem", _g_get_gradeItem);
		Utils.RegisterFunc(L, -2, "attribute", _g_get_attribute);
		Utils.RegisterFunc(L, -2, "reishiExp", _g_get_reishiExp);
		Utils.RegisterFunc(L, -2, "icon", _g_get_icon);
		Utils.RegisterFunc(L, -2, "textureBg", _g_get_textureBg);
		Utils.RegisterFunc(L, -2, "textureFace", _g_get_textureFace);
		Utils.RegisterFunc(L, -2, "resourcePath", _g_get_resourcePath);
		Utils.RegisterFunc(L, -2, "cgPath", _g_get_cgPath);
		Utils.RegisterFunc(L, -2, "uiPath", _g_get_uiPath);
		Utils.RegisterFunc(L, -2, "desc", _g_get_desc);
		Utils.RegisterFunc(L, -2, "video", _g_get_video);
		Utils.RegisterFunc(L, -2, "videoSound", _g_get_videoSound);
		Utils.RegisterFunc(L, -2, "videoSoundVStr", _g_get_videoSoundVStr);
		Utils.RegisterFunc(L, -2, "animationSound", _g_get_animationSound);
		Utils.RegisterFunc(L, -2, "animationSoundVStr", _g_get_animationSoundVStr);
		Utils.RegisterFunc(L, -2, "animationBgm", _g_get_animationBgm);
		Utils.RegisterFunc(L, -2, "animationBgmVStr", _g_get_animationBgmVStr);
		Utils.RegisterFunc(L, -2, "task", _g_get_task);
		Utils.RegisterFunc(L, -2, "story", _g_get_story);
		Utils.RegisterFunc(L, -2, "storyLock", _g_get_storyLock);
		Utils.RegisterFunc(L, -2, "storyLockVStr", _g_get_storyLockVStr);
		Utils.RegisterFunc(L, -2, "isValid", _g_get_isValid);
		Utils.RegisterFunc(L, -2, "handbooksoulessence", _g_get_handbooksoulessence);
		Utils.RegisterFunc(L, -2, "decomposed", _g_get_decomposed);
		Utils.RegisterFunc(L, -2, "decomposedVStr", _g_get_decomposedVStr);
		Utils.RegisterFunc(L, -2, "way", _g_get_way);
		Utils.RegisterFunc(L, -2, "wayDesc", _g_get_wayDesc);
		Utils.RegisterFunc(L, -2, "soulessenceSelectPic", _g_get_soulessenceSelectPic);
		Utils.RegisterFunc(L, -2, "offsetZoom", _g_get_offsetZoom);
		Utils.RegisterFunc(L, -2, "offsetZoomVStr", _g_get_offsetZoomVStr);
		Utils.RegisterFunc(L, -2, "libraryseries", _g_get_libraryseries);
		Utils.RegisterFunc(L, -2, "rowOffset", _g_get_rowOffset);
		Utils.RegisterFunc(L, -1, "rowOffset", _s_set_rowOffset);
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
				objectTranslator.Push(L, default(TDSoulessence));
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Table.TDSoulessence constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __EqMeta(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (objectTranslator.Assignable<TDSoulessence>(L, 1) && objectTranslator.Assignable<TDSoulessence>(L, 2))
			{
				objectTranslator.Get(L, 1, out TDSoulessence v);
				objectTranslator.Get(L, 2, out TDSoulessence v2);
				LuaRef.lua_pushboolean(L, v == v2);
				return 1;
			}
			if (objectTranslator.Assignable<TDSoulessence?>(L, 1) && objectTranslator.Assignable<TDSoulessence?>(L, 2))
			{
				objectTranslator.Get(L, 1, out TDSoulessence? v3);
				objectTranslator.Get(L, 2, out TDSoulessence? v4);
				LuaRef.lua_pushboolean(L, v3 == v4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to right hand of == operator, need Azur.Gameplay.Table.TDSoulessence!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_id(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDSoulessence v);
			LuaRef.xlua_pushinteger(L, v.id);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_name(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDSoulessence v);
			objectTranslator.Push(L, v.name);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rarity(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDSoulessence v);
			LuaRef.xlua_pushinteger(L, v.rarity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_validProfession(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDSoulessence v);
			LuaRef.xlua_pushinteger(L, v.validProfession);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_gradeItem(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDSoulessence v);
			LuaRef.xlua_pushinteger(L, v.gradeItem);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_attribute(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDSoulessence v);
			LuaRef.xlua_pushinteger(L, v.attribute);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_reishiExp(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDSoulessence v);
			LuaRef.xlua_pushinteger(L, v.reishiExp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_icon(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDSoulessence v);
			objectTranslator.Push(L, v.icon);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_textureBg(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDSoulessence v);
			objectTranslator.Push(L, v.textureBg);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_textureFace(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDSoulessence v);
			objectTranslator.Push(L, v.textureFace);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_resourcePath(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDSoulessence v);
			objectTranslator.Push(L, v.resourcePath);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cgPath(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDSoulessence v);
			objectTranslator.Push(L, v.cgPath);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_uiPath(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDSoulessence v);
			objectTranslator.Push(L, v.uiPath);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_desc(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDSoulessence v);
			objectTranslator.Push(L, v.desc);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_video(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDSoulessence v);
			objectTranslator.Push(L, v.video);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_videoSound(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDSoulessence v);
			Lua.lua_pushstring(L, v.videoSound);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_videoSoundVStr(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDSoulessence v);
			objectTranslator.Push(L, v.videoSoundVStr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_animationSound(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDSoulessence v);
			Lua.lua_pushstring(L, v.animationSound);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_animationSoundVStr(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDSoulessence v);
			objectTranslator.Push(L, v.animationSoundVStr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_animationBgm(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDSoulessence v);
			Lua.lua_pushstring(L, v.animationBgm);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_animationBgmVStr(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDSoulessence v);
			objectTranslator.Push(L, v.animationBgmVStr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_task(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDSoulessence v);
			LuaRef.xlua_pushinteger(L, v.task);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_story(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDSoulessence v);
			LuaRef.xlua_pushinteger(L, v.story);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_storyLock(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDSoulessence v);
			Lua.lua_pushstring(L, v.storyLock);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_storyLockVStr(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDSoulessence v);
			objectTranslator.Push(L, v.storyLockVStr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isValid(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDSoulessence v);
			LuaRef.xlua_pushinteger(L, v.isValid);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_handbooksoulessence(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDSoulessence v);
			LuaRef.xlua_pushinteger(L, v.handbooksoulessence);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_decomposed(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDSoulessence v);
			Lua.lua_pushstring(L, v.decomposed);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_decomposedVStr(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDSoulessence v);
			objectTranslator.Push(L, v.decomposedVStr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_way(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDSoulessence v);
			objectTranslator.Push(L, v.way);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_wayDesc(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDSoulessence v);
			objectTranslator.Push(L, v.wayDesc);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_soulessenceSelectPic(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDSoulessence v);
			objectTranslator.Push(L, v.soulessenceSelectPic);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_offsetZoom(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDSoulessence v);
			Lua.lua_pushstring(L, v.offsetZoom);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_offsetZoomVStr(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDSoulessence v);
			objectTranslator.Push(L, v.offsetZoomVStr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_libraryseries(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDSoulessence v);
			LuaRef.xlua_pushinteger(L, v.libraryseries);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rowOffset(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDSoulessence v);
			LuaRef.xlua_pushinteger(L, v.rowOffset);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_rowOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDSoulessence v);
			v.rowOffset = LuaRef.xlua_tointeger(L, 2);
			objectTranslator.Update(L, 1, v);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
