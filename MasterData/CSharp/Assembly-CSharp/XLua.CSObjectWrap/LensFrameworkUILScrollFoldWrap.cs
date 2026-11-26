using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUILScrollFoldWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LScrollFold);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 10, 13, 13);
		Utils.RegisterFunc(L, -3, "ScrollTo", _m_ScrollTo);
		Utils.RegisterFunc(L, -3, "ScrollToIndex", _m_ScrollToIndex);
		Utils.RegisterFunc(L, -3, "FoldLeftOnce", _m_FoldLeftOnce);
		Utils.RegisterFunc(L, -3, "OnBeginDrag", _m_OnBeginDrag);
		Utils.RegisterFunc(L, -3, "OnEndDrag", _m_OnEndDrag);
		Utils.RegisterFunc(L, -3, "OnDrag", _m_OnDrag);
		Utils.RegisterFunc(L, -3, "SetTableComponent", _m_SetTableComponent);
		Utils.RegisterFunc(L, -3, "CheckIsLuaTable", _m_CheckIsLuaTable);
		Utils.RegisterFunc(L, -3, "GetCSharpItemById", _m_GetCSharpItemById);
		Utils.RegisterFunc(L, -3, "ReloadData", _m_ReloadData);
		Utils.RegisterFunc(L, -2, "totalCount", _g_get_totalCount);
		Utils.RegisterFunc(L, -2, "prefab", _g_get_prefab);
		Utils.RegisterFunc(L, -2, "CsModuleName", _g_get_CsModuleName);
		Utils.RegisterFunc(L, -2, "onAddHandler", _g_get_onAddHandler);
		Utils.RegisterFunc(L, -2, "onDeleteHandler", _g_get_onDeleteHandler);
		Utils.RegisterFunc(L, -2, "onBeginDrag", _g_get_onBeginDrag);
		Utils.RegisterFunc(L, -2, "tail", _g_get_tail);
		Utils.RegisterFunc(L, -2, "viewport", _g_get_viewport);
		Utils.RegisterFunc(L, -2, "AudioFold", _g_get_AudioFold);
		Utils.RegisterFunc(L, -2, "AudioUnFold", _g_get_AudioUnFold);
		Utils.RegisterFunc(L, -2, "tableComponent", _g_get_tableComponent);
		Utils.RegisterFunc(L, -2, "foldAnimProgress", _g_get_foldAnimProgress);
		Utils.RegisterFunc(L, -2, "animTotalTime", _g_get_animTotalTime);
		Utils.RegisterFunc(L, -1, "totalCount", _s_set_totalCount);
		Utils.RegisterFunc(L, -1, "prefab", _s_set_prefab);
		Utils.RegisterFunc(L, -1, "CsModuleName", _s_set_CsModuleName);
		Utils.RegisterFunc(L, -1, "onAddHandler", _s_set_onAddHandler);
		Utils.RegisterFunc(L, -1, "onDeleteHandler", _s_set_onDeleteHandler);
		Utils.RegisterFunc(L, -1, "onBeginDrag", _s_set_onBeginDrag);
		Utils.RegisterFunc(L, -1, "tail", _s_set_tail);
		Utils.RegisterFunc(L, -1, "viewport", _s_set_viewport);
		Utils.RegisterFunc(L, -1, "AudioFold", _s_set_AudioFold);
		Utils.RegisterFunc(L, -1, "AudioUnFold", _s_set_AudioUnFold);
		Utils.RegisterFunc(L, -1, "tableComponent", _s_set_tableComponent);
		Utils.RegisterFunc(L, -1, "foldAnimProgress", _s_set_foldAnimProgress);
		Utils.RegisterFunc(L, -1, "animTotalTime", _s_set_animTotalTime);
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
				LScrollFold o = new LScrollFold();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LScrollFold constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ScrollTo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollFold lScrollFold = (LScrollFold)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<RectTransform>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				RectTransform child = (RectTransform)objectTranslator.GetObject(L, 2, typeof(RectTransform));
				bool needAnim = LuaRef.lua_toboolean(L, 3);
				lScrollFold.ScrollTo(child, needAnim);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<RectTransform>(L, 2))
			{
				RectTransform child2 = (RectTransform)objectTranslator.GetObject(L, 2, typeof(RectTransform));
				lScrollFold.ScrollTo(child2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LScrollFold.ScrollTo!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ScrollToIndex(IntPtr L)
	{
		try
		{
			LScrollFold lScrollFold = (LScrollFold)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int index = LuaRef.xlua_tointeger(L, 2);
				bool needAnim = LuaRef.lua_toboolean(L, 3);
				lScrollFold.ScrollToIndex(index, needAnim);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int index2 = LuaRef.xlua_tointeger(L, 2);
				lScrollFold.ScrollToIndex(index2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LScrollFold.ScrollToIndex!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FoldLeftOnce(IntPtr L)
	{
		try
		{
			LScrollFold lScrollFold = (LScrollFold)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool needAnim = LuaRef.lua_toboolean(L, 2);
				bool value = lScrollFold.FoldLeftOnce(needAnim);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 1)
			{
				bool value2 = lScrollFold.FoldLeftOnce();
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LScrollFold.FoldLeftOnce!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnBeginDrag(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollFold lScrollFold = (LScrollFold)objectTranslator.FastGetCSObj(L, 1);
			PointerEventData eventData = (PointerEventData)objectTranslator.GetObject(L, 2, typeof(PointerEventData));
			lScrollFold.OnBeginDrag(eventData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnEndDrag(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollFold lScrollFold = (LScrollFold)objectTranslator.FastGetCSObj(L, 1);
			PointerEventData eventData = (PointerEventData)objectTranslator.GetObject(L, 2, typeof(PointerEventData));
			lScrollFold.OnEndDrag(eventData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnDrag(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollFold lScrollFold = (LScrollFold)objectTranslator.FastGetCSObj(L, 1);
			PointerEventData eventData = (PointerEventData)objectTranslator.GetObject(L, 2, typeof(PointerEventData));
			lScrollFold.OnDrag(eventData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTableComponent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollFold lScrollFold = (LScrollFold)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<UIModule>(L, 4))
			{
				bool bAdd = LuaRef.lua_toboolean(L, 2);
				int index = LuaRef.xlua_tointeger(L, 3);
				UIModule uiModule = (UIModule)objectTranslator.GetObject(L, 4, typeof(UIModule));
				lScrollFold.SetTableComponent(bAdd, index, uiModule);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				bool bAdd2 = LuaRef.lua_toboolean(L, 2);
				int index2 = LuaRef.xlua_tointeger(L, 3);
				lScrollFold.SetTableComponent(bAdd2, index2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LScrollFold.SetTableComponent!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckIsLuaTable(IntPtr L)
	{
		try
		{
			bool value = ((LScrollFold)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CheckIsLuaTable();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCSharpItemById(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollFold lScrollFold = (LScrollFold)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			UIModule cSharpItemById = lScrollFold.GetCSharpItemById(id);
			objectTranslator.Push(L, cSharpItemById);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReloadData(IntPtr L)
	{
		try
		{
			LScrollFold lScrollFold = (LScrollFold)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool isReload = LuaRef.lua_toboolean(L, 2);
				lScrollFold.ReloadData(isReload);
				return 0;
			}
			if (num == 1)
			{
				lScrollFold.ReloadData();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LScrollFold.ReloadData!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_totalCount(IntPtr L)
	{
		try
		{
			LScrollFold lScrollFold = (LScrollFold)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, lScrollFold.totalCount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_prefab(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollFold lScrollFold = (LScrollFold)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lScrollFold.prefab);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CsModuleName(IntPtr L)
	{
		try
		{
			LScrollFold lScrollFold = (LScrollFold)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, lScrollFold.CsModuleName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onAddHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollFold lScrollFold = (LScrollFold)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lScrollFold.onAddHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onDeleteHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollFold lScrollFold = (LScrollFold)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lScrollFold.onDeleteHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onBeginDrag(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollFold lScrollFold = (LScrollFold)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lScrollFold.onBeginDrag);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_tail(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollFold lScrollFold = (LScrollFold)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lScrollFold.tail);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_viewport(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollFold lScrollFold = (LScrollFold)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lScrollFold.viewport);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AudioFold(IntPtr L)
	{
		try
		{
			LScrollFold lScrollFold = (LScrollFold)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, lScrollFold.AudioFold);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AudioUnFold(IntPtr L)
	{
		try
		{
			LScrollFold lScrollFold = (LScrollFold)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, lScrollFold.AudioUnFold);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_tableComponent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollFold lScrollFold = (LScrollFold)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lScrollFold.tableComponent);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_foldAnimProgress(IntPtr L)
	{
		try
		{
			LScrollFold lScrollFold = (LScrollFold)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lScrollFold.foldAnimProgress);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_animTotalTime(IntPtr L)
	{
		try
		{
			LScrollFold lScrollFold = (LScrollFold)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lScrollFold.animTotalTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_totalCount(IntPtr L)
	{
		try
		{
			((LScrollFold)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).totalCount = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_prefab(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LScrollFold)objectTranslator.FastGetCSObj(L, 1)).prefab = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_CsModuleName(IntPtr L)
	{
		try
		{
			((LScrollFold)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CsModuleName = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onAddHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LScrollFold)objectTranslator.FastGetCSObj(L, 1)).onAddHandler = objectTranslator.GetDelegate<Action<GameObject, int, bool>>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onDeleteHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LScrollFold)objectTranslator.FastGetCSObj(L, 1)).onDeleteHandler = objectTranslator.GetDelegate<Action<GameObject, int, bool>>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onBeginDrag(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LScrollFold)objectTranslator.FastGetCSObj(L, 1)).onBeginDrag = objectTranslator.GetDelegate<Action>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_tail(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LScrollFold)objectTranslator.FastGetCSObj(L, 1)).tail = (RectTransform)objectTranslator.GetObject(L, 2, typeof(RectTransform));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_viewport(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LScrollFold)objectTranslator.FastGetCSObj(L, 1)).viewport = (RectTransform)objectTranslator.GetObject(L, 2, typeof(RectTransform));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_AudioFold(IntPtr L)
	{
		try
		{
			((LScrollFold)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AudioFold = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_AudioUnFold(IntPtr L)
	{
		try
		{
			((LScrollFold)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AudioUnFold = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_tableComponent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LScrollFold)objectTranslator.FastGetCSObj(L, 1)).tableComponent = (Dictionary<int, UIModule>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, UIModule>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_foldAnimProgress(IntPtr L)
	{
		try
		{
			((LScrollFold)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).foldAnimProgress = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_animTotalTime(IntPtr L)
	{
		try
		{
			((LScrollFold)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).animTotalTime = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
