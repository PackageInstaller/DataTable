using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ComScreenItemV2LobbyMedal : ComScreenItemV2
{
	private readonly List<NPBOBPCDFKG> BADEFDBIIJB = new List<NPBOBPCDFKG>();

	private readonly List<uint> NOJEIFKBHNB = new List<uint>();

	private readonly HashSet<uint> DJMNDMBECHC = new HashSet<uint>();

	private List<NPBOBPCDFKG> EHEGIIHEKCB = new List<NPBOBPCDFKG>();

	private global::EDELCGCIDME<NPBOBPCDFKG> PLEPICGALBK;

	private int ELLIFOMKHNF;

	public override int NNAFBAPHEBC => 1;

	public override string APPKJGCOPBM => "LobbyMedalSortType";

	public override void HJGEEPHJFBJ()
	{
		BADEFDBIIJB.Clear();
		foreach (NPBOBPCDFKG item in EHEGIIHEKCB)
		{
			if (ELLIFOMKHNF == 0 || DJMNDMBECHC.Contains(item.DBHNGFBALDP))
			{
				BADEFDBIIJB.Add(item);
			}
		}
		LGCNDICBEGJ();
	}

	public unsafe override void FHOBNHJEANN()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xF4*/;
	}

	public override void HEFKDEGEPCJ()
	{
		ELLIFOMKHNF = CEONKPCCCBO.NEIGHNDNDKE(0);
		DJMNDMBECHC.Clear();
		foreach (uint item in NOJEIFKBHNB)
		{
			if (CEONKPCCCBO.ENAIADAGBCM(0, (int)item))
			{
				DJMNDMBECHC.Add(item);
			}
		}
		FilterId = ((ELLIFOMKHNF != 0) ? 1 : 0);
		IJHGKFFMLLP(FilterId != 0, "", DEBDEHJEODA: false);
		HJGEEPHJFBJ();
		FIJIBCGDPBJ();
	}

	public override void AKHPANHMLIF()
	{
		OIBPFMIJDFM(new CELIGHEOLLK
		{
			BJHIGAPDGBP = 220068,
			MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(220068)
		});
	}

	public override void LGCNDICBEGJ()
	{
		PLEPICGALBK?.JDFJOKBIIHK(BADEFDBIIJB, IsReverse);
	}

	public override void AIKOOBOIANL()
	{
		BFODLAFCLJK();
		PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
		pDHNMMKJDLN.OGFBBIAJFJN(220068);
		pDHNMMKJDLN.MHCBHMHCEJC(HOMJKCMHFCE.OEFJKLGKDEC(220068));
		pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
		pDHNMMKJDLN.NKKEJDKGIKJ(JGOFOKFGDKI: true);
	}

	public override void MAPDNMHOMOA()
	{
		base.MAPDNMHOMOA();
		ELLIFOMKHNF = 0;
		DJMNDMBECHC.Clear();
		FilterId = 0;
		HJGEEPHJFBJ();
	}

	public override void AMKMDIKFMGE(object LCHDHKPOFMB)
	{
		PLEPICGALBK = (global::EDELCGCIDME<NPBOBPCDFKG>)LCHDHKPOFMB;
		AKHPANHMLIF();
	}

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		EHEGIIHEKCB = (List<NPBOBPCDFKG>)JPFCMHEDDEJ;
		HJGEEPHJFBJ();
	}

	public override void EAIBEJKLNHH()
	{
		NOJEIFKBHNB.Clear();
		List<DMCIOPEEOME> list = new List<DMCIOPEEOME>
		{
			new DMCIOPEEOME(0, HOMJKCMHFCE.OEFJKLGKDEC(80044), 0)
		};
		LKPKEOCIFAI.CLKJOGIMACK.ForcePreLoadAll();
		foreach (CIMIJDFDJGI item in from data in LKPKEOCIFAI.CLKJOGIMACK.GetList()
			orderby data.BJHIGAPDGBP
			select data)
		{
			if (item.BJHIGAPDGBP != 0)
			{
				NOJEIFKBHNB.Add(item.BJHIGAPDGBP);
				list.Add(new DMCIOPEEOME(NOJEIFKBHNB.Count, item.CBEPJNFNONI.EFBNCCHMFCE, (int)item.BJHIGAPDGBP));
			}
		}
		CEONKPCCCBO.KJMNDLGGJFB(0, list, HOMJKCMHFCE.OEFJKLGKDEC(250050));
	}

	public override void HDEPLPCJLMC()
	{
		CEONKPCCCBO?.AFEFMOJEIME(0, ELLIFOMKHNF, BILGEJJNEOO: true);
		base.HDEPLPCJLMC();
	}

	public override void MPCNKJNKGOL()
	{
		base.MPCNKJNKGOL();
		IsDown = false;
		SortId = 220068;
		HDPPNBLHHMN.pivot = new Vector2(0f, 0.5f);
		HDPPNBLHHMN.anchorMax = new Vector2(1f, 0.5f);
		HDPPNBLHHMN.anchorMin = new Vector2(1f, 0.5f);
		HDPPNBLHHMN.anchoredPosition = new Vector2(8f, 0f);
		HDPPNBLHHMN.sizeDelta = new Vector2(312f, 32f);
	}

	public override object FNOOFEDENDP()
	{
		return BADEFDBIIJB;
	}
}
