using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public class UIRoot : MonoBehaviour
{
	[SerializeField]
	private UISettings defaultUISettings;

	public UIFrame CreateUIFrameByUISettings()
	{
		if (defaultUISettings != null)
		{
			return defaultUISettings.CreateUIInstance(instanceAndRegisterScreens: false, Instantiate);
		}
		return null;
	}

	private GameObject Instantiate(string path)
	{
		return AssetFacade4Lobby.InstantiateGameObject(path);
	}
}
