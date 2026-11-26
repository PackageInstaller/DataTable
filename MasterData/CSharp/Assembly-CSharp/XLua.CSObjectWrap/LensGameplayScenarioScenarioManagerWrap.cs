using System;
using Lens.Framework.UI;
using Lens.Gameplay.Scenario;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayScenarioScenarioManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(ScenarioManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 9, 11, 1);
		Utils.RegisterFunc(L, -3, "NewScenario", _m_NewScenario);
		Utils.RegisterFunc(L, -3, "ContinueScenario", _m_ContinueScenario);
		Utils.RegisterFunc(L, -3, "LeaveScenario", _m_LeaveScenario);
		Utils.RegisterFunc(L, -3, "SettlementScenario", _m_SettlementScenario);
		Utils.RegisterFunc(L, -3, "OnEscExitCulTrial", _m_OnEscExitCulTrial);
		Utils.RegisterFunc(L, -3, "OnCompleteLoading", _m_OnCompleteLoading);
		Utils.RegisterFunc(L, -3, "ResetGameplay", _m_ResetGameplay);
		Utils.RegisterFunc(L, -3, "SetHeroIcon", _m_SetHeroIcon);
		Utils.RegisterFunc(L, -3, "SetAssistIcon", _m_SetAssistIcon);
		Utils.RegisterFunc(L, -2, "StateMachine", _g_get_StateMachine);
		Utils.RegisterFunc(L, -2, "Requester", _g_get_Requester);
		Utils.RegisterFunc(L, -2, "Responser", _g_get_Responser);
		Utils.RegisterFunc(L, -2, "GlobalData", _g_get_GlobalData);
		Utils.RegisterFunc(L, -2, "RuntimeData", _g_get_RuntimeData);
		Utils.RegisterFunc(L, -2, "EffectExcuter", _g_get_EffectExcuter);
		Utils.RegisterFunc(L, -2, "ConditionChecker", _g_get_ConditionChecker);
		Utils.RegisterFunc(L, -2, "ScenarioStage", _g_get_ScenarioStage);
		Utils.RegisterFunc(L, -2, "ScenarioStory", _g_get_ScenarioStory);
		Utils.RegisterFunc(L, -2, "DataHelper", _g_get_DataHelper);
		Utils.RegisterFunc(L, -2, "EndlessSaveId", _g_get_EndlessSaveId);
		Utils.RegisterFunc(L, -1, "EndlessSaveId", _s_set_EndlessSaveId);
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
				ScenarioManager o = new ScenarioManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Scenario.ScenarioManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_NewScenario(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ScenarioManager scenarioManager = (ScenarioManager)objectTranslator.FastGetCSObj(L, 1);
			uint startID = LuaRef.xlua_touint(L, 2);
			uint[] assists = (uint[])objectTranslator.GetObject(L, 3, typeof(uint[]));
			scenarioManager.NewScenario(startID, assists);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ContinueScenario(IntPtr L)
	{
		try
		{
			((ScenarioManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ContinueScenario();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LeaveScenario(IntPtr L)
	{
		try
		{
			((ScenarioManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LeaveScenario();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SettlementScenario(IntPtr L)
	{
		try
		{
			((ScenarioManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SettlementScenario();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnEscExitCulTrial(IntPtr L)
	{
		try
		{
			((ScenarioManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnEscExitCulTrial();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnCompleteLoading(IntPtr L)
	{
		try
		{
			((ScenarioManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnCompleteLoading();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetGameplay(IntPtr L)
	{
		try
		{
			((ScenarioManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetGameplay();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetHeroIcon(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ScenarioManager scenarioManager = (ScenarioManager)objectTranslator.FastGetCSObj(L, 1);
			LPhotoImage photoImage = (LPhotoImage)objectTranslator.GetObject(L, 2, typeof(LPhotoImage));
			int heroID = LuaRef.xlua_tointeger(L, 3);
			scenarioManager.SetHeroIcon(photoImage, heroID);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAssistIcon(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ScenarioManager scenarioManager = (ScenarioManager)objectTranslator.FastGetCSObj(L, 1);
			LImage image = (LImage)objectTranslator.GetObject(L, 2, typeof(LImage));
			objectTranslator.Get(L, 3, out CulAssistCharData v);
			scenarioManager.SetAssistIcon(image, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_StateMachine(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ScenarioManager scenarioManager = (ScenarioManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, scenarioManager.StateMachine);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Requester(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ScenarioManager scenarioManager = (ScenarioManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, scenarioManager.Requester);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Responser(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ScenarioManager scenarioManager = (ScenarioManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, scenarioManager.Responser);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_GlobalData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ScenarioManager scenarioManager = (ScenarioManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, scenarioManager.GlobalData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_RuntimeData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ScenarioManager scenarioManager = (ScenarioManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, scenarioManager.RuntimeData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EffectExcuter(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ScenarioManager scenarioManager = (ScenarioManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, scenarioManager.EffectExcuter);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ConditionChecker(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ScenarioManager scenarioManager = (ScenarioManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, scenarioManager.ConditionChecker);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ScenarioStage(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ScenarioManager scenarioManager = (ScenarioManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, scenarioManager.ScenarioStage);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ScenarioStory(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ScenarioManager scenarioManager = (ScenarioManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, scenarioManager.ScenarioStory);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DataHelper(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ScenarioManager scenarioManager = (ScenarioManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, scenarioManager.DataHelper);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EndlessSaveId(IntPtr L)
	{
		try
		{
			ScenarioManager scenarioManager = (ScenarioManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, scenarioManager.EndlessSaveId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_EndlessSaveId(IntPtr L)
	{
		try
		{
			((ScenarioManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EndlessSaveId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
