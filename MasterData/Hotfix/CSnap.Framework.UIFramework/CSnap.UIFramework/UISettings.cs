using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace CSnap.UIFramework;

[CreateAssetMenu(fileName = "UISettings", menuName = "CSnap UI/UI Settings")]
public class UISettings : ScriptableObject
{
	[Tooltip("Prefab for the UI Frame structure itself")]
	[SerializeField]
	private UIFrame templateUIPrefab;

	[Tooltip("Prefabs for all the screens (both Panels and Windows) that are to be instanced and registered when the UI is instantiated")]
	[SerializeField]
	private List<string> screensToRegister;

	[Tooltip("In case a screen prefab is not deactivated, should the system automatically deactivate its GameObject upon instantiation? If false, the screen will be at a visible state upon instantiation.")]
	[SerializeField]
	private bool deactivateScreenGOs = true;

	public UIFrame CreateUIInstance(bool instanceAndRegisterScreens, Func<string, GameObject> createFunc)
	{
		UIFrame uIFrame = UnityEngine.Object.Instantiate(templateUIPrefab);
		if (instanceAndRegisterScreens)
		{
			foreach (string item in screensToRegister)
			{
				if (createFunc == null)
				{
					break;
				}
				GameObject gameObject = createFunc(item);
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(item);
				IUIScreenController component = gameObject.GetComponent<IUIScreenController>();
				if (component != null)
				{
					uIFrame.RegisterScreen(fileNameWithoutExtension, component);
					uIFrame.ReparentScreen(component, gameObject.transform);
					if (deactivateScreenGOs && gameObject.activeSelf)
					{
						gameObject.SetActive(value: false);
					}
				}
				else
				{
					Debug.LogError("[UIConfig] Screen doesn't contain a ScreenController! Skipping " + fileNameWithoutExtension);
				}
			}
		}
		return uIFrame;
	}
}
