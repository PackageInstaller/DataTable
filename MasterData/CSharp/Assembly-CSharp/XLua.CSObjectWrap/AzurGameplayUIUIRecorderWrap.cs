using System;
using Azur.Gameplay;
using Azur.Gameplay.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayUIUIRecorderWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(UIRecorder);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 7, 9, 0);
		Utils.RegisterFunc(L, -3, "LoadInputActions", _m_LoadInputActions);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "RefreshMask", _m_RefreshMask);
		Utils.RegisterFunc(L, -3, "GetMemoryWeight", _m_GetMemoryWeight);
		Utils.RegisterFunc(L, -3, "GetPageDefaultMemoryWeight", _m_GetPageDefaultMemoryWeight);
		Utils.RegisterFunc(L, -3, "GetSceneUIDefaultMemoryWeight", _m_GetSceneUIDefaultMemoryWeight);
		Utils.RegisterFunc(L, -3, "GetLayerRootBaseOrder", _m_GetLayerRootBaseOrder);
		Utils.RegisterFunc(L, -2, "root", _g_get_root);
		Utils.RegisterFunc(L, -2, "mask", _g_get_mask);
		Utils.RegisterFunc(L, -2, "canvas", _g_get_canvas);
		Utils.RegisterFunc(L, -2, "canvasScaler", _g_get_canvasScaler);
		Utils.RegisterFunc(L, -2, "configMap", _g_get_configMap);
		Utils.RegisterFunc(L, -2, "mouduleConfigMap", _g_get_mouduleConfigMap);
		Utils.RegisterFunc(L, -2, "shorCutInputMap", _g_get_shorCutInputMap);
		Utils.RegisterFunc(L, -2, "waterMarkMask", _g_get_waterMarkMask);
		Utils.RegisterFunc(L, -2, "maskState", _g_get_maskState);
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
				UIRecorder o = new UIRecorder();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.UI.UIRecorder constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadInputActions(IntPtr L)
	{
		try
		{
			((UIRecorder)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LoadInputActions();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			((UIRecorder)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Initialize();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshMask(IntPtr L)
	{
		try
		{
			UIRecorder uIRecorder = (UIRecorder)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string pageName = Lua.lua_tostring(L, 2);
			bool isShow = LuaRef.lua_toboolean(L, 3);
			bool value = uIRecorder.RefreshMask(pageName, isShow);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMemoryWeight(IntPtr L)
	{
		try
		{
			int memoryWeight = ((UIRecorder)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetMemoryWeight();
			LuaRef.xlua_pushinteger(L, memoryWeight);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPageDefaultMemoryWeight(IntPtr L)
	{
		try
		{
			int pageDefaultMemoryWeight = ((UIRecorder)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetPageDefaultMemoryWeight();
			LuaRef.xlua_pushinteger(L, pageDefaultMemoryWeight);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSceneUIDefaultMemoryWeight(IntPtr L)
	{
		try
		{
			int sceneUIDefaultMemoryWeight = ((UIRecorder)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetSceneUIDefaultMemoryWeight();
			LuaRef.xlua_pushinteger(L, sceneUIDefaultMemoryWeight);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLayerRootBaseOrder(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIRecorder uIRecorder = (UIRecorder)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EUILayerOrder v);
			int layerRootBaseOrder = uIRecorder.GetLayerRootBaseOrder(v);
			LuaRef.xlua_pushinteger(L, layerRootBaseOrder);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_root(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIRecorder uIRecorder = (UIRecorder)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, uIRecorder.root);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mask(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIRecorder uIRecorder = (UIRecorder)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, uIRecorder.mask);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_canvas(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIRecorder uIRecorder = (UIRecorder)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, uIRecorder.canvas);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_canvasScaler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIRecorder uIRecorder = (UIRecorder)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, uIRecorder.canvasScaler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_configMap(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIRecorder uIRecorder = (UIRecorder)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, uIRecorder.configMap);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mouduleConfigMap(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIRecorder uIRecorder = (UIRecorder)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, uIRecorder.mouduleConfigMap);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_shorCutInputMap(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIRecorder uIRecorder = (UIRecorder)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, uIRecorder.shorCutInputMap);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_waterMarkMask(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIRecorder uIRecorder = (UIRecorder)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, uIRecorder.waterMarkMask);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_maskState(IntPtr L)
	{
		try
		{
			UIRecorder uIRecorder = (UIRecorder)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, uIRecorder.maskState);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
