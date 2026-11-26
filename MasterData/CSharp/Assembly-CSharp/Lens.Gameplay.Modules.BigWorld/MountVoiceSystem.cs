using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;

namespace Lens.Gameplay.Modules.BigWorld;

public class MountVoiceSystem : AliveVoiceSystem, IUpdate
{
	protected override bool InBattleField => true;

	private MountEntity mountEntity => m_entity.GetEntity<MountEntity>();

	public bool staticBeforeUpdateCondition { get; }

	public bool staticLateUpdateCondition => false;

	public override async UniTask Initialize(EntityHandle entity)
	{
		base.Initialize(entity);
		m_transmitFunc.Add(210, OnPetHideShowClick);
		m_transmitFunc.Add(141, OnChangeControlConfig);
		m_voice = entity.GetEntity<AliveEntity>().data.configId.ToString();
	}

	private void OnChangeControlConfig(ITransmitArgs obj)
	{
		if (obj is ChangeControlConfigArgs { configType: ChangeControlConfigArgs.ControlConfigType.MountFly })
		{
			AliveVoiceManager.PlayVoice(AliveVoiceManager.VoiceType.EVoiceMountFly, mountEntity.data.rider);
		}
	}

	protected override void OnHurt(float value, float nowHp, float maxHp)
	{
		PlayVoice(AliveVoiceManager.VoiceType.EVoicePetHurt);
	}

	protected override void OnDanger(float value, float nowHp, float maxHp)
	{
		TDBattleMessageUnitrule voiceUnitRule = AliveVoiceManager.GetVoiceUnitRule(AliveVoiceManager.VoiceType.EVoicePetLowHP);
		if (!(voiceUnitRule == null) && voiceUnitRule.GetEventParameter().Count >= 1)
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
		MediaPackUtility.CustomMediaPackPlay(m_entity, EMediaPackBattleEvent.PetSwitchEnter);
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
