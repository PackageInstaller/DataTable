using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class IdleState : BaseGroundState
{
	private float m_stayVoiceDuration;

	public override void Initialize(EntityHandle entityHandle)
	{
		base.Initialize(entityHandle);
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override void OnUpdate()
	{
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override void Enter(IFsmArgs args)
	{
		base.Enter(args);
		m_stayVoiceDuration = 0f;
	}

	public override void Leave(long toStateId)
	{
		base.Leave(toStateId);
	}

	public override void OnLateUpdate()
	{
		base.OnLateUpdate();
		if (BattleManager.IsInBattle(m_entity) || KiboDuelAPI.IsInKiBoDuel() || AzurWorld.StoryMgr.IsPlaying)
		{
			return;
		}
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null || !entity.data.controlProperty.show)
		{
			return;
		}
		m_stayVoiceDuration += blackBoard.deltaTime;
		TDBattleMessageUnitrule voiceUnitRule = AliveVoiceManager.GetVoiceUnitRule(AliveVoiceManager.VoiceType.EVoiceIdle);
		if (voiceUnitRule.GetEventParameter().Count >= 1)
		{
			float num = (float)voiceUnitRule.GetEventParameter().get_Item(0) / 1000f;
			if (m_stayVoiceDuration >= num)
			{
				m_stayVoiceDuration = 0f;
				MountEntity entity2 = p_MountEntity.GetEntity<MountEntity>();
				AliveVoiceManager.PlayVoice(AliveVoiceManager.VoiceType.EVoiceIdle, entity2.data.rider);
			}
		}
	}

	protected override void EnterDefaultPose()
	{
	}

	public override Vector3 CalcDesiredVelocity()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null || !entity.data.controlProperty.canMove)
		{
			return Vector3.zero;
		}
		return base.CalcDesiredVelocity();
	}
}
