using System;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class SDFGenorateToShaderWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(SDFGenorateToShader);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 2, 3, 3);
		Utils.RegisterFunc(L, -3, "GenerateSDFWithJFA", _m_GenerateSDFWithJFA);
		Utils.RegisterFunc(L, -3, "DestoryAssets", _m_DestoryAssets);
		Utils.RegisterFunc(L, -2, "inputTexture", _g_get_inputTexture);
		Utils.RegisterFunc(L, -2, "computeShader", _g_get_computeShader);
		Utils.RegisterFunc(L, -2, "targetMaterial", _g_get_targetMaterial);
		Utils.RegisterFunc(L, -1, "inputTexture", _s_set_inputTexture);
		Utils.RegisterFunc(L, -1, "computeShader", _s_set_computeShader);
		Utils.RegisterFunc(L, -1, "targetMaterial", _s_set_targetMaterial);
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
				SDFGenorateToShader o = new SDFGenorateToShader();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to SDFGenorateToShader constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GenerateSDFWithJFA(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RenderTexture o = ((SDFGenorateToShader)objectTranslator.FastGetCSObj(L, 1)).GenerateSDFWithJFA();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DestoryAssets(IntPtr L)
	{
		try
		{
			((SDFGenorateToShader)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DestoryAssets();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_inputTexture(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SDFGenorateToShader sDFGenorateToShader = (SDFGenorateToShader)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, sDFGenorateToShader.inputTexture);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_computeShader(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SDFGenorateToShader sDFGenorateToShader = (SDFGenorateToShader)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, sDFGenorateToShader.computeShader);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_targetMaterial(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SDFGenorateToShader sDFGenorateToShader = (SDFGenorateToShader)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, sDFGenorateToShader.targetMaterial);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_inputTexture(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((SDFGenorateToShader)objectTranslator.FastGetCSObj(L, 1)).inputTexture = (Texture2D)objectTranslator.GetObject(L, 2, typeof(Texture2D));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_computeShader(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((SDFGenorateToShader)objectTranslator.FastGetCSObj(L, 1)).computeShader = (ComputeShader)objectTranslator.GetObject(L, 2, typeof(ComputeShader));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_targetMaterial(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((SDFGenorateToShader)objectTranslator.FastGetCSObj(L, 1)).targetMaterial = (Material)objectTranslator.GetObject(L, 2, typeof(Material));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
