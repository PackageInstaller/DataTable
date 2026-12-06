using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;

public abstract class AMLJHEGFDKH
{
	protected JOHBJLDBAFE EEAOMFOBOPO;

	protected HJIDLMLOJGF LLHOJABNPAH;

	private RectTransform CGFLFKCDKJB;

	public HJIDLMLOJGF MHKODMDMAPH => LLHOJABNPAH;

	public void FIPBOLJNDOL()
	{
		if (LLHOJABNPAH == HJIDLMLOJGF.Bag)
		{
			EEAOMFOBOPO.LPPAJJGAGKC(JOHBJLDBAFE.INNEMLMMAOL.None);
		}
		else
		{
			EEAOMFOBOPO.LPPAJJGAGKC(OMNKJEGBDFA.IKMKPKJLMMA ? JOHBJLDBAFE.INNEMLMMAOL.Disable : JOHBJLDBAFE.INNEMLMMAOL.None);
		}
	}

	public bool GCJMNMPOMBB()
	{
		if (OMNKJEGBDFA.MCNIPAJHLGL != null)
		{
			return OMNKJEGBDFA.GFAPNOCPECO(EEAOMFOBOPO.CDKMICPOBLN(), OMNKJEGBDFA.BBPGBPPNOFI);
		}
		return false;
	}

	public bool OPBHIEDJIBB(KDICHLANMMG MCNIPAJHLGL)
	{
		NJEDNGHNLKB nJEDNGHNLKB = MCNIPAJHLGL?.FEGHKMHMHPE;
		if (nJEDNGHNLKB == null)
		{
			return false;
		}
		int num = 0;
		bool flag = false;
		if (LLHOJABNPAH == HJIDLMLOJGF.Equip)
		{
			OIJFLKHENML oIJFLKHENML = nJEDNGHNLKB.DGCLFFFHGPI();
			if (oIJFLKHENML == null)
			{
				return false;
			}
			if (oIJFLKHENML.PAPJDGEPNMB == 305)
			{
				KNAOGKHFFAI dataById = LKPKEOCIFAI.OHNOJKDECAP.GetDataById(nJEDNGHNLKB.LPPNHNIELOA, ignoreEmpty: true);
				if (dataById == null)
				{
					return false;
				}
				num = (int)(dataById.PAPJDGEPNMB - 1);
			}
			else
			{
				if (oIJFLKHENML.PAPJDGEPNMB != 316)
				{
					return false;
				}
				PIFPDLFAIHL dataById2 = LKPKEOCIFAI.AIJEAGOAKEF.GetDataById(nJEDNGHNLKB.LPPNHNIELOA, ignoreEmpty: true);
				if (dataById2 == null)
				{
					return false;
				}
				num = (int)(dataById2.PAPJDGEPNMB - 1);
				flag = true;
			}
		}
		if (!OMNKJEGBDFA.APBILCPJAII(nJEDNGHNLKB, LLHOJABNPAH, num))
		{
			return false;
		}
		switch (LLHOJABNPAH)
		{
		case HJIDLMLOJGF.Repo:
		case HJIDLMLOJGF.Safe:
		case HJIDLMLOJGF.Bag:
		case HJIDLMLOJGF.Season:
		case HJIDLMLOJGF.AttachmentRepo:
			ANKHKMGHHOB.MLBDIJOEAFN(nJEDNGHNLKB.LPPNHNIELOA);
			return Singleton<MHJIIPMGNOD>.Instance.CFCAHOGICMM(nJEDNGHNLKB, MCNIPAJHLGL.MFKPKHGPOCK, MCNIPAJHLGL.KMGKMBGJOCK, LLHOJABNPAH, HBGEGBEDIFP: false, null, MCNIPAJHLGL.KDPAHBCGJBA) >= 0;
		case HJIDLMLOJGF.Fast:
		{
			RepeatedField<uint> fPGCLNKFNBB = Singleton<MHJIIPMGNOD>.Instance.FPGCLNKFNBB;
			for (int i = 0; i < fPGCLNKFNBB.Count; i++)
			{
				if (fPGCLNKFNBB[i] == 0)
				{
					return OMNKJEGBDFA.AGFKKOCPICG((uint)i, new ANKHKMGHHOB.HAMFMEHIKFN
					{
						ICEEOKIEEPA = nJEDNGHNLKB,
						FNABKCDNAAD = (int)MCNIPAJHLGL.MFKPKHGPOCK,
						BLPHELPGJIA = MCNIPAJHLGL.KMGKMBGJOCK
					});
				}
			}
			return false;
		}
		case HJIDLMLOJGF.Equip:
			if (flag)
			{
				NJEDNGHNLKB nJEDNGHNLKB2 = Singleton<MHJIIPMGNOD>.Instance.CDLJNFDMLKC[num];
				if (nJEDNGHNLKB2.NMKNFHAPBBA == null || (nJEDNGHNLKB2.NMKNFHAPBBA.PNJDHEGNJDL.Count > 0 && nJEDNGHNLKB2.NMKNFHAPBBA.PNJDHEGNJDL[0] != 0))
				{
					return false;
				}
				Singleton<MHJIIPMGNOD>.Instance.GGPNBADIGDA(MCNIPAJHLGL.MFKPKHGPOCK, MCNIPAJHLGL.KMGKMBGJOCK, (uint)num, HJIDLMLOJGF.Equip);
				return true;
			}
			if (Singleton<MHJIIPMGNOD>.Instance.CDLJNFDMLKC[num].LPPNHNIELOA != 0)
			{
				return false;
			}
			ANKHKMGHHOB.FOFEFOGPLAP(nJEDNGHNLKB.LPPNHNIELOA);
			Singleton<MHJIIPMGNOD>.Instance.CKADFGECACF(MCNIPAJHLGL.MFKPKHGPOCK, MCNIPAJHLGL.KMGKMBGJOCK, (uint)num, HJIDLMLOJGF.Equip, 0u, 0u, null, MCNIPAJHLGL.KDPAHBCGJBA, 0uL);
			return true;
		default:
			return false;
		}
	}

