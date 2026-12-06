using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MPMFHDGADBJ
{
	private GameObject MJKHLCJIFFN;

	private Text MIAIMHOFENJ;

	private Text GEDJHMKAHKB;

	private Text PKIFBOBEEKP;

	private IKPMJFDLGPG FAIBAIPGKPP;

	private bool EALCPMALNGP;

	public MPMFHDGADBJ()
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

	public void LLKKLGIOMMI(IKPMJFDLGPG FAIBAIPGKPP)
	{
		this.FAIBAIPGKPP = FAIBAIPGKPP;
		AGAKLCLLJEN.FPNPPHIPMGF(MJKHLCJIFFN, ECACABAAFDJ: true);
		AGAKLCLLJEN.MEGBENKDIPG(MIAIMHOFENJ, FAIBAIPGKPP.LOFOELMBDBM);
		AGAKLCLLJEN.MEGBENKDIPG(GEDJHMKAHKB, FAIBAIPGKPP.CKDEHPPKOEB);
		EALCPMALNGP = !FAIBAIPGKPP.ICICHNFCOBD;
		if (EALCPMALNGP)
		{
			AGAKLCLLJEN.MEGBENKDIPG(PKIFBOBEEKP, FAIBAIPGKPP.DKENEFLAICB());
		}
		else
		{
			AGAKLCLLJEN.MEGBENKDIPG(PKIFBOBEEKP, HOMJKCMHFCE.OEFJKLGKDEC(903470));
		}
	}

	public void BNMIMODLHDJ()
	{
		AGAKLCLLJEN.FPNPPHIPMGF(MJKHLCJIFFN, ECACABAAFDJ: false);
		FAIBAIPGKPP = null;
		EALCPMALNGP = false;
	}

	public void Update()
	{
		if (EALCPMALNGP)
		{
			AGAKLCLLJEN.MEGBENKDIPG(PKIFBOBEEKP, FAIBAIPGKPP.DKENEFLAICB());
		}
	}

	public void GDCNKNLNPAN(LuaBindingNew NMKEGBHPFGC)
	{
		MJKHLCJIFFN = NMKEGBHPFGC.gameObject;
		NMKEGBHPFGC.DEEGNNPPAOH<Text>("mText_EventName", out MIAIMHOFENJ);
		NMKEGBHPFGC.DEEGNNPPAOH<Text>("mTextEventDesc", out GEDJHMKAHKB);
		NMKEGBHPFGC.DEEGNNPPAOH<Text>("mText_EventCd", out PKIFBOBEEKP);
	}
}
