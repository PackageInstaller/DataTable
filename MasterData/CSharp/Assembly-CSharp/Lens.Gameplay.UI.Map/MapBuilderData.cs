using System;
using System.Collections.Generic;
using System.Text;
using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI.Map;

public class MapBuilderData
{
	public class ReachStatus
	{
		public bool left;

		public bool right;

		public bool up;

		public bool down;

		public bool IsAnyDirectionReached()
		{
			if (!left && !right && !up)
			{
				return down;
			}
			return true;
		}
	}

	public bool isStream;

	public bool forceNotCut;

	public bool isBigMap;

	public int m_areaId;

	public int sceneId;

	public float zRot;

	public Vector2 imgSize = Vector2.zero;

	private float _imgScale = 1f;

	public float minScale = 1f;

	public float maxScale = 1f;

	public float mapDirection;

	public float sliderValue;

	public Vector2 showSize = Vector2.zero;

	public float halfX;

	public float halfY;

	public Vector2 offset = Vector2.zero;

	public float scale;

	public Matrix4x4 w2LMatrix;

	public Matrix4x4 l2WMatrix;

	public Vector2 rectSize = Vector2.zero;

	private Dictionary<int, bool> filterMap;

	private LuaTable _filterLuaTable;

	public int areaId => m_areaId;

	[LuaCallCSharp(GenFlag.No)]
	public float imgScale
	{
		get
		{
			return _imgScale;
		}
		set
		{
			if (value < 0.0001f || float.IsNaN(value) || float.IsInfinity(value))
			{
				_imgScale = Mathf.Max(0.0001f, minScale);
			}
			else
			{
				_imgScale = value;
			}
		}
	}

	public MapBuilderData(int areaId, bool isMini = false)
	{
		ParseArea(areaId, isMini);
		InitFilter();
	}

	public MapBuilderData(int areaId, Vector2 size, bool isMini = false)
	{
		rectSize = size;
		ParseArea(areaId, isMini);
		InitFilter();
	}

	public void setRectSize(Vector2 size)
	{
		rectSize = size;
	}

	public void setShowSize(float width, float height)
	{
		SetShowSize(width, height);
	}

	public void checkResolutionRatio()
	{
		CheckResolutionRatio();
	}

	public Vector2 clampImgPos(Vector2 imgPos)
	{
		return ClampImgPos(imgPos);
	}

	public Vector3 worldToLocal(Vector3 point)
	{
		return WorldToLocal(point);
	}

	public Vector3 localToWorld(Vector3 point)
	{
		return LocalToWorld(point);
	}

	public void setSlider(float value)
	{
		SetSlider(value);
	}

	private void ParseArea(int areaId, bool isMini)
	{
		m_areaId = areaId;
		TDWorldArea data = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(areaId);
		float num = 0f;
		float num2 = 0f;
		Vector2 zero = Vector2.zero;
		if (data != null)
		{
			zero = TDWorldAreaTable.GetMapOffset(data);
			num2 = TDWorldAreaTable.GetSceneToMapScale(data);
			if (isMini)
			{
				num2 = ((rectSize.x == 0f) ? TDWorldAreaTable.GetSceneToMiniMapScale(data) : (rectSize.x / data.sceneSize.get_Item(0)));
			}
			num = data.mapRotation;
			sceneId = data.sceneId;
			maxScale = TDWorldAreaTable.GetMapMaxScale(num2) * data.enterScale;
			minScale = TDWorldAreaTable.GetDefaultScale(data);
			mapDirection = data.northAngle;
			imgScale = minScale;
			offset = zero;
			scale = num2;
			Vector2 mapSizeV = TDWorldAreaTable.GetMapSizeV3(data);
			SetImgSize(mapSizeV);
		}
		else
		{
			zero = new Vector2(100f, 100f);
			num2 = (scale = 4f);
			offset = zero;
			mapDirection = 0f;
			maxScale = TDWorldAreaTable.GetMapMaxScale(num2) * data.enterScale;
			SetImgSize(new Vector2(1600f, 1600f));
		}
		w2LMatrix = Matrix4x4.Scale(new Vector3(num2, 1f, num2)) * Matrix4x4.Rotate(Quaternion.Euler(0f, num, 0f)) * Matrix4x4.Translate(new Vector3(0f - zero.x, 0f, 0f - zero.y));
		l2WMatrix = w2LMatrix.inverse;
		zRot = 0f - num;
		ValidateScaleValues();
	}

