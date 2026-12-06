using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "AVGSubtitlesSpeedSetting", menuName = "ScriptableObjects/AVG字幕配置")]
public class AVGSubtitlesSpeed : ScriptableObject
{
	[Serializable]
	public struct Config
	{
		public DMKMMCGGAKC Language;

		public int Speed;
	}

	public int DefaultSpeed = 10;

	public int MinSpeed = 10;

	public int MaxSpeed = 100;

	[Tooltip("如果没有在这里重设速度的其他语言环境，将按照默认出字速度进行")]
	[Space]
	public List<Config> LanguageOverrides;
}
