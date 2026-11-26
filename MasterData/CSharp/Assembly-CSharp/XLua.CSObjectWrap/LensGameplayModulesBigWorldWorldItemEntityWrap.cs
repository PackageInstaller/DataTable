using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldWorldItemEntityWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(WorldItemEntity);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 17, 5, 3);
		Utils.RegisterFunc(L, -3, "Ctor", _m_Ctor);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.RegisterFunc(L, -3, "PlayAnimation", _m_PlayAnimation);
		Utils.RegisterFunc(L, -3, "SetAnimatorSpeed", _m_SetAnimatorSpeed);
		Utils.RegisterFunc(L, -3, "SetOnUpdateFrame", _m_SetOnUpdateFrame);
		Utils.RegisterFunc(L, -3, "SetOnUpdate", _m_SetOnUpdate);
		Utils.RegisterFunc(L, -3, "SetOnUpdateEveryFrame", _m_SetOnUpdateEveryFrame);
		Utils.RegisterFunc(L, -3, "SetOnChangeAoiDistance", _m_SetOnChangeAoiDistance);
		Utils.RegisterFunc(L, -3, "SetOnUpdateItemEffect", _m_SetOnUpdateItemEffect);
		Utils.RegisterFunc(L, -3, "SetForceFilterUpdate", _m_SetForceFilterUpdate);
		Utils.RegisterFunc(L, -3, "SetUpdatePriority", _m_SetUpdatePriority);
		Utils.RegisterFunc(L, -3, "ConvertCollidersLayer", _m_ConvertCollidersLayer);
		Utils.RegisterFunc(L, -3, "OnUpdate", _m_OnUpdate);
		Utils.RegisterFunc(L, -3, "OnUpdateFrame", _m_OnUpdateFrame);
		Utils.RegisterFunc(L, -3, "SetObjActive", _m_SetObjActive);
		Utils.RegisterFunc(L, -3, "Transmit", _m_Transmit);
		Utils.RegisterFunc(L, -2, "className", _g_get_className);
		Utils.RegisterFunc(L, -2, "IsStartUpdate", _g_get_IsStartUpdate);
		Utils.RegisterFunc(L, -2, "data", _g_get_data);
		Utils.RegisterFunc(L, -2, "handler", _g_get_handler);
		Utils.RegisterFunc(L, -2, "m_WorldItemController", _g_get_m_WorldItemController);
		Utils.RegisterFunc(L, -1, "data", _s_set_data);
		Utils.RegisterFunc(L, -1, "handler", _s_set_handler);
		Utils.RegisterFunc(L, -1, "m_WorldItemController", _s_set_m_WorldItemController);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 3, 0, 0);
		Utils.RegisterObject(L, translator, -4, "WORLD_ITEM_COLLIDER_NAME", "pre_collider_isTrigger");
		Utils.RegisterObject(L, translator, -4, "ConvertColliderExceptLayers", WorldItemEntity.ConvertColliderExceptLayers);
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
				WorldItemEntity o = new WorldItemEntity();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.WorldItemEntity constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Ctor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldItemEntity worldItemEntity = (WorldItemEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<BaseData>(L, 2) && objectTranslator.Assignable<BaseHandler>(L, 3))
			{
				BaseData data = (BaseData)objectTranslator.GetObject(L, 2, typeof(BaseData));
				BaseHandler handler = (BaseHandler)objectTranslator.GetObject(L, 3, typeof(BaseHandler));
				worldItemEntity.Ctor(data, handler);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<BaseData>(L, 2))
			{
				BaseData data2 = (BaseData)objectTranslator.GetObject(L, 2, typeof(BaseData));
				worldItemEntity.Ctor(data2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.WorldItemEntity.Ctor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldItemEntity worldItemEntity = (WorldItemEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<EntityHandle>(L, 2) && objectTranslator.Assignable<CancellationToken?>(L, 3))
			{
				EntityHandle bindHandle = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				objectTranslator.Get(L, 3, out CancellationToken? v);
				UniTask uniTask = worldItemEntity.Initialize(bindHandle, v);
				objectTranslator.Push(L, uniTask);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle bindHandle2 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				UniTask uniTask2 = worldItemEntity.Initialize(bindHandle2);
				objectTranslator.Push(L, uniTask2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.WorldItemEntity.Initialize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnReset(IntPtr L)
	{
		try
		{
			((WorldItemEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayAnimation(IntPtr L)
	{
		try
		{
			WorldItemEntity worldItemEntity = (WorldItemEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string animName = Lua.lua_tostring(L, 2);
				int layer = LuaRef.xlua_tointeger(L, 3);
				float normalized = (float)LuaRef.lua_tonumber(L, 4);
				worldItemEntity.PlayAnimation(animName, layer, normalized);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string animName2 = Lua.lua_tostring(L, 2);
				int layer2 = LuaRef.xlua_tointeger(L, 3);
				worldItemEntity.PlayAnimation(animName2, layer2);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string animName3 = Lua.lua_tostring(L, 2);
				worldItemEntity.PlayAnimation(animName3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.WorldItemEntity.PlayAnimation!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAnimatorSpeed(IntPtr L)
	{
		try
		{
			WorldItemEntity worldItemEntity = (WorldItemEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float animatorSpeed = (float)LuaRef.lua_tonumber(L, 2);
			worldItemEntity.SetAnimatorSpeed(animatorSpeed);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetOnUpdateFrame(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldItemEntity worldItemEntity = (WorldItemEntity)objectTranslator.FastGetCSObj(L, 1);
			Action<float> onUpdateFrame = objectTranslator.GetDelegate<Action<float>>(L, 2);
			worldItemEntity.SetOnUpdateFrame(onUpdateFrame);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetOnUpdate(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldItemEntity worldItemEntity = (WorldItemEntity)objectTranslator.FastGetCSObj(L, 1);
			Action<float> onUpdate = objectTranslator.GetDelegate<Action<float>>(L, 2);
			worldItemEntity.SetOnUpdate(onUpdate);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetOnUpdateEveryFrame(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldItemEntity worldItemEntity = (WorldItemEntity)objectTranslator.FastGetCSObj(L, 1);
			Action<float> onUpdateEveryFrame = objectTranslator.GetDelegate<Action<float>>(L, 2);
			worldItemEntity.SetOnUpdateEveryFrame(onUpdateEveryFrame);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetOnChangeAoiDistance(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldItemEntity worldItemEntity = (WorldItemEntity)objectTranslator.FastGetCSObj(L, 1);
			Action<float> onChangeAoiDistance = objectTranslator.GetDelegate<Action<float>>(L, 2);
			worldItemEntity.SetOnChangeAoiDistance(onChangeAoiDistance);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetOnUpdateItemEffect(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldItemEntity worldItemEntity = (WorldItemEntity)objectTranslator.FastGetCSObj(L, 1);
			Action<float> onUpdateItemEffect = objectTranslator.GetDelegate<Action<float>>(L, 2);
			worldItemEntity.SetOnUpdateItemEffect(onUpdateItemEffect);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetForceFilterUpdate(IntPtr L)
	{
		try
		{
			WorldItemEntity worldItemEntity = (WorldItemEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool forceFilterUpdate = LuaRef.lua_toboolean(L, 2);
			worldItemEntity.SetForceFilterUpdate(forceFilterUpdate);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetUpdatePriority(IntPtr L)
	{
		try
		{
			WorldItemEntity worldItemEntity = (WorldItemEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool updatePriority = LuaRef.lua_toboolean(L, 2);
			worldItemEntity.SetUpdatePriority(updatePriority);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ConvertCollidersLayer(IntPtr L)
	{
		try
		{
			((WorldItemEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ConvertCollidersLayer();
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
			((WorldItemEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnUpdate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnUpdateFrame(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldItemEntity worldItemEntity = (WorldItemEntity)objectTranslator.FastGetCSObj(L, 1);
			EntityManager.FrameUpdateData frameUpdateData = (EntityManager.FrameUpdateData)objectTranslator.GetObject(L, 2, typeof(EntityManager.FrameUpdateData));
			worldItemEntity.OnUpdateFrame(frameUpdateData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetObjActive(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldItemEntity worldItemEntity = (WorldItemEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<EntityVisibleData.EEntityVisibleSourceType>(L, 3) && objectTranslator.Assignable<EEffectHiddenType>(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6))
			{
				bool active = LuaRef.lua_toboolean(L, 2);
				objectTranslator.Get(L, 3, out EntityVisibleData.EEntityVisibleSourceType v);
				objectTranslator.Get(L, 4, out EEffectHiddenType v2);
				int priority = LuaRef.xlua_tointeger(L, 5);
				int operaCount = LuaRef.xlua_tointeger(L, 6);
				worldItemEntity.SetObjActive(active, v, v2, priority, operaCount);
				return 0;
			}
			if (num == 5 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<EntityVisibleData.EEntityVisibleSourceType>(L, 3) && objectTranslator.Assignable<EEffectHiddenType>(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				bool active2 = LuaRef.lua_toboolean(L, 2);
				objectTranslator.Get(L, 3, out EntityVisibleData.EEntityVisibleSourceType v3);
				objectTranslator.Get(L, 4, out EEffectHiddenType v4);
				int priority2 = LuaRef.xlua_tointeger(L, 5);
				worldItemEntity.SetObjActive(active2, v3, v4, priority2);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<EntityVisibleData.EEntityVisibleSourceType>(L, 3) && objectTranslator.Assignable<EEffectHiddenType>(L, 4))
			{
				bool active3 = LuaRef.lua_toboolean(L, 2);
				objectTranslator.Get(L, 3, out EntityVisibleData.EEntityVisibleSourceType v5);
				objectTranslator.Get(L, 4, out EEffectHiddenType v6);
				worldItemEntity.SetObjActive(active3, v5, v6);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<EntityVisibleData.EEntityVisibleSourceType>(L, 3))
			{
				bool active4 = LuaRef.lua_toboolean(L, 2);
				objectTranslator.Get(L, 3, out EntityVisibleData.EEntityVisibleSourceType v7);
				worldItemEntity.SetObjActive(active4, v7);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.WorldItemEntity.SetObjActive!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Transmit(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldItemEntity worldItemEntity = (WorldItemEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ETransmitType v);
			ITransmitArgs args = (ITransmitArgs)objectTranslator.GetObject(L, 3, typeof(ITransmitArgs));
			worldItemEntity.Transmit(v, args);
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
			WorldItemEntity worldItemEntity = (WorldItemEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, worldItemEntity.className);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsStartUpdate(IntPtr L)
	{
		try
		{
			WorldItemEntity worldItemEntity = (WorldItemEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, worldItemEntity.IsStartUpdate);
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
			WorldItemEntity worldItemEntity = (WorldItemEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, worldItemEntity.data);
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
			WorldItemEntity worldItemEntity = (WorldItemEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, worldItemEntity.handler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_WorldItemController(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldItemEntity worldItemEntity = (WorldItemEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, worldItemEntity.m_WorldItemController);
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
			((WorldItemEntity)objectTranslator.FastGetCSObj(L, 1)).data = (WorldItemData)objectTranslator.GetObject(L, 2, typeof(WorldItemData));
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
			((WorldItemEntity)objectTranslator.FastGetCSObj(L, 1)).handler = (ItemHandler)objectTranslator.GetObject(L, 2, typeof(ItemHandler));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_WorldItemController(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((WorldItemEntity)objectTranslator.FastGetCSObj(L, 1)).m_WorldItemController = (WorldItemController)objectTranslator.GetObject(L, 2, typeof(WorldItemController));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
