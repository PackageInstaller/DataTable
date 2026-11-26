using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesAzurPhotoPlayManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(PhotoPlayManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 21, 14, 12);
		Utils.RegisterFunc(L, -3, "IsTakingPhoto", _m_IsTakingPhoto);
		Utils.RegisterFunc(L, -3, "CreatePlayerUnitAdapter", _m_CreatePlayerUnitAdapter);
		Utils.RegisterFunc(L, -3, "DisposePlayerUnitAdapter", _m_DisposePlayerUnitAdapter);
		Utils.RegisterFunc(L, -3, "ExitPhotoAndResumeMainControl", _m_ExitPhotoAndResumeMainControl);
		Utils.RegisterFunc(L, -3, "TryGetPlatformRestorePose", _m_TryGetPlatformRestorePose);
		Utils.RegisterFunc(L, -3, "TryConsumePlatformRestorePose", _m_TryConsumePlatformRestorePose);
		Utils.RegisterFunc(L, -3, "SwitchHero", _m_SwitchHero);
		Utils.RegisterFunc(L, -3, "TakeOver", _m_TakeOver);
		Utils.RegisterFunc(L, -3, "AddToHeroDict", _m_AddToHeroDict);
		Utils.RegisterFunc(L, -3, "CreateHero", _m_CreateHero);
		Utils.RegisterFunc(L, -3, "RecycleHero", _m_RecycleHero);
		Utils.RegisterFunc(L, -3, "ClearHero", _m_ClearHero);
		Utils.RegisterFunc(L, -3, "ClearAllHero", _m_ClearAllHero);
		Utils.RegisterFunc(L, -3, "OnBattleRelationChanged", _m_OnBattleRelationChanged);
		Utils.RegisterFunc(L, -3, "EnterPagePhoto", _m_EnterPagePhoto);
		Utils.RegisterFunc(L, -3, "ExitPagePhoto", _m_ExitPagePhoto);
		Utils.RegisterFunc(L, -3, "SetAnimatorParamRunning", _m_SetAnimatorParamRunning);
		Utils.RegisterFunc(L, -3, "EvaluateHeroHeadInView", _m_EvaluateHeroHeadInView);
		Utils.RegisterFunc(L, -3, "GetSituationHeadInView", _m_GetSituationHeadInView);
		Utils.RegisterFunc(L, -3, "RecordInShotSituationHeros", _m_RecordInShotSituationHeros);
		Utils.RegisterFunc(L, -3, "RecordInShotHeros", _m_RecordInShotHeros);
		Utils.RegisterFunc(L, -2, "unitAdapter", _g_get_unitAdapter);
		Utils.RegisterFunc(L, -2, "isBattleRelation", _g_get_isBattleRelation);
		Utils.RegisterFunc(L, -2, "mountStatus", _g_get_mountStatus);
		Utils.RegisterFunc(L, -2, "mainControlHeroGuid", _g_get_mainControlHeroGuid);
		Utils.RegisterFunc(L, -2, "sandTableComponent", _g_get_sandTableComponent);
		Utils.RegisterFunc(L, -2, "heroDict", _g_get_heroDict);
		Utils.RegisterFunc(L, -2, "heroCache", _g_get_heroCache);
		Utils.RegisterFunc(L, -2, "loadingList", _g_get_loadingList);
		Utils.RegisterFunc(L, -2, "isPhotoTask", _g_get_isPhotoTask);
		Utils.RegisterFunc(L, -2, "mainControlId", _g_get_mainControlId);
		Utils.RegisterFunc(L, -2, "mainControlEntityId", _g_get_mainControlEntityId);
		Utils.RegisterFunc(L, -2, "isSwitching", _g_get_isSwitching);
		Utils.RegisterFunc(L, -2, "isInMount", _g_get_isInMount);
		Utils.RegisterFunc(L, -2, "pagePhotoOpened", _g_get_pagePhotoOpened);
		Utils.RegisterFunc(L, -1, "mountStatus", _s_set_mountStatus);
		Utils.RegisterFunc(L, -1, "mainControlHeroGuid", _s_set_mainControlHeroGuid);
		Utils.RegisterFunc(L, -1, "sandTableComponent", _s_set_sandTableComponent);
		Utils.RegisterFunc(L, -1, "heroDict", _s_set_heroDict);
		Utils.RegisterFunc(L, -1, "heroCache", _s_set_heroCache);
		Utils.RegisterFunc(L, -1, "loadingList", _s_set_loadingList);
		Utils.RegisterFunc(L, -1, "isPhotoTask", _s_set_isPhotoTask);
		Utils.RegisterFunc(L, -1, "mainControlId", _s_set_mainControlId);
		Utils.RegisterFunc(L, -1, "mainControlEntityId", _s_set_mainControlEntityId);
		Utils.RegisterFunc(L, -1, "isSwitching", _s_set_isSwitching);
		Utils.RegisterFunc(L, -1, "isInMount", _s_set_isInMount);
		Utils.RegisterFunc(L, -1, "pagePhotoOpened", _s_set_pagePhotoOpened);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 2, 0, 0);
		Utils.RegisterFunc(L, -4, "CalcAllowHalfSize", _m_CalcAllowHalfSize_xlua_st_);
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
				PhotoPlayManager o = new PhotoPlayManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.PhotoPlayManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsTakingPhoto(IntPtr L)
	{
		try
		{
			bool value = ((PhotoPlayManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsTakingPhoto();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreatePlayerUnitAdapter(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PhotoPlayManager photoPlayManager = (PhotoPlayManager)objectTranslator.FastGetCSObj(L, 1);
			Action callBack = objectTranslator.GetDelegate<Action>(L, 2);
			photoPlayManager.CreatePlayerUnitAdapter(callBack);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DisposePlayerUnitAdapter(IntPtr L)
	{
		try
		{
			((PhotoPlayManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DisposePlayerUnitAdapter();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExitPhotoAndResumeMainControl(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PhotoPlayManager photoPlayManager = (PhotoPlayManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Action>(L, 2))
			{
				Action callback = objectTranslator.GetDelegate<Action>(L, 2);
				photoPlayManager.ExitPhotoAndResumeMainControl(callback);
				return 0;
			}
			if (num == 1)
			{
				photoPlayManager.ExitPhotoAndResumeMainControl();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.PhotoPlayManager.ExitPhotoAndResumeMainControl!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetPlatformRestorePose(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			bool value = ((PhotoPlayManager)objectTranslator.FastGetCSObj(L, 1)).TryGetPlatformRestorePose(out var worldPos, out var worldRot);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.PushUnityEngineVector3(L, worldPos);
			objectTranslator.PushUnityEngineQuaternion(L, worldRot);
			return 3;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryConsumePlatformRestorePose(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			bool value = ((PhotoPlayManager)objectTranslator.FastGetCSObj(L, 1)).TryConsumePlatformRestorePose(out var worldPos, out var worldRot);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.PushUnityEngineVector3(L, worldPos);
			objectTranslator.PushUnityEngineQuaternion(L, worldRot);
			return 3;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SwitchHero(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PhotoPlayManager photoPlayManager = (PhotoPlayManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)) && objectTranslator.Assignable<Action<EntityHandle>>(L, 3))
			{
				ulong guid = LuaRef.lua_touint64(L, 2);
				Action<EntityHandle> callback = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 3);
				photoPlayManager.SwitchHero(guid, callback);
				return 0;
			}
			if (num == 2 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)))
			{
				ulong guid2 = LuaRef.lua_touint64(L, 2);
				photoPlayManager.SwitchHero(guid2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.PhotoPlayManager.SwitchHero!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TakeOver(IntPtr L)
	{
		try
		{
			PhotoPlayManager photoPlayManager = (PhotoPlayManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int entityId = LuaRef.xlua_tointeger(L, 2);
			photoPlayManager.TakeOver(entityId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddToHeroDict(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PhotoPlayManager photoPlayManager = (PhotoPlayManager)objectTranslator.FastGetCSObj(L, 1);
			ulong guid = LuaRef.lua_touint64(L, 2);
			EntityHandle entity = (EntityHandle)objectTranslator.GetObject(L, 3, typeof(EntityHandle));
			photoPlayManager.AddToHeroDict(guid, entity);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateHero(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PhotoPlayManager photoPlayManager = (PhotoPlayManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)) && objectTranslator.Assignable<Action<EntityHandle>>(L, 3))
			{
				ulong guid = LuaRef.lua_touint64(L, 2);
				Action<EntityHandle> callback = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 3);
				photoPlayManager.CreateHero(guid, callback);
				return 0;
			}
			if (num == 2 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)))
			{
				ulong guid2 = LuaRef.lua_touint64(L, 2);
				photoPlayManager.CreateHero(guid2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.PhotoPlayManager.CreateHero!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RecycleHero(IntPtr L)
	{
		try
		{
			PhotoPlayManager photoPlayManager = (PhotoPlayManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong guid = LuaRef.lua_touint64(L, 2);
			photoPlayManager.RecycleHero(guid);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearHero(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PhotoPlayManager photoPlayManager = (PhotoPlayManager)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle entityHandle = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			photoPlayManager.ClearHero(entityHandle);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearAllHero(IntPtr L)
	{
		try
		{
			((PhotoPlayManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearAllHero();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnBattleRelationChanged(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PhotoPlayManager photoPlayManager = (PhotoPlayManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EBattleEvents v);
			VarList v2 = (VarList)objectTranslator.GetObject(L, 3, typeof(VarList));
			photoPlayManager.OnBattleRelationChanged(v, v2);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EnterPagePhoto(IntPtr L)
	{
		try
		{
			((PhotoPlayManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EnterPagePhoto();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExitPagePhoto(IntPtr L)
	{
		try
		{
			((PhotoPlayManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ExitPagePhoto();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAnimatorParamRunning(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PhotoPlayManager photoPlayManager = (PhotoPlayManager)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle handle = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			bool isOn = LuaRef.lua_toboolean(L, 3);
			photoPlayManager.SetAnimatorParamRunning(handle, isOn);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CalcAllowHalfSize_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Camera camera = (Camera)objectTranslator.GetObject(L, 1, typeof(Camera));
			objectTranslator.Get(L, 2, out PhotoPlayManager.PhotoViewJudgeConfig v);
			PhotoPlayManager.CalcAllowHalfSize(camera, v, out var allowHalfW, out var allowHalfH);
			LuaRef.lua_pushnumber(L, allowHalfW);
			LuaRef.lua_pushnumber(L, allowHalfH);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EvaluateHeroHeadInView(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PhotoPlayManager photoPlayManager = (PhotoPlayManager)objectTranslator.FastGetCSObj(L, 1);
			AliveEntity hero = (AliveEntity)objectTranslator.GetObject(L, 2, typeof(AliveEntity));
			objectTranslator.Get(L, 3, out PhotoPlayManager.PhotoViewJudgeConfig v);
			PhotoPlayManager.EInViewResult eInViewResult = photoPlayManager.EvaluateHeroHeadInView(hero, v, out var headPos);
			objectTranslator.Push(L, eInViewResult);
			objectTranslator.PushUnityEngineVector3(L, headPos);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSituationHeadInView(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PhotoPlayManager photoPlayManager = (PhotoPlayManager)objectTranslator.FastGetCSObj(L, 1);
			List<AliveEntity> result = (List<AliveEntity>)objectTranslator.GetObject(L, 2, typeof(List<AliveEntity>));
			objectTranslator.Get(L, 3, out PhotoPlayManager.PhotoViewJudgeConfig v);
			photoPlayManager.GetSituationHeadInView(result, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RecordInShotSituationHeros(IntPtr L)
	{
		try
		{
			((PhotoPlayManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RecordInShotSituationHeros();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RecordInShotHeros(IntPtr L)
	{
		try
		{
			((PhotoPlayManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RecordInShotHeros();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_unitAdapter(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PhotoPlayManager photoPlayManager = (PhotoPlayManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, photoPlayManager.unitAdapter);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isBattleRelation(IntPtr L)
	{
		try
		{
			PhotoPlayManager photoPlayManager = (PhotoPlayManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, photoPlayManager.isBattleRelation);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mountStatus(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PhotoPlayManager photoPlayManager = (PhotoPlayManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, photoPlayManager.mountStatus);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mainControlHeroGuid(IntPtr L)
	{
		try
		{
			PhotoPlayManager photoPlayManager = (PhotoPlayManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushuint64(L, photoPlayManager.mainControlHeroGuid);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_sandTableComponent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PhotoPlayManager photoPlayManager = (PhotoPlayManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, photoPlayManager.sandTableComponent);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_heroDict(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PhotoPlayManager photoPlayManager = (PhotoPlayManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, photoPlayManager.heroDict);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_heroCache(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PhotoPlayManager photoPlayManager = (PhotoPlayManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, photoPlayManager.heroCache);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_loadingList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PhotoPlayManager photoPlayManager = (PhotoPlayManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, photoPlayManager.loadingList);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isPhotoTask(IntPtr L)
	{
		try
		{
			PhotoPlayManager photoPlayManager = (PhotoPlayManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, photoPlayManager.isPhotoTask);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mainControlId(IntPtr L)
	{
		try
		{
			PhotoPlayManager photoPlayManager = (PhotoPlayManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushuint64(L, photoPlayManager.mainControlId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mainControlEntityId(IntPtr L)
	{
		try
		{
			PhotoPlayManager photoPlayManager = (PhotoPlayManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, photoPlayManager.mainControlEntityId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isSwitching(IntPtr L)
	{
		try
		{
			PhotoPlayManager photoPlayManager = (PhotoPlayManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, photoPlayManager.isSwitching);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isInMount(IntPtr L)
	{
		try
		{
			PhotoPlayManager photoPlayManager = (PhotoPlayManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, photoPlayManager.isInMount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_pagePhotoOpened(IntPtr L)
	{
		try
		{
			PhotoPlayManager photoPlayManager = (PhotoPlayManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, photoPlayManager.pagePhotoOpened);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_mountStatus(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PhotoPlayManager photoPlayManager = (PhotoPlayManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out WorldMapPlayerMountStatusType v);
			photoPlayManager.mountStatus = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_mainControlHeroGuid(IntPtr L)
	{
		try
		{
			((PhotoPlayManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).mainControlHeroGuid = LuaRef.lua_touint64(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_sandTableComponent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PhotoPlayManager)objectTranslator.FastGetCSObj(L, 1)).sandTableComponent = (SandTableComponent)objectTranslator.GetObject(L, 2, typeof(SandTableComponent));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_heroDict(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PhotoPlayManager)objectTranslator.FastGetCSObj(L, 1)).heroDict = (Dictionary<ulong, EntityHandle>)objectTranslator.GetObject(L, 2, typeof(Dictionary<ulong, EntityHandle>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_heroCache(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PhotoPlayManager)objectTranslator.FastGetCSObj(L, 1)).heroCache = (Dictionary<ulong, EntityHandle>)objectTranslator.GetObject(L, 2, typeof(Dictionary<ulong, EntityHandle>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_loadingList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PhotoPlayManager)objectTranslator.FastGetCSObj(L, 1)).loadingList = (HashSet<ulong>)objectTranslator.GetObject(L, 2, typeof(HashSet<ulong>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isPhotoTask(IntPtr L)
	{
		try
		{
			((PhotoPlayManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isPhotoTask = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_mainControlId(IntPtr L)
	{
		try
		{
			((PhotoPlayManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).mainControlId = LuaRef.lua_touint64(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_mainControlEntityId(IntPtr L)
	{
		try
		{
			((PhotoPlayManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).mainControlEntityId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isSwitching(IntPtr L)
	{
		try
		{
			((PhotoPlayManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isSwitching = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isInMount(IntPtr L)
	{
		try
		{
			((PhotoPlayManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isInMount = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_pagePhotoOpened(IntPtr L)
	{
		try
		{
			((PhotoPlayManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).pagePhotoOpened = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
