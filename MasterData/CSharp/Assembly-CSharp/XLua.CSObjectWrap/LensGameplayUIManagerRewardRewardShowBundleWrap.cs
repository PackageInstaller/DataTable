using System;
using System.Collections.Generic;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Manager.Reward;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIManagerRewardRewardShowBundleWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(RewardShowBundle);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 2, 7, 7);
		Utils.RegisterFunc(L, -3, "ConstructOne", _m_ConstructOne);
		Utils.RegisterFunc(L, -3, "ConstructList", _m_ConstructList);
		Utils.RegisterFunc(L, -2, "src", _g_get_src);
		Utils.RegisterFunc(L, -2, "rewards", _g_get_rewards);
		Utils.RegisterFunc(L, -2, "ignoreQueueCheck", _g_get_ignoreQueueCheck);
		Utils.RegisterFunc(L, -2, "rewardShowType", _g_get_rewardShowType);
		Utils.RegisterFunc(L, -2, "rewardShowTypeSpecified", _g_get_rewardShowTypeSpecified);
		Utils.RegisterFunc(L, -2, "forceShow", _g_get_forceShow);
		Utils.RegisterFunc(L, -2, "title", _g_get_title);
		Utils.RegisterFunc(L, -1, "src", _s_set_src);
		Utils.RegisterFunc(L, -1, "rewards", _s_set_rewards);
		Utils.RegisterFunc(L, -1, "ignoreQueueCheck", _s_set_ignoreQueueCheck);
		Utils.RegisterFunc(L, -1, "rewardShowType", _s_set_rewardShowType);
		Utils.RegisterFunc(L, -1, "rewardShowTypeSpecified", _s_set_rewardShowTypeSpecified);
		Utils.RegisterFunc(L, -1, "forceShow", _s_set_forceShow);
		Utils.RegisterFunc(L, -1, "title", _s_set_title);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 2, 0, 0);
		Utils.RegisterFunc(L, -4, "Create", _m_Create_xlua_st_);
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
				RewardShowBundle o = new RewardShowBundle();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Manager.Reward.RewardShowBundle constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ConstructOne(IntPtr L)
	{
		try
		{
			RewardShowBundle rewardShowBundle = (RewardShowBundle)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong guid = LuaRef.lua_touint64(L, 2);
			int itemid = LuaRef.xlua_tointeger(L, 3);
			int itemnum = LuaRef.xlua_tointeger(L, 4);
			int itemtype = LuaRef.xlua_tointeger(L, 5);
			rewardShowBundle.ConstructOne(guid, itemid, itemnum, itemtype);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Create_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<Rewards>(L, 1))
			{
				RewardShowBundle o = RewardShowBundle.Create((Rewards)objectTranslator.GetObject(L, 1, typeof(Rewards)));
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 6 && objectTranslator.Assignable<List<Protocal.Cs.CommonItem>>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5) && objectTranslator.Assignable<DataConst.rewardShowType>(L, 6))
			{
				List<Protocal.Cs.CommonItem> dataList = (List<Protocal.Cs.CommonItem>)objectTranslator.GetObject(L, 1, typeof(List<Protocal.Cs.CommonItem>));
				int src = LuaRef.xlua_tointeger(L, 2);
				bool forceShow = LuaRef.lua_toboolean(L, 3);
				string title = Lua.lua_tostring(L, 4);
				bool ignoreQueueCheck = LuaRef.lua_toboolean(L, 5);
				objectTranslator.Get(L, 6, out DataConst.rewardShowType v);
				RewardShowBundle o2 = RewardShowBundle.Create(dataList, src, forceShow, title, ignoreQueueCheck, v);
				objectTranslator.Push(L, o2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Manager.Reward.RewardShowBundle.Create!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ConstructList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RewardShowBundle rewardShowBundle = (RewardShowBundle)objectTranslator.FastGetCSObj(L, 1);
			object dataList = objectTranslator.GetObject(L, 2, typeof(object));
			rewardShowBundle.ConstructList(dataList);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_src(IntPtr L)
	{
		try
		{
			RewardShowBundle rewardShowBundle = (RewardShowBundle)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, rewardShowBundle.src);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rewards(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RewardShowBundle rewardShowBundle = (RewardShowBundle)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, rewardShowBundle.rewards);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ignoreQueueCheck(IntPtr L)
	{
		try
		{
			RewardShowBundle rewardShowBundle = (RewardShowBundle)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, rewardShowBundle.ignoreQueueCheck);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rewardShowType(IntPtr L)
	{
		try
		{
			RewardShowBundle rewardShowBundle = (RewardShowBundle)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, rewardShowBundle.rewardShowType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rewardShowTypeSpecified(IntPtr L)
	{
		try
		{
			RewardShowBundle rewardShowBundle = (RewardShowBundle)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, rewardShowBundle.rewardShowTypeSpecified);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_forceShow(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RewardShowBundle rewardShowBundle = (RewardShowBundle)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushAny(L, rewardShowBundle.forceShow);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_title(IntPtr L)
	{
		try
		{
			RewardShowBundle rewardShowBundle = (RewardShowBundle)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, rewardShowBundle.title);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_src(IntPtr L)
	{
		try
		{
			((RewardShowBundle)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).src = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_rewards(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((RewardShowBundle)objectTranslator.FastGetCSObj(L, 1)).rewards = (List<RewardCommonItem>)objectTranslator.GetObject(L, 2, typeof(List<RewardCommonItem>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_ignoreQueueCheck(IntPtr L)
	{
		try
		{
			((RewardShowBundle)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ignoreQueueCheck = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_rewardShowType(IntPtr L)
	{
		try
		{
			((RewardShowBundle)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).rewardShowType = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_rewardShowTypeSpecified(IntPtr L)
	{
		try
		{
			((RewardShowBundle)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).rewardShowTypeSpecified = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_forceShow(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RewardShowBundle rewardShowBundle = (RewardShowBundle)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out bool? v);
			rewardShowBundle.forceShow = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_title(IntPtr L)
	{
		try
		{
			((RewardShowBundle)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).title = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
