using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class PCHAMCIEEEK : DBNIBECPPNB
{
	private KBNFMLKNBIF IIAFALNHEHI;

	private DLIBPJKNPJO CJGJLMFKPGH;

	private AJKNCHEJGEA MNDJECEEEGP;

	private int PJBPACOLDPF;

	private void PMFPKGHKKNI()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF4*/;
	}

	public override void MHEEICBDOEE()
	{
		MNDJECEEEGP?.OFCHJEBIIKP();
		MNDJECEEEGP = null;
		IIAFALNHEHI?.MHEEICBDOEE();
		IIAFALNHEHI = null;
		CJGJLMFKPGH = null;
		base.MHEEICBDOEE();
	}

	protected override void FAGHHFMMNLH()
	{
		OGJIJAEAKOI = "Repository/RepositoryBoxOpenTipsItem.prefab";
		HKHNLOMKDMN = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(OGJIJAEAKOI);
		HKHNLOMKDMN.transform.SetParent(PDOCNHDPILG.NPPKNPJMJNP.transform);
		NBDCJEFOPML = HKHNLOMKDMN.transform;
		RectTransform component = HKHNLOMKDMN.GetComponent<RectTransform>();
		component.offsetMin = Vector2.zero;
		component.offsetMax = Vector2.zero;
		HKHNLOMKDMN.transform.localScale = Vector3.one;
		HKHNLOMKDMN.transform.localPosition = Vector3.zero;
		IIAFALNHEHI = new KBNFMLKNBIF(HKHNLOMKDMN.transform);
	}

	[CompilerGenerated]
	private void KCOOFBNDKMI(object BPHHALPPCME)
	{
		PJBPACOLDPF--;
		if (PJBPACOLDPF <= 0)
		{
			JFDGPGHLCKL();
		}
		else
		{
			IIAFALNHEHI.MLKOIEBPNHC(PJBPACOLDPF);
		}
	}

	public override void BCHALHMDDGC()
	{
		IIAFALNHEHI.GCLNGLNOLIK(CJGJLMFKPGH?.HCOFFINLOJP);
		IIAFALNHEHI.LCADGEOKAPL(PGFMBJCPFHJ, PMFPKGHKKNI);
		GMBABDPHHIL();
	}

	private void GMBABDPHHIL()
	{
		PJBPACOLDPF = (int)LKPKEOCIFAI.HJEOEEHIBHG.BOLLKCDJNNC;
		IIAFALNHEHI.MLKOIEBPNHC(PJBPACOLDPF);
		MNDJECEEEGP?.OFCHJEBIIKP();
		MNDJECEEEGP = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
		{
			PJBPACOLDPF--;
			if (PJBPACOLDPF <= 0)
			{
				JFDGPGHLCKL();
			}
			else
			{
				IIAFALNHEHI.MLKOIEBPNHC(PJBPACOLDPF);
			}
		}, null, PJBPACOLDPF);
	}

	private void JFDGPGHLCKL()
	{
		IIAFALNHEHI.OPNOACNKPJL(IGMJLLLLIGG);
	}

	public PCHAMCIEEEK(IMPPAIPJKPA DMLAAAJAFLL)
		: base(DMLAAAJAFLL)
	{
		CJGJLMFKPGH = DMLAAAJAFLL as DLIBPJKNPJO;
	}

	private void PGFMBJCPFHJ()
	{
		DGCMMKNMKAJ.HJOBBOLOEPK(CJGJLMFKPGH.HCOFFINLOJP, (int)LKPKEOCIFAI.HJEOEEHIBHG.KABGAPGLFJL);
		if (CJGJLMFKPGH.HCOFFINLOJP.Count > 0)
		{
			Singleton<EEDEOLNDCFF>.Instance.FAEKFPOOIHO(CJGJLMFKPGH.HCOFFINLOJP, (int errorCode) =>
			{
				if (errorCode.PDGJBGCPCDD())
				{
					Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
				}
			});
		}
		IGMJLLLLIGG();
	}
}
