using UnityEngine;
using UnityEngine.UI;

public class JNHHONNNHJN
{
	private readonly Transform IIOABMACGMK;

	private readonly GameObject DANKLLGHLAJ;

	private readonly GameObject KDIHHECKMFA;

	private readonly Image BBELDLEANCB;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		if (IIOABMACGMK != null)
		{
			IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
		}
	}

	public void MHEEICBDOEE()
	{
	}

	public void PKBKGFGNFBL(uint FMHCPAGHDFD)
	{
		OIJFLKHENML oIJFLKHENML = ((FMHCPAGHDFD != 0) ? LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(FMHCPAGHDFD, ignoreEmpty: true) : null);
		bool flag = oIJFLKHENML != null;
		DANKLLGHLAJ.KJKHOEOBEPE(!flag);
		KDIHHECKMFA.KJKHOEOBEPE(flag);
		if (flag && BBELDLEANCB != null)
		{
			BBELDLEANCB.color = APCFNMEIDEM.DIEPFFBDJAJ(oIJFLKHENML.LLHOLOLDGHL);
		}
		AGHHMENBCAK(IDJOLHPECMD: true);
	}

	public JNHHONNNHJN(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		if (!(IIHMKDNGOAA == null))
		{
			DANKLLGHLAJ = IIHMKDNGOAA.Find("ImgEmpty")?.gameObject;
			Transform transform = IIHMKDNGOAA.Find("Trans_ImgQuality");
			KDIHHECKMFA = transform?.gameObject;
			BBELDLEANCB = transform?.GetComponent<Image>();
		}
	}
}
