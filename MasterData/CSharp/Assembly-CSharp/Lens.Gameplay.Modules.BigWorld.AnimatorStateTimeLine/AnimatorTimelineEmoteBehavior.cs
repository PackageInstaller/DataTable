using Azur.Gameplay.PlayerModule;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

public class AnimatorTimelineEmoteBehavior : IAnimatorTimelineBehavior, IClass
{
	private AnimatorTimelineEmoteBehaviorData m_data;

	private EmoteIndexType m_emoteIndexType;

	private bool m_separateConfig;

	private EmoteIndexType m_eyeEmote;

	private EmoteIndexType m_mouthEmote;

	private EntityHandle m_entity;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public AnimatorTimelineBehaviorData data => m_data;

	public int startFrame { get; set; }

	public int endFrame { get; set; }

	public bool isStart { get; set; }

	public bool isLoop => false;

	public void OnReset()
	{
		m_emoteIndexType = EmoteIndexType.Normal;
		KiboExpression kiboExpression = m_entity.GetEntity<AliveEntity>()?.model?.Get<KiboExpression>();
		if (!(kiboExpression == null))
		{
			kiboExpression?.RemoveEyeAndMouthLayer(KiboExpression.EEmoteLayer.AnimTimeline);
			m_entity = null;
		}
	}

	public void Initialize(EntityHandle entity, AnimatorTimelineBehaviorData data)
	{
		m_data = data as AnimatorTimelineEmoteBehaviorData;
		m_entity = entity;
		m_emoteIndexType = m_data.moteIndexType;
		m_separateConfig = m_data.separateConfig;
		m_eyeEmote = m_data.eyeEmote;
		m_mouthEmote = m_data.mouthEmote;
	}

	public void Start()
	{
		KiboExpression kiboExpression = m_entity.GetEntity<AliveEntity>()?.model.Get<KiboExpression>();
		if (kiboExpression == null)
		{
			return;
		}
		if (m_data.mountFoodToFaceConfigsEnabled)
		{
			EMountStaminaType currentMountStaminaType = AzurWorld.mountMgr.GetCurrentMountStaminaType(AzurWorld.mountMgr.GetCurrentMountCurrentSatiety(), AzurWorld.mountMgr.GetCurrentMountMaxSatiety());
			if (m_data.mountFoodToFaceConfigs != null)
			{
				for (int i = 0; i < m_data.mountFoodToFaceConfigs.Count; i++)
				{
					if (m_data.mountFoodToFaceConfigs.get_Item(i).staminaType == currentMountStaminaType)
					{
						m_emoteIndexType = m_data.mountFoodToFaceConfigs.get_Item(i).moteIndexType;
						m_separateConfig = m_data.mountFoodToFaceConfigs.get_Item(i).separateConfig;
						m_eyeEmote = m_data.mountFoodToFaceConfigs.get_Item(i).eyeEmote;
						m_mouthEmote = m_data.mountFoodToFaceConfigs.get_Item(i).mouthEmote;
						break;
					}
				}
			}
		}
		if (m_separateConfig)
		{
			kiboExpression.SetEye((int)m_eyeEmote, KiboExpression.EEmoteLayer.AnimTimeline);
			kiboExpression.SetMouth((int)m_mouthEmote, KiboExpression.EEmoteLayer.AnimTimeline);
		}
		else
		{
			kiboExpression.SetEyeAndMouth((int)m_emoteIndexType, KiboExpression.EEmoteLayer.AnimTimeline);
		}
	}

	public void Update(int frame)
	{
	}

	public void End()
	{
	}

	public void Evaluate(int frame)
	{
	}

	public void Stop()
	{
	}

	public void PreStop()
	{
	}
}
