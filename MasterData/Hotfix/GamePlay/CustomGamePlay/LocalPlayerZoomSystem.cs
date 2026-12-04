using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class LocalPlayerZoomSystem : PreExecuteSystemBase<Game>
{
	private const float defaultZoom = 1f;

	private const int constZoomConfigId = 35100;

	public override bool ExecuteInOBMode => false;

	public LocalPlayerZoomSystem()
		: base((IMatcher)null)
	{
	}

	protected override bool ExecuteRollback()
	{
		return false;
	}

	public override void PreExecute()
	{
		World world = GetWorld();
		Entity entity = PawnUtil.LocalRoleEntity(world);
		if (entity == null || PawnUtil.IsDisableInput(GetWorld()))
		{
			return;
		}
		PlayerAimViewComponent component = entity.GetComponent<PlayerAimViewComponent, Game>();
		if (component == null)
		{
			return;
		}
		GameConst gameConst = world.GetService<IPbConfigService>(EServiceType.PbConfig)?.GetTables()?.TbGameConst?.Get(35100);
		if (gameConst == null || gameConst.FloatArray == null || gameConst.FloatArray.Count < 6)
		{
			component.RawZoomMagnification = 1f;
			component.ZoomMagnification = 1f;
			return;
		}
		float num = gameConst.FloatArray[0];
		float b = gameConst.FloatArray[1];
		float a = gameConst.FloatArray[2];
		float num2 = gameConst.FloatArray[3];
		float num3 = gameConst.FloatArray[4];
		_ = gameConst.FloatArray[5];
		bool roleScalable = component.RoleScalable;
		bool weaponScalable = component.WeaponScalable;
		component.RoleScalable = RoleIsScalable(entity);
		component.WeaponScalable = WeaponIsScalable(world, entity);
		if (component.RoleScalable || component.WeaponScalable)
		{
			if (roleScalable != component.RoleScalable || weaponScalable != component.WeaponScalable)
			{
				component.RawZoomMagnification = num;
				component.ZoomMagnification = num;
			}
			float2 moveInputParam = GetWorld().GetService<IInputService>(EServiceType.Input).GetMoveInputParam(EInputParam.kFreeFOVZoomInput);
			float num4 = moveInputParam.x + moveInputParam.y;
			num4 *= num3;
			num4 = math.clamp(num4, -1f * num2, num2);
			float x = component.RawZoomMagnification + num4;
			x = math.clamp(x, a, b);
			component.RawZoomMagnification = x;
			component.ZoomMagnification = component.RawZoomMagnification;
		}
	}

	private bool RoleIsScalable(Entity entity)
	{
		MovementFSMComponent component = entity.GetComponent<MovementFSMComponent, Game>();
		if (component == null)
		{
			return false;
		}
		return component.SubMoveState == ESubMoveState.Idle_Casual;
	}

	private bool WeaponIsScalable(World world, Entity entity)
	{
		return WeaponStateUtil.GetWeaponIsAdsActiveState(PawnUtil.GetCurrentWeaponEntity(entity, world));
	}
}
