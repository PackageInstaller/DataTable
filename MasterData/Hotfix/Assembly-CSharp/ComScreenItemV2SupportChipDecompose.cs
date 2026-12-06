using System.Collections.Generic;

public class ComScreenItemV2SupportChipDecompose : ComScreenItemV2SupportChip
{
	public override string APPKJGCOPBM => "SupportChipDecomposeSortType";

	public override void MPCNKJNKGOL()
	{
		base.MPCNKJNKGOL();
		OCILDFPDHKJ.EJIOKCJNFOL(JMIBAFKJDJF: false);
	}

	public override void LGCNDICBEGJ()
	{
		if (CGJMMCMDOEJ == null)
		{
			CGJMMCMDOEJ = new OBIJJIOKNNN
			{
				ADOJKENBDPO = new List<CCACJCMPLPE>(),
				GDDOBNLKFIG = new List<GFPDJEOLCMC>()
			};
		}
		CGJMMCMDOEJ.ADOJKENBDPO?.Sort((CCACJCMPLPE a, CCACJCMPLPE b) => a.EHJGHLOHAAP().CompareTo(b.EHJGHLOHAAP()) * 2 + a.MCGAGLHLLPG.CompareTo(b.MCGAGLHLLPG));
		CGJMMCMDOEJ.GDDOBNLKFIG?.Sort((GFPDJEOLCMC a, GFPDJEOLCMC b) => a.EHJGHLOHAAP().CompareTo(b.EHJGHLOHAAP()) * 4 + b.ABNCCEFKMDP.CompareTo(a.ABNCCEFKMDP) * 2 + a.MCGAGLHLLPG.CompareTo(b.MCGAGLHLLPG));
		if (IsReverse)
		{
			CGJMMCMDOEJ.ADOJKENBDPO?.Reverse();
			CGJMMCMDOEJ.GDDOBNLKFIG?.Reverse();
		}
	}

	protected override void DPIHNDLKBBM()
	{
		IJFDDIHHJAI.Add(new IGAJHCKHGMA
		{
			IDFOMEDOOAE = FONKNJALDKO.Rank3,
			MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(398062)
		});
		IJFDDIHHJAI.Add(new IGAJHCKHGMA
		{
			IDFOMEDOOAE = FONKNJALDKO.Rank4,
			MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(398063)
		});
		IJFDDIHHJAI.Add(new IGAJHCKHGMA
		{
			IDFOMEDOOAE = FONKNJALDKO.Rank5,
			MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(398064)
		});
	}

	public override void AMKMDIKFMGE(object LCHDHKPOFMB)
	{
		base.AMKMDIKFMGE(LCHDHKPOFMB);
		SortId = IJFDDIHHJAI.get_Item(0).BJHIGAPDGBP;
		AKHPANHMLIF();
	}

	public override void OBIBHNGNHKN()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0003: Stack underflow*/* /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xBE*/;
	}
}
