using System.Collections.Generic;
using AK.Wwise;
using Azur.Core.MMap;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Perf;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.ResoucesStrategy;
using UnityEngine.Device;

namespace Lens.Gameplay.Modules.BigWorld;

public class AudioBehavior : SkillBehaviorBase
{
	private ConfigAudioBehaviorData m_data;

	private AliveEntity m_entity;

	private bool m_reflectToID;

	private bool m_loop;

	private bool m_withTimeline;

	private bool m_fadeOut;

	private int m_fadeOutDuration;

	private float m_currentPlayTime;

	private string m_eventName;

	private AudioSourceWrap m_source;

	private ISkillBehavior _skillBehaviorImplementation;

	private IEventDispatcher<EWorldEvent>.Listener m_onStoryStart;

	private List<AudioGroupData> m_AdioGroupData;

	private bool m_IsRandomPlay;

	private uint m_CurGroupID;

	private uint m_FollowGroupID;

	private int m_Offset;

	private bool m_Playing;

	private int m_startFrame;

	private static readonly Dictionary<(int configId, string name), string> s_reflectedAudioNameCache = new Dictionary<(int, string), string>();

	public override int startFrame
	{
		get
		{
			return m_startFrame + m_Offset;
		}
		set
		{
			m_startFrame = value;
		}
	}

