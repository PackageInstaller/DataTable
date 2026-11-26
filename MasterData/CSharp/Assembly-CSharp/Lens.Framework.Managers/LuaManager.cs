using System;
using System.IO;
using Azur.Gameplay.Log;
using Lens.Framework.Core;
using Lens.Framework.UI;
using Lens.Tools.RuntimeDebug;
using UnityEngine;
using XLua;
using XLua.LuaDLL;
using YooAsset;

namespace Lens.Framework.Managers;

public class LuaManager : Singleton<LuaManager>
{
	private enum CodeType
	{
		CT_32,
		CT_64
	}

	public class MyOptions : Options
	{
		public Action initializedHandler;
	}

	private LuaEnv luaenv;

	private bool m_isLuaStarted;

	public static bool isUseFastReadConfig = true;

	private static readonly byte[] BOM = new byte[3] { 239, 187, 191 };

	private static readonly string key = "BgIAAACkAABSU0ExAAQAAAEAAQAlKpffOBg29Uk1yr5lngawEc2YBoPL+DyL/a7gfiKjuoTNUWBcdElhrBnc8uCXmmM4KWhTwlXrvROBxgD678OHOdkrFJujh3ZurxJsz7GeAhBSBPzRwsczlj6dI981KKO28iMgEFSqT6ELb4s/zHOA66XlWCEt+ljcaS1xnu4Unw==";

	private const string m_luaTogetherAssetName = "ast_conf";

	private CodeType m_Codetype;

	private const string luaFolderPath = "Lua";

	private const string luaSrcFolderPath = "src";

	private const string luaConfigFolderPath = "config";

	private const string luaLangFolderPath = "lang";

	private MyOptions m_options;

	public override void Initialize(Options options = null)
	{
		Clear();
		InitCodeType();
		m_options = ((options == null) ? new MyOptions() : (options as MyOptions));
		luaenv = new LuaEnv();
		IntPtr l = luaenv.L;
		luaenv.AddBuildin("protobuf.c", Lua.LoadProtoBuf);
		Lua.lua_pushstdcallcfunction(l, XLua.LuaDLL.StaticLuaCallbacks.PrintEx);
		if (LuaRef.xlua_setglobal(l, "print") != 0)
		{
			throw new Exception("call xlua_setglobal print fail!");
		}
		Lua.lua_pushstdcallcfunction(l, XLua.LuaDLL.StaticLuaCallbacks.WarnEx);
		if (LuaRef.xlua_setglobal(l, "warn") != 0)
		{
			throw new Exception("call xlua_setglobal warn fail!");
		}
		Lua.lua_pushstdcallcfunction(l, XLua.LuaDLL.StaticLuaCallbacks.ErrorEx);
		if (LuaRef.xlua_setglobal(l, "error") != 0)
		{
			throw new Exception("call xlua_setglobal error fail!");
		}
		if (Define.projectType == EProjectType.Bundle)
		{
			luaenv.AddLoader(new SignatureLoader(key, delegate(ref string fileName)
			{
				fileName = fileName.Replace('.', '/');
				if (!fileName.EndsWith(".lua"))
				{
					fileName += ".lua";
				}
				return ReadBytesFiles(fileName);
			}));
			m_options.initializedHandler?.Invoke();
		}
		else
		{
			luaenv.AddLoader(delegate(ref string fileName)
			{
				fileName = fileName.Replace('.', '/');
				if (!fileName.EndsWith(".lua"))
				{
					fileName += ".lua";
				}
				return ReadBytesFiles(fileName);
			});
			m_options?.initializedHandler?.Invoke();
		}
		AddCustomCaster();
		UpdateSource.AddUpdateEventHandler(Update, "XLuaRuntime.Tick");
	}

	private void AddCustomCaster()
	{
		luaenv.translator.RegisterCaster<FormatLangString>(FormatLangString.LuaCast);
	}

	public static LuaEnv GetLuaEnv()
	{
		return Singleton<LuaManager>.p_instance?.luaenv;
	}

