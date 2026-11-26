using Azur.Gameplay.Core.Asset;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.ResoucesStrategy;

public class ResStrategyProfilerWindow : MonoBehaviour
{
	[Header("UI References")]
	public ResStrategyPanel StrategyPanel;

	private static GameObject WindowRoot;

	private bool isOpen;

	public static ResStrategyProfilerWindow Create()
	{
		WindowRoot = PrefabManager.Instance.Instantiate("Program/GM/ResStrategy/ResStrategyProfilerWindow.prefab");
		Object.DontDestroyOnLoad(WindowRoot);
		return WindowRoot.GetComponent<ResStrategyProfilerWindow>();
	}

	private void Start()
	{
		if (StrategyPanel != null)
		{
			StrategyPanel.Initialize();
		}
	}

	public void Show()
	{
		if (WindowRoot != null)
		{
			WindowRoot.SetActive(value: true);
		}
		else
		{
			gameObject.SetActive(value: true);
		}
		isOpen = true;
		if (StrategyPanel != null)
		{
			StrategyPanel.Initialize();
		}
	}

	public void Close()
	{
		if (WindowRoot != null)
		{
			WindowRoot.SetActive(value: false);
		}
		else
		{
			gameObject.SetActive(value: false);
		}
		isOpen = false;
	}

	public bool IsOpen()
	{
		if (WindowRoot != null)
		{
			if (isOpen)
			{
				return WindowRoot.activeSelf;
			}
			return false;
		}
		if (isOpen)
		{
			return gameObject.activeSelf;
		}
		return false;
	}
}
