namespace CustomGamePlay;

[PreallocateVFXParam(50)]
public class VFXSkillEffectSpawnParam : VFXBaseSpawnParam
{
	public int skillID;

	public override void Reset()
	{
		base.Reset();
	}
}