	public static byte[] ReadBytesFiles(string fileName)
	{
		if (Define.projectType == EProjectType.Editor)
		{
			string path = Path.Combine(Application.dataPath, "../Lua/src", fileName);
			if (!File.Exists(path))
			{
				path = Path.Combine(Application.dataPath, "../Lua/config", Define.region, fileName);
			}
			if (!File.Exists(path))
			{
				path = Path.Combine(Application.dataPath, "../Lua/config/", "chs", fileName);
			}
			if (!File.Exists(path))
			{
				path = Path.Combine(Application.dataPath, "../Lua/configShell", Define.region, fileName);
			}
			if (!File.Exists(path))
			{
				path = Path.Combine(Application.dataPath, "../Lua/configShell", "chs", fileName);
			}
			if (!File.Exists(path))
			{
				path = Path.Combine(Application.dataPath, "../Lua/lang", Define.language, fileName);
			}
			if (!File.Exists(path))
			{
				return null;
			}
			byte[] array = null;
			using FileStream fileStream = File.OpenRead(path);
			long num = fileStream.Length;
			if (fileStream.Length >= 3 && fileStream.ReadByte() == BOM[0] && fileStream.ReadByte() == BOM[1] && fileStream.ReadByte() == BOM[2])
			{
				num -= 3;
			}
			else
			{
				fileStream.Position = 0L;
			}
			int num2 = 0;
			int num3 = (int)num;
			array = new byte[num];
			while (num3 > 0)
			{
				int num4 = fileStream.Read(array, num2, num3);
				if (num4 == 0)
				{
					throw new IOException("Unexpected end of stream");
				}
				num2 += num4;
				num3 -= num4;
			}
			return array;
		}
		string location = ((Singleton<LuaManager>.p_instance.m_Codetype == CodeType.CT_32) ? "Lua/32/src/" : "Lua/64/src/") + fileName + ".bytes";
		byte[] result = null;
		if (!AzurAssets.CheckRawLocationValid(location))
		{
			location = ((Singleton<LuaManager>.p_instance.m_Codetype == CodeType.CT_32) ? "Lua/32/config/" : "Lua/64/config/") + fileName + ".bytes";
			if (!AzurAssets.CheckRawLocationValid(location))
			{
				location = ((Singleton<LuaManager>.p_instance.m_Codetype == CodeType.CT_32) ? "Lua/32/configShell/" : "Lua/64/configShell/") + fileName + ".bytes";
			}
			if (!AzurAssets.CheckRawLocationValid(location))
			{
				location = "Assets/ResourcesLang/" + Define.language + ((Singleton<LuaManager>.p_instance.m_Codetype == CodeType.CT_32) ? "/Lua/32/lang/" : "/Lua/64/lang/") + fileName + ".bytes";
			}
			if (!AzurAssets.CheckRawLocationValid(location))
			{
				return null;
			}
		}
		RawFileHandle rawFileHandle = AzurAssets.LoadRawFileSync(location);
		if (rawFileHandle.Status == EOperationStatus.Succeed)
		{
			result = rawFileHandle.GetRawFileData();
		}
		rawFileHandle.Release();
		return result;
	}

	public static bool IsLuaStarted()
	{
		if (Singleton<LuaManager>.p_instance == null)
		{
			return false;
		}
		return Singleton<LuaManager>.p_instance.m_isLuaStarted;
	}

	public void Start(string main, bool isOpenLuaDebug = false)
	{
		string text = "";
		if (Application.isEditor & isOpenLuaDebug)
		{
			string text2 = Application.dataPath.Remove(Application.dataPath.IndexOf("/Assets", StringComparison.Ordinal)) + "/Lua/tools/EmmyluaDebugDll/emmy_core.dll";
			text = "package.cpath = package.cpath .. ';" + text2 + "' local dbg = require('emmy_core') dbg.tcpConnect('localhost', 9966) ";
		}
		luaenv.DoString(text + "require '" + main + "'");
		m_isLuaStarted = true;
	}

