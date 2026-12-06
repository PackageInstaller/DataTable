using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MapWeather : IUndo
{
	private GameObject _weatherEff;

	private BaseBattleFieldSkill _curWeatherSkill;

	private Transform _parentTs;

	private List<WeatherData> _weatherDatas;

	private List<MapWeatherTrigger> _weatherTrigger;

	private Weather _baseWeather;

	private Weather _curWeather;

	private int _curActiveIndex = -1;

	private List<BaseSkillCtrl> _skillList = new List<BaseSkillCtrl>();

	private const int WEATHER_PREFIX = 50;

	private const int CLIMATE_PREFIX = 51;

	private const int BATTLETIME_PREFIX = 52;

	private const int TERRAIN_PREFIX = 53;

	private List<Dictionary<string, object>> _record = new List<Dictionary<string, object>>();

	public Weather curWeather
	{
		[CompilerGenerated]
		get
		{
			return _curWeather;
		}
	}

	public void Init(Transform ts, Weather weather, List<WeatherData> weatherDatas, MapData mapData)
	{
		UndoCtrl.inst.Add(this);
		_parentTs = ts;
		_baseWeather = weather;
		_weatherDatas = weatherDatas;
		_weatherTrigger = new List<MapWeatherTrigger>();
		for (int i = 0; i < _weatherDatas.Count; i++)
		{
			_weatherTrigger.Add(new MapWeatherTrigger(_weatherDatas.get_Item(i)));
		}
		PerformData battleData = BattleDataPool.Inst.GetBattleData<PerformData>();
		LoadWeatherAffect(battleData, weather);
		AkBankManager.LoadBank("Weather", decodeBank: false, saveDecodedBank: false);
		IReadOnlyList<BattlePerformData> performList = battleData.GetPerformList();
		if (performList.Count > 0)
		{
			for (int j = 0; j < performList.Count; j++)
			{
				BattlePerformData battlePerformData = performList.get_Item(j);
				battlePerformData.OnPerform();
			}
		}
		battleData.Clear();
		BattleDataPool.Inst.ClearBattleData(battleData);
		if (_weatherDatas.Count > 0)
		{
			BattleEventSystem.Inst.AddEventListener(0, OnBattleRound, this);
			BattleEventSystem.Inst.AddEventListener(21, OnRoundEnd, this);
		}
		LoadBattleTimeAffect(mapData.battleTime);
		LoadClimateAffect(mapData.climate);
	}

	public void Destroy()
	{
		UnityEngine.Object.Destroy(_weatherEff);
		if (_weatherDatas.Count > 0)
		{
			BattleEventSystem.Inst.RemoveEventListener(0, OnBattleRound, this);
			BattleEventSystem.Inst.RemoveEventListener(21, OnRoundEnd, this);
		}
		PerformData battleData = BattleDataPool.Inst.GetBattleData<PerformData>();
		for (int i = 0; i < _skillList.Count; i++)
		{
			_skillList.get_Item(i).End(battleData);
		}
		IReadOnlyList<BattlePerformData> performList = battleData.GetPerformList();
		if (performList.Count > 0)
		{
			for (int j = 0; j < performList.Count; j++)
			{
				BattlePerformData battlePerformData = performList.get_Item(j);
				battlePerformData.OnPerform();
			}
		}
		battleData.Clear();
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	private void CreateWeatherEffect(Transform ts, Weather weather)
	{
		string weatherEffPath = GetWeatherEffPath(weather);
		if (weatherEffPath != null)
		{
			if (weather == Weather.Sandstorms)
			{
				GameAudioManger.Inst.PlayAudioByName("w_sandstorm_Play");
			}
			_weatherEff = UnityEngine.Object.Instantiate(WMResources.Load<GameObject>(weatherEffPath));
			Common.SetParent(_weatherEff.transform, GameCamera.inst.transform);
		}
	}

	private void OnBattleRound(int id, IParam param)
	{
		BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
		int currentRound = battleRoundEvtParam.currentRound;
		List<int> list = new List<int>();
		for (int i = 0; i < _weatherTrigger.Count; i++)
		{
			if (_weatherTrigger.get_Item(i).RoundBegin())
			{
				list.Add(i);
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		int num = -1;
		for (int j = 0; j < list.Count; j++)
		{
			int priority = _weatherDatas.get_Item(list.get_Item(j)).priority;
			if (num < priority)
			{
				num = priority;
				_curActiveIndex = j;
			}
		}
		LoadWeatherAffect(battleRoundEvtParam.PerformData, _weatherDatas.get_Item(_curActiveIndex).weatherType);
	}

	private void OnRoundEnd(int id, IParam param)
	{
		RoundEndParam roundEndParam = param as RoundEndParam;
		List<int> list = new List<int>();
		for (int i = 0; i < _weatherTrigger.Count; i++)
		{
			if (_weatherTrigger.get_Item(i).RoundEnd())
			{
				list.Add(i);
			}
		}
		if (list.Contains(_curActiveIndex))
		{
			_curActiveIndex = -1;
			LoadWeatherAffect(roundEndParam.PerformData, _baseWeather);
		}
	}

	private void CancelWeather(PerformData performData)
	{
		if (_curWeather == Weather.Sandstorms)
		{
			GameAudioManger.Inst.PlayAudioByName("w_sandstorm_Stop");
		}
		if (_curWeatherSkill != null)
		{
			_curWeatherSkill.End(performData);
			_curWeatherSkill = null;
		}
		if ((bool)_weatherEff)
		{
			UnityEngine.Object.Destroy(_weatherEff);
		}
	}

	private void LoadWeatherAffect(PerformData performData, Weather weather)
	{
		CancelWeather(performData);
		_curWeather = weather;
		CreateWeatherEffect(_parentTs, weather);
		LoadWeatherSkillAffect(performData, weather);
	}

	private void LoadWeatherSkillAffect(PerformData performData, Weather weather)
	{
		if (weather != Weather.None && weather != Weather.Sun && weather != Weather.Rain && weather != Weather.RainAndThunder && weather != Weather.Snow)
		{
			_curWeatherSkill = LoadBaseBattleFieldSkill((int)weather, 50);
			if (RoundManager.inst.CurRound != 0)
			{
				_curWeatherSkill.ForceStart(performData);
			}
		}
	}

	private void LoadClimateAffect(Climate climate)
	{
		if (climate != Climate.Temperate)
		{
			BattleFieldSkill_Climate battleFieldSkill_Climate = Activator.CreateInstance(Type.GetType("BattleFieldSkill_Climate")) as BattleFieldSkill_Climate;
			SkillInfo skillInfo = GetSkillInfo((int)climate, 51);
			battleFieldSkill_Climate.Start(skillInfo);
			_skillList.Add(battleFieldSkill_Climate);
		}
	}

	private void LoadBattleTimeAffect(BattleTime battleTime)
	{
		if (battleTime != BattleTime.Daytime && battleTime != BattleTime.Nighttime)
		{
			BaseBattleFieldSkill item = LoadBaseBattleFieldSkill((int)battleTime, 52);
			_skillList.Add(item);
		}
	}

	private void LoadTerrainAffect(Terrain terrain)
	{
	}

	private string GetWeatherEffPath(Weather weather)
	{
		string text = "Effect/BattleFieldEffect/scene_weather_";
		return weather switch
		{
			Weather.Sun => text += "sun.prefab", 
			Weather.Rain => text += "rain.prefab", 
			Weather.RainAndThunder => text += "storm.prefab", 
			Weather.Snow => text += "snow.prefab", 
			Weather.Snowstorm => text += "snowstorm.prefab", 
			Weather.Sandstorms => text += "sandstorms.prefab", 
			_ => null, 
		};
	}

	private SkillInfo GetSkillInfo(int id, int prefix)
	{
		return SkillInfoManager.inst.GetSkillInfo(SkillMode.Weather, prefix * 1000 + id, 0);
	}

	private BaseBattleFieldSkill LoadBaseBattleFieldSkill(int id, int prefix)
	{
		BaseBattleFieldSkill baseBattleFieldSkill = Activator.CreateInstance(Type.GetType("BattleFieldSkill_Weather")) as BaseBattleFieldSkill;
		SkillInfo skillInfo = GetSkillInfo(id, prefix);
		baseBattleFieldSkill.Start(skillInfo);
		return baseBattleFieldSkill;
	}

	public void Undo(PerformData performData)
	{
		Dictionary<string, object> dictionary = _record.Undo();
		if (dictionary == null)
		{
			this.RemoveUndo();
			return;
		}
		for (int i = 0; i < _weatherTrigger.Count; i++)
		{
			_weatherTrigger.get_Item(i).Undo(performData);
		}
		_curActiveIndex = int.Parse(dictionary.get_Item("curActiveIndex").ToString());
		Weather weather = (Weather)int.Parse(dictionary.get_Item("curWeather").ToString());
		if (_curWeather != weather)
		{
			LoadWeatherAffect(performData, weather);
		}
	}

	public void Record()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("curWeather", (int)_curWeather);
		dictionary.Add("curActiveIndex", _curActiveIndex);
		Dictionary<string, object> data = dictionary;
		_record.Record(data);
		for (int i = 0; i < _weatherTrigger.Count; i++)
		{
			_weatherTrigger.get_Item(i).Record();
		}
	}
}
