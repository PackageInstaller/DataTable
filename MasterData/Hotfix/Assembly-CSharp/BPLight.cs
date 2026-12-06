using UnityEngine;

public class BPLight : MonoBehaviour
{
	private Light GLMINDAFNEP;

	private Transform HOHFHOEMAEH;

	public Transform TransWeaponLightRoot;

	public Transform TransGunLightRoot;

	public Light LightGun;

	public Light LightWeapon;

	public void KPNPJBPKJBG()
	{
		TransWeaponLightRoot.gameObject.SetActive(value: false);
		TransGunLightRoot.gameObject.SetActive(value: false);
	}

	public void NHNHMCKDNMA(string MGGJLFCKDJH, float BHCGKACPHII)
	{
		if (ColorUtility.TryParseHtmlString("#" + MGGJLFCKDJH, out var color))
		{
			GLMINDAFNEP.color = color;
		}
		GLMINDAFNEP.intensity = BHCGKACPHII;
	}

	public BPLight()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void ADNHLPJIIJA(float MDLJCPCEJCM, float JNMGEKPDOCF, float DMDHHKAKIGL)
	{
		GLMINDAFNEP.transform.rotation = Quaternion.Euler(MDLJCPCEJCM, JNMGEKPDOCF, DMDHHKAKIGL);
	}

	public void ILPPGLBPLAA(bool OLLHNBLLFDL)
	{
		if (OLLHNBLLFDL)
		{
			HOHFHOEMAEH = TransGunLightRoot;
			GLMINDAFNEP = LightGun;
			TransWeaponLightRoot.gameObject.SetActive(value: false);
			TransGunLightRoot.gameObject.SetActive(value: true);
		}
		else
		{
			HOHFHOEMAEH = TransWeaponLightRoot;
			GLMINDAFNEP = LightWeapon;
			TransWeaponLightRoot.gameObject.SetActive(value: true);
			TransGunLightRoot.gameObject.SetActive(value: false);
		}
	}
}
