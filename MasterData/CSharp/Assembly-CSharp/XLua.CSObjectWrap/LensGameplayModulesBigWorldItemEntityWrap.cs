using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Lens.Gameplay.Modules.BigWorld;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldItemEntityWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(ItemEntity);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 6, 3, 2);
		Utils.RegisterFunc(L, -3, "Ctor", _m_Ctor);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "OnBorn", _m_OnBorn);
		Utils.RegisterFunc(L, -3, "OnUpdate", _m_OnUpdate);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.RegisterFunc(L, -3, "StartDie", _m_StartDie);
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
				ItemEntity o = new ItemEntity();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.ItemEntity constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Ctor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ItemEntity itemEntity = (ItemEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<BaseData>(L, 2) && objectTranslator.Assignable<BaseHandler>(L, 3))
			{
				BaseData data = (BaseData)objectTranslator.GetObject(L, 2, typeof(BaseData));
				BaseHandler handler = (BaseHandler)objectTranslator.GetObject(L, 3, typeof(BaseHandler));
				itemEntity.Ctor(data, handler);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<BaseData>(L, 2))
			{
				BaseData data2 = (BaseData)objectTranslator.GetObject(L, 2, typeof(BaseData));
				itemEntity.Ctor(data2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.ItemEntity.Ctor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ItemEntity itemEntity = (ItemEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<EntityHandle>(L, 2) && objectTranslator.Assignable<CancellationToken?>(L, 3))
			{
				EntityHandle bindHandle = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				objectTranslator.Get(L, 3, out CancellationToken? v);
				UniTask uniTask = itemEntity.Initialize(bindHandle, v);
				objectTranslator.Push(L, uniTask);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle bindHandle2 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				UniTask uniTask2 = itemEntity.Initialize(bindHandle2);
				objectTranslator.Push(L, uniTask2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.ItemEntity.Initialize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnBorn(IntPtr L)
	{
		try
		{
			((ItemEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnBorn();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnUpdate(IntPtr L)
	{
		try
		{
			((ItemEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnUpdate();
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
			((ItemEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StartDie(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ItemEntity itemEntity = (ItemEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out CommonSummonAgent.ESummonDieType v);
			itemEntity.StartDie(v);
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
			ItemEntity itemEntity = (ItemEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, itemEntity.className);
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
			ItemEntity itemEntity = (ItemEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, itemEntity.data);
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
			ItemEntity itemEntity = (ItemEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, itemEntity.handler);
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
			((ItemEntity)objectTranslator.FastGetCSObj(L, 1)).data = (ItemData)objectTranslator.GetObject(L, 2, typeof(ItemData));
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
			((ItemEntity)objectTranslator.FastGetCSObj(L, 1)).handler = (ItemHandler)objectTranslator.GetObject(L, 2, typeof(ItemHandler));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
