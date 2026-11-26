using System;
using Lens.Gameplay.UI;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUICharacterAnchorFitWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(CharacterAnchorFit);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 3, 17, 17);
		Utils.RegisterFunc(L, -3, "SetModelHeight", _m_SetModelHeight);
		Utils.RegisterFunc(L, -3, "SetBindObject", _m_SetBindObject);
		Utils.RegisterFunc(L, -3, "SetCharacterBounds", _m_SetCharacterBounds);
		Utils.RegisterFunc(L, -2, "xFitType", _g_get_xFitType);
		Utils.RegisterFunc(L, -2, "yFitType", _g_get_yFitType);
		Utils.RegisterFunc(L, -2, "deltaX", _g_get_deltaX);
		Utils.RegisterFunc(L, -2, "deltaXPercent", _g_get_deltaXPercent);
		Utils.RegisterFunc(L, -2, "deltaY", _g_get_deltaY);
		Utils.RegisterFunc(L, -2, "deltaYPercent", _g_get_deltaYPercent);
		Utils.RegisterFunc(L, -2, "deltaZ", _g_get_deltaZ);
		Utils.RegisterFunc(L, -2, "followTrans", _g_get_followTrans);
		Utils.RegisterFunc(L, -2, "fillFollowTrans", _g_get_fillFollowTrans);
		Utils.RegisterFunc(L, -2, "followPivotType", _g_get_followPivotType);
		Utils.RegisterFunc(L, -2, "deltaFollowX", _g_get_deltaFollowX);
		Utils.RegisterFunc(L, -2, "deltaFollowXPercent", _g_get_deltaFollowXPercent);
		Utils.RegisterFunc(L, -2, "deltaFollowY", _g_get_deltaFollowY);
		Utils.RegisterFunc(L, -2, "deltaFollowYPercent", _g_get_deltaFollowYPercent);
		Utils.RegisterFunc(L, -2, "isAdjustUpdate", _g_get_isAdjustUpdate);
		Utils.RegisterFunc(L, -2, "fixedTop", _g_get_fixedTop);
		Utils.RegisterFunc(L, -2, "_modelHeight", _g_get__modelHeight);
		Utils.RegisterFunc(L, -1, "xFitType", _s_set_xFitType);
		Utils.RegisterFunc(L, -1, "yFitType", _s_set_yFitType);
		Utils.RegisterFunc(L, -1, "deltaX", _s_set_deltaX);
		Utils.RegisterFunc(L, -1, "deltaXPercent", _s_set_deltaXPercent);
		Utils.RegisterFunc(L, -1, "deltaY", _s_set_deltaY);
		Utils.RegisterFunc(L, -1, "deltaYPercent", _s_set_deltaYPercent);
		Utils.RegisterFunc(L, -1, "deltaZ", _s_set_deltaZ);
		Utils.RegisterFunc(L, -1, "followTrans", _s_set_followTrans);
		Utils.RegisterFunc(L, -1, "fillFollowTrans", _s_set_fillFollowTrans);
		Utils.RegisterFunc(L, -1, "followPivotType", _s_set_followPivotType);
		Utils.RegisterFunc(L, -1, "deltaFollowX", _s_set_deltaFollowX);
		Utils.RegisterFunc(L, -1, "deltaFollowXPercent", _s_set_deltaFollowXPercent);
		Utils.RegisterFunc(L, -1, "deltaFollowY", _s_set_deltaFollowY);
		Utils.RegisterFunc(L, -1, "deltaFollowYPercent", _s_set_deltaFollowYPercent);
		Utils.RegisterFunc(L, -1, "isAdjustUpdate", _s_set_isAdjustUpdate);
		Utils.RegisterFunc(L, -1, "fixedTop", _s_set_fixedTop);
		Utils.RegisterFunc(L, -1, "_modelHeight", _s_set__modelHeight);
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
				CharacterAnchorFit o = new CharacterAnchorFit();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.CharacterAnchorFit constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetModelHeight(IntPtr L)
	{
		try
		{
			CharacterAnchorFit characterAnchorFit = (CharacterAnchorFit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float modelHeight = (float)LuaRef.lua_tonumber(L, 2);
			characterAnchorFit.SetModelHeight(modelHeight);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetBindObject(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterAnchorFit characterAnchorFit = (CharacterAnchorFit)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && objectTranslator.Assignable<RectTransform>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6))
			{
				RectTransform obj = (RectTransform)objectTranslator.GetObject(L, 2, typeof(RectTransform));
				float height = (float)LuaRef.lua_tonumber(L, 3);
				float anchorToBody = (float)LuaRef.lua_tonumber(L, 4);
				float deltaZ = (float)LuaRef.lua_tonumber(L, 5);
				float deltaX = (float)LuaRef.lua_tonumber(L, 6);
				characterAnchorFit.SetBindObject(obj, height, anchorToBody, deltaZ, deltaX);
				return 0;
			}
			if (num == 5 && objectTranslator.Assignable<RectTransform>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				RectTransform obj2 = (RectTransform)objectTranslator.GetObject(L, 2, typeof(RectTransform));
				float height2 = (float)LuaRef.lua_tonumber(L, 3);
				float anchorToBody2 = (float)LuaRef.lua_tonumber(L, 4);
				float deltaZ2 = (float)LuaRef.lua_tonumber(L, 5);
				characterAnchorFit.SetBindObject(obj2, height2, anchorToBody2, deltaZ2);
				return 0;
			}
			if (num == 4 && objectTranslator.Assignable<RectTransform>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				RectTransform obj3 = (RectTransform)objectTranslator.GetObject(L, 2, typeof(RectTransform));
				float height3 = (float)LuaRef.lua_tonumber(L, 3);
				float anchorToBody3 = (float)LuaRef.lua_tonumber(L, 4);
				characterAnchorFit.SetBindObject(obj3, height3, anchorToBody3);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<RectTransform>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				RectTransform obj4 = (RectTransform)objectTranslator.GetObject(L, 2, typeof(RectTransform));
				float height4 = (float)LuaRef.lua_tonumber(L, 3);
				characterAnchorFit.SetBindObject(obj4, height4);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<RectTransform>(L, 2))
			{
				RectTransform obj5 = (RectTransform)objectTranslator.GetObject(L, 2, typeof(RectTransform));
				characterAnchorFit.SetBindObject(obj5);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.CharacterAnchorFit.SetBindObject!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCharacterBounds(IntPtr L)
	{
		try
		{
			((CharacterAnchorFit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetCharacterBounds();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_xFitType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterAnchorFit characterAnchorFit = (CharacterAnchorFit)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, characterAnchorFit.xFitType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_yFitType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterAnchorFit characterAnchorFit = (CharacterAnchorFit)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, characterAnchorFit.yFitType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_deltaX(IntPtr L)
	{
		try
		{
			CharacterAnchorFit characterAnchorFit = (CharacterAnchorFit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterAnchorFit.deltaX);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_deltaXPercent(IntPtr L)
	{
		try
		{
			CharacterAnchorFit characterAnchorFit = (CharacterAnchorFit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterAnchorFit.deltaXPercent);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_deltaY(IntPtr L)
	{
		try
		{
			CharacterAnchorFit characterAnchorFit = (CharacterAnchorFit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterAnchorFit.deltaY);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_deltaYPercent(IntPtr L)
	{
		try
		{
			CharacterAnchorFit characterAnchorFit = (CharacterAnchorFit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterAnchorFit.deltaYPercent);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_deltaZ(IntPtr L)
	{
		try
		{
			CharacterAnchorFit characterAnchorFit = (CharacterAnchorFit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterAnchorFit.deltaZ);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_followTrans(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterAnchorFit characterAnchorFit = (CharacterAnchorFit)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, characterAnchorFit.followTrans);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fillFollowTrans(IntPtr L)
	{
		try
		{
			CharacterAnchorFit characterAnchorFit = (CharacterAnchorFit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, characterAnchorFit.fillFollowTrans);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_followPivotType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterAnchorFit characterAnchorFit = (CharacterAnchorFit)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, characterAnchorFit.followPivotType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_deltaFollowX(IntPtr L)
	{
		try
		{
			CharacterAnchorFit characterAnchorFit = (CharacterAnchorFit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterAnchorFit.deltaFollowX);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_deltaFollowXPercent(IntPtr L)
	{
		try
		{
			CharacterAnchorFit characterAnchorFit = (CharacterAnchorFit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterAnchorFit.deltaFollowXPercent);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_deltaFollowY(IntPtr L)
	{
		try
		{
			CharacterAnchorFit characterAnchorFit = (CharacterAnchorFit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterAnchorFit.deltaFollowY);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_deltaFollowYPercent(IntPtr L)
	{
		try
		{
			CharacterAnchorFit characterAnchorFit = (CharacterAnchorFit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterAnchorFit.deltaFollowYPercent);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isAdjustUpdate(IntPtr L)
	{
		try
		{
			CharacterAnchorFit characterAnchorFit = (CharacterAnchorFit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, characterAnchorFit.isAdjustUpdate);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fixedTop(IntPtr L)
	{
		try
		{
			CharacterAnchorFit characterAnchorFit = (CharacterAnchorFit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, characterAnchorFit.fixedTop);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get__modelHeight(IntPtr L)
	{
		try
		{
			CharacterAnchorFit characterAnchorFit = (CharacterAnchorFit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterAnchorFit._modelHeight);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_xFitType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterAnchorFit characterAnchorFit = (CharacterAnchorFit)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out CharacterAnchorFit.AxisXFitType v);
			characterAnchorFit.xFitType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_yFitType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterAnchorFit characterAnchorFit = (CharacterAnchorFit)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out CharacterAnchorFit.AxisYFitType v);
			characterAnchorFit.yFitType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_deltaX(IntPtr L)
	{
		try
		{
			((CharacterAnchorFit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).deltaX = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_deltaXPercent(IntPtr L)
	{
		try
		{
			((CharacterAnchorFit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).deltaXPercent = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_deltaY(IntPtr L)
	{
		try
		{
			((CharacterAnchorFit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).deltaY = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_deltaYPercent(IntPtr L)
	{
		try
		{
			((CharacterAnchorFit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).deltaYPercent = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_deltaZ(IntPtr L)
	{
		try
		{
			((CharacterAnchorFit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).deltaZ = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_followTrans(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((CharacterAnchorFit)objectTranslator.FastGetCSObj(L, 1)).followTrans = (RectTransform)objectTranslator.GetObject(L, 2, typeof(RectTransform));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_fillFollowTrans(IntPtr L)
	{
		try
		{
			((CharacterAnchorFit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).fillFollowTrans = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_followPivotType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterAnchorFit characterAnchorFit = (CharacterAnchorFit)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out CharacterAnchorFit.FollowPivotType v);
			characterAnchorFit.followPivotType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_deltaFollowX(IntPtr L)
	{
		try
		{
			((CharacterAnchorFit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).deltaFollowX = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_deltaFollowXPercent(IntPtr L)
	{
		try
		{
			((CharacterAnchorFit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).deltaFollowXPercent = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_deltaFollowY(IntPtr L)
	{
		try
		{
			((CharacterAnchorFit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).deltaFollowY = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_deltaFollowYPercent(IntPtr L)
	{
		try
		{
			((CharacterAnchorFit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).deltaFollowYPercent = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isAdjustUpdate(IntPtr L)
	{
		try
		{
			((CharacterAnchorFit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isAdjustUpdate = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_fixedTop(IntPtr L)
	{
		try
		{
			((CharacterAnchorFit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).fixedTop = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set__modelHeight(IntPtr L)
	{
		try
		{
			((CharacterAnchorFit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1))._modelHeight = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
