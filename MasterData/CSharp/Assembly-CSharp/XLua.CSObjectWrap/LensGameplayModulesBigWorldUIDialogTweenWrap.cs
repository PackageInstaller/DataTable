using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.UI;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldUIDialogTweenWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(DialogTween);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 2, 16, 16);
		Utils.RegisterFunc(L, -3, "AddDialog", _m_AddDialog);
		Utils.RegisterFunc(L, -3, "Clear", _m_Clear);
		Utils.RegisterFunc(L, -2, "itemPoolroot", _g_get_itemPoolroot);
		Utils.RegisterFunc(L, -2, "root", _g_get_root);
		Utils.RegisterFunc(L, -2, "dialogItemTemplates", _g_get_dialogItemTemplates);
		Utils.RegisterFunc(L, -2, "view", _g_get_view);
		Utils.RegisterFunc(L, -2, "cellSize", _g_get_cellSize);
		Utils.RegisterFunc(L, -2, "cellScale", _g_get_cellScale);
		Utils.RegisterFunc(L, -2, "maxCount", _g_get_maxCount);
		Utils.RegisterFunc(L, -2, "delay", _g_get_delay);
		Utils.RegisterFunc(L, -2, "animation_in", _g_get_animation_in);
		Utils.RegisterFunc(L, -2, "animation_out", _g_get_animation_out);
		Utils.RegisterFunc(L, -2, "animation_init", _g_get_animation_init);
		Utils.RegisterFunc(L, -2, "animation_complete", _g_get_animation_complete);
		Utils.RegisterFunc(L, -2, "dialogDuration", _g_get_dialogDuration);
		Utils.RegisterFunc(L, -2, "slowDuration", _g_get_slowDuration);
		Utils.RegisterFunc(L, -2, "outDuration", _g_get_outDuration);
		Utils.RegisterFunc(L, -2, "allDialogsEnd", _g_get_allDialogsEnd);
		Utils.RegisterFunc(L, -1, "itemPoolroot", _s_set_itemPoolroot);
		Utils.RegisterFunc(L, -1, "root", _s_set_root);
		Utils.RegisterFunc(L, -1, "dialogItemTemplates", _s_set_dialogItemTemplates);
		Utils.RegisterFunc(L, -1, "view", _s_set_view);
		Utils.RegisterFunc(L, -1, "cellSize", _s_set_cellSize);
		Utils.RegisterFunc(L, -1, "cellScale", _s_set_cellScale);
		Utils.RegisterFunc(L, -1, "maxCount", _s_set_maxCount);
		Utils.RegisterFunc(L, -1, "delay", _s_set_delay);
		Utils.RegisterFunc(L, -1, "animation_in", _s_set_animation_in);
		Utils.RegisterFunc(L, -1, "animation_out", _s_set_animation_out);
		Utils.RegisterFunc(L, -1, "animation_init", _s_set_animation_init);
		Utils.RegisterFunc(L, -1, "animation_complete", _s_set_animation_complete);
		Utils.RegisterFunc(L, -1, "dialogDuration", _s_set_dialogDuration);
		Utils.RegisterFunc(L, -1, "slowDuration", _s_set_slowDuration);
		Utils.RegisterFunc(L, -1, "outDuration", _s_set_outDuration);
		Utils.RegisterFunc(L, -1, "allDialogsEnd", _s_set_allDialogsEnd);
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
				DialogTween o = new DialogTween();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.UI.DialogTween constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddDialog(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DialogTween dialogTween = (DialogTween)objectTranslator.FastGetCSObj(L, 1);
			string templateName = Lua.lua_tostring(L, 2);
			GameObject o = dialogTween.AddDialog(templateName);
			objectTranslator.Push(L, o);
			return 1;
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
			((DialogTween)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_itemPoolroot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DialogTween dialogTween = (DialogTween)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, dialogTween.itemPoolroot);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_root(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DialogTween dialogTween = (DialogTween)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, dialogTween.root);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_dialogItemTemplates(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DialogTween dialogTween = (DialogTween)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, dialogTween.dialogItemTemplates);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_view(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DialogTween dialogTween = (DialogTween)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, dialogTween.view);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cellSize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DialogTween dialogTween = (DialogTween)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector2(L, dialogTween.cellSize);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cellScale(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DialogTween dialogTween = (DialogTween)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector2(L, dialogTween.cellScale);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_maxCount(IntPtr L)
	{
		try
		{
			DialogTween dialogTween = (DialogTween)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, dialogTween.maxCount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_delay(IntPtr L)
	{
		try
		{
			DialogTween dialogTween = (DialogTween)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, dialogTween.delay);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_animation_in(IntPtr L)
	{
		try
		{
			DialogTween dialogTween = (DialogTween)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, dialogTween.animation_in);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_animation_out(IntPtr L)
	{
		try
		{
			DialogTween dialogTween = (DialogTween)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, dialogTween.animation_out);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_animation_init(IntPtr L)
	{
		try
		{
			DialogTween dialogTween = (DialogTween)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, dialogTween.animation_init);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_animation_complete(IntPtr L)
	{
		try
		{
			DialogTween dialogTween = (DialogTween)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, dialogTween.animation_complete);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_dialogDuration(IntPtr L)
	{
		try
		{
			DialogTween dialogTween = (DialogTween)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, dialogTween.dialogDuration);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_slowDuration(IntPtr L)
	{
		try
		{
			DialogTween dialogTween = (DialogTween)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, dialogTween.slowDuration);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_outDuration(IntPtr L)
	{
		try
		{
			DialogTween dialogTween = (DialogTween)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, dialogTween.outDuration);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_allDialogsEnd(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DialogTween dialogTween = (DialogTween)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, dialogTween.allDialogsEnd);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_itemPoolroot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((DialogTween)objectTranslator.FastGetCSObj(L, 1)).itemPoolroot = (RectTransform)objectTranslator.GetObject(L, 2, typeof(RectTransform));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_root(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((DialogTween)objectTranslator.FastGetCSObj(L, 1)).root = (RectTransform)objectTranslator.GetObject(L, 2, typeof(RectTransform));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_dialogItemTemplates(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((DialogTween)objectTranslator.FastGetCSObj(L, 1)).dialogItemTemplates = (List<DialogTween.DialogItem>)objectTranslator.GetObject(L, 2, typeof(List<DialogTween.DialogItem>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_view(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((DialogTween)objectTranslator.FastGetCSObj(L, 1)).view = (RectTransform)objectTranslator.GetObject(L, 2, typeof(RectTransform));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_cellSize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DialogTween dialogTween = (DialogTween)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector2 val);
			dialogTween.cellSize = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_cellScale(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DialogTween dialogTween = (DialogTween)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector2 val);
			dialogTween.cellScale = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_maxCount(IntPtr L)
	{
		try
		{
			((DialogTween)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).maxCount = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_delay(IntPtr L)
	{
		try
		{
			((DialogTween)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).delay = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_animation_in(IntPtr L)
	{
		try
		{
			((DialogTween)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).animation_in = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_animation_out(IntPtr L)
	{
		try
		{
			((DialogTween)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).animation_out = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_animation_init(IntPtr L)
	{
		try
		{
			((DialogTween)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).animation_init = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_animation_complete(IntPtr L)
	{
		try
		{
			((DialogTween)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).animation_complete = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_dialogDuration(IntPtr L)
	{
		try
		{
			((DialogTween)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).dialogDuration = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_slowDuration(IntPtr L)
	{
		try
		{
			((DialogTween)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).slowDuration = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_outDuration(IntPtr L)
	{
		try
		{
			((DialogTween)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).outDuration = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_allDialogsEnd(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((DialogTween)objectTranslator.FastGetCSObj(L, 1)).allDialogsEnd = objectTranslator.GetDelegate<Action>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
