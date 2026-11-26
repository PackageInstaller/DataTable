using System;
using System.Collections.Generic;
using System.IO;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Framework.Core;
using UnityEngine;

namespace Azur.Gameplay.Core.Table;

public class TableHelper
{
	public enum ETableFilePathType
	{
		AssetBundle,
		AssetDatabase,
		LocalFile
	}

	private static ParamReader m_BaseParamReader = new ParamReader();

	private static ParamReader m_BaseParamReader2 = new ParamReader();

	public static Func<IDataStreamReader, int> ReadIntFunc = ReadInt;

	public static Func<IDataStreamReader, float> ReadFloatFunc = ReadFloat;

	public static Func<IDataStreamReader, VString> ReadVStringFunc = ReadVString;

	public static Func<IDataStreamReader, bool> ReadBoolFunc = ReadBool;

	public static Func<IDataStreamReader, Vector2> ReadVec2Func = ReadVec2;

	public static Func<IDataStreamReader, Vector3> ReadVec3Func = ReadVec3;

	public static Func<IDataStreamReader, long> ReadInt64Func = ReadInt64;

	public static string editorBasePath => ".cache/Config/Bytes/";

	public static void PrintTableException(ETableExceptionReason reason, string tableName, string bytesFP = "", string codeFP = "")
	{
		switch (reason)
		{
		case ETableExceptionReason.Version:
			MJLog.LogError("<color=orange>配置表需要更新并重新导出: </color>---------------------------> <color=yellow>[{0}]</color> \n 配置数据版本不匹配", tableName, ELogModule.Config);
			break;
		default:
			MJLog.LogError("配置表：[{0}] 读取失败！未知错误！！", tableName, ELogModule.Config);
			break;
		case ETableExceptionReason.Fingerprint:
			break;
		}
	}

	public static void ToListInt(string value, List<int> resultList)
	{
		value.ToListInt(resultList);
	}

	public static void ToListFloat(string value, List<float> result)
	{
		value.ToListFloat(result);
	}

	public static void ToListString(string value, List<string> result, bool ignoreEmpty = false)
	{
		value.ToListString(result, ignoreEmpty);
	}

	public static string GetTableFilePath(string tableName, string lang)
	{
		if (string.IsNullOrEmpty(lang))
		{
			return GetTableFilePathInEditor(tableName);
		}
		return GetLangTableFilePathInEditor(tableName, lang);
	}

	public static string GetTableFilePathInEditor(string fileName)
	{
		return StringTool.Concat(Path.GetDirectoryName(Application.dataPath), "/", editorBasePath, "Table/", fileName, ".bytes");
	}

	public static string GetLangTableFilePathInEditor(string fileName, string lang = "chs")
	{
		return StringTool.Concat(Path.GetDirectoryName(Application.dataPath), "/", editorBasePath, "Lang/", lang, "/lang_", fileName, ".bytes");
	}

	public static bool IsConfigStringValid(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return false;
		}
		if (value == "-1")
		{
			return false;
		}
		if (value.Equals("null") || value.Equals("Null") || value.Equals("NULL"))
		{
			return false;
		}
		return true;
	}

	public static int ToInt(string value)
	{
		int result = 0;
		int.TryParse(value, out result);
		return result;
	}

	public static bool ToBool(string value)
	{
		bool result = false;
		if (ToInt(value) > 0)
		{
			return true;
		}
		bool.TryParse(value, out result);
		return result;
	}

	public static long ToInt64(string value)
	{
		long result = 0L;
		long.TryParse(value, out result);
		return result;
	}

	public static float ToFloat(string value)
	{
		float result = 0f;
		float.TryParse(value, out result);
		return result;
	}

	public static Vector2 ToVector2(string pos)
	{
		m_BaseParamReader.SetStr(pos);
		float x = m_BaseParamReader.ReadFloat();
		float y = m_BaseParamReader.ReadFloat();
		return new Vector2(x, y);
	}

	public static Vector3 ToVector3(string pos)
	{
		m_BaseParamReader.SetStr(pos);
		float x = m_BaseParamReader.ReadFloat();
		float y = m_BaseParamReader.ReadFloat();
		float z = m_BaseParamReader.ReadFloat();
		return new Vector3(x, y, z);
	}

	public static string GetTableName(string tableName)
	{
		return tableName;
	}

	public static IDataStreamReader CreateDataStreamReader(string tableName, string lang = "")
	{
		try
		{
			if (UseMMap())
			{
				IMMapViewStream mmapStream = TableMgr.mmapStream;
				if (mmapStream != null)
				{
					int tableOffset = TableMgr.GetTableOffset(tableName, lang);
					if (tableOffset == 0)
					{
						return null;
					}
					return new DataStreamReaderXCMMap(mmapStream, tableOffset);
				}
			}
			string tableFilePath = GetTableFilePath(tableName, lang);
			File.Exists(tableFilePath);
			return new DataStreamReaderXCData(File.ReadAllBytes(tableFilePath));
		}
		catch (TableException ex)
		{
			PrintTableException(ex.reason, tableName);
			return null;
		}
		catch (Exception)
		{
			return null;
		}
	}

	public static bool UseMMap()
	{
		bool result = false;
		if (TableConfig.UseMMap && Define.projectType == EProjectType.Bundle)
		{
			string text = "Config/NewTableMMap/table_data.bytes";
			if (AzurAssets.CheckRawLocationValid(text))
			{
				result = true;
			}
			else
			{
				MJLog.LogError("can not find mmapPath = {0}", text, ELogModule.Config);
			}
		}
		return result;
	}

	private static int ReadInt(IDataStreamReader reader)
	{
		return reader.ReadInt();
	}

	private static float ReadFloat(IDataStreamReader reader)
	{
		return reader.ReadFloat();
	}

	private static VString ReadVString(IDataStreamReader reader)
	{
		return reader.ReadVString();
	}

	private static bool ReadBool(IDataStreamReader reader)
	{
		return reader.ReadBool();
	}

	private static Vector2 ReadVec2(IDataStreamReader reader)
	{
		return reader.ReadVector2();
	}

	private static Vector3 ReadVec3(IDataStreamReader reader)
	{
		return reader.ReadVector3();
	}

	private static long ReadInt64(IDataStreamReader reader)
	{
		return reader.ReadInt64();
	}
}
