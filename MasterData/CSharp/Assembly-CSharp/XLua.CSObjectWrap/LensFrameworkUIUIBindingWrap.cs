using System;
using System.Collections;
using System.Collections.Generic;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUIUIBindingWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(UIBinding);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 33, 7, 5);
		Utils.RegisterFunc(L, -3, "PlayAnimation", _m_PlayAnimation);
		Utils.RegisterFunc(L, -3, "StopAnimation", _m_StopAnimation);
		Utils.RegisterFunc(L, -3, "RecoverSprite", _m_RecoverSprite);
		Utils.RegisterFunc(L, -3, "RemoveAllBindings", _m_RemoveAllBindings);
		Utils.RegisterFunc(L, -3, "GetBindComponent", _m_GetBindComponent);
		Utils.RegisterFunc(L, -3, "GetBindConfigs", _m_GetBindConfigs);
		Utils.RegisterFunc(L, -3, "LinkerSetQuaternion", _m_LinkerSetQuaternion);
		Utils.RegisterFunc(L, -3, "LinkerSetString", _m_LinkerSetString);
		Utils.RegisterFunc(L, -3, "LinkerSetLangString", _m_LinkerSetLangString);
		Utils.RegisterFunc(L, -3, "LinkerSetSingle", _m_LinkerSetSingle);
		Utils.RegisterFunc(L, -3, "LinkerSetVector2", _m_LinkerSetVector2);
		Utils.RegisterFunc(L, -3, "LinkerSetVector3", _m_LinkerSetVector3);
		Utils.RegisterFunc(L, -3, "LinkerSetColor", _m_LinkerSetColor);
		Utils.RegisterFunc(L, -3, "LinkerSetSystemObject", _m_LinkerSetSystemObject);
		Utils.RegisterFunc(L, -3, "LinkerSetAction", _m_LinkerSetAction);
		Utils.RegisterFunc(L, -3, "LinkerRemoveAction", _m_LinkerRemoveAction);
		Utils.RegisterFunc(L, -3, "LinkerSetActionInt32", _m_LinkerSetActionInt32);
		Utils.RegisterFunc(L, -3, "LinkerRemoveActionInt32", _m_LinkerRemoveActionInt32);
		Utils.RegisterFunc(L, -3, "LinkerSetActionSingle", _m_LinkerSetActionSingle);
		Utils.RegisterFunc(L, -3, "LinkerRemoveActionSingle", _m_LinkerRemoveActionSingle);
		Utils.RegisterFunc(L, -3, "LinkerSetActionString", _m_LinkerSetActionString);
		Utils.RegisterFunc(L, -3, "LinkerRemoveActionString", _m_LinkerRemoveActionString);
		Utils.RegisterFunc(L, -3, "LinkerSetInt32", _m_LinkerSetInt32);
		Utils.RegisterFunc(L, -3, "LinkerSetBoolean", _m_LinkerSetBoolean);
		Utils.RegisterFunc(L, -3, "LinkerSetSprite", _m_LinkerSetSprite);
		Utils.RegisterFunc(L, -3, "LinkerSetChar", _m_LinkerSetChar);
		Utils.RegisterFunc(L, -3, "LinkerSetRect", _m_LinkerSetRect);
		Utils.RegisterFunc(L, -3, "LinkerSetActionBoolean", _m_LinkerSetActionBoolean);
		Utils.RegisterFunc(L, -3, "LinkerRemoveActionBoolean", _m_LinkerRemoveActionBoolean);
		Utils.RegisterFunc(L, -3, "LinkerSetActionVector2", _m_LinkerSetActionVector2);
		Utils.RegisterFunc(L, -3, "LinkerRemoveActionVector2", _m_LinkerRemoveActionVector2);
		Utils.RegisterFunc(L, -3, "GetRectTransform", _m_GetRectTransform);
		Utils.RegisterFunc(L, -3, "GetLabel2BindConfigDic", _m_GetLabel2BindConfigDic);
		Utils.RegisterFunc(L, -2, "bindValueDefs", _g_get_bindValueDefs);
		Utils.RegisterFunc(L, -2, "BindComponentMap", _g_get_BindComponentMap);
		Utils.RegisterFunc(L, -2, "pageName", _g_get_pageName);
		Utils.RegisterFunc(L, -2, "labels", _g_get_labels);
		Utils.RegisterFunc(L, -2, "bindConfigs", _g_get_bindConfigs);
		Utils.RegisterFunc(L, -2, "bindingType", _g_get_bindingType);
		Utils.RegisterFunc(L, -2, "bindComponents", _g_get_bindComponents);
		Utils.RegisterFunc(L, -1, "pageName", _s_set_pageName);
		Utils.RegisterFunc(L, -1, "labels", _s_set_labels);
		Utils.RegisterFunc(L, -1, "bindConfigs", _s_set_bindConfigs);
		Utils.RegisterFunc(L, -1, "bindingType", _s_set_bindingType);
		Utils.RegisterFunc(L, -1, "bindComponents", _s_set_bindComponents);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 5, 0, 0);
		Utils.RegisterFunc(L, -4, "Register", _m_Register_xlua_st_);
		Utils.RegisterFunc(L, -4, "RegisterAllBinders", _m_RegisterAllBinders_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetLinker", _m_GetLinker_xlua_st_);
		Utils.RegisterObject(L, translator, -4, "InternalKeywords", UIBinding.InternalKeywords);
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
				UIBinding o = new UIBinding();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.UIBinding constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Register_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IEnumerator o = UIBinding.Register();
			objectTranslator.PushAny(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterAllBinders_xlua_st_(IntPtr L)
	{
		try
		{
			UIBinding.RegisterAllBinders();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLinker_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BinderBase linker = UIBinding.GetLinker(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, linker);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayAnimation(IntPtr L)
	{
		try
		{
			UIBinding uIBinding = (UIBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string animName = Lua.lua_tostring(L, 2);
			uIBinding.PlayAnimation(animName);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StopAnimation(IntPtr L)
	{
		try
		{
			UIBinding uIBinding = (UIBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string animName = Lua.lua_tostring(L, 2);
			uIBinding.StopAnimation(animName);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RecoverSprite(IntPtr L)
	{
		try
		{
			((UIBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RecoverSprite();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveAllBindings(IntPtr L)
	{
		try
		{
			((UIBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RemoveAllBindings();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBindComponent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIBinding uIBinding = (UIBinding)objectTranslator.FastGetCSObj(L, 1);
			string compName = Lua.lua_tostring(L, 2);
			Component bindComponent = uIBinding.GetBindComponent(compName);
			objectTranslator.Push(L, bindComponent);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBindConfigs(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIBinding.LinkerData[] bindConfigs = ((UIBinding)objectTranslator.FastGetCSObj(L, 1)).GetBindConfigs();
			objectTranslator.Push(L, bindConfigs);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LinkerSetQuaternion(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIBinding uIBinding = (UIBinding)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			objectTranslator.Get(L, 3, out Quaternion val);
			uIBinding.LinkerSetQuaternion(id, val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LinkerSetString(IntPtr L)
	{
		try
		{
			UIBinding uIBinding = (UIBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			string value = Lua.lua_tostring(L, 3);
			uIBinding.LinkerSetString(id, value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LinkerSetLangString(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIBinding uIBinding = (UIBinding)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			FormatLangString value = (FormatLangString)objectTranslator.GetObject(L, 3, typeof(FormatLangString));
			uIBinding.LinkerSetLangString(id, value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LinkerSetSingle(IntPtr L)
	{
		try
		{
			UIBinding uIBinding = (UIBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			float value = (float)LuaRef.lua_tonumber(L, 3);
			uIBinding.LinkerSetSingle(id, value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LinkerSetVector2(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIBinding uIBinding = (UIBinding)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			objectTranslator.Get(L, 3, out Vector2 val);
			uIBinding.LinkerSetVector2(id, val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LinkerSetVector3(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIBinding uIBinding = (UIBinding)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			objectTranslator.Get(L, 3, out Vector3 val);
			uIBinding.LinkerSetVector3(id, val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LinkerSetColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIBinding uIBinding = (UIBinding)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			objectTranslator.Get(L, 3, out Color val);
			uIBinding.LinkerSetColor(id, val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LinkerSetSystemObject(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIBinding uIBinding = (UIBinding)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<object>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				int id = LuaRef.xlua_tointeger(L, 2);
				object value = objectTranslator.GetObject(L, 3, typeof(object));
				bool ignoreRefresh = LuaRef.lua_toboolean(L, 4);
				uIBinding.LinkerSetSystemObject(id, value, ignoreRefresh);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<object>(L, 3))
			{
				int id2 = LuaRef.xlua_tointeger(L, 2);
				object value2 = objectTranslator.GetObject(L, 3, typeof(object));
				uIBinding.LinkerSetSystemObject(id2, value2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.UIBinding.LinkerSetSystemObject!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LinkerSetAction(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIBinding uIBinding = (UIBinding)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			UnityAction value = objectTranslator.GetDelegate<UnityAction>(L, 3);
			uIBinding.LinkerSetAction(id, value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LinkerRemoveAction(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIBinding uIBinding = (UIBinding)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			UnityAction value = objectTranslator.GetDelegate<UnityAction>(L, 3);
			uIBinding.LinkerRemoveAction(id, value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LinkerSetActionInt32(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIBinding uIBinding = (UIBinding)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			UnityAction<int> value = objectTranslator.GetDelegate<UnityAction<int>>(L, 3);
			uIBinding.LinkerSetActionInt32(id, value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LinkerRemoveActionInt32(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIBinding uIBinding = (UIBinding)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			UnityAction<int> value = objectTranslator.GetDelegate<UnityAction<int>>(L, 3);
			uIBinding.LinkerRemoveActionInt32(id, value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LinkerSetActionSingle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIBinding uIBinding = (UIBinding)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			UnityAction<float> value = objectTranslator.GetDelegate<UnityAction<float>>(L, 3);
			uIBinding.LinkerSetActionSingle(id, value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LinkerRemoveActionSingle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIBinding uIBinding = (UIBinding)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			UnityAction<float> value = objectTranslator.GetDelegate<UnityAction<float>>(L, 3);
			uIBinding.LinkerRemoveActionSingle(id, value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LinkerSetActionString(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIBinding uIBinding = (UIBinding)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			UnityAction<string> value = objectTranslator.GetDelegate<UnityAction<string>>(L, 3);
			uIBinding.LinkerSetActionString(id, value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LinkerRemoveActionString(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIBinding uIBinding = (UIBinding)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			UnityAction<string> value = objectTranslator.GetDelegate<UnityAction<string>>(L, 3);
			uIBinding.LinkerRemoveActionString(id, value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LinkerSetInt32(IntPtr L)
	{
		try
		{
			UIBinding uIBinding = (UIBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			int value = LuaRef.xlua_tointeger(L, 3);
			uIBinding.LinkerSetInt32(id, value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LinkerSetBoolean(IntPtr L)
	{
		try
		{
			UIBinding uIBinding = (UIBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			bool value = LuaRef.lua_toboolean(L, 3);
			uIBinding.LinkerSetBoolean(id, value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LinkerSetSprite(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIBinding uIBinding = (UIBinding)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			Sprite value = (Sprite)objectTranslator.GetObject(L, 3, typeof(Sprite));
			uIBinding.LinkerSetSprite(id, value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LinkerSetChar(IntPtr L)
	{
		try
		{
			UIBinding uIBinding = (UIBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			char value = (char)LuaRef.xlua_tointeger(L, 3);
			uIBinding.LinkerSetChar(id, value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LinkerSetRect(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIBinding uIBinding = (UIBinding)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			objectTranslator.Get(L, 3, out Rect v);
			uIBinding.LinkerSetRect(id, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LinkerSetActionBoolean(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIBinding uIBinding = (UIBinding)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			UnityAction<bool> value = objectTranslator.GetDelegate<UnityAction<bool>>(L, 3);
			uIBinding.LinkerSetActionBoolean(id, value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LinkerRemoveActionBoolean(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIBinding uIBinding = (UIBinding)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			UnityAction<bool> value = objectTranslator.GetDelegate<UnityAction<bool>>(L, 3);
			uIBinding.LinkerRemoveActionBoolean(id, value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LinkerSetActionVector2(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIBinding uIBinding = (UIBinding)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			UnityAction<Vector2> value = objectTranslator.GetDelegate<UnityAction<Vector2>>(L, 3);
			uIBinding.LinkerSetActionVector2(id, value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LinkerRemoveActionVector2(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIBinding uIBinding = (UIBinding)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			UnityAction<Vector2> value = objectTranslator.GetDelegate<UnityAction<Vector2>>(L, 3);
			uIBinding.LinkerRemoveActionVector2(id, value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRectTransform(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIBinding uIBinding = (UIBinding)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			RectTransform rectTransform = uIBinding.GetRectTransform(id);
			objectTranslator.Push(L, rectTransform);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLabel2BindConfigDic(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Dictionary<string, UIBinding.BindConfig> label2BindConfigDic = ((UIBinding)objectTranslator.FastGetCSObj(L, 1)).GetLabel2BindConfigDic();
			objectTranslator.Push(L, label2BindConfigDic);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_bindValueDefs(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIBinding uIBinding = (UIBinding)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, uIBinding.bindValueDefs);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_BindComponentMap(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIBinding uIBinding = (UIBinding)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, uIBinding.BindComponentMap);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_pageName(IntPtr L)
	{
		try
		{
			UIBinding uIBinding = (UIBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, uIBinding.pageName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_labels(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIBinding uIBinding = (UIBinding)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, uIBinding.labels);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_bindConfigs(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIBinding uIBinding = (UIBinding)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, uIBinding.bindConfigs);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_bindingType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIBinding uIBinding = (UIBinding)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, uIBinding.bindingType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_bindComponents(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIBinding uIBinding = (UIBinding)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, uIBinding.bindComponents);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_pageName(IntPtr L)
	{
		try
		{
			((UIBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).pageName = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_labels(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((UIBinding)objectTranslator.FastGetCSObj(L, 1)).labels = (string[])objectTranslator.GetObject(L, 2, typeof(string[]));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_bindConfigs(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((UIBinding)objectTranslator.FastGetCSObj(L, 1)).bindConfigs = (UIBinding.BindConfig[])objectTranslator.GetObject(L, 2, typeof(UIBinding.BindConfig[]));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_bindingType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIBinding uIBinding = (UIBinding)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out UIBinding.EBindingType v);
			uIBinding.bindingType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_bindComponents(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((UIBinding)objectTranslator.FastGetCSObj(L, 1)).bindComponents = (List<UIBinding.BindComponent>)objectTranslator.GetObject(L, 2, typeof(List<UIBinding.BindComponent>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
