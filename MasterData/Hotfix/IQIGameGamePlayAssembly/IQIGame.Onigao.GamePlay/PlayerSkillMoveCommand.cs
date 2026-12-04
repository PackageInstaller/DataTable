using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class PlayerSkillMoveCommand : PlayerCommand
{
	public Vector2 dir = Vector2.zero;

	public int skillID { get; private set; }

	public override EPlayerCommandType type => EPlayerCommandType.Skill;

	public void Initialize(Vector2 dir, int nSkillID)
	{
		skillID = nSkillID;
		this.dir = dir;
	}

	public override void Execute(UnitView entity)
	{
		entity.GetComponent<PlayerOrderComponent>(ETComponentType.PlayerOrderComponent).SkillMove(skillID, dir);
	}

	public override void OnReset()
	{
		base.OnReset();
		skillID = 0;
		dir = Vector2.zero;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
