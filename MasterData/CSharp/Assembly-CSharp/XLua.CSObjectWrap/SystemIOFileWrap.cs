using System;
using System.Collections.Generic;
using System.IO;
using System.Security.AccessControl;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class SystemIOFileWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(File);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 48, 0, 0);
		Utils.RegisterFunc(L, -4, "OpenText", _m_OpenText_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateText", _m_CreateText_xlua_st_);
		Utils.RegisterFunc(L, -4, "AppendText", _m_AppendText_xlua_st_);
		Utils.RegisterFunc(L, -4, "Copy", _m_Copy_xlua_st_);
		Utils.RegisterFunc(L, -4, "Create", _m_Create_xlua_st_);
		Utils.RegisterFunc(L, -4, "Delete", _m_Delete_xlua_st_);
		Utils.RegisterFunc(L, -4, "Exists", _m_Exists_xlua_st_);
		Utils.RegisterFunc(L, -4, "Open", _m_Open_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetCreationTime", _m_SetCreationTime_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetCreationTimeUtc", _m_SetCreationTimeUtc_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetCreationTime", _m_GetCreationTime_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetCreationTimeUtc", _m_GetCreationTimeUtc_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetLastAccessTime", _m_SetLastAccessTime_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetLastAccessTimeUtc", _m_SetLastAccessTimeUtc_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetLastAccessTime", _m_GetLastAccessTime_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetLastAccessTimeUtc", _m_GetLastAccessTimeUtc_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetLastWriteTime", _m_SetLastWriteTime_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetLastWriteTimeUtc", _m_SetLastWriteTimeUtc_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetLastWriteTime", _m_GetLastWriteTime_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetLastWriteTimeUtc", _m_GetLastWriteTimeUtc_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAttributes", _m_GetAttributes_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetAttributes", _m_SetAttributes_xlua_st_);
		Utils.RegisterFunc(L, -4, "OpenRead", _m_OpenRead_xlua_st_);
		Utils.RegisterFunc(L, -4, "OpenWrite", _m_OpenWrite_xlua_st_);
		Utils.RegisterFunc(L, -4, "ReadAllText", _m_ReadAllText_xlua_st_);
		Utils.RegisterFunc(L, -4, "WriteAllText", _m_WriteAllText_xlua_st_);
		Utils.RegisterFunc(L, -4, "ReadAllBytes", _m_ReadAllBytes_xlua_st_);
		Utils.RegisterFunc(L, -4, "WriteAllBytes", _m_WriteAllBytes_xlua_st_);
		Utils.RegisterFunc(L, -4, "ReadAllLines", _m_ReadAllLines_xlua_st_);
		Utils.RegisterFunc(L, -4, "ReadLines", _m_ReadLines_xlua_st_);
		Utils.RegisterFunc(L, -4, "WriteAllLines", _m_WriteAllLines_xlua_st_);
		Utils.RegisterFunc(L, -4, "AppendAllText", _m_AppendAllText_xlua_st_);
		Utils.RegisterFunc(L, -4, "AppendAllLines", _m_AppendAllLines_xlua_st_);
		Utils.RegisterFunc(L, -4, "Replace", _m_Replace_xlua_st_);
		Utils.RegisterFunc(L, -4, "Move", _m_Move_xlua_st_);
		Utils.RegisterFunc(L, -4, "Encrypt", _m_Encrypt_xlua_st_);
		Utils.RegisterFunc(L, -4, "Decrypt", _m_Decrypt_xlua_st_);
		Utils.RegisterFunc(L, -4, "ReadAllTextAsync", _m_ReadAllTextAsync_xlua_st_);
		Utils.RegisterFunc(L, -4, "WriteAllTextAsync", _m_WriteAllTextAsync_xlua_st_);
		Utils.RegisterFunc(L, -4, "ReadAllBytesAsync", _m_ReadAllBytesAsync_xlua_st_);
		Utils.RegisterFunc(L, -4, "WriteAllBytesAsync", _m_WriteAllBytesAsync_xlua_st_);
		Utils.RegisterFunc(L, -4, "ReadAllLinesAsync", _m_ReadAllLinesAsync_xlua_st_);
		Utils.RegisterFunc(L, -4, "WriteAllLinesAsync", _m_WriteAllLinesAsync_xlua_st_);
		Utils.RegisterFunc(L, -4, "AppendAllTextAsync", _m_AppendAllTextAsync_xlua_st_);
		Utils.RegisterFunc(L, -4, "AppendAllLinesAsync", _m_AppendAllLinesAsync_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAccessControl", _m_GetAccessControl_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetAccessControl", _m_SetAccessControl_xlua_st_);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "System.IO.File does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OpenText_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			StreamReader o = File.OpenText(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateText_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			StreamWriter o = File.CreateText(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AppendText_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			StreamWriter o = File.AppendText(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Copy_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string sourceFileName = Lua.lua_tostring(L, 1);
				string destFileName = Lua.lua_tostring(L, 2);
				File.Copy(sourceFileName, destFileName);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				string sourceFileName2 = Lua.lua_tostring(L, 1);
				string destFileName2 = Lua.lua_tostring(L, 2);
				bool overwrite = LuaRef.lua_toboolean(L, 3);
				File.Copy(sourceFileName2, destFileName2, overwrite);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.IO.File.Copy!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Create_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				FileStream o = File.Create(Lua.lua_tostring(L, 1));
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				string path = Lua.lua_tostring(L, 1);
				int bufferSize = LuaRef.xlua_tointeger(L, 2);
				FileStream o2 = File.Create(path, bufferSize);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<FileOptions>(L, 3))
			{
				string path2 = Lua.lua_tostring(L, 1);
				int bufferSize2 = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out FileOptions v);
				FileStream o3 = File.Create(path2, bufferSize2, v);
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (num == 4 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<FileOptions>(L, 3) && objectTranslator.Assignable<FileSecurity>(L, 4))
			{
				string path3 = Lua.lua_tostring(L, 1);
				int bufferSize3 = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out FileOptions v2);
				FileStream o4 = File.Create(fileSecurity: (FileSecurity)objectTranslator.GetObject(L, 4, typeof(FileSecurity)), path: path3, bufferSize: bufferSize3, options: v2);
				objectTranslator.Push(L, o4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.IO.File.Create!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Delete_xlua_st_(IntPtr L)
	{
		try
		{
			File.Delete(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Exists_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = File.Exists(Lua.lua_tostring(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Open_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<FileMode>(L, 2))
			{
				string path = Lua.lua_tostring(L, 1);
				objectTranslator.Get(L, 2, out FileMode v);
				FileStream o = File.Open(path, v);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<FileMode>(L, 2) && objectTranslator.Assignable<FileAccess>(L, 3))
			{
				string path2 = Lua.lua_tostring(L, 1);
				objectTranslator.Get(L, 2, out FileMode v2);
				objectTranslator.Get(L, 3, out FileAccess v3);
				FileStream o2 = File.Open(path2, v2, v3);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 4 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<FileMode>(L, 2) && objectTranslator.Assignable<FileAccess>(L, 3) && objectTranslator.Assignable<FileShare>(L, 4))
			{
				string path3 = Lua.lua_tostring(L, 1);
				objectTranslator.Get(L, 2, out FileMode v4);
				objectTranslator.Get(L, 3, out FileAccess v5);
				objectTranslator.Get(L, 4, out FileShare v6);
				FileStream o3 = File.Open(path3, v4, v5, v6);
				objectTranslator.Push(L, o3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.IO.File.Open!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCreationTime_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string path = Lua.lua_tostring(L, 1);
			objectTranslator.Get(L, 2, out DateTime v);
			File.SetCreationTime(path, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCreationTimeUtc_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string path = Lua.lua_tostring(L, 1);
			objectTranslator.Get(L, 2, out DateTime v);
			File.SetCreationTimeUtc(path, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCreationTime_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DateTime creationTime = File.GetCreationTime(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, creationTime);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCreationTimeUtc_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DateTime creationTimeUtc = File.GetCreationTimeUtc(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, creationTimeUtc);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLastAccessTime_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string path = Lua.lua_tostring(L, 1);
			objectTranslator.Get(L, 2, out DateTime v);
			File.SetLastAccessTime(path, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLastAccessTimeUtc_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string path = Lua.lua_tostring(L, 1);
			objectTranslator.Get(L, 2, out DateTime v);
			File.SetLastAccessTimeUtc(path, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLastAccessTime_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DateTime lastAccessTime = File.GetLastAccessTime(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, lastAccessTime);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLastAccessTimeUtc_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DateTime lastAccessTimeUtc = File.GetLastAccessTimeUtc(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, lastAccessTimeUtc);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLastWriteTime_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string path = Lua.lua_tostring(L, 1);
			objectTranslator.Get(L, 2, out DateTime v);
			File.SetLastWriteTime(path, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLastWriteTimeUtc_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string path = Lua.lua_tostring(L, 1);
			objectTranslator.Get(L, 2, out DateTime v);
			File.SetLastWriteTimeUtc(path, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLastWriteTime_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DateTime lastWriteTime = File.GetLastWriteTime(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, lastWriteTime);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLastWriteTimeUtc_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DateTime lastWriteTimeUtc = File.GetLastWriteTimeUtc(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, lastWriteTimeUtc);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAttributes_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FileAttributes attributes = File.GetAttributes(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, attributes);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAttributes_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string path = Lua.lua_tostring(L, 1);
			objectTranslator.Get(L, 2, out FileAttributes v);
			File.SetAttributes(path, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OpenRead_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FileStream o = File.OpenRead(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OpenWrite_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FileStream o = File.OpenWrite(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReadAllText_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				string str = File.ReadAllText(Lua.lua_tostring(L, 1));
				Lua.lua_pushstring(L, str);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Encoding>(L, 2))
			{
				string path = Lua.lua_tostring(L, 1);
				Encoding encoding = (Encoding)objectTranslator.GetObject(L, 2, typeof(Encoding));
				string str2 = File.ReadAllText(path, encoding);
				Lua.lua_pushstring(L, str2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.IO.File.ReadAllText!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WriteAllText_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string path = Lua.lua_tostring(L, 1);
				string contents = Lua.lua_tostring(L, 2);
				File.WriteAllText(path, contents);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Encoding>(L, 3))
			{
				string path2 = Lua.lua_tostring(L, 1);
				string contents2 = Lua.lua_tostring(L, 2);
				Encoding encoding = (Encoding)objectTranslator.GetObject(L, 3, typeof(Encoding));
				File.WriteAllText(path2, contents2, encoding);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.IO.File.WriteAllText!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReadAllBytes_xlua_st_(IntPtr L)
	{
		try
		{
			byte[] str = File.ReadAllBytes(Lua.lua_tostring(L, 1));
			Lua.lua_pushstring(L, str);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WriteAllBytes_xlua_st_(IntPtr L)
	{
		try
		{
			string path = Lua.lua_tostring(L, 1);
			byte[] bytes = Lua.lua_tobytes(L, 2);
			File.WriteAllBytes(path, bytes);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReadAllLines_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				string[] o = File.ReadAllLines(Lua.lua_tostring(L, 1));
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Encoding>(L, 2))
			{
				string path = Lua.lua_tostring(L, 1);
				Encoding encoding = (Encoding)objectTranslator.GetObject(L, 2, typeof(Encoding));
				string[] o2 = File.ReadAllLines(path, encoding);
				objectTranslator.Push(L, o2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.IO.File.ReadAllLines!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReadLines_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				IEnumerable<string> o = File.ReadLines(Lua.lua_tostring(L, 1));
				objectTranslator.PushAny(L, o);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Encoding>(L, 2))
			{
				string path = Lua.lua_tostring(L, 1);
				Encoding encoding = (Encoding)objectTranslator.GetObject(L, 2, typeof(Encoding));
				IEnumerable<string> o2 = File.ReadLines(path, encoding);
				objectTranslator.PushAny(L, o2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.IO.File.ReadLines!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WriteAllLines_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<string[]>(L, 2))
			{
				string path = Lua.lua_tostring(L, 1);
				string[] contents = (string[])objectTranslator.GetObject(L, 2, typeof(string[]));
				File.WriteAllLines(path, contents);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<IEnumerable<string>>(L, 2))
			{
				string path2 = Lua.lua_tostring(L, 1);
				IEnumerable<string> contents2 = (IEnumerable<string>)objectTranslator.GetObject(L, 2, typeof(IEnumerable<string>));
				File.WriteAllLines(path2, contents2);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<string[]>(L, 2) && objectTranslator.Assignable<Encoding>(L, 3))
			{
				string path3 = Lua.lua_tostring(L, 1);
				string[] contents3 = (string[])objectTranslator.GetObject(L, 2, typeof(string[]));
				Encoding encoding = (Encoding)objectTranslator.GetObject(L, 3, typeof(Encoding));
				File.WriteAllLines(path3, contents3, encoding);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<IEnumerable<string>>(L, 2) && objectTranslator.Assignable<Encoding>(L, 3))
			{
				string path4 = Lua.lua_tostring(L, 1);
				IEnumerable<string> contents4 = (IEnumerable<string>)objectTranslator.GetObject(L, 2, typeof(IEnumerable<string>));
				Encoding encoding2 = (Encoding)objectTranslator.GetObject(L, 3, typeof(Encoding));
				File.WriteAllLines(path4, contents4, encoding2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.IO.File.WriteAllLines!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AppendAllText_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string path = Lua.lua_tostring(L, 1);
				string contents = Lua.lua_tostring(L, 2);
				File.AppendAllText(path, contents);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Encoding>(L, 3))
			{
				string path2 = Lua.lua_tostring(L, 1);
				string contents2 = Lua.lua_tostring(L, 2);
				Encoding encoding = (Encoding)objectTranslator.GetObject(L, 3, typeof(Encoding));
				File.AppendAllText(path2, contents2, encoding);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.IO.File.AppendAllText!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AppendAllLines_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<IEnumerable<string>>(L, 2))
			{
				string path = Lua.lua_tostring(L, 1);
				IEnumerable<string> contents = (IEnumerable<string>)objectTranslator.GetObject(L, 2, typeof(IEnumerable<string>));
				File.AppendAllLines(path, contents);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<IEnumerable<string>>(L, 2) && objectTranslator.Assignable<Encoding>(L, 3))
			{
				string path2 = Lua.lua_tostring(L, 1);
				IEnumerable<string> contents2 = (IEnumerable<string>)objectTranslator.GetObject(L, 2, typeof(IEnumerable<string>));
				Encoding encoding = (Encoding)objectTranslator.GetObject(L, 3, typeof(Encoding));
				File.AppendAllLines(path2, contents2, encoding);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.IO.File.AppendAllLines!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Replace_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				string sourceFileName = Lua.lua_tostring(L, 1);
				string destinationFileName = Lua.lua_tostring(L, 2);
				string destinationBackupFileName = Lua.lua_tostring(L, 3);
				File.Replace(sourceFileName, destinationFileName, destinationBackupFileName);
				return 0;
			}
			if (num == 4 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				string sourceFileName2 = Lua.lua_tostring(L, 1);
				string destinationFileName2 = Lua.lua_tostring(L, 2);
				string destinationBackupFileName2 = Lua.lua_tostring(L, 3);
				bool ignoreMetadataErrors = LuaRef.lua_toboolean(L, 4);
				File.Replace(sourceFileName2, destinationFileName2, destinationBackupFileName2, ignoreMetadataErrors);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.IO.File.Replace!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Move_xlua_st_(IntPtr L)
	{
		try
		{
			string sourceFileName = Lua.lua_tostring(L, 1);
			string destFileName = Lua.lua_tostring(L, 2);
			File.Move(sourceFileName, destFileName);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Encrypt_xlua_st_(IntPtr L)
	{
		try
		{
			File.Encrypt(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Decrypt_xlua_st_(IntPtr L)
	{
		try
		{
			File.Decrypt(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReadAllTextAsync_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<CancellationToken>(L, 2))
			{
				string path = Lua.lua_tostring(L, 1);
				objectTranslator.Get(L, 2, out CancellationToken v);
				Task<string> o = File.ReadAllTextAsync(path, v);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				Task<string> o2 = File.ReadAllTextAsync(Lua.lua_tostring(L, 1));
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Encoding>(L, 2) && objectTranslator.Assignable<CancellationToken>(L, 3))
			{
				string path2 = Lua.lua_tostring(L, 1);
				Encoding encoding = (Encoding)objectTranslator.GetObject(L, 2, typeof(Encoding));
				objectTranslator.Get(L, 3, out CancellationToken v2);
				Task<string> o3 = File.ReadAllTextAsync(path2, encoding, v2);
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Encoding>(L, 2))
			{
				string path3 = Lua.lua_tostring(L, 1);
				Encoding encoding2 = (Encoding)objectTranslator.GetObject(L, 2, typeof(Encoding));
				Task<string> o4 = File.ReadAllTextAsync(path3, encoding2);
				objectTranslator.Push(L, o4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.IO.File.ReadAllTextAsync!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WriteAllTextAsync_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<CancellationToken>(L, 3))
			{
				string path = Lua.lua_tostring(L, 1);
				string contents = Lua.lua_tostring(L, 2);
				objectTranslator.Get(L, 3, out CancellationToken v);
				Task o = File.WriteAllTextAsync(path, contents, v);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string path2 = Lua.lua_tostring(L, 1);
				string contents2 = Lua.lua_tostring(L, 2);
				Task o2 = File.WriteAllTextAsync(path2, contents2);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 4 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Encoding>(L, 3) && objectTranslator.Assignable<CancellationToken>(L, 4))
			{
				string path3 = Lua.lua_tostring(L, 1);
				string contents3 = Lua.lua_tostring(L, 2);
				Encoding encoding = (Encoding)objectTranslator.GetObject(L, 3, typeof(Encoding));
				objectTranslator.Get(L, 4, out CancellationToken v2);
				Task o3 = File.WriteAllTextAsync(path3, contents3, encoding, v2);
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Encoding>(L, 3))
			{
				string path4 = Lua.lua_tostring(L, 1);
				string contents4 = Lua.lua_tostring(L, 2);
				Encoding encoding2 = (Encoding)objectTranslator.GetObject(L, 3, typeof(Encoding));
				Task o4 = File.WriteAllTextAsync(path4, contents4, encoding2);
				objectTranslator.Push(L, o4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.IO.File.WriteAllTextAsync!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReadAllBytesAsync_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<CancellationToken>(L, 2))
			{
				string path = Lua.lua_tostring(L, 1);
				objectTranslator.Get(L, 2, out CancellationToken v);
				Task<byte[]> o = File.ReadAllBytesAsync(path, v);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				Task<byte[]> o2 = File.ReadAllBytesAsync(Lua.lua_tostring(L, 1));
				objectTranslator.Push(L, o2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.IO.File.ReadAllBytesAsync!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WriteAllBytesAsync_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<CancellationToken>(L, 3))
			{
				string path = Lua.lua_tostring(L, 1);
				byte[] bytes = Lua.lua_tobytes(L, 2);
				objectTranslator.Get(L, 3, out CancellationToken v);
				Task o = File.WriteAllBytesAsync(path, bytes, v);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string path2 = Lua.lua_tostring(L, 1);
				byte[] bytes2 = Lua.lua_tobytes(L, 2);
				Task o2 = File.WriteAllBytesAsync(path2, bytes2);
				objectTranslator.Push(L, o2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.IO.File.WriteAllBytesAsync!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReadAllLinesAsync_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<CancellationToken>(L, 2))
			{
				string path = Lua.lua_tostring(L, 1);
				objectTranslator.Get(L, 2, out CancellationToken v);
				Task<string[]> o = File.ReadAllLinesAsync(path, v);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				Task<string[]> o2 = File.ReadAllLinesAsync(Lua.lua_tostring(L, 1));
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Encoding>(L, 2) && objectTranslator.Assignable<CancellationToken>(L, 3))
			{
				string path2 = Lua.lua_tostring(L, 1);
				Encoding encoding = (Encoding)objectTranslator.GetObject(L, 2, typeof(Encoding));
				objectTranslator.Get(L, 3, out CancellationToken v2);
				Task<string[]> o3 = File.ReadAllLinesAsync(path2, encoding, v2);
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Encoding>(L, 2))
			{
				string path3 = Lua.lua_tostring(L, 1);
				Encoding encoding2 = (Encoding)objectTranslator.GetObject(L, 2, typeof(Encoding));
				Task<string[]> o4 = File.ReadAllLinesAsync(path3, encoding2);
				objectTranslator.Push(L, o4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.IO.File.ReadAllLinesAsync!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WriteAllLinesAsync_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<IEnumerable<string>>(L, 2) && objectTranslator.Assignable<CancellationToken>(L, 3))
			{
				string path = Lua.lua_tostring(L, 1);
				IEnumerable<string> contents = (IEnumerable<string>)objectTranslator.GetObject(L, 2, typeof(IEnumerable<string>));
				objectTranslator.Get(L, 3, out CancellationToken v);
				Task o = File.WriteAllLinesAsync(path, contents, v);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<IEnumerable<string>>(L, 2))
			{
				string path2 = Lua.lua_tostring(L, 1);
				IEnumerable<string> contents2 = (IEnumerable<string>)objectTranslator.GetObject(L, 2, typeof(IEnumerable<string>));
				Task o2 = File.WriteAllLinesAsync(path2, contents2);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 4 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<IEnumerable<string>>(L, 2) && objectTranslator.Assignable<Encoding>(L, 3) && objectTranslator.Assignable<CancellationToken>(L, 4))
			{
				string path3 = Lua.lua_tostring(L, 1);
				IEnumerable<string> contents3 = (IEnumerable<string>)objectTranslator.GetObject(L, 2, typeof(IEnumerable<string>));
				Encoding encoding = (Encoding)objectTranslator.GetObject(L, 3, typeof(Encoding));
				objectTranslator.Get(L, 4, out CancellationToken v2);
				Task o3 = File.WriteAllLinesAsync(path3, contents3, encoding, v2);
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<IEnumerable<string>>(L, 2) && objectTranslator.Assignable<Encoding>(L, 3))
			{
				string path4 = Lua.lua_tostring(L, 1);
				IEnumerable<string> contents4 = (IEnumerable<string>)objectTranslator.GetObject(L, 2, typeof(IEnumerable<string>));
				Encoding encoding2 = (Encoding)objectTranslator.GetObject(L, 3, typeof(Encoding));
				Task o4 = File.WriteAllLinesAsync(path4, contents4, encoding2);
				objectTranslator.Push(L, o4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.IO.File.WriteAllLinesAsync!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AppendAllTextAsync_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<CancellationToken>(L, 3))
			{
				string path = Lua.lua_tostring(L, 1);
				string contents = Lua.lua_tostring(L, 2);
				objectTranslator.Get(L, 3, out CancellationToken v);
				Task o = File.AppendAllTextAsync(path, contents, v);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string path2 = Lua.lua_tostring(L, 1);
				string contents2 = Lua.lua_tostring(L, 2);
				Task o2 = File.AppendAllTextAsync(path2, contents2);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 4 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Encoding>(L, 3) && objectTranslator.Assignable<CancellationToken>(L, 4))
			{
				string path3 = Lua.lua_tostring(L, 1);
				string contents3 = Lua.lua_tostring(L, 2);
				Encoding encoding = (Encoding)objectTranslator.GetObject(L, 3, typeof(Encoding));
				objectTranslator.Get(L, 4, out CancellationToken v2);
				Task o3 = File.AppendAllTextAsync(path3, contents3, encoding, v2);
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Encoding>(L, 3))
			{
				string path4 = Lua.lua_tostring(L, 1);
				string contents4 = Lua.lua_tostring(L, 2);
				Encoding encoding2 = (Encoding)objectTranslator.GetObject(L, 3, typeof(Encoding));
				Task o4 = File.AppendAllTextAsync(path4, contents4, encoding2);
				objectTranslator.Push(L, o4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.IO.File.AppendAllTextAsync!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AppendAllLinesAsync_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<IEnumerable<string>>(L, 2) && objectTranslator.Assignable<CancellationToken>(L, 3))
			{
				string path = Lua.lua_tostring(L, 1);
				IEnumerable<string> contents = (IEnumerable<string>)objectTranslator.GetObject(L, 2, typeof(IEnumerable<string>));
				objectTranslator.Get(L, 3, out CancellationToken v);
				Task o = File.AppendAllLinesAsync(path, contents, v);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<IEnumerable<string>>(L, 2))
			{
				string path2 = Lua.lua_tostring(L, 1);
				IEnumerable<string> contents2 = (IEnumerable<string>)objectTranslator.GetObject(L, 2, typeof(IEnumerable<string>));
				Task o2 = File.AppendAllLinesAsync(path2, contents2);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 4 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<IEnumerable<string>>(L, 2) && objectTranslator.Assignable<Encoding>(L, 3) && objectTranslator.Assignable<CancellationToken>(L, 4))
			{
				string path3 = Lua.lua_tostring(L, 1);
				IEnumerable<string> contents3 = (IEnumerable<string>)objectTranslator.GetObject(L, 2, typeof(IEnumerable<string>));
				Encoding encoding = (Encoding)objectTranslator.GetObject(L, 3, typeof(Encoding));
				objectTranslator.Get(L, 4, out CancellationToken v2);
				Task o3 = File.AppendAllLinesAsync(path3, contents3, encoding, v2);
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<IEnumerable<string>>(L, 2) && objectTranslator.Assignable<Encoding>(L, 3))
			{
				string path4 = Lua.lua_tostring(L, 1);
				IEnumerable<string> contents4 = (IEnumerable<string>)objectTranslator.GetObject(L, 2, typeof(IEnumerable<string>));
				Encoding encoding2 = (Encoding)objectTranslator.GetObject(L, 3, typeof(Encoding));
				Task o4 = File.AppendAllLinesAsync(path4, contents4, encoding2);
				objectTranslator.Push(L, o4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.IO.File.AppendAllLinesAsync!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAccessControl_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				FileSecurity accessControl = File.GetAccessControl(Lua.lua_tostring(L, 1));
				objectTranslator.Push(L, accessControl);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<AccessControlSections>(L, 2))
			{
				string path = Lua.lua_tostring(L, 1);
				objectTranslator.Get(L, 2, out AccessControlSections v);
				FileSecurity accessControl2 = File.GetAccessControl(path, v);
				objectTranslator.Push(L, accessControl2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.IO.File.GetAccessControl!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAccessControl_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string path = Lua.lua_tostring(L, 1);
			FileSecurity fileSecurity = (FileSecurity)objectTranslator.GetObject(L, 2, typeof(FileSecurity));
			File.SetAccessControl(path, fileSecurity);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
