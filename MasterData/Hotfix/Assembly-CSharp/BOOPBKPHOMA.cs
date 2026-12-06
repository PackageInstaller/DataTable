using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class BOOPBKPHOMA
{
	private static BOOPBKPHOMA HIBKCGELMJI;

	private CameraFilterCtrl NPOONBKCEDO;

	public static BOOPBKPHOMA IMEHFOJFKKB
	{
		get
		{
			if (HIBKCGELMJI == null)
			{
				HIBKCGELMJI = new BOOPBKPHOMA();
			}
			return HIBKCGELMJI;
		}
	}

	public VolumeProfile PLNIOPPPMKL => NPOONBKCEDO.dynamicFilter.profile;

	public void IEOJLIHHJEM(bool NMBFAHLNFFF)
	{
		CJHMLGMNNHO();
		if (NPOONBKCEDO.baseFilter.profile.TryGet<ChromaticAberration>(out var component))
		{
			component.active = NMBFAHLNFFF;
		}
	}

	public void MBIKGNMEGIP(bool NMBFAHLNFFF)
	{
		CJHMLGMNNHO();
		if (NPOONBKCEDO.baseFilter.profile.TryGet<Vignette>(out var component))
		{
			component.active = NMBFAHLNFFF;
		}
	}

	public void IGHAAEEOOPE(bool NMBFAHLNFFF)
	{
		CJHMLGMNNHO();
		if (NPOONBKCEDO.baseFilter.profile.TryGet<ColorAdjustments>(out var component))
		{
			component.active = NMBFAHLNFFF;
		}
	}

	public void CCKCCEAFMEK(VolumeProfile EMFHHFBJIBH, float HKBKMKOIBMD = 1f)
	{
		CJHMLGMNNHO();
		NPOONBKCEDO.dynamicFilter.profile = EMFHHFBJIBH;
		NPOONBKCEDO.dynamicFilter.weight = HKBKMKOIBMD;
		NPOONBKCEDO.dynamicFilter.enabled = EMFHHFBJIBH != null;
	}

	private void CJHMLGMNNHO()
	{
		if (NPOONBKCEDO == null)
		{
			GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD("Assets/_UI/Lobby/Camera/_CameraFilter.prefab");
			NPOONBKCEDO = gameObject.GetComponent<CameraFilterCtrl>();
		}
	}

	public void BHAEOCEKPLG()
	{
		if (NPOONBKCEDO != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(NPOONBKCEDO.gameObject);
			NPOONBKCEDO = null;
		}
	}

	public void ABDLGNBAOPL(float BHCGKACPHII)
	{
		CJHMLGMNNHO();
		if (NPOONBKCEDO.baseFilter.profile.TryGet<Vignette>(out var component))
		{
			component.intensity.Override(BHCGKACPHII);
		}
	}

	public void KHEHFCGDCFA(float BHCGKACPHII)
	{
		CJHMLGMNNHO();
		if (NPOONBKCEDO.baseFilter.profile.TryGet<ColorAdjustments>(out var component))
		{
			component.postExposure.Override(BHCGKACPHII);
		}
	}

	public void BDAEEFLDCAG(float BHCGKACPHII)
	{
		CJHMLGMNNHO();
		if (NPOONBKCEDO.baseFilter.profile.TryGet<ChromaticAberration>(out var component))
		{
			component.intensity.Override(BHCGKACPHII);
		}
	}

	public void BFOPNCDDOBH(float GIANBBJADPH)
	{
		CJHMLGMNNHO();
		if (NPOONBKCEDO.baseFilter.profile.TryGet<Vignette>(out var component))
		{
			Color x = Color.black * (1f - GIANBBJADPH) + Color.white * GIANBBJADPH;
			component.color.Override(x);
		}
	}

	public void BAFFEEAICPI()
	{
		if (NPOONBKCEDO != null)
		{
			NPOONBKCEDO.dynamicFilter.enabled = false;
			NPOONBKCEDO.dynamicFilter.profile = null;
		}
	}

	public void FNJHCOAENFF(Action<Texture2D> NBMEINEPCOJ)
	{
		CJHMLGMNNHO();
		NPOONBKCEDO.FNJHCOAENFF(NBMEINEPCOJ);
	}

	public void KGKNDKCDBCC(float BHCGKACPHII)
	{
		CJHMLGMNNHO();
		if (NPOONBKCEDO.baseFilter.profile.TryGet<Bloom>(out var component))
		{
			float x = 15f * BHCGKACPHII + 1f * (1f - BHCGKACPHII);
			component.intensity.Override(x);
		}
	}

	public void CFMNONHDHEO(bool NMBFAHLNFFF)
	{
		CJHMLGMNNHO();
		if (NPOONBKCEDO.baseFilter.profile.TryGet<CRTScanline>(out var component))
		{
			component.active = NMBFAHLNFFF;
		}
	}

	public void BFJKDKNDIEH(bool NMBFAHLNFFF)
	{
		CJHMLGMNNHO();
		if (NPOONBKCEDO.baseFilter.profile.TryGet<Bloom>(out var component))
		{
			component.active = NMBFAHLNFFF;
		}
	}

	public void OHBONBGGJNK(float MEEPBPJJGMN, float KKLLNAOJDIL)
	{
		CJHMLGMNNHO();
		if (NPOONBKCEDO.baseFilter.profile.TryGet<DepthOfField>(out var component))
		{
			component.focusDistance.Override(IIHIOLJGOAK(MEEPBPJJGMN));
			component.focalLength.Override(KKLLNAOJDIL);
		}
	}

	public float IIHIOLJGOAK(float MEEPBPJJGMN)
	{
		return MEEPBPJJGMN;
	}

	public void LAGECEEMNKN(float BHCGKACPHII)
	{
		CJHMLGMNNHO();
		if (NPOONBKCEDO.baseFilter.profile.TryGet<CRTScanline>(out var component))
		{
			int min = component.lineWidth.min;
			int max = component.lineWidth.max;
			component.lineWidth.Override((int)((float)min * (1f - BHCGKACPHII) + (float)max * BHCGKACPHII));
		}
	}

	public bool OMFOELFNAKP()
	{
		if (NPOONBKCEDO == null)
		{
			return false;
		}
		if (NPOONBKCEDO.baseFilter.profile.TryGet<DepthOfField>(out var component))
		{
			return component.active;
		}
		return false;
	}

	public void HCALJFJMEFH(bool NMBFAHLNFFF)
	{
		CJHMLGMNNHO();
		if (NPOONBKCEDO.baseFilter.profile.TryGet<FilmGrain>(out var component))
		{
			component.active = NMBFAHLNFFF;
		}
	}

	public void FPJPKINIHMO(bool NMBFAHLNFFF)
	{
		CJHMLGMNNHO();
		if (NPOONBKCEDO.baseFilter.profile.TryGet<DepthOfField>(out var component))
		{
			component.active = NMBFAHLNFFF;
		}
	}

	public void EKDDBLKBLKE(float BHCGKACPHII)
	{
		CJHMLGMNNHO();
		if (NPOONBKCEDO.baseFilter.profile.TryGet<FilmGrain>(out var component))
		{
			component.intensity.Override(BHCGKACPHII);
		}
	}

	public BOOPBKPHOMA()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
