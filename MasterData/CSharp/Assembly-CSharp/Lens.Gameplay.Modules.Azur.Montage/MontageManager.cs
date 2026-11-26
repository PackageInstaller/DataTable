using System;
using System.Collections.Generic;
using System.Reflection;
using Azur.Gameplay.Core.Play;
using Lens.Framework;

namespace Lens.Gameplay.Modules.Azur.Montage;

public class MontageManager : BasePlay
{
	private static MontageManager s_Instance;

	private Dictionary<Type, Type> m_dataType2TrackType = new Dictionary<Type, Type>();

	private Dictionary<Type, Type> m_dataType2ClipType = new Dictionary<Type, Type>();

	private Dictionary<Type, Type> m_trackType2MixerType = new Dictionary<Type, Type>();

	public static MontageManager Instance
	{
		get
		{
			if (AzurWorld.Instance != null)
			{
				return AzurWorld.MontageMgr;
			}
			if (s_Instance == null)
			{
				s_Instance = new MontageManager();
			}
			return s_Instance;
		}
	}

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
	}

	public MontageTrack GetTrack(Type dataType)
	{
		if (!m_dataType2TrackType.TryGetValue(dataType, out var value))
		{
			MontageBindTrackTypeAttribute customAttribute = dataType.GetCustomAttribute<MontageBindTrackTypeAttribute>();
			if (customAttribute != null)
			{
				value = customAttribute.trackType;
				m_dataType2TrackType.set_Item(dataType, value);
			}
			else
			{
				m_dataType2TrackType.set_Item(dataType, (Type)null);
			}
		}
		if (value == null)
		{
			return null;
		}
		return ClassManager.Get(value) as MontageTrack;
	}

	public MontageClip GetClip(Type dataType)
	{
		if (!m_dataType2ClipType.TryGetValue(dataType, out var value))
		{
			MontageBindClipTypeAttribute customAttribute = dataType.GetCustomAttribute<MontageBindClipTypeAttribute>();
			if (customAttribute != null)
			{
				value = customAttribute.clipType;
				m_dataType2ClipType.set_Item(dataType, value);
			}
			else
			{
				m_dataType2ClipType.set_Item(dataType, (Type)null);
			}
		}
		if (value == null)
		{
			return null;
		}
		return ClassManager.Get(value) as MontageClip;
	}

	public MontageMixer GetMixer(Type trackType)
	{
		if (!m_trackType2MixerType.TryGetValue(trackType, out var value))
		{
			MontageBindMixerTypeAttribute customAttribute = trackType.GetCustomAttribute<MontageBindMixerTypeAttribute>();
			if (customAttribute != null)
			{
				value = customAttribute.mixerType;
				m_trackType2MixerType.set_Item(trackType, value);
			}
			else
			{
				m_trackType2MixerType.set_Item(trackType, (Type)null);
			}
		}
		if (value == null)
		{
			return null;
		}
		return ClassManager.Get(value) as MontageMixer;
	}
}
