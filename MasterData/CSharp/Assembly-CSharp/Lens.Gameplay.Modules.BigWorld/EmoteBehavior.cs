using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(60)]
public class EmoteBehavior : SkillBehaviorBase
{
	private ConfigEmoteBehaviorData m_data;

	private EmoteIndexType m_emoteIndexType;

	private bool m_resetToNormal;

	private EntityHandle m_entity;

	private bool m_separateConfig;

	private EmoteIndexType m_eyeEmote;

	private EmoteIndexType m_mouthEmote;

	public override string behaviorName { get; set; } = "EmoteBehavior";

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_data = data.ReadAs<ConfigEmoteBehaviorData>();
		m_entity = entity;
		m_emoteIndexType = m_data.emoteIndexType;
		m_resetToNormal = m_data.resetToNormal;
		m_separateConfig = m_data.separateConfig;
		m_eyeEmote = m_data.eyeEmote;
		m_mouthEmote = m_data.mouthEmote;
	}

	public override void Start()
	{
		base.Start();
		KiboExpression kiboExpression = m_entity.GetEntity<AliveEntity>().model.Get<KiboExpression>();
		if (!(kiboExpression == null))
		{
			if (m_separateConfig)
			{
				kiboExpression.SetEye((int)m_eyeEmote, KiboExpression.EEmoteLayer.High);
				kiboExpression.SetMouth((int)m_mouthEmote, KiboExpression.EEmoteLayer.High);
			}
			else
			{
				kiboExpression.SetEyeAndMouth((int)m_emoteIndexType, KiboExpression.EEmoteLayer.High);
			}
		}
	}

	public override void End()
	{
		base.End();
		StopEmote();
	}

	private void StopEmote()
	{
		KiboExpression kiboExpression = m_entity.GetEntity<AliveEntity>().model.Get<KiboExpression>();
		if (!(kiboExpression == null) && m_resetToNormal)
		{
			kiboExpression.RemoveEyeAndMouthLayer(KiboExpression.EEmoteLayer.High);
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		m_data = default;
	}
}
