using System;
using System.Threading;
using Azur.Gameplay.Core;
using Azur.Gameplay.World.Service;
using Cysharp.Threading.Tasks;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldMonsterEntityWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(MonsterEntity);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 35, 5, 2);
		Utils.RegisterFunc(L, -3, "Ctor", _m_Ctor);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "CutToBattleAsync", _m_CutToBattleAsync);
		Utils.RegisterFunc(L, -3, "CutToBattle", _m_CutToBattle);
		Utils.RegisterFunc(L, -3, "CutToWorldAsync", _m_CutToWorldAsync);
		Utils.RegisterFunc(L, -3, "CutToWorld", _m_CutToWorld);
		Utils.RegisterFunc(L, -3, "CutToBattlePerform", _m_CutToBattlePerform);
		Utils.RegisterFunc(L, -3, "CutOutBattlePerform", _m_CutOutBattlePerform);
		Utils.RegisterFunc(L, -3, "CutToFlightGameplay", _m_CutToFlightGameplay);
		Utils.RegisterFunc(L, -3, "CutOutFlightGameplay", _m_CutOutFlightGameplay);
		Utils.RegisterFunc(L, -3, "ResetMonsterState", _m_ResetMonsterState);
		Utils.RegisterFunc(L, -3, "CutInBattleAnimator", _m_CutInBattleAnimator);
		Utils.RegisterFunc(L, -3, "CutOutBattleAnimator", _m_CutOutBattleAnimator);
		Utils.RegisterFunc(L, -3, "SetBattleBloodShow", _m_SetBattleBloodShow);
		Utils.RegisterFunc(L, -3, "OnUpdate", _m_OnUpdate);
		Utils.RegisterFunc(L, -3, "BornToWorld", _m_BornToWorld);
		Utils.RegisterFunc(L, -3, "BornToBattle", _m_BornToBattle);
		Utils.RegisterFunc(L, -3, "IsInBornToBattle", _m_IsInBornToBattle);
		Utils.RegisterFunc(L, -3, "OnDead", _m_OnDead);
		Utils.RegisterFunc(L, -3, "GetMonsterScene", _m_GetMonsterScene);
		Utils.RegisterFunc(L, -3, "SetFlashEffectActive", _m_SetFlashEffectActive);
		Utils.RegisterFunc(L, -3, "Disappear", _m_Disappear);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.RegisterFunc(L, -3, "OnSyncServerData", _m_OnSyncServerData);
		Utils.RegisterFunc(L, -3, "GetColliderRadius", _m_GetColliderRadius);
		Utils.RegisterFunc(L, -3, "GetColliderCenter", _m_GetColliderCenter);
		Utils.RegisterFunc(L, -3, "SetMovementControlType", _m_SetMovementControlType);
		Utils.RegisterFunc(L, -3, "SetBornSkillShow", _m_SetBornSkillShow);
		Utils.RegisterFunc(L, -3, "HandlePlayerInput", _m_HandlePlayerInput);
		Utils.RegisterFunc(L, -3, "GetIndicatorInfo", _m_GetIndicatorInfo);
		Utils.RegisterFunc(L, -3, "CanBeChosen", _m_CanBeChosen);
		Utils.RegisterFunc(L, -3, "RefreshEnemyGroupControlState", _m_RefreshEnemyGroupControlState);
		Utils.RegisterFunc(L, -3, "OnReceiveBloodShow", _m_OnReceiveBloodShow);
		Utils.RegisterFunc(L, -3, "OpenRecoverBloodShow", _m_OpenRecoverBloodShow);
		Utils.RegisterFunc(L, -3, "CloseRecoverBloodShow", _m_CloseRecoverBloodShow);
		Utils.RegisterFunc(L, -2, "className", _g_get_className);
		Utils.RegisterFunc(L, -2, "defaultUpdatePriorityDistance", _g_get_defaultUpdatePriorityDistance);
		Utils.RegisterFunc(L, -2, "IsInBattle", _g_get_IsInBattle);
		Utils.RegisterFunc(L, -2, "data", _g_get_data);
		Utils.RegisterFunc(L, -2, "handler", _g_get_handler);
		Utils.RegisterFunc(L, -1, "data", _s_set_data);
		Utils.RegisterFunc(L, -1, "handler", _s_set_handler);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 1, 1);
		Utils.RegisterFunc(L, -2, "CanOpenMonsterState", _g_get_CanOpenMonsterState);
		Utils.RegisterFunc(L, -1, "CanOpenMonsterState", _s_set_CanOpenMonsterState);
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
				MonsterEntity o = new MonsterEntity();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.MonsterEntity constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Ctor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MonsterEntity monsterEntity = (MonsterEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<BaseData>(L, 2) && objectTranslator.Assignable<BaseHandler>(L, 3))
			{
				BaseData data = (BaseData)objectTranslator.GetObject(L, 2, typeof(BaseData));
				BaseHandler handler = (BaseHandler)objectTranslator.GetObject(L, 3, typeof(BaseHandler));
				monsterEntity.Ctor(data, handler);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<BaseData>(L, 2))
			{
				BaseData data2 = (BaseData)objectTranslator.GetObject(L, 2, typeof(BaseData));
				monsterEntity.Ctor(data2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.MonsterEntity.Ctor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MonsterEntity monsterEntity = (MonsterEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<EntityHandle>(L, 2) && objectTranslator.Assignable<CancellationToken?>(L, 3))
			{
				EntityHandle bindHandle = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				objectTranslator.Get(L, 3, out CancellationToken? v);
				UniTask uniTask = monsterEntity.Initialize(bindHandle, v);
				objectTranslator.Push(L, uniTask);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle bindHandle2 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				UniTask uniTask2 = monsterEntity.Initialize(bindHandle2);
				objectTranslator.Push(L, uniTask2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.MonsterEntity.Initialize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CutToBattleAsync(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MonsterEntity monsterEntity = (MonsterEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<CancellationToken?>(L, 2))
			{
				objectTranslator.Get(L, 2, out CancellationToken? v);
				UniTask uniTask = monsterEntity.CutToBattleAsync(v);
				objectTranslator.Push(L, uniTask);
				return 1;
			}
			if (num == 1)
			{
				UniTask uniTask2 = monsterEntity.CutToBattleAsync();
				objectTranslator.Push(L, uniTask2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.MonsterEntity.CutToBattleAsync!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CutToBattle(IntPtr L)
	{
		try
		{
			((MonsterEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CutToBattle();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CutToWorldAsync(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MonsterEntity monsterEntity = (MonsterEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<CancellationToken?>(L, 2))
			{
				objectTranslator.Get(L, 2, out CancellationToken? v);
				UniTask uniTask = monsterEntity.CutToWorldAsync(v);
				objectTranslator.Push(L, uniTask);
				return 1;
			}
			if (num == 1)
			{
				UniTask uniTask2 = monsterEntity.CutToWorldAsync();
				objectTranslator.Push(L, uniTask2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.MonsterEntity.CutToWorldAsync!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CutToWorld(IntPtr L)
	{
		try
		{
			((MonsterEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CutToWorld();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CutToBattlePerform(IntPtr L)
	{
		try
		{
			((MonsterEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CutToBattlePerform();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CutOutBattlePerform(IntPtr L)
	{
		try
		{
			((MonsterEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CutOutBattlePerform();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CutToFlightGameplay(IntPtr L)
	{
		try
		{
			((MonsterEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CutToFlightGameplay();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CutOutFlightGameplay(IntPtr L)
	{
		try
		{
			((MonsterEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CutOutFlightGameplay();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetMonsterState(IntPtr L)
	{
		try
		{
			((MonsterEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetMonsterState();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CutInBattleAnimator(IntPtr L)
	{
		try
		{
			((MonsterEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CutInBattleAnimator();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CutOutBattleAnimator(IntPtr L)
	{
		try
		{
			((MonsterEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CutOutBattleAnimator();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetBattleBloodShow(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MonsterEntity monsterEntity = (MonsterEntity)objectTranslator.FastGetCSObj(L, 1);
			bool show = LuaRef.lua_toboolean(L, 2);
			objectTranslator.Get(L, 3, out VisibleConst.EBattleBloodShowReason v);
			monsterEntity.SetBattleBloodShow(show, v);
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
			((MonsterEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnUpdate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BornToWorld(IntPtr L)
	{
		try
		{
			((MonsterEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).BornToWorld();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BornToBattle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MonsterEntity monsterEntity = (MonsterEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Action>(L, 3))
			{
				bool hasDelay = LuaRef.lua_toboolean(L, 2);
				Action endCall = objectTranslator.GetDelegate<Action>(L, 3);
				monsterEntity.BornToBattle(hasDelay, endCall);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool hasDelay2 = LuaRef.lua_toboolean(L, 2);
				monsterEntity.BornToBattle(hasDelay2);
				return 0;
			}
			if (num == 1)
			{
				monsterEntity.BornToBattle();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.MonsterEntity.BornToBattle!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsInBornToBattle(IntPtr L)
	{
		try
		{
			bool value = ((MonsterEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsInBornToBattle();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnDead(IntPtr L)
	{
		try
		{
			((MonsterEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnDead();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMonsterScene(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EEntityScene monsterScene = ((MonsterEntity)objectTranslator.FastGetCSObj(L, 1)).GetMonsterScene();
			objectTranslator.Push(L, monsterScene);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetFlashEffectActive(IntPtr L)
	{
		try
		{
			MonsterEntity monsterEntity = (MonsterEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool flashEffectActive = LuaRef.lua_toboolean(L, 2);
				monsterEntity.SetFlashEffectActive(flashEffectActive);
				return 0;
			}
			if (num == 1)
			{
				monsterEntity.SetFlashEffectActive();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.MonsterEntity.SetFlashEffectActive!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Disappear(IntPtr L)
	{
		try
		{
			MonsterEntity monsterEntity = (MonsterEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float disappearTime = (float)LuaRef.lua_tonumber(L, 2);
			monsterEntity.Disappear(disappearTime);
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
			((MonsterEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSyncServerData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MonsterEntity monsterEntity = (MonsterEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ESyncServerDataType v);
			BaseServerData serverData = (BaseServerData)objectTranslator.GetObject(L, 3, typeof(BaseServerData));
			monsterEntity.OnSyncServerData(v, serverData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetColliderRadius(IntPtr L)
	{
		try
		{
			float colliderRadius = ((MonsterEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetColliderRadius();
			LuaRef.lua_pushnumber(L, colliderRadius);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetColliderCenter(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Vector3 colliderCenter = ((MonsterEntity)objectTranslator.FastGetCSObj(L, 1)).GetColliderCenter();
			objectTranslator.PushUnityEngineVector3(L, colliderCenter);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetMovementControlType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MonsterEntity monsterEntity = (MonsterEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EMovementDirectionType v);
			monsterEntity.SetMovementControlType(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetBornSkillShow(IntPtr L)
	{
		try
		{
			((MonsterEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetBornSkillShow();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HandlePlayerInput(IntPtr L)
	{
		try
		{
			((MonsterEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).HandlePlayerInput();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIndicatorInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MonsterEntity monsterEntity = (MonsterEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				float widthScale = (float)LuaRef.lua_tonumber(L, 2);
				float heightScale = (float)LuaRef.lua_tonumber(L, 3);
				MonsterEntity.IndicatorInfo indicatorInfo = monsterEntity.GetIndicatorInfo(widthScale, heightScale);
				objectTranslator.Push(L, indicatorInfo);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				float widthScale2 = (float)LuaRef.lua_tonumber(L, 2);
				MonsterEntity.IndicatorInfo indicatorInfo2 = monsterEntity.GetIndicatorInfo(widthScale2);
				objectTranslator.Push(L, indicatorInfo2);
				return 1;
			}
			if (num == 1)
			{
				MonsterEntity.IndicatorInfo indicatorInfo3 = monsterEntity.GetIndicatorInfo();
				objectTranslator.Push(L, indicatorInfo3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.MonsterEntity.GetIndicatorInfo!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CanBeChosen(IntPtr L)
	{
		try
		{
			bool value = ((MonsterEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CanBeChosen();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshEnemyGroupControlState(IntPtr L)
	{
		try
		{
			((MonsterEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RefreshEnemyGroupControlState();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnReceiveBloodShow(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MonsterEntity monsterEntity = (MonsterEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EServiceEvent v);
			VarList args = (VarList)objectTranslator.GetObject(L, 3, typeof(VarList));
			monsterEntity.OnReceiveBloodShow(v, args);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OpenRecoverBloodShow(IntPtr L)
	{
		try
		{
			((MonsterEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OpenRecoverBloodShow();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CloseRecoverBloodShow(IntPtr L)
	{
		try
		{
			((MonsterEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CloseRecoverBloodShow();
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
			MonsterEntity monsterEntity = (MonsterEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, monsterEntity.className);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_defaultUpdatePriorityDistance(IntPtr L)
	{
		try
		{
			MonsterEntity monsterEntity = (MonsterEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, monsterEntity.defaultUpdatePriorityDistance);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsInBattle(IntPtr L)
	{
		try
		{
			MonsterEntity monsterEntity = (MonsterEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, monsterEntity.IsInBattle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CanOpenMonsterState(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, MonsterEntity.CanOpenMonsterState);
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
			MonsterEntity monsterEntity = (MonsterEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, monsterEntity.data);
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
			MonsterEntity monsterEntity = (MonsterEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, monsterEntity.handler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_CanOpenMonsterState(IntPtr L)
	{
		try
		{
			MonsterEntity.CanOpenMonsterState = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_data(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((MonsterEntity)objectTranslator.FastGetCSObj(L, 1)).data = (MonsterData)objectTranslator.GetObject(L, 2, typeof(MonsterData));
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
			((MonsterEntity)objectTranslator.FastGetCSObj(L, 1)).handler = (MonsterHandler)objectTranslator.GetObject(L, 2, typeof(MonsterHandler));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
