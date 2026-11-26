using System;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIMainCityGuidePointWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(MainCityGuidePoint);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 3, 0, 0);
		Utils.RegisterFunc(L, -3, "Init", _m_Init);
		Utils.RegisterFunc(L, -3, "InitCanvas", _m_InitCanvas);
		Utils.RegisterFunc(L, -3, "RefreshTargetPos", _m_RefreshTargetPos);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 2, 2);
		Utils.RegisterFunc(L, -2, "ratioWidth", _g_get_ratioWidth);
		Utils.RegisterFunc(L, -2, "ratioHeight", _g_get_ratioHeight);
		Utils.RegisterFunc(L, -1, "ratioWidth", _s_set_ratioWidth);
		Utils.RegisterFunc(L, -1, "ratioHeight", _s_set_ratioHeight);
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
				MainCityGuidePoint o = new MainCityGuidePoint();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.MainCityGuidePoint constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Init(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MainCityGuidePoint mainCityGuidePoint = (MainCityGuidePoint)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			switch (num)
			{
			case 1:
				mainCityGuidePoint.Init();
				return 0;
			case 4:
				if (objectTranslator.Assignable<RectTransform>(L, 2) && objectTranslator.Assignable<EntityHandle>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
				{
					RectTransform trans = (RectTransform)objectTranslator.GetObject(L, 2, typeof(RectTransform));
					EntityHandle handle = (EntityHandle)objectTranslator.GetObject(L, 3, typeof(EntityHandle));
					bool isAutoUpdate = LuaRef.lua_toboolean(L, 4);
					mainCityGuidePoint.Init(trans, handle, isAutoUpdate);
					return 0;
				}
				break;
			}
			if (num == 3 && objectTranslator.Assignable<RectTransform>(L, 2) && objectTranslator.Assignable<EntityHandle>(L, 3))
			{
				RectTransform trans2 = (RectTransform)objectTranslator.GetObject(L, 2, typeof(RectTransform));
				EntityHandle handle2 = (EntityHandle)objectTranslator.GetObject(L, 3, typeof(EntityHandle));
				mainCityGuidePoint.Init(trans2, handle2);
				return 0;
			}
			if (num == 4 && objectTranslator.Assignable<RectTransform>(L, 2) && objectTranslator.Assignable<EntityTipConst.EntityTipData>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				RectTransform trans3 = (RectTransform)objectTranslator.GetObject(L, 2, typeof(RectTransform));
				objectTranslator.Get(L, 3, out EntityTipConst.EntityTipData v);
				bool isAutoUpdate2 = LuaRef.lua_toboolean(L, 4);
				mainCityGuidePoint.Init(trans3, v, isAutoUpdate2);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<RectTransform>(L, 2) && objectTranslator.Assignable<EntityTipConst.EntityTipData>(L, 3))
			{
				RectTransform trans4 = (RectTransform)objectTranslator.GetObject(L, 2, typeof(RectTransform));
				objectTranslator.Get(L, 3, out EntityTipConst.EntityTipData v2);
				mainCityGuidePoint.Init(trans4, v2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.MainCityGuidePoint.Init!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitCanvas(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MainCityGuidePoint mainCityGuidePoint = (MainCityGuidePoint)objectTranslator.FastGetCSObj(L, 1);
			Canvas canvas = (Canvas)objectTranslator.GetObject(L, 2, typeof(Canvas));
			mainCityGuidePoint.InitCanvas(canvas);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshTargetPos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MainCityGuidePoint mainCityGuidePoint = (MainCityGuidePoint)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 7 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<RectTransform>(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 7))
			{
				float x = (float)LuaRef.lua_tonumber(L, 2);
				float y = (float)LuaRef.lua_tonumber(L, 3);
				float z = (float)LuaRef.lua_tonumber(L, 4);
				RectTransform canvasTrans = (RectTransform)objectTranslator.GetObject(L, 5, typeof(RectTransform));
				float minDistance = (float)LuaRef.lua_tonumber(L, 6);
				float deltaHeight = (float)LuaRef.lua_tonumber(L, 7);
				bool value = mainCityGuidePoint.RefreshTargetPos(x, y, z, canvasTrans, minDistance, deltaHeight);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 6 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<RectTransform>(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6))
			{
				float x2 = (float)LuaRef.lua_tonumber(L, 2);
				float y2 = (float)LuaRef.lua_tonumber(L, 3);
				float z2 = (float)LuaRef.lua_tonumber(L, 4);
				RectTransform canvasTrans2 = (RectTransform)objectTranslator.GetObject(L, 5, typeof(RectTransform));
				float minDistance2 = (float)LuaRef.lua_tonumber(L, 6);
				bool value2 = mainCityGuidePoint.RefreshTargetPos(x2, y2, z2, canvasTrans2, minDistance2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<EntityTipConst.EntityTipData>(L, 2) && objectTranslator.Assignable<RectTransform>(L, 3))
			{
				objectTranslator.Get(L, 2, out EntityTipConst.EntityTipData v);
				RectTransform canvasTrans3 = (RectTransform)objectTranslator.GetObject(L, 3, typeof(RectTransform));
				mainCityGuidePoint.RefreshTargetPos(v, canvasTrans3);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<EntityHandle>(L, 2) && objectTranslator.Assignable<RectTransform>(L, 3))
			{
				EntityHandle handle = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				RectTransform canvasTrans4 = (RectTransform)objectTranslator.GetObject(L, 3, typeof(RectTransform));
				mainCityGuidePoint.RefreshTargetPos(handle, canvasTrans4);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.MainCityGuidePoint.RefreshTargetPos!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ratioWidth(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, MainCityGuidePoint.ratioWidth);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ratioHeight(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, MainCityGuidePoint.ratioHeight);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_ratioWidth(IntPtr L)
	{
		try
		{
			MainCityGuidePoint.ratioWidth = (float)LuaRef.lua_tonumber(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_ratioHeight(IntPtr L)
	{
		try
		{
			MainCityGuidePoint.ratioHeight = (float)LuaRef.lua_tonumber(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
