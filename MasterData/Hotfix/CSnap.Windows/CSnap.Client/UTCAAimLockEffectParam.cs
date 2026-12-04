using CSnap.Core;
using CustomGamePlay;

namespace CSnap.Client;

public class UTCAAimLockEffectParam : UTCAParamBase
{
	public bool ChangeCrossHairState;

	public World World;

	public AimHelperDataComponent Component;

	public override void Reset()
	{
		ChangeCrossHairState = false;
		Component = null;
		base.Reset();
	}
}
