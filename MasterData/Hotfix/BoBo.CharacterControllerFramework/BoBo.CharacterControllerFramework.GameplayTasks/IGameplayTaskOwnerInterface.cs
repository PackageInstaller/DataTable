namespace BoBo.CharacterControllerFramework.GameplayTasks;

public interface IGameplayTaskOwnerInterface
{
	GameplayTasksComponent GetGameplayTasksComponent(GameplayTask Task);

	uint GetGameplayTaskDefaultPriority()
	{
		return FGameplayTasks.DefaultPriority;
	}

	void OnGameplayTaskInitialized(GameplayTask Task)
	{
	}

	void OnGameplayTaskActivated(GameplayTask Task)
	{
	}
}
