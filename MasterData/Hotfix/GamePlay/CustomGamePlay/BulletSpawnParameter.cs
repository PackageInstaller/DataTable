using CSnap.Core;

namespace CustomGamePlay;

public class BulletSpawnParameter : EntitySpawnParameters
{
	public BulletSpawnParameterStruct paramStruct;

	protected override void OnReset()
	{
		paramStruct.OnReset();
	}
}
