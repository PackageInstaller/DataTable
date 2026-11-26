using Lens.Gameplay.Tools.MagicaCloth;
using MagicaCloth2;
using UnityEngine;

public class MagicaAnimWeight : MonoBehaviour
{
	private MagicaBoneCloth[] magicaBoneCloth;

	private MagicaCloth[] magica2;

	private MagicaBoneSpring magicaBoneSpring;

	private bool isInitialized;

	private void OnEnable()
	{
		if (!isInitialized)
		{
			GetMagicaBoneClothAndSpring();
			isInitialized = true;
		}
	}

	private void GetMagicaBoneClothAndSpring()
	{
		if (magicaBoneCloth == null)
		{
			magicaBoneCloth = GetComponentsInChildren<MagicaBoneCloth>();
		}
		if (magica2 == null)
		{
			magica2 = GetComponentsInChildren<MagicaCloth>();
		}
		if ((object)magicaBoneSpring == null)
		{
			magicaBoneSpring = GetComponentInChildren<MagicaBoneSpring>();
		}
	}

	private void SetMagicaComponentsActive(bool isActive)
	{
		GetMagicaBoneClothAndSpring();
		magicaBoneSpring?.gameObject.SetActive(isActive);
		MagicaBoneCloth[] array = magicaBoneCloth;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].gameObject.SetActive(isActive);
		}
		MagicaCloth[] array2 = magica2;
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].gameObject.SetActive(isActive);
		}
	}

	public void MagicaSwitchOff()
	{
		SetMagicaComponentsActive(isActive: false);
	}

	public void MagicaSwitchOn()
	{
		SetMagicaComponentsActive(isActive: true);
	}
}
