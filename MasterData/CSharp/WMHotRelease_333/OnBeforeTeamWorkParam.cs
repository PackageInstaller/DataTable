public class OnBeforeTeamWorkParam : IParam
{
	public BaseUnitCtrl Attacker;

	public BaseUnitCtrl Target;

	public bool Ignore;

	public override void Clear()
	{
		Attacker = null;
		Target = null;
		Ignore = false;
	}
}