	public override void Update()
	{
		Tick();
	}

	public void Tick()
	{
		luaenv?.Tick();
	}

	public override void Dispose()
	{
		try
		{
			UpdateSource.RemoveUpdateEventHandler(Update);
			Clear();
		}
		catch (Exception ex)
		{
			MJLog.LogException(ex);
		}
		base.Dispose();
	}

	public static object[] DoString(string str)
	{
		return Singleton<LuaManager>.p_instance?.luaenv?.DoString(str);
	}

	public static LuaTable GetTable(string str)
	{
		if (Singleton<LuaManager>.p_instance == null)
		{
			return null;
		}
		return Singleton<LuaManager>.p_instance.luaenv.Global.Get<LuaTable>(str);
	}

	private byte[] CleanUTF8Bom(byte[] bytes)
	{
		if (bytes == null)
		{
			return bytes;
		}
		if (bytes.Length > 3 && bytes[0] == 239 && bytes[1] == 187 && bytes[2] == 191)
		{
			byte[] sourceArray = bytes;
			bytes = new byte[bytes.Length - 3];
			Array.Copy(sourceArray, 3, bytes, 0, bytes.Length);
		}
		return bytes;
	}

	public static void LoadLuaLanguage()
	{
	}

	private void InitCodeType()
	{
		if (IntPtr.Size == 4)
		{
			MJLog.LogError("----------CodeType is 32,the game dose not support 32--------------");
		}
		else
		{
			_ = IntPtr.Size;
			_ = 8;
		}
		m_Codetype = CodeType.CT_64;
	}

	private void Clear()
	{
		if (luaenv != null)
		{
			RuntimeDebugActionHelper.ClearAllCachedActions();
			luaenv.Dispose();
			luaenv = null;
		}
	}

	private static bool GetLuaGlobalObject(string objName, string funcName, out LuaTable obj, out LuaFunction func)
	{
		obj = (string.IsNullOrEmpty(objName) ? null : GetTable(objName));
		if (obj == null)
		{
			Debug.LogError("[LuaManager] Failed to get '" + objName + "'");
			func = null;
			return false;
		}
		if (string.IsNullOrEmpty(funcName))
		{
			func = null;
			return true;
		}
		func = obj.Get<LuaFunction>(funcName);
		if (func == null)
		{
			Debug.LogError("[LuaManager] Failed to get function '" + funcName + "' in '" + objName + "'");
			return false;
		}
		return true;
	}

	public static LuaTable GetConfigTable(string tableName)
	{
		if (!GetLuaGlobalObject("L_Config", "getConfig", out var obj, out var func))
		{
			return null;
		}
		return func.Func<LuaTable, string, LuaTable>(obj, tableName);
	}

	public static T GetConfigData<T>(string tableName, int id, string field, bool isLang = false)
	{
		if (!GetLuaGlobalObject("L_Config", "getConfig", out var obj, out var func))
		{
			return default;
		}
		return func.Func<LuaTable, string, int, string, bool, T>(obj, tableName, id, field, isLang);
	}

	public static void UIOpen(string pageName, LuaTable options = null, Action<bool> callback = null)
	{
		if (GetLuaGlobalObject("L_UI", "open", out var obj, out var func))
		{
			func.Action(obj, pageName, options, callback);
		}
	}

	public static void UIClose(string pageName, LuaTable options = null, Action<bool> callback = null)
	{
		if (GetLuaGlobalObject("L_UI", "close", out var obj, out var func))
		{
			func.Action(obj, pageName, options, callback);
		}
	}

	public static bool CheckUIOpened(string pageName, LuaTable options = null, Action<bool> callback = null)
	{
		if (!GetLuaGlobalObject("L_UI", "checkPageOpen", out var obj, out var func))
		{
			return false;
		}
		return func.Func<LuaTable, string, bool>(obj, pageName);
	}
}
