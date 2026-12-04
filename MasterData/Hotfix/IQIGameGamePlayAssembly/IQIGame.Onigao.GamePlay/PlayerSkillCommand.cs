using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class PlayerSkillCommand : PlayerCommand
{
	public int skillID;

	public bool cancel;

	public override EPlayerCommandType type => EPlayerCommandType.Skill;

	public void Initialize(int nSkillID, bool bCancel)
	{
		skillID = nSkillID;
		cancel = bCancel;
	}

	public override void Execute(UnitView entity)
	{
		PlayerOrderComponent component = entity.GetComponent<PlayerOrderComponent>(ETComponentType.PlayerOrderComponent);
		if (!cancel && skillID >= 0)
		{
			component.Cast(skillID);
		}
		else
		{
			component.Cancel(skillID);
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		skillID = 0;
		cancel = false;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
