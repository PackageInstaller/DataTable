using System;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIUtilDataNumUtilWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(DataNumUtil);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 7, 0, 0);
		Utils.RegisterFunc(L, -4, "GetNumString", _m_GetNumString_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetNumRatioString", _m_GetNumRatioString_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetItemNumRatio", _m_GetItemNumRatio_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetItemNum", _m_GetItemNum_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetNeedItemNum", _m_GetNeedItemNum_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetNumPercentString", _m_GetNumPercentString_xlua_st_);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Lens.Gameplay.UI.Util.DataNumUtil does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNumString_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) || LuaRef.lua_isint64(L, 1)) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				long num2 = LuaRef.lua_toint64(L, 1);
				bool needShowUnEnough = LuaRef.lua_toboolean(L, 2);
				string numString = DataNumUtil.GetNumString(num2, needShowUnEnough);
				Lua.lua_pushstring(L, numString);
				return 1;
			}
			if (num == 1 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) || LuaRef.lua_isint64(L, 1)))
			{
				string numString2 = DataNumUtil.GetNumString(LuaRef.lua_toint64(L, 1));
				Lua.lua_pushstring(L, numString2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Util.DataNumUtil.GetNumString!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNumRatioString_xlua_st_(IntPtr L)
	{
		try
		{
			long num = LuaRef.lua_toint64(L, 1);
			long needNum = LuaRef.lua_toint64(L, 2);
			string numRatioString = DataNumUtil.GetNumRatioString(num, needNum);
			Lua.lua_pushstring(L, numRatioString);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetItemNumRatio_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isint64(L, 2)))
			{
				int itemId = LuaRef.xlua_tointeger(L, 1);
				long needNum = LuaRef.lua_toint64(L, 2);
				string itemNumRatio = DataNumUtil.GetItemNumRatio(itemId, needNum);
				Lua.lua_pushstring(L, itemNumRatio);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) || LuaRef.lua_isint64(L, 3)))
			{
				int itemType = LuaRef.xlua_tointeger(L, 1);
				int itemId2 = LuaRef.xlua_tointeger(L, 2);
				long needNum2 = LuaRef.lua_toint64(L, 3);
				string itemNumRatio2 = DataNumUtil.GetItemNumRatio(itemType, itemId2, needNum2);
				Lua.lua_pushstring(L, itemNumRatio2);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<RewardData>(L, 1) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isint64(L, 2)))
			{
				objectTranslator.Get(L, 1, out RewardData v);
				long needNum3 = LuaRef.lua_toint64(L, 2);
				string itemNumRatio3 = DataNumUtil.GetItemNumRatio(v, needNum3);
				Lua.lua_pushstring(L, itemNumRatio3);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<CommonItem>(L, 1) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isint64(L, 2)))
			{
				CommonItem itemData = (CommonItem)objectTranslator.GetObject(L, 1, typeof(CommonItem));
				long needNum4 = LuaRef.lua_toint64(L, 2);
				string itemNumRatio4 = DataNumUtil.GetItemNumRatio(itemData, needNum4);
				Lua.lua_pushstring(L, itemNumRatio4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Util.DataNumUtil.GetItemNumRatio!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetItemNum_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isint64(L, 2)))
			{
				int itemId = LuaRef.xlua_tointeger(L, 1);
				long needNum = LuaRef.lua_toint64(L, 2);
				string itemNum = DataNumUtil.GetItemNum(itemId, needNum);
				Lua.lua_pushstring(L, itemNum);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) || LuaRef.lua_isint64(L, 3)))
			{
				int itemType = LuaRef.xlua_tointeger(L, 1);
				int itemId2 = LuaRef.xlua_tointeger(L, 2);
				long needNum2 = LuaRef.lua_toint64(L, 3);
				string itemNum2 = DataNumUtil.GetItemNum(itemType, itemId2, needNum2);
				Lua.lua_pushstring(L, itemNum2);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<RewardData>(L, 1) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isint64(L, 2)))
			{
				objectTranslator.Get(L, 1, out RewardData v);
				long needNum3 = LuaRef.lua_toint64(L, 2);
				string itemNum3 = DataNumUtil.GetItemNum(v, needNum3);
				Lua.lua_pushstring(L, itemNum3);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<CommonItem>(L, 1) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isint64(L, 2)))
			{
				CommonItem itemData = (CommonItem)objectTranslator.GetObject(L, 1, typeof(CommonItem));
				long needNum4 = LuaRef.lua_toint64(L, 2);
				string itemNum4 = DataNumUtil.GetItemNum(itemData, needNum4);
				Lua.lua_pushstring(L, itemNum4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Util.DataNumUtil.GetItemNum!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNeedItemNum_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isint64(L, 2)))
			{
				int itemId = LuaRef.xlua_tointeger(L, 1);
				long needNum = LuaRef.lua_toint64(L, 2);
				string needItemNum = DataNumUtil.GetNeedItemNum(itemId, needNum);
				Lua.lua_pushstring(L, needItemNum);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) || LuaRef.lua_isint64(L, 3)))
			{
				int itemType = LuaRef.xlua_tointeger(L, 1);
				int itemId2 = LuaRef.xlua_tointeger(L, 2);
				long needNum2 = LuaRef.lua_toint64(L, 3);
				string needItemNum2 = DataNumUtil.GetNeedItemNum(itemType, itemId2, needNum2);
				Lua.lua_pushstring(L, needItemNum2);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<RewardData>(L, 1) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isint64(L, 2)))
			{
				objectTranslator.Get(L, 1, out RewardData v);
				long needNum3 = LuaRef.lua_toint64(L, 2);
				string needItemNum3 = DataNumUtil.GetNeedItemNum(v, needNum3);
				Lua.lua_pushstring(L, needItemNum3);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<CommonItem>(L, 1) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isint64(L, 2)))
			{
				CommonItem itemData = (CommonItem)objectTranslator.GetObject(L, 1, typeof(CommonItem));
				long needNum4 = LuaRef.lua_toint64(L, 2);
				string needItemNum4 = DataNumUtil.GetNeedItemNum(itemData, needNum4);
				Lua.lua_pushstring(L, needItemNum4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Util.DataNumUtil.GetNeedItemNum!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNumPercentString_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) || LuaRef.lua_isint64(L, 1)) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				long num2 = LuaRef.lua_toint64(L, 1);
				bool needShowUnEnough = LuaRef.lua_toboolean(L, 2);
				string numPercentString = DataNumUtil.GetNumPercentString(num2, needShowUnEnough);
				Lua.lua_pushstring(L, numPercentString);
				return 1;
			}
			if (num == 1 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) || LuaRef.lua_isint64(L, 1)))
			{
				string numPercentString2 = DataNumUtil.GetNumPercentString(LuaRef.lua_toint64(L, 1));
				Lua.lua_pushstring(L, numPercentString2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Util.DataNumUtil.GetNumPercentString!");
	}
}
