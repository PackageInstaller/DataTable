using AK.Wwise;
using Lens.Framework;
using Lens.Gameplay.Managers.WorldScene;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

public class AnimatorTimelineFrameFootAudioBehavior : IAnimatorTimelineBehavior, IClass
{
	private AnimatorTimelineFrameFootAudioBehaviorData m_data;

	private AudioSourceWrap m_currentWrap;

	private EntityHandle m_entity;

	private uint m_currentGrassIndex = uint.MaxValue;

	private string m_currentGroundMaterial = string.Empty;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public AnimatorTimelineBehaviorData data => m_data;

	public int startFrame { get; set; }

	public int endFrame { get; set; }

	public bool isStart { get; set; }

	public bool isLoop => false;

	public void OnReset()
	{
		End();
		((IAnimatorTimelineBehavior)this).isStart = false;
		if (m_currentWrap.IsValid())
		{
			EntitySoundUtility.Stop(m_entity, m_currentWrap);
		}
		m_currentWrap = default;
		m_entity = null;
	}

	public void Initialize(EntityHandle entity, AnimatorTimelineBehaviorData data)
	{
		m_entity = entity;
		m_data = data as AnimatorTimelineFrameFootAudioBehaviorData;
		AliveEntity entity2 = m_entity.GetEntity<AliveEntity>();
		if (entity2 != null)
		{
			string eventName = (EntityUtility.IsPlayerCampMainControl(entity2.data) ? m_data.audioEvent : m_data.audioEvent_3P);
			m_currentWrap = EntitySoundUtility.CreateManaged(m_entity, eventName);
		}
	}

	private string GetSwitchName(CollisionSoundTag tag, Vector3 worldPos, out uint grassIndex)
	{
		grassIndex = 0u;
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null || !entity.IsValid())
		{
			if (tag.SoundNameVString.isValid)
			{
				return tag.SoundNameVString.value;
			}
			return tag.soundName;
		}
		WorldSceneManager.GetFootstepInfoIndex(worldPos, out var footstepIndex, out grassIndex);
		if (tag.isTerrain)
		{
			if (footstepIndex != 0)
			{
				return AudioManager.GetSwitchNameById(footstepIndex);
			}
			return null;
		}
		if (tag.SoundNameVString.isValid)
		{
			return tag.SoundNameVString.value;
		}
		return tag.soundName;
	}

	public void Start()
	{
		End();
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity != null && entity.IsValid() && (entity is HeroEntity || entity is PetEntity || entity is MountEntity))
		{
			float waterDepth = entity.data.characterControlProperty.waterDepth;
			if (waterDepth > 0f)
			{
				PlayWaterAudio(waterDepth);
			}
			else
			{
				if (entity.transform == null)
				{
					return;
				}
				CollisionSoundTag collisionSoundTag = PhysicalUtility.CheckAudioTerrain(entity.transform.position + Vector3.up, _maxDistance: m_data.ignoreDistance ? 100 : 4, _direction: Vector3.down, ignoreDistance: m_data.ignoreDistance, point: out var point, _srcPos: entity.transform.position);
				if (collisionSoundTag == null)
				{
					return;
				}
				string text = GetSwitchName(collisionSoundTag, point, out var grassIndex);
				if (m_currentGrassIndex != grassIndex)
				{
					m_currentGrassIndex = grassIndex;
					string switchState = ((grassIndex != 0) ? "Grass_On" : "Grass_Off");
					AudioManager.SetSwitchState("Switch_Grass", switchState, entity.transform.gameObject);
				}
				if (string.IsNullOrEmpty(text))
				{
					text = "Dirt";
				}
				if (!text.Equals(m_currentGroundMaterial))
				{
					m_currentGroundMaterial = text;
					AudioManager.SetSwitchState("Switch_Ground_Material", text, entity.transform.gameObject);
				}
				if (m_currentWrap.IsValid())
				{
					if (m_currentWrap.MaxAttenuationDistance > 0f)
					{
						m_currentWrap.SetPositionTransform(entity.transform.gameObject.transform);
					}
					m_currentWrap.Play();
				}
			}
		}
		else if (m_currentWrap.IsValid())
		{
			m_currentWrap.Play();
		}
	}

	private void PlayWaterAudio(float waterDepth)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity != null && entity.IsValid())
		{
			float num = entity.data.characterControlProperty.MinSwimmingDepth();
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
			if (!text.Equals(m_currentGroundMaterial))
			{
				m_currentGroundMaterial = text;
				AudioManager.SetSwitchState("Switch_Ground_Material", text, m_currentWrap.GameObjectID);
			}
			if (m_currentWrap.MaxAttenuationDistance > 0f)
			{
				m_currentWrap.SetPositionTransform(entity.transform.gameObject.transform);
			}
			if (m_currentWrap.IsValid())
			{
				m_currentWrap.Play();
			}
		}
	}

	public void Update(int frame)
	{
	}

	public void End()
	{
		if (m_currentWrap.IsValid())
		{
			if (m_data.withTimeline && !m_data.fadeOut)
			{
				m_currentWrap.Stop();
			}
			else if (m_data.fadeOut)
			{
				m_currentWrap.SetStopTransitionDuration(m_data.fadeOutDuration);
			}
		}
	}

	public void Evaluate(int frame)
	{
	}

	public void Stop()
	{
		End();
	}

	public void PreStop()
	{
	}
}
