using System;
using DG.Tweening;
using Lens.Gameplay.UI;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUILCustomTweenWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LCustomTween);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 7, 0, 0);
		Utils.RegisterFunc(L, -3, "DoKill_NoGCAlloc", _m_DoKill_NoGCAlloc);
		Utils.RegisterFunc(L, -3, "DOLocalMoveX_NoGCAlloc", _m_DOLocalMoveX_NoGCAlloc);
		Utils.RegisterFunc(L, -3, "DOLocalMoveY_NoGCAlloc", _m_DOLocalMoveY_NoGCAlloc);
		Utils.RegisterFunc(L, -3, "DOLocalMoveZ_NoGCAlloc", _m_DOLocalMoveZ_NoGCAlloc);
		Utils.RegisterFunc(L, -3, "DOLocalMove_NoGCAlloc", _m_DOLocalMove_NoGCAlloc);
		Utils.RegisterFunc(L, -3, "DOScale_NoGCAlloc", _m_DOScale_NoGCAlloc);
		Utils.RegisterFunc(L, -3, "DOFade_NoGCAlloc", _m_DOFade_NoGCAlloc);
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
				LCustomTween o = new LCustomTween();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.LCustomTween constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DoKill_NoGCAlloc(IntPtr L)
	{
		try
		{
			((LCustomTween)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DoKill_NoGCAlloc();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DOLocalMoveX_NoGCAlloc(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LCustomTween lCustomTween = (LCustomTween)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Action>(L, 4) && objectTranslator.Assignable<Ease>(L, 5))
			{
				float endValue = (float)LuaRef.lua_tonumber(L, 2);
				float duration = (float)LuaRef.lua_tonumber(L, 3);
				Action finishAction = objectTranslator.GetDelegate<Action>(L, 4);
				objectTranslator.Get(L, 5, out Ease val);
				lCustomTween.DOLocalMoveX_NoGCAlloc(endValue, duration, finishAction, val);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Action>(L, 4))
			{
				float endValue2 = (float)LuaRef.lua_tonumber(L, 2);
				float duration2 = (float)LuaRef.lua_tonumber(L, 3);
				Action finishAction2 = objectTranslator.GetDelegate<Action>(L, 4);
				lCustomTween.DOLocalMoveX_NoGCAlloc(endValue2, duration2, finishAction2);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				float endValue3 = (float)LuaRef.lua_tonumber(L, 2);
				float duration3 = (float)LuaRef.lua_tonumber(L, 3);
				lCustomTween.DOLocalMoveX_NoGCAlloc(endValue3, duration3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.LCustomTween.DOLocalMoveX_NoGCAlloc!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DOLocalMoveY_NoGCAlloc(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LCustomTween lCustomTween = (LCustomTween)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Action>(L, 4) && objectTranslator.Assignable<Ease>(L, 5))
			{
				float endValue = (float)LuaRef.lua_tonumber(L, 2);
				float duration = (float)LuaRef.lua_tonumber(L, 3);
				Action finishAction = objectTranslator.GetDelegate<Action>(L, 4);
				objectTranslator.Get(L, 5, out Ease val);
				lCustomTween.DOLocalMoveY_NoGCAlloc(endValue, duration, finishAction, val);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Action>(L, 4))
			{
				float endValue2 = (float)LuaRef.lua_tonumber(L, 2);
				float duration2 = (float)LuaRef.lua_tonumber(L, 3);
				Action finishAction2 = objectTranslator.GetDelegate<Action>(L, 4);
				lCustomTween.DOLocalMoveY_NoGCAlloc(endValue2, duration2, finishAction2);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				float endValue3 = (float)LuaRef.lua_tonumber(L, 2);
				float duration3 = (float)LuaRef.lua_tonumber(L, 3);
				lCustomTween.DOLocalMoveY_NoGCAlloc(endValue3, duration3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.LCustomTween.DOLocalMoveY_NoGCAlloc!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DOLocalMoveZ_NoGCAlloc(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LCustomTween lCustomTween = (LCustomTween)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Action>(L, 4) && objectTranslator.Assignable<Ease>(L, 5))
			{
				float endValue = (float)LuaRef.lua_tonumber(L, 2);
				float duration = (float)LuaRef.lua_tonumber(L, 3);
				Action finishAction = objectTranslator.GetDelegate<Action>(L, 4);
				objectTranslator.Get(L, 5, out Ease val);
				lCustomTween.DOLocalMoveZ_NoGCAlloc(endValue, duration, finishAction, val);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Action>(L, 4))
			{
				float endValue2 = (float)LuaRef.lua_tonumber(L, 2);
				float duration2 = (float)LuaRef.lua_tonumber(L, 3);
				Action finishAction2 = objectTranslator.GetDelegate<Action>(L, 4);
				lCustomTween.DOLocalMoveZ_NoGCAlloc(endValue2, duration2, finishAction2);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				float endValue3 = (float)LuaRef.lua_tonumber(L, 2);
				float duration3 = (float)LuaRef.lua_tonumber(L, 3);
				lCustomTween.DOLocalMoveZ_NoGCAlloc(endValue3, duration3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.LCustomTween.DOLocalMoveZ_NoGCAlloc!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DOLocalMove_NoGCAlloc(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LCustomTween lCustomTween = (LCustomTween)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Action>(L, 4) && objectTranslator.Assignable<Ease>(L, 5))
			{
				objectTranslator.Get(L, 2, out Vector3 val);
				float duration = (float)LuaRef.lua_tonumber(L, 3);
				Action finishAction = objectTranslator.GetDelegate<Action>(L, 4);
				objectTranslator.Get(L, 5, out Ease val2);
				lCustomTween.DOLocalMove_NoGCAlloc(val, duration, finishAction, val2);
				return 0;
			}
			if (num == 4 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Action>(L, 4))
			{
				objectTranslator.Get(L, 2, out Vector3 val3);
				float duration2 = (float)LuaRef.lua_tonumber(L, 3);
				Action finishAction2 = objectTranslator.GetDelegate<Action>(L, 4);
				lCustomTween.DOLocalMove_NoGCAlloc(val3, duration2, finishAction2);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out Vector3 val4);
				float duration3 = (float)LuaRef.lua_tonumber(L, 3);
				lCustomTween.DOLocalMove_NoGCAlloc(val4, duration3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.LCustomTween.DOLocalMove_NoGCAlloc!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DOScale_NoGCAlloc(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LCustomTween lCustomTween = (LCustomTween)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Action>(L, 4) && objectTranslator.Assignable<Ease>(L, 5))
			{
				float endValue = (float)LuaRef.lua_tonumber(L, 2);
				float duration = (float)LuaRef.lua_tonumber(L, 3);
				Action finishAction = objectTranslator.GetDelegate<Action>(L, 4);
				objectTranslator.Get(L, 5, out Ease val);
				lCustomTween.DOScale_NoGCAlloc(endValue, duration, finishAction, val);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Action>(L, 4))
			{
				float endValue2 = (float)LuaRef.lua_tonumber(L, 2);
				float duration2 = (float)LuaRef.lua_tonumber(L, 3);
				Action finishAction2 = objectTranslator.GetDelegate<Action>(L, 4);
				lCustomTween.DOScale_NoGCAlloc(endValue2, duration2, finishAction2);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				float endValue3 = (float)LuaRef.lua_tonumber(L, 2);
				float duration3 = (float)LuaRef.lua_tonumber(L, 3);
				lCustomTween.DOScale_NoGCAlloc(endValue3, duration3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.LCustomTween.DOScale_NoGCAlloc!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DOFade_NoGCAlloc(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LCustomTween lCustomTween = (LCustomTween)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && objectTranslator.Assignable<CanvasGroup>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<Action>(L, 5) && objectTranslator.Assignable<Ease>(L, 6))
			{
				CanvasGroup canvasGroup = (CanvasGroup)objectTranslator.GetObject(L, 2, typeof(CanvasGroup));
				float endValue = (float)LuaRef.lua_tonumber(L, 3);
				float duration = (float)LuaRef.lua_tonumber(L, 4);
				Action finishAction = objectTranslator.GetDelegate<Action>(L, 5);
				objectTranslator.Get(L, 6, out Ease val);
				lCustomTween.DOFade_NoGCAlloc(canvasGroup, endValue, duration, finishAction, val);
				return 0;
			}
			if (num == 5 && objectTranslator.Assignable<CanvasGroup>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<Action>(L, 5))
			{
				CanvasGroup canvasGroup2 = (CanvasGroup)objectTranslator.GetObject(L, 2, typeof(CanvasGroup));
				float endValue2 = (float)LuaRef.lua_tonumber(L, 3);
				float duration2 = (float)LuaRef.lua_tonumber(L, 4);
				Action finishAction2 = objectTranslator.GetDelegate<Action>(L, 5);
				lCustomTween.DOFade_NoGCAlloc(canvasGroup2, endValue2, duration2, finishAction2);
				return 0;
			}
			if (num == 4 && objectTranslator.Assignable<CanvasGroup>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				CanvasGroup canvasGroup3 = (CanvasGroup)objectTranslator.GetObject(L, 2, typeof(CanvasGroup));
				float endValue3 = (float)LuaRef.lua_tonumber(L, 3);
				float duration3 = (float)LuaRef.lua_tonumber(L, 4);
				lCustomTween.DOFade_NoGCAlloc(canvasGroup3, endValue3, duration3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.LCustomTween.DOFade_NoGCAlloc!");
	}
}
