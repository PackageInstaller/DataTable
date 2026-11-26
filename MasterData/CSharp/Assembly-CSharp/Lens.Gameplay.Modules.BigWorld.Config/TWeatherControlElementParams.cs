using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Common.Tools;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("天气控制")]
public class TWeatherControlElementParams : TElementParams
{
	public enum EWeatherType
	{
		[InspectorName("晴天")]
		Sunny,
		[InspectorName("雨天")]
		Rain,
		[InspectorName("打雷天")]
		Thunderstorm,
		[InspectorName("雪天")]
		Snow,
		[InspectorName("森息")]
		ForestBreath,
		[InspectorName("大风天")]
		Windy,
		[InspectorName("沙尘暴")]
		Sandstorm,
		[InspectorName("极昼天")]
		PolarDay,
		[InspectorName("极夜天")]
		PolarNight
	}

	public static readonly Dictionary<EWeatherType, string> WeatherEffectMediaPacks = new Dictionary<EWeatherType, string>
	{
		{
			EWeatherType.Sunny,
			"pre_weather_sunnyday_01"
		},
		{
			EWeatherType.Rain,
			"pre_weather_rainyday_01"
		},
		{
			EWeatherType.Snow,
			"pre_weather_snowyday_01"
		},
		{
			EWeatherType.Windy,
			"pre_weather_windday_01"
		},
		{
			EWeatherType.ForestBreath,
			"pre_weather_forestday_01"
		},
		{
			EWeatherType.Thunderstorm,
			"pre_weather_thunderday_01"
		},
		{
			EWeatherType.Sandstorm,
			"pre_weather_sandstormday_01"
		}
	};

	public EWeatherType weatherType;

	public int duration;

	public List<TElementParams> matchElementDataList = new List<TElementParams>();

	public List<TElementParams> notMatchElementDataList = new List<TElementParams>();

	public List<TElementParams> unconditionalElementDataList = new List<TElementParams>();

	public override EElementType EElementType => EElementType.WeatherControlElement;

	public override Type RuntimeType => typeof(WeatherControlElement);

	public static EEntityElementalType GetElementalType(EWeatherType weatherType)
	{
		return weatherType switch
		{
			EWeatherType.Sunny => EEntityElementalType.Fire, 
			EWeatherType.Rain => EEntityElementalType.Aqua, 
			EWeatherType.Thunderstorm => EEntityElementalType.Thunder, 
			EWeatherType.Snow => EEntityElementalType.Ice, 
			EWeatherType.ForestBreath => EEntityElementalType.Wood, 
			EWeatherType.Windy => EEntityElementalType.Wind, 
			EWeatherType.Sandstorm => EEntityElementalType.Earth, 
			EWeatherType.PolarDay => EEntityElementalType.Lumiere, 
			EWeatherType.PolarNight => EEntityElementalType.Dark, 
			_ => EEntityElementalType.None, 
		};
	}
}
