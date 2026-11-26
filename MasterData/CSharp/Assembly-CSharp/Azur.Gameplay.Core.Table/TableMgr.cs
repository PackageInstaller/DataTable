using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Azur.Core.Collection;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.I18NManager;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;
using XLua;
using YooAsset;

namespace Azur.Gameplay.Core.Table;

public class TableMgr : Singleton<TableMgr>
{
	private IMMapViewStream m_MMaptream;

	private Dictionary<string, Dictionary<string, int>> m_MMapTablePos;

	private Dictionary<string, TDLangCommonTable> m_LangTables = new Dictionary<string, TDLangCommonTable>();

	private MultiTableData m_tableData;

	private bool m_tableLoadReady;

	private static Dictionary<string, IDataStreamReader> m_TableCacheDict = new Dictionary<string, IDataStreamReader>(1000);

	private static Dictionary<string, IDataStreamReader> m_LangTableCacheDict = new Dictionary<string, IDataStreamReader>(1000);

	private VStringModule m_VSModule;

	private const bool m_ForbidAutoGC = false;

	private const int CACHE_EXIST_DURATION = 1200;

	private CacheDictionary<VString, Dictionary<int, int>> m_IntIntDict = new CacheDictionary<VString, Dictionary<int, int>>("TableMgr_IntIntDict", 140, 1200f);

	private Dictionary<VString, Dictionary<int, float>> m_IntFloatDict = new Dictionary<VString, Dictionary<int, float>>();

	private Dictionary<VString, Dictionary<float, int>> m_FloatIntDict = new Dictionary<VString, Dictionary<float, int>>();

	private Dictionary<VString, Dictionary<string, float>> m_StrFloatDict = new Dictionary<VString, Dictionary<string, float>>();

	private Dictionary<VString, Dictionary<string, string>> m_StrStrDict = new Dictionary<VString, Dictionary<string, string>>();

	private Dictionary<VString, Dictionary<string, int>> m_StrIntDict = new Dictionary<VString, Dictionary<string, int>>();

	private Dictionary<VString, Dictionary<string, bool>> m_StrBoolDict = new Dictionary<VString, Dictionary<string, bool>>();

	private CacheDictionary<VString, string[]> m_StrArrayDict = new CacheDictionary<VString, string[]>("TableMgr_StrArrayDict", 1300, 1200f);

	private Dictionary<VString, List<List<int>>> m_ListListIntDict = new Dictionary<VString, List<List<int>>>();

	private Dictionary<VString, List<List<float>>> m_ListListFloatDict = new Dictionary<VString, List<List<float>>>();

	private CacheDictionary<VString, List<List<string>>> m_ListListStrDict = new CacheDictionary<VString, List<List<string>>>("TableMgr_ListListStrDict", 110, 1200f);

	private CacheDictionary<VString, List<int>> m_ListIntDict = new CacheDictionary<VString, List<int>>("TableMgr_ListIntDict", 520, 1200f);

	private CacheDictionary<VString, List<float>> m_ListFloatDict = new CacheDictionary<VString, List<float>>("TableMgr_ListFloatDict", 6800, 1200f);

	private Dictionary<VString, List<string>> m_ListStrDict = new Dictionary<VString, List<string>>();

	private Dictionary<VString, Dictionary<int, List<AttScale>>> m_AttrScaleDict = new Dictionary<VString, Dictionary<int, List<AttScale>>>();

	private Dictionary<(int, int), int> m_DungeonGroupAndOrder2IdDict = new Dictionary<(int, int), int>();

	private Dictionary<VString, object> m_EnumDict = new Dictionary<VString, object>();

	private Dictionary<string, Dictionary<VString, LangString>> m_LangStrDict = new Dictionary<string, Dictionary<VString, LangString>>();

	private Dictionary<string, Dictionary<VString, List<LangString>>> m_ListLangStrDict = new Dictionary<string, Dictionary<VString, List<LangString>>>();

	private Dictionary<VString, List<Vector3>> m_ListWorldPathNodeVector3Dict = new Dictionary<VString, List<Vector3>>();

