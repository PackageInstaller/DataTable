using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class ClientInteractOccupySystem : MonoUpdateSystemBase<Game>
{
	private static readonly IMatcher sMatcher = Matcher<Game>.AllOf<InteractOccupyComponent>().NoneOfTags(17, 18);

	private IGroup mGroup;

	public override bool ExecuteInOBMode => false;

	public ClientInteractOccupySystem()
		: base((IMatcher)null)
	{
	}

	public override void MonoUpdate(float deltaTime)
	{
		World world = GetWorld();
		Entity entity = PawnUtil.LocalRoleEntity(world);
		if (entity == null)
		{
			return;
		}
		bool flag = false;
		if (mGroup == null)
		{
			mGroup = GetContext<Game>().GetGroup(sMatcher);
		}
		Entity[] entities = mGroup.GetEntities();
		foreach (Entity entity2 in entities)
		{
			CombatActorInteract combatActor = PawnUtil.GetCombatActor<CombatActorInteract>(entity2);
			if (999 == combatActor.GetInstanceXls().HudDisplay)
			{
				CalcRuntimeValue(world, entity2);
				if (!flag)
				{
					flag = DoShowUI(world, entity, entity2);
				}
			}
		}
	}

	private void CalcRuntimeValue(World _world, Entity _interactEntity)
	{
		InteractOccupyComponent component = _interactEntity.GetComponent<InteractOccupyComponent, Game>();
		float num = component.FrameChangeFix * component.GetConfigChangeSpd();
		float num2 = component.RemainValue;
		float num3 = component.RuntimeValue;
		if (num2 > num3)
		{
			if (num > 0f)
			{
				float num4 = math.clamp((num2 - num3) / num + 1f, 1f, 2.5f);
				num3 += num * _world.ConstantCommandFrameInterval * num4;
				if (num3 > num2)
				{
					num3 = num2;
				}
			}
			else
			{
				float num5 = math.clamp(1f - (num2 - num3) / (0f - num), 0.1f, 0.6f);
				num3 += num * _world.ConstantCommandFrameInterval * num5;
				if (num3 < 0f)
				{
					num3 = 0f;
				}
			}
		}
		else if (num2 < num3)
		{
			if (num < 0f)
			{
				float num6 = math.clamp((num3 - num2) / (0f - num) + 1f, 1f, 2.5f);
				num3 += num * _world.ConstantCommandFrameInterval * num6;
				if (num3 < num2)
				{
					num3 = num2;
				}
			}
			else
			{
				float num7 = math.clamp(1f - (num3 - num2) / num, 0.1f, 0.6f);
				num3 += num * _world.ConstantCommandFrameInterval * num7;
				if (num3 > (float)component.GetConfigMaxCount())
				{
					num3 = component.GetConfigMaxCount();
				}
			}
		}
		component.RuntimeValue = num3;
	}

	private bool DoShowUI(World _world, Entity _localRole, Entity _interactEntity)
	{
		if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("OverheatBarPanelController"))
		{
			return true;
		}
		BoundaryListenerComponent component = _interactEntity.GetComponent<BoundaryListenerComponent, Game>();
		if (component == null)
		{
			return false;
		}
		if (!component.CheckInBoundary(_localRole))
		{
			return false;
		}
		InteractOccupyUIParamData param = new InteractOccupyUIParamData(_interactEntity.ID, 2);
		MonoSingleton<UIViewManager>.Instance.OpenScreen("OverheatBarPanelController", param);
		return true;
	}
}
