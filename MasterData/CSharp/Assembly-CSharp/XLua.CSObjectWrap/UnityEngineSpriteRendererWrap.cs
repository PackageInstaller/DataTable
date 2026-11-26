using System;
using UnityEngine;
using UnityEngine.Events;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class UnityEngineSpriteRendererWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(SpriteRenderer);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 2, 10, 10);
		Utils.RegisterFunc(L, -3, "RegisterSpriteChangeCallback", _m_RegisterSpriteChangeCallback);
		Utils.RegisterFunc(L, -3, "UnregisterSpriteChangeCallback", _m_UnregisterSpriteChangeCallback);
		Utils.RegisterFunc(L, -2, "sprite", _g_get_sprite);
		Utils.RegisterFunc(L, -2, "drawMode", _g_get_drawMode);
		Utils.RegisterFunc(L, -2, "size", _g_get_size);
		Utils.RegisterFunc(L, -2, "adaptiveModeThreshold", _g_get_adaptiveModeThreshold);
		Utils.RegisterFunc(L, -2, "tileMode", _g_get_tileMode);
		Utils.RegisterFunc(L, -2, "color", _g_get_color);
		Utils.RegisterFunc(L, -2, "maskInteraction", _g_get_maskInteraction);
		Utils.RegisterFunc(L, -2, "flipX", _g_get_flipX);
		Utils.RegisterFunc(L, -2, "flipY", _g_get_flipY);
		Utils.RegisterFunc(L, -2, "spriteSortPoint", _g_get_spriteSortPoint);
		Utils.RegisterFunc(L, -1, "sprite", _s_set_sprite);
		Utils.RegisterFunc(L, -1, "drawMode", _s_set_drawMode);
		Utils.RegisterFunc(L, -1, "size", _s_set_size);
		Utils.RegisterFunc(L, -1, "adaptiveModeThreshold", _s_set_adaptiveModeThreshold);
		Utils.RegisterFunc(L, -1, "tileMode", _s_set_tileMode);
		Utils.RegisterFunc(L, -1, "color", _s_set_color);
		Utils.RegisterFunc(L, -1, "maskInteraction", _s_set_maskInteraction);
		Utils.RegisterFunc(L, -1, "flipX", _s_set_flipX);
		Utils.RegisterFunc(L, -1, "flipY", _s_set_flipY);
		Utils.RegisterFunc(L, -1, "spriteSortPoint", _s_set_spriteSortPoint);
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
				SpriteRenderer o = new SpriteRenderer();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.SpriteRenderer constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterSpriteChangeCallback(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SpriteRenderer spriteRenderer = (SpriteRenderer)objectTranslator.FastGetCSObj(L, 1);
			UnityAction<SpriteRenderer> callback = objectTranslator.GetDelegate<UnityAction<SpriteRenderer>>(L, 2);
			spriteRenderer.RegisterSpriteChangeCallback(callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnregisterSpriteChangeCallback(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SpriteRenderer spriteRenderer = (SpriteRenderer)objectTranslator.FastGetCSObj(L, 1);
			UnityAction<SpriteRenderer> callback = objectTranslator.GetDelegate<UnityAction<SpriteRenderer>>(L, 2);
			spriteRenderer.UnregisterSpriteChangeCallback(callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_sprite(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SpriteRenderer spriteRenderer = (SpriteRenderer)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, spriteRenderer.sprite);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_drawMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SpriteRenderer spriteRenderer = (SpriteRenderer)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, spriteRenderer.drawMode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_size(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SpriteRenderer spriteRenderer = (SpriteRenderer)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector2(L, spriteRenderer.size);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_adaptiveModeThreshold(IntPtr L)
	{
		try
		{
			SpriteRenderer spriteRenderer = (SpriteRenderer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, spriteRenderer.adaptiveModeThreshold);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_tileMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SpriteRenderer spriteRenderer = (SpriteRenderer)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, spriteRenderer.tileMode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_color(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SpriteRenderer spriteRenderer = (SpriteRenderer)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineColor(L, spriteRenderer.color);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_maskInteraction(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SpriteRenderer spriteRenderer = (SpriteRenderer)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, spriteRenderer.maskInteraction);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_flipX(IntPtr L)
	{
		try
		{
			SpriteRenderer spriteRenderer = (SpriteRenderer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, spriteRenderer.flipX);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_flipY(IntPtr L)
	{
		try
		{
			SpriteRenderer spriteRenderer = (SpriteRenderer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, spriteRenderer.flipY);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_spriteSortPoint(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SpriteRenderer spriteRenderer = (SpriteRenderer)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, spriteRenderer.spriteSortPoint);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_sprite(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((SpriteRenderer)objectTranslator.FastGetCSObj(L, 1)).sprite = (Sprite)objectTranslator.GetObject(L, 2, typeof(Sprite));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_drawMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SpriteRenderer spriteRenderer = (SpriteRenderer)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out SpriteDrawMode v);
			spriteRenderer.drawMode = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_size(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SpriteRenderer spriteRenderer = (SpriteRenderer)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector2 val);
			spriteRenderer.size = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_adaptiveModeThreshold(IntPtr L)
	{
		try
		{
			((SpriteRenderer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).adaptiveModeThreshold = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_tileMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SpriteRenderer spriteRenderer = (SpriteRenderer)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out SpriteTileMode v);
			spriteRenderer.tileMode = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_color(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SpriteRenderer spriteRenderer = (SpriteRenderer)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Color val);
			spriteRenderer.color = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_maskInteraction(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SpriteRenderer spriteRenderer = (SpriteRenderer)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out SpriteMaskInteraction v);
			spriteRenderer.maskInteraction = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_flipX(IntPtr L)
	{
		try
		{
			((SpriteRenderer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).flipX = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_flipY(IntPtr L)
	{
		try
		{
			((SpriteRenderer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).flipY = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_spriteSortPoint(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SpriteRenderer spriteRenderer = (SpriteRenderer)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out SpriteSortPoint v);
			spriteRenderer.spriteSortPoint = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
