using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Managers.WorldScene.Retile;
using UnityEngine;

namespace Assets.Scripts.Gameplay.Manager.WorldScene.Retile;

public class MonoDebugRetile : MonoBehaviour
{
	public RetileConfigs Config;

	public Triggers Trigger;

	private void OnEnable()
	{
		RetileGlobalConfig.Config = Config;
	}

	private void Update()
	{
		UpdateTriggers();
	}

	private void UpdateTriggers()
	{
		if (Trigger.ReloadFile)
		{
			Trigger.ReloadFile = false;
			RetileGlobalConfig.Config = Config;
			Trigger.Retile = true;
		}
		if (Trigger.SaveFile)
		{
			Trigger.SaveFile = false;
			RetileDebugHelper.SaveConfig("");
		}
		if (Trigger.Retile)
		{
			Trigger.Retile = false;
			RetileGlobalConfig.Config = Config;
			WorldSceneManager.RetileByGlobalConfig();
		}
	}
}
