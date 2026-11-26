using System;
using System.Collections.Generic;
using Gameplay.UI.Manager.Reward;
using Lens.Gameplay.UI.Manager.Reward;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIManagerRewardRewardManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(RewardManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 7, 0, 0);
		Utils.RegisterFunc(L, -3, "ShowPage", _m_ShowPage);
		Utils.RegisterFunc(L, -3, "ShowTplReward", _m_ShowTplReward);
		Utils.RegisterFunc(L, -3, "ShowBattlePage", _m_ShowBattlePage);
		Utils.RegisterFunc(L, -3, "ShowFullPageReward", _m_ShowFullPageReward);
		Utils.RegisterFunc(L, -3, "GetItemTotalNum", _m_GetItemTotalNum);
		Utils.RegisterFunc(L, -3, "ShowReward_Lua", _m_ShowReward_Lua);
		Utils.RegisterFunc(L, -3, "ShowReward", _m_ShowReward);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 1, 1);
		Utils.RegisterFunc(L, -2, "UseCsImplementation", _g_get_UseCsImplementation);
		Utils.RegisterFunc(L, -1, "UseCsImplementation", _s_set_UseCsImplementation);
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
				RewardManager o = new RewardManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Manager.Reward.RewardManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowPage(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RewardManager rewardManager = (RewardManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<object>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				object sData = objectTranslator.GetObject(L, 2, typeof(object));
				int srcId = LuaRef.xlua_tointeger(L, 3);
				int pageRewardType = LuaRef.xlua_tointeger(L, 4);
				rewardManager.ShowPage(sData, srcId, pageRewardType);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<object>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				object sData2 = objectTranslator.GetObject(L, 2, typeof(object));
				int srcId2 = LuaRef.xlua_tointeger(L, 3);
				rewardManager.ShowPage(sData2, srcId2);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<object>(L, 2))
			{
				object sData3 = objectTranslator.GetObject(L, 2, typeof(object));
				rewardManager.ShowPage(sData3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Manager.Reward.RewardManager.ShowPage!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowTplReward(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RewardManager rewardManager = (RewardManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<object>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				object rewards = objectTranslator.GetObject(L, 2, typeof(object));
				int srcId = LuaRef.xlua_tointeger(L, 3);
				int pageRewardType = LuaRef.xlua_tointeger(L, 4);
				rewardManager.ShowTplReward(rewards, srcId, pageRewardType);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<object>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				object rewards2 = objectTranslator.GetObject(L, 2, typeof(object));
				int srcId2 = LuaRef.xlua_tointeger(L, 3);
				rewardManager.ShowTplReward(rewards2, srcId2);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<object>(L, 2))
			{
				object rewards3 = objectTranslator.GetObject(L, 2, typeof(object));
				rewardManager.ShowTplReward(rewards3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Manager.Reward.RewardManager.ShowTplReward!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowBattlePage(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RewardManager rewardManager = (RewardManager)objectTranslator.FastGetCSObj(L, 1);
			object sData = objectTranslator.GetObject(L, 2, typeof(object));
			object sType = objectTranslator.GetObject(L, 3, typeof(object));
			rewardManager.ShowBattlePage(sData, sType);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowFullPageReward(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RewardManager rewardManager = (RewardManager)objectTranslator.FastGetCSObj(L, 1);
			List<CommonItem> rewardsList = (List<CommonItem>)objectTranslator.GetObject(L, 2, typeof(List<CommonItem>));
			Action closeCallback = objectTranslator.GetDelegate<Action>(L, 3);
			string title = Lua.lua_tostring(L, 4);
			rewardManager.ShowFullPageReward(rewardsList, closeCallback, title);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetItemTotalNum(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RewardManager rewardManager = (RewardManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<RewardCommonItem>(L, 2))
			{
				RewardCommonItem itemData = (RewardCommonItem)objectTranslator.GetObject(L, 2, typeof(RewardCommonItem));
				int itemTotalNum = rewardManager.GetItemTotalNum(itemData);
				LuaRef.xlua_pushinteger(L, itemTotalNum);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<CommonItem>(L, 2))
			{
				CommonItem itemData2 = (CommonItem)objectTranslator.GetObject(L, 2, typeof(CommonItem));
				int itemTotalNum2 = rewardManager.GetItemTotalNum(itemData2);
				LuaRef.xlua_pushinteger(L, itemTotalNum2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Manager.Reward.RewardManager.GetItemTotalNum!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowReward_Lua(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RewardManager rewardManager = (RewardManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && objectTranslator.Assignable<object>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TTABLE) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6))
			{
				object rewards = objectTranslator.GetObject(L, 2, typeof(object));
				bool isOne = LuaRef.lua_toboolean(L, 3);
				LuaTable interactType = (LuaTable)objectTranslator.GetObject(L, 4, typeof(LuaTable));
				int src = LuaRef.xlua_tointeger(L, 5);
				bool needCombine = LuaRef.lua_toboolean(L, 6);
				rewardManager.ShowReward_Lua(rewards, isOne, interactType, src, needCombine);
				return 0;
			}
			if (num == 5 && objectTranslator.Assignable<object>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TTABLE) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				object rewards2 = objectTranslator.GetObject(L, 2, typeof(object));
				bool isOne2 = LuaRef.lua_toboolean(L, 3);
				LuaTable interactType2 = (LuaTable)objectTranslator.GetObject(L, 4, typeof(LuaTable));
				int src2 = LuaRef.xlua_tointeger(L, 5);
				rewardManager.ShowReward_Lua(rewards2, isOne2, interactType2, src2);
				return 0;
			}
			if (num == 4 && objectTranslator.Assignable<object>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TTABLE))
			{
				object rewards3 = objectTranslator.GetObject(L, 2, typeof(object));
				bool isOne3 = LuaRef.lua_toboolean(L, 3);
				LuaTable interactType3 = (LuaTable)objectTranslator.GetObject(L, 4, typeof(LuaTable));
				rewardManager.ShowReward_Lua(rewards3, isOne3, interactType3);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<object>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				object rewards4 = objectTranslator.GetObject(L, 2, typeof(object));
				bool isOne4 = LuaRef.lua_toboolean(L, 3);
				rewardManager.ShowReward_Lua(rewards4, isOne4);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<object>(L, 2))
			{
				object rewards5 = objectTranslator.GetObject(L, 2, typeof(object));
				rewardManager.ShowReward_Lua(rewards5);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Manager.Reward.RewardManager.ShowReward_Lua!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowReward(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RewardManager rewardManager = (RewardManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && objectTranslator.Assignable<Rewards>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<InteractType>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				Rewards rewards = (Rewards)objectTranslator.GetObject(L, 2, typeof(Rewards));
				bool isOne = LuaRef.lua_toboolean(L, 3);
				InteractType interactType = (InteractType)objectTranslator.GetObject(L, 4, typeof(InteractType));
				bool needCombine = LuaRef.lua_toboolean(L, 5);
				rewardManager.ShowReward(rewards, isOne, interactType, needCombine);
				return 0;
			}
			if (num == 4 && objectTranslator.Assignable<Rewards>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<InteractType>(L, 4))
			{
				Rewards rewards2 = (Rewards)objectTranslator.GetObject(L, 2, typeof(Rewards));
				bool isOne2 = LuaRef.lua_toboolean(L, 3);
				InteractType interactType2 = (InteractType)objectTranslator.GetObject(L, 4, typeof(InteractType));
				rewardManager.ShowReward(rewards2, isOne2, interactType2);
				return 0;
			}
			if (num == 5 && objectTranslator.Assignable<RewardShowBundle>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<InteractType>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				RewardShowBundle bundle = (RewardShowBundle)objectTranslator.GetObject(L, 2, typeof(RewardShowBundle));
				bool isOne3 = LuaRef.lua_toboolean(L, 3);
				InteractType interactType3 = (InteractType)objectTranslator.GetObject(L, 4, typeof(InteractType));
				bool needCombine2 = LuaRef.lua_toboolean(L, 5);
				rewardManager.ShowReward(bundle, isOne3, interactType3, needCombine2);
				return 0;
			}
			if (num == 4 && objectTranslator.Assignable<RewardShowBundle>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<InteractType>(L, 4))
			{
				RewardShowBundle bundle2 = (RewardShowBundle)objectTranslator.GetObject(L, 2, typeof(RewardShowBundle));
				bool isOne4 = LuaRef.lua_toboolean(L, 3);
				InteractType interactType4 = (InteractType)objectTranslator.GetObject(L, 4, typeof(InteractType));
				rewardManager.ShowReward(bundle2, isOne4, interactType4);
				return 0;
			}
			if (num == 6 && objectTranslator.Assignable<List<CommonItem>>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<InteractType>(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6))
			{
				List<CommonItem> commonItems = (List<CommonItem>)objectTranslator.GetObject(L, 2, typeof(List<CommonItem>));
				int src = LuaRef.xlua_tointeger(L, 3);
				bool isOne5 = LuaRef.lua_toboolean(L, 4);
				InteractType interactType5 = (InteractType)objectTranslator.GetObject(L, 5, typeof(InteractType));
				bool needCombine3 = LuaRef.lua_toboolean(L, 6);
				rewardManager.ShowReward(commonItems, src, isOne5, interactType5, needCombine3);
				return 0;
			}
			if (num == 5 && objectTranslator.Assignable<List<CommonItem>>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<InteractType>(L, 5))
			{
				List<CommonItem> commonItems2 = (List<CommonItem>)objectTranslator.GetObject(L, 2, typeof(List<CommonItem>));
				int src2 = LuaRef.xlua_tointeger(L, 3);
				bool isOne6 = LuaRef.lua_toboolean(L, 4);
				InteractType interactType6 = (InteractType)objectTranslator.GetObject(L, 5, typeof(InteractType));
				rewardManager.ShowReward(commonItems2, src2, isOne6, interactType6);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Manager.Reward.RewardManager.ShowReward!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_UseCsImplementation(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, RewardManager.UseCsImplementation);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_UseCsImplementation(IntPtr L)
	{
		try
		{
			RewardManager.UseCsImplementation = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
