using System;
using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Managers.CostumeChangeManager;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayPlayerModuleAvatarDataWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(AvatarData);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 29, 9, 0);
		Utils.RegisterFunc(L, -3, "Freeze", _m_Freeze);
		Utils.RegisterFunc(L, -3, "GetClothId", _m_GetClothId);
		Utils.RegisterFunc(L, -3, "GetWeaponId", _m_GetWeaponId);
		Utils.RegisterFunc(L, -3, "GetTeamPic", _m_GetTeamPic);
		Utils.RegisterFunc(L, -3, "GetModelPath", _m_GetModelPath);
		Utils.RegisterFunc(L, -3, "GetAnimatorPath", _m_GetAnimatorPath);
		Utils.RegisterFunc(L, -3, "GetPartPath", _m_GetPartPath);
		Utils.RegisterFunc(L, -3, "GetWardrobeId", _m_GetWardrobeId);
		Utils.RegisterFunc(L, -3, "SetColorFormulaId", _m_SetColorFormulaId);
		Utils.RegisterFunc(L, -3, "SetWardrobeId", _m_SetWardrobeId);
		Utils.RegisterFunc(L, -3, "SetPartPresetId", _m_SetPartPresetId);
		Utils.RegisterFunc(L, -3, "GetPartPresetId", _m_GetPartPresetId);
		Utils.RegisterFunc(L, -3, "GetColorId", _m_GetColorId);
		Utils.RegisterFunc(L, -3, "GetColorIds", _m_GetColorIds);
		Utils.RegisterFunc(L, -3, "SetColorId", _m_SetColorId);
		Utils.RegisterFunc(L, -3, "SetClothesId", _m_SetClothesId);
		Utils.RegisterFunc(L, -3, "RemoveClothesId", _m_RemoveClothesId);
		Utils.RegisterFunc(L, -3, "ResetClothColorDic", _m_ResetClothColorDic);
		Utils.RegisterFunc(L, -3, "SetClothColor", _m_SetClothColor);
		Utils.RegisterFunc(L, -3, "SetClothColorFormulaId", _m_SetClothColorFormulaId);
		Utils.RegisterFunc(L, -3, "SetSilkValue", _m_SetSilkValue);
		Utils.RegisterFunc(L, -3, "Refresh", _m_Refresh);
		Utils.RegisterFunc(L, -3, "SetSex", _m_SetSex);
		Utils.RegisterFunc(L, -3, "CopyPartInfoFrom", _m_CopyPartInfoFrom);
		Utils.RegisterFunc(L, -3, "CopyClothesFrom", _m_CopyClothesFrom);
		Utils.RegisterFunc(L, -3, "Clone", _m_Clone);
		Utils.RegisterFunc(L, -3, "SetPresetIdByClothId", _m_SetPresetIdByClothId);
		Utils.RegisterFunc(L, -3, "SetDefaultAvatarData", _m_SetDefaultAvatarData);
		Utils.RegisterFunc(L, -3, "ClearClothes", _m_ClearClothes);
		Utils.RegisterFunc(L, -2, "IsFrozen", _g_get_IsFrozen);
		Utils.RegisterFunc(L, -2, "Sex", _g_get_Sex);
		Utils.RegisterFunc(L, -2, "Complexion", _g_get_Complexion);
		Utils.RegisterFunc(L, -2, "PartInfoDict", _g_get_PartInfoDict);
		Utils.RegisterFunc(L, -2, "Clothes2PresetId", _g_get_Clothes2PresetId);
		Utils.RegisterFunc(L, -2, "ClothesDict", _g_get_ClothesDict);
		Utils.RegisterFunc(L, -2, "ClothesColorFormula", _g_get_ClothesColorFormula);
		Utils.RegisterFunc(L, -2, "ClothesColorPair", _g_get_ClothesColorPair);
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
				AvatarData o = new AvatarData();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.AvatarData constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Freeze(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarData o = ((AvatarData)objectTranslator.FastGetCSObj(L, 1)).Freeze();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetClothId(IntPtr L)
	{
		try
		{
			int clothId = ((AvatarData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetClothId();
			LuaRef.xlua_pushinteger(L, clothId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetWeaponId(IntPtr L)
	{
		try
		{
			int weaponId = ((AvatarData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetWeaponId();
			LuaRef.xlua_pushinteger(L, weaponId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTeamPic(IntPtr L)
	{
		try
		{
			string teamPic = ((AvatarData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetTeamPic();
			Lua.lua_pushstring(L, teamPic);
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
			AvatarData avatarData = (AvatarData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int heroConfigId = LuaRef.xlua_tointeger(L, 2);
			string modelPath = avatarData.GetModelPath(heroConfigId);
			Lua.lua_pushstring(L, modelPath);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAnimatorPath(IntPtr L)
	{
		try
		{
			AvatarData avatarData = (AvatarData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int heroConfigId = LuaRef.xlua_tointeger(L, 2);
			string animatorPath = avatarData.GetAnimatorPath(heroConfigId);
			Lua.lua_pushstring(L, animatorPath);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPartPath(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarData avatarData = (AvatarData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ClothesControl.EClothesRegion v);
			int clothingItemId = LuaRef.xlua_tointeger(L, 3);
			string partPath = avatarData.GetPartPath(v, clothingItemId);
			Lua.lua_pushstring(L, partPath);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetWardrobeId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarData avatarData = (AvatarData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EPlayerModType v);
			int wardrobeId = avatarData.GetWardrobeId(v);
			LuaRef.xlua_pushinteger(L, wardrobeId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetColorFormulaId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarData avatarData = (AvatarData)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<EPlayerModType>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				objectTranslator.Get(L, 2, out EPlayerModType v);
				int formulaId = LuaRef.xlua_tointeger(L, 3);
				int eyeOffset = LuaRef.xlua_tointeger(L, 4);
				avatarData.SetColorFormulaId(v, formulaId, eyeOffset);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<EPlayerModType>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out EPlayerModType v2);
				int formulaId2 = LuaRef.xlua_tointeger(L, 3);
				avatarData.SetColorFormulaId(v2, formulaId2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.AvatarData.SetColorFormulaId!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetWardrobeId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarData avatarData = (AvatarData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EPlayerModType v);
			int wardrobeId = LuaRef.xlua_tointeger(L, 3);
			avatarData.SetWardrobeId(v, wardrobeId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPartPresetId(IntPtr L)
	{
		try
		{
			AvatarData avatarData = (AvatarData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				int modType = LuaRef.xlua_tointeger(L, 2);
				int presetId = LuaRef.xlua_tointeger(L, 3);
				int offset = LuaRef.xlua_tointeger(L, 4);
				avatarData.SetPartPresetId(modType, presetId, offset);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int modType2 = LuaRef.xlua_tointeger(L, 2);
				int presetId2 = LuaRef.xlua_tointeger(L, 3);
				avatarData.SetPartPresetId(modType2, presetId2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.AvatarData.SetPartPresetId!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPartPresetId(IntPtr L)
	{
		try
		{
			AvatarData avatarData = (AvatarData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int modType = LuaRef.xlua_tointeger(L, 2);
				int eyeOffset = LuaRef.xlua_tointeger(L, 3);
				int partPresetId = avatarData.GetPartPresetId(modType, eyeOffset);
				LuaRef.xlua_pushinteger(L, partPresetId);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int modType2 = LuaRef.xlua_tointeger(L, 2);
				int partPresetId2 = avatarData.GetPartPresetId(modType2);
				LuaRef.xlua_pushinteger(L, partPresetId2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.AvatarData.GetPartPresetId!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetColorId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarData avatarData = (AvatarData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EPlayerModType v);
			int colorIndex = LuaRef.xlua_tointeger(L, 3);
			int colorId = avatarData.GetColorId(v, colorIndex);
			LuaRef.xlua_pushinteger(L, colorId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetColorIds(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarData avatarData = (AvatarData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EPlayerModType v);
			IReadOnlyList<int> colorIds = avatarData.GetColorIds(v);
			objectTranslator.PushAny(L, colorIds);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetColorId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarData avatarData = (AvatarData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EPlayerModType v);
			int colorId = LuaRef.xlua_tointeger(L, 3);
			int colorIndex = LuaRef.xlua_tointeger(L, 4);
			avatarData.SetColorId(v, colorId, colorIndex);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetClothesId(IntPtr L)
	{
		try
		{
			AvatarData avatarData = (AvatarData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int clothesId = LuaRef.xlua_tointeger(L, 2);
			avatarData.SetClothesId(clothesId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveClothesId(IntPtr L)
	{
		try
		{
			AvatarData avatarData = (AvatarData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int clothId = LuaRef.xlua_tointeger(L, 2);
			avatarData.RemoveClothesId(clothId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetClothColorDic(IntPtr L)
	{
		try
		{
			AvatarData avatarData = (AvatarData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int clothId = LuaRef.xlua_tointeger(L, 2);
			avatarData.ResetClothColorDic(clothId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetClothColor(IntPtr L)
	{
		try
		{
			AvatarData avatarData = (AvatarData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int clothId = LuaRef.xlua_tointeger(L, 2);
			int region = LuaRef.xlua_tointeger(L, 3);
			int colorInt = LuaRef.xlua_tointeger(L, 4);
			avatarData.SetClothColor(clothId, region, colorInt);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetClothColorFormulaId(IntPtr L)
	{
		try
		{
			AvatarData avatarData = (AvatarData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int clothId = LuaRef.xlua_tointeger(L, 2);
			int colorFormulaId = LuaRef.xlua_tointeger(L, 3);
			avatarData.SetClothColorFormulaId(clothId, colorFormulaId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSilkValue(IntPtr L)
	{
		try
		{
			AvatarData avatarData = (AvatarData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int clothId = LuaRef.xlua_tointeger(L, 2);
			int stockingId = LuaRef.xlua_tointeger(L, 3);
			int silkValue = LuaRef.xlua_tointeger(L, 4);
			avatarData.SetSilkValue(clothId, stockingId, silkValue);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Refresh(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarData avatarData = (AvatarData)objectTranslator.FastGetCSObj(L, 1);
			PlayerWardrobeData data = (PlayerWardrobeData)objectTranslator.GetObject(L, 2, typeof(PlayerWardrobeData));
			avatarData.Refresh(data);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSex(IntPtr L)
	{
		try
		{
			AvatarData avatarData = (AvatarData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int sex = LuaRef.xlua_tointeger(L, 2);
			avatarData.SetSex(sex);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CopyPartInfoFrom(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarData avatarData = (AvatarData)objectTranslator.FastGetCSObj(L, 1);
			AvatarData source = (AvatarData)objectTranslator.GetObject(L, 2, typeof(AvatarData));
			avatarData.CopyPartInfoFrom(source);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CopyClothesFrom(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarData avatarData = (AvatarData)objectTranslator.FastGetCSObj(L, 1);
			AvatarData source = (AvatarData)objectTranslator.GetObject(L, 2, typeof(AvatarData));
			avatarData.CopyClothesFrom(source);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Clone(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarData o = ((AvatarData)objectTranslator.FastGetCSObj(L, 1)).Clone();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPresetIdByClothId(IntPtr L)
	{
		try
		{
			AvatarData avatarData = (AvatarData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int clothId = LuaRef.xlua_tointeger(L, 2);
			int presetId = LuaRef.xlua_tointeger(L, 3);
			avatarData.SetPresetIdByClothId(clothId, presetId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetDefaultAvatarData(IntPtr L)
	{
		try
		{
			AvatarData avatarData = (AvatarData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int sex = LuaRef.xlua_tointeger(L, 2);
			avatarData.SetDefaultAvatarData(sex);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearClothes(IntPtr L)
	{
		try
		{
			AvatarData avatarData = (AvatarData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int count = LuaRef.xlua_tointeger(L, 2);
				avatarData.ClearClothes(count);
				return 0;
			}
			if (num == 1)
			{
				avatarData.ClearClothes();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.AvatarData.ClearClothes!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsFrozen(IntPtr L)
	{
		try
		{
			AvatarData avatarData = (AvatarData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, avatarData.IsFrozen);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Sex(IntPtr L)
	{
		try
		{
			AvatarData avatarData = (AvatarData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, avatarData.Sex);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Complexion(IntPtr L)
	{
		try
		{
			AvatarData avatarData = (AvatarData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, avatarData.Complexion);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_PartInfoDict(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarData avatarData = (AvatarData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushAny(L, avatarData.PartInfoDict);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Clothes2PresetId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarData avatarData = (AvatarData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushAny(L, avatarData.Clothes2PresetId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ClothesDict(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarData avatarData = (AvatarData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushAny(L, avatarData.ClothesDict);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ClothesColorFormula(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarData avatarData = (AvatarData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushAny(L, avatarData.ClothesColorFormula);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ClothesColorPair(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarData avatarData = (AvatarData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushAny(L, avatarData.ClothesColorPair);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
