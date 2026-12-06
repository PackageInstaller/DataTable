using System;
using System.Collections.Generic;
using System.IO;
using CriWare;
using UnityEngine;

namespace Utage;

public class Adx2LeSoundManagerSystem : SoundManagerSystemInterface
{
	private Dictionary<string, Adx2Group> groupTbl = new Dictionary<string, Adx2Group>();

	private const int Version = 0;

	public SoundManager SoundManager { get; set; }

	private Transform CachedTransform { get; set; }

	internal Adx2LeForUtage Adx2LeForUtage { get; set; }

	public bool IsLoading
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public Adx2LeSoundManagerSystem(Adx2LeForUtage adx2LeForUtage)
	{
		Adx2LeForUtage = adx2LeForUtage;
	}

	public void Init(SoundManager soundMangaer, List<string> saveStreamNameList)
	{
		SoundManager = soundMangaer;
		CachedTransform = SoundManager.transform;
	}

	public void PauseGroup(string groupName)
	{
		GetGroupOrCreateIfMissing(groupName).PauseAll();
	}

	public void ResumeGroup(string groupName)
	{
		GetGroupOrCreateIfMissing(groupName).ResumeAll();
	}

	public void Play(string groupName, string label, SoundData soundData, float fadeInTime, float fadeOutTime, Action onComplete)
	{
		GetGroupOrCreateIfMissing(groupName).Play(label, soundData, fadeInTime, fadeOutTime, onComplete);
	}

	private Adx2Group GetGroupOrCreateIfMissing(string groupName)
	{
		if (!groupTbl.TryGetValue(groupName, out var value))
		{
			value = LHNGKALMHLN.DOGLFBDIPAA<Adx2Group>(CachedTransform, groupName);
			value.Init(this);
			groupTbl.Add(groupName, value);
			switch (groupName)
			{
			case "Bgm":
				value.DuckGroups.Add(GetGroupOrCreateIfMissing("Voice"));
				break;
			case "Ambience":
				value.DuckGroups.Add(GetGroupOrCreateIfMissing("Voice"));
				value.MultiPlay = true;
				break;
			case "Se":
				value.MultiPlay = true;
				break;
			}
		}
		return value;
	}

	public void Stop(string groupName, string label, float fadeTime, float delay)
	{
		GetGroupOrCreateIfMissing(groupName).Stop(label, fadeTime, delay);
	}

	public void StopAll(float fadeTime, float delay)
	{
		foreach (KeyValuePair<string, Adx2Group> item in groupTbl)
		{
			item.Value.StopAll(fadeTime, delay);
		}
	}

	public void StopAllLoop(float fadeTime, float delay)
	{
		foreach (KeyValuePair<string, Adx2Group> item in groupTbl)
		{
			item.Value.StopAllLoop(fadeTime, delay);
		}
	}

	public bool IsPlaying(string groupName, string label)
	{
		if (!CriWareInitializer.IsInitialized())
		{
			return false;
		}
		return GetGroupOrCreateIfMissing(groupName).IsPlaying(label);
	}

	public bool IsPreparing(string groupName, string label)
	{
		if (!CriWareInitializer.IsInitialized())
		{
			return false;
		}
		return GetGroupOrCreateIfMissing(groupName).IsPreparing(label);
	}

	public float GetSamplesVolume(string groupName, string label)
	{
		return GetGroupOrCreateIfMissing(groupName).GetSamplesVolume(label);
	}

	public void StopGroup(string groupName, float fadeTime, float delay)
	{
		GetGroupOrCreateIfMissing(groupName).StopAll(fadeTime, delay);
	}

	public void StopGroupIgnoreLoop(string groupName, float fadeTime, float delay)
	{
		GetGroupOrCreateIfMissing(groupName).StopAllIgnoreLoop(fadeTime, delay);
	}

	public float GetMasterVolume(string groupName)
	{
		return GetGroupOrCreateIfMissing(groupName).MasterVolume;
	}

	public void SetMasterVolume(string groupName, float volume)
	{
		GetGroupOrCreateIfMissing(groupName).MasterVolume = volume;
	}

	public float GetGroupVolume(string groupName)
	{
		return GetGroupOrCreateIfMissing(groupName).GroupVolume;
	}

	public void SetGroupVolume(string groupName, float volume, float fadeTime = 0f, float delay = 0f)
	{
		Adx2Group groupOrCreateIfMissing = GetGroupOrCreateIfMissing(groupName);
		groupOrCreateIfMissing.GroupVolume = volume;
		groupOrCreateIfMissing.GroupVolumeFadeTime = fadeTime;
		groupOrCreateIfMissing.GroupVolumeFadeDelay = delay;
	}

	public bool IsMultiPlay(string groupName)
	{
		return GetGroupOrCreateIfMissing(groupName).MultiPlay;
	}

	public void SetMultiPlay(string groupName, bool multiPlay)
	{
		GetGroupOrCreateIfMissing(groupName).MultiPlay = multiPlay;
	}

	public bool IsWaitingDelay(string groupName, string label)
	{
		return GetGroupOrCreateIfMissing(groupName).GetWaitingDelay(label);
	}

	public void ClearWaitingTime(string groupName, string label)
	{
		GetGroupOrCreateIfMissing(groupName).ClearWaitingTime(label);
	}

	public void WriteSaveData(BinaryWriter writer)
	{
		writer.Write(0);
		writer.Write(groupTbl.Count);
		foreach (KeyValuePair<string, Adx2Group> item in groupTbl)
		{
			writer.Write(item.Key);
		}
		foreach (KeyValuePair<string, Adx2Group> item2 in groupTbl)
		{
			writer.DDMIGMGFADP(item2.Value.Write);
		}
	}

	public void ReadSaveDataBuffer(BinaryReader reader)
	{
		int num = reader.ReadInt32();
		if (num <= 0)
		{
			int num2 = reader.ReadInt32();
			List<Adx2Group> list = new List<Adx2Group>();
			for (int i = 0; i < num2; i++)
			{
				string groupName = reader.ReadString();
				list.Add(GetGroupOrCreateIfMissing(groupName));
			}
			for (int j = 0; j < num2; j++)
			{
				reader.LLINGPAECFD(list.get_Item(j).Read);
			}
		}
		else
		{
			Debug.LogError(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.UnknownVersion, num));
		}
	}

	public AudioSource GetAudioSource(string groupName, string label)
	{
		Debug.LogError("Not Support AudioSource");
		return null;
	}
}
