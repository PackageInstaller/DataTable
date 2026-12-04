using CSnap.Core;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;

namespace CSnap.Client;

public class HudDataManager : XSingleton<HudDataManager>
{
	private Entity _roleEntity;

	private Entity _weaponEntity;

	public Entity GetCurrentRoleEntity()
	{
		return _roleEntity;
	}

	public Entity GetCurrentWeaponEntity()
	{
		return _weaponEntity;
	}

	public void Tick(World world, float deltaTime)
	{
		if (!world.IsStandalone)
		{
			OnHUDCurrentRoleWeaponChanged_Client(world);
		}
	}

	private void OnHUDCurrentRoleWeaponChanged_Client(World world)
	{
		_roleEntity = PawnUtil.LocalRoleEntity(world);
		if (_roleEntity != null)
		{
			Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(_roleEntity, world);
			if (currentWeaponEntity != _weaponEntity)
			{
				world?.GetService<IMessageSystem>("MessageService")?.DoBroadCast(4020u, currentWeaponEntity.ID);
			}
			_weaponEntity = currentWeaponEntity;
		}
	}

	public void OnShutdown()
	{
		_roleEntity = null;
		_weaponEntity = null;
	}

	protected override void OnDispose()
	{
		_roleEntity = null;
		_weaponEntity = null;
	}
}
