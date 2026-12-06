using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Framework.Helper;
using GameLogic.GameModules.PlayerModule.DataCache;
using Mono.Data.Sqlite;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class PlayerDataCacheManager : IDisposable
{
	public static readonly int LocalDataVersion = 11;

	private string _cachePath;

	private LocalDBAccess _access = new LocalDBAccess();

	private Dictionary<Type, string> _typeNames = new Dictionary<Type, string>();

	public void Init()
	{
		if (!PlayerPrefs.HasKey("LocalDataVersion") || PlayerPrefs.GetInt("LocalDataVersion") < LocalDataVersion)
		{
			Singleton<PlayerDataCacheManager>.Get().ClearCache();
			PlayerPrefs.SetInt("LocalDataVersion", LocalDataVersion);
		}
		_access.CreateConnection(_cachePath);
	}

	public void Dispose()
	{
		Close();
	}

	public void Close()
	{
		_access.CloseConnection();
		_typeNames.Clear();
	}

	public void ClearCache()
	{
		Close();
		File.Delete(_cachePath);
	}

	public void Save<T>(T row) where T : TableDesc
	{
		string tableName = GetTableName<T>();
		_access.DeleteAll(tableName);
		string empty = string.Empty;
		empty += row.ToSql(tableName);
		if (!string.IsNullOrEmpty(empty))
		{
			try
			{
				_access.ExecuteReader(empty);
			}
			catch
			{
				DropAll<T>();
			}
		}
	}

	public void Save<T>(List<T> rows) where T : TableDesc
	{
		string tableName = GetTableName<T>();
		_access.DeleteAll(tableName);
		string text = string.Empty;
		for (int i = 0; i < rows.Count; i++)
		{
			text += rows.get_Item(i).ToSql(tableName);
		}
		if (!string.IsNullOrEmpty(text))
		{
			_access.ExecuteReader(text);
		}
	}

	public void Append<T>(T row) where T : TableDesc
	{
		string tableName = GetTableName<T>();
		string empty = string.Empty;
		empty += row.ToSql(tableName);
		if (!string.IsNullOrEmpty(empty))
		{
			_access.ExecuteReader(empty);
		}
	}

	public void Append<T>(List<T> rows) where T : TableDesc
	{
		string tableName = GetTableName<T>();
		string text = string.Empty;
		for (int i = 0; i < rows.Count; i++)
		{
			text += rows.get_Item(i).ToSql(tableName);
		}
		if (!string.IsNullOrEmpty(text))
		{
			_access.ExecuteReader(text);
		}
	}

	public void DeleteAll<T>() where T : TableDesc
	{
		string tableName = GetTableName<T>();
		_access.DeleteAll(tableName);
	}

	public void DropAll<T>() where T : TableDesc
	{
		string tableName = GetTableName<T>();
		_access.DropTable(tableName);
		Type typeFromHandle = typeof(T);
		if (_typeNames.ContainsKey(typeFromHandle))
		{
			_typeNames.Remove(typeFromHandle);
		}
	}

	public void Delete<T>(string[] cols, string[] colsvalues) where T : TableDesc
	{
		string tableName = GetTableName<T>();
		_access.Delete(tableName, cols, colsvalues);
	}

	public List<T> Load<T>() where T : TableDesc, new()
	{
		List<T> list = new List<T>();
		string tableName = GetTableName<T>();
		SqliteDataReader sqliteDataReader = _access.ReadAll(tableName);
		while (sqliteDataReader.Read())
		{
			T item = new T();
			item.FromReader(sqliteDataReader);
			list.Add(item);
		}
		return list;
	}

	public void ClearCsvCache()
	{
		DropAll<CSV_Version>();
		DropAll<CSV_Version_shop>();
		DropAll<CSV_Version_shopMall>();
		DropAll<CSV_Version_shopType>();
		DropAll<CSV_Version_systemOpen>();
		DropAll<CSV_Version_dungeonGain>();
		DropAll<CSV_Version_gachaItem>();
		DropAll<CSV_Version_gachaDetail>();
		DropAll<CSV_Version_gachaStage>();
		DropAll<CSV_shop>();
		DropAll<CSV_shopMall>();
		DropAll<CSV_shopType>();
		DropAll<CSV_shopPay>();
		DropAll<CSV_systemOpen>();
		DropAll<CSV_DungeonGain>();
		DropAll<CSV_GachaItemPack>();
		DropAll<CSV_GachaDetail>();
		DropAll<CSV_GachaStage>();
		UnityEngine.Debug.Log("clear csv data cache");
	}

	private PlayerDataCacheManager()
	{
		_cachePath = Application.persistentDataPath + "/vg_local.db";
	}

	private void CheckCreateTable<T>(string tableName) where T : TableDesc
	{
		string sqlQuery = "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='" + tableName + "'";
		if (_access.ExecuteScalar(sqlQuery) == 0)
		{
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			FieldInfo[] fields = typeof(T).GetFields();
			foreach (FieldInfo fieldInfo in fields)
			{
				list2.Add(fieldInfo.GetCustomAttributes<DBTypeDescAttribute>().FirstOrDefault().Name);
				list.Add(fieldInfo.Name);
			}
			_access.CreateTable(tableName, list.ToArray(), list2.ToArray());
		}
	}

	private string GetTableName<T>() where T : TableDesc
	{
		Type typeFromHandle = typeof(T);
		if (!_typeNames.TryGetValue(typeFromHandle, out var value))
		{
			int num = ((typeFromHandle.GetCustomAttribute<GlobalCacheAttribute>() == null) ? Singleton<PlayerManager>.Get().Master.UserID : 0);
			value = $"{typeFromHandle.Name}_{num}";
			_typeNames.set_Item(typeFromHandle, value);
			CheckCreateTable<T>(value);
		}
		return value;
	}
}
