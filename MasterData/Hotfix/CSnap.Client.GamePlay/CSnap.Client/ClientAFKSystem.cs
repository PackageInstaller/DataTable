using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class ClientAFKSystem : AFKSystem
{
	private IInputService _inputService;

	private const float SendInterval = 5f;

	private float _sendTimer;

	public ClientAFKSystem()
		: base(Matcher.AllOfTags(5)?.NoneOfTags(13))
	{
	}

	public override void Initialize()
	{
		base.Initialize();
		_inputService = GetWorld().GetService<IInputService>(EServiceType.Input);
		_sendTimer = 0f;
	}

	public override void Execute()
	{
		World world = GetWorld();
		Entity[] entities = m_Context.GetEntities(m_Matcher);
		AFKComponent singletonComponent = world.GetSingletonComponent<AFKComponent>();
		Entity[] array = entities;
		foreach (Entity entity in array)
		{
			PlayerPropertyAvartarComponent component = entity.GetComponent<PlayerPropertyAvartarComponent, Game>();
			if (component == null || component.AFKCheck == 99)
			{
				continue;
			}
			PlayerInputComponent component2 = entity.GetComponent<PlayerInputComponent, Game>();
			PlayerCurrentRoleComponent component3 = entity.GetComponent<PlayerCurrentRoleComponent, Game>();
			if (component2 == null || component3 == null)
			{
				continue;
			}
			Entity entity2 = world.GetEntity(component3.CurrentRoleEntityId);
			if (entity2 == null)
			{
				continue;
			}
			if (PawnUtil.IsDead(entity2))
			{
				if (!singletonComponent.deadIgnoreWarn)
				{
					singletonComponent.deadIgnoreWarn = true;
					if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("AFKWarningPanelController"))
					{
						MonoSingleton<UIViewManager>.Instance.CloseScreen("AFKWarningPanelController");
					}
				}
				continue;
			}
			if (singletonComponent.deadIgnoreWarn)
			{
				singletonComponent.deadIgnoreWarn = false;
			}
			TransformRotationComponent component4 = entity2.GetComponent<TransformRotationComponent, Game>();
			if (component4 == null)
			{
				continue;
			}
			bool num = IsMove(component2) | IsButtonClick(component2) | IsRotate(entity.ID, singletonComponent, component4);
			float value = 0f;
			if (num)
			{
				_sendTimer = 0f;
			}
			else
			{
				singletonComponent.timeDic.TryGetValue(entity.ID, out var value2);
				value = value2 + world.ConstantCommandFrameInterval;
			}
			singletonComponent.lastAimRotation.set_Item(entity.ID, component4.LogicRotation);
			singletonComponent.timeDic.set_Item(entity.ID, value);
			if (_inputService == null)
			{
				_inputService = world.GetService<IInputService>(EServiceType.Input);
			}
			if (!num)
			{
				_sendTimer += world.ConstantCommandFrameInterval;
				if (_sendTimer >= 5f && _inputService.TouchCount() > 0 && !singletonComponent.receiveKick)
				{
					AFKUtility.SendAfkInputMsg(world, entity.ID);
					_sendTimer = 0f;
				}
			}
			if (_inputService.TouchCount() > 0)
			{
				if (singletonComponent.receiveWarn && MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("AFKWarningPanelController"))
				{
					MonoSingleton<UIViewManager>.Instance.CloseScreen("AFKWarningPanelController");
				}
				singletonComponent.receiveWarn = false;
			}
			else if (singletonComponent.receiveWarn && !MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("AFKWarningPanelController"))
			{
				MonoSingleton<UIViewManager>.Instance.OpenScreen("AFKWarningPanelController");
			}
		}
	}
}
