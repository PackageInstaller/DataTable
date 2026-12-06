using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Utage;

public class Adx2Group : MonoBehaviour
{
	private Dictionary<string, Adx2Player> playerList = new Dictionary<string, Adx2Player>();

	[SerializeField]
	private bool multiPlay;

	[SerializeField]
	private bool autoDestoryPlayer;

	[Range(0f, 1f)]
	[SerializeField]
	private float masterVolume = 1f;

	[Range(0f, 1f)]
	[SerializeField]
	private float groupVolume = 1f;

	[SerializeField]
	private float groupVolumeFadeTime = 1f;

	[SerializeField]
	private float groupVolumeFadeDelay;

	private float groupVolumeVelocity = 1f;

	[SerializeField]
	private List<Adx2Group> duckGroups = new List<Adx2Group>();

	private float duckVelocity = 1f;

	private float duckFadeDelay;

	private const int Version = 1;

	private const int Version0 = 0;

	internal SoundManager SoundManager => SoundManagerSystem.SoundManager;

	internal Adx2LeSoundManagerSystem SoundManagerSystem { get; private set; }

	internal Dictionary<string, Adx2Player> PlayerList => playerList;

	public string GroupName => gameObject.name;

	public bool MultiPlay
	{
		get
		{
			return multiPlay;
		}
		set
		{
			multiPlay = value;
		}
	}

	public bool AutoDestoryPlayer
	{
		get
		{
			return autoDestoryPlayer;
		}
		set
		{
			autoDestoryPlayer = value;
		}
	}

	public float MasterVolume
	{
		get
		{
			return masterVolume;
		}
		set
		{
			masterVolume = value;
		}
	}

	public float GroupVolume
	{
		get
		{
			return groupVolume;
		}
		set
		{
			groupVolume = value;
		}
	}

	public float GroupVolumeFadeTime
	{
		get
		{
			return groupVolumeFadeTime;
		}
		set
		{
			groupVolumeFadeTime = value;
		}
	}

	public float GroupVolumeFadeDelay
	{
		get
		{
			return groupVolumeFadeDelay;
		}
		set
		{
			groupVolumeFadeDelay = value;
		}
	}

	public float CurrentGroupVolume { get; set; }

	public List<Adx2Group> DuckGroups => duckGroups;

	private float DuckVolume { get; set; }

	public bool IsLoading
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	internal void Init(Adx2LeSoundManagerSystem soundManagerSystem)
	{
		SoundManagerSystem = soundManagerSystem;
		CurrentGroupVolume = GroupVolume;
		groupVolumeVelocity = 1f;
		DuckVolume = 1f;
		duckVelocity = 1f;
	}

	internal float GetVolume(string tag)
	{
		if (SoundManagerSystem == null)
		{
			return 1f;
		}
		float num = 1f;
		if (!SoundManagerSystem.Adx2LeForUtage.IgnoreConfigMasterVolume)
		{
			num = CurrentGroupVolume * MasterVolume * SoundManager.MasterVolume;
			foreach (SoundManager.TaggedMasterVolume taggedMasterVolume in SoundManager.TaggedMasterVolumes)
			{
				if (taggedMasterVolume.Tag == tag)
				{
					num *= taggedMasterVolume.Volume;
				}
			}
		}
		float num2 = 1f;
		if (!SoundManagerSystem.Adx2LeForUtage.IgnoreDuckVolume)
		{
			num2 = DuckVolume;
		}
		return num * num2;
	}

	private void Update()
	{
		if (SoundManagerSystem != null)
		{
			UpdateDucking();
			CurrentGroupVolume = UpdateFade(CurrentGroupVolume, GroupVolume, GroupVolumeFadeTime, ref groupVolumeFadeDelay, ref groupVolumeVelocity);
		}
	}

	private void UpdateDucking()
	{
		if (Mathf.Approximately(1f, SoundManager.DuckVolume))
		{
			DuckVolume = 1f;
			return;
		}
		if (DuckGroups.Count <= 0)
		{
			DuckVolume = 1f;
			return;
		}
		float to = (DuckGroups.Exists((Adx2Group x) => x.IsPlaying()) ? SoundManager.DuckVolume : 1f);
		DuckVolume = UpdateFade(DuckVolume, to, SoundManager.DuckFadeTime, ref duckFadeDelay, ref duckVelocity);
	}

