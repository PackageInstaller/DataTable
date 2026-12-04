#define LOG_PUBLISH
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public abstract class AFKSystem(IMatcher matcher) : ExecuteSystemBase<Game>(matcher), IInitializeSystem, ISystem
{
	protected float warningTime = 15f;

	protected float kickTime = 30f;

	private const int WARNING_ID = 91010;

	private const int KICK_ID = 91011;

	public virtual void Initialize()
	{
		World world = GetWorld();
		TbGameConst tbGameConst = (GameConfigManager.GetTables(world) ?? world.GetService<IPbConfigService>(EServiceType.PbConfig)?.GetTables())?.TbGameConst;
		if (tbGameConst == null)
		{
			Log.Error("[AFKSystem] Initialize failed: TbGameConst is null");
			return;
		}
		warningTime = tbGameConst.Get(91010).IntData;
		kickTime = tbGameConst.Get(91011).IntData;
	}

	protected bool IsButtonClick(PlayerInputComponent inputComponent)
	{
		return inputComponent.InputButtonMaskValue != 0;
	}

	protected bool IsRotate(uint playerEntityId, AFKComponent afkComponent, TransformRotationComponent? rotationComp)
	{
		bool result = false;
		if (rotationComp == null)
		{
			return result;
		}
		if (afkComponent.lastAimRotation.TryGetValue(playerEntityId, out var value))
		{
			float3 float5 = value - rotationComp.LogicRotation;
			result = math.abs(float5.x) > 1f;
			result |= math.abs(float5.y) > 1f;
			result |= math.abs(float5.z) > 1f;
		}
		return result;
	}

	protected bool IsMove(PlayerInputComponent inputComponent)
	{
		return !inputComponent.InputAxisMove.Equals(float2.zero);
	}
}
