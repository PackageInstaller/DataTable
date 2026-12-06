using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class DHOPFLNKHNK
{
	public AMNDNEEIJIB AJFFIPEEMKH;

	public bool CPFDFBDLDFF;

	private Action<DMCIOPEEOME> PJHBHLDALND;

	private Action AFHMBJLPCAL;

	private Action LAPPCKKDOMJ;

	private Action HKAJEIDLCPG;

	private Action OLBINFIMEOH;

	public Dictionary<int, IKLHMNGBCDN> PHCPHAKNIEO => AJFFIPEEMKH.GAGMFKJLILO;

	public GameObject MLLNNPOCEDM => AJFFIPEEMKH.MLLNNPOCEDM;

	public Transform EEICGDNBCHC => AJFFIPEEMKH.EEICGDNBCHC;

	public void KLPPCIPBJEF(Action PCODCAMJKOI)
	{
		LAPPCKKDOMJ = PCODCAMJKOI;
	}

	public void FALCDMCOLAO()
	{
		AJFFIPEEMKH.FALCDMCOLAO();
		CPFDFBDLDFF = false;
		Singleton<NNHAJKKJGGJ>.Instance.PPCKPAIJFDK(null);
		KEIIAFBCGAK();
		OLBINFIMEOH?.Invoke();
	}

	public void KJACKGFNAAG(Action<DMCIOPEEOME> NLGHKEIMJDB)
	{
		PJHBHLDALND = NLGHKEIMJDB;
		AJFFIPEEMKH.BDKNOKGCHKB(PJHBHLDALND);
	}

	private void EAIELJDFLDI()
	{
		AJFFIPEEMKH.PGPEMOCDKLL.onClick.AddListener(DGODDHGMIIL);
		AJFFIPEEMKH.AJEEOHGGHJI.onClick.AddListener(CMEDDBPDEDK);
		AJFFIPEEMKH.NNMGGFBILFD.onClick.AddListener(BIKFJDELNAD);
		AJFFIPEEMKH.GDAFPBPJKPG.onClick.AddListener(DGGAMCLPCOI);
	}

	public void MHEEICBDOEE()
	{
		AJFFIPEEMKH.MHEEICBDOEE();
	}

	private unsafe void DGGAMCLPCOI()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		Unsafe.Write((void*)(nint)/*Error near IL_0004: Stack underflow*/, this);
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public DHOPFLNKHNK()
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

	public void KJMNDLGGJFB(int NBCFIFBPFAE, List<DMCIOPEEOME> ANBBJCNIMGI, string FGEANDDHBBM = "")
	{
		AJFFIPEEMKH.KJMNDLGGJFB(NBCFIFBPFAE, ANBBJCNIMGI, FGEANDDHBBM);
		AJFFIPEEMKH.JEBLGNEJBOK(NBCFIFBPFAE).PKBKGFGNFBL(ANBBJCNIMGI, FGEANDDHBBM);
	}

	public bool FLDOGHBLIDC(int NBCFIFBPFAE, int BCDLGENOHEG)
	{
		return AJFFIPEEMKH.FLDOGHBLIDC(NBCFIFBPFAE, BCDLGENOHEG);
	}

	public int NEIGHNDNDKE(int NBCFIFBPFAE)
	{
		return AJFFIPEEMKH.NEIGHNDNDKE(NBCFIFBPFAE);
	}

	public bool ENAIADAGBCM(int NBCFIFBPFAE, int IMBDBDFDNLH)
	{
		return AJFFIPEEMKH.ENAIADAGBCM(NBCFIFBPFAE, IMBDBDFDNLH);
	}

	public void DLJBHKHHFLG(int NBCFIFBPFAE, bool HAGLNLAFGNA)
	{
		AJFFIPEEMKH.DLJBHKHHFLG(NBCFIFBPFAE, HAGLNLAFGNA);
	}

	private void KEIIAFBCGAK()
	{
		AJFFIPEEMKH.PGPEMOCDKLL.onClick.RemoveListener(DGODDHGMIIL);
		AJFFIPEEMKH.AJEEOHGGHJI.onClick.RemoveListener(CMEDDBPDEDK);
		AJFFIPEEMKH.NNMGGFBILFD.onClick.RemoveListener(BIKFJDELNAD);
		AJFFIPEEMKH.GDAFPBPJKPG.onClick.RemoveListener(DGGAMCLPCOI);
	}

	private void CMEDDBPDEDK()
	{
		LAPPCKKDOMJ?.Invoke();
		OCGBNEPLMLC();
	}

	public void EFBOGIMBKCH(Action JFDLCLPGJPJ)
	{
		AJFFIPEEMKH.EFBOGIMBKCH(JFDLCLPGJPJ);
	}

	private void DGODDHGMIIL()
	{
		AFHMBJLPCAL?.Invoke();
		FALCDMCOLAO();
	}

	public void PGGIPMNNIKI()
	{
		AJFFIPEEMKH.PGGIPMNNIKI();
		CPFDFBDLDFF = true;
		Singleton<NNHAJKKJGGJ>.Instance.PPCKPAIJFDK(this);
		EAIELJDFLDI();
		HKAJEIDLCPG?.Invoke();
	}

	public void BLCJOCNHFDJ(int NBCFIFBPFAE, List<int> AJNJLPJLBOK)
	{
		NDABIAEPJCE(NBCFIFBPFAE).OHIGPHIMJNF(AJNJLPJLBOK);
	}

	public void OCGBNEPLMLC()
	{
		AJFFIPEEMKH.OCGBNEPLMLC();
		if (PHCPHAKNIEO == null)
		{
			return;
		}
		foreach (KeyValuePair<int, IKLHMNGBCDN> item in PHCPHAKNIEO)
		{
			AJFFIPEEMKH.AFEFMOJEIME(item.Key, 0);
		}
	}

	public void FAGHHFMMNLH(KOOODOBOGBA.OFPKOLFGBEM EPCAPMFKLCA = KOOODOBOGBA.OFPKOLFGBEM.Default)
	{
		AJFFIPEEMKH = new AMNDNEEIJIB();
		AJFFIPEEMKH.CDGBJPIFIIN(EPCAPMFKLCA);
	}

	public void PMCDMBHKPJN(Action JFDLCLPGJPJ)
	{
		OLBINFIMEOH = JFDLCLPGJPJ;
	}

	public void MJDAJBNFPFI(Action HLBMECLFKDC)
	{
		HKAJEIDLCPG = HLBMECLFKDC;
	}

	private IKLHMNGBCDN NDABIAEPJCE(int NBCFIFBPFAE)
	{
		return AJFFIPEEMKH.JEBLGNEJBOK(NBCFIFBPFAE);
	}

	public void FONNLIJLBFE(int NBCFIFBPFAE, List<DMCIOPEEOME> ANBBJCNIMGI, string FGEANDDHBBM = "")
	{
		IKLHMNGBCDN iKLHMNGBCDN = AJFFIPEEMKH.JEBLGNEJBOK(NBCFIFBPFAE);
		if (string.IsNullOrEmpty(FGEANDDHBBM))
		{
			FGEANDDHBBM = iKLHMNGBCDN.EMBLPBIDCMJ();
		}
		iKLHMNGBCDN.CNOJEBGJKCK(ANBBJCNIMGI, FGEANDDHBBM);
	}

	public void JAGEDHNFONG(Action OBBPODGAHFK)
	{
		AFHMBJLPCAL = OBBPODGAHFK;
	}

	private unsafe void BIKFJDELNAD()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		Unsafe.Write((void*)(nint)/*Error near IL_0004: Stack underflow*/, this);
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void AFEFMOJEIME(int NBCFIFBPFAE, int BCDLGENOHEG, bool BILGEJJNEOO = false)
	{
		AJFFIPEEMKH.AFEFMOJEIME(NBCFIFBPFAE, BCDLGENOHEG, BILGEJJNEOO);
	}

	public void EPECCAJDGHP(KOOODOBOGBA.OFPKOLFGBEM EPCAPMFKLCA)
	{
		AJFFIPEEMKH.CDGBJPIFIIN(EPCAPMFKLCA);
	}

	public bool FLDOGHBLIDC(int NBCFIFBPFAE, DMCIOPEEOME MGGHKPDABJC)
	{
		return AJFFIPEEMKH.FLDOGHBLIDC(NBCFIFBPFAE, MGGHKPDABJC.JGHOMMNALCB);
	}
}