	public override string behaviorName { get; set; } = "AudioBehavior";

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_data = data.ReadAs<ConfigAudioBehaviorData>();
		m_entity = entity.entity as AliveEntity;
		m_eventName = m_data.audioEventName;
		m_reflectToID = m_data.reflectToID;
		int num = 0;
		if (m_reflectToID)
		{
			foreach (ConfigOffsetData offsetDatum in m_data.offsetData)
			{
				if (entity.entity.data is AliveData aliveData && aliveData.configId == offsetDatum.ID)
				{
					num = offsetDatum.Frame;
					break;
				}
			}
		}
		m_Offset = num;
		startFrame = m_data.startFrame - num;
		m_withTimeline = m_data.withTimeline;
		m_fadeOut = m_data.fadeOut;
		m_fadeOutDuration = m_data.fadeOutDuration;
		m_loop = m_data.loop;
		m_IsRandomPlay = m_data.IsRandomSelect;
		foreach (ConfigAudioGroupData audioNameDatum in m_data.AudioNameData)
		{
			if (m_AdioGroupData == null)
			{
				m_AdioGroupData = new List<AudioGroupData>();
			}
			AudioGroupData audioGroupData = ClassManager.Get<AudioGroupData>();
			foreach (ConfigAudioGroupName groupData in audioNameDatum.groupDatas)
			{
				AudioGroupName audioGroupName = ClassManager.Get<AudioGroupName>();
				audioGroupName.groupName = ReflectedAudioName(groupData.groupName);
				audioGroupName.thirdGroupName = ReflectedAudioName(groupData.thirdGroupName);
				audioGroupData.groupDatas.Add(audioGroupName);
			}
			m_AdioGroupData.Add(audioGroupData);
		}
		m_CurGroupID = m_data.AudioGroupID;
		m_FollowGroupID = m_data.FollowGroupID;
		if (m_onStoryStart == null)
		{
			m_onStoryStart = OnStoryStart;
		}
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnStoryStart, m_onStoryStart);
	}

	private void OnStoryStart(EWorldEvent id, VarList args)
	{
		if (m_data.stopOnStoryStart)
		{
			FreeSoundSystemSource();
		}
	}

	public override void Start()
	{
		if (m_data.cdOpen)
		{
			int num = m_data.cdTime + RandomUtility.Range(0, m_data.cdAddOffsetTime) - RandomUtility.Range(0, m_data.cdDevOffsetTime);
			if (!EntitySoundUtility.CheckCd(m_entity.BindHandle, GetType().Name + m_data.behaviorIndex, (float)num * 0.001f))
			{
				return;
			}
		}
		base.Start();
		if (!DebugCmdManager.blockSkillSound && (!Application.isMobilePlatform || !Is3PAudio()) && (!m_eventName.StartsWith("Play_Motion_") || !Is3PAudio()))
		{
			m_Playing = false;
			PlayAudio();
		}
	}

	private string GetAudioName()
	{
		AudioGroupData audioGroupData = null;
		if (m_AdioGroupData != null && m_AdioGroupData.Count > 0)
		{
			if (!m_IsRandomPlay && m_FollowGroupID != 0)
			{
				int groupIndex = AliveVoiceManager.GetGroupIndex(m_FollowGroupID);
				if (groupIndex != -1 && m_AdioGroupData.Count > groupIndex)
				{
					audioGroupData = m_AdioGroupData.get_Item(groupIndex);
				}
			}
			if (audioGroupData == null || m_IsRandomPlay)
			{
				int num = RandomUtility.Range(0, m_AdioGroupData.Count);
				if (m_IsRandomPlay && m_CurGroupID != 0)
				{
					AliveVoiceManager.AddGroupID(m_CurGroupID, (uint)num);
				}
				audioGroupData = m_AdioGroupData.get_Item(num);
			}
			if (audioGroupData != null && audioGroupData.groupDatas.Count > 0)
			{
				int index = RandomUtility.Range(0, audioGroupData.groupDatas.Count);
				AudioGroupName audioGroupName = audioGroupData.groupDatas.get_Item(index);
				if (Is3PAudio())
				{
					return audioGroupName.thirdGroupName;
				}
				return audioGroupName.groupName;
			}
		}
		return m_eventName;
	}

	private bool Is3PAudio()
	{
		return !EntityUtility.IsPlayerCampMainControl(m_entity.data);
	}

	private string ReflectedAudioName(string audioName)
	{
		if (!m_reflectToID)
		{
			return audioName;
		}
		int item = m_entity.data?.configId ?? 0;
		(int, string) key = (item, audioName);
		if (s_reflectedAudioNameCache.TryGetValue(key, out var value))
		{
			return value;
		}
		string[] array = audioName.Split('_');
		if (array.Length > 3)
		{
			array[3] = item.ToString();
			audioName = string.Join("_", array);
		}
		if (ResStrategyMgr.memoryLevel == MemoryLevel.ExtremelyHigh)
		{
			s_reflectedAudioNameCache.set_Item(key, audioName);
		}
		return audioName;
	}

	public override void End()
	{
		base.End();
		m_Playing = false;
		if (m_source.IsValid() && m_withTimeline)
		{
			if (m_fadeOut)
			{
				m_source.SetStopTransitionDuration(m_fadeOutDuration);
			}
			m_source.Stop();
		}
	}

	private void FreeSoundSystemSource()
	{
		if (m_source.IsValid())
		{
			EntitySoundUtility.Stop(m_entity.BindHandle, m_source);
			m_source = default;
			m_Playing = false;
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		if (m_onStoryStart != null)
		{
			EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnStoryStart, m_onStoryStart);
		}
		FreeSoundSystemSource();
		m_Playing = false;
		((ISkillBehavior)this).isStart = false;
		m_data = default;
		if (m_AdioGroupData != null)
		{
			for (int i = 0; i < m_AdioGroupData.Count; i++)
			{
				AudioGroupData audioGroupData = m_AdioGroupData.get_Item(i);
				for (int j = 0; j < audioGroupData.groupDatas.Count; j++)
				{
					ClassManager.Free(audioGroupData.groupDatas.get_Item(j));
				}
				audioGroupData.groupDatas.Clear();
				ClassManager.Free(audioGroupData);
			}
			m_AdioGroupData.Clear();
		}
		m_entity = null;
	}

	private void PlayAudio()
	{
		DetachPreviousSource();
		if (m_entity.data.IsMute)
		{
			return;
		}
		string audioName = GetAudioName();
		if (!string.IsNullOrEmpty(audioName))
		{
			m_source = EntitySoundUtility.CreateManaged(m_entity.BindHandle, audioName);
			if (m_source.IsValid())
			{
				m_source.Play();
			}
			m_Playing = true;
		}
	}

	private void DetachPreviousSource()
	{
		if (m_source.IsValid())
		{
			if (m_source.IsLoop)
			{
				FreeSoundSystemSource();
				return;
			}
			m_source.SetAutoRelease(isAutoRelease: true);
			m_source = default;
		}
	}
}
