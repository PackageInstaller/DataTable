using System;
using Lens.Gameplay.Modules.BigWorld;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldBulletEntityWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(BulletEntity);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 5, 3, 0);
		Utils.RegisterFunc(L, -3, "Ctor", _m_Ctor);
		Utils.RegisterFunc(L, -3, "OnUpdate", _m_OnUpdate);
		Utils.RegisterFunc(L, -3, "OnLateUpdate", _m_OnLateUpdate);
		Utils.RegisterFunc(L, -3, "LateUpdate_TransformLerp", _m_LateUpdate_TransformLerp);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.RegisterFunc(L, -2, "className", _g_get_className);
		Utils.RegisterFunc(L, -2, "data", _g_get_data);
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
				BulletEntity o = new BulletEntity();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.BulletEntity constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Ctor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BulletEntity bulletEntity = (BulletEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<BaseData>(L, 2) && objectTranslator.Assignable<BaseHandler>(L, 3))
			{
				BaseData data = (BaseData)objectTranslator.GetObject(L, 2, typeof(BaseData));
				BaseHandler handler = (BaseHandler)objectTranslator.GetObject(L, 3, typeof(BaseHandler));
				bulletEntity.Ctor(data, handler);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<BaseData>(L, 2))
			{
				BaseData data2 = (BaseData)objectTranslator.GetObject(L, 2, typeof(BaseData));
				bulletEntity.Ctor(data2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.BulletEntity.Ctor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnUpdate(IntPtr L)
	{
		try
		{
			((BulletEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnUpdate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnLateUpdate(IntPtr L)
	{
		try
		{
			((BulletEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnLateUpdate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LateUpdate_TransformLerp(IntPtr L)
	{
		try
		{
			((BulletEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LateUpdate_TransformLerp();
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
			((BulletEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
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
			BulletEntity bulletEntity = (BulletEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, bulletEntity.className);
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
			BulletEntity bulletEntity = (BulletEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, bulletEntity.data);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
