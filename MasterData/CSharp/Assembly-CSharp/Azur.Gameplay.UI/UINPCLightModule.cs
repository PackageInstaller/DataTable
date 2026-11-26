using Azur.Gameplay.Core.Asset;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Azur.Gameplay.UI;

public class UINPCLightModule
{
	private static readonly string lightPrefabPath = "Program/UIScene/UINPCLight.prefab";

	public GameObject lightObj;

	public static UINPCLightModule CreateLight(GameObject npc = null, int configId = 0)
	{
		UINPCLightModule uINPCLightModule = new UINPCLightModule();
		uINPCLightModule.lightObj = PrefabManager.Instance.Instantiate(lightPrefabPath, UniversalRenderPipeline.rootNode);
		if (npc != null)
		{
			CharacterFakeLightDir component = uINPCLightModule.lightObj.GetComponent<CharacterFakeLightDir>();
			if (component != null)
			{
				GameObject gameObject = npc.transform.GetChild(0)?.gameObject;
				if (gameObject != null)
				{
					component.characterList.Add(gameObject);
				}
			}
		}
		return uINPCLightModule;
	}

	public void Release()
	{
		PrefabManager.Instance.Destroy(lightObj);
		lightObj = null;
	}

	public void Show()
	{
		lightObj?.SetActive(value: true);
	}

	public void Hide()
	{
		lightObj?.SetActive(value: false);
	}

	public static void ReleaseLightObj(UINPCLightModule light)
	{
		light?.Release();
	}
}
