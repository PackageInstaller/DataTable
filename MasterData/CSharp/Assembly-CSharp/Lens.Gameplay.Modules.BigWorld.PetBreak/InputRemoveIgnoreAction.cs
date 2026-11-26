namespace Lens.Gameplay.Modules.BigWorld.PetBreak;

public class InputRemoveIgnoreAction : EntityAction
{
	public bool m_isFinished;

	public override void OnEnter()
	{
		PlayerEntity entity = EntityManager.MainPlayer.GetEntity<PlayerEntity>();
		int intParameter = p_blackBoard.GetIntParameter("ignoreMoveHandle");
		int intParameter2 = p_blackBoard.GetIntParameter("ignoreJumpHandle");
		int intParameter3 = p_blackBoard.GetIntParameter("ignoreAttackHandle");
		int intParameter4 = p_blackBoard.GetIntParameter("ignoreEvadeHandle");
		int intParameter5 = p_blackBoard.GetIntParameter("ignoreSkillHandle");
		int intParameter6 = p_blackBoard.GetIntParameter("ignoreUltimateSkillHandle");
		int intParameter7 = p_blackBoard.GetIntParameter("ignorePetSkillHandle");
		int intParameter8 = p_blackBoard.GetIntParameter("ignorePetCatchHandle");
		entity.data.RemovePlayerSkillInputIgnore(EPlayerInputType.ignoreMove, intParameter);
		entity.data.RemovePlayerSkillInputIgnore(EPlayerInputType.ignoreJump, intParameter2);
		entity.data.RemovePlayerSkillInputIgnore(EPlayerInputType.ignoreAttack, intParameter3);
		entity.data.RemovePlayerSkillInputIgnore(EPlayerInputType.ignoreEvade, intParameter4);
		entity.data.RemovePlayerSkillInputIgnore(EPlayerInputType.ignoreSkill, intParameter5);
		entity.data.RemovePlayerSkillInputIgnore(EPlayerInputType.ignoreUltimateSkill, intParameter6);
		entity.data.RemovePlayerSkillInputIgnore(EPlayerInputType.ignorePetSkill, intParameter7);
		entity.data.RemovePlayerSkillInputIgnore(EPlayerInputType.ignorePetCatch, intParameter8);
		m_isFinished = false;
	}

	public override void OnEnd()
	{
		base.OnEnd();
		m_isFinished = true;
	}

	public override bool IsFinished()
	{
		return true;
	}

	public override void OnReset()
	{
		if (!m_isFinished && p_blackBoard != null)
		{
			PlayerEntity playerEntity = EntityManager.MainPlayer?.GetEntity<PlayerEntity>();
			if (playerEntity != null)
			{
				int intParameter = p_blackBoard.GetIntParameter("ignoreMoveHandle");
				int intParameter2 = p_blackBoard.GetIntParameter("ignoreJumpHandle");
				int intParameter3 = p_blackBoard.GetIntParameter("ignoreAttackHandle");
				int intParameter4 = p_blackBoard.GetIntParameter("ignoreEvadeHandle");
				int intParameter5 = p_blackBoard.GetIntParameter("ignoreSkillHandle");
				int intParameter6 = p_blackBoard.GetIntParameter("ignoreUltimateSkillHandle");
				int intParameter7 = p_blackBoard.GetIntParameter("ignorePetSkillHandle");
				int intParameter8 = p_blackBoard.GetIntParameter("ignorePetCatchHandle");
				playerEntity.data.RemovePlayerSkillInputIgnore(EPlayerInputType.ignoreMove, intParameter);
				playerEntity.data.RemovePlayerSkillInputIgnore(EPlayerInputType.ignoreJump, intParameter2);
				playerEntity.data.RemovePlayerSkillInputIgnore(EPlayerInputType.ignoreAttack, intParameter3);
				playerEntity.data.RemovePlayerSkillInputIgnore(EPlayerInputType.ignoreEvade, intParameter4);
				playerEntity.data.RemovePlayerSkillInputIgnore(EPlayerInputType.ignoreSkill, intParameter5);
				playerEntity.data.RemovePlayerSkillInputIgnore(EPlayerInputType.ignoreUltimateSkill, intParameter6);
				playerEntity.data.RemovePlayerSkillInputIgnore(EPlayerInputType.ignorePetSkill, intParameter7);
				playerEntity.data.RemovePlayerSkillInputIgnore(EPlayerInputType.ignorePetCatch, intParameter8);
			}
		}
		m_isFinished = false;
		base.OnReset();
	}
}
