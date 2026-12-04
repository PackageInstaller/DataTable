using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class PlayerInitWeaponComponent : BaseComponent
{
	internal GameModeInitWeaponData InitWeaponData;

	public override void OnReset()
	{
		if (InitWeaponData != null)
		{
			InitWeaponData.Reset();
		}
	}
}
