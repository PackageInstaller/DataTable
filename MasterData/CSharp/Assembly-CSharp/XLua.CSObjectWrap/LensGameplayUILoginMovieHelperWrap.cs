using System;
using Cysharp.Threading.Tasks;
using Lens.Gameplay.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUILoginMovieHelperWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LoginMovieHelper);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 5, 1, 0);
		Utils.RegisterFunc(L, -4, "PlayLoginMovie", _m_PlayLoginMovie_xlua_st_);
		Utils.RegisterFunc(L, -4, "PauseLoginMovie", _m_PauseLoginMovie_xlua_st_);
		Utils.RegisterFunc(L, -4, "ResumeLoginMovie", _m_ResumeLoginMovie_xlua_st_);
		Utils.RegisterFunc(L, -4, "StopLoginMovie", _m_StopLoginMovie_xlua_st_);
		Utils.RegisterFunc(L, -2, "instance", _g_get_instance);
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
				LoginMovieHelper o = new LoginMovieHelper();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.LoginMovieHelper constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayLoginMovie_xlua_st_(IntPtr L)
	{
		try
		{
			LoginMovieHelper.PlayLoginMovie();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PauseLoginMovie_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 1) && objectTranslator.Assignable<Action>(L, 2))
			{
				bool playLoop = LuaRef.lua_toboolean(L, 1);
				Action callback = objectTranslator.GetDelegate<Action>(L, 2);
				UniTask uniTask = LoginMovieHelper.PauseLoginMovie(playLoop, callback);
				objectTranslator.Push(L, uniTask);
				return 1;
			}
			if (num == 1 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 1))
			{
				UniTask uniTask2 = LoginMovieHelper.PauseLoginMovie(LuaRef.lua_toboolean(L, 1));
				objectTranslator.Push(L, uniTask2);
				return 1;
			}
			if (num == 0)
			{
				UniTask uniTask3 = LoginMovieHelper.PauseLoginMovie();
				objectTranslator.Push(L, uniTask3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.LoginMovieHelper.PauseLoginMovie!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResumeLoginMovie_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 1) && objectTranslator.Assignable<Action>(L, 2))
			{
				bool fromLoop = LuaRef.lua_toboolean(L, 1);
				Action callback = objectTranslator.GetDelegate<Action>(L, 2);
				UniTask uniTask = LoginMovieHelper.ResumeLoginMovie(fromLoop, callback);
				objectTranslator.Push(L, uniTask);
				return 1;
			}
			if (num == 1 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 1))
			{
				UniTask uniTask2 = LoginMovieHelper.ResumeLoginMovie(LuaRef.lua_toboolean(L, 1));
				objectTranslator.Push(L, uniTask2);
				return 1;
			}
			if (num == 0)
			{
				UniTask uniTask3 = LoginMovieHelper.ResumeLoginMovie();
				objectTranslator.Push(L, uniTask3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.LoginMovieHelper.ResumeLoginMovie!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StopLoginMovie_xlua_st_(IntPtr L)
	{
		try
		{
			LoginMovieHelper.StopLoginMovie();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_instance(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, LoginMovieHelper.instance);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
