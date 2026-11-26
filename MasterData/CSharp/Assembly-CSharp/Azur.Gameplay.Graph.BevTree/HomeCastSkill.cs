using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Azur.Gameplay.Graph.BevTree;

[Name("释放劳作技能", 0)]
[Description("释放劳作技能")]
public class HomeCastSkill : HomeUpdateBaseAction
{
	[Name("技能ID", 0)]
	public BBParameter<int> laborSkillId;

	private bool m_skillEnd;

	private bool m_lastLookAtEnable;

	protected override string info => $"释放劳作技能 [{laborSkillId}]";

	protected override EStartStatus OnStart()
	{
		m_skillEnd = false;
		m_lastLookAtEnable = entity.GetEntity<AliveEntity>().data.characterControlProperty.GetLookAtControllerEnable();
		if (m_lastLookAtEnable)
		{
			entity.GetEntity<AliveEntity>().data.characterControlProperty.SetLookAtControllerEnable(isEnable: false);
		}
		entity.GetEntity<AliveEntity>().data.animator?.SetInteger(AnimParamHash.MoveStateEnum, 0);
		SkillUtility.CastSkill(entity, laborSkillId.value);
		PlayVoice();
		return EStartStatus.Running;
	}

	protected override bool OnPlay()
	{
		if (entity.GetEntity<AliveEntity>().data.skillSyncInfo.curSkillId == laborSkillId.value)
		{
			return true;
		}
		EndAction();
		return false;
	}

	protected override void OnEnd(bool interrupted)
	{
		if (entity != null)
		{
			if (interrupted)
			{
				SkillUtility.StopSkill(entity);
			}
			if (m_lastLookAtEnable)
			{
				entity.GetEntity<AliveEntity>().data.characterControlProperty.SetLookAtControllerEnable(isEnable: true);
			}
		}
	}

	private void PlayVoice()
	{
		switch (laborSkillId.value)
		{
		case 600001:
			AliveVoiceManager.PlayVoice(AliveVoiceManager.VoiceType.EVoiceHomePetIdle, entity);
			break;
		case 609999:
			AliveVoiceManager.PlayVoice(AliveVoiceManager.VoiceType.EVoiceHomePetHungry, entity);
			break;
		case 600003:
			AliveVoiceManager.PlayVoice(AliveVoiceManager.VoiceType.EVoiceHomePetHappy, entity);
			break;
		case 600004:
			AliveVoiceManager.PlayVoice(AliveVoiceManager.VoiceType.EVoiceHomePetSleep, entity);
			break;
		}
	}
}
