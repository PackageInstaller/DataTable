using UnityEngine;

public class HKOANGAOOLE : IDFDOGBMKJG
{
	private UIRichTextGroupRoot GAPJGAKDAII;

	private JLBAIFONCFO IJHJANFBHLC;

	public override bool NDHADJJPAMN(int JINOKPDFADM, int HIHDCPBDGDB)
	{
		if (IJHJANFBHLC != null && !IJHJANFBHLC.DEOOHCJODFP())
		{
			return OEMJMBAPGAO();
		}
		bool result = IJHJANFBHLC.NDHADJJPAMN(JINOKPDFADM, HIHDCPBDGDB);
		EAJPPNFGPKC();
		return result;
	}

	private void GMKIKEOOHBE()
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

	protected override void EANFJGHKCNK()
	{
		if (GAPJGAKDAII != null)
		{
			GAPJGAKDAII.OnHrefChangedDelegate = null;
			GAPJGAKDAII.OnRichTextCountChangedDelegate = null;
		}
		GAPJGAKDAII = null;
		if (IJHJANFBHLC != null)
		{
			EAHFCLCHNPL.MGBABOEPEIH(IJHJANFBHLC);
			IJHJANFBHLC = null;
		}
	}

	public override object ICOGGLOKGGK()
	{
		return IJHJANFBHLC;
	}

	public override bool OGELFBACAHG(Vector3 MJKKFAGFKPA)
	{
		bool result = IJHJANFBHLC.NNOKGGENEOD(MJKKFAGFKPA);
		EAJPPNFGPKC();
		return result;
	}

	public override void MADLFDAGOMO()
	{
		IJHJANFBHLC.DIAOCBNCOLB();
	}

	public override void EBIKHOOHOCH(bool EECHJBEKAJE = true)
	{
		if (EECHJBEKAJE && IJHJANFBHLC != null)
		{
			IJHJANFBHLC.NMMJGBLBMCC();
		}
	}

	public override bool OEMJMBAPGAO()
	{
		if (!MOELLDJAFMN())
		{
			return false;
		}
		if (GAPJGAKDAII != null && GAPJGAKDAII.LGPAJACHNAB > 0)
		{
			IJHJANFBHLC.CBFEHLMNHLO();
			EAJPPNFGPKC();
			return true;
		}
		return false;
	}

	protected override void FAGHHFMMNLH(bool ADONHAJJFOE = false)
	{
		if (!(GAPJGAKDAII != null))
		{
			BHHDFGNPJGE.focusMode = NDLPBGGFIIO.BMIKAFKBLKO.Click;
			BHHDFGNPJGE.submitPsHintContainer = null;
			GAPJGAKDAII = BHHDFGNPJGE.gameObject.GGIKAPJFCNL<UIRichTextGroupRoot>();
		}
	}

	public override void AFKAKMADGHJ()
	{
		GAPJGAKDAII.LPGHBBNLIFA();
		GAPJGAKDAII.OnHrefChangedDelegate = LJCNMCNDENA;
		GAPJGAKDAII.OnRichTextCountChangedDelegate = GMKIKEOOHBE;
	}

	public override void HPLJKFPDDLE(object OIAPNLFMIFI, bool MJCHDMEICGH = false)
	{
	}

	public override EAHFCLCHNPL.PDGBGJBODJB IBAJPAAAHLK()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override void HPFBKDLFPIF()
	{
		if (IJHJANFBHLC != null)
		{
			EAHFCLCHNPL.MGBABOEPEIH(IJHJANFBHLC);
			IJHJANFBHLC = null;
		}
	}

	public override void EAJPPNFGPKC()
	{
		if (!(MDOEPDEILIN.scrollRect == null) && IJHJANFBHLC != null)
		{
			MDOEPDEILIN.scrollRect.LAMKHKIBFAM(IJHJANFBHLC.LKLHEMFLIOB.rectTransform, IJHJANFBHLC.LCDHLCCAOCD());
		}
	}

	public override bool MOELLDJAFMN()
	{
		if (GAPJGAKDAII != null)
		{
			return GAPJGAKDAII.LGPAJACHNAB > 0;
		}
		return false;
	}

	private void LJCNMCNDENA()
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

	public override void FCNJILPJJJP()
	{
		if (IJHJANFBHLC == null)
		{
			IJHJANFBHLC = EAHFCLCHNPL.CPHAJOBJLKL(EAHFCLCHNPL.PDGBGJBODJB.RichTextHrefGroupSelectable) as JLBAIFONCFO;
			IJHJANFBHLC.LPGHBBNLIFA(GAPJGAKDAII, MDOEPDEILIN.mLoopType, BHHDFGNPJGE.focusMode, MDOEPDEILIN.scrollRect);
		}
	}
}
