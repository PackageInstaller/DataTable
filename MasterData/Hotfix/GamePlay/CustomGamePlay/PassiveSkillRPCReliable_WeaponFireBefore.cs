namespace CustomGamePlay;

public class PassiveSkillRPCReliable_WeaponFireBefore : PassiveSkillRPCReliable
{
	public int Param_1;

	public int FireTokenIndex;

	public uint WeaponEntityID;

	public override void OnReset()
	{
		base.OnReset();
		Param_1 = 0;
		FireTokenIndex = 0;
		WeaponEntityID = 0u;
	}
}
