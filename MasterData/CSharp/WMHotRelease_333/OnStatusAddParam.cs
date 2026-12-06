public class OnStatusAddParam : IParam
{
	public BaseUnitCtrl Attacker;

	public BaseUnitCtrl Target;

	public MapGridItemCtrl GridTarget;

	public int StatusId;

	public int Duration;

	public bool IsImmune;

	public bool IsAddLayer;

	public PerformData PerformData;
}
