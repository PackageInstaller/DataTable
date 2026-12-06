using UnityEngine;

public class PEHBFJGEKAL : IDFDOGBMKJG
{
	private UIRichTextGroupRoot GAPJGAKDAII;

	private EMBNEFCNLFN JMMIACIEGJP;

	protected override void EANFJGHKCNK()
	{
		if (GAPJGAKDAII != null)
		{
			GAPJGAKDAII.OnHrefChangedDelegate = null;
			GAPJGAKDAII.OnRichTextCountChangedDelegate = null;
		}
		GAPJGAKDAII = null;
		if (JMMIACIEGJP != null)
		{
			JMMIACIEGJP.NMMJGBLBMCC();
			EAHFCLCHNPL.MGBABOEPEIH(JMMIACIEGJP);
			JMMIACIEGJP = null;
		}
	}

	public override EAHFCLCHNPL.PDGBGJBODJB IBAJPAAAHLK()
	{
		return EAHFCLCHNPL.PDGBGJBODJB.RichTextGridCore;
	}

	public override void AFKAKMADGHJ()
	{
		GAPJGAKDAII.LPGHBBNLIFA();
		GAPJGAKDAII.OnHrefChangedDelegate = PHNOBEMOCIL;
		GAPJGAKDAII.OnRichTextCountChangedDelegate = HMLOKKMPPBE;
	}

	public override bool NDHADJJPAMN(int JINOKPDFADM, int HIHDCPBDGDB)
	{
		if (JMMIACIEGJP != null && !JMMIACIEGJP.DEOOHCJODFP())
		{
			return OEMJMBAPGAO();
		}
		return JMMIACIEGJP.NDHADJJPAMN(JINOKPDFADM, HIHDCPBDGDB);
	}

	public override void MADLFDAGOMO()
	{
		JMMIACIEGJP.DIAOCBNCOLB();
	}

	private void PHNOBEMOCIL()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < (int)((ushort[])/*Error near IL_0004: Stack underflow*/)[(ulong)/*Error near IL_0003: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public override bool MOELLDJAFMN()
	{
		if (GAPJGAKDAII != null)
		{
			return GAPJGAKDAII.LGPAJACHNAB > 0;
		}
		return false;
	}

	public override void HPFBKDLFPIF()
	{
		if (JMMIACIEGJP != null)
		{
			JMMIACIEGJP.NMMJGBLBMCC();
			EAHFCLCHNPL.MGBABOEPEIH(JMMIACIEGJP);
			JMMIACIEGJP = null;
		}
	}

	public override void FCNJILPJJJP()
	{
		base.FCNJILPJJJP();
		JMMIACIEGJP = EAHFCLCHNPL.CPHAJOBJLKL(EAHFCLCHNPL.PDGBGJBODJB.RichTextHrefSelectable) as EMBNEFCNLFN;
		JMMIACIEGJP.LPGHBBNLIFA(MDOEPDEILIN.richText, MDOEPDEILIN.mLoopType, BHHDFGNPJGE.focusMode, MDOEPDEILIN.scrollRect);
	}

	public override void EAJPPNFGPKC()
	{
	}

	private void HMLOKKMPPBE()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < (int)((ushort[])/*Error near IL_0004: Stack underflow*/)[(ulong)/*Error near IL_0003: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public override void EBIKHOOHOCH(bool EECHJBEKAJE = true)
	{
		if (EECHJBEKAJE && JMMIACIEGJP != null)
		{
			JMMIACIEGJP.NMMJGBLBMCC();
		}
	}

	public override void HPLJKFPDDLE(object OIAPNLFMIFI, bool MJCHDMEICGH = false)
	{
	}

	public override bool OGELFBACAHG(Vector3 MJKKFAGFKPA)
	{
		return JMMIACIEGJP.NNOKGGENEOD(MJKKFAGFKPA);
	}

	public override object ICOGGLOKGGK()
	{
		return JMMIACIEGJP;
	}

	public override bool OEMJMBAPGAO()
	{
		if (MDOEPDEILIN.richText != null && MDOEPDEILIN.richText.IsActive())
		{
			JMMIACIEGJP.CBFEHLMNHLO();
			return true;
		}
		return false;
	}

	protected override void FAGHHFMMNLH(bool ADONHAJJFOE = false)
	{
		base.FAGHHFMMNLH();
		if (!(GAPJGAKDAII != null))
		{
			BHHDFGNPJGE.focusMode = NDLPBGGFIIO.BMIKAFKBLKO.Click;
			GAPJGAKDAII = BHHDFGNPJGE.gameObject.GGIKAPJFCNL<UIRichTextGroupRoot>();
		}
	}
}