	protected AMLJHEGFDKH()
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

	public void BOKHEDJKKFB(HJIDLMLOJGF BOBIJPGOLGB)
	{
		if (OMNKJEGBDFA.IKMKPKJLMMA)
		{
			return;
		}
		KDICHLANMMG mCNIPAJHLGL = OMNKJEGBDFA.MCNIPAJHLGL;
		if (mCNIPAJHLGL != null && mCNIPAJHLGL.KMGKMBGJOCK == HJIDLMLOJGF.Fast && LLHOJABNPAH != HJIDLMLOJGF.Fast)
		{
			EEAOMFOBOPO.LPPAJJGAGKC(JOHBJLDBAFE.INNEMLMMAOL.Invalid);
		}
		else if (BOBIJPGOLGB == LLHOJABNPAH)
		{
			if (LLHOJABNPAH == HJIDLMLOJGF.Equip)
			{
				NJEDNGHNLKB fEGHKMHMHPE = OMNKJEGBDFA.MCNIPAJHLGL.FEGHKMHMHPE;
				switch (fEGHKMHMHPE.DGCLFFFHGPI().PAPJDGEPNMB)
				{
				case 305:
					EEAOMFOBOPO.LPPAJJGAGKC(JOHBJLDBAFE.INNEMLMMAOL.Valid);
					break;
				case 316:
					EEAOMFOBOPO.LPPAJJGAGKC(OMNKJEGBDFA.PLDFIPDGECC(fEGHKMHMHPE, HJIDLMLOJGF.Equip) ? JOHBJLDBAFE.INNEMLMMAOL.Valid : JOHBJLDBAFE.INNEMLMMAOL.Invalid);
					break;
				default:
					EEAOMFOBOPO.LPPAJJGAGKC(JOHBJLDBAFE.INNEMLMMAOL.Invalid);
					break;
				}
			}
			else if (LLHOJABNPAH == HJIDLMLOJGF.Fast)
			{
				if (OMNKJEGBDFA.MCNIPAJHLGL.FEGHKMHMHPE.BBNIHFNPDFO().JFICBJBHEIC != 0)
				{
					EEAOMFOBOPO.LPPAJJGAGKC(JOHBJLDBAFE.INNEMLMMAOL.Valid);
				}
				else
				{
					EEAOMFOBOPO.LPPAJJGAGKC(JOHBJLDBAFE.INNEMLMMAOL.Invalid);
				}
			}
			else
			{
				NJEDNGHNLKB nJEDNGHNLKB = OMNKJEGBDFA.MCNIPAJHLGL?.FEGHKMHMHPE;
				EEAOMFOBOPO.LPPAJJGAGKC((nJEDNGHNLKB != null && OMNKJEGBDFA.PLDFIPDGECC(nJEDNGHNLKB, LLHOJABNPAH)) ? JOHBJLDBAFE.INNEMLMMAOL.Valid : JOHBJLDBAFE.INNEMLMMAOL.Invalid);
			}
		}
		else
		{
			EEAOMFOBOPO.LPPAJJGAGKC(JOHBJLDBAFE.INNEMLMMAOL.None);
		}
	}

	public void MBFNLIOGMBA(RectTransform FHPEIBHNCNJ)
	{
		CGFLFKCDKJB = FHPEIBHNCNJ;
	}

	public abstract void LKOLLIOIEBI();

	public bool BDHCINAJDOI()
	{
		if (CGFLFKCDKJB != null && !ANKHKMGHHOB.BDHCINAJDOI(CGFLFKCDKJB))
		{
			return false;
		}
		return ANKHKMGHHOB.BDHCINAJDOI(EEAOMFOBOPO.CDKMICPOBLN());
	}

	public abstract void POHPJCMBLBN();

	public abstract void PKBKGFGNFBL(HJIDLMLOJGF KMGKMBGJOCK, uint CDIPFANGEPI = 0u);
}
