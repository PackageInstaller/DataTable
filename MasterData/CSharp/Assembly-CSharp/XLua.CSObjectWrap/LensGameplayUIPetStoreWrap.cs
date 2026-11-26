using System;
using System.Collections.Generic;
using Lens.Gameplay.UI;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIPetStoreWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(PetStore);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 41, 7, 6);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "SyncAllRouletteInfo", _m_SyncAllRouletteInfo);
		Utils.RegisterFunc(L, -3, "SyncPetBaseInfo", _m_SyncPetBaseInfo);
		Utils.RegisterFunc(L, -3, "SyncPetFreeRewardNum", _m_SyncPetFreeRewardNum);
		Utils.RegisterFunc(L, -3, "SyncSetHasInitSync", _m_SyncSetHasInitSync);
		Utils.RegisterFunc(L, -3, "SyncTrialPetBaseInfo", _m_SyncTrialPetBaseInfo);
		Utils.RegisterFunc(L, -3, "SyncRoguePetBaseInfo", _m_SyncRoguePetBaseInfo);
		Utils.RegisterFunc(L, -3, "SyncAbbysPetBaseInfo", _m_SyncAbbysPetBaseInfo);
		Utils.RegisterFunc(L, -3, "SyncPetAttrInfo", _m_SyncPetAttrInfo);
		Utils.RegisterFunc(L, -3, "MarkAllAttrDirty", _m_MarkAllAttrDirty);
		Utils.RegisterFunc(L, -3, "GetPet", _m_GetPet);
		Utils.RegisterFunc(L, -3, "GetClonePet", _m_GetClonePet);
		Utils.RegisterFunc(L, -3, "UpdatePetCatchHistoryInfos", _m_UpdatePetCatchHistoryInfos);
		Utils.RegisterFunc(L, -3, "UpdatePetCatchHistoryInfoByScan", _m_UpdatePetCatchHistoryInfoByScan);
		Utils.RegisterFunc(L, -3, "ClearTargetMonsterEntityHistoryCatchPetInfo", _m_ClearTargetMonsterEntityHistoryCatchPetInfo);
		Utils.RegisterFunc(L, -3, "GetTargetMonsterEntityHistoryCatchPetInfo", _m_GetTargetMonsterEntityHistoryCatchPetInfo);
		Utils.RegisterFunc(L, -3, "GetTargetMonsterEntityHistoryCatchNum", _m_GetTargetMonsterEntityHistoryCatchNum);
		Utils.RegisterFunc(L, -3, "IncrementCatchTimes", _m_IncrementCatchTimes);
		Utils.RegisterFunc(L, -3, "CanPetRankUp", _m_CanPetRankUp);
		Utils.RegisterFunc(L, -3, "CheckPetCanRelease", _m_CheckPetCanRelease);
		Utils.RegisterFunc(L, -3, "GetPetAttrFinalValue", _m_GetPetAttrFinalValue);
		Utils.RegisterFunc(L, -3, "GetPetAttrs", _m_GetPetAttrs);
		Utils.RegisterFunc(L, -3, "ResetPetEvolution", _m_ResetPetEvolution);
		Utils.RegisterFunc(L, -3, "GetPetGradeNew", _m_GetPetGradeNew);
		Utils.RegisterFunc(L, -3, "GetPetTrainPreviewPropertyDeltaMap", _m_GetPetTrainPreviewPropertyDeltaMap);
		Utils.RegisterFunc(L, -3, "GetPetCatalogInfo", _m_GetPetCatalogInfo);
		Utils.RegisterFunc(L, -3, "GetIsSpecial", _m_GetIsSpecial);
		Utils.RegisterFunc(L, -3, "GetIsFlash", _m_GetIsFlash);
		Utils.RegisterFunc(L, -3, "GetIsColor", _m_GetIsColor);
		Utils.RegisterFunc(L, -3, "Clear", _m_Clear);
		Utils.RegisterFunc(L, -3, "GetPetBoxIdx", _m_GetPetBoxIdx);
		Utils.RegisterFunc(L, -3, "SyncPetEggBaseInfo", _m_SyncPetEggBaseInfo);
		Utils.RegisterFunc(L, -3, "GetAllEgg", _m_GetAllEgg);
		Utils.RegisterFunc(L, -3, "GetEggData", _m_GetEggData);
		Utils.RegisterFunc(L, -3, "GetEggFirstAffix", _m_GetEggFirstAffix);
		Utils.RegisterFunc(L, -3, "SyncPetEggFreeRewardNum", _m_SyncPetEggFreeRewardNum);
		Utils.RegisterFunc(L, -3, "SyncDefaultCatchCardId", _m_SyncDefaultCatchCardId);
		Utils.RegisterFunc(L, -3, "GetDefaultCatchCardId", _m_GetDefaultCatchCardId);
		Utils.RegisterFunc(L, -3, "GetEggIncubationTime", _m_GetEggIncubationTime);
		Utils.RegisterFunc(L, -3, "HasPetSkin", _m_HasPetSkin);
		Utils.RegisterFunc(L, -3, "SyncPetSkinInfo", _m_SyncPetSkinInfo);
		Utils.RegisterFunc(L, -2, "petFreeRewardNum", _g_get_petFreeRewardNum);
		Utils.RegisterFunc(L, -2, "petDic", _g_get_petDic);
		Utils.RegisterFunc(L, -2, "petGuid2RoulettteType", _g_get_petGuid2RoulettteType);
		Utils.RegisterFunc(L, -2, "petCatchHistoryDic", _g_get_petCatchHistoryDic);
		Utils.RegisterFunc(L, -2, "petCatchPetInfoHistoryDic", _g_get_petCatchPetInfoHistoryDic);
		Utils.RegisterFunc(L, -2, "petBoxDict", _g_get_petBoxDict);
		Utils.RegisterFunc(L, -2, "petBoxNameDict", _g_get_petBoxNameDict);
		Utils.RegisterFunc(L, -1, "petDic", _s_set_petDic);
		Utils.RegisterFunc(L, -1, "petGuid2RoulettteType", _s_set_petGuid2RoulettteType);
		Utils.RegisterFunc(L, -1, "petCatchHistoryDic", _s_set_petCatchHistoryDic);
		Utils.RegisterFunc(L, -1, "petCatchPetInfoHistoryDic", _s_set_petCatchPetInfoHistoryDic);
		Utils.RegisterFunc(L, -1, "petBoxDict", _s_set_petBoxDict);
		Utils.RegisterFunc(L, -1, "petBoxNameDict", _s_set_petBoxNameDict);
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
				PetStore o = new PetStore();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.PetStore constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			((PetStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Initialize();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncAllRouletteInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetStore petStore = (PetStore)objectTranslator.FastGetCSObj(L, 1);
			AllRouletteInfo info = (AllRouletteInfo)objectTranslator.GetObject(L, 2, typeof(AllRouletteInfo));
			petStore.SyncAllRouletteInfo(info);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncPetBaseInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetStore petStore = (PetStore)objectTranslator.FastGetCSObj(L, 1);
			PetBagInfo data = (PetBagInfo)objectTranslator.GetObject(L, 2, typeof(PetBagInfo));
			petStore.SyncPetBaseInfo(data);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncPetFreeRewardNum(IntPtr L)
	{
		try
		{
			PetStore petStore = (PetStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint num = LuaRef.xlua_touint(L, 2);
			petStore.SyncPetFreeRewardNum(num);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncSetHasInitSync(IntPtr L)
	{
		try
		{
			PetStore petStore = (PetStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool hasSet = LuaRef.lua_toboolean(L, 2);
			petStore.SyncSetHasInitSync(hasSet);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncTrialPetBaseInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetStore petStore = (PetStore)objectTranslator.FastGetCSObj(L, 1);
			List<PetbaseInfo> data = (List<PetbaseInfo>)objectTranslator.GetObject(L, 2, typeof(List<PetbaseInfo>));
			petStore.SyncTrialPetBaseInfo(data);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncRoguePetBaseInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetStore petStore = (PetStore)objectTranslator.FastGetCSObj(L, 1);
			List<PetbaseInfo> data = (List<PetbaseInfo>)objectTranslator.GetObject(L, 2, typeof(List<PetbaseInfo>));
			petStore.SyncRoguePetBaseInfo(data);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncAbbysPetBaseInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetStore petStore = (PetStore)objectTranslator.FastGetCSObj(L, 1);
			List<PetbaseInfo> data = (List<PetbaseInfo>)objectTranslator.GetObject(L, 2, typeof(List<PetbaseInfo>));
			petStore.SyncAbbysPetBaseInfo(data);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncPetAttrInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetStore petStore = (PetStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<HeroAttrInfo>(L, 2))
			{
				HeroAttrInfo petInfo = (HeroAttrInfo)objectTranslator.GetObject(L, 2, typeof(HeroAttrInfo));
				petStore.SyncPetAttrInfo(petInfo);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<PetAttrInfo>(L, 2))
			{
				PetAttrInfo petInfo2 = (PetAttrInfo)objectTranslator.GetObject(L, 2, typeof(PetAttrInfo));
				petStore.SyncPetAttrInfo(petInfo2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.PetStore.SyncPetAttrInfo!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MarkAllAttrDirty(IntPtr L)
	{
		try
		{
			((PetStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MarkAllAttrDirty();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPet(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetStore petStore = (PetStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				ulong id = LuaRef.lua_touint64(L, 2);
				bool isCreate = LuaRef.lua_toboolean(L, 3);
				PetData pet = petStore.GetPet(id, isCreate);
				objectTranslator.Push(L, pet);
				return 1;
			}
			if (num == 2 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)))
			{
				ulong id2 = LuaRef.lua_touint64(L, 2);
				PetData pet2 = petStore.GetPet(id2);
				objectTranslator.Push(L, pet2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.PetStore.GetPet!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetClonePet(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetStore petStore = (PetStore)objectTranslator.FastGetCSObj(L, 1);
			ulong id = LuaRef.lua_touint64(L, 2);
			PetData clonePet = petStore.GetClonePet(id);
			objectTranslator.Push(L, clonePet);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdatePetCatchHistoryInfos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetStore petStore = (PetStore)objectTranslator.FastGetCSObj(L, 1);
			SCGetCatchPetInfo info = (SCGetCatchPetInfo)objectTranslator.GetObject(L, 2, typeof(SCGetCatchPetInfo));
			petStore.UpdatePetCatchHistoryInfos(info);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdatePetCatchHistoryInfoByScan(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetStore petStore = (PetStore)objectTranslator.FastGetCSObj(L, 1);
			SCGetCatchPetInfo info = (SCGetCatchPetInfo)objectTranslator.GetObject(L, 2, typeof(SCGetCatchPetInfo));
			petStore.UpdatePetCatchHistoryInfoByScan(info);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearTargetMonsterEntityHistoryCatchPetInfo(IntPtr L)
	{
		try
		{
			((PetStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearTargetMonsterEntityHistoryCatchPetInfo();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTargetMonsterEntityHistoryCatchPetInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetStore petStore = (PetStore)objectTranslator.FastGetCSObj(L, 1);
			ulong uuid = LuaRef.lua_touint64(L, 2);
			CatchPetInfo targetMonsterEntityHistoryCatchPetInfo = petStore.GetTargetMonsterEntityHistoryCatchPetInfo(uuid);
			objectTranslator.Push(L, targetMonsterEntityHistoryCatchPetInfo);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTargetMonsterEntityHistoryCatchNum(IntPtr L)
	{
		try
		{
			PetStore petStore = (PetStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int entityId = LuaRef.xlua_tointeger(L, 2);
			int catchModulus = LuaRef.xlua_tointeger(L, 3);
			int targetMonsterEntityHistoryCatchNum = petStore.GetTargetMonsterEntityHistoryCatchNum(entityId, catchModulus);
			LuaRef.xlua_pushinteger(L, targetMonsterEntityHistoryCatchNum);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IncrementCatchTimes(IntPtr L)
	{
		try
		{
			PetStore petStore = (PetStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int entityId = LuaRef.xlua_tointeger(L, 2);
			int catchModulus = LuaRef.xlua_tointeger(L, 3);
			petStore.IncrementCatchTimes(entityId, catchModulus);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CanPetRankUp(IntPtr L)
	{
		try
		{
			PetStore petStore = (PetStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong petGuid = LuaRef.lua_touint64(L, 2);
			bool value = petStore.CanPetRankUp(petGuid);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckPetCanRelease(IntPtr L)
	{
		try
		{
			PetStore petStore = (PetStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				ulong petGuid = LuaRef.lua_touint64(L, 2);
				bool showTips = LuaRef.lua_toboolean(L, 3);
				bool value = petStore.CheckPetCanRelease(petGuid, showTips);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)))
			{
				ulong petGuid2 = LuaRef.lua_touint64(L, 2);
				bool value2 = petStore.CheckPetCanRelease(petGuid2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.PetStore.CheckPetCanRelease!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPetAttrFinalValue(IntPtr L)
	{
		try
		{
			PetStore petStore = (PetStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong petGuid = LuaRef.lua_touint64(L, 2);
			uint attrEnumId = LuaRef.xlua_touint(L, 3);
			int petAttrFinalValue = petStore.GetPetAttrFinalValue(petGuid, attrEnumId);
			LuaRef.xlua_pushinteger(L, petAttrFinalValue);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPetAttrs(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetStore petStore = (PetStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)) && objectTranslator.Assignable<PetAttrCalcContext>(L, 3))
			{
				ulong guid = LuaRef.lua_touint64(L, 2);
				PetAttrCalcContext ctx = (PetAttrCalcContext)objectTranslator.GetObject(L, 3, typeof(PetAttrCalcContext));
				Dictionary<int, float> petAttrs = petStore.GetPetAttrs(guid, ctx);
				objectTranslator.Push(L, petAttrs);
				return 1;
			}
			if (num == 2 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)))
			{
				ulong guid2 = LuaRef.lua_touint64(L, 2);
				Dictionary<int, float> petAttrs2 = petStore.GetPetAttrs(guid2);
				objectTranslator.Push(L, petAttrs2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.PetStore.GetPetAttrs!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetPetEvolution(IntPtr L)
	{
		try
		{
			PetStore petStore = (PetStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong petGuid = LuaRef.lua_touint64(L, 2);
			petStore.ResetPetEvolution(petGuid);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPetGradeNew(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetStore petStore = (PetStore)objectTranslator.FastGetCSObj(L, 1);
			ulong guid = LuaRef.lua_touint64(L, 2);
			(int, int) petGradeNew = petStore.GetPetGradeNew(guid);
			objectTranslator.Push(L, petGradeNew);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPetTrainPreviewPropertyDeltaMap(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetStore petStore = (PetStore)objectTranslator.FastGetCSObj(L, 1);
			ulong trainGuid = LuaRef.lua_touint64(L, 2);
			ulong partnerGuid = LuaRef.lua_touint64(L, 3);
			LuaTable petTrainPreviewPropertyDeltaMap = petStore.GetPetTrainPreviewPropertyDeltaMap(trainGuid, partnerGuid);
			objectTranslator.Push(L, petTrainPreviewPropertyDeltaMap);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPetCatalogInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetStore petStore = (PetStore)objectTranslator.FastGetCSObj(L, 1);
			int petId = LuaRef.xlua_tointeger(L, 2);
			(int, int) petCatalogInfo = petStore.GetPetCatalogInfo(petId);
			objectTranslator.Push(L, petCatalogInfo);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsSpecial(IntPtr L)
	{
		try
		{
			PetStore petStore = (PetStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong guid = LuaRef.lua_touint64(L, 2);
			bool isSpecial = petStore.GetIsSpecial(guid);
			LuaRef.lua_pushboolean(L, isSpecial);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsFlash(IntPtr L)
	{
		try
		{
			PetStore petStore = (PetStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong guid = LuaRef.lua_touint64(L, 2);
			bool isFlash = petStore.GetIsFlash(guid);
			LuaRef.lua_pushboolean(L, isFlash);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsColor(IntPtr L)
	{
		try
		{
			PetStore petStore = (PetStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong guid = LuaRef.lua_touint64(L, 2);
			bool isColor = petStore.GetIsColor(guid);
			LuaRef.lua_pushboolean(L, isColor);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Clear(IntPtr L)
	{
		try
		{
			((PetStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPetBoxIdx(IntPtr L)
	{
		try
		{
			PetStore petStore = (PetStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong guid = LuaRef.lua_touint64(L, 2);
			uint petBoxIdx = petStore.GetPetBoxIdx(guid);
			LuaRef.xlua_pushuint(L, petBoxIdx);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncPetEggBaseInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetStore petStore = (PetStore)objectTranslator.FastGetCSObj(L, 1);
			PetEggBagInfo infos = (PetEggBagInfo)objectTranslator.GetObject(L, 2, typeof(PetEggBagInfo));
			petStore.SyncPetEggBaseInfo(infos);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllEgg(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Dictionary<uint, PetEggData> allEgg = ((PetStore)objectTranslator.FastGetCSObj(L, 1)).GetAllEgg();
			objectTranslator.Push(L, allEgg);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetEggData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetStore petStore = (PetStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				uint guid = LuaRef.xlua_touint(L, 2);
				bool isCreate = LuaRef.lua_toboolean(L, 3);
				PetEggData eggData = petStore.GetEggData(guid, isCreate);
				objectTranslator.Push(L, eggData);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				uint guid2 = LuaRef.xlua_touint(L, 2);
				PetEggData eggData2 = petStore.GetEggData(guid2);
				objectTranslator.Push(L, eggData2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.PetStore.GetEggData!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetEggFirstAffix(IntPtr L)
	{
		try
		{
			PetStore petStore = (PetStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint guid = LuaRef.xlua_touint(L, 2);
			int eggFirstAffix = petStore.GetEggFirstAffix(guid);
			LuaRef.xlua_pushinteger(L, eggFirstAffix);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncPetEggFreeRewardNum(IntPtr L)
	{
		try
		{
			PetStore petStore = (PetStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint num = LuaRef.xlua_touint(L, 2);
			petStore.SyncPetEggFreeRewardNum(num);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncDefaultCatchCardId(IntPtr L)
	{
		try
		{
			PetStore petStore = (PetStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint cardId = LuaRef.xlua_touint(L, 2);
			petStore.SyncDefaultCatchCardId(cardId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDefaultCatchCardId(IntPtr L)
	{
		try
		{
			uint defaultCatchCardId = ((PetStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetDefaultCatchCardId();
			LuaRef.xlua_pushuint(L, defaultCatchCardId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetEggIncubationTime(IntPtr L)
	{
		try
		{
			PetStore petStore = (PetStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) || LuaRef.lua_isuint64(L, 5)))
			{
				int petEggConfigId = LuaRef.xlua_tointeger(L, 2);
				uint buildingGuid = LuaRef.xlua_touint(L, 3);
				bool isProduct = LuaRef.lua_toboolean(L, 4);
				ulong previewPetGuid = LuaRef.lua_touint64(L, 5);
				int eggIncubationTime = petStore.GetEggIncubationTime(petEggConfigId, buildingGuid, isProduct, previewPetGuid);
				LuaRef.xlua_pushinteger(L, eggIncubationTime);
				return 1;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				int petEggConfigId2 = LuaRef.xlua_tointeger(L, 2);
				uint buildingGuid2 = LuaRef.xlua_touint(L, 3);
				bool isProduct2 = LuaRef.lua_toboolean(L, 4);
				int eggIncubationTime2 = petStore.GetEggIncubationTime(petEggConfigId2, buildingGuid2, isProduct2, 0uL);
				LuaRef.xlua_pushinteger(L, eggIncubationTime2);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int petEggConfigId3 = LuaRef.xlua_tointeger(L, 2);
				uint buildingGuid3 = LuaRef.xlua_touint(L, 3);
				int eggIncubationTime3 = petStore.GetEggIncubationTime(petEggConfigId3, buildingGuid3, isProduct: false, 0uL);
				LuaRef.xlua_pushinteger(L, eggIncubationTime3);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int petEggConfigId4 = LuaRef.xlua_tointeger(L, 2);
				int eggIncubationTime4 = petStore.GetEggIncubationTime(petEggConfigId4, 0u, isProduct: false, 0uL);
				LuaRef.xlua_pushinteger(L, eggIncubationTime4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.PetStore.GetEggIncubationTime!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasPetSkin(IntPtr L)
	{
		try
		{
			PetStore petStore = (PetStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int skinId = LuaRef.xlua_tointeger(L, 2);
			bool value = petStore.HasPetSkin(skinId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncPetSkinInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetStore petStore = (PetStore)objectTranslator.FastGetCSObj(L, 1);
			SCPetSkinInfoSync data = (SCPetSkinInfoSync)objectTranslator.GetObject(L, 2, typeof(SCPetSkinInfoSync));
			petStore.SyncPetSkinInfo(data);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_petFreeRewardNum(IntPtr L)
	{
		try
		{
			PetStore petStore = (PetStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, petStore.petFreeRewardNum);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_petDic(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetStore petStore = (PetStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petStore.petDic);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_petGuid2RoulettteType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetStore petStore = (PetStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petStore.petGuid2RoulettteType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_petCatchHistoryDic(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetStore petStore = (PetStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petStore.petCatchHistoryDic);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_petCatchPetInfoHistoryDic(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetStore petStore = (PetStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petStore.petCatchPetInfoHistoryDic);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_petBoxDict(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetStore petStore = (PetStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petStore.petBoxDict);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_petBoxNameDict(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetStore petStore = (PetStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petStore.petBoxNameDict);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_petDic(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PetStore)objectTranslator.FastGetCSObj(L, 1)).petDic = (Dictionary<ulong, PetData>)objectTranslator.GetObject(L, 2, typeof(Dictionary<ulong, PetData>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_petGuid2RoulettteType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PetStore)objectTranslator.FastGetCSObj(L, 1)).petGuid2RoulettteType = (Dictionary<ulong, uint>)objectTranslator.GetObject(L, 2, typeof(Dictionary<ulong, uint>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_petCatchHistoryDic(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PetStore)objectTranslator.FastGetCSObj(L, 1)).petCatchHistoryDic = (Dictionary<int, List<CatchPetTimes>>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, List<CatchPetTimes>>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_petCatchPetInfoHistoryDic(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PetStore)objectTranslator.FastGetCSObj(L, 1)).petCatchPetInfoHistoryDic = (Dictionary<ulong, CatchPetInfo>)objectTranslator.GetObject(L, 2, typeof(Dictionary<ulong, CatchPetInfo>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_petBoxDict(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PetStore)objectTranslator.FastGetCSObj(L, 1)).petBoxDict = (ObservableDictionary<uint, ObservableDictionary<uint, ulong>>)objectTranslator.GetObject(L, 2, typeof(ObservableDictionary<uint, ObservableDictionary<uint, ulong>>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_petBoxNameDict(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PetStore)objectTranslator.FastGetCSObj(L, 1)).petBoxNameDict = (Dictionary<uint, string>)objectTranslator.GetObject(L, 2, typeof(Dictionary<uint, string>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
