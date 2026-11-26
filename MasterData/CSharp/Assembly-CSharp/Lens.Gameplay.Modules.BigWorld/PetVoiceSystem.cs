using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetVoiceSystem : AliveVoiceSystem, IUpdate
{
	protected override bool InBattleField => petEntity.data.IsPresent();

	private PetEntity petEntity => m_entity.GetEntity<PetEntity>();

	public bool staticBeforeUpdateCondition { get; }

	public bool staticLateUpdateCondition => true;

	public override async UniTask Initialize(EntityHandle entity)
	{
		base.Initialize(entity);
		m_transmitFunc.Add(210, OnPetHideShowClick);
		m_voice = entity.GetEntity<AliveEntity>().data.configId.ToString();
	}

	protected override void OnHurt(float value, float nowHp, float maxHp)
	{
		PlayVoice(AliveVoiceManager.VoiceType.EVoicePetHurt);
	}

	protected override void OnDanger(float value, float nowHp, float maxHp)
	{
		TDBattleMessageUnitrule voiceUnitRule = AliveVoiceManager.GetVoiceUnitRule(AliveVoiceManager.VoiceType.EVoicePetLowHP);
		if (!(voiceUnitRule == null) && voiceUnitRule.GetEventParameter().Count >= 1 && petEntity.data.IsPresent())
		{
			float num = (float)voiceUnitRule.GetEventParameter().get_Item(0) / 10000f;
			if (MyMath.Max(0, nowHp - value) / maxHp < num)
			{
				PlayVoice(AliveVoiceManager.VoiceType.EVoicePetLowHP);
			}
		}
	}

	private void OnPetHideShowClick(ITransmitArgs args)
	{
		MediaPackUtility.CustomMediaPackPlay(m_entity, petEntity.data.IsPresent() ? EMediaPackBattleEvent.PetSwitchExit : EMediaPackBattleEvent.PetSwitchEnter);
	}

	public void OnBeforeUpdate()
	{
	}

	public void OnUpdate()
	{
	}

	public void OnUpdateDeltaTime(float deltaTime)
	{
	}

	public void OnLateUpdate()
	{
	}
}
