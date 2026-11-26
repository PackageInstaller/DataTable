using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Lens.Gameplay.Modules.BigWorld;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldNpcEntityWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(NpcEntity);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 7, 3, 2);
		Utils.RegisterFunc(L, -3, "IsHeroNpc", _m_IsHeroNpc);
		Utils.RegisterFunc(L, -3, "Ctor", _m_Ctor);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "InitMoveType", _m_InitMoveType);
		Utils.RegisterFunc(L, -3, "IsIdle", _m_IsIdle);
		Utils.RegisterFunc(L, -3, "Transmit", _m_Transmit);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.RegisterFunc(L, -2, "className", _g_get_className);
		Utils.RegisterFunc(L, -2, "data", _g_get_data);
		Utils.RegisterFunc(L, -2, "handler", _g_get_handler);
		Utils.RegisterFunc(L, -1, "data", _s_set_data);
		Utils.RegisterFunc(L, -1, "handler", _s_set_handler);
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
				NpcEntity o = new NpcEntity();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.NpcEntity constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsHeroNpc(IntPtr L)
	{
		try
		{
			bool value = ((NpcEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsHeroNpc();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Ctor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NpcEntity npcEntity = (NpcEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<BaseData>(L, 2) && objectTranslator.Assignable<BaseHandler>(L, 3))
			{
				BaseData data = (BaseData)objectTranslator.GetObject(L, 2, typeof(BaseData));
				BaseHandler handler = (BaseHandler)objectTranslator.GetObject(L, 3, typeof(BaseHandler));
				npcEntity.Ctor(data, handler);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<BaseData>(L, 2))
			{
				BaseData data2 = (BaseData)objectTranslator.GetObject(L, 2, typeof(BaseData));
				npcEntity.Ctor(data2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.NpcEntity.Ctor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NpcEntity npcEntity = (NpcEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<EntityHandle>(L, 2) && objectTranslator.Assignable<CancellationToken?>(L, 3))
			{
				EntityHandle bindHandle = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				objectTranslator.Get(L, 3, out CancellationToken? v);
				UniTask uniTask = npcEntity.Initialize(bindHandle, v);
				objectTranslator.Push(L, uniTask);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle bindHandle2 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				UniTask uniTask2 = npcEntity.Initialize(bindHandle2);
				objectTranslator.Push(L, uniTask2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.NpcEntity.Initialize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitMoveType(IntPtr L)
	{
		try
		{
			((NpcEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).InitMoveType();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsIdle(IntPtr L)
	{
		try
		{
			bool value = ((NpcEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsIdle();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Transmit(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NpcEntity npcEntity = (NpcEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ETransmitType v);
			ITransmitArgs args = (ITransmitArgs)objectTranslator.GetObject(L, 3, typeof(ITransmitArgs));
			npcEntity.Transmit(v, args);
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
			((NpcEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_className(IntPtr L)
	{
		try
		{
			NpcEntity npcEntity = (NpcEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, npcEntity.className);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_data(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NpcEntity npcEntity = (NpcEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, npcEntity.data);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_handler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NpcEntity npcEntity = (NpcEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, npcEntity.handler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_data(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((NpcEntity)objectTranslator.FastGetCSObj(L, 1)).data = (NpcData)objectTranslator.GetObject(L, 2, typeof(NpcData));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_handler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((NpcEntity)objectTranslator.FastGetCSObj(L, 1)).handler = (NpcHandler)objectTranslator.GetObject(L, 2, typeof(NpcHandler));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
