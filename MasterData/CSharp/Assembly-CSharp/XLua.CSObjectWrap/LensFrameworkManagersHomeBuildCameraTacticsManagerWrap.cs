using System;
using Lens.Framework.Managers;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkManagersHomeBuildCameraTacticsManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(HomeBuildCameraTacticsManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 1, 0, 0);
		Utils.RegisterFunc(L, -3, "SetHomeBuildData", _m_SetHomeBuildData);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 2, 0, 0);
		Utils.RegisterObject(L, translator, -4, "CAMERA_PREFAB_PATH", "Program/Camera/pre_collectionCamera.prefab");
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
				HomeBuildCameraTacticsManager o = new HomeBuildCameraTacticsManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.HomeBuildCameraTacticsManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetHomeBuildData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeBuildCameraTacticsManager homeBuildCameraTacticsManager = (HomeBuildCameraTacticsManager)objectTranslator.FastGetCSObj(L, 1);
			Transform targetTrans = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
			float distance = (float)LuaRef.lua_tonumber(L, 3);
			homeBuildCameraTacticsManager.SetHomeBuildData(targetTrans, distance);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
