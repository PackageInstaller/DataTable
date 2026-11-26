using System;
using Lens.Framework.Utility;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUtilityGamepadUtilityWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(GamepadUtility);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 4, 0, 0);
		Utils.RegisterFunc(L, -4, "SimulateClick", _m_SimulateClick_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetUIGameObjectAtPoint", _m_GetUIGameObjectAtPoint_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetCurrentSelectedGameObject", _m_GetCurrentSelectedGameObject_xlua_st_);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Lens.Framework.Utility.GamepadUtility does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SimulateClick_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out Vector2 val);
			GamepadUtility.SimulateClick(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetUIGameObjectAtPoint_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Vector2>(L, 1) && objectTranslator.Assignable<GameObject>(L, 2))
			{
				objectTranslator.Get(L, 1, out Vector2 val);
				GameObject container = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
				GameObject uIGameObjectAtPoint = GamepadUtility.GetUIGameObjectAtPoint(val, container);
				objectTranslator.Push(L, uIGameObjectAtPoint);
				return 1;
			}
			if (num == 1 && objectTranslator.Assignable<Vector2>(L, 1))
			{
				objectTranslator.Get(L, 1, out Vector2 val2);
				GameObject uIGameObjectAtPoint2 = GamepadUtility.GetUIGameObjectAtPoint(val2);
				objectTranslator.Push(L, uIGameObjectAtPoint2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Utility.GamepadUtility.GetUIGameObjectAtPoint!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentSelectedGameObject_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			GameObject currentSelectedGameObject = GamepadUtility.GetCurrentSelectedGameObject();
			objectTranslator.Push(L, currentSelectedGameObject);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
