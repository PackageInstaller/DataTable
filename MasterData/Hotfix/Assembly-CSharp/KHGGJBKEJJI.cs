using UnityEngine;
using VolumetricFogAndMist2;

public static class KHGGJBKEJJI
{
	public static Color GCANFGJIIII = Color.black;

	public static void IKPGOGHDLEI(ref Camera FIDKFDAAMKD)
	{
		if (FIDKFDAAMKD != null)
		{
			return;
		}
		FIDKFDAAMKD = Camera.main;
		if (!(FIDKFDAAMKD == null))
		{
			return;
		}
		Camera[] array = Object.FindObjectsOfType<Camera>();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].isActiveAndEnabled && array[i].gameObject.activeInHierarchy)
			{
				FIDKFDAAMKD = array[i];
				break;
			}
		}
	}

	public static VolumetricFogManager CKANIEMCLPM()
	{
		VolumetricFogManager volumetricFogManager = Object.FindObjectOfType<VolumetricFogManager>();
		if (volumetricFogManager == null)
		{
			GameObject gameObject = new GameObject();
			volumetricFogManager = gameObject.AddComponent<VolumetricFogManager>();
			gameObject.name = volumetricFogManager.PDDJFJDOAEA;
		}
		return volumetricFogManager;
	}

	public static void OCJFCPJKBLE<T>(ref T BCLHOEEIHEF) where T : Component
	{
		if (!(BCLHOEEIHEF == null))
		{
			return;
		}
		BCLHOEEIHEF = Object.FindObjectOfType<T>();
		if (BCLHOEEIHEF == null)
		{
			VolumetricFogManager volumetricFogManager = CKANIEMCLPM();
			if (volumetricFogManager != null)
			{
				BCLHOEEIHEF = Object.FindObjectOfType<T>();
			}
			if (BCLHOEEIHEF == null)
			{
				GameObject gameObject = new GameObject();
				gameObject.transform.SetParent(volumetricFogManager.transform, worldPositionStays: false);
				BCLHOEEIHEF = gameObject.AddComponent<T>();
				gameObject.name = ((KPCJLHENEFD)BCLHOEEIHEF).PDDJFJDOAEA;
			}
		}
	}
}
