using CommonFrameWork;
using UnityEngine;

public class GCGFPPCLEOH : Singleton<GCGFPPCLEOH>
{
	private enum NELFFAKLPBC
	{
		eOff,
		eOn,
		eShowing,
		eHiding
	}

	private int DIFGDEAEKMH;

	private int AODENLGGLPL;

	private int POFNJHIFEGD;

	private int LADJIFINOEH;

	private int GALNDIHNBGM;

	private int DLMELLMNHMD;

	private SonarParams BFIFJNNOHPJ;

	private NELFFAKLPBC LDOPHAPABPI;

	private float LJPOKNKNBMC;

	public const string IDGNBGLGELP = "SONAR_ON";

	private Shader LPPHJINJKAG;

	private Shader HCMMKGBEGME;

	private void AMFDIKMMODI()
	{
		Shader.SetGlobalVector(value: new Vector4(BFIFJNNOHPJ.DPKJLHPCODB, BFIFJNNOHPJ.MMDFGIFOOKB, BFIFJNNOHPJ.ACFGPGGDCAD, LJPOKNKNBMC), nameID: AODENLGGLPL);
		if (BFIFJNNOHPJ.GDOKHMHOCKH == SonarParams.AKPIFNIPCMP.Directional)
		{
			Shader.DisableKeyword("SONAR_SPHERICAL");
			Shader.SetGlobalVector(POFNJHIFEGD, BFIFJNNOHPJ.MAFGBGEHLBJ.normalized);
		}
		else
		{
			Shader.EnableKeyword("SONAR_SPHERICAL");
			Shader.SetGlobalVector(POFNJHIFEGD, BFIFJNNOHPJ.FPCBBCBABEO);
		}
	}

	public void BKILIHDLBJM()
	{
		if (LDOPHAPABPI != NELFFAKLPBC.eHiding && LDOPHAPABPI != NELFFAKLPBC.eOff)
		{
			LDOPHAPABPI = NELFFAKLPBC.eHiding;
		}
	}

	public void CKIPFBIEOBL()
	{
		if (BFIFJNNOHPJ == null)
		{
			return;
		}
		switch (LDOPHAPABPI)
		{
		case NELFFAKLPBC.eOff:
			break;
		case NELFFAKLPBC.eOn:
			IIOFBPFMMBP();
			break;
		case NELFFAKLPBC.eShowing:
			if (LJPOKNKNBMC >= BFIFJNNOHPJ.MIOBHBFJFGC)
			{
				LDOPHAPABPI = NELFFAKLPBC.eOn;
				break;
			}
			LJPOKNKNBMC += BFIFJNNOHPJ.FOJGHHIGHAO * Time.fixedDeltaTime;
			IIOFBPFMMBP();
			AMFDIKMMODI();
			break;
		case NELFFAKLPBC.eHiding:
			if (LJPOKNKNBMC <= 0f)
			{
				MIADKAKOJJG();
				BFIFJNNOHPJ = null;
			}
			else
			{
				LJPOKNKNBMC -= BFIFJNNOHPJ.FOJGHHIGHAO * Time.fixedDeltaTime;
				IIOFBPFMMBP();
				AMFDIKMMODI();
			}
			break;
		}
	}

	public void DACBMJGCAPK()
	{
		BKILIHDLBJM();
		BFIFJNNOHPJ = null;
	}

	public void LPGHBBNLIFA()
	{
		DIFGDEAEKMH = Shader.PropertyToID("_SonarWaveColor");
		AODENLGGLPL = Shader.PropertyToID("_SonarWaveParams");
		POFNJHIFEGD = Shader.PropertyToID("_SonarWaveVector");
		LADJIFINOEH = Shader.PropertyToID("_SonarAddColor");
		GALNDIHNBGM = Shader.PropertyToID("_SonarRimColor");
		DLMELLMNHMD = Shader.PropertyToID("_SonarRimPower");
		LPPHJINJKAG = Shader.Find("gf_shader/scene/base_sonar");
		HCMMKGBEGME = Shader.Find("gf_shader/scene/base");
		BFIFJNNOHPJ = Camera.main.GetComponent<SonarParams>();
	}

	public static void POKIHFKLHOF()
	{
		Shader.DisableKeyword("SONAR_ON");
	}

	public void KBHLNBMNGEO(Vector3 IKHLMFFFDNL)
	{
		if (LDOPHAPABPI == NELFFAKLPBC.eShowing || LDOPHAPABPI == NELFFAKLPBC.eOn)
		{
			return;
		}
		BFIFJNNOHPJ = Camera.main.GetComponent<SonarParams>();
		if (!(BFIFJNNOHPJ != null))
		{
			return;
		}
		Shader.SetGlobalColor(DIFGDEAEKMH, BFIFJNNOHPJ.AICDFAIAADM);
		Shader.SetGlobalColor(LADJIFINOEH, BFIFJNNOHPJ.HCEOPDOFAAB);
		Shader.SetGlobalColor(GALNDIHNBGM, BFIFJNNOHPJ.BJDAJFDDNFP);
		Shader.SetGlobalFloat(DLMELLMNHMD, BFIFJNNOHPJ.FIFEACFDDBB);
		BFIFJNNOHPJ.FPCBBCBABEO = IKHLMFFFDNL;
		MIADKAKOJJG();
		MeshRenderer[] componentsInChildren = BFIFJNNOHPJ.envRoot.GetComponentsInChildren<MeshRenderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			for (int j = 0; j < componentsInChildren[i].materials.Length; j++)
			{
				if (componentsInChildren[i].materials[j] != null)
				{
					componentsInChildren[i].materials[j].shader = LPPHJINJKAG;
				}
			}
		}
		Shader.EnableKeyword("SONAR_ON");
		LDOPHAPABPI = NELFFAKLPBC.eShowing;
	}

	private void MIADKAKOJJG()
	{
		LJPOKNKNBMC = 0f;
		LDOPHAPABPI = NELFFAKLPBC.eOff;
		Shader.SetGlobalVector(value: new Vector4(BFIFJNNOHPJ.DPKJLHPCODB, BFIFJNNOHPJ.MMDFGIFOOKB, BFIFJNNOHPJ.ACFGPGGDCAD, LJPOKNKNBMC), nameID: AODENLGGLPL);
		Shader.DisableKeyword("SONAR_ON");
		MeshRenderer[] componentsInChildren = BFIFJNNOHPJ.envRoot.GetComponentsInChildren<MeshRenderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			for (int j = 0; j < componentsInChildren[i].materials.Length; j++)
			{
				if (componentsInChildren[i].materials[j] != null)
				{
					componentsInChildren[i].materials[j].shader = HCMMKGBEGME;
				}
			}
		}
	}

	private void IIOFBPFMMBP()
	{
	}
}
