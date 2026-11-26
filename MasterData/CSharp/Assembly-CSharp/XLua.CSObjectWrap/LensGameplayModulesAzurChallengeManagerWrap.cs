using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesAzurChallengeManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(ChallengeManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 15, 2, 0);
		Utils.RegisterFunc(L, -3, "HasMutexKey", _m_HasMutexKey);
		Utils.RegisterFunc(L, -3, "ShowChallengeTarget", _m_ShowChallengeTarget);
		Utils.RegisterFunc(L, -3, "GetOperateHandle", _m_GetOperateHandle);
		Utils.RegisterFunc(L, -3, "GetCurrentViewData", _m_GetCurrentViewData);
		Utils.RegisterFunc(L, -3, "GetCurrentTimeData", _m_GetCurrentTimeData);
		Utils.RegisterFunc(L, -3, "GetCurrentDungeonItems", _m_GetCurrentDungeonItems);
		Utils.RegisterFunc(L, -3, "CheckChallengeTargetUIOpened", _m_CheckChallengeTargetUIOpened);
		Utils.RegisterFunc(L, -3, "HasActiveChallengeTargetContent", _m_HasActiveChallengeTargetContent);
		Utils.RegisterFunc(L, -3, "HasActiveChallengeContent", _m_HasActiveChallengeContent);
		Utils.RegisterFunc(L, -3, "CloseChallengeTarget", _m_CloseChallengeTarget);
		Utils.RegisterFunc(L, -3, "CloseEmptyTargetPage", _m_CloseEmptyTargetPage);
		Utils.RegisterFunc(L, -3, "PlayStartAnim", _m_PlayStartAnim);
		Utils.RegisterFunc(L, -3, "ShowChallengeSettle", _m_ShowChallengeSettle);
		Utils.RegisterFunc(L, -3, "CloseAllPage", _m_CloseAllPage);
		Utils.RegisterFunc(L, -3, "CloseStartPage", _m_CloseStartPage);
		Utils.RegisterFunc(L, -2, "ShowResetKeyP", _g_get_ShowResetKeyP);
		Utils.RegisterFunc(L, -2, "RepeatGuideId", _g_get_RepeatGuideId);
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
				ChallengeManager o = new ChallengeManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.ChallengeManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasMutexKey(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ChallengeManager challengeManager = (ChallengeManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ChallengeMutexKey v);
			bool value = challengeManager.HasMutexKey(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowChallengeTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ChallengeManager challengeManager = (ChallengeManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<ChallengeMutexKey>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out ChallengeMutexKey v);
				bool showTargetPage = LuaRef.lua_toboolean(L, 3);
				ChallengeOperateHandle challengeOperateHandle = challengeManager.ShowChallengeTarget(v, showTargetPage);
				objectTranslator.Push(L, challengeOperateHandle);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<ChallengeMutexKey>(L, 2))
			{
				objectTranslator.Get(L, 2, out ChallengeMutexKey v2);
				ChallengeOperateHandle challengeOperateHandle2 = challengeManager.ShowChallengeTarget(v2);
				objectTranslator.Push(L, challengeOperateHandle2);
				return 1;
			}
			if (num == 1)
			{
				ChallengeOperateHandle challengeOperateHandle3 = challengeManager.ShowChallengeTarget();
				objectTranslator.Push(L, challengeOperateHandle3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.ChallengeManager.ShowChallengeTarget!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetOperateHandle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ChallengeManager challengeManager = (ChallengeManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ChallengeMutexKey v);
			ChallengeOperateHandle operateHandle = challengeManager.GetOperateHandle(v);
			objectTranslator.Push(L, operateHandle);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentViewData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ChallengeViewData currentViewData = ((ChallengeManager)objectTranslator.FastGetCSObj(L, 1)).GetCurrentViewData();
			objectTranslator.Push(L, currentViewData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentTimeData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ChallengeTimeViewData currentTimeData = ((ChallengeManager)objectTranslator.FastGetCSObj(L, 1)).GetCurrentTimeData();
			objectTranslator.Push(L, currentTimeData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentDungeonItems(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IReadOnlyList<ChallengeItemDungeon> currentDungeonItems = ((ChallengeManager)objectTranslator.FastGetCSObj(L, 1)).GetCurrentDungeonItems();
			objectTranslator.PushAny(L, currentDungeonItems);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckChallengeTargetUIOpened(IntPtr L)
	{
		try
		{
			bool value = ((ChallengeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CheckChallengeTargetUIOpened();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasActiveChallengeTargetContent(IntPtr L)
	{
		try
		{
			bool value = ((ChallengeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).HasActiveChallengeTargetContent();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasActiveChallengeContent(IntPtr L)
	{
		try
		{
			bool value = ((ChallengeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).HasActiveChallengeContent();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CloseChallengeTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ChallengeManager challengeManager = (ChallengeManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<ChallengeMutexKey>(L, 4))
			{
				bool immediately = LuaRef.lua_toboolean(L, 2);
				string mark = Lua.lua_tostring(L, 3);
				objectTranslator.Get(L, 4, out ChallengeMutexKey v);
				challengeManager.CloseChallengeTarget(immediately, mark, v);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				bool immediately2 = LuaRef.lua_toboolean(L, 2);
				string mark2 = Lua.lua_tostring(L, 3);
				challengeManager.CloseChallengeTarget(immediately2, mark2);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool immediately3 = LuaRef.lua_toboolean(L, 2);
				challengeManager.CloseChallengeTarget(immediately3);
				return 0;
			}
			if (num == 1)
			{
				challengeManager.CloseChallengeTarget();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.ChallengeManager.CloseChallengeTarget!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CloseEmptyTargetPage(IntPtr L)
	{
		try
		{
			((ChallengeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CloseEmptyTargetPage();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayStartAnim(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ChallengeManager challengeManager = (ChallengeManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<ChallengeConst.EChallengeStartPageType>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				objectTranslator.Get(L, 2, out ChallengeConst.EChallengeStartPageType v);
				bool isShowTopTip = LuaRef.lua_toboolean(L, 3);
				int lastTime = LuaRef.xlua_tointeger(L, 4);
				challengeManager.PlayStartAnim(v, isShowTopTip, lastTime);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<ChallengeConst.EChallengeStartPageType>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out ChallengeConst.EChallengeStartPageType v2);
				bool isShowTopTip2 = LuaRef.lua_toboolean(L, 3);
				challengeManager.PlayStartAnim(v2, isShowTopTip2);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<ChallengeConst.EChallengeStartPageType>(L, 2))
			{
				objectTranslator.Get(L, 2, out ChallengeConst.EChallengeStartPageType v3);
				challengeManager.PlayStartAnim(v3);
				return 0;
			}
			if (num == 7 && objectTranslator.Assignable<ChallengeConst.EChallengeStartPageType>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<Action>(L, 5) && (Lua.lua_isnil(L, 6) || LuaRef.lua_type(L, 6) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 7) || LuaRef.lua_type(L, 7) == LuaTypes.LUA_TSTRING))
			{
				objectTranslator.Get(L, 2, out ChallengeConst.EChallengeStartPageType v4);
				bool isShowTopTip3 = LuaRef.lua_toboolean(L, 3);
				int lastTime2 = LuaRef.xlua_tointeger(L, 4);
				Action onCountdownComplete = objectTranslator.GetDelegate<Action>(L, 5);
				string countdownAudio = Lua.lua_tostring(L, 6);
				string startAudio = Lua.lua_tostring(L, 7);
				challengeManager.PlayStartAnim(v4, isShowTopTip3, lastTime2, onCountdownComplete, countdownAudio, startAudio);
				return 0;
			}
			if (num == 6 && objectTranslator.Assignable<ChallengeConst.EChallengeStartPageType>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<Action>(L, 5) && (Lua.lua_isnil(L, 6) || LuaRef.lua_type(L, 6) == LuaTypes.LUA_TSTRING))
			{
				objectTranslator.Get(L, 2, out ChallengeConst.EChallengeStartPageType v5);
				bool isShowTopTip4 = LuaRef.lua_toboolean(L, 3);
				int lastTime3 = LuaRef.xlua_tointeger(L, 4);
				Action onCountdownComplete2 = objectTranslator.GetDelegate<Action>(L, 5);
				string countdownAudio2 = Lua.lua_tostring(L, 6);
				challengeManager.PlayStartAnim(v5, isShowTopTip4, lastTime3, onCountdownComplete2, countdownAudio2);
				return 0;
			}
			if (num == 5 && objectTranslator.Assignable<ChallengeConst.EChallengeStartPageType>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<Action>(L, 5))
			{
				objectTranslator.Get(L, 2, out ChallengeConst.EChallengeStartPageType v6);
				bool isShowTopTip5 = LuaRef.lua_toboolean(L, 3);
				int lastTime4 = LuaRef.xlua_tointeger(L, 4);
				Action onCountdownComplete3 = objectTranslator.GetDelegate<Action>(L, 5);
				challengeManager.PlayStartAnim(v6, isShowTopTip5, lastTime4, onCountdownComplete3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.ChallengeManager.PlayStartAnim!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowChallengeSettle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ChallengeManager challengeManager = (ChallengeManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<EChallengeSettleSource>(L, 3))
			{
				bool suc = LuaRef.lua_toboolean(L, 2);
				objectTranslator.Get(L, 3, out EChallengeSettleSource v);
				challengeManager.ShowChallengeSettle(suc, v);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool suc2 = LuaRef.lua_toboolean(L, 2);
				challengeManager.ShowChallengeSettle(suc2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.ChallengeManager.ShowChallengeSettle!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CloseAllPage(IntPtr L)
	{
		try
		{
			ChallengeManager challengeManager = (ChallengeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool immediately = LuaRef.lua_toboolean(L, 2);
				challengeManager.CloseAllPage(immediately);
				return 0;
			}
			if (num == 1)
			{
				challengeManager.CloseAllPage();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.ChallengeManager.CloseAllPage!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CloseStartPage(IntPtr L)
	{
		try
		{
			ChallengeManager challengeManager = (ChallengeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool immediately = LuaRef.lua_toboolean(L, 2);
				challengeManager.CloseStartPage(immediately);
				return 0;
			}
			if (num == 1)
			{
				challengeManager.CloseStartPage();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.ChallengeManager.CloseStartPage!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ShowResetKeyP(IntPtr L)
	{
		try
		{
			ChallengeManager challengeManager = (ChallengeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, challengeManager.ShowResetKeyP);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_RepeatGuideId(IntPtr L)
	{
		try
		{
			ChallengeManager challengeManager = (ChallengeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, challengeManager.RepeatGuideId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
