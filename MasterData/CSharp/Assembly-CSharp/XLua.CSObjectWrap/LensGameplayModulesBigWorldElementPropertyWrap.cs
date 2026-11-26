using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldElementPropertyWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(ElementProperty);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 15, 5, 0);
		Utils.RegisterFunc(L, -3, "HasTargetElementType", _m_HasTargetElementType);
		Utils.RegisterFunc(L, -3, "CanCounterDamage", _m_CanCounterDamage);
		Utils.RegisterFunc(L, -3, "GetExistElement", _m_GetExistElement);
		Utils.RegisterFunc(L, -3, "GetExistByUniqueId", _m_GetExistByUniqueId);
		Utils.RegisterFunc(L, -3, "GetElementsNum", _m_GetElementsNum);
		Utils.RegisterFunc(L, -3, "GetExistElementCount", _m_GetExistElementCount);
		Utils.RegisterFunc(L, -3, "HasElementTag", _m_HasElementTag);
		Utils.RegisterFunc(L, -3, "hasElementTagCount", _m_hasElementTagCount);
		Utils.RegisterFunc(L, -3, "GetElementIdsByTag", _m_GetElementIdsByTag);
		Utils.RegisterFunc(L, -3, "SetElementType", _m_SetElementType);
		Utils.RegisterFunc(L, -3, "ClearElementType", _m_ClearElementType);
		Utils.RegisterFunc(L, -3, "SetAddResonanceId", _m_SetAddResonanceId);
		Utils.RegisterFunc(L, -3, "SetMinusResonanceId", _m_SetMinusResonanceId);
		Utils.RegisterFunc(L, -3, "Init", _m_Init);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.RegisterFunc(L, -2, "entityElementType", _g_get_entityElementType);
		Utils.RegisterFunc(L, -2, "addResonanceId", _g_get_addResonanceId);
		Utils.RegisterFunc(L, -2, "minusResonanceId", _g_get_minusResonanceId);
		Utils.RegisterFunc(L, -2, "existElements", _g_get_existElements);
		Utils.RegisterFunc(L, -2, "injectedElements", _g_get_injectedElements);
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
				ElementProperty o = new ElementProperty();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.ElementProperty constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasTargetElementType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ElementProperty elementProperty = (ElementProperty)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EDamageElementalType>(L, 2))
			{
				objectTranslator.Get(L, 2, out EDamageElementalType v);
				bool value = elementProperty.HasTargetElementType(v);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<EEntityElementalType>(L, 2))
			{
				objectTranslator.Get(L, 2, out EEntityElementalType v2);
				bool value2 = elementProperty.HasTargetElementType(v2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.ElementProperty.HasTargetElementType!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CanCounterDamage(IntPtr L)
	{
		throw new NotImplementedException();
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetExistElement(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ElementProperty elementProperty = (ElementProperty)objectTranslator.FastGetCSObj(L, 1);
			int elementId = LuaRef.xlua_tointeger(L, 2);
			BaseElement existElement = elementProperty.GetExistElement(elementId);
			objectTranslator.Push(L, existElement);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetExistByUniqueId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ElementProperty elementProperty = (ElementProperty)objectTranslator.FastGetCSObj(L, 1);
			ulong uniqueId = LuaRef.lua_touint64(L, 2);
			BaseElement existByUniqueId = elementProperty.GetExistByUniqueId(uniqueId);
			objectTranslator.Push(L, existByUniqueId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetElementsNum(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ElementProperty elementProperty = (ElementProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EElementTag v);
			int elementsNum = elementProperty.GetElementsNum(v);
			LuaRef.xlua_pushinteger(L, elementsNum);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetExistElementCount(IntPtr L)
	{
		try
		{
			ElementProperty elementProperty = (ElementProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int elementId = LuaRef.xlua_tointeger(L, 2);
			int existElementCount = elementProperty.GetExistElementCount(elementId);
			LuaRef.xlua_pushinteger(L, existElementCount);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasElementTag(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ElementProperty elementProperty = (ElementProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EElementTag v);
			bool value = elementProperty.HasElementTag(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_hasElementTagCount(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ElementProperty elementProperty = (ElementProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EElementTag v);
			int value = elementProperty.hasElementTagCount(v);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetElementIdsByTag(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ElementProperty elementProperty = (ElementProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EElementTag v);
			List<int> elementIdsByTag = elementProperty.GetElementIdsByTag(v);
			objectTranslator.Push(L, elementIdsByTag);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetElementType(IntPtr L)
	{
		try
		{
			ElementProperty elementProperty = (ElementProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int elementType = LuaRef.xlua_tointeger(L, 2);
			elementProperty.SetElementType(elementType);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearElementType(IntPtr L)
	{
		try
		{
			((ElementProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearElementType();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAddResonanceId(IntPtr L)
	{
		try
		{
			ElementProperty elementProperty = (ElementProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int addResonanceId = LuaRef.xlua_tointeger(L, 2);
			elementProperty.SetAddResonanceId(addResonanceId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetMinusResonanceId(IntPtr L)
	{
		try
		{
			ElementProperty elementProperty = (ElementProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int minusResonanceId = LuaRef.xlua_tointeger(L, 2);
			elementProperty.SetMinusResonanceId(minusResonanceId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Init(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ElementProperty elementProperty = (ElementProperty)objectTranslator.FastGetCSObj(L, 1);
			List<TElementParams> eles = (List<TElementParams>)objectTranslator.GetObject(L, 2, typeof(List<TElementParams>));
			int configID = LuaRef.xlua_tointeger(L, 3);
			elementProperty.Init(eles, configID);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnReset(IntPtr L)
	{
		try
		{
			((ElementProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_entityElementType(IntPtr L)
	{
		try
		{
			ElementProperty elementProperty = (ElementProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, elementProperty.entityElementType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_addResonanceId(IntPtr L)
	{
		try
		{
			ElementProperty elementProperty = (ElementProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, elementProperty.addResonanceId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_minusResonanceId(IntPtr L)
	{
		try
		{
			ElementProperty elementProperty = (ElementProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, elementProperty.minusResonanceId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_existElements(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ElementProperty elementProperty = (ElementProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, elementProperty.existElements);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_injectedElements(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ElementProperty elementProperty = (ElementProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, elementProperty.injectedElements);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