	private Dictionary<int, Dictionary<int, List<AttScale>>> m_IntAttrScaleDict = new Dictionary<int, Dictionary<int, List<AttScale>>>();

	private Dictionary<VString, int> m_IntDict = new Dictionary<VString, int>();

	private Dictionary<VString, float> m_FloatDict = new Dictionary<VString, float>();

	private Dictionary<VString, bool> m_BoolDict = new Dictionary<VString, bool>();

	private Dictionary<VString, Vector2> m_Vec2Dict = new Dictionary<VString, Vector2>();

	private Dictionary<VString, Vector3> m_Vec3Dict = new Dictionary<VString, Vector3>();

	private Dictionary<VString, List<System.Collections.Generic.KeyValuePair<string, System.Collections.Generic.KeyValuePair<string, int>>>> m_ListStrIntDict = new Dictionary<VString, List<System.Collections.Generic.KeyValuePair<string, System.Collections.Generic.KeyValuePair<string, int>>>>();

	private Dictionary<VString, object> m_ObjDict = new Dictionary<VString, object>();

	private Dictionary<int, Dictionary<int, object>> m_RowOffsetObjDict = new Dictionary<int, Dictionary<int, object>>();

	public static bool MMapValid
	{
		get
		{
			if (TableConfig.UseMMap)
			{
				return Singleton<TableMgr>.p_instance?.m_MMaptream != null;
			}
			return false;
		}
	}

	public static IMMapViewStream mmapStream => Singleton<TableMgr>.p_instance?.GetMMapStream();

	[BlackList]
	public static VStringModule vsModule
	{
		get
		{
			if (Singleton<TableMgr>.p_instance == null)
			{
				return null;
			}
			if (Singleton<TableMgr>.p_instance.m_VSModule == null)
			{
				Singleton<TableMgr>.p_instance.m_VSModule = VStringCenter.GetVStringModule("TableConfig");
			}
			return Singleton<TableMgr>.p_instance.m_VSModule;
		}
	}

