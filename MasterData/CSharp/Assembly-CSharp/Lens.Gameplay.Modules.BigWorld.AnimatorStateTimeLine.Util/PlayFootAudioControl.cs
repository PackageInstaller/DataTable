using AK.Wwise;
using Assets.Scripts.Gameplay.Modules.BigWorld.Core.AnimatorStateTimeLine;
using Lens.Framework;
using Lens.Gameplay.Managers.WorldScene;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine.Util;

public class PlayFootAudioControl : IClass
{
	private enum EFootAudioState
	{
		None,
		Playing,
		Exit
	}

	private AudioSourceWrap m_currentWrap;

	public GameObject target;

	public Transform bone;

	public string audioEventName;

	public bool withTimeline;

	public bool fadeOut;

	public int fadeOutDuration;

	public float maxDistance;

	public EntityHandle m_entity;

	private FootAudioSourcePool m_footAudioSourcePool;

	private Vector3 m_offset = new Vector3(0f, 0.5f, 0f);

	private Vector3 m_hitPoint;

	private EFootAudioState m_footAudioState;

	private Vector3 m_lastBonePos;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		End();
		bone = null;
		target = null;
		audioEventName = null;
		maxDistance = 0f;
		ClassManager.Free(m_footAudioSourcePool);
		m_footAudioSourcePool = null;
		m_entity = null;
	}

	public void Init()
	{
		if (m_footAudioSourcePool == null)
		{
			m_footAudioSourcePool = ClassManager.Get<FootAudioSourcePool>();
			m_footAudioSourcePool.audioEventName = audioEventName;
		}
	}

	public void Update()
	{
		if (!CheckTerrain(out var tag))
		{
			return;
		}
		float num = Vector3.Distance(m_hitPoint, bone.position);
		if (num <= maxDistance && m_lastBonePos.y > bone.position.y && (m_footAudioState == EFootAudioState.None || m_footAudioState == EFootAudioState.Exit))
		{
			float waterDepth = m_entity.GetEntity<AliveEntity>().data.characterControlProperty.waterDepth;
			if (waterDepth > 0f)
			{
				PlayWaterAudio(waterDepth);
			}
			else
			{
				PlayFootAudio(tag);
			}
			m_footAudioState = EFootAudioState.Playing;
		}
		if (num > maxDistance + 0.1f && m_lastBonePos.y < bone.position.y && m_footAudioState == EFootAudioState.Playing)
		{
			m_footAudioState = EFootAudioState.Exit;
		}
		m_lastBonePos = bone.position;
	}

	private string GetSwitchName(CollisionSoundTag tag)
	{
		return null;
	}

	private void PlayFootAudio(CollisionSoundTag tag)
	{
		End();
		_ = m_entity;
		if (m_currentWrap.IsValid())
		{
			m_currentWrap.Play();
		}
	}

	private void PlayWaterAudio(float waterDepth)
	{
		float num = m_entity.GetEntity<AliveEntity>().data.characterControlProperty.MinSwimmingDepth();
		float num2 = num * 0.3f;
		float num3 = num * 0.6f;
		string text = "Water_Shallow";
		if (waterDepth < num2)
		{
			text = "Water_Shallow";
		}
		else
		{
			text = ((!(waterDepth > num2) || !(waterDepth < num3)) ? "Water_Deep" : "Water_Mid");
		}
		m_currentWrap = m_footAudioSourcePool.Get(target);
		AudioManager.SetSwitchState("Switch_Ground_Material", text, m_currentWrap.GameObjectID);
		if (m_currentWrap.IsValid())
		{
			m_currentWrap.Play();
		}
	}

	public void End()
	{
		if (!m_currentWrap.IsValid())
		{
			return;
		}
		if (withTimeline && !fadeOut)
		{
			m_currentWrap.Stop();
			m_footAudioSourcePool.Free(m_currentWrap);
		}
		else
		{
			if (fadeOut)
			{
				m_currentWrap.SetStopTransitionDuration(fadeOutDuration);
			}
			m_currentWrap.SetAutoRelease(isAutoRelease: true);
		}
		m_currentWrap = default;
	}

	private bool CheckTerrain(out CollisionSoundTag tag)
	{
		Vector3 vector = ((bone != null) ? bone.position : Vector3.zero);
		tag = PhysicalUtility.CheckAudioTerrain(vector + m_offset, Vector3.down, 10f, ignoreDistance: false, out m_hitPoint, vector);
		return tag != null;
	}
}
