using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class PCIJOMHBKIE
{
	private Transform HOODHEPCCMM;

	private Image GCLAMIDCKEG;

	[CompilerGenerated]
	private GFButton OGBKMMPDDNB__BackingField;

	public GFButton BHMBNPHKLKN
	{
		[CompilerGenerated]
		get
		{
			return OGBKMMPDDNB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OGBKMMPDDNB__BackingField = value;
		}
	}

	public void PKBKGFGNFBL(uint IHCHOJFOAAJ, int FHHHHHIMABG)
	{
		HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(IHCHOJFOAAJ);
		if (dataById != null)
		{
			GCLAMIDCKEG.sprite = APCFNMEIDEM.FJJMIHIFIEA(dataById.OOIALDOLBOF(new HOOKCBGHHLC.EFINDNGGCDC(FHHHHHIMABG, 0)));
		}
	}

	public PCIJOMHBKIE(Transform IIHMKDNGOAA)
	{
		HOODHEPCCMM = IIHMKDNGOAA;
		BHMBNPHKLKN = HOODHEPCCMM.Find("Root").GetComponent<GFButton>();
		GCLAMIDCKEG = HOODHEPCCMM.Find("Root/Icon_Skill").GetComponent<Image>();
	}

	public void MHEEICBDOEE()
	{
		Object.Destroy(HOODHEPCCMM.gameObject);
	}

	public void FPNPPHIPMGF(bool JMIBAFKJDJF)
	{
		HOODHEPCCMM.gameObject.KLCJCELOAKB(JMIBAFKJDJF);
	}
}
