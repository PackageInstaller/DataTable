using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class ACKDBONANPD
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

	public ACKDBONANPD(Transform IIHMKDNGOAA)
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

	public void PKBKGFGNFBL(uint IHCHOJFOAAJ)
	{
		AMOLJFDNBBA dataById = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(IHCHOJFOAAJ);
		if (dataById != null)
		{
			GCLAMIDCKEG.DMDCAAIMKDO(APCFNMEIDEM.EDNEPIAHFOO(dataById.LOKLNIFDLHI));
		}
	}
}
