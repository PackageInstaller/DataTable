using UnityEngine;

namespace DarKov.UI;

public class GunCrosshairStyle : MonoBehaviour
{
	public Animator animator;

	public CrosshairGroup hipFireGroup;

	public CrosshairGroup adsFireGroup;

	public CrosshairGroup normalHitGroup;

	public CrosshairGroup weakHitGroup;

	public float bulletAngleOffset = -5f;

	public float bulletRadiusRate = 1.1f;

	public float bulletExtraRadius;

	public void PNHGFDAPPNC(float NCAKKBGLALN)
	{
		adsFireGroup?.DGGKOILCEBJ(NCAKKBGLALN);
	}

	private void Awake()
	{
		if (animator != null)
		{
			animator.keepAnimatorControllerStateOnDisable = true;
		}
	}

	public void IECBBCIDMLE(float NCAKKBGLALN)
	{
		hipFireGroup?.DGGKOILCEBJ(NCAKKBGLALN);
	}

	public void DBCIPOPADJI(float DHGMFPJDFNG)
	{
		if (normalHitGroup != null)
		{
			normalHitGroup.transform.rotation = Quaternion.Euler(0f, 0f, DHGMFPJDFNG);
		}
		if (weakHitGroup != null)
		{
			weakHitGroup.transform.rotation = Quaternion.Euler(0f, 0f, DHGMFPJDFNG);
		}
	}

	public void GPAOMCHKMHC(float DHGMFPJDFNG)
	{
		if (hipFireGroup != null)
		{
			hipFireGroup.transform.rotation = Quaternion.Euler(0f, 0f, DHGMFPJDFNG);
		}
	}

	public void NLIKENCFJJG(float KKLLNAOJDIL)
	{
		if (normalHitGroup != null)
		{
			normalHitGroup.CAKBEDDDAKG(KKLLNAOJDIL);
		}
		if (weakHitGroup != null)
		{
			weakHitGroup.CAKBEDDDAKG(KKLLNAOJDIL);
		}
	}

	public void AHBDKIMJKEP(Crosshair.JEMHMOLIMMD PAPJDGEPNMB, Sprite IFECOKPIPNB)
	{
		adsFireGroup?.BCFDGEGLHOO(PAPJDGEPNMB, IFECOKPIPNB);
	}

	public void HLCHDPBPGKL()
	{
		hipFireGroup?.KJNOJDDIPIC();
		adsFireGroup?.KJNOJDDIPIC();
		normalHitGroup?.KJNOJDDIPIC();
		weakHitGroup?.KJNOJDDIPIC();
	}

	public void FLMHGBNFKHB(bool JGKHNFNFFLD)
	{
		adsFireGroup?.KJKHOEOBEPE(JGKHNFNFFLD);
		if (JGKHNFNFFLD)
		{
			adsFireGroup?.EKPALGJNNIE();
		}
	}

	public void MBGPAJPLDEE(float DHGMFPJDFNG)
	{
		if (adsFireGroup != null)
		{
			adsFireGroup.transform.rotation = Quaternion.Euler(0f, 0f, DHGMFPJDFNG);
		}
	}
}
