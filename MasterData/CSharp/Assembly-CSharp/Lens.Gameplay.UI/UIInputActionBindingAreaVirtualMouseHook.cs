using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.UI;

[DefaultExecutionOrder(1000)]
internal sealed class UIInputActionBindingAreaVirtualMouseHook : MonoBehaviour
{
	private string m_LastPageName;

	private string m_LastAreaName;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Bootstrap()
	{
		if (!(Object.FindObjectOfType<UIInputActionBindingAreaVirtualMouseHook>() != null))
		{
			GameObject gameObject = new GameObject("UIInputActionBindingAreaVirtualMouseHook")
			{
				hideFlags = HideFlags.HideAndDontSave
			};
			Object.DontDestroyOnLoad(gameObject);
			gameObject.AddComponent<UIInputActionBindingAreaVirtualMouseHook>();
		}
	}

	private void LateUpdate()
	{
		if (InputManager.IsEnableGamePad && UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState && (!(pageAreaState.pageName == m_LastPageName) || !(pageAreaState.areaName == m_LastAreaName)))
		{
			m_LastPageName = pageAreaState.pageName;
			m_LastAreaName = pageAreaState.areaName;
			UIInputActionBindingAreaVirtualMouseHelper.ApplyForPageAreaState(pageAreaState);
		}
	}
}
