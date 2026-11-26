using System;
using Azur.Gameplay.Graph.BevTree;
using Azur.Gameplay.Table;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldHomePetDataWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(HomePetData);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 8, 4, 2);
		Utils.RegisterFunc(L, -3, "SetCreateHomePetData", _m_SetCreateHomePetData);
		Utils.RegisterFunc(L, -3, "SetPetObject", _m_SetPetObject);
		Utils.RegisterFunc(L, -3, "GetPetObject", _m_GetPetObject);
		Utils.RegisterFunc(L, -3, "GetModelPath", _m_GetModelPath);
		Utils.RegisterFunc(L, -3, "SetPetConfig", _m_SetPetConfig);
		Utils.RegisterFunc(L, -3, "GetNextTarget", _m_GetNextTarget);
		Utils.RegisterFunc(L, -3, "GetCanteenWalkBlock", _m_GetCanteenWalkBlock);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.RegisterFunc(L, -2, "createHomePetData", _g_get_createHomePetData);
		Utils.RegisterFunc(L, -2, "petConfig", _g_get_petConfig);
		Utils.RegisterFunc(L, -2, "birthPos", _g_get_birthPos);
		Utils.RegisterFunc(L, -2, "birthRot", _g_get_birthRot);
		Utils.RegisterFunc(L, -1, "birthPos", _s_set_birthPos);
		Utils.RegisterFunc(L, -1, "birthRot", _s_set_birthRot);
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
				HomePetData o = new HomePetData();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.HomePetData constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCreateHomePetData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomePetData homePetData = (HomePetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EntityManager.CreateHomePetData v);
			homePetData.SetCreateHomePetData(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPetObject(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomePetData homePetData = (HomePetData)objectTranslator.FastGetCSObj(L, 1);
			HomePet petObject = (HomePet)objectTranslator.GetObject(L, 2, typeof(HomePet));
			homePetData.SetPetObject(petObject);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPetObject(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomePet petObject = ((HomePetData)objectTranslator.FastGetCSObj(L, 1)).GetPetObject();
			objectTranslator.Push(L, petObject);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetModelPath(IntPtr L)
	{
		try
		{
			string modelPath = ((HomePetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetModelPath();
			Lua.lua_pushstring(L, modelPath);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPetConfig(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomePetData homePetData = (HomePetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out TDPet v);
			homePetData.SetPetConfig(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNextTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomePetData homePetData = (HomePetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out HomeGetNextTarget.ETargetKind v);
			Vector3 nextTarget = homePetData.GetNextTarget(v, out var resultPetRotation, out var hasError);
			objectTranslator.PushUnityEngineVector3(L, nextTarget);
			objectTranslator.PushUnityEngineVector3(L, resultPetRotation);
			LuaRef.lua_pushboolean(L, hasError);
			return 3;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCanteenWalkBlock(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Vector3 canteenWalkBlock = ((HomePetData)objectTranslator.FastGetCSObj(L, 1)).GetCanteenWalkBlock(out var resultPetRotation, out var findPosition);
			objectTranslator.PushUnityEngineVector3(L, canteenWalkBlock);
			objectTranslator.PushUnityEngineVector3(L, resultPetRotation);
			LuaRef.lua_pushboolean(L, findPosition);
			return 3;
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
			((HomePetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_createHomePetData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomePetData homePetData = (HomePetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homePetData.createHomePetData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_petConfig(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomePetData homePetData = (HomePetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homePetData.petConfig);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_birthPos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomePetData homePetData = (HomePetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, homePetData.birthPos);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_birthRot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomePetData homePetData = (HomePetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, homePetData.birthRot);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_birthPos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomePetData homePetData = (HomePetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			homePetData.birthPos = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_birthRot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomePetData homePetData = (HomePetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			homePetData.birthRot = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