	private void ValidateScaleValues()
	{
		if (minScale < 0.0001f || float.IsNaN(minScale) || float.IsInfinity(minScale))
		{
			minScale = 1f;
		}
		if (maxScale < 0.0001f || float.IsNaN(maxScale) || float.IsInfinity(maxScale))
		{
			maxScale = 1f;
		}
		float num = _imgScale;
		if (num < 0.0001f || float.IsNaN(num) || float.IsInfinity(num))
		{
			imgScale = minScale;
		}
		if (maxScale < minScale)
		{
			float num2 = maxScale;
			maxScale = minScale;
			minScale = num2;
		}
	}

	public Vector2 GetImgSize()
	{
		return imgSize * imgScale;
	}

	public void SetShowSize(float width, float height)
	{
		showSize = new Vector2(width, height);
	}

	public void SetImgSize(Vector2 size)
	{
		imgSize = size;
		halfX = size.x * 0.5f;
		halfY = size.y * 0.5f;
	}

	public void SetScale(float min, float max)
	{
		minScale = min;
		maxScale = max;
	}

	public void CheckResolutionRatio()
	{
		float num = halfX * imgScale - showSize.x;
		float num2 = halfY * imgScale - showSize.y;
		if (num < 0f || num2 < 0f)
		{
			float a = ((halfX > 0f) ? (showSize.x / (halfX * imgScale)) : 1f);
			float b = ((halfY > 0f) ? (showSize.y / (halfY * imgScale)) : 1f);
			float num3 = Mathf.Max(a, b);
			minScale *= num3;
			maxScale *= num3;
			SetSlider(0f);
		}
	}

	public void MiniMapCheckMinScale()
	{
		TDWorldArea data = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(m_areaId);
		isBigMap = false;
		isStream = true;
		if (data != null)
		{
			float miniMapInitScale = data.miniMapInitScale;
			if (miniMapInitScale > 0f)
			{
				minScale = miniMapInitScale;
				imgScale = miniMapInitScale;
			}
		}
		ValidateScaleValues();
	}

	public Vector2 ClampImgPos(Vector2 imgPos, ref ReachStatus reachStatus)
	{
		float num = halfX * imgScale - showSize.x;
		float num2 = halfY * imgScale - showSize.y;
		if (num < 0f)
		{
			imgPos.x = 0f;
			if (reachStatus != null)
			{
				reachStatus.left = true;
				reachStatus.right = true;
			}
		}
		else
		{
			imgPos.x = Mathf.Clamp(imgPos.x, 0f - num, num);
			if (reachStatus != null)
			{
				reachStatus.right = Mathf.Abs(imgPos.x + num) < 0.0001f;
				reachStatus.left = Mathf.Abs(imgPos.x - num) < 0.0001f;
			}
		}
		if (num2 < 0f)
		{
			imgPos.y = 0f;
			if (reachStatus != null)
			{
				reachStatus.up = true;
				reachStatus.down = true;
			}
		}
		else
		{
			imgPos.y = Mathf.Clamp(imgPos.y, 0f - num2, num2);
			if (reachStatus != null)
			{
				reachStatus.up = Mathf.Abs(imgPos.y + num2) < 0.0001f;
				reachStatus.down = Mathf.Abs(imgPos.y - num2) < 0.0001f;
			}
		}
		return imgPos;
	}

	public Vector2 ClampImgPos(Vector2 imgPos)
	{
		ReachStatus reachStatus = null;
		return ClampImgPos(imgPos, ref reachStatus);
	}

