using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUILScrollRectWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LScrollRect);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 41, 46, 39);
		Utils.RegisterFunc(L, -3, "CheckLayout", _m_CheckLayout);
		Utils.RegisterFunc(L, -3, "ClearCells", _m_ClearCells);
		Utils.RegisterFunc(L, -3, "SnapToLeft", _m_SnapToLeft);
		Utils.RegisterFunc(L, -3, "SnapToRight", _m_SnapToRight);
		Utils.RegisterFunc(L, -3, "ScrollToCell", _m_ScrollToCell);
		Utils.RegisterFunc(L, -3, "ScrollToShowCell", _m_ScrollToShowCell);
		Utils.RegisterFunc(L, -3, "ScrollToCellImmediate", _m_ScrollToCellImmediate);
		Utils.RegisterFunc(L, -3, "ScrollByDistance", _m_ScrollByDistance);
		Utils.RegisterFunc(L, -3, "RefreshCells", _m_RefreshCells);
		Utils.RegisterFunc(L, -3, "RecalculateFilledSize", _m_RecalculateFilledSize);
		Utils.RegisterFunc(L, -3, "FocusItemIndex", _m_FocusItemIndex);
		Utils.RegisterFunc(L, -3, "FocusItemIndexLast", _m_FocusItemIndexLast);
		Utils.RegisterFunc(L, -3, "ReloadData", _m_ReloadData);
		Utils.RegisterFunc(L, -3, "RefreshItemByIndex", _m_RefreshItemByIndex);
		Utils.RegisterFunc(L, -3, "GetItemByIndex", _m_GetItemByIndex);
		Utils.RegisterFunc(L, -3, "AddItemByIndex", _m_AddItemByIndex);
		Utils.RegisterFunc(L, -3, "RemoveItemByIndex", _m_RemoveItemByIndex);
		Utils.RegisterFunc(L, -3, "GetReusableCell", _m_GetReusableCell);
		Utils.RegisterFunc(L, -3, "Rebuild", _m_Rebuild);
		Utils.RegisterFunc(L, -3, "LayoutComplete", _m_LayoutComplete);
		Utils.RegisterFunc(L, -3, "GraphicUpdateComplete", _m_GraphicUpdateComplete);
		Utils.RegisterFunc(L, -3, "IsActive", _m_IsActive);
		Utils.RegisterFunc(L, -3, "StopMovement", _m_StopMovement);
		Utils.RegisterFunc(L, -3, "OnScroll", _m_OnScroll);
		Utils.RegisterFunc(L, -3, "OnInitializePotentialDrag", _m_OnInitializePotentialDrag);
		Utils.RegisterFunc(L, -3, "OnBeginDrag", _m_OnBeginDrag);
		Utils.RegisterFunc(L, -3, "OnEndDrag", _m_OnEndDrag);
		Utils.RegisterFunc(L, -3, "OnDrag", _m_OnDrag);
		Utils.RegisterFunc(L, -3, "EditorUpdate", _m_EditorUpdate);
		Utils.RegisterFunc(L, -3, "GetSnapIndex", _m_GetSnapIndex);
		Utils.RegisterFunc(L, -3, "SetLayoutHorizontal", _m_SetLayoutHorizontal);
		Utils.RegisterFunc(L, -3, "SetLayoutVertical", _m_SetLayoutVertical);
		Utils.RegisterFunc(L, -3, "OnPointerClick", _m_OnPointerClick);
		Utils.RegisterFunc(L, -3, "OnPointerDown", _m_OnPointerDown);
		Utils.RegisterFunc(L, -3, "OnPointerUp", _m_OnPointerUp);
		Utils.RegisterFunc(L, -3, "SetTableComponent", _m_SetTableComponent);
		Utils.RegisterFunc(L, -3, "CheckIsLuaTable", _m_CheckIsLuaTable);
		Utils.RegisterFunc(L, -3, "GetCSharpItemById", _m_GetCSharpItemById);
		Utils.RegisterFunc(L, -3, "GetItemById", _m_GetItemById);
		Utils.RegisterFunc(L, -3, "IsReloadingOrRefreshing", _m_IsReloadingOrRefreshing);
		Utils.RegisterFunc(L, -3, "SetDisplay", _m_SetDisplay);
		Utils.RegisterFunc(L, -2, "needReload", _g_get_needReload);
		Utils.RegisterFunc(L, -2, "IsRefreshType", _g_get_IsRefreshType);
		Utils.RegisterFunc(L, -2, "FirstFrameLoader", _g_get_FirstFrameLoader);
		Utils.RegisterFunc(L, -2, "RefreshFrameLoader", _g_get_RefreshFrameLoader);
		Utils.RegisterFunc(L, -2, "LoadCellInBatches", _g_get_LoadCellInBatches);
		Utils.RegisterFunc(L, -2, "IsDuringRefreshing", _g_get_IsDuringRefreshing);
		Utils.RegisterFunc(L, -2, "contentConstraintCount", _g_get_contentConstraintCount);
		Utils.RegisterFunc(L, -2, "content", _g_get_content);
		Utils.RegisterFunc(L, -2, "contentPivot", _g_get_contentPivot);
		Utils.RegisterFunc(L, -2, "movementType", _g_get_movementType);
		Utils.RegisterFunc(L, -2, "elasticity", _g_get_elasticity);
		Utils.RegisterFunc(L, -2, "inertia", _g_get_inertia);
		Utils.RegisterFunc(L, -2, "snap", _g_get_snap);
		Utils.RegisterFunc(L, -2, "snapLerp", _g_get_snapLerp);
		Utils.RegisterFunc(L, -2, "snapToCenter", _g_get_snapToCenter);
		Utils.RegisterFunc(L, -2, "snapAction", _g_get_snapAction);
		Utils.RegisterFunc(L, -2, "decelerationRate", _g_get_decelerationRate);
		Utils.RegisterFunc(L, -2, "scrollSensitivity", _g_get_scrollSensitivity);
		Utils.RegisterFunc(L, -2, "viewport", _g_get_viewport);
		Utils.RegisterFunc(L, -2, "scrollbar", _g_get_scrollbar);
		Utils.RegisterFunc(L, -2, "scrollbarVisibility", _g_get_scrollbarVisibility);
		Utils.RegisterFunc(L, -2, "onValueChanged", _g_get_onValueChanged);
		Utils.RegisterFunc(L, -2, "onCellUse", _g_get_onCellUse);
		Utils.RegisterFunc(L, -2, "onCellUnuse", _g_get_onCellUnuse);
		Utils.RegisterFunc(L, -2, "velocity", _g_get_velocity);
		Utils.RegisterFunc(L, -2, "usingCells", _g_get_usingCells);
		Utils.RegisterFunc(L, -2, "normalizedPosition", _g_get_normalizedPosition);
		Utils.RegisterFunc(L, -2, "horizontalNormalizedPosition", _g_get_horizontalNormalizedPosition);
		Utils.RegisterFunc(L, -2, "verticalNormalizedPosition", _g_get_verticalNormalizedPosition);
		Utils.RegisterFunc(L, -2, "scrollingNeeded", _g_get_scrollingNeeded);
		Utils.RegisterFunc(L, -2, "cellOnRefreshDelegate", _g_get_cellOnRefreshDelegate);
		Utils.RegisterFunc(L, -2, "cellOnUseDelegate", _g_get_cellOnUseDelegate);
		Utils.RegisterFunc(L, -2, "cellOnUnuseDelegate", _g_get_cellOnUnuseDelegate);
		Utils.RegisterFunc(L, -2, "cellOnInstantiateDelegate", _g_get_cellOnInstantiateDelegate);
		Utils.RegisterFunc(L, -2, "rectOnBeginDrag", _g_get_rectOnBeginDrag);
		Utils.RegisterFunc(L, -2, "rectOnEndDrag", _g_get_rectOnEndDrag);
		Utils.RegisterFunc(L, -2, "rectOnClick", _g_get_rectOnClick);
		Utils.RegisterFunc(L, -2, "refreshCellsFinish", _g_get_refreshCellsFinish);
		Utils.RegisterFunc(L, -2, "direction", _g_get_direction);
		Utils.RegisterFunc(L, -2, "totalCount", _g_get_totalCount);
		Utils.RegisterFunc(L, -2, "reverseDirection", _g_get_reverseDirection);
		Utils.RegisterFunc(L, -2, "rubberScale", _g_get_rubberScale);
		Utils.RegisterFunc(L, -2, "disableScroll", _g_get_disableScroll);
		Utils.RegisterFunc(L, -2, "tableComponent", _g_get_tableComponent);
		Utils.RegisterFunc(L, -2, "IsUseOriPivot", _g_get_IsUseOriPivot);
		Utils.RegisterFunc(L, -2, "displayData", _g_get_displayData);
		Utils.RegisterFunc(L, -1, "IsRefreshType", _s_set_IsRefreshType);
		Utils.RegisterFunc(L, -1, "content", _s_set_content);
		Utils.RegisterFunc(L, -1, "contentPivot", _s_set_contentPivot);
		Utils.RegisterFunc(L, -1, "movementType", _s_set_movementType);
		Utils.RegisterFunc(L, -1, "elasticity", _s_set_elasticity);
		Utils.RegisterFunc(L, -1, "inertia", _s_set_inertia);
		Utils.RegisterFunc(L, -1, "snap", _s_set_snap);
		Utils.RegisterFunc(L, -1, "snapLerp", _s_set_snapLerp);
		Utils.RegisterFunc(L, -1, "snapToCenter", _s_set_snapToCenter);
		Utils.RegisterFunc(L, -1, "snapAction", _s_set_snapAction);
		Utils.RegisterFunc(L, -1, "decelerationRate", _s_set_decelerationRate);
		Utils.RegisterFunc(L, -1, "scrollSensitivity", _s_set_scrollSensitivity);
		Utils.RegisterFunc(L, -1, "viewport", _s_set_viewport);
		Utils.RegisterFunc(L, -1, "scrollbar", _s_set_scrollbar);
		Utils.RegisterFunc(L, -1, "scrollbarVisibility", _s_set_scrollbarVisibility);
		Utils.RegisterFunc(L, -1, "onValueChanged", _s_set_onValueChanged);
		Utils.RegisterFunc(L, -1, "onCellUse", _s_set_onCellUse);
		Utils.RegisterFunc(L, -1, "onCellUnuse", _s_set_onCellUnuse);
		Utils.RegisterFunc(L, -1, "velocity", _s_set_velocity);
		Utils.RegisterFunc(L, -1, "normalizedPosition", _s_set_normalizedPosition);
		Utils.RegisterFunc(L, -1, "horizontalNormalizedPosition", _s_set_horizontalNormalizedPosition);
		Utils.RegisterFunc(L, -1, "verticalNormalizedPosition", _s_set_verticalNormalizedPosition);
		Utils.RegisterFunc(L, -1, "contentAnchoredPosition", _s_set_contentAnchoredPosition);
		Utils.RegisterFunc(L, -1, "cellOnRefreshDelegate", _s_set_cellOnRefreshDelegate);
		Utils.RegisterFunc(L, -1, "cellOnUseDelegate", _s_set_cellOnUseDelegate);
		Utils.RegisterFunc(L, -1, "cellOnUnuseDelegate", _s_set_cellOnUnuseDelegate);
		Utils.RegisterFunc(L, -1, "cellOnInstantiateDelegate", _s_set_cellOnInstantiateDelegate);
		Utils.RegisterFunc(L, -1, "rectOnBeginDrag", _s_set_rectOnBeginDrag);
		Utils.RegisterFunc(L, -1, "rectOnEndDrag", _s_set_rectOnEndDrag);
		Utils.RegisterFunc(L, -1, "rectOnClick", _s_set_rectOnClick);
		Utils.RegisterFunc(L, -1, "refreshCellsFinish", _s_set_refreshCellsFinish);
		Utils.RegisterFunc(L, -1, "direction", _s_set_direction);
		Utils.RegisterFunc(L, -1, "totalCount", _s_set_totalCount);
		Utils.RegisterFunc(L, -1, "reverseDirection", _s_set_reverseDirection);
		Utils.RegisterFunc(L, -1, "rubberScale", _s_set_rubberScale);
		Utils.RegisterFunc(L, -1, "disableScroll", _s_set_disableScroll);
		Utils.RegisterFunc(L, -1, "tableComponent", _s_set_tableComponent);
		Utils.RegisterFunc(L, -1, "IsUseOriPivot", _s_set_IsUseOriPivot);
		Utils.RegisterFunc(L, -1, "displayData", _s_set_displayData);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Lens.Framework.UI.LScrollRect does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckLayout(IntPtr L)
	{
		try
		{
			((LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CheckLayout();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearCells(IntPtr L)
	{
		try
		{
			((LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearCells();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SnapToLeft(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Action<int>>(L, 2))
			{
				Action<int> onSnapFinished = objectTranslator.GetDelegate<Action<int>>(L, 2);
				lScrollRect.SnapToLeft(onSnapFinished);
				return 0;
			}
			if (num == 1)
			{
				lScrollRect.SnapToLeft();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LScrollRect.SnapToLeft!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SnapToRight(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Action<int>>(L, 2))
			{
				Action<int> onSnapFinished = objectTranslator.GetDelegate<Action<int>>(L, 2);
				lScrollRect.SnapToRight(onSnapFinished);
				return 0;
			}
			if (num == 1)
			{
				lScrollRect.SnapToRight();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LScrollRect.SnapToRight!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ScrollToCell(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<LScrollRect.SnapAlign?>(L, 4) && objectTranslator.Assignable<Action<int>>(L, 5))
			{
				int index = LuaRef.xlua_tointeger(L, 2);
				float speed = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out LScrollRect.SnapAlign? v);
				Action<int> onFinished = objectTranslator.GetDelegate<Action<int>>(L, 5);
				lScrollRect.ScrollToCell(index, speed, v, onFinished);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<LScrollRect.SnapAlign?>(L, 4))
			{
				int index2 = LuaRef.xlua_tointeger(L, 2);
				float speed2 = (float)LuaRef.lua_tonumber(L, 3);
				objectTranslator.Get(L, 4, out LScrollRect.SnapAlign? v2);
				lScrollRect.ScrollToCell(index2, speed2, v2);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int index3 = LuaRef.xlua_tointeger(L, 2);
				float speed3 = (float)LuaRef.lua_tonumber(L, 3);
				lScrollRect.ScrollToCell(index3, speed3);
				return 0;
			}
			if (num == 6 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<LScrollRect.SnapAlign?>(L, 5) && objectTranslator.Assignable<Action<int>>(L, 6))
			{
				int index4 = LuaRef.xlua_tointeger(L, 2);
				float speed4 = (float)LuaRef.lua_tonumber(L, 3);
				float offset = (float)LuaRef.lua_tonumber(L, 4);
				objectTranslator.Get(L, 5, out LScrollRect.SnapAlign? v3);
				Action<int> onFinished2 = objectTranslator.GetDelegate<Action<int>>(L, 6);
				lScrollRect.ScrollToCell(index4, speed4, offset, v3, onFinished2);
				return 0;
			}
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<LScrollRect.SnapAlign?>(L, 5))
			{
				int index5 = LuaRef.xlua_tointeger(L, 2);
				float speed5 = (float)LuaRef.lua_tonumber(L, 3);
				float offset2 = (float)LuaRef.lua_tonumber(L, 4);
				objectTranslator.Get(L, 5, out LScrollRect.SnapAlign? v4);
				lScrollRect.ScrollToCell(index5, speed5, offset2, v4);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				int index6 = LuaRef.xlua_tointeger(L, 2);
				float speed6 = (float)LuaRef.lua_tonumber(L, 3);
				float offset3 = (float)LuaRef.lua_tonumber(L, 4);
				lScrollRect.ScrollToCell(index6, speed6, offset3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LScrollRect.ScrollToCell!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ScrollToShowCell(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<Action<int>>(L, 5))
			{
				int index = LuaRef.xlua_tointeger(L, 2);
				float speed = (float)LuaRef.lua_tonumber(L, 3);
				int cellOffset = LuaRef.xlua_tointeger(L, 4);
				Action<int> onFinished = objectTranslator.GetDelegate<Action<int>>(L, 5);
				lScrollRect.ScrollToShowCell(index, speed, cellOffset, onFinished);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				int index2 = LuaRef.xlua_tointeger(L, 2);
				float speed2 = (float)LuaRef.lua_tonumber(L, 3);
				int cellOffset2 = LuaRef.xlua_tointeger(L, 4);
				lScrollRect.ScrollToShowCell(index2, speed2, cellOffset2);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int index3 = LuaRef.xlua_tointeger(L, 2);
				float speed3 = (float)LuaRef.lua_tonumber(L, 3);
				lScrollRect.ScrollToShowCell(index3, speed3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LScrollRect.ScrollToShowCell!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ScrollToCellImmediate(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<LScrollRect.SnapAlign?>(L, 3))
			{
				int index = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out LScrollRect.SnapAlign? v);
				lScrollRect.ScrollToCellImmediate(index, v);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int index2 = LuaRef.xlua_tointeger(L, 2);
				lScrollRect.ScrollToCellImmediate(index2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LScrollRect.ScrollToCellImmediate!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ScrollByDistance(IntPtr L)
	{
		try
		{
			LScrollRect lScrollRect = (LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float value = (float)LuaRef.lua_tonumber(L, 2);
			lScrollRect.ScrollByDistance(value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshCells(IntPtr L)
	{
		try
		{
			((LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RefreshCells();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RecalculateFilledSize(IntPtr L)
	{
		try
		{
			((LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RecalculateFilledSize();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FocusItemIndex(IntPtr L)
	{
		try
		{
			LScrollRect lScrollRect = (LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				int offset = LuaRef.xlua_tointeger(L, 2);
				bool force = LuaRef.lua_toboolean(L, 3);
				bool immediately = LuaRef.lua_toboolean(L, 4);
				lScrollRect.FocusItemIndex(offset, force, immediately);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int offset2 = LuaRef.xlua_tointeger(L, 2);
				bool force2 = LuaRef.lua_toboolean(L, 3);
				lScrollRect.FocusItemIndex(offset2, force2);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int offset3 = LuaRef.xlua_tointeger(L, 2);
				lScrollRect.FocusItemIndex(offset3);
				return 0;
			}
			if (num == 1)
			{
				lScrollRect.FocusItemIndex();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LScrollRect.FocusItemIndex!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FocusItemIndexLast(IntPtr L)
	{
		try
		{
			LScrollRect lScrollRect = (LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				int offset = LuaRef.xlua_tointeger(L, 2);
				bool force = LuaRef.lua_toboolean(L, 3);
				bool immediately = LuaRef.lua_toboolean(L, 4);
				lScrollRect.FocusItemIndexLast(offset, force, immediately);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int offset2 = LuaRef.xlua_tointeger(L, 2);
				bool force2 = LuaRef.lua_toboolean(L, 3);
				lScrollRect.FocusItemIndexLast(offset2, force2);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int offset3 = LuaRef.xlua_tointeger(L, 2);
				lScrollRect.FocusItemIndexLast(offset3);
				return 0;
			}
			if (num == 1)
			{
				lScrollRect.FocusItemIndexLast();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LScrollRect.FocusItemIndexLast!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReloadData(IntPtr L)
	{
		try
		{
			LScrollRect lScrollRect = (LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				int offset = LuaRef.xlua_tointeger(L, 2);
				bool fillViewRect = LuaRef.lua_toboolean(L, 3);
				bool refreshImmediately = LuaRef.lua_toboolean(L, 4);
				bool reverse = LuaRef.lua_toboolean(L, 5);
				lScrollRect.ReloadData(offset, fillViewRect, refreshImmediately, reverse);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				int offset2 = LuaRef.xlua_tointeger(L, 2);
				bool fillViewRect2 = LuaRef.lua_toboolean(L, 3);
				bool refreshImmediately2 = LuaRef.lua_toboolean(L, 4);
				lScrollRect.ReloadData(offset2, fillViewRect2, refreshImmediately2);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int offset3 = LuaRef.xlua_tointeger(L, 2);
				bool fillViewRect3 = LuaRef.lua_toboolean(L, 3);
				lScrollRect.ReloadData(offset3, fillViewRect3);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int offset4 = LuaRef.xlua_tointeger(L, 2);
				lScrollRect.ReloadData(offset4);
				return 0;
			}
			if (num == 1)
			{
				lScrollRect.ReloadData();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LScrollRect.ReloadData!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshItemByIndex(IntPtr L)
	{
		try
		{
			LScrollRect lScrollRect = (LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			bool value = lScrollRect.RefreshItemByIndex(index);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetItemByIndex(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			LTableViewCell itemByIndex = lScrollRect.GetItemByIndex(index);
			objectTranslator.Push(L, itemByIndex);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddItemByIndex(IntPtr L)
	{
		try
		{
			LScrollRect lScrollRect = (LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			bool value = lScrollRect.AddItemByIndex(index);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveItemByIndex(IntPtr L)
	{
		try
		{
			LScrollRect lScrollRect = (LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			bool value = lScrollRect.RemoveItemByIndex(index);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetReusableCell(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			string reuseIdentifier = Lua.lua_tostring(L, 2);
			LTableViewCell reusableCell = lScrollRect.GetReusableCell(reuseIdentifier);
			objectTranslator.Push(L, reusableCell);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Rebuild(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out CanvasUpdate v);
			lScrollRect.Rebuild(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LayoutComplete(IntPtr L)
	{
		try
		{
			((LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LayoutComplete();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GraphicUpdateComplete(IntPtr L)
	{
		try
		{
			((LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GraphicUpdateComplete();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsActive(IntPtr L)
	{
		try
		{
			bool value = ((LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsActive();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StopMovement(IntPtr L)
	{
		try
		{
			((LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StopMovement();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnScroll(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			PointerEventData data = (PointerEventData)objectTranslator.GetObject(L, 2, typeof(PointerEventData));
			lScrollRect.OnScroll(data);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnInitializePotentialDrag(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			PointerEventData eventData = (PointerEventData)objectTranslator.GetObject(L, 2, typeof(PointerEventData));
			lScrollRect.OnInitializePotentialDrag(eventData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnBeginDrag(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			PointerEventData eventData = (PointerEventData)objectTranslator.GetObject(L, 2, typeof(PointerEventData));
			lScrollRect.OnBeginDrag(eventData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnEndDrag(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			PointerEventData eventData = (PointerEventData)objectTranslator.GetObject(L, 2, typeof(PointerEventData));
			lScrollRect.OnEndDrag(eventData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnDrag(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			PointerEventData eventData = (PointerEventData)objectTranslator.GetObject(L, 2, typeof(PointerEventData));
			lScrollRect.OnDrag(eventData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EditorUpdate(IntPtr L)
	{
		try
		{
			((LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EditorUpdate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSnapIndex(IntPtr L)
	{
		try
		{
			LScrollRect lScrollRect = (LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool findFarthest = LuaRef.lua_toboolean(L, 2);
				int snapIndex = lScrollRect.GetSnapIndex(findFarthest);
				LuaRef.xlua_pushinteger(L, snapIndex);
				return 1;
			}
			if (num == 1)
			{
				int snapIndex2 = lScrollRect.GetSnapIndex();
				LuaRef.xlua_pushinteger(L, snapIndex2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LScrollRect.GetSnapIndex!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLayoutHorizontal(IntPtr L)
	{
		try
		{
			((LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetLayoutHorizontal();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLayoutVertical(IntPtr L)
	{
		try
		{
			((LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetLayoutVertical();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnPointerClick(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			PointerEventData eventData = (PointerEventData)objectTranslator.GetObject(L, 2, typeof(PointerEventData));
			lScrollRect.OnPointerClick(eventData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnPointerDown(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			PointerEventData eventData = (PointerEventData)objectTranslator.GetObject(L, 2, typeof(PointerEventData));
			lScrollRect.OnPointerDown(eventData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnPointerUp(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			PointerEventData eventData = (PointerEventData)objectTranslator.GetObject(L, 2, typeof(PointerEventData));
			lScrollRect.OnPointerUp(eventData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTableComponent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<UIModule>(L, 4))
			{
				bool bAdd = LuaRef.lua_toboolean(L, 2);
				int index = LuaRef.xlua_tointeger(L, 3);
				UIModule uiModule = (UIModule)objectTranslator.GetObject(L, 4, typeof(UIModule));
				lScrollRect.SetTableComponent(bAdd, index, uiModule);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				bool bAdd2 = LuaRef.lua_toboolean(L, 2);
				int index2 = LuaRef.xlua_tointeger(L, 3);
				lScrollRect.SetTableComponent(bAdd2, index2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LScrollRect.SetTableComponent!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckIsLuaTable(IntPtr L)
	{
		try
		{
			bool value = ((LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CheckIsLuaTable();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCSharpItemById(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			UIModule cSharpItemById = lScrollRect.GetCSharpItemById(id);
			objectTranslator.Push(L, cSharpItemById);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetItemById(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			LuaTable itemById = lScrollRect.GetItemById(id);
			objectTranslator.Push(L, itemById);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsReloadingOrRefreshing(IntPtr L)
	{
		try
		{
			bool value = ((LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsReloadingOrRefreshing();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetDisplay(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			RectTransform root = (RectTransform)objectTranslator.GetObject(L, 2, typeof(RectTransform));
			float ratio = (float)LuaRef.lua_tonumber(L, 3);
			objectTranslator.Get(L, 4, out Vector3 val);
			lScrollRect.SetDisplay(root, ratio, val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_needReload(IntPtr L)
	{
		try
		{
			LScrollRect lScrollRect = (LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lScrollRect.needReload);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsRefreshType(IntPtr L)
	{
		try
		{
			LScrollRect lScrollRect = (LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lScrollRect.IsRefreshType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_FirstFrameLoader(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lScrollRect.FirstFrameLoader);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_RefreshFrameLoader(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lScrollRect.RefreshFrameLoader);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_LoadCellInBatches(IntPtr L)
	{
		try
		{
			LScrollRect lScrollRect = (LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lScrollRect.LoadCellInBatches);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsDuringRefreshing(IntPtr L)
	{
		try
		{
			LScrollRect lScrollRect = (LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lScrollRect.IsDuringRefreshing);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_contentConstraintCount(IntPtr L)
	{
		try
		{
			LScrollRect lScrollRect = (LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, lScrollRect.contentConstraintCount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_content(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lScrollRect.content);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_contentPivot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector2(L, lScrollRect.contentPivot);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_movementType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lScrollRect.movementType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_elasticity(IntPtr L)
	{
		try
		{
			LScrollRect lScrollRect = (LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lScrollRect.elasticity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_inertia(IntPtr L)
	{
		try
		{
			LScrollRect lScrollRect = (LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lScrollRect.inertia);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_snap(IntPtr L)
	{
		try
		{
			LScrollRect lScrollRect = (LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lScrollRect.snap);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_snapLerp(IntPtr L)
	{
		try
		{
			LScrollRect lScrollRect = (LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lScrollRect.snapLerp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_snapToCenter(IntPtr L)
	{
		try
		{
			LScrollRect lScrollRect = (LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lScrollRect.snapToCenter);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_snapAction(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lScrollRect.snapAction);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_decelerationRate(IntPtr L)
	{
		try
		{
			LScrollRect lScrollRect = (LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lScrollRect.decelerationRate);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_scrollSensitivity(IntPtr L)
	{
		try
		{
			LScrollRect lScrollRect = (LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lScrollRect.scrollSensitivity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_viewport(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lScrollRect.viewport);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_scrollbar(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lScrollRect.scrollbar);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_scrollbarVisibility(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lScrollRect.scrollbarVisibility);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onValueChanged(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lScrollRect.onValueChanged);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onCellUse(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lScrollRect.onCellUse);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onCellUnuse(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lScrollRect.onCellUnuse);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_velocity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector2(L, lScrollRect.velocity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_usingCells(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushAny(L, lScrollRect.usingCells);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_normalizedPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector2(L, lScrollRect.normalizedPosition);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_horizontalNormalizedPosition(IntPtr L)
	{
		try
		{
			LScrollRect lScrollRect = (LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lScrollRect.horizontalNormalizedPosition);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_verticalNormalizedPosition(IntPtr L)
	{
		try
		{
			LScrollRect lScrollRect = (LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lScrollRect.verticalNormalizedPosition);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_scrollingNeeded(IntPtr L)
	{
		try
		{
			LScrollRect lScrollRect = (LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lScrollRect.scrollingNeeded);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cellOnRefreshDelegate(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lScrollRect.cellOnRefreshDelegate);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cellOnUseDelegate(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lScrollRect.cellOnUseDelegate);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cellOnUnuseDelegate(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lScrollRect.cellOnUnuseDelegate);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cellOnInstantiateDelegate(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lScrollRect.cellOnInstantiateDelegate);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rectOnBeginDrag(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lScrollRect.rectOnBeginDrag);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rectOnEndDrag(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lScrollRect.rectOnEndDrag);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rectOnClick(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lScrollRect.rectOnClick);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_refreshCellsFinish(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lScrollRect.refreshCellsFinish);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_direction(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lScrollRect.direction);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_totalCount(IntPtr L)
	{
		try
		{
			LScrollRect lScrollRect = (LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, lScrollRect.totalCount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_reverseDirection(IntPtr L)
	{
		try
		{
			LScrollRect lScrollRect = (LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lScrollRect.reverseDirection);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rubberScale(IntPtr L)
	{
		try
		{
			LScrollRect lScrollRect = (LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lScrollRect.rubberScale);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_disableScroll(IntPtr L)
	{
		try
		{
			LScrollRect lScrollRect = (LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lScrollRect.disableScroll);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_tableComponent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lScrollRect.tableComponent);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsUseOriPivot(IntPtr L)
	{
		try
		{
			LScrollRect lScrollRect = (LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lScrollRect.IsUseOriPivot);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_displayData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lScrollRect.displayData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_IsRefreshType(IntPtr L)
	{
		try
		{
			((LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsRefreshType = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_content(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LScrollRect)objectTranslator.FastGetCSObj(L, 1)).content = (RectTransform)objectTranslator.GetObject(L, 2, typeof(RectTransform));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_contentPivot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector2 val);
			lScrollRect.contentPivot = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_movementType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out LScrollRect.MovementType v);
			lScrollRect.movementType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_elasticity(IntPtr L)
	{
		try
		{
			((LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).elasticity = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_inertia(IntPtr L)
	{
		try
		{
			((LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).inertia = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_snap(IntPtr L)
	{
		try
		{
			((LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).snap = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_snapLerp(IntPtr L)
	{
		try
		{
			((LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).snapLerp = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_snapToCenter(IntPtr L)
	{
		try
		{
			((LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).snapToCenter = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_snapAction(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LScrollRect)objectTranslator.FastGetCSObj(L, 1)).snapAction = objectTranslator.GetDelegate<Action<int>>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_decelerationRate(IntPtr L)
	{
		try
		{
			((LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).decelerationRate = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_scrollSensitivity(IntPtr L)
	{
		try
		{
			((LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).scrollSensitivity = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_viewport(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LScrollRect)objectTranslator.FastGetCSObj(L, 1)).viewport = (RectTransform)objectTranslator.GetObject(L, 2, typeof(RectTransform));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_scrollbar(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LScrollRect)objectTranslator.FastGetCSObj(L, 1)).scrollbar = (LScrollbar)objectTranslator.GetObject(L, 2, typeof(LScrollbar));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_scrollbarVisibility(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out LScrollRect.ScrollbarVisibility v);
			lScrollRect.scrollbarVisibility = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onValueChanged(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LScrollRect)objectTranslator.FastGetCSObj(L, 1)).onValueChanged = (LScrollRect.ScrollRectEvent)objectTranslator.GetObject(L, 2, typeof(LScrollRect.ScrollRectEvent));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onCellUse(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LScrollRect)objectTranslator.FastGetCSObj(L, 1)).onCellUse = (LScrollRect.ScrollRectEventInt)objectTranslator.GetObject(L, 2, typeof(LScrollRect.ScrollRectEventInt));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onCellUnuse(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LScrollRect)objectTranslator.FastGetCSObj(L, 1)).onCellUnuse = (LScrollRect.ScrollRectEventInt)objectTranslator.GetObject(L, 2, typeof(LScrollRect.ScrollRectEventInt));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_velocity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector2 val);
			lScrollRect.velocity = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_normalizedPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector2 val);
			lScrollRect.normalizedPosition = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_horizontalNormalizedPosition(IntPtr L)
	{
		try
		{
			((LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).horizontalNormalizedPosition = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_verticalNormalizedPosition(IntPtr L)
	{
		try
		{
			((LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).verticalNormalizedPosition = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_contentAnchoredPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			lScrollRect.contentAnchoredPosition = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_cellOnRefreshDelegate(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LScrollRect)objectTranslator.FastGetCSObj(L, 1)).cellOnRefreshDelegate = objectTranslator.GetDelegate<Action<LTableViewCell>>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_cellOnUseDelegate(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LScrollRect)objectTranslator.FastGetCSObj(L, 1)).cellOnUseDelegate = objectTranslator.GetDelegate<CellOnUseDelegate>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_cellOnUnuseDelegate(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LScrollRect)objectTranslator.FastGetCSObj(L, 1)).cellOnUnuseDelegate = objectTranslator.GetDelegate<CellOnUnUseDelegate>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_cellOnInstantiateDelegate(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LScrollRect)objectTranslator.FastGetCSObj(L, 1)).cellOnInstantiateDelegate = objectTranslator.GetDelegate<Action<LTableViewCell>>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_rectOnBeginDrag(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LScrollRect)objectTranslator.FastGetCSObj(L, 1)).rectOnBeginDrag = objectTranslator.GetDelegate<Action>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_rectOnEndDrag(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LScrollRect)objectTranslator.FastGetCSObj(L, 1)).rectOnEndDrag = objectTranslator.GetDelegate<Action>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_rectOnClick(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LScrollRect)objectTranslator.FastGetCSObj(L, 1)).rectOnClick = (UnityEvent)objectTranslator.GetObject(L, 2, typeof(UnityEvent));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_refreshCellsFinish(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LScrollRect)objectTranslator.FastGetCSObj(L, 1)).refreshCellsFinish = objectTranslator.GetDelegate<RefreshCellsFinish>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_direction(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollRect lScrollRect = (LScrollRect)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out LScrollRect.Direction v);
			lScrollRect.direction = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_totalCount(IntPtr L)
	{
		try
		{
			((LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).totalCount = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_reverseDirection(IntPtr L)
	{
		try
		{
			((LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).reverseDirection = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_rubberScale(IntPtr L)
	{
		try
		{
			((LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).rubberScale = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_disableScroll(IntPtr L)
	{
		try
		{
			((LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).disableScroll = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_tableComponent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LScrollRect)objectTranslator.FastGetCSObj(L, 1)).tableComponent = (Dictionary<int, UIModule>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, UIModule>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_IsUseOriPivot(IntPtr L)
	{
		try
		{
			((LScrollRect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsUseOriPivot = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_displayData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LScrollRect)objectTranslator.FastGetCSObj(L, 1)).displayData = (List<LScrollRect.DisplayData>)objectTranslator.GetObject(L, 2, typeof(List<LScrollRect.DisplayData>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
