using UnityEngine;
using UnityEngine.EventSystems;

public class FMMFBECCLHP : IDFDOGBMKJG
{
	private SymbolTextGroupRoot DCNLOKPEGOA;

	private HIMLFDJAKHD BANFLKAIIKN;

	public override object ICOGGLOKGGK()
	{
		return BANFLKAIIKN;
	}

	public override void MADLFDAGOMO()
	{
		BANFLKAIIKN.DIAOCBNCOLB();
	}

	protected override void FAGHHFMMNLH(bool ADONHAJJFOE = false)
	{
		if (!(DCNLOKPEGOA != null))
		{
			BHHDFGNPJGE.focusMode = NDLPBGGFIIO.BMIKAFKBLKO.Hover;
			DCNLOKPEGOA = BHHDFGNPJGE.gameObject.GGIKAPJFCNL<SymbolTextGroupRoot>();
		}
	}

	private bool KBCFBLKKJHA()
	{
		if (MDOEPDEILIN.NeedScrollToBottom && BHHDFGNPJGE.BindScroll != null)
		{
			float num = 0f;
			Vector2 vector = NDLPBGGFIIO.JKDLLCINJED<Vector2>(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LeftStick);
			float num2 = Mathf.Abs(vector.x);
			float num3 = Mathf.Abs(vector.y);
			if (BHHDFGNPJGE.BindScroll.vertical)
			{
				num += vector.y;
				if (num2 > num3 && num2 > 0.5f)
				{
					return false;
				}
			}
			else
			{
				num += vector.x;
				if (num3 > num2 && num3 > 0.5f)
				{
					return false;
				}
			}
			PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
			if (BHHDFGNPJGE.BindScroll.vertical)
			{
				pointerEventData.scrollDelta = new Vector2(0f, num);
			}
			else
			{
				pointerEventData.scrollDelta = new Vector2(num, 0f);
			}
			BHHDFGNPJGE.BindScroll.OnScroll(pointerEventData);
			return !ACIBCKBEFJB.LECJLDPOIPP(BHHDFGNPJGE.BindScroll, MDOEPDEILIN.NeedScrollTolerance);
		}
		return false;
	}

	public override bool OGELFBACAHG(Vector3 MJKKFAGFKPA)
	{
		bool result = BANFLKAIIKN.NNOKGGENEOD(MJKKFAGFKPA);
		EAJPPNFGPKC();
		return result;
	}

	public override void FCNJILPJJJP()
	{
		if (BANFLKAIIKN == null)
		{
			BANFLKAIIKN = EAHFCLCHNPL.CPHAJOBJLKL(EAHFCLCHNPL.PDGBGJBODJB.SymbolTextGroupHrefSelectable) as HIMLFDJAKHD;
			BANFLKAIIKN.LPGHBBNLIFA(DCNLOKPEGOA, MDOEPDEILIN.mLoopType, BHHDFGNPJGE.focusMode, MDOEPDEILIN.scrollRect);
			HIJBMOANIDF();
		}
	}

	protected override void EANFJGHKCNK()
	{
		if (DCNLOKPEGOA != null)
		{
			DCNLOKPEGOA.OnHrefChangedDelegate = null;
			DCNLOKPEGOA.OnRichTextCountChangedDelegate = null;
		}
		DCNLOKPEGOA = null;
		if (BANFLKAIIKN != null)
		{
			EAHFCLCHNPL.MGBABOEPEIH(BANFLKAIIKN);
			BANFLKAIIKN = null;
		}
	}

	public override void EBIKHOOHOCH(bool EECHJBEKAJE = true)
	{
		if (BANFLKAIIKN != null)
		{
			BANFLKAIIKN.NMMJGBLBMCC();
		}
	}

	public override bool NDHADJJPAMN(int JINOKPDFADM, int HIHDCPBDGDB)
	{
		if (BANFLKAIIKN != null && !BANFLKAIIKN.DEOOHCJODFP())
		{
			if (MDOEPDEILIN.NeedScrollToBottom && BHHDFGNPJGE.BindScroll != null)
			{
				if (DEGPPNOLJKA() && BHHDFGNPJGE.BAJNGKONOKI())
				{
					return OEMJMBAPGAO();
				}
				return KBCFBLKKJHA();
			}
			return OEMJMBAPGAO();
		}
		if (JINOKPDFADM == 0 && HIHDCPBDGDB == 0)
		{
			return false;
		}
		if (BANFLKAIIKN.NDHADJJPAMN(JINOKPDFADM, HIHDCPBDGDB))
		{
			EAJPPNFGPKC();
			return true;
		}
		return KBCFBLKKJHA();
	}

	public override void HPLJKFPDDLE(object OIAPNLFMIFI, bool MJCHDMEICGH = false)
	{
	}

	public override bool NMHODFCCHHF()
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (long)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xBF*/;
	}

	public override EAHFCLCHNPL.PDGBGJBODJB IBAJPAAAHLK()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override void HPFBKDLFPIF()
	{
		if (BANFLKAIIKN != null)
		{
			BANFLKAIIKN.NMMJGBLBMCC();
			EAHFCLCHNPL.MGBABOEPEIH(BANFLKAIIKN);
			BANFLKAIIKN = null;
		}
	}

	public bool DEGPPNOLJKA()
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (long)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xBF*/;
	}

	public override bool OEMJMBAPGAO()
	{
		if (DCNLOKPEGOA != null && DCNLOKPEGOA.LGPAJACHNAB > 0)
		{
			BANFLKAIIKN.CBFEHLMNHLO();
			EAJPPNFGPKC();
			return true;
		}
		return false;
	}

	private unsafe void EAMGMMFNFOB()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_000a: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ <= (int)((short[])/*Error near IL_0004: Stack underflow*/)[(uint)/*Error near IL_0003: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000c: Stack underflow*/ <= (int)((uint[])/*Error near IL_000a: Stack underflow*/)[*(long*)(nint)/*Error near IL_0009: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	private unsafe void JDCAKELEJLL()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_000a: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ <= (int)((short[])/*Error near IL_0004: Stack underflow*/)[(uint)/*Error near IL_0003: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000c: Stack underflow*/ <= (int)((uint[])/*Error near IL_000a: Stack underflow*/)[*(long*)(nint)/*Error near IL_0009: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	public override void EAJPPNFGPKC()
	{
		if (!(MDOEPDEILIN.scrollRect == null) && BANFLKAIIKN != null && !(BANFLKAIIKN.LKLHEMFLIOB == null))
		{
			Vector3 oEKBDIEELED = BANFLKAIIKN.LCDHLCCAOCD().center;
			oEKBDIEELED.y = BANFLKAIIKN.LKLHEMFLIOB.rectTransform.rect.height / 2f - oEKBDIEELED.y;
			MDOEPDEILIN.scrollRect.LAMKHKIBFAM(BANFLKAIIKN.LKLHEMFLIOB.rectTransform, oEKBDIEELED);
		}
	}

	public override void AFKAKMADGHJ()
	{
		DCNLOKPEGOA.LPGHBBNLIFA();
		DCNLOKPEGOA.OnHrefChangedDelegate = JDCAKELEJLL;
		DCNLOKPEGOA.OnRichTextCountChangedDelegate = EAMGMMFNFOB;
	}
}
