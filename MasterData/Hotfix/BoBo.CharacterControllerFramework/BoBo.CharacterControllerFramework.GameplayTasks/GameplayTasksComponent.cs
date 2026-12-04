using UnityEngine;

namespace BoBo.CharacterControllerFramework.GameplayTasks;

public class GameplayTasksComponent : MonoBehaviour, IGameplayTaskOwnerInterface
{
	public GameplayTasksComponent GetGameplayTasksComponent(GameplayTask Task)
	{
		return this;
	}

	public void OnGameplayTaskActivated(GameplayTask Task)
	{
	}

	public void OnGameplayTaskInitialized(GameplayTask Task)
	{
	}
}
