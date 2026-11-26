using System;
using System.Collections.Generic;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayHomeHomeModule_PetWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(HomeModule_Pet);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 30, 8, 0);
		Utils.RegisterFunc(L, -3, "OnRemoveAllOutAOIHomePet", _m_OnRemoveAllOutAOIHomePet);
		Utils.RegisterFunc(L, -3, "OnRemoveAllHomePet", _m_OnRemoveAllHomePet);
		Utils.RegisterFunc(L, -3, "OnRecoverAllAOIHomePet", _m_OnRecoverAllAOIHomePet);
		Utils.RegisterFunc(L, -3, "IsPetInHome", _m_IsPetInHome);
		Utils.RegisterFunc(L, -3, "IsIdlePetInHome", _m_IsIdlePetInHome);
		Utils.RegisterFunc(L, -3, "IsPetInHomeBuildArea", _m_IsPetInHomeBuildArea);
		Utils.RegisterFunc(L, -3, "GetHomePet", _m_GetHomePet);
		Utils.RegisterFunc(L, -3, "GetAllHomePets", _m_GetAllHomePets);
		Utils.RegisterFunc(L, -3, "GetHomePetCount", _m_GetHomePetCount);
		Utils.RegisterFunc(L, -3, "SetAllPetHide", _m_SetAllPetHide);
		Utils.RegisterFunc(L, -3, "AddPetHideKey", _m_AddPetHideKey);
		Utils.RegisterFunc(L, -3, "RemovePetHideKey", _m_RemovePetHideKey);
		Utils.RegisterFunc(L, -3, "ClearAllPetHideKeys", _m_ClearAllPetHideKeys);
		Utils.RegisterFunc(L, -3, "GetWildPet", _m_GetWildPet);
		Utils.RegisterFunc(L, -3, "ReturnWildPet", _m_ReturnWildPet);
		Utils.RegisterFunc(L, -3, "ClearAllWildPets", _m_ClearAllWildPets);
		Utils.RegisterFunc(L, -3, "GetWildPetCount", _m_GetWildPetCount);
		Utils.RegisterFunc(L, -3, "DisposeHomePets", _m_DisposeHomePets);
		Utils.RegisterFunc(L, -3, "OnSetPetNecessaryModel", _m_OnSetPetNecessaryModel);
		Utils.RegisterFunc(L, -3, "OnIsNecessaryPet", _m_OnIsNecessaryPet);
		Utils.RegisterFunc(L, -3, "CheckIsPetHugOverGcd", _m_CheckIsPetHugOverGcd);
		Utils.RegisterFunc(L, -3, "SetLastPetHugTime", _m_SetLastPetHugTime);
		Utils.RegisterFunc(L, -3, "OnGetHomePet", _m_OnGetHomePet);
		Utils.RegisterFunc(L, -3, "OnRemoveHomePet", _m_OnRemoveHomePet);
		Utils.RegisterFunc(L, -3, "OnGetPetDataByGuid", _m_OnGetPetDataByGuid);
		Utils.RegisterFunc(L, -3, "OnIsHadIdleQueuePet", _m_OnIsHadIdleQueuePet);
		Utils.RegisterFunc(L, -3, "OnIsRanchPet", _m_OnIsRanchPet);
		Utils.RegisterFunc(L, -3, "OnIsSpecialIdlePet", _m_OnIsSpecialIdlePet);
		Utils.RegisterFunc(L, -3, "OnSetAllPetVisible", _m_OnSetAllPetVisible);
		Utils.RegisterFunc(L, -3, "OnRefreshAllPetEffect", _m_OnRefreshAllPetEffect);
		Utils.RegisterFunc(L, -2, "homePets", _g_get_homePets);
		Utils.RegisterFunc(L, -2, "homePetHasInit", _g_get_homePetHasInit);
		Utils.RegisterFunc(L, -2, "hideAllPet", _g_get_hideAllPet);
		Utils.RegisterFunc(L, -2, "IsPetNecessaryModel", _g_get_IsPetNecessaryModel);
		Utils.RegisterFunc(L, -2, "HugCdGlobal", _g_get_HugCdGlobal);
		Utils.RegisterFunc(L, -2, "HugCdPersonal", _g_get_HugCdPersonal);
		Utils.RegisterFunc(L, -2, "MaxIdlePetCount", _g_get_MaxIdlePetCount);
		Utils.RegisterFunc(L, -2, "CurIdlePetCount", _g_get_CurIdlePetCount);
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
				HomeModule_Pet o = new HomeModule_Pet();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeModule_Pet constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnRemoveAllOutAOIHomePet(IntPtr L)
	{
		try
		{
			((HomeModule_Pet)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnRemoveAllOutAOIHomePet();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnRemoveAllHomePet(IntPtr L)
	{
		try
		{
			((HomeModule_Pet)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnRemoveAllHomePet();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnRecoverAllAOIHomePet(IntPtr L)
	{
		try
		{
			((HomeModule_Pet)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnRecoverAllAOIHomePet();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsPetInHome(IntPtr L)
	{
		try
		{
			HomeModule_Pet homeModule_Pet = (HomeModule_Pet)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong guid = LuaRef.lua_touint64(L, 2);
			bool value = homeModule_Pet.IsPetInHome(guid);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsIdlePetInHome(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Pet homeModule_Pet = (HomeModule_Pet)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)))
			{
				ulong guid = LuaRef.lua_touint64(L, 2);
				bool value = homeModule_Pet.IsIdlePetInHome(guid);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<Lens.Gameplay.UI.PetData>(L, 2))
			{
				Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)objectTranslator.GetObject(L, 2, typeof(Lens.Gameplay.UI.PetData));
				bool value2 = homeModule_Pet.IsIdlePetInHome(petData);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeModule_Pet.IsIdlePetInHome!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsPetInHomeBuildArea(IntPtr L)
	{
		try
		{
			HomeModule_Pet homeModule_Pet = (HomeModule_Pet)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong guid = LuaRef.lua_touint64(L, 2);
			bool value = homeModule_Pet.IsPetInHomeBuildArea(guid);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHomePet(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Pet homeModule_Pet = (HomeModule_Pet)objectTranslator.FastGetCSObj(L, 1);
			ulong petGuid = LuaRef.lua_touint64(L, 2);
			HomePet homePet = homeModule_Pet.GetHomePet(petGuid);
			objectTranslator.Push(L, homePet);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllHomePets(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Dictionary<ulong, HomePet> allHomePets = ((HomeModule_Pet)objectTranslator.FastGetCSObj(L, 1)).GetAllHomePets();
			objectTranslator.Push(L, allHomePets);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHomePetCount(IntPtr L)
	{
		try
		{
			int homePetCount = ((HomeModule_Pet)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHomePetCount();
			LuaRef.xlua_pushinteger(L, homePetCount);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAllPetHide(IntPtr L)
	{
		try
		{
			HomeModule_Pet homeModule_Pet = (HomeModule_Pet)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool isHide = LuaRef.lua_toboolean(L, 2);
			string key = Lua.lua_tostring(L, 3);
			homeModule_Pet.SetAllPetHide(isHide, key);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddPetHideKey(IntPtr L)
	{
		try
		{
			HomeModule_Pet homeModule_Pet = (HomeModule_Pet)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string key = Lua.lua_tostring(L, 2);
			homeModule_Pet.AddPetHideKey(key);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemovePetHideKey(IntPtr L)
	{
		try
		{
			HomeModule_Pet homeModule_Pet = (HomeModule_Pet)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string key = Lua.lua_tostring(L, 2);
			homeModule_Pet.RemovePetHideKey(key);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearAllPetHideKeys(IntPtr L)
	{
		try
		{
			((HomeModule_Pet)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearAllPetHideKeys();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetWildPet(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomePet wildPet = ((HomeModule_Pet)objectTranslator.FastGetCSObj(L, 1)).GetWildPet();
			objectTranslator.Push(L, wildPet);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReturnWildPet(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Pet homeModule_Pet = (HomeModule_Pet)objectTranslator.FastGetCSObj(L, 1);
			HomePet pet = (HomePet)objectTranslator.GetObject(L, 2, typeof(HomePet));
			homeModule_Pet.ReturnWildPet(pet);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearAllWildPets(IntPtr L)
	{
		try
		{
			((HomeModule_Pet)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearAllWildPets();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetWildPetCount(IntPtr L)
	{
		try
		{
			int wildPetCount = ((HomeModule_Pet)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetWildPetCount();
			LuaRef.xlua_pushinteger(L, wildPetCount);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DisposeHomePets(IntPtr L)
	{
		try
		{
			((HomeModule_Pet)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DisposeHomePets();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSetPetNecessaryModel(IntPtr L)
	{
		try
		{
			HomeModule_Pet homeModule_Pet = (HomeModule_Pet)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool isNecessary = LuaRef.lua_toboolean(L, 2);
			homeModule_Pet.OnSetPetNecessaryModel(isNecessary);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnIsNecessaryPet(IntPtr L)
	{
		try
		{
			HomeModule_Pet homeModule_Pet = (HomeModule_Pet)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong guidPet = LuaRef.lua_touint64(L, 2);
			bool value = homeModule_Pet.OnIsNecessaryPet(guidPet);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckIsPetHugOverGcd(IntPtr L)
	{
		try
		{
			bool value = ((HomeModule_Pet)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CheckIsPetHugOverGcd();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLastPetHugTime(IntPtr L)
	{
		try
		{
			HomeModule_Pet homeModule_Pet = (HomeModule_Pet)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			double lastPetHugTime = LuaRef.lua_tonumber(L, 2);
			homeModule_Pet.SetLastPetHugTime(lastPetHugTime);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetHomePet(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Pet homeModule_Pet = (HomeModule_Pet)objectTranslator.FastGetCSObj(L, 1);
			ulong petGuid = LuaRef.lua_touint64(L, 2);
			HomePet o = homeModule_Pet.OnGetHomePet(petGuid);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnRemoveHomePet(IntPtr L)
	{
		try
		{
			HomeModule_Pet homeModule_Pet = (HomeModule_Pet)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				ulong petGuid = LuaRef.lua_touint64(L, 2);
				bool addDelQueue = LuaRef.lua_toboolean(L, 3);
				bool addWaitQueue = LuaRef.lua_toboolean(L, 4);
				bool value = homeModule_Pet.OnRemoveHomePet(petGuid, addDelQueue, addWaitQueue);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 3 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				ulong petGuid2 = LuaRef.lua_touint64(L, 2);
				bool addDelQueue2 = LuaRef.lua_toboolean(L, 3);
				bool value2 = homeModule_Pet.OnRemoveHomePet(petGuid2, addDelQueue2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
			if (num == 2 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)))
			{
				ulong petGuid3 = LuaRef.lua_touint64(L, 2);
				bool value3 = homeModule_Pet.OnRemoveHomePet(petGuid3);
				LuaRef.lua_pushboolean(L, value3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeModule_Pet.OnRemoveHomePet!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetPetDataByGuid(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Pet homeModule_Pet = (HomeModule_Pet)objectTranslator.FastGetCSObj(L, 1);
			ulong guid = LuaRef.lua_touint64(L, 2);
			Lens.Gameplay.UI.PetData o = homeModule_Pet.OnGetPetDataByGuid(guid);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnIsHadIdleQueuePet(IntPtr L)
	{
		try
		{
			bool value = ((HomeModule_Pet)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnIsHadIdleQueuePet();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnIsRanchPet(IntPtr L)
	{
		try
		{
			HomeModule_Pet homeModule_Pet = (HomeModule_Pet)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				ulong guidPet = LuaRef.lua_touint64(L, 2);
				bool containPickup = LuaRef.lua_toboolean(L, 3);
				bool value = homeModule_Pet.OnIsRanchPet(guidPet, containPickup);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)))
			{
				ulong guidPet2 = LuaRef.lua_touint64(L, 2);
				bool value2 = homeModule_Pet.OnIsRanchPet(guidPet2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeModule_Pet.OnIsRanchPet!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnIsSpecialIdlePet(IntPtr L)
	{
		try
		{
			HomeModule_Pet homeModule_Pet = (HomeModule_Pet)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				ulong guidPet = LuaRef.lua_touint64(L, 2);
				bool needDel = LuaRef.lua_toboolean(L, 3);
				bool value = homeModule_Pet.OnIsSpecialIdlePet(guidPet, needDel);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)))
			{
				ulong guidPet2 = LuaRef.lua_touint64(L, 2);
				bool value2 = homeModule_Pet.OnIsSpecialIdlePet(guidPet2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeModule_Pet.OnIsSpecialIdlePet!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSetAllPetVisible(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Pet homeModule_Pet = (HomeModule_Pet)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<EEntityHideSource>(L, 3))
			{
				bool visible = LuaRef.lua_toboolean(L, 2);
				objectTranslator.Get(L, 3, out EEntityHideSource v);
				homeModule_Pet.OnSetAllPetVisible(visible, v);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool visible2 = LuaRef.lua_toboolean(L, 2);
				homeModule_Pet.OnSetAllPetVisible(visible2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeModule_Pet.OnSetAllPetVisible!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnRefreshAllPetEffect(IntPtr L)
	{
		try
		{
			((HomeModule_Pet)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnRefreshAllPetEffect();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_homePets(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Pet homeModule_Pet = (HomeModule_Pet)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeModule_Pet.homePets);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_homePetHasInit(IntPtr L)
	{
		try
		{
			HomeModule_Pet homeModule_Pet = (HomeModule_Pet)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, homeModule_Pet.homePetHasInit);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hideAllPet(IntPtr L)
	{
		try
		{
			HomeModule_Pet homeModule_Pet = (HomeModule_Pet)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, homeModule_Pet.hideAllPet);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsPetNecessaryModel(IntPtr L)
	{
		try
		{
			HomeModule_Pet homeModule_Pet = (HomeModule_Pet)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, homeModule_Pet.IsPetNecessaryModel);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_HugCdGlobal(IntPtr L)
	{
		try
		{
			HomeModule_Pet homeModule_Pet = (HomeModule_Pet)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, homeModule_Pet.HugCdGlobal);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_HugCdPersonal(IntPtr L)
	{
		try
		{
			HomeModule_Pet homeModule_Pet = (HomeModule_Pet)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, homeModule_Pet.HugCdPersonal);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_MaxIdlePetCount(IntPtr L)
	{
		try
		{
			HomeModule_Pet homeModule_Pet = (HomeModule_Pet)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, homeModule_Pet.MaxIdlePetCount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CurIdlePetCount(IntPtr L)
	{
		try
		{
			HomeModule_Pet homeModule_Pet = (HomeModule_Pet)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, homeModule_Pet.CurIdlePetCount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
