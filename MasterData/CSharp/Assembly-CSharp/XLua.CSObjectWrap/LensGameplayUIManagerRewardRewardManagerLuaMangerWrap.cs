using System;
using Lens.Gameplay.UI.Manager.Reward;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIManagerRewardRewardManagerLuaMangerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(RewardManagerLuaManger);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 7, 1, 1);
		Utils.RegisterFunc(L, -4, "ShowReward", _m_ShowReward_xlua_st_);
		Utils.RegisterFunc(L, -4, "ShowPage", _m_ShowPage_xlua_st_);
		Utils.RegisterFunc(L, -4, "ShowTplReward", _m_ShowTplReward_xlua_st_);
		Utils.RegisterFunc(L, -4, "ShowBattlePage", _m_ShowBattlePage_xlua_st_);
		Utils.RegisterFunc(L, -4, "ShowFullPageReward", _m_ShowFullPageReward_xlua_st_);
		Utils.RegisterFunc(L, -4, "HasMorePetEgg", _m_HasMorePetEgg_xlua_st_);
		Utils.RegisterFunc(L, -2, "IsUseCsImplementation", _g_get_IsUseCsImplementation);
		Utils.RegisterFunc(L, -1, "IsUseCsImplementation", _s_set_IsUseCsImplementation);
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
				RewardManagerLuaManger o = new RewardManagerLuaManger();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Manager.Reward.RewardManagerLuaManger constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowReward_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			object rewards = objectTranslator.GetObject(L, 1, typeof(object));
			bool isOne = LuaRef.lua_toboolean(L, 2);
			LuaTable interactType = (LuaTable)objectTranslator.GetObject(L, 3, typeof(LuaTable));
			int src = LuaRef.xlua_tointeger(L, 4);
			bool needCombine = LuaRef.lua_toboolean(L, 5);
			RewardManagerLuaManger.ShowReward(rewards, isOne, interactType, src, needCombine);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowPage_xlua_st_(IntPtr L)
	{
		try
		{
			object sData = ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(object));
			int srcId = LuaRef.xlua_tointeger(L, 2);
			int pageRewardType = LuaRef.xlua_tointeger(L, 3);
			RewardManagerLuaManger.ShowPage(sData, srcId, pageRewardType);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowTplReward_xlua_st_(IntPtr L)
	{
		try
		{
			object rewards = ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(object));
			int srcId = LuaRef.xlua_tointeger(L, 2);
			int pageRewardType = LuaRef.xlua_tointeger(L, 3);
			RewardManagerLuaManger.ShowTplReward(rewards, srcId, pageRewardType);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowBattlePage_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			object sData = objectTranslator.GetObject(L, 1, typeof(object));
			object sType = objectTranslator.GetObject(L, 2, typeof(object));
			RewardManagerLuaManger.ShowBattlePage(sData, sType);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowFullPageReward_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			object rewardsList = objectTranslator.GetObject(L, 1, typeof(object));
			Action closeCallback = objectTranslator.GetDelegate<Action>(L, 2);
			string title = Lua.lua_tostring(L, 3);
			RewardManagerLuaManger.ShowFullPageReward(rewardsList, closeCallback, title);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasMorePetEgg_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = RewardManagerLuaManger.HasMorePetEgg();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsUseCsImplementation(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, RewardManagerLuaManger.IsUseCsImplementation);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_IsUseCsImplementation(IntPtr L)
	{
		try
		{
			RewardManagerLuaManger.IsUseCsImplementation = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
