using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using GF2.Data;

[DefaultMember("Item")]
[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
public class EKFMEMBGEFK : IEnumerable<KeyValuePair<DevelopProperty, int>>, IEnumerable, AGJJAJMOEEO, ADBLGNPIBCJ
{
	public struct OMEPBBOCGNF(EKFMEMBGEFK CFFDCACHDKM) : IEnumerator<KeyValuePair<DevelopProperty, int>>, IEnumerator, IDisposable
	{
		private int JFDBEBMJNEE = 0;

		private KeyValuePair<DevelopProperty, int> JOCLPKEJGPM = default;

		private EKFMEMBGEFK CFFDCACHDKM = CFFDCACHDKM;

		public KeyValuePair<DevelopProperty, int> CPBCCELOMJJ => JOCLPKEJGPM;

		object IEnumerator.Current => CPBCCELOMJJ;

		public bool MoveNext()
		{
			while (JFDBEBMJNEE < CFFDCACHDKM.HPFMFCHJBLG.Length)
			{
				if (CFFDCACHDKM.NDMCODKNCEC[JFDBEBMJNEE] != GFBPHFOLAIJ.Invalid)
				{
					JOCLPKEJGPM = new KeyValuePair<DevelopProperty, int>(JFDBEBMJNEE.KNNEDIMFAJN(), FHHADCDIMAB.MEKONCAOKFG(CFFDCACHDKM.HPFMFCHJBLG[JFDBEBMJNEE]));
					JFDBEBMJNEE++;
					return true;
				}
				JFDBEBMJNEE++;
			}
			JFDBEBMJNEE = CFFDCACHDKM.HPFMFCHJBLG.Length + 1;
			JOCLPKEJGPM = default;
			return false;
		}

		public void Reset()
		{
			JFDBEBMJNEE = 0;
			JOCLPKEJGPM = default;
		}

		public void Dispose()
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}
	}

	[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
	private FHHADCDIMAB[] HPFMFCHJBLG;

	[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
	private GFBPHFOLAIJ[] NDMCODKNCEC;

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public int JOKJKBCBJAG(DevelopProperty JJHIEGJDPCP)
	{
		int num = JJHIEGJDPCP.FOCKKMGANLH();
		if (NDMCODKNCEC[num] == GFBPHFOLAIJ.Invalid)
		{
			NKPCJIMOOLG.HCACLDKOOCC("访问了不存在的属性：" + JJHIEGJDPCP);
		}
		return FHHADCDIMAB.MEKONCAOKFG(HPFMFCHJBLG[num]);
	}

	public void HPBNKJPDKIC(DevelopProperty JJHIEGJDPCP, int IMBDBDFDNLH)
	{
		int num = JJHIEGJDPCP.FOCKKMGANLH();
		if (NDMCODKNCEC[num] != GFBPHFOLAIJ.Locked)
		{
			HPFMFCHJBLG[num] = FHHADCDIMAB.MEKONCAOKFG(value);
			NDMCODKNCEC[num] = GFBPHFOLAIJ.Valid;
		}
	}

	public bool PJLPKNLMIEL(DevelopProperty JJHIEGJDPCP, out int IMBDBDFDNLH)
	{
		int num = JJHIEGJDPCP.FOCKKMGANLH();
		if (NDMCODKNCEC[num] != GFBPHFOLAIJ.Invalid)
		{
			IMBDBDFDNLH = FHHADCDIMAB.MEKONCAOKFG(HPFMFCHJBLG[num]);
			return true;
		}
		IMBDBDFDNLH = 0;
		return false;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > checked(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ < /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public bool AEKKIFDNCHB(DevelopProperty JJHIEGJDPCP)
	{
		return NDMCODKNCEC[JJHIEGJDPCP.FOCKKMGANLH()] == GFBPHFOLAIJ.Locked;
	}

	public bool HJIKLJHBBCE(DevelopProperty JJHIEGJDPCP)
	{
		return NDMCODKNCEC[JJHIEGJDPCP.FOCKKMGANLH()] != GFBPHFOLAIJ.Invalid;
	}

	public virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		HNHBCCDGDDP.HLLDFDHEBDH(HPFMFCHJBLG);
		HPFMFCHJBLG = null;
		HNHBCCDGDDP.HLLDFDHEBDH(NDMCODKNCEC);
		NDMCODKNCEC = null;
	}

	public void BPHECINOEEH(DevelopProperty JJHIEGJDPCP)
	{
		int num = JJHIEGJDPCP.FOCKKMGANLH();
		NDMCODKNCEC[num] = GFBPHFOLAIJ.Invalid;
		HPFMFCHJBLG[num] = FHHADCDIMAB.MEKONCAOKFG(0);
	}

	public EKFMEMBGEFK()
	{
		HPFMFCHJBLG = new FHHADCDIMAB[NALGPDJGEOG.PEKIFAEDCJA.Count + 1];
		NDMCODKNCEC = new GFBPHFOLAIJ[HPFMFCHJBLG.Length];
	}

	protected void KDDHKNKGMEJ(in BCBMILDPBKN AIMECIJPGKH, EEOOCJKKFLF MLJAAIOBKGA)
	{
		HPFMFCHJBLG = MLJAAIOBKGA.DILACAFPPLJ<FHHADCDIMAB>(AIMECIJPGKH.HPFMFCHJBLG);
		NDMCODKNCEC = MLJAAIOBKGA.DILACAFPPLJ<GFBPHFOLAIJ>(AIMECIJPGKH.NDMCODKNCEC);
	}

	IEnumerator<KeyValuePair<DevelopProperty, int>> IEnumerable<KeyValuePair<DevelopProperty, int>>.GetEnumerator()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > checked(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ < /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public virtual void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, MEJHJDAGJPP(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	public virtual void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<BCBMILDPBKN>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	public BCBMILDPBKN MEJHJDAGJPP(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return new BCBMILDPBKN
		{
			HPFMFCHJBLG = MLJAAIOBKGA.NBJAIIHOMJG(HPFMFCHJBLG),
			NDMCODKNCEC = MLJAAIOBKGA.NBJAIIHOMJG(NDMCODKNCEC)
		};
	}

	public void NIJCKENBIHJ()
	{
		if (HPFMFCHJBLG != null)
		{
			Array.Clear(HPFMFCHJBLG, 0, HPFMFCHJBLG.Length);
		}
		if (NDMCODKNCEC != null)
		{
			Array.Clear(NDMCODKNCEC, 0, NDMCODKNCEC.Length);
		}
	}

	public void GMAAODLDPNI(DevelopProperty JJHIEGJDPCP)
	{
		NDMCODKNCEC[JJHIEGJDPCP.FOCKKMGANLH()] = GFBPHFOLAIJ.Locked;
	}

	public void IDHNKHMOEHN(DevelopProperty JJHIEGJDPCP)
	{
		NDMCODKNCEC[JJHIEGJDPCP.FOCKKMGANLH()] = GFBPHFOLAIJ.Valid;
	}

	public OMEPBBOCGNF GGGLCIHLBOA()
	{
		return new OMEPBBOCGNF(this);
	}
}
