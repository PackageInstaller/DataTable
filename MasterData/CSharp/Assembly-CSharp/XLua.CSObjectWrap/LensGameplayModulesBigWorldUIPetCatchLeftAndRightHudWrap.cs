using System;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.UI;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldUIPetCatchLeftAndRightHudWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(PetCatchLeftAndRightHud);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 1, 8, 8);
		Utils.RegisterFunc(L, -3, "SetTargetMonster", _m_SetTargetMonster);
		Utils.RegisterFunc(L, -2, "greenIcon", _g_get_greenIcon);
		Utils.RegisterFunc(L, -2, "redIcon", _g_get_redIcon);
		Utils.RegisterFunc(L, -2, "yellowIcon", _g_get_yellowIcon);
		Utils.RegisterFunc(L, -2, "ring", _g_get_ring);
		Utils.RegisterFunc(L, -2, "head", _g_get_head);
		Utils.RegisterFunc(L, -2, "switchAD", _g_get_switchAD);
		Utils.RegisterFunc(L, -2, "special", _g_get_special);
		Utils.RegisterFunc(L, -2, "newObj", _g_get_newObj);
		Utils.RegisterFunc(L, -1, "greenIcon", _s_set_greenIcon);
		Utils.RegisterFunc(L, -1, "redIcon", _s_set_redIcon);
		Utils.RegisterFunc(L, -1, "yellowIcon", _s_set_yellowIcon);
		Utils.RegisterFunc(L, -1, "ring", _s_set_ring);
		Utils.RegisterFunc(L, -1, "head", _s_set_head);
		Utils.RegisterFunc(L, -1, "switchAD", _s_set_switchAD);
		Utils.RegisterFunc(L, -1, "special", _s_set_special);
		Utils.RegisterFunc(L, -1, "newObj", _s_set_newObj);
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
				PetCatchLeftAndRightHud o = new PetCatchLeftAndRightHud();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.UI.PetCatchLeftAndRightHud constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTargetMonster(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchLeftAndRightHud petCatchLeftAndRightHud = (PetCatchLeftAndRightHud)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle targetMonster = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			petCatchLeftAndRightHud.SetTargetMonster(targetMonster);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_greenIcon(IntPtr L)
	{
		try
		{
			PetCatchLeftAndRightHud petCatchLeftAndRightHud = (PetCatchLeftAndRightHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, petCatchLeftAndRightHud.greenIcon);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_redIcon(IntPtr L)
	{
		try
		{
			PetCatchLeftAndRightHud petCatchLeftAndRightHud = (PetCatchLeftAndRightHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, petCatchLeftAndRightHud.redIcon);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_yellowIcon(IntPtr L)
	{
		try
		{
			PetCatchLeftAndRightHud petCatchLeftAndRightHud = (PetCatchLeftAndRightHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, petCatchLeftAndRightHud.yellowIcon);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ring(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchLeftAndRightHud petCatchLeftAndRightHud = (PetCatchLeftAndRightHud)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petCatchLeftAndRightHud.ring);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_head(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchLeftAndRightHud petCatchLeftAndRightHud = (PetCatchLeftAndRightHud)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petCatchLeftAndRightHud.head);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_switchAD(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchLeftAndRightHud petCatchLeftAndRightHud = (PetCatchLeftAndRightHud)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petCatchLeftAndRightHud.switchAD);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_special(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchLeftAndRightHud petCatchLeftAndRightHud = (PetCatchLeftAndRightHud)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petCatchLeftAndRightHud.special);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_newObj(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchLeftAndRightHud petCatchLeftAndRightHud = (PetCatchLeftAndRightHud)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petCatchLeftAndRightHud.newObj);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_greenIcon(IntPtr L)
	{
		try
		{
			((PetCatchLeftAndRightHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).greenIcon = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_redIcon(IntPtr L)
	{
		try
		{
			((PetCatchLeftAndRightHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).redIcon = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_yellowIcon(IntPtr L)
	{
		try
		{
			((PetCatchLeftAndRightHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).yellowIcon = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_ring(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PetCatchLeftAndRightHud)objectTranslator.FastGetCSObj(L, 1)).ring = (LImage)objectTranslator.GetObject(L, 2, typeof(LImage));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_head(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PetCatchLeftAndRightHud)objectTranslator.FastGetCSObj(L, 1)).head = (LImage)objectTranslator.GetObject(L, 2, typeof(LImage));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_switchAD(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PetCatchLeftAndRightHud)objectTranslator.FastGetCSObj(L, 1)).switchAD = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_special(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PetCatchLeftAndRightHud)objectTranslator.FastGetCSObj(L, 1)).special = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_newObj(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PetCatchLeftAndRightHud)objectTranslator.FastGetCSObj(L, 1)).newObj = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
