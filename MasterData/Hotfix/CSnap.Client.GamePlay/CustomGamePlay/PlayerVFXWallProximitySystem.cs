using CSnap.Client;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class PlayerVFXWallProximitySystem : SystemBase, IMonoUpdateSystem, ISystem, IInitializeSystem
{
	private CameraControllerComponent _cameraController;

	private Entity _localRoleEntity;

	private VFXService _vfxService;

	public void Initialize()
	{
		_vfxService = GetWorld().GetService<IVFXService>("VFXService") as VFXService;
	}

	public void MonoUpdate(float deltaTime)
	{
		World world = GetWorld();
		if (world == null || !world.IsRunning())
		{
			return;
		}
		if (_localRoleEntity == null)
		{
			_localRoleEntity = PawnUtil.LocalRoleEntity(world);
			if (_localRoleEntity == null)
			{
				return;
			}
		}
		if (_cameraController == null)
		{
			_cameraController = _localRoleEntity.GetComponent<CameraControllerComponent, Game>();
			if (_cameraController == null)
			{
				return;
			}
		}
		foreach (long attachedToPlayerVFX in VFXBase.AttachedToPlayerVFXs)
		{
			if (_vfxService.GetVFX(world, attachedToPlayerVFX) is VFXBase vFXBase && (vFXBase.cullingPriority & VFXBase.CullingPriority.IgnoreWallProximityCulling) == 0)
			{
				vFXBase.WallProximityCullingVisible = _cameraController.CurrentRoleAlpha >= 0.05f;
			}
		}
	}
}
