using System;
using System.Collections.Generic;
using Lens.Gameplay.Home;
using Lens.Gameplay.UI.Home;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayHomeHomeModule_CropWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(HomeModule_Crop);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 12, 1, 0);
		Utils.RegisterFunc(L, -3, "TrySetHomePetAutoWorkData", _m_TrySetHomePetAutoWorkData);
		Utils.RegisterFunc(L, -3, "GetIsAnyHomePetAutoWorkingOnTargetFieldBuild", _m_GetIsAnyHomePetAutoWorkingOnTargetFieldBuild);
		Utils.RegisterFunc(L, -3, "GetIsAnyHomePetAutoWorkingOnTargetFieldBuildExcludePetGuid", _m_GetIsAnyHomePetAutoWorkingOnTargetFieldBuildExcludePetGuid);
		Utils.RegisterFunc(L, -3, "ReqSetHomeCropOptionSettingStatus", _m_ReqSetHomeCropOptionSettingStatus);
		Utils.RegisterFunc(L, -3, "OnPlayerAttackCrop", _m_OnPlayerAttackCrop);
		Utils.RegisterFunc(L, -3, "ReqHarvestFieldList", _m_ReqHarvestFieldList);
		Utils.RegisterFunc(L, -3, "PlayGoldenCropHarvestAudio", _m_PlayGoldenCropHarvestAudio);
		Utils.RegisterFunc(L, -3, "PlayFruitTreeStartRelocateAudio", _m_PlayFruitTreeStartRelocateAudio);
		Utils.RegisterFunc(L, -3, "PlayFruitTreeMoveAudio", _m_PlayFruitTreeMoveAudio);
		Utils.RegisterFunc(L, -3, "PlayFruitTreeEndRelocateAudio", _m_PlayFruitTreeEndRelocateAudio);
		Utils.RegisterFunc(L, -3, "PlayAutoPlantHighStarSeedAudio", _m_PlayAutoPlantHighStarSeedAudio);
		Utils.RegisterFunc(L, -3, "PlayAutoReceiveSeedAudio", _m_PlayAutoReceiveSeedAudio);
		Utils.RegisterFunc(L, -2, "homeLaborType2PetGuid2AutoWorkTargetFieldBuildGuidDicDic", _g_get_homeLaborType2PetGuid2AutoWorkTargetFieldBuildGuidDicDic);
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
				HomeModule_Crop o = new HomeModule_Crop();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeModule_Crop constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TrySetHomePetAutoWorkData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Crop homeModule_Crop = (HomeModule_Crop)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out HomeModule_Crop.HomePetAutoWorkParams v);
			homeModule_Crop.TrySetHomePetAutoWorkData(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsAnyHomePetAutoWorkingOnTargetFieldBuild(IntPtr L)
	{
		try
		{
			HomeModule_Crop homeModule_Crop = (HomeModule_Crop)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint targetFieldBuildGuid = LuaRef.xlua_touint(L, 2);
			bool isAnyHomePetAutoWorkingOnTargetFieldBuild = homeModule_Crop.GetIsAnyHomePetAutoWorkingOnTargetFieldBuild(targetFieldBuildGuid);
			LuaRef.lua_pushboolean(L, isAnyHomePetAutoWorkingOnTargetFieldBuild);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsAnyHomePetAutoWorkingOnTargetFieldBuildExcludePetGuid(IntPtr L)
	{
		try
		{
			HomeModule_Crop homeModule_Crop = (HomeModule_Crop)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint targetFieldBuildGuid = LuaRef.xlua_touint(L, 2);
			ulong excludePetGuid = LuaRef.lua_touint64(L, 3);
			bool isAnyHomePetAutoWorkingOnTargetFieldBuildExcludePetGuid = homeModule_Crop.GetIsAnyHomePetAutoWorkingOnTargetFieldBuildExcludePetGuid(targetFieldBuildGuid, excludePetGuid);
			LuaRef.lua_pushboolean(L, isAnyHomePetAutoWorkingOnTargetFieldBuildExcludePetGuid);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqSetHomeCropOptionSettingStatus(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Crop homeModule_Crop = (HomeModule_Crop)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out HomeStoreModule_Crop.EHomeCorpSetting val);
			bool isOn = LuaRef.lua_toboolean(L, 3);
			homeModule_Crop.ReqSetHomeCropOptionSettingStatus(val, isOn);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnPlayerAttackCrop(IntPtr L)
	{
		try
		{
			((HomeModule_Crop)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnPlayerAttackCrop();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqHarvestFieldList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Crop homeModule_Crop = (HomeModule_Crop)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<List<uint>>(L, 2) && objectTranslator.Assignable<Action<CSHomeHarvestResultList>>(L, 3))
			{
				List<uint> buildGuidList = (List<uint>)objectTranslator.GetObject(L, 2, typeof(List<uint>));
				Action<CSHomeHarvestResultList> callback = objectTranslator.GetDelegate<Action<CSHomeHarvestResultList>>(L, 3);
				homeModule_Crop.ReqHarvestFieldList(buildGuidList, callback);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<List<uint>>(L, 2))
			{
				List<uint> buildGuidList2 = (List<uint>)objectTranslator.GetObject(L, 2, typeof(List<uint>));
				homeModule_Crop.ReqHarvestFieldList(buildGuidList2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeModule_Crop.ReqHarvestFieldList!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayGoldenCropHarvestAudio(IntPtr L)
	{
		try
		{
			((HomeModule_Crop)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PlayGoldenCropHarvestAudio();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayFruitTreeStartRelocateAudio(IntPtr L)
	{
		try
		{
			((HomeModule_Crop)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PlayFruitTreeStartRelocateAudio();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayFruitTreeMoveAudio(IntPtr L)
	{
		try
		{
			((HomeModule_Crop)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PlayFruitTreeMoveAudio();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayFruitTreeEndRelocateAudio(IntPtr L)
	{
		try
		{
			((HomeModule_Crop)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PlayFruitTreeEndRelocateAudio();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayAutoPlantHighStarSeedAudio(IntPtr L)
	{
		try
		{
			((HomeModule_Crop)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PlayAutoPlantHighStarSeedAudio();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayAutoReceiveSeedAudio(IntPtr L)
	{
		try
		{
			((HomeModule_Crop)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PlayAutoReceiveSeedAudio();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_homeLaborType2PetGuid2AutoWorkTargetFieldBuildGuidDicDic(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Crop homeModule_Crop = (HomeModule_Crop)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeModule_Crop.homeLaborType2PetGuid2AutoWorkTargetFieldBuildGuidDicDic);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