	public Vector3 WorldToLocal(Vector3 point)
	{
		Vector3 result = w2LMatrix.MultiplyPoint(point);
		result.y = result.z;
		result.z = 0f;
		return result;
	}

	public Vector3 LocalToWorld(Vector3 point)
	{
		return l2WMatrix.MultiplyPoint(new Vector3(point.x, 0f, point.y));
	}

	public void InitFilter()
	{
		filterMap = new Dictionary<int, bool>();
		foreach (KeyValuePair<int, bool> item in StringToDic(GetLocalValue("mapFilterState") ?? ""))
		{
			filterMap.set_Item(item.Key, true);
		}
		LuaEnv luaEnv = LuaManager.GetLuaEnv();
		_filterLuaTable = luaEnv.NewTable();
		foreach (KeyValuePair<int, bool> item2 in filterMap)
		{
			_filterLuaTable.Set(item2.Key, item2.Value);
		}
	}

	public static int GetFilterStorageKey(float filterType)
	{
		int num = (int)filterType;
		if (num == 13 && filterType > (float)num)
		{
			return (int)Math.Round(filterType * 10f);
		}
		return num;
	}

	public static int GetSelfMarkFilterKey(int markId)
	{
		return 130 + markId;
	}

	public bool GetFilterType(int type)
	{
		if (filterMap.TryGetValue(type, out var value))
		{
			return value;
		}
		return false;
	}

	public bool GetFilterType(float filterType)
	{
		return GetFilterType(GetFilterStorageKey(filterType));
	}

	public Dictionary<int, bool> GetFilter()
	{
		return filterMap;
	}

	[LuaCallCSharp(GenFlag.No)]
	public LuaTable getFilter()
	{
		return _filterLuaTable;
	}

	public void SetFilter(int type, bool isOn)
	{
		filterMap.set_Item(type, !isOn);
		Dictionary<int, bool> dictionary = StringToDic(GetLocalValue("mapFilterState") ?? "");
		dictionary.set_Item(type, !isOn);
		SetLocalValue("mapFilterState", DicToString(dictionary));
		if (_filterLuaTable != null)
		{
			_filterLuaTable.Set(type, !isOn);
		}
	}

	public float GetPercent()
	{
		float num = maxScale - minScale;
		return (imgScale - minScale) / num;
	}

	public void SetSlider(float value)
	{
		sliderValue = value;
		imgScale = Mathf.Lerp(minScale, maxScale, sliderValue);
	}

	public static void SetLocalValue(string key, object value)
	{
		long playerId = AzurWorld.playerMgr.myPlayerUnitAdapter.playerId;
		string key2 = $"{playerId}_{key}";
		string value2 = value?.ToString() ?? string.Empty;
		PlayerPrefsUtility.SetString(key2, value2);
		PlayerPrefsUtility.Save();
	}

	public static string GetLocalValue(string key)
	{
		long num = AzurWorld.playerMgr.myPlayerId;
		string key2 = $"{num}_{key}";
		if (PlayerPrefsUtility.HasKey(key2))
		{
			return PlayerPrefsUtility.GetString(key2, string.Empty, forceNoEncrypt: true);
		}
		return null;
	}

	public static Dictionary<int, bool> StringToDic(string str)
	{
		Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
		if (string.IsNullOrEmpty(str))
		{
			return dictionary;
		}
		string[] array = str.Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			if (int.TryParse(array[i], out var result))
			{
				dictionary.set_Item(result, true);
			}
		}
		return dictionary;
	}

	public static string DicToString(Dictionary<int, bool> dic)
	{
		if (dic == null || dic.Count == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		foreach (KeyValuePair<int, bool> item in dic)
		{
			if (item.Value)
			{
				if (!flag)
				{
					stringBuilder.Append(';');
				}
				stringBuilder.Append(item.Key);
				flag = false;
			}
		}
		return stringBuilder.ToString();
	}
}
