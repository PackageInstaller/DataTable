using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class ClientPlayerZoomCullingSystem : SystemBase, IExecuteSystem, ISystem, IInitializeSystem
{
	private EWeaponUpperAdditiveStateType _lastWeaponFsmUpperAdditiveState;

	private VFXService _vfxService;

	public void Initialize()
	{
		_lastWeaponFsmUpperAdditiveState = EWeaponUpperAdditiveStateType.None;
		_vfxService = GetWorld().GetService<IVFXService>("VFXService") as VFXService;
	}

	public void Execute()
	{
		World world = GetWorld();
		EWeaponUpperAdditiveStateType currentPlayerWeaponAdditiveStateType = PawnUtil.GetCurrentPlayerWeaponAdditiveStateType(world);
		EWeaponUpperAdditiveStateType lastWeaponFsmUpperAdditiveState = _lastWeaponFsmUpperAdditiveState;
		if (currentPlayerWeaponAdditiveStateType == lastWeaponFsmUpperAdditiveState)
		{
			return;
		}
		_lastWeaponFsmUpperAdditiveState = currentPlayerWeaponAdditiveStateType;
		foreach (long attachedToPlayerVFX in VFXBase.AttachedToPlayerVFXs)
		{
			if (_vfxService.GetVFX(world, attachedToPlayerVFX) is VFXBase vFXBase)
			{
				if ((vFXBase.cullingPriority & VFXBase.CullingPriority.IgnoreZoomCulling) != 0)
				{
					vFXBase.ZoomVisible = true;
				}
				else if (currentPlayerWeaponAdditiveStateType == EWeaponUpperAdditiveStateType.Zooming || currentPlayerWeaponAdditiveStateType == EWeaponUpperAdditiveStateType.ZoomingRecover || currentPlayerWeaponAdditiveStateType == EWeaponUpperAdditiveStateType.AdsActive)
				{
					vFXBase.ZoomVisible = false;
				}
				else
				{
					vFXBase.ZoomVisible = true;
				}
			}
		}
	}
}
