using System;
using Lens.Framework.Utility;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUtilityFileUtilityWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(FileUtility);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 7, 0, 0);
		Utils.RegisterFunc(L, -4, "CopyEntireDir", _m_CopyEntireDir_xlua_st_);
		Utils.RegisterFunc(L, -4, "CopyFile", _m_CopyFile_xlua_st_);
		Utils.RegisterFunc(L, -4, "WriteFile", _m_WriteFile_xlua_st_);
		Utils.RegisterFunc(L, -4, "WriteTextFile", _m_WriteTextFile_xlua_st_);
		Utils.RegisterFunc(L, -4, "MoveFile", _m_MoveFile_xlua_st_);
		Utils.RegisterFunc(L, -4, "RenameFile", _m_RenameFile_xlua_st_);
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
				FileUtility o = new FileUtility();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Utility.FileUtility constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CopyEntireDir_xlua_st_(IntPtr L)
	{
		try
		{
			string sourcePath = Lua.lua_tostring(L, 1);
			string destPath = Lua.lua_tostring(L, 2);
			FileUtility.CopyEntireDir(sourcePath, destPath);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CopyFile_xlua_st_(IntPtr L)
	{
		try
		{
			string sourceFile = Lua.lua_tostring(L, 1);
			string destPath = Lua.lua_tostring(L, 2);
			bool overwrite = LuaRef.lua_toboolean(L, 3);
			FileUtility.CopyFile(sourceFile, destPath, overwrite);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WriteFile_xlua_st_(IntPtr L)
	{
		try
		{
			string path = Lua.lua_tostring(L, 1);
			byte[] bytes = Lua.lua_tobytes(L, 2);
			FileUtility.WriteFile(path, bytes);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WriteTextFile_xlua_st_(IntPtr L)
	{
		try
		{
			string path = Lua.lua_tostring(L, 1);
			string content = Lua.lua_tostring(L, 2);
			FileUtility.WriteTextFile(path, content);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MoveFile_xlua_st_(IntPtr L)
	{
		try
		{
			string srcFilePath = Lua.lua_tostring(L, 1);
			string destDir = Lua.lua_tostring(L, 2);
			FileUtility.MoveFile(srcFilePath, destDir);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RenameFile_xlua_st_(IntPtr L)
	{
		try
		{
			string srcFilePath = Lua.lua_tostring(L, 1);
			string destFilePath = Lua.lua_tostring(L, 2);
			bool rethrowException = LuaRef.lua_toboolean(L, 3);
			bool value = FileUtility.RenameFile(srcFilePath, destFilePath, rethrowException);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
