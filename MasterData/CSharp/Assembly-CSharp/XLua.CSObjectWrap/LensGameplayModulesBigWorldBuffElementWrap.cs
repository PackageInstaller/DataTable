using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldBuffElementWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(BuffElement);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 11, 1, 1);
		Utils.RegisterFunc(L, -3, "BeforeExecute", _m_BeforeExecute);
		Utils.RegisterFunc(L, -3, "Execute", _m_Execute);
		Utils.RegisterFunc(L, -3, "RemoteExecute", _m_RemoteExecute);
		Utils.RegisterFunc(L, -3, "CollectAttributeEntries", _m_CollectAttributeEntries);
		Utils.RegisterFunc(L, -3, "OverrideAttributeEntries", _m_OverrideAttributeEntries);
		Utils.RegisterFunc(L, -3, "ExcuteBuffEffect", _m_ExcuteBuffEffect);
		Utils.RegisterFunc(L, -3, "OnValidatorEvent", _m_OnValidatorEvent);
		Utils.RegisterFunc(L, -3, "DecreaseLayer", _m_DecreaseLayer);
		Utils.RegisterFunc(L, -3, "Combine", _m_Combine);
		Utils.RegisterFunc(L, -3, "CopyTo", _m_CopyTo);
		Utils.RegisterFunc(L, -3, "SetChildElement", _m_SetChildElement);
		Utils.RegisterFunc(L, -2, "numberLayers", _g_get_numberLayers);
		Utils.RegisterFunc(L, -1, "numberLayers", _s_set_numberLayers);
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
				BuffElement o = new BuffElement();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.BuffElement constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BeforeExecute(IntPtr L)
	{
		try
		{
			bool value = ((BuffElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).BeforeExecute();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Execute(IntPtr L)
	{
		try
		{
			((BuffElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Execute();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoteExecute(IntPtr L)
	{
		try
		{
			((BuffElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RemoteExecute();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CollectAttributeEntries(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BuffElement buffElement = (BuffElement)objectTranslator.FastGetCSObj(L, 1);
			List<AttributeEntry> attributeEntries = (List<AttributeEntry>)objectTranslator.GetObject(L, 2, typeof(List<AttributeEntry>));
			buffElement.CollectAttributeEntries(attributeEntries);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OverrideAttributeEntries(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BuffElement buffElement = (BuffElement)objectTranslator.FastGetCSObj(L, 1);
			List<AttributeEntry> attributeEntries = (List<AttributeEntry>)objectTranslator.GetObject(L, 2, typeof(List<AttributeEntry>));
			buffElement.OverrideAttributeEntries(attributeEntries);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExcuteBuffEffect(IntPtr L)
	{
		try
		{
			BuffElement buffElement = (BuffElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int layer = LuaRef.xlua_tointeger(L, 2);
			buffElement.ExcuteBuffEffect(layer);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnValidatorEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BuffElement buffElement = (BuffElement)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EElementCountChangedEvent v);
			int cnt = LuaRef.xlua_tointeger(L, 3);
			buffElement.OnValidatorEvent(v, cnt);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DecreaseLayer(IntPtr L)
	{
		try
		{
			BuffElement buffElement = (BuffElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int count = LuaRef.xlua_tointeger(L, 2);
			buffElement.DecreaseLayer(count);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Combine(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BuffElement buffElement = (BuffElement)objectTranslator.FastGetCSObj(L, 1);
			IElement element = (IElement)objectTranslator.GetObject(L, 2, typeof(IElement));
			buffElement.Combine(element);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CopyTo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BuffElement buffElement = (BuffElement)objectTranslator.FastGetCSObj(L, 1);
			IElement element = (IElement)objectTranslator.GetObject(L, 2, typeof(IElement));
			buffElement.CopyTo(ref element);
			objectTranslator.PushAny(L, element);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetChildElement(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BuffElement buffElement = (BuffElement)objectTranslator.FastGetCSObj(L, 1);
			IElement childElement = (IElement)objectTranslator.GetObject(L, 2, typeof(IElement));
			buffElement.SetChildElement(childElement);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_numberLayers(IntPtr L)
	{
		try
		{
			BuffElement buffElement = (BuffElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, buffElement.numberLayers);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_numberLayers(IntPtr L)
	{
		try
		{
			((BuffElement)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).numberLayers = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
