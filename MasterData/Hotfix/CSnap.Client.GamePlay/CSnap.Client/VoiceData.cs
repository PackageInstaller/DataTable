using System;
using System.Reflection;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class VoiceData
{
	private static readonly FieldInfo s_groupCooldownField = ResolveGroupCooldownField();

	public VoiceConfig cfg;

	public Vector2Int weightRange;

	public int playCount;

	public int cooldown;

	private int m_groupCooldownMs;

	private bool m_bIsPlaying;

	public int Priority => cfg?.Priority ?? 0;

	public int GroupId => cfg?.Group ?? 0;

	public int SharedCooldownGroupId => cfg?.GlobalCDGroup ?? 0;

	public int GlobalCooldownMs => cfg?.GlobalCD ?? 0;

	public int EventCooldownMs => cfg?.Cooldown ?? 0;

	public int GroupCooldownMs => m_groupCooldownMs;

	public int AudioRange => cfg?.AudioRange ?? 0;

	public int TriggerType => cfg?.TriggerType ?? 0;

	public string[] TriggerConditions => cfg?.TriggerTypeCondition ?? Array.Empty<string>();

	public int VoiceType => cfg?.Voicetype ?? 0;

	public bool IsPlaying => m_bIsPlaying;

	public VoiceEventDescriptor ToDescriptor()
	{
		return new VoiceEventDescriptor(cfg?.Id ?? 0, Priority, GroupId, SharedCooldownGroupId, EventCooldownMs, GroupCooldownMs, GlobalCooldownMs);
	}

	public void OnInit(VoiceConfig cfg, int lowerProbability)
	{
		this.cfg = cfg;
		playCount = 0;
		cooldown = cfg.Cooldown;
		m_bIsPlaying = false;
		m_groupCooldownMs = ResolveGroupCooldown(cfg);
		if (cfg.VoiceProbability == 0)
		{
			weightRange = Vector2Int.zero;
		}
		else
		{
			weightRange = new Vector2Int(lowerProbability, lowerProbability + cfg.VoiceProbability);
		}
	}

	public bool CanPlay()
	{
		if (cfg != null)
		{
			if (cfg.Voicelimit == 0)
			{
				return cooldown >= EventCooldownMs;
			}
			if (playCount < cfg.Voicelimit)
			{
				return cooldown >= EventCooldownMs;
			}
			return false;
		}
		return true;
	}

	public void Play()
	{
		cooldown = 0;
		playCount++;
		m_bIsPlaying = true;
	}

	public void OnUpdate(float deltaTime)
	{
		if (cfg != null && m_bIsPlaying)
		{
			if (EventCooldownMs != 0 && cooldown < EventCooldownMs)
			{
				cooldown += (int)(deltaTime * 1000f);
			}
			if (cooldown >= EventCooldownMs)
			{
				m_bIsPlaying = false;
			}
		}
	}

	private static FieldInfo ResolveGroupCooldownField()
	{
		Type typeFromHandle = typeof(VoiceConfig);
		return typeFromHandle.GetField("GroupCooldown", BindingFlags.Instance | BindingFlags.Public) ?? typeFromHandle.GetField("GroupCD", BindingFlags.Instance | BindingFlags.Public) ?? typeFromHandle.GetField("GroupCd", BindingFlags.Instance | BindingFlags.Public);
	}

	private static int ResolveGroupCooldown(VoiceConfig config)
	{
		if (config == null)
		{
			return 0;
		}
		if (s_groupCooldownField != null && s_groupCooldownField.GetValue(config) is int num && num > 0)
		{
			return num;
		}
		return System.Math.Max(config.Cooldown, 0);
	}
}
