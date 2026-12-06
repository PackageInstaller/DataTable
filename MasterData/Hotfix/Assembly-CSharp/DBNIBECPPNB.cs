using CommonFrameWork;
using DG.Tweening;
using UnityEngine;

public class DBNIBECPPNB
{
	protected GameObject HKHNLOMKDMN;

	protected Transform NBDCJEFOPML;

	public IMPPAIPJKPA JPCDKDEOKMG;

	protected string OGJIJAEAKOI;

	protected DBOOHNKJMPC JHCEICKGPPH;

	protected Sequence LCMOMCEOIIA;

	public virtual void ELEAJOIOPDL()
	{
		if (!(HKHNLOMKDMN == null))
		{
			HKHNLOMKDMN.GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
		}
	}

	public DBNIBECPPNB(IMPPAIPJKPA DMLAAAJAFLL)
	{
		JPCDKDEOKMG = DMLAAAJAFLL;
		FAGHHFMMNLH();
	}

	protected virtual void IGMJLLLLIGG()
	{
		PDOCNHDPILG.CCJALCABEPE(this);
	}

	public virtual void FHKAJGLEIOO()
	{
		if (JHCEICKGPPH != null)
		{
			MHCKECCEIAH.AEADHDGMMFL(HKHNLOMKDMN, PDOCNHDPILG.KHLNGIHBNPD);
			HKHNLOMKDMN.GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
		}
	}

	public virtual void ANHEPEABKHK()
	{
		LCMOMCEOIIA.Kill();
	}

	public virtual void EDAMPKILDOB(int JFDBEBMJNEE)
	{
	}

	public virtual void JCCEOACMKAN()
	{
		if (JHCEICKGPPH != null)
		{
			MHCKECCEIAH.AEADHDGMMFL(HKHNLOMKDMN, PDOCNHDPILG.LBFFOBBGKKB);
			HKHNLOMKDMN.GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
		}
	}

	public virtual void BCHALHMDDGC()
	{
	}

	public virtual void MHEEICBDOEE()
	{
		LCMOMCEOIIA = null;
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(HKHNLOMKDMN);
		JHCEICKGPPH?.GCOIBHGFMOC();
		JHCEICKGPPH = null;
		NBDCJEFOPML = null;
	}

	protected virtual void FAGHHFMMNLH()
	{
		HKHNLOMKDMN = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(OGJIJAEAKOI);
	}

	protected virtual void IMFLMPKIPDB()
	{
		UITweenManager.HMKPKHLAIDO(BHPNAHLMIHE: new Vector3(1f, 1f, 1f), FEJNILNCPEL: new Vector3(1.2f, 1.2f, 1.2f), OFMMBJAKPIN: NBDCJEFOPML, MKLGCENPBKL: 0.15f, LDFDKFBCNIF: 0f, CBFDFEGPHDG: null, IBCPGDGGKBE: Ease.InSine);
	}

	protected virtual void CNDJBPBKEAH()
	{
		UITweenManager.HMKPKHLAIDO(FEJNILNCPEL: new Vector3(1f, 1f, 1f), BHPNAHLMIHE: new Vector3(1.2f, 1.2f, 1.2f), OFMMBJAKPIN: NBDCJEFOPML, MKLGCENPBKL: 0.15f, LDFDKFBCNIF: 0f, CBFDFEGPHDG: IMFLMPKIPDB, IBCPGDGGKBE: Ease.OutSine);
	}
}
