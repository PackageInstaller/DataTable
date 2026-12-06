public class ComScreenItemV2RemouldPluginDecompose : ComScreenItemV2RemouldPluginBase
{
	public override string APPKJGCOPBM => "RemouldPluginDecomposeSortType";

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

	public override void MPCNKJNKGOL()
	{
		base.MPCNKJNKGOL();
		OCILDFPDHKJ.EJIOKCJNFOL(JMIBAFKJDJF: false);
	}

	protected override void DPIHNDLKBBM()
	{
		IJFDDIHHJAI.Add(new DMPCOMJENIO
		{
			IDFOMEDOOAE = GGDFCPEDKEG.Rank3,
			MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(398062)
		});
		IJFDDIHHJAI.Add(new DMPCOMJENIO
		{
			IDFOMEDOOAE = GGDFCPEDKEG.Rank4,
			MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(398063)
		});
		IJFDDIHHJAI.Add(new DMPCOMJENIO
		{
			IDFOMEDOOAE = GGDFCPEDKEG.Rank5,
			MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(398064)
		});
	}

	public unsafe ComScreenItemV2RemouldPluginDecompose()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(short*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0x78*/;
	}

	public override void AMKMDIKFMGE(object LCHDHKPOFMB)
	{
		base.AMKMDIKFMGE(LCHDHKPOFMB);
		SortId = IJFDDIHHJAI.get_Item(0).BJHIGAPDGBP;
		AKHPANHMLIF();
	}

	public override void LGCNDICBEGJ()
	{
		ONNDFDHEBOP();
		if (SortId != 0)
		{
			CGJMMCMDOEJ.Sort((FKLGDKPLALF a, FKLGDKPLALF b) => a.IILPPJKCLIO.CompareTo(b.IILPPJKCLIO));
		}
		if (IsReverse)
		{
			CGJMMCMDOEJ.Reverse();
		}
	}
}
