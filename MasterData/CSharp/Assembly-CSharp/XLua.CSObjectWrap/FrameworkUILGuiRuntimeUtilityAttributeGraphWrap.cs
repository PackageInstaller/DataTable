using System;
using Framework.UI.LGui.Runtime.Utility;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class FrameworkUILGuiRuntimeUtilityAttributeGraphWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(AttributeGraph);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 1, 2, 2);
		Utils.RegisterFunc(L, -3, "ReBuildGraph", _m_ReBuildGraph);
		Utils.RegisterFunc(L, -2, "m_color", _g_get_m_color);
		Utils.RegisterFunc(L, -2, "pos", _g_get_pos);
		Utils.RegisterFunc(L, -1, "m_color", _s_set_m_color);
		Utils.RegisterFunc(L, -1, "pos", _s_set_pos);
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
				AttributeGraph o = new AttributeGraph();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Framework.UI.LGui.Runtime.Utility.AttributeGraph constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReBuildGraph(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AttributeGraph attributeGraph = (AttributeGraph)objectTranslator.FastGetCSObj(L, 1);
			float[] pos = (float[])objectTranslator.GetObject(L, 2, typeof(float[]));
			attributeGraph.ReBuildGraph(pos);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_color(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AttributeGraph attributeGraph = (AttributeGraph)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineColor(L, attributeGraph.m_color);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_pos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AttributeGraph attributeGraph = (AttributeGraph)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, attributeGraph.pos);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_color(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AttributeGraph attributeGraph = (AttributeGraph)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Color val);
			attributeGraph.m_color = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_pos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AttributeGraph)objectTranslator.FastGetCSObj(L, 1)).pos = (float[])objectTranslator.GetObject(L, 2, typeof(float[]));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
