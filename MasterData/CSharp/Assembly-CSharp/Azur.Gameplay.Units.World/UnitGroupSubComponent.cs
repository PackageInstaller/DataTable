namespace Azur.Gameplay.Units.World;

public class UnitGroupSubComponent : AzurUnitComponent
{
	private ulong m_FollowHostWorldUnitId;

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
	}

	public void SetFollowHostWorldUnitId(ulong worldUnitId)
	{
		m_FollowHostWorldUnitId = worldUnitId;
	}
}
