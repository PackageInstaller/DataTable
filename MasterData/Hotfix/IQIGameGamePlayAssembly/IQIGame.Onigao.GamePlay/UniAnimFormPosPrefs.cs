using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class UniAnimFormPosPrefs
{
	private static UniAnimMain2DPrefsData s_main2DData;

	private static readonly PlayerPreferenceString s_main2DPrefs;

	private static Dictionary<int, UniAnimGirlRecordData> s_girlData;

	private static readonly PlayerPreferenceString s_girlPrefs;

	static UniAnimFormPosPrefs()
	{
		s_main2DData = new UniAnimMain2DPrefsData();
		s_main2DPrefs = new PlayerPreferenceString("Game_UniAnimMain2DDataV2", string.Empty);
		s_girlData = new Dictionary<int, UniAnimGirlRecordData>();
		s_girlPrefs = new PlayerPreferenceString("Game_UniAnimGirlData", string.Empty);
		LoadMain2DData();
		LoadGirlData();
	}

	public static void SaveMain2D(long playerId, int skinId, int resourceId, int formId, float scale, Vector2 pos)
	{
		if (playerId > 0 && skinId > 0 && resourceId > 0)
		{
			if (!s_main2DData.records.TryGetValue(playerId, out var value))
			{
				value = new Dictionary<int, UniAnimMain2DRecordData>();
				s_main2DData.records.Add(playerId, value);
			}
			value.set_Item(skinId, new UniAnimMain2DRecordData
			{
				resourceId = resourceId,
				formId = formId,
				scale = scale,
				posX = pos.x,
				posY = pos.y
			});
			OnMain2DDataChanged();
		}
	}

	public static bool TryLoadMain2D(long playerId, int skinId, out int resourceId, out int formId, out float scale, out Vector2 pos)
	{
		resourceId = 0;
		formId = 0;
		scale = 1f;
		pos = Vector2.zero;
		if (playerId <= 0 || skinId <= 0 || !s_main2DData.records.TryGetValue(playerId, out var value) || !value.TryGetValue(skinId, out var value2) || value2 == null)
		{
			return false;
		}
		resourceId = value2.resourceId;
		formId = value2.formId;
		scale = value2.scale;
		pos = new Vector2(value2.posX, value2.posY);
		return true;
	}

	public static void DiscardMain2D(long playerId, int skinId)
	{
		if (playerId > 0 && skinId > 0 && s_main2DData.records.TryGetValue(playerId, out var value) && value.Remove(skinId))
		{
			if (value.Count == 0)
			{
				s_main2DData.records.Remove(playerId);
			}
			OnMain2DDataChanged();
		}
	}

	public static void SaveGirl(int soulId, int skinId, int formId, float scale, Vector2 pos)
	{
		s_girlData.set_Item(soulId, new UniAnimGirlRecordData
		{
			soulId = soulId,
			skinId = skinId,
			formId = formId,
			scale = scale,
			posX = pos.x,
			posY = pos.y
		});
		OnGirlDataChanged();
	}

	public static bool TryLoadGirl(int soulId, out int skinId, out int formId, out float scale, out Vector2 pos)
	{
		skinId = 0;
		formId = 0;
		scale = 1f;
		pos = Vector2.zero;
		if (!s_girlData.TryGetValue(soulId, out var value) || value == null)
		{
			return false;
		}
		skinId = value.skinId;
		formId = value.formId;
		scale = value.scale;
		pos = new Vector2(value.posX, value.posY);
		return true;
	}

	public static void DiscardGirl(int soulId)
	{
		if (s_girlData.Remove(soulId))
		{
			OnGirlDataChanged();
		}
	}

	private static void LoadMain2DData()
	{
		if (string.IsNullOrEmpty(s_main2DPrefs.Value))
		{
			s_main2DData = new UniAnimMain2DPrefsData();
			return;
		}
		try
		{
			s_main2DData = JsonHelper.DeserializeJson<UniAnimMain2DPrefsData>(s_main2DPrefs.Value) ?? new UniAnimMain2DPrefsData();
			UniAnimMain2DPrefsData uniAnimMain2DPrefsData = s_main2DData;
			if (uniAnimMain2DPrefsData.records == null)
			{
				uniAnimMain2DPrefsData.records = new Dictionary<long, Dictionary<int, UniAnimMain2DRecordData>>();
			}
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
			s_main2DData = new UniAnimMain2DPrefsData();
			OnMain2DDataChanged();
		}
	}

	private static void LoadGirlData()
	{
		if (string.IsNullOrEmpty(s_girlPrefs.Value))
		{
			s_girlData = new Dictionary<int, UniAnimGirlRecordData>();
			return;
		}
		try
		{
			s_girlData = JsonHelper.DeserializeJson<Dictionary<int, UniAnimGirlRecordData>>(s_girlPrefs.Value) ?? new Dictionary<int, UniAnimGirlRecordData>();
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
			s_girlData = new Dictionary<int, UniAnimGirlRecordData>();
			OnGirlDataChanged();
		}
	}

	private static void OnMain2DDataChanged()
	{
		s_main2DPrefs.Value = JsonHelper.SerializeObject(s_main2DData);
	}

	private static void OnGirlDataChanged()
	{
		s_girlPrefs.Value = JsonHelper.SerializeObject(s_girlData);
	}
}
