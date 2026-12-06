using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class TalentSkillItem : ComScreenItemV2
{
	private int EINAHBABDDE;

	private List<PBABGDFGAPJ> HOFGKGNJOEP;

	private List<PBABGDFGAPJ> BKAFLBCFJAO;

	private List<KACBKFAGMBD> MOFGHONMJLK;

	private PDHNMMKJDLN ODNDOLNHFGH;

	public int DCPIPPLDOFG
	{
		get
		{
			return EINAHBABDDE;
		}
		set
		{
			EINAHBABDDE = value;
		}
	}

	public override object FNOOFEDENDP()
	{
		return BKAFLBCFJAO;
	}

	public override void AKHPANHMLIF()
	{
		OIBPFMIJDFM(MOFGHONMJLK.get_Item(0));
		base.AKHPANHMLIF();
	}

	[CompilerGenerated]
	private int AGKHKLJNIMH(PBABGDFGAPJ HPHMMJPIBKN, PBABGDFGAPJ DGPIJONEEHK)
	{
		CFIJMDDIIEL sortId = (CFIJMDDIIEL)SortId;
		if (sortId == CFIJMDDIIEL.Rank)
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(HPHMMJPIBKN.KOKKEMABOMA);
			return LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(DGPIJONEEHK.KOKKEMABOMA).IILPPJKCLIO.CompareTo(dataById.IILPPJKCLIO);
		}
		throw new ArgumentOutOfRangeException();
	}

	public TalentSkillItem()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (double)/*Error near IL_0003: Stack underflow*/;
		if ((int)/*Error near IL_0006: Stack underflow*/ < 8)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public override void MPCNKJNKGOL()
	{
		base.MPCNKJNKGOL();
		HDOBCLLKPOF(DOPNDNCHIAB: false);
		MOFGHONMJLK = new List<KACBKFAGMBD>();
		foreach (CFIJMDDIIEL value in Enum.GetValues(typeof(CFIJMDDIIEL)))
		{
			MOFGHONMJLK.Add(new KACBKFAGMBD
			{
				CFIJMDDIIEL = value,
				MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH((int)value).EIMFKKINHMG.EFBNCCHMFCE
			});
		}
		SortId = MOFGHONMJLK.get_Item(0).BJHIGAPDGBP;
	}

	public override void LGCNDICBEGJ()
	{
		base.LGCNDICBEGJ();
		BKAFLBCFJAO.Sort((PBABGDFGAPJ HPHMMJPIBKN, PBABGDFGAPJ DGPIJONEEHK) =>
		{
			CFIJMDDIIEL sortId = (CFIJMDDIIEL)SortId;
			if (sortId == CFIJMDDIIEL.Rank)
			{
				OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(HPHMMJPIBKN.KOKKEMABOMA);
				return LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(DGPIJONEEHK.KOKKEMABOMA).IILPPJKCLIO.CompareTo(dataById.IILPPJKCLIO);
			}
			throw new ArgumentOutOfRangeException();
		});
		if (IsReverse)
		{
			BKAFLBCFJAO.Reverse();
		}
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		foreach (KACBKFAGMBD item in MOFGHONMJLK)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN((int)item.CFIJMDDIIEL);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == (int)item.CFIJMDDIIEL);
		}
	}

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		HOFGKGNJOEP = (List<PBABGDFGAPJ>)JPFCMHEDDEJ;
		BKAFLBCFJAO = HOFGKGNJOEP;
	}

	public override void FHOBNHJEANN()
	{
		BKAFLBCFJAO.Reverse();
		base.FHOBNHJEANN();
	}
}