	private float UpdateFade(float from, float to, float fadeTime, ref float delay, ref float velocity)
	{
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
		{
			if (/*Error near IL_0009: Stack underflow*/ > /*Error near IL_0009: Stack underflow*/)
			{
			}
			if ((int)/*Error near IL_000e: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_000e: Invalid metadata token*/;
		}
		if (/*Error near IL_0042: Stack underflow*/ < /*Error near IL_0042: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0044: Stack underflow*/ < /*Error near IL_0044: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0046: Stack underflow*/ >= /*Error near IL_0046: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_004b: Stack underflow*/ <= /*Error near IL_004b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_004d: Stack underflow*/ < /*Error near IL_004d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_004d: Invalid branch target*/;
	}

	internal void Remove(string label)
	{
		PlayerList.Remove(label);
	}

	private Adx2Player GetPlayer(string label)
	{
		if (PlayerList.TryGetValue(label, out var value))
		{
			return value;
		}
		return null;
	}

	private Adx2Player GetPlayerOrCreateIfMissing(string label)
	{
		Adx2Player adx2Player = GetPlayer(label);
		if (adx2Player == null)
		{
			adx2Player = LHNGKALMHLN.DOGLFBDIPAA<Adx2Player>(transform, label);
			adx2Player.Init(label, this);
			PlayerList.Add(label, adx2Player);
		}
		return adx2Player;
	}

	private Adx2Player GetOnlyOnePlayer(string label, float fadeOutTime, float delay)
	{
		Adx2Player playerOrCreateIfMissing = GetPlayerOrCreateIfMissing(label);
		if (PlayerList.Count > 1)
		{
			foreach (KeyValuePair<string, Adx2Player> player in PlayerList)
			{
				if (player.Value != playerOrCreateIfMissing)
				{
					player.Value.Stop(fadeOutTime, delay);
				}
			}
		}
		return playerOrCreateIfMissing;
	}

	internal bool IsPlaying()
	{
		foreach (KeyValuePair<string, Adx2Player> player in PlayerList)
		{
			if (player.Value.IsPlaying())
			{
				return true;
			}
		}
		return false;
	}

	internal bool IsPlaying(string label)
	{
		Adx2Player player = GetPlayer(label);
		if (player == null)
		{
			return false;
		}
		return player.IsPlaying();
	}

	internal bool IsPreparing(string label)
	{
		Adx2Player player = GetPlayer(label);
		if (player == null)
		{
			return false;
		}
		return player.IsPreparing();
	}

	internal bool IsPlayingLoop(string label)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 5;
		_ = 8;
		/*Error near IL_0004: Unknown opcode: 0xF4*/;
	}

	internal bool IsWaitingDelay(string label)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 5;
		_ = 8;
		/*Error near IL_0004: Unknown opcode: 0xF4*/;
	}

	internal void Play(string label, SoundData data, float fadeInTime, float fadeOutTime, Action onComplete)
	{
		(MultiPlay ? GetPlayerOrCreateIfMissing(label) : GetOnlyOnePlayer(label, fadeOutTime, 0f)).Play(data, fadeInTime, fadeOutTime, onComplete);
	}

	internal void Stop(string label, float fadeTime, float delay)
	{
		Adx2Player player = GetPlayer(label);
		if (!(player == null))
		{
			player.Stop(fadeTime, delay);
		}
	}

	internal void StopAll(float fadeTime, float delay)
	{
		foreach (KeyValuePair<string, Adx2Player> player in PlayerList)
		{
			player.Value.Stop(fadeTime, delay);
		}
	}

	internal void PauseAll()
	{
		foreach (KeyValuePair<string, Adx2Player> player in PlayerList)
		{
			player.Value.Pause();
		}
	}

	internal void ResumeAll()
	{
		foreach (KeyValuePair<string, Adx2Player> player in PlayerList)
		{
			player.Value.Resume();
		}
	}

	internal void StopAllLoop(float fadeTime, float delay)
	{
		foreach (KeyValuePair<string, Adx2Player> player in PlayerList)
		{
			if (player.Value.IsPlayingLoop())
			{
				player.Value.Stop(fadeTime, delay);
			}
		}
	}

	internal void StopAllIgnoreLoop(float fadeTime, float delay)
	{
		foreach (KeyValuePair<string, Adx2Player> player in PlayerList)
		{
			if (!player.Value.IsPlayingLoop())
			{
				player.Value.Stop(fadeTime, delay);
			}
		}
	}

	internal float GetSamplesVolume(string label)
	{
		Adx2Player player = GetPlayer(label);
		if (player == null)
		{
			return 0f;
		}
		return player.GetSamplesVolume();
	}

	internal bool GetWaitingDelay(string label)
	{
		Adx2Player player = GetPlayer(label);
		if (player == null)
		{
			return false;
		}
		return player.IsWaitingDelay();
	}

	internal void ClearWaitingTime(string label)
	{
		Adx2Player player = GetPlayer(label);
		if (!(player == null))
		{
			player.ClearWaitingTime();
		}
	}

	internal void Write(BinaryWriter writer)
	{
		writer.Write(1);
		writer.Write(GroupVolume);
		writer.Write(PlayerList.Count);
		foreach (KeyValuePair<string, Adx2Player> player in PlayerList)
		{
			writer.Write(player.Key);
			writer.DDMIGMGFADP(player.Value.Write);
		}
	}

	internal void Read(BinaryReader reader)
	{
		int num = reader.ReadInt32();
		if (num <= 1)
		{
			if (num > 0)
			{
				GroupVolume = reader.ReadSingle();
			}
			int num2 = reader.ReadInt32();
			for (int i = 0; i < num2; i++)
			{
				string label = reader.ReadString();
				Adx2Player playerOrCreateIfMissing = GetPlayerOrCreateIfMissing(label);
				reader.LLINGPAECFD(playerOrCreateIfMissing.Read);
			}
		}
		else
		{
			Debug.LogError(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.UnknownVersion, num));
		}
	}
}
