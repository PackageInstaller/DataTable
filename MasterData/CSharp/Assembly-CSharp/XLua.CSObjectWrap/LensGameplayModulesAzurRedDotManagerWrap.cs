using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesAzurRedDotManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(RedDotManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 26, 2, 0);
		Utils.RegisterFunc(L, -3, "RegistCheckFunc", _m_RegistCheckFunc);
		Utils.RegisterFunc(L, -3, "RegistRedDot", _m_RegistRedDot);
		Utils.RegisterFunc(L, -3, "BindSystemId", _m_BindSystemId);
		Utils.RegisterFunc(L, -3, "BuildRedDotByConfig", _m_BuildRedDotByConfig);
		Utils.RegisterFunc(L, -3, "RefreshImmediately", _m_RefreshImmediately);
		Utils.RegisterFunc(L, -3, "RefreshPendingNodes", _m_RefreshPendingNodes);
		Utils.RegisterFunc(L, -3, "RefreshPendingNodesOpted", _m_RefreshPendingNodesOpted);
		Utils.RegisterFunc(L, -3, "UnRegistRedDot", _m_UnRegistRedDot);
		Utils.RegisterFunc(L, -3, "RefreshRedDot", _m_RefreshRedDot);
		Utils.RegisterFunc(L, -3, "MarkDirty", _m_MarkDirty);
		Utils.RegisterFunc(L, -3, "MarkDirtyTree", _m_MarkDirtyTree);
		Utils.RegisterFunc(L, -3, "RefreshRedDots", _m_RefreshRedDots);
		Utils.RegisterFunc(L, -3, "ForceSetRedDotState", _m_ForceSetRedDotState);
		Utils.RegisterFunc(L, -3, "BindRedDotRenderer", _m_BindRedDotRenderer);
		Utils.RegisterFunc(L, -3, "UnBindRedDotRenderer", _m_UnBindRedDotRenderer);
		Utils.RegisterFunc(L, -3, "GetRedDot", _m_GetRedDot);
		Utils.RegisterFunc(L, -3, "GetRedDotState", _m_GetRedDotState);
		Utils.RegisterFunc(L, -3, "GetAllChildrenIds", _m_GetAllChildrenIds);
		Utils.RegisterFunc(L, -3, "MarkNew", _m_MarkNew);
		Utils.RegisterFunc(L, -3, "ClearNew", _m_ClearNew);
		Utils.RegisterFunc(L, -3, "HaveNew", _m_HaveNew);
		Utils.RegisterFunc(L, -3, "RegistOnStateChanged", _m_RegistOnStateChanged);
		Utils.RegisterFunc(L, -3, "UnRegistOnStateChanged", _m_UnRegistOnStateChanged);
		Utils.RegisterFunc(L, -3, "BindLuaNode", _m_BindLuaNode);
		Utils.RegisterFunc(L, -3, "NotifyToLua", _m_NotifyToLua);
		Utils.RegisterFunc(L, -3, "RegistRedDotWithPrefix", _m_RegistRedDotWithPrefix);
		Utils.RegisterFunc(L, -2, "root", _g_get_root);
		Utils.RegisterFunc(L, -2, "nodeMap", _g_get_nodeMap);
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
				RedDotManager o = new RedDotManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.RedDotManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegistCheckFunc(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RedDotManager redDotManager = (RedDotManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Func<RedDotNode, bool>>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				string id = Lua.lua_tostring(L, 2);
				Func<RedDotNode, bool> check = objectTranslator.GetDelegate<Func<RedDotNode, bool>>(L, 3);
				bool isRefresh = LuaRef.lua_toboolean(L, 4);
				redDotManager.RegistCheckFunc(id, check, isRefresh);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Func<RedDotNode, bool>>(L, 3))
			{
				string id2 = Lua.lua_tostring(L, 2);
				Func<RedDotNode, bool> check2 = objectTranslator.GetDelegate<Func<RedDotNode, bool>>(L, 3);
				redDotManager.RegistCheckFunc(id2, check2);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string id3 = Lua.lua_tostring(L, 2);
				redDotManager.RegistCheckFunc(id3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.RedDotManager.RegistCheckFunc!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegistRedDot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RedDotManager redDotManager = (RedDotManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Func<RedDotNode, bool>>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				string id = Lua.lua_tostring(L, 2);
				Func<RedDotNode, bool> check = objectTranslator.GetDelegate<Func<RedDotNode, bool>>(L, 3);
				bool isRefresh = LuaRef.lua_toboolean(L, 4);
				int systemId = LuaRef.xlua_tointeger(L, 5);
				RedDotNode o = redDotManager.RegistRedDot(id, check, isRefresh, systemId);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Func<RedDotNode, bool>>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				string id2 = Lua.lua_tostring(L, 2);
				Func<RedDotNode, bool> check2 = objectTranslator.GetDelegate<Func<RedDotNode, bool>>(L, 3);
				bool isRefresh2 = LuaRef.lua_toboolean(L, 4);
				RedDotNode o2 = redDotManager.RegistRedDot(id2, check2, isRefresh2);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Func<RedDotNode, bool>>(L, 3))
			{
				string id3 = Lua.lua_tostring(L, 2);
				Func<RedDotNode, bool> check3 = objectTranslator.GetDelegate<Func<RedDotNode, bool>>(L, 3);
				RedDotNode o3 = redDotManager.RegistRedDot(id3, check3);
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string id4 = Lua.lua_tostring(L, 2);
				RedDotNode o4 = redDotManager.RegistRedDot(id4);
				objectTranslator.Push(L, o4);
				return 1;
			}
			if (num == 6 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<RedDotNode>(L, 3) && objectTranslator.Assignable<Func<RedDotNode, bool>>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6))
			{
				string id5 = Lua.lua_tostring(L, 2);
				RedDotNode parent = (RedDotNode)objectTranslator.GetObject(L, 3, typeof(RedDotNode));
				Func<RedDotNode, bool> check4 = objectTranslator.GetDelegate<Func<RedDotNode, bool>>(L, 4);
				bool isRefresh3 = LuaRef.lua_toboolean(L, 5);
				int systemId2 = LuaRef.xlua_tointeger(L, 6);
				RedDotNode o5 = redDotManager.RegistRedDot(id5, parent, check4, isRefresh3, systemId2);
				objectTranslator.Push(L, o5);
				return 1;
			}
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<RedDotNode>(L, 3) && objectTranslator.Assignable<Func<RedDotNode, bool>>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				string id6 = Lua.lua_tostring(L, 2);
				RedDotNode parent2 = (RedDotNode)objectTranslator.GetObject(L, 3, typeof(RedDotNode));
				Func<RedDotNode, bool> check5 = objectTranslator.GetDelegate<Func<RedDotNode, bool>>(L, 4);
				bool isRefresh4 = LuaRef.lua_toboolean(L, 5);
				RedDotNode o6 = redDotManager.RegistRedDot(id6, parent2, check5, isRefresh4);
				objectTranslator.Push(L, o6);
				return 1;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<RedDotNode>(L, 3) && objectTranslator.Assignable<Func<RedDotNode, bool>>(L, 4))
			{
				string id7 = Lua.lua_tostring(L, 2);
				RedDotNode parent3 = (RedDotNode)objectTranslator.GetObject(L, 3, typeof(RedDotNode));
				Func<RedDotNode, bool> check6 = objectTranslator.GetDelegate<Func<RedDotNode, bool>>(L, 4);
				RedDotNode o7 = redDotManager.RegistRedDot(id7, parent3, check6);
				objectTranslator.Push(L, o7);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<RedDotNode>(L, 3))
			{
				string id8 = Lua.lua_tostring(L, 2);
				RedDotNode parent4 = (RedDotNode)objectTranslator.GetObject(L, 3, typeof(RedDotNode));
				RedDotNode o8 = redDotManager.RegistRedDot(id8, parent4);
				objectTranslator.Push(L, o8);
				return 1;
			}
			if (num == 7 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<GameObject>(L, 3) && objectTranslator.Assignable<RedDotNode>(L, 4) && objectTranslator.Assignable<Func<RedDotNode, bool>>(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 7))
			{
				string id9 = Lua.lua_tostring(L, 2);
				GameObject renderGo = (GameObject)objectTranslator.GetObject(L, 3, typeof(GameObject));
				RedDotNode parent5 = (RedDotNode)objectTranslator.GetObject(L, 4, typeof(RedDotNode));
				Func<RedDotNode, bool> check7 = objectTranslator.GetDelegate<Func<RedDotNode, bool>>(L, 5);
				bool isRefresh5 = LuaRef.lua_toboolean(L, 6);
				int systemId3 = LuaRef.xlua_tointeger(L, 7);
				RedDotNode o9 = redDotManager.RegistRedDot(id9, renderGo, parent5, check7, isRefresh5, systemId3);
				objectTranslator.Push(L, o9);
				return 1;
			}
			if (num == 6 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<GameObject>(L, 3) && objectTranslator.Assignable<RedDotNode>(L, 4) && objectTranslator.Assignable<Func<RedDotNode, bool>>(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6))
			{
				string id10 = Lua.lua_tostring(L, 2);
				GameObject renderGo2 = (GameObject)objectTranslator.GetObject(L, 3, typeof(GameObject));
				RedDotNode parent6 = (RedDotNode)objectTranslator.GetObject(L, 4, typeof(RedDotNode));
				Func<RedDotNode, bool> check8 = objectTranslator.GetDelegate<Func<RedDotNode, bool>>(L, 5);
				bool isRefresh6 = LuaRef.lua_toboolean(L, 6);
				RedDotNode o10 = redDotManager.RegistRedDot(id10, renderGo2, parent6, check8, isRefresh6);
				objectTranslator.Push(L, o10);
				return 1;
			}
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<GameObject>(L, 3) && objectTranslator.Assignable<RedDotNode>(L, 4) && objectTranslator.Assignable<Func<RedDotNode, bool>>(L, 5))
			{
				string id11 = Lua.lua_tostring(L, 2);
				GameObject renderGo3 = (GameObject)objectTranslator.GetObject(L, 3, typeof(GameObject));
				RedDotNode parent7 = (RedDotNode)objectTranslator.GetObject(L, 4, typeof(RedDotNode));
				Func<RedDotNode, bool> check9 = objectTranslator.GetDelegate<Func<RedDotNode, bool>>(L, 5);
				RedDotNode o11 = redDotManager.RegistRedDot(id11, renderGo3, parent7, check9);
				objectTranslator.Push(L, o11);
				return 1;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<GameObject>(L, 3) && objectTranslator.Assignable<RedDotNode>(L, 4))
			{
				string id12 = Lua.lua_tostring(L, 2);
				GameObject renderGo4 = (GameObject)objectTranslator.GetObject(L, 3, typeof(GameObject));
				RedDotNode parent8 = (RedDotNode)objectTranslator.GetObject(L, 4, typeof(RedDotNode));
				RedDotNode o12 = redDotManager.RegistRedDot(id12, renderGo4, parent8);
				objectTranslator.Push(L, o12);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<GameObject>(L, 3))
			{
				string id13 = Lua.lua_tostring(L, 2);
				GameObject renderGo5 = (GameObject)objectTranslator.GetObject(L, 3, typeof(GameObject));
				RedDotNode o13 = redDotManager.RegistRedDot(id13, renderGo5);
				objectTranslator.Push(L, o13);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.RedDotManager.RegistRedDot!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BindSystemId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RedDotManager redDotManager = (RedDotManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string nodeName = Lua.lua_tostring(L, 2);
				int systemId = LuaRef.xlua_tointeger(L, 3);
				redDotManager.BindSystemId(nodeName, systemId);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<RedDotNode>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				RedDotNode node = (RedDotNode)objectTranslator.GetObject(L, 2, typeof(RedDotNode));
				int systemId2 = LuaRef.xlua_tointeger(L, 3);
				redDotManager.BindSystemId(node, systemId2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.RedDotManager.BindSystemId!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BuildRedDotByConfig(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RedDotManager redDotManager = (RedDotManager)objectTranslator.FastGetCSObj(L, 1);
			string name = Lua.lua_tostring(L, 2);
			RedDotNode o = redDotManager.BuildRedDotByConfig(name);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshImmediately(IntPtr L)
	{
		try
		{
			((RedDotManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RefreshImmediately();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshPendingNodes(IntPtr L)
	{
		try
		{
			((RedDotManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RefreshPendingNodes();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshPendingNodesOpted(IntPtr L)
	{
		try
		{
			((RedDotManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RefreshPendingNodesOpted();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnRegistRedDot(IntPtr L)
	{
		try
		{
			RedDotManager redDotManager = (RedDotManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string id = Lua.lua_tostring(L, 2);
			redDotManager.UnRegistRedDot(id);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshRedDot(IntPtr L)
	{
		try
		{
			RedDotManager redDotManager = (RedDotManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string id = Lua.lua_tostring(L, 2);
			redDotManager.RefreshRedDot(id);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MarkDirty(IntPtr L)
	{
		try
		{
			RedDotManager redDotManager = (RedDotManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string id = Lua.lua_tostring(L, 2);
			redDotManager.MarkDirty(id);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MarkDirtyTree(IntPtr L)
	{
		try
		{
			RedDotManager redDotManager = (RedDotManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string id = Lua.lua_tostring(L, 2);
			redDotManager.MarkDirtyTree(id);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshRedDots(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RedDotManager redDotManager = (RedDotManager)objectTranslator.FastGetCSObj(L, 1);
			IEnumerable<string> ids = (IEnumerable<string>)objectTranslator.GetObject(L, 2, typeof(IEnumerable<string>));
			redDotManager.RefreshRedDots(ids);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ForceSetRedDotState(IntPtr L)
	{
		try
		{
			RedDotManager redDotManager = (RedDotManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string name = Lua.lua_tostring(L, 2);
			bool state = LuaRef.lua_toboolean(L, 3);
			bool value = redDotManager.ForceSetRedDotState(name, state);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BindRedDotRenderer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RedDotManager redDotManager = (RedDotManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<RedDotRenderConfig>(L, 3))
			{
				string id = Lua.lua_tostring(L, 2);
				objectTranslator.Get(L, 3, out RedDotRenderConfig v);
				redDotManager.BindRedDotRenderer(id, v);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<GameObject>(L, 3))
			{
				string id2 = Lua.lua_tostring(L, 2);
				GameObject go = (GameObject)objectTranslator.GetObject(L, 3, typeof(GameObject));
				redDotManager.BindRedDotRenderer(id2, go);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<RedDotConfigBuilder>(L, 3))
			{
				string id3 = Lua.lua_tostring(L, 2);
				RedDotConfigBuilder builder = (RedDotConfigBuilder)objectTranslator.GetObject(L, 3, typeof(RedDotConfigBuilder));
				redDotManager.BindRedDotRenderer(id3, builder);
				return 0;
			}
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<ERedDotRenderType>(L, 4) && objectTranslator.Assignable<ERedDotPosition>(L, 5))
			{
				string id4 = Lua.lua_tostring(L, 2);
				string rootPath = Lua.lua_tostring(L, 3);
				objectTranslator.Get(L, 4, out ERedDotRenderType v2);
				objectTranslator.Get(L, 5, out ERedDotPosition v3);
				redDotManager.BindRedDotRenderer(id4, rootPath, v2, v3);
				return 0;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<ERedDotRenderType>(L, 4))
			{
				string id5 = Lua.lua_tostring(L, 2);
				string rootPath2 = Lua.lua_tostring(L, 3);
				objectTranslator.Get(L, 4, out ERedDotRenderType v4);
				redDotManager.BindRedDotRenderer(id5, rootPath2, v4);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				string id6 = Lua.lua_tostring(L, 2);
				string rootPath3 = Lua.lua_tostring(L, 3);
				redDotManager.BindRedDotRenderer(id6, rootPath3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.RedDotManager.BindRedDotRenderer!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnBindRedDotRenderer(IntPtr L)
	{
		try
		{
			RedDotManager redDotManager = (RedDotManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string name = Lua.lua_tostring(L, 2);
			redDotManager.UnBindRedDotRenderer(name);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRedDot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RedDotManager redDotManager = (RedDotManager)objectTranslator.FastGetCSObj(L, 1);
			string name = Lua.lua_tostring(L, 2);
			RedDotNode redDot = redDotManager.GetRedDot(name);
			objectTranslator.Push(L, redDot);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRedDotState(IntPtr L)
	{
		try
		{
			RedDotManager redDotManager = (RedDotManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				string name = Lua.lua_tostring(L, 2);
				bool isRefresh = LuaRef.lua_toboolean(L, 3);
				bool redDotState = redDotManager.GetRedDotState(name, isRefresh);
				LuaRef.lua_pushboolean(L, redDotState);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string name2 = Lua.lua_tostring(L, 2);
				bool redDotState2 = redDotManager.GetRedDotState(name2);
				LuaRef.lua_pushboolean(L, redDotState2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.RedDotManager.GetRedDotState!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllChildrenIds(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RedDotManager redDotManager = (RedDotManager)objectTranslator.FastGetCSObj(L, 1);
			string name = Lua.lua_tostring(L, 2);
			List<string> allChildrenIds = redDotManager.GetAllChildrenIds(name);
			objectTranslator.Push(L, allChildrenIds);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MarkNew(IntPtr L)
	{
		try
		{
			RedDotManager redDotManager = (RedDotManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string k = Lua.lua_tostring(L, 2);
			redDotManager.MarkNew(k);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearNew(IntPtr L)
	{
		try
		{
			RedDotManager redDotManager = (RedDotManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string k = Lua.lua_tostring(L, 2);
			redDotManager.ClearNew(k);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HaveNew(IntPtr L)
	{
		try
		{
			RedDotManager redDotManager = (RedDotManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string k = Lua.lua_tostring(L, 2);
			bool value = redDotManager.HaveNew(k);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegistOnStateChanged(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RedDotManager redDotManager = (RedDotManager)objectTranslator.FastGetCSObj(L, 1);
			Action<string> onChanged = objectTranslator.GetDelegate<Action<string>>(L, 2);
			redDotManager.RegistOnStateChanged(onChanged);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnRegistOnStateChanged(IntPtr L)
	{
		try
		{
			((RedDotManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UnRegistOnStateChanged();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BindLuaNode(IntPtr L)
	{
		try
		{
			RedDotManager redDotManager = (RedDotManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string id = Lua.lua_tostring(L, 2);
			string luaKey = Lua.lua_tostring(L, 3);
			redDotManager.BindLuaNode(id, luaKey);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_NotifyToLua(IntPtr L)
	{
		try
		{
			RedDotManager redDotManager = (RedDotManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string id = Lua.lua_tostring(L, 2);
			redDotManager.NotifyToLua(id);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegistRedDotWithPrefix(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RedDotManager redDotManager = (RedDotManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Func<RedDotNode, bool>>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				string key = Lua.lua_tostring(L, 2);
				Func<RedDotNode, bool> check = objectTranslator.GetDelegate<Func<RedDotNode, bool>>(L, 3);
				bool isRefresh = LuaRef.lua_toboolean(L, 4);
				int systemId = LuaRef.xlua_tointeger(L, 5);
				RedDotNode o = redDotManager.RegistRedDotWithPrefix(key, check, isRefresh, systemId);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Func<RedDotNode, bool>>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				string key2 = Lua.lua_tostring(L, 2);
				Func<RedDotNode, bool> check2 = objectTranslator.GetDelegate<Func<RedDotNode, bool>>(L, 3);
				bool isRefresh2 = LuaRef.lua_toboolean(L, 4);
				RedDotNode o2 = redDotManager.RegistRedDotWithPrefix(key2, check2, isRefresh2);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Func<RedDotNode, bool>>(L, 3))
			{
				string key3 = Lua.lua_tostring(L, 2);
				Func<RedDotNode, bool> check3 = objectTranslator.GetDelegate<Func<RedDotNode, bool>>(L, 3);
				RedDotNode o3 = redDotManager.RegistRedDotWithPrefix(key3, check3);
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string key4 = Lua.lua_tostring(L, 2);
				RedDotNode o4 = redDotManager.RegistRedDotWithPrefix(key4);
				objectTranslator.Push(L, o4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.RedDotManager.RegistRedDotWithPrefix!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_root(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RedDotManager redDotManager = (RedDotManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, redDotManager.root);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_nodeMap(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RedDotManager redDotManager = (RedDotManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, redDotManager.nodeMap);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