	private IMMapViewStream GetMMapStream()
	{
		if (m_MMaptream != null)
		{
			return m_MMaptream;
		}
		string text = "Config/NewTableMMap/table_data.bytes";
		if (Define.projectType == EProjectType.Bundle)
		{
			if (!AzurAssets.CheckRawLocationValid(text))
			{
				MJLog.LogError("can not find mmapPath = {0}", text);
				return null;
			}
			RawFileHandle rawFileHandle = AzurAssets.LoadRawFileSync(text);
			if (rawFileHandle.Status != EOperationStatus.Succeed)
			{
				MJLog.LogError("load mmapPath = {0} failed", text);
				return null;
			}
			text = rawFileHandle.GetRawFilePath();
			rawFileHandle.Release();
		}
		else
		{
			text = "Assets/ResourcesAssets/" + text;
		}
		try
		{
			m_MMapTablePos = new Dictionary<string, Dictionary<string, int>>();
			m_MMaptream = MemoryMapHelper.CreateViewStream(text);
			m_MMaptream.BeginRead();
		}
		catch (Exception arg)
		{
			MJLog.LogError("GetMMapStream error :{0}", arg, ELogModule.Config);
			if (m_MMaptream != null)
			{
				m_MMaptream.EndRead();
			}
			return null;
		}
		m_MMapTablePos.set_Item("", new Dictionary<string, int>());
		int num = m_MMaptream.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			string key = m_MMaptream.ReadString();
			int value = m_MMaptream.ReadInt32();
			m_MMapTablePos.get_Item("").set_Item(key, value);
		}
		int num2 = m_MMaptream.ReadInt32();
		for (int j = 0; j < num2; j++)
		{
			string key2 = m_MMaptream.ReadString();
			m_MMapTablePos.set_Item(key2, new Dictionary<string, int>());
			int num3 = m_MMaptream.ReadInt32();
			for (int k = 0; k < num3; k++)
			{
				string key3 = m_MMaptream.ReadString();
				int value2 = m_MMaptream.ReadInt32();
				m_MMapTablePos.get_Item(key2).set_Item(key3, value2);
			}
		}
		return m_MMaptream;
	}

	public static int GetTableOffset(string tableName, string lang = "")
	{
		if (Singleton<TableMgr>.p_instance == null)
		{
			return 0;
		}
		if (lang == null)
		{
			lang = "";
		}
		if (Singleton<TableMgr>.p_instance.m_MMapTablePos.TryGetValue(lang, out var value) && value.TryGetValue(tableName, out var value2))
		{
			return value2;
		}
		return 0;
	}

	public static void GetStreamReader(string tableName, string lang, out IDataStreamReader reader, out bool isLoad)
	{
		GetReader(tableName, lang, out reader, out isLoad);
	}

	public static void GetStreamReader(TDTableMetaData metaData, string tableName, string lang, out IDataStreamReader reader, bool forceRead = false)
	{
		GetReader(tableName, lang, out reader, out var isLoad);
		if (isLoad | forceRead)
		{
			if (reader == null)
			{
				MJLog.LogError("[TABLE_MGR]未找到配置表:{0}", metaData.tableName, ELogModule.Config);
			}
			metaData.onPreParse();
			metaData.onParse(reader);
		}
	}

	public static void ClearAll()
	{
		if (Singleton<TableMgr>.p_instance != null)
		{
			Singleton<TableMgr>.p_instance.InternalClearAll();
			Singleton<TableMgr>.p_instance.ClearAllCacheDicts();
		}
	}

	private static void GetReader(string tableName, string lang, out IDataStreamReader reader, out bool isLoad)
	{
		isLoad = false;
		reader = null;
		Dictionary<string, IDataStreamReader> dictionary = (string.IsNullOrEmpty(lang) ? m_TableCacheDict : m_LangTableCacheDict);
		if (!dictionary.TryGetValue(tableName, out reader))
		{
			reader = TableHelper.CreateDataStreamReader(tableName, lang);
			dictionary.set_Item(tableName, reader);
			isLoad = true;
		}
	}

	public override void Initialize(Options options = null)
	{
		base.Initialize(options);
	}

	private void GetCacheDictParam(out int maxCount, out int unuseTime)
	{
		DeviceGradeHelper.IsLowMemoryDevice();
		maxCount = 1000;
		unuseTime = 1200;
	}

	private void InternalClearAll()
	{
		m_TableCacheDict.Clear();
		m_LangTableCacheDict.Clear();
		m_LangTables.Clear();
		if (m_MMaptream != null)
		{
			m_MMaptream.EndRead();
			m_MMaptream.Dispose();
			m_MMaptream = null;
		}
		m_MMapTablePos?.Clear();
		m_MMapTablePos = null;
		if (m_VSModule != null)
		{
			m_VSModule = null;
		}
		TDBaseTable<TDWorldmapTable, TDWorldmap, int>.GetInstance().Clear();
		m_tableLoadReady = false;
	}

	public override void Dispose()
	{
		base.Dispose();
		InternalClearAll();
	}

	public void ClearAllLang()
	{
		m_LangTables.Clear();
	}

	public static bool TableLoadReady()
	{
		if (Singleton<TableMgr>.p_instance == null)
		{
			return false;
		}
		return Singleton<TableMgr>.p_instance.m_tableLoadReady;
	}

	public static string GetLangValue(string group, long key)
	{
		if (Singleton<TableMgr>.p_instance == null)
		{
			return string.Empty;
		}
		return Singleton<TableMgr>.p_instance.InternalGetLangValue(group, key);
	}

	public static string ProcessKoreanText(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return input;
		}
		input = new Regex("(.)\\|hpp\\(([^,]+),\\s*([^)]+)\\)").Replace(input, (Match match) =>
		{
			char c = match.Groups.get_Item(1).Value.get_Chars(0);
			string value = match.Groups.get_Item(2).Value;
			string value2 = match.Groups.get_Item(3).Value;
			bool flag = HasFinalConsonant(c.ToString());
			value = c + value;
			value2 = c + value2;
			return (!flag) ? value2 : value;
		});
		input = new Regex("(.)\\|shpp\\(([^,]+),\\s*([^)]+)\\)").Replace(input, (Match match) =>
		{
			char c = match.Groups.get_Item(1).Value.get_Chars(0);
			string value = match.Groups.get_Item(2).Value;
			string value2 = match.Groups.get_Item(3).Value;
			bool flag = HasSpecialFinalConsonant(c.ToString());
			value = c + value;
			value2 = c + value2;
			return (!flag) ? value2 : value;
		});
		return input;
	}

	private static bool HasFinalConsonant(string word)
	{
		return (word.get_Chars(word.Length - 1) - 44032) % 28 != 0;
	}

	private static bool HasSpecialFinalConsonant(string word)
	{
		int num = (word.get_Chars(word.Length - 1) - 44032) % 28;
		if (num != 0)
		{
			return num != 8;
		}
		return false;
	}

	public string InternalGetLangValue(string group, long key)
	{
		if (string.IsNullOrEmpty(group))
		{
			return string.Empty;
		}
		if (!m_LangTables.TryGetValue(group, out var value))
		{
			TryLoadLangTable(group);
			m_LangTables.TryGetValue(group, out var value2);
			if (value2.TryGetValue(key, out var value3))
			{
				return value3;
			}
			return string.Empty;
		}
		if (!value.TryGetValue(key, out var value4))
		{
			return key.ToString();
		}
		return value4;
	}

	public void LoadPreloadTable()
	{
		m_LangTables.Clear();
		LoadTable(TableConfig.preLoadTableArray);
	}

	public void LoadTable()
	{
		m_tableLoadReady = false;
		LoadTable(TableConfig.delayLoadTableArray);
		m_tableLoadReady = true;
	}

	private void LoadTable(TDTableMetaData[] datas)
	{
		if (datas == null)
		{
			return;
		}
		for (int i = 0; i < datas.Length; i++)
		{
			try
			{
				LoadTableToAsset(datas[i]);
			}
			catch (Exception arg)
			{
				MJLog.LogError("ExcuteOnParse error {0} {1}", datas[i].tableName, arg);
			}
		}
	}

	private void LoadTableToAsset(TDTableMetaData metaData)
	{
		IDataStreamReader dataStreamReader = null;
		bool flag = false;
		flag = true;
		if (flag)
		{
			dataStreamReader = TableHelper.CreateDataStreamReader(metaData.tableName);
			m_TableCacheDict.set_Item(metaData.tableName, dataStreamReader);
			if (dataStreamReader != null)
			{
				metaData.onPreParse();
				metaData.onParse(dataStreamReader);
			}
		}
		TryLoadLangTable(metaData.tableName, flag);
	}

	private void TryLoadLangTable(string tableName, bool parseTable = false)
	{
		if (string.IsNullOrEmpty(tableName))
		{
			return;
		}
		TDLangCommonTable tDLangCommonTable = new TDLangCommonTable();
		tDLangCommonTable.customTableName = tableName;
		string lang = I18NConst.LanguageEnum2Tag.get_Item(I18NManager.CurLanguage);
		tDLangCommonTable.Init();
		if (parseTable)
		{
			IDataStreamReader dataStreamReader = TableHelper.CreateDataStreamReader(tableName, lang);
			m_LangTableCacheDict.set_Item(tableName, dataStreamReader);
			if (dataStreamReader != null)
			{
				tDLangCommonTable.StartRead(dataStreamReader);
			}
		}
		m_LangTables.set_Item(tableName, tDLangCommonTable);
	}

	public void SyncReadEditor(TDTableMetaData metaData)
	{
		m_tableLoadReady = false;
		metaData.onPreParse();
		IDataStreamReader dataStreamReader = TableHelper.CreateDataStreamReader(metaData.tableName);
		if (dataStreamReader != null)
		{
			metaData.onParse(dataStreamReader);
		}
		m_tableLoadReady = true;
	}

	public void ReloadLangTables()
	{
		m_LangTables.Clear();
	}

	public static bool CheckLangTableLoaded(string tableName, bool isLoad = false)
	{
		return true;
	}

	public TDLangCommon GetLangString(string group, string key)
	{
		long key2 = long.Parse(key);
		if (m_LangTables.TryGetValue(group, out var value))
		{
			return value.GetLangData(key2);
		}
		TryLoadLangTable(group);
		if (m_LangTables.TryGetValue(group, out value))
		{
			return value.GetLangData(key2);
		}
		return default;
	}

	public static void TestReadEditor(TDTableMetaData metaData)
	{
		if (Singleton<TableMgr>.p_instance == null)
		{
			Singleton<TableMgr>.GetInstance();
		}
		Singleton<TableMgr>.p_instance.SyncReadEditor(metaData);
	}

	private void ClearAllCacheDicts()
	{
		m_IntIntDict.Clear();
		m_IntFloatDict.Clear();
		m_FloatIntDict.Clear();
		m_StrFloatDict.Clear();
		m_StrStrDict.Clear();
		m_StrIntDict.Clear();
		m_StrBoolDict.Clear();
		m_StrArrayDict.Clear();
		m_ListListIntDict.Clear();
		m_ListListFloatDict.Clear();
		m_ListListStrDict.Clear();
		m_ListIntDict.Clear();
		m_ListFloatDict.Clear();
		m_ListStrDict.Clear();
		m_AttrScaleDict.Clear();
		m_DungeonGroupAndOrder2IdDict.Clear();
		m_EnumDict.Clear();
		m_LangStrDict.Clear();
		m_ListLangStrDict.Clear();
		m_ListWorldPathNodeVector3Dict.Clear();
		m_IntAttrScaleDict.Clear();
		m_IntDict.Clear();
		m_FloatDict.Clear();
		m_BoolDict.Clear();
		m_Vec2Dict.Clear();
		m_Vec3Dict.Clear();
		m_ListStrIntDict.Clear();
		m_ObjDict.Clear();
		m_RowOffsetObjDict.Clear();
	}

	public bool TryGetObj(int rowOffset, int index, out object obj)
	{
		obj = null;
		if (!m_RowOffsetObjDict.TryGetValue(rowOffset, out var value))
		{
			return false;
		}
		if (!value.TryGetValue(index, out obj))
		{
			return false;
		}
		return true;
	}

	public void SetObj(int rowOffset, int index, object obj)
	{
		if (!m_RowOffsetObjDict.TryGetValue(rowOffset, out var value))
		{
			value = new Dictionary<int, object>();
			m_RowOffsetObjDict.set_Item(rowOffset, value);
		}
		if (!value.TryAdd(index, obj))
		{
			MJLog.LogError("[TableMgr]SetObj [{0}] Exist!!", obj, ELogModule.Config);
		}
	}

	public bool TryGetObj(VString key, out object obj)
	{
		return m_ObjDict.TryGetValue(key, out obj);
	}

	public void SetObj(VString key, object obj)
	{
		if (!m_ObjDict.TryAdd(key, obj))
		{
			MJLog.LogError("[TableMgr]SetObj [{0}] Exist!!", obj, ELogModule.Config);
		}
	}

	public List<System.Collections.Generic.KeyValuePair<string, System.Collections.Generic.KeyValuePair<string, int>>> GetListStrIntDict(VString vStr)
	{
		if (!m_ListStrIntDict.TryGetValue(vStr, out var value))
		{
			value = new List<System.Collections.Generic.KeyValuePair<string, System.Collections.Generic.KeyValuePair<string, int>>>();
			List<System.Collections.Generic.KeyValuePair<string, string>> listKT = AzurCollectionPool<List<System.Collections.Generic.KeyValuePair<string, string>>, System.Collections.Generic.KeyValuePair<string, string>>.Get();
			vStr.value?.ToKeyValueList(ref listKT);
			for (int i = 0; i < listKT.Count; i++)
			{
				System.Collections.Generic.KeyValuePair<string, string> keyValuePair = listKT.get_Item(i);
				string value2 = keyValuePair.Value;
				List<string> list = AzurCollectionPool<List<string>, string>.Get();
				value2.ToListString(list);
				if (value2.Length < 2)
				{
					AzurCollectionPool<List<string>, string>.Release(list);
					continue;
				}
				if (!int.TryParse(list.get_Item(1), out var result))
				{
					AzurCollectionPool<List<string>, string>.Release(list);
					continue;
				}
				System.Collections.Generic.KeyValuePair<string, System.Collections.Generic.KeyValuePair<string, int>> item = new System.Collections.Generic.KeyValuePair<string, System.Collections.Generic.KeyValuePair<string, int>>(value: new System.Collections.Generic.KeyValuePair<string, int>(list.get_Item(0), result), key: keyValuePair.Key);
				value.Add(item);
				AzurCollectionPool<List<string>, string>.Release(list);
			}
			AzurCollectionPool<List<System.Collections.Generic.KeyValuePair<string, string>>, System.Collections.Generic.KeyValuePair<string, string>>.Release(listKT);
			m_ListStrIntDict.set_Item(vStr, value);
		}
		return value;
	}

	public int GetInt(VString vStr)
	{
		if (!m_IntDict.TryGetValue(vStr, out var value))
		{
			value = ((vStr.value != null) ? vStr.value.ToInt() : 0);
			m_IntDict.set_Item(vStr, value);
		}
		return value;
	}

	public float GetFloat(VString vStr)
	{
		if (!m_FloatDict.TryGetValue(vStr, out var value))
		{
			value = ((vStr.value == null) ? 0f : vStr.value.ToFloat());
			m_FloatDict.set_Item(vStr, value);
		}
		return value;
	}

	public bool GetBool(VString vStr)
	{
		if (!m_BoolDict.TryGetValue(vStr, out var value))
		{
			value = vStr.value != null && vStr.value.ToBool();
			m_BoolDict.set_Item(vStr, value);
		}
		return value;
	}

	public Vector2 GetVec2(VString vStr)
	{
		if (!m_Vec2Dict.TryGetValue(vStr, out var value))
		{
			value = ((vStr.value == null) ? Vector2.zero : vStr.value.ToVec2());
			m_Vec2Dict.set_Item(vStr, value);
		}
		return value;
	}

	public Vector3 GetVec3(VString vStr)
	{
		if (!m_Vec3Dict.TryGetValue(vStr, out var value))
		{
			value = ((vStr.value == null) ? Vector3.zero : vStr.value.ToVec3());
			m_Vec3Dict.set_Item(vStr, value);
		}
		return value;
	}

	public bool GetAttrScale(int id, out Dictionary<int, List<AttScale>> dict)
	{
		if (m_IntAttrScaleDict.TryGetValue(id, out dict))
		{
			return true;
		}
		return false;
	}

	public void SetAttrScale(int id, Dictionary<int, List<AttScale>> dict)
	{
		m_IntAttrScaleDict.set_Item(id, dict);
	}

	public bool GetDungeonIdByGroupAndOrder(int groupId, int order, out int dungeonId)
	{
		if (m_DungeonGroupAndOrder2IdDict.TryGetValue((groupId, order), out dungeonId))
		{
			return true;
		}
		return false;
	}

	public void SetDungeonIdByGroupAndOrder(int groupId, int order, int dungeonId)
	{
		m_DungeonGroupAndOrder2IdDict.set_Item((groupId, order), dungeonId);
	}

	public Dictionary<int, int> GetIntIntDict(VString vStr)
	{
		if (!m_IntIntDict.TryGetValue(vStr, out var value))
		{
			value = new Dictionary<int, int>();
			vStr.value?.ToDict(ref value);
			m_IntIntDict[vStr] = value;
		}
		return value;
	}

	public Dictionary<int, float> GetIntFloatDict(VString vStr)
	{
		if (!m_IntFloatDict.TryGetValue(vStr, out var value))
		{
			value = new Dictionary<int, float>();
			vStr.value?.ToDict(ref value);
			m_IntFloatDict.set_Item(vStr, value);
		}
		return value;
	}

	public Dictionary<float, int> GetFloatIntDict(VString vStr)
	{
		if (!m_FloatIntDict.TryGetValue(vStr, out var value))
		{
			value = new Dictionary<float, int>();
			vStr.value?.ToDict(ref value);
			m_FloatIntDict.set_Item(vStr, value);
		}
		return value;
	}

	public Dictionary<string, float> GetStrFloatDict(VString vStr)
	{
		if (!m_StrFloatDict.TryGetValue(vStr, out var value))
		{
			value = new Dictionary<string, float>();
			vStr.value?.ToDict(ref value);
			m_StrFloatDict.set_Item(vStr, value);
		}
		return value;
	}

	public Dictionary<string, string> GetStrStrDict(VString vStr)
	{
		if (!m_StrStrDict.TryGetValue(vStr, out var value))
		{
			value = new Dictionary<string, string>();
			vStr.value?.ToDict(ref value);
			m_StrStrDict.set_Item(vStr, value);
		}
		return value;
	}

	public Dictionary<string, int> GetStrIntDict(VString vStr)
	{
		if (!m_StrIntDict.TryGetValue(vStr, out var value))
		{
			value = new Dictionary<string, int>();
			vStr.value?.ToDict(ref value);
			m_StrIntDict.set_Item(vStr, value);
		}
		return value;
	}

	public Dictionary<string, bool> GetStrBoolDict(VString vStr)
	{
		if (!m_StrBoolDict.TryGetValue(vStr, out var value))
		{
			value = new Dictionary<string, bool>();
			vStr.value?.ToDict(ref value);
			m_StrBoolDict.set_Item(vStr, value);
		}
		return value;
	}

	public string[] GetStrArray(VString vStr)
	{
		if (!m_StrArrayDict.TryGetValue(vStr, out var value))
		{
			value = vStr.value?.ToStringArray() ?? Array.Empty<string>();
			m_StrArrayDict[vStr] = value;
		}
		return value;
	}

	public List<int> GetListInt(VString vStr)
	{
		if (!m_ListIntDict.TryGetValue(vStr, out var value))
		{
			value = new List<int>();
			vStr.value?.ToListInt(value);
			m_ListIntDict[vStr] = value;
		}
		return value;
	}

	public List<float> GetListFloat(VString vStr)
	{
		if (!m_ListFloatDict.TryGetValue(vStr, out var value))
		{
			value = new List<float>();
			vStr.value?.ToListFloat(value);
			m_ListFloatDict[vStr] = value;
		}
		return value;
	}

	public List<string> GetListStr(VString vStr)
	{
		if (!m_ListStrDict.TryGetValue(vStr, out var value))
		{
			value = new List<string>();
			string value2 = vStr.value;
			if (value2 != null)
			{
				value2.ToListString(value);
			}
			m_ListStrDict.set_Item(vStr, value);
		}
		return value;
	}

	public List<Vector3> GetWorldPathNodeListVector3(VString vStr)
	{
		if (!m_ListWorldPathNodeVector3Dict.TryGetValue(vStr, out var value))
		{
			value = new List<Vector3>();
			List<List<float>> retList = new List<List<float>>(2);
			vStr.value?.ToListList(ref retList);
			for (int i = 0; i < retList.Count; i++)
			{
				GetXYZ(retList.get_Item(i), out var x, out var y, out var z);
				value.Add(new Vector3(x, y, z));
			}
			m_ListWorldPathNodeVector3Dict.set_Item(vStr, value);
		}
		return value;
	}

	public List<List<int>> GetListListInt(VString vStr)
	{
		if (!m_ListListIntDict.TryGetValue(vStr, out var value))
		{
			value = new List<List<int>>(2);
			vStr.value?.ToListList(ref value);
			m_ListListIntDict.set_Item(vStr, value);
		}
		return value;
	}

	public List<List<float>> GetListListFloat(VString vStr)
	{
		if (!m_ListListFloatDict.TryGetValue(vStr, out var value))
		{
			value = new List<List<float>>(2);
			vStr.value?.ToListList(ref value);
			m_ListListFloatDict.set_Item(vStr, value);
		}
		return value;
	}

	public List<List<string>> GetListListStr(VString vStr)
	{
		if (!m_ListListStrDict.TryGetValue(vStr, out var value))
		{
			value = new List<List<string>>(2);
			vStr.value?.ToListList(ref value);
			m_ListListStrDict[vStr] = value;
		}
		return value;
	}

	public LangString GetLangStr(string group, VString vStr)
	{
		group = TableHelper.GetTableName(group);
		if (!m_LangStrDict.TryGetValue(group, out var value))
		{
			value = new Dictionary<VString, LangString>();
			m_LangStrDict.set_Item(group, value);
		}
		if (!value.TryGetValue(vStr, out var value2))
		{
			value2 = new LangString();
			value2.group = group;
			if (vStr.value == null)
			{
				value2.langKey = 0L;
				MJLog.LogError("GetLangStr::vStr.value is null", ELogModule.Config);
			}
			else
			{
				value2.langKey = long.Parse(vStr.value);
			}
			value.set_Item(vStr, value2);
		}
		return value2;
	}

	public List<LangString> GetListLangStr(string group, VString vStr)
	{
		group = TableHelper.GetTableName(group);
		if (!m_ListLangStrDict.TryGetValue(group, out var value))
		{
			value = new Dictionary<VString, List<LangString>>();
			m_ListLangStrDict.set_Item(group, value);
		}
		if (!value.TryGetValue(vStr, out var value2))
		{
			value2 = new List<LangString>();
			if (vStr.value != null)
			{
				SpanSplitEnumerator enumerator = vStr.value.SplitSpan('|').GetEnumerator();
				while (enumerator.MoveNext())
				{
					ReadOnlySpan<char> current = enumerator.Current;
					LangString langString = new LangString();
					langString.group = group;
					langString.langKey = long.Parse(current);
					value2.Add(langString);
				}
			}
			value.set_Item(vStr, value2);
		}
		return value2;
	}

	public TEnum GetEnum<TEnum>(VString vStr) where TEnum : struct, Enum
	{
		if (!m_EnumDict.TryGetValue(vStr, out var value))
		{
			if (Enum.TryParse<TEnum>(vStr.value, ignoreCase: true, out var result))
			{
				m_EnumDict.set_Item(vStr, (object)result);
				return result;
			}
			TEnum val = default;
			m_EnumDict.set_Item(vStr, (object)val);
			return val;
		}
		return (TEnum)value;
	}

	public Dictionary<int, List<AttScale>> GetAttrScale(int id, VString vStr)
	{
		if (!m_AttrScaleDict.TryGetValue(vStr, out var value))
		{
			List<List<int>> retList = new List<List<int>>(2);
			vStr.value?.ToListList(ref retList);
			value = new Dictionary<int, List<AttScale>>();
			m_AttrScaleDict.set_Item(vStr, value);
			foreach (List<int> item2 in retList)
			{
				if (item2.Count % 2 == 0 || item2.Count < 3)
				{
					MJLog.LogError("[dungeonScene表难度系数配置错误][dungeonId：{0}][enemyGroupId:{1}]", id, item2.get_Item(0), ELogModule.Config);
					continue;
				}
				List<AttScale> list = new List<AttScale>();
				for (int i = 1; i < item2.Count - 1; i += 2)
				{
					AttScale item = new AttScale
					{
						id = item2.get_Item(i),
						scale = item2.get_Item(i + 1)
					};
					list.Add(item);
				}
				value.Add(item2.get_Item(0), list);
			}
		}
		return value;
	}

	public static void GetXYZ(IReadOnlyList<float> list, out float x, out float y, out float z)
	{
		x = 0f;
		y = 0f;
		z = 0f;
		int count = list.Count;
		if (count <= 0)
		{
			return;
		}
		x = list.get_Item(0);
		if (count > 1)
		{
			y = list.get_Item(1);
			if (count > 2)
			{
				z = list.get_Item(2);
			}
		}
	}
}
