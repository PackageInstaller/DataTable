using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

internal sealed class FBNBHJHDFJH
{
	private sealed class AEMKOCOCIOP
	{
		public GBILFDIJNJE ACCGGGPIHAM;

		public GBILFDIJNJE FMDHHEJLPML;

		public GBILFDIJNJE EPCMFJADIGC;

		public GOOAOGCPNHL.CELNEHJGCNI[] MGGAMAAKFEI;

		public Vector2 KLGCCLHBEBI;

		public Vector2 BLIFLHDPLLA;

		public Vector2 GBCIPAMJFJB;

		private double AADCGFGOEEC;

		public Vector2 IHOAEJEFOGN(GOOAOGCPNHL.CELNEHJGCNI PLBJLNMMDCI)
		{
			ALFGMALPGEP(PLBJLNMMDCI, out var LAPECPONGPF, out var HDONKAAPFGN, out var GMHDEKFFAEH);
			return KLGCCLHBEBI * (float)LAPECPONGPF + BLIFLHDPLLA * (float)HDONKAAPFGN + GBCIPAMJFJB * (float)GMHDEKFFAEH;
		}

		public Vector3 BMPKMJAHGJB(GOOAOGCPNHL.CELNEHJGCNI PLBJLNMMDCI)
		{
			ALFGMALPGEP(PLBJLNMMDCI, out var _, out var HDONKAAPFGN, out var GMHDEKFFAEH);
			return ACCGGGPIHAM.NNFGGLHEJEH + (FMDHHEJLPML.NNFGGLHEJEH - ACCGGGPIHAM.NNFGGLHEJEH) * (float)HDONKAAPFGN + (EPCMFJADIGC.NNFGGLHEJEH - ACCGGGPIHAM.NNFGGLHEJEH) * (float)GMHDEKFFAEH;
		}

		public AEMKOCOCIOP(GBILFDIJNJE LAPECPONGPF, GBILFDIJNJE HDONKAAPFGN, GBILFDIJNJE GMHDEKFFAEH, Vector2 OEBPILDILAG, Vector2 ELAGFNDNDIB, Vector2 ELDMKPEGDEE)
		{
			ACCGGGPIHAM = LAPECPONGPF;
			FMDHHEJLPML = HDONKAAPFGN;
			EPCMFJADIGC = GMHDEKFFAEH;
			KLGCCLHBEBI = OEBPILDILAG;
			BLIFLHDPLLA = ELAGFNDNDIB;
			GBCIPAMJFJB = ELDMKPEGDEE;
			MGGAMAAKFEI = new GOOAOGCPNHL.CELNEHJGCNI[3]
			{
				FMGBEOFMIDM(ACCGGGPIHAM),
				FMGBEOFMIDM(FMDHHEJLPML),
				FMGBEOFMIDM(EPCMFJADIGC)
			};
			AADCGFGOEEC = DNPPFGPGIGC(MGGAMAAKFEI[0], MGGAMAAKFEI[1], MGGAMAAKFEI[2]);
			if (AADCGFGOEEC <= 0.0)
			{
				throw new InvalidOperationException("Projected Support triangle has degenerate XZ coordinates.");
			}
		}

		private void ALFGMALPGEP(GOOAOGCPNHL.CELNEHJGCNI PLBJLNMMDCI, out double LAPECPONGPF, out double HDONKAAPFGN, out double GMHDEKFFAEH)
		{
			HDONKAAPFGN = ((PLBJLNMMDCI.MDLJCPCEJCM - MGGAMAAKFEI[0].MDLJCPCEJCM) * (MGGAMAAKFEI[2].JNMGEKPDOCF - MGGAMAAKFEI[0].JNMGEKPDOCF) - (PLBJLNMMDCI.JNMGEKPDOCF - MGGAMAAKFEI[0].JNMGEKPDOCF) * (MGGAMAAKFEI[2].MDLJCPCEJCM - MGGAMAAKFEI[0].MDLJCPCEJCM)) / AADCGFGOEEC;
			GMHDEKFFAEH = ((MGGAMAAKFEI[1].MDLJCPCEJCM - MGGAMAAKFEI[0].MDLJCPCEJCM) * (PLBJLNMMDCI.JNMGEKPDOCF - MGGAMAAKFEI[0].JNMGEKPDOCF) - (MGGAMAAKFEI[1].JNMGEKPDOCF - MGGAMAAKFEI[0].JNMGEKPDOCF) * (PLBJLNMMDCI.MDLJCPCEJCM - MGGAMAAKFEI[0].MDLJCPCEJCM)) / AADCGFGOEEC;
			LAPECPONGPF = 1.0 - HDONKAAPFGN - GMHDEKFFAEH;
		}

		public double EIDIBPDDAPG(GOOAOGCPNHL.CELNEHJGCNI PLBJLNMMDCI)
		{
			ALFGMALPGEP(PLBJLNMMDCI, out var LAPECPONGPF, out var HDONKAAPFGN, out var GMHDEKFFAEH);
			return (double)ACCGGGPIHAM.IGFIFGLIPDK * LAPECPONGPF + (double)FMDHHEJLPML.IGFIFGLIPDK * HDONKAAPFGN + (double)EPCMFJADIGC.IGFIFGLIPDK * GMHDEKFFAEH;
		}
	}

	private sealed class CMJPPINEIOK
	{
		public AEMKOCOCIOP BFBNFOLEOFE;

		public GOOAOGCPNHL.CELNEHJGCNI[] BLGEHPHBKPD;

		public GOOAOGCPNHL.CELNEHJGCNI[] BPACEIGIGMN;

		public PAGPEGGKCKL NMEDPJGNNGC;

		public int[] JDEPPHKMMHG;

		public Vector3 BMPKMJAHGJB(GOOAOGCPNHL.CELNEHJGCNI PLBJLNMMDCI)
		{
			if (JDEPPHKMMHG == null)
			{
				return BFBNFOLEOFE.BMPKMJAHGJB(PLBJLNMMDCI);
			}
			for (int i = 1; i + 1 < BPACEIGIGMN.Length; i++)
			{
				double num = DNPPFGPGIGC(BPACEIGIGMN[0], BPACEIGIGMN[i], BPACEIGIGMN[i + 1]);
				if (!(num <= 0.0))
				{
					double num2 = DNPPFGPGIGC(BPACEIGIGMN[0], PLBJLNMMDCI, BPACEIGIGMN[i + 1]) / num;
					double num3 = DNPPFGPGIGC(BPACEIGIGMN[0], BPACEIGIGMN[i], PLBJLNMMDCI) / num;
					if (!(num2 < -1E-10) && !(num3 < -1E-10) && !(num2 + num3 > 1.0000000001))
					{
						Vector3 vector = NMEDPJGNNGC.JDEPPHKMMHG.get_Item(JDEPPHKMMHG[0]);
						Vector3 vector2 = NMEDPJGNNGC.JDEPPHKMMHG.get_Item(JDEPPHKMMHG[i]);
						Vector3 vector3 = NMEDPJGNNGC.JDEPPHKMMHG.get_Item(JDEPPHKMMHG[i + 1]);
						return NMEDPJGNNGC.EEICGDNBCHC.TransformPoint(vector + (vector2 - vector) * (float)num2 + (vector3 - vector) * (float)num3);
					}
				}
			}
			return BFBNFOLEOFE.BMPKMJAHGJB(PLBJLNMMDCI);
		}

		public CMJPPINEIOK()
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
	}

	private sealed class MPKJJPDOJOK
	{
		public GOOAOGCPNHL.CELNEHJGCNI[] BLGEHPHBKPD;

		public List<int> NAIJCLKMPEF = new List<int>();
	}

	[CompilerGenerated]
	private sealed class FEFJKNKJHBG
	{
		public AEMKOCOCIOP first;

		public AEMKOCOCIOP second;

		public FEFJKNKJHBG()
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

		internal double CBKMHIPPINJ(GOOAOGCPNHL.CELNEHJGCNI point)
		{
			return first.EIDIBPDDAPG(point) - second.EIDIBPDDAPG(point);
		}
	}

	[CompilerGenerated]
	private sealed class JPFCIOOGHGI
	{
		public GOOAOGCPNHL.CELNEHJGCNI a;

		public GOOAOGCPNHL.CELNEHJGCNI b;

		internal double HGALHCINOND(GOOAOGCPNHL.CELNEHJGCNI point)
		{
			return DNPPFGPGIGC(a, b, point);
		}

		public JPFCIOOGHGI()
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
	}

	[CompilerGenerated]
	private sealed class PDLAPMBMENC
	{
		public GOOAOGCPNHL.CELNEHJGCNI a;

		public GOOAOGCPNHL.CELNEHJGCNI b;

		internal double LLDBEBIGIPG(GOOAOGCPNHL.CELNEHJGCNI point)
		{
			return DNPPFGPGIGC(a, b, point);
		}

		public PDLAPMBMENC()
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
	}

	[CompilerGenerated]
	private sealed class MDMFKBDPPFK
	{
		public GOOAOGCPNHL.CELNEHJGCNI a;

		public GOOAOGCPNHL.CELNEHJGCNI b;

		internal double EGBAEEBIDEI(GOOAOGCPNHL.CELNEHJGCNI point)
		{
			//IL_0004: Invalid comparison between Unknown and F4
			//IL_000a: Invalid comparison between Unknown and I8
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((object[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (object)/*Error near IL_0003: Stack underflow*/;
			if ((float)/*Error near IL_0006: Stack underflow*/ <= (float)/*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ < /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((double[])/*Error near IL_0009: Stack underflow*/)[/*Error near IL_0009: Stack underflow*/] = (double)/*Error near IL_0009: Stack underflow*/;
			if ((long)/*Error near IL_000c: Stack underflow*/ < (long)/*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000e: Stack underflow*/ > /*Error near IL_000e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0010: Stack underflow*/ < /*Error near IL_0010: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0012: Stack underflow*/ <= /*Error near IL_0012: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0012: Read out of bounds.*/;
		}

		public MDMFKBDPPFK()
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

		internal double DHGMGHLNBOL(GOOAOGCPNHL.CELNEHJGCNI point)
		{
			//IL_0004: Invalid comparison between Unknown and F4
			//IL_000a: Invalid comparison between Unknown and I8
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((object[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (object)/*Error near IL_0003: Stack underflow*/;
			if ((float)/*Error near IL_0006: Stack underflow*/ <= (float)/*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ < /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((double[])/*Error near IL_0009: Stack underflow*/)[/*Error near IL_0009: Stack underflow*/] = (double)/*Error near IL_0009: Stack underflow*/;
			if ((long)/*Error near IL_000c: Stack underflow*/ < (long)/*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000e: Stack underflow*/ > /*Error near IL_000e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0010: Stack underflow*/ < /*Error near IL_0010: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0012: Stack underflow*/ <= /*Error near IL_0012: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0012: Read out of bounds.*/;
		}
	}

	private readonly HashSet<JOECGLAHBAP> LKKKMIGEILM = new HashSet<JOECGLAHBAP>();

	private static GBILFDIJNJE IDPFBPNPBHI(Vector2Int PALPIPNMDNF, MPLNILCIGMA IINMCICINED, int IGGPKDNEDOE, int MDLJCPCEJCM, int JNMGEKPDOCF, OKINAGCOKEO PJAICFJAHNK, global::HPFAEOBHMDM<GBILFDIJNJE> GOBPPKCDJKI)
	{
		JOECGLAHBAP jJHIEGJDPCP = LKMDGFLPPJO.KKIJPLIMBBF(PALPIPNMDNF, IINMCICINED, IGGPKDNEDOE, MDLJCPCEJCM, JNMGEKPDOCF);
		if (GOBPPKCDJKI.PJLPKNLMIEL(jJHIEGJDPCP, out var IMBDBDFDNLH) && IMBDBDFDNLH.LOILLEENKPO)
		{
			return IMBDBDFDNLH;
		}
		float iIDLNHFNHMB = ((jJHIEGJDPCP.FLPBGHJNCKL != int.MinValue) ? ((float)jJHIEGJDPCP.FLPBGHJNCKL * 0.001f) : PJAICFJAHNK.KEEEHFNDALF.y);
		Vector3 vector = OOMFCJKACDF(PALPIPNMDNF, IGGPKDNEDOE, MDLJCPCEJCM, JNMGEKPDOCF, PJAICFJAHNK, iIDLNHFNHMB);
		return new GBILFDIJNJE
		{
			JJHIEGJDPCP = jJHIEGJDPCP,
			NEBBDNDPPHF = vector,
			NNFGGLHEJEH = vector,
			OCNBOFBKLEH = Vector3.up
		};
	}

	private static AEMKOCOCIOP CKNGLJNMGMF(MPLNILCIGMA JJHIEGJDPCP, int MDLJCPCEJCM, int DMDHHKAKIGL, int JHFANBOIACB, NCEPPACEDIK JLGHAFBMMJN, Func<MPLNILCIGMA, int, int, GBILFDIJNJE> DCMKMAKLBDF)
	{
		GBILFDIJNJE gBILFDIJNJE = DCMKMAKLBDF(JJHIEGJDPCP, MDLJCPCEJCM, DMDHHKAKIGL);
		GBILFDIJNJE gBILFDIJNJE2 = DCMKMAKLBDF(JJHIEGJDPCP, MDLJCPCEJCM + 1, (JHFANBOIACB == 0) ? (DMDHHKAKIGL + 1) : DMDHHKAKIGL);
		GBILFDIJNJE gBILFDIJNJE3 = DCMKMAKLBDF(JJHIEGJDPCP, (JHFANBOIACB == 0) ? MDLJCPCEJCM : (MDLJCPCEJCM + 1), DMDHHKAKIGL + 1);
		if (!HBDKFENHMFK(gBILFDIJNJE, gBILFDIJNJE2, gBILFDIJNJE3, JLGHAFBMMJN))
		{
			return null;
		}
		return new AEMKOCOCIOP(gBILFDIJNJE, gBILFDIJNJE2, gBILFDIJNJE3, Vector2.zero, Vector2.zero, Vector2.zero);
	}

	private static GACCAKLLHJB FPPGOOOHKBL(PAGPEGGKCKL NMEDPJGNNGC, GACCAKLLHJB KBHGPEKAJLM, List<int> NAIJCLKMPEF)
	{
		foreach (GACCAKLLHJB item in NMEDPJGNNGC.FDHAKJMAHMA)
		{
			if (item.FKIACENIBCI == KBHGPEKAJLM.FKIACENIBCI && HDCMBAPDCGE.JNDBGGMOIPE(item.KCDKNPMIAGC, NAIJCLKMPEF))
			{
				return item;
			}
		}
		if (NMEDPJGNNGC.FDHAKJMAHMA.Count >= 4096)
		{
			throw new InvalidOperationException("Support exceeds its submesh budget.");
		}
		GACCAKLLHJB gACCAKLLHJB = new GACCAKLLHJB
		{
			FKIACENIBCI = KBHGPEKAJLM.FKIACENIBCI,
			GBHHJDCNCLH = KBHGPEKAJLM.GBHHJDCNCLH,
			KCDKNPMIAGC = NAIJCLKMPEF.ToArray()
		};
		NMEDPJGNNGC.FDHAKJMAHMA.Add(gACCAKLLHJB);
		return gACCAKLLHJB;
	}

	private static GOOAOGCPNHL.CELNEHJGCNI[] JJPJFHEJFGH(GOOAOGCPNHL.CELNEHJGCNI[] BLGEHPHBKPD, Func<GOOAOGCPNHL.CELNEHJGCNI, double> IMBDBDFDNLH, double ADMFKLMEHJJ, bool GKMAKFGNCGJ, GOOAOGCPNHL.ANHBHIAOMMH GLCCCIMHHDB)
	{
		if (BLGEHPHBKPD.Length == 0)
		{
			return BLGEHPHBKPD;
		}
		List<GOOAOGCPNHL.CELNEHJGCNI> list = new List<GOOAOGCPNHL.CELNEHJGCNI>();
		GOOAOGCPNHL.CELNEHJGCNI cELNEHJGCNI = BLGEHPHBKPD[BLGEHPHBKPD.Length - 1];
		double num = IMBDBDFDNLH(cELNEHJGCNI);
		bool flag = (GKMAKFGNCGJ ? (num <= ADMFKLMEHJJ) : (num >= ADMFKLMEHJJ));
		foreach (GOOAOGCPNHL.CELNEHJGCNI cELNEHJGCNI2 in BLGEHPHBKPD)
		{
			GLCCCIMHHDB.PCNIAOLNFKG();
			double num2 = IMBDBDFDNLH(cELNEHJGCNI2);
			bool flag2 = (GKMAKFGNCGJ ? (num2 <= ADMFKLMEHJJ) : (num2 >= ADMFKLMEHJJ));
			if (flag2 != flag)
			{
				GOOAOGCPNHL.CELNEHJGCNI cELNEHJGCNI3 = cELNEHJGCNI;
				GOOAOGCPNHL.CELNEHJGCNI cELNEHJGCNI4 = cELNEHJGCNI2;
				double num3 = num;
				double num4 = num2;
				if (cELNEHJGCNI3.MDLJCPCEJCM > cELNEHJGCNI4.MDLJCPCEJCM || (cELNEHJGCNI3.MDLJCPCEJCM == cELNEHJGCNI4.MDLJCPCEJCM && cELNEHJGCNI3.JNMGEKPDOCF > cELNEHJGCNI4.JNMGEKPDOCF))
				{
					GOOAOGCPNHL.CELNEHJGCNI cELNEHJGCNI5 = cELNEHJGCNI3;
					cELNEHJGCNI3 = cELNEHJGCNI4;
					cELNEHJGCNI4 = cELNEHJGCNI5;
					double num5 = num3;
					num3 = num4;
					num4 = num5;
				}
				double num6 = (ADMFKLMEHJJ - num3) / (num4 - num3);
				JLJEPMBGHOD(list, new GOOAOGCPNHL.CELNEHJGCNI(cELNEHJGCNI3.MDLJCPCEJCM + (cELNEHJGCNI4.MDLJCPCEJCM - cELNEHJGCNI3.MDLJCPCEJCM) * num6, cELNEHJGCNI3.JNMGEKPDOCF + (cELNEHJGCNI4.JNMGEKPDOCF - cELNEHJGCNI3.JNMGEKPDOCF) * num6));
			}
			if (flag2)
			{
				JLJEPMBGHOD(list, cELNEHJGCNI2);
			}
			cELNEHJGCNI = cELNEHJGCNI2;
			num = num2;
			flag = flag2;
		}
		if (list.Count > 1 && list.get_Item(0).Equals(list.get_Item(list.Count - 1)))
		{
			list.RemoveAt(list.Count - 1);
		}
		return list.ToArray();
	}

	private static void BCKADPIHAGF(long CBGJPGEAHKH, long PPPEAFMFOCE)
	{
		if (CBGJPGEAHKH > PPPEAFMFOCE)
		{
			throw new InvalidOperationException("Prepared Support exceeds the 128 MiB replacement estimate.");
		}
	}

	private static int MDEBODHNDPD(PAGPEGGKCKL NMEDPJGNNGC, GOOAOGCPNHL.CELNEHJGCNI PLBJLNMMDCI, Vector3 OKEJNPGHLKM, AEMKOCOCIOP BFBNFOLEOFE, ref Bounds DFADCJIPDON)
	{
		int count = NMEDPJGNNGC.JDEPPHKMMHG.Count;
		Vector3 vector = NMEDPJGNNGC.EEICGDNBCHC.InverseTransformPoint(OKEJNPGHLKM);
		NMEDPJGNNGC.JDEPPHKMMHG.Add(vector);
		NMEDPJGNNGC.DKGKLLCCGJF.Add(BFBNFOLEOFE.IHOAEJEFOGN(PLBJLNMMDCI));
		NMEDPJGNNGC.FCCBAOGFLFI.Add(new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
		DFADCJIPDON.Encapsulate(vector);
		return count;
	}

	private static double DNPPFGPGIGC(GOOAOGCPNHL.CELNEHJGCNI ACCGGGPIHAM, GOOAOGCPNHL.CELNEHJGCNI FMDHHEJLPML, GOOAOGCPNHL.CELNEHJGCNI EPCMFJADIGC)
	{
		return (FMDHHEJLPML.MDLJCPCEJCM - ACCGGGPIHAM.MDLJCPCEJCM) * (EPCMFJADIGC.JNMGEKPDOCF - ACCGGGPIHAM.JNMGEKPDOCF) - (FMDHHEJLPML.JNMGEKPDOCF - ACCGGGPIHAM.JNMGEKPDOCF) * (EPCMFJADIGC.MDLJCPCEJCM - ACCGGGPIHAM.MDLJCPCEJCM);
	}

	private static bool GIPHEOLMLBM(GOOAOGCPNHL.CELNEHJGCNI[] BLGEHPHBKPD)
	{
		double num = 0.0;
		for (int i = 1; i + 1 < BLGEHPHBKPD.Length; i++)
		{
			num += DNPPFGPGIGC(BLGEHPHBKPD[0], BLGEHPHBKPD[i], BLGEHPHBKPD[i + 1]);
		}
		return num > 0.0;
	}

	private static bool HCGOFMOJOGE(GOOAOGCPNHL.CELNEHJGCNI PLBJLNMMDCI, GOOAOGCPNHL.CELNEHJGCNI[] BLGEHPHBKPD)
	{
		bool result = false;
		double num = Math.Max(1.0, Math.Max(Math.Abs(PLBJLNMMDCI.MDLJCPCEJCM), Math.Abs(PLBJLNMMDCI.JNMGEKPDOCF)));
		for (int i = 0; i < BLGEHPHBKPD.Length; i++)
		{
			GOOAOGCPNHL.CELNEHJGCNI cELNEHJGCNI = BLGEHPHBKPD[i];
			GOOAOGCPNHL.CELNEHJGCNI cELNEHJGCNI2 = BLGEHPHBKPD[(i + 1) % BLGEHPHBKPD.Length];
			double num2 = num * 1.5E-14 * Math.Max(1.0, Math.Abs(cELNEHJGCNI2.MDLJCPCEJCM - cELNEHJGCNI.MDLJCPCEJCM) + Math.Abs(cELNEHJGCNI2.JNMGEKPDOCF - cELNEHJGCNI.JNMGEKPDOCF));
			double num3 = DNPPFGPGIGC(cELNEHJGCNI, cELNEHJGCNI2, PLBJLNMMDCI);
			if (num3 < 0.0 - num2)
			{
				return false;
			}
			if (Math.Abs(num3) <= num2)
			{
				result = true;
			}
		}
		return result;
	}

	private static GOOAOGCPNHL.CELNEHJGCNI[] OLKBNJGGEAD(GOOAOGCPNHL.CELNEHJGCNI[] NKFABGILHOB, GOOAOGCPNHL.CELNEHJGCNI[] BCDLGENOHEG, GOOAOGCPNHL.ANHBHIAOMMH GLCCCIMHHDB)
	{
		GOOAOGCPNHL.CELNEHJGCNI[] array = NKFABGILHOB;
		for (int i = 0; i < BCDLGENOHEG.Length; i++)
		{
			if (!GIPHEOLMLBM(array))
			{
				break;
			}
			JPFCIOOGHGI CS_0024_003C_003E8__locals4 = new JPFCIOOGHGI();
			CS_0024_003C_003E8__locals4.a = BCDLGENOHEG[i];
			CS_0024_003C_003E8__locals4.b = BCDLGENOHEG[(i + 1) % BCDLGENOHEG.Length];
			array = JJPJFHEJFGH(array, (GOOAOGCPNHL.CELNEHJGCNI point) => DNPPFGPGIGC(CS_0024_003C_003E8__locals4.a, CS_0024_003C_003E8__locals4.b, point), 0.0, GKMAKFGNCGJ: false, GLCCCIMHHDB);
		}
		return array;
	}

	internal static Vector3 OOMFCJKACDF(Vector2Int PALPIPNMDNF, int IGGPKDNEDOE, int MDLJCPCEJCM, int JNMGEKPDOCF, OKINAGCOKEO PJAICFJAHNK, float IIDLNHFNHMB)
	{
		return PJAICFJAHNK.ECODGCKNFCL((float)PALPIPNMDNF.x + (float)MDLJCPCEJCM / (float)IGGPKDNEDOE - 0.5f, (float)PALPIPNMDNF.y + (float)JNMGEKPDOCF / (float)IGGPKDNEDOE - 0.5f, IIDLNHFNHMB);
	}

	public NOFMMDKDODG LCDPGLOIAGK(PAGPEGGKCKL NMEDPJGNNGC, int PCLNDLHAMKN, OKINAGCOKEO PJAICFJAHNK, global::HPFAEOBHMDM<GBILFDIJNJE> GOBPPKCDJKI, NCEPPACEDIK JLGHAFBMMJN, IList<PAGPEGGKCKL> MHNCLBKJJBE, Dictionary<int, List<int>> NAIJCLKMPEF, Func<MPLNILCIGMA, int, int, GBILFDIJNJE> GLBLLBFJFPJ, double BHLKFAOFBKK, GOOAOGCPNHL.ANHBHIAOMMH GLCCCIMHHDB, long EHCIGDNEDMC)
	{
		int iGGPKDNEDOE = JLGHAFBMMJN.IGGPKDNEDOE;
		int num = iGGPKDNEDOE + 1;
		int num2 = num * num;
		int num3 = NMEDPJGNNGC.CGNLLOMBNLC.Count * num2;
		long num4 = 4096 + (long)num3 * 96L;
		BCKADPIHAGF(num4, EHCIGDNEDMC);
		NMEDPJGNNGC.DCKDCGLLICL(num3);
		NMEDPJGNNGC.FDHAKJMAHMA.Clear();
		foreach (GACCAKLLHJB item in NMEDPJGNNGC.DGCPMMBAIHC)
		{
			item.GNDCALCOGAN.Clear();
			item.BDIEPCMNMPA.Clear();
		}
		bool flag = false;
		bool lHBBBAIFCPN = false;
		int num5 = 0;
		Bounds DFADCJIPDON = new Bounds(Vector3.zero, Vector3.zero);
		for (int i = 0; i < NMEDPJGNNGC.CGNLLOMBNLC.Count; i++)
		{
			Vector2Int pALPIPNMDNF = NMEDPJGNNGC.KKIAMDKCEGG(i, PCLNDLHAMKN);
			int num6 = NMEDPJGNNGC.CGNLLOMBNLC.get_Item(i);
			Vector2Int cKEMGEALLMA = new Vector2Int(num6 % PCLNDLHAMKN, num6 / PCLNDLHAMKN);
			int num7 = i * num2;
			for (int j = 0; j <= iGGPKDNEDOE; j++)
			{
				for (int k = 0; k <= iGGPKDNEDOE; k++)
				{
					int index = num7 + j * num + k;
					GBILFDIJNJE gBILFDIJNJE = IDPFBPNPBHI(pALPIPNMDNF, NMEDPJGNNGC.OMLJOLDNBOE, iGGPKDNEDOE, k, j, PJAICFJAHNK, GOBPPKCDJKI);
					Vector3 vector = NMEDPJGNNGC.EEICGDNBCHC.InverseTransformPoint(gBILFDIJNJE.LOILLEENKPO ? gBILFDIJNJE.NNFGGLHEJEH : gBILFDIJNJE.NEBBDNDPPHF);
					NMEDPJGNNGC.JDEPPHKMMHG.set_Item(index, vector);
					NMEDPJGNNGC.DKGKLLCCGJF.set_Item(index, NMEDPJGNNGC.IINKKMDOANA.NGBLNLGPNLH(NMEDPJGNNGC.OMLJOLDNBOE, cKEMGEALLMA, (float)k / (float)iGGPKDNEDOE, (float)j / (float)iGGPKDNEDOE, PCLNDLHAMKN, PJAICFJAHNK.GNPBLFGJKDM));
					NMEDPJGNNGC.FCCBAOGFLFI.set_Item(index, new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
					if (gBILFDIJNJE.LOILLEENKPO)
					{
						lHBBBAIFCPN = true;
						if (!flag)
						{
							DFADCJIPDON = new Bounds(vector, Vector3.zero);
							flag = true;
						}
						else
						{
							DFADCJIPDON.Encapsulate(vector);
						}
					}
				}
			}
			for (int l = 0; l < iGGPKDNEDOE; l++)
			{
				for (int m = 0; m < iGGPKDNEDOE; m++)
				{
					int num8 = num7 + l * num + m;
					int num9 = num8 + num;
					int num10 = num9 + 1;
					int num11 = num8 + 1;
					GBILFDIJNJE gBILFDIJNJE2 = IDPFBPNPBHI(pALPIPNMDNF, NMEDPJGNNGC.OMLJOLDNBOE, iGGPKDNEDOE, m, l, PJAICFJAHNK, GOBPPKCDJKI);
					GBILFDIJNJE gBILFDIJNJE3 = IDPFBPNPBHI(pALPIPNMDNF, NMEDPJGNNGC.OMLJOLDNBOE, iGGPKDNEDOE, m, l + 1, PJAICFJAHNK, GOBPPKCDJKI);
					GBILFDIJNJE gBILFDIJNJE4 = IDPFBPNPBHI(pALPIPNMDNF, NMEDPJGNNGC.OMLJOLDNBOE, iGGPKDNEDOE, m + 1, l + 1, PJAICFJAHNK, GOBPPKCDJKI);
					GBILFDIJNJE gBILFDIJNJE5 = IDPFBPNPBHI(pALPIPNMDNF, NMEDPJGNNGC.OMLJOLDNBOE, iGGPKDNEDOE, m + 1, l, PJAICFJAHNK, GOBPPKCDJKI);
					int mDLJCPCEJCM = pALPIPNMDNF.x * iGGPKDNEDOE + m;
					int dMDHHKAKIGL = pALPIPNMDNF.y * iGGPKDNEDOE + l;
					for (int n = 0; n < 2; n++)
					{
						GBILFDIJNJE gBILFDIJNJE6 = gBILFDIJNJE2;
						GBILFDIJNJE gBILFDIJNJE7 = ((n == 0) ? gBILFDIJNJE4 : gBILFDIJNJE5);
						GBILFDIJNJE gBILFDIJNJE8 = ((n == 0) ? gBILFDIJNJE3 : gBILFDIJNJE4);
						if (!HBDKFENHMFK(gBILFDIJNJE6, gBILFDIJNJE7, gBILFDIJNJE8, JLGHAFBMMJN))
						{
							continue;
						}
						int num12 = num8;
						int num13 = ((n == 0) ? num10 : num11);
						int num14 = ((n == 0) ? num9 : num10);
						AEMKOCOCIOP aEMKOCOCIOP = new AEMKOCOCIOP(gBILFDIJNJE6, gBILFDIJNJE7, gBILFDIJNJE8, NMEDPJGNNGC.DKGKLLCCGJF.get_Item(num12), NMEDPJGNNGC.DKGKLLCCGJF.get_Item(num13), NMEDPJGNNGC.DKGKLLCCGJF.get_Item(num14));
						int key = ((num6 * iGGPKDNEDOE + l) * iGGPKDNEDOE + m) * 2 + n;
						foreach (GACCAKLLHJB item2 in NMEDPJGNNGC.DGCPMMBAIHC)
						{
							if (!item2.CGNLLOMBNLC.Contains(num6))
							{
								continue;
							}
							List<GOOAOGCPNHL.CELNEHJGCNI[]> list = new List<GOOAOGCPNHL.CELNEHJGCNI[]> { aEMKOCOCIOP.MGGAMAAKFEI };
							List<CMJPPINEIOK> list2 = new List<CMJPPINEIOK>();
							foreach (PAGPEGGKCKL item3 in MHNCLBKJJBE)
							{
								GLCCCIMHHDB.PCNIAOLNFKG();
								GACCAKLLHJB gACCAKLLHJB = GBHKIMDDIBI(item3, item2.FKIACENIBCI, num6);
								if (gACCAKLLHJB == null)
								{
									continue;
								}
								AEMKOCOCIOP aEMKOCOCIOP2 = CKNGLJNMGMF(item3.OMLJOLDNBOE, mDLJCPCEJCM, dMDHHKAKIGL, n, JLGHAFBMMJN, GLBLLBFJFPJ);
								if (aEMKOCOCIOP2 == null)
								{
									continue;
								}
								gACCAKLLHJB.BDIEPCMNMPA.TryGetValue(key, out var value);
								if (!gACCAKLLHJB.GNDCALCOGAN.TryGetValue(key, out var value2))
								{
									value2 = new List<GOOAOGCPNHL.CELNEHJGCNI[]> { aEMKOCOCIOP2.MGGAMAAKFEI };
								}
								for (int num15 = 0; num15 < value2.Count; num15++)
								{
									GOOAOGCPNHL.CELNEHJGCNI[] array = MCFOICOBNEJ(value2.get_Item(num15), aEMKOCOCIOP, aEMKOCOCIOP2, BHLKFAOFBKK, GLCCCIMHHDB);
									if (!GIPHEOLMLBM(array))
									{
										continue;
									}
									List<GOOAOGCPNHL.CELNEHJGCNI[]> list3 = new List<GOOAOGCPNHL.CELNEHJGCNI[]>();
									foreach (GOOAOGCPNHL.CELNEHJGCNI[] item4 in list)
									{
										CJLLBBJILPI(item4, array, list3, GLCCCIMHHDB);
									}
									list = list3;
									list2.Add(new CMJPPINEIOK
									{
										BFBNFOLEOFE = aEMKOCOCIOP2,
										BLGEHPHBKPD = array,
										BPACEIGIGMN = value2.get_Item(num15),
										NMEDPJGNNGC = item3,
										JDEPPHKMMHG = value?.get_Item(num15)
									});
								}
								if (list.Count == 0)
								{
									break;
								}
							}
							if (!NAIJCLKMPEF.TryGetValue(item2.FKIACENIBCI, out var value3))
							{
								value3 = new List<int> { NMEDPJGNNGC.OMLJOLDNBOE.NIHLECCPOBD };
							}
							bool flag2 = list2.Count > 0;
							List<int[]> list4 = new List<int[]>();
							if (flag2)
							{
								item2.GNDCALCOGAN.Add(key, list);
								item2.BDIEPCMNMPA.Add(key, list4);
								num4 += 128;
							}
							foreach (GOOAOGCPNHL.CELNEHJGCNI[] item5 in list)
							{
								int[] array2;
								if (!flag2)
								{
									array2 = new int[3] { num12, num13, num14 };
								}
								else
								{
									num4 += 64 + (long)item5.Length * 168L;
									BCKADPIHAGF(num4, EHCIGDNEDMC);
									array2 = new int[item5.Length];
									for (int num16 = 0; num16 < item5.Length; num16++)
									{
										GOOAOGCPNHL.CELNEHJGCNI pLBJLNMMDCI = item5[num16];
										Vector3 oKEJNPGHLKM = aEMKOCOCIOP.BMPKMJAHGJB(pLBJLNMMDCI);
										foreach (CMJPPINEIOK item6 in list2)
										{
											if (HCGOFMOJOGE(pLBJLNMMDCI, item6.BLGEHPHBKPD))
											{
												oKEJNPGHLKM = item6.BMPKMJAHGJB(pLBJLNMMDCI);
												break;
											}
										}
										array2[num16] = MDEBODHNDPD(NMEDPJGNNGC, pLBJLNMMDCI, oKEJNPGHLKM, aEMKOCOCIOP, ref DFADCJIPDON);
									}
									list4.Add(array2);
								}
								for (int num17 = 1; num17 + 1 < item5.Length; num17++)
								{
									GOOAOGCPNHL.CELNEHJGCNI[] array3 = new GOOAOGCPNHL.CELNEHJGCNI[3]
									{
										item5[0],
										item5[num17],
										item5[num17 + 1]
									};
									if (!GIPHEOLMLBM(array3))
									{
										continue;
									}
									int[] array4 = new int[3]
									{
										array2[0],
										array2[num17],
										array2[num17 + 1]
									};
									List<MPKJJPDOJOK> list5 = new List<MPKJJPDOJOK>
									{
										new MPKJJPDOJOK
										{
											BLGEHPHBKPD = array3
										}
									};
									foreach (int item7 in value3)
									{
										GLCCCIMHHDB.PCNIAOLNFKG();
										if (item7 == NMEDPJGNNGC.OMLJOLDNBOE.NIHLECCPOBD)
										{
											foreach (MPKJJPDOJOK item8 in list5)
											{
												item8.NAIJCLKMPEF.Add(item7);
											}
											continue;
										}
										MPLNILCIGMA jJHIEGJDPCP = NMEDPJGNNGC.OMLJOLDNBOE;
										jJHIEGJDPCP.NIHLECCPOBD = item7;
										AEMKOCOCIOP aEMKOCOCIOP3 = CKNGLJNMGMF(jJHIEGJDPCP, mDLJCPCEJCM, dMDHHKAKIGL, n, JLGHAFBMMJN, GLBLLBFJFPJ);
										if (aEMKOCOCIOP3 == null)
										{
											continue;
										}
										GOOAOGCPNHL.CELNEHJGCNI[] array5 = MCFOICOBNEJ(aEMKOCOCIOP.MGGAMAAKFEI, aEMKOCOCIOP, aEMKOCOCIOP3, BHLKFAOFBKK, GLCCCIMHHDB);
										if (!GIPHEOLMLBM(array5))
										{
											continue;
										}
										List<GOOAOGCPNHL.CELNEHJGCNI[]> list6 = new List<GOOAOGCPNHL.CELNEHJGCNI[]> { array5 };
										foreach (PAGPEGGKCKL item9 in MHNCLBKJJBE)
										{
											GACCAKLLHJB gACCAKLLHJB2 = GBHKIMDDIBI(item9, item2.FKIACENIBCI, num6);
											if (gACCAKLLHJB2 == null)
											{
												continue;
											}
											AEMKOCOCIOP aEMKOCOCIOP4 = CKNGLJNMGMF(item9.OMLJOLDNBOE, mDLJCPCEJCM, dMDHHKAKIGL, n, JLGHAFBMMJN, GLBLLBFJFPJ);
											if (aEMKOCOCIOP4 == null)
											{
												continue;
											}
											if (!gACCAKLLHJB2.GNDCALCOGAN.TryGetValue(key, out var value4))
											{
												value4 = new List<GOOAOGCPNHL.CELNEHJGCNI[]> { aEMKOCOCIOP4.MGGAMAAKFEI };
											}
											foreach (GOOAOGCPNHL.CELNEHJGCNI[] item10 in value4)
											{
												GOOAOGCPNHL.CELNEHJGCNI[] array6 = MCFOICOBNEJ(item10, aEMKOCOCIOP4, aEMKOCOCIOP3, BHLKFAOFBKK, GLCCCIMHHDB);
												if (!GIPHEOLMLBM(array6))
												{
													continue;
												}
												List<GOOAOGCPNHL.CELNEHJGCNI[]> list7 = new List<GOOAOGCPNHL.CELNEHJGCNI[]>();
												foreach (GOOAOGCPNHL.CELNEHJGCNI[] item11 in list6)
												{
													CJLLBBJILPI(item11, array6, list7, GLCCCIMHHDB);
												}
												list6 = list7;
											}
										}
										foreach (GOOAOGCPNHL.CELNEHJGCNI[] item12 in list6)
										{
											list5 = NKIDCJJNAMD(list5, item12, item7, GLCCCIMHHDB);
										}
									}
									foreach (MPKJJPDOJOK item13 in list5)
									{
										if (item13.NAIJCLKMPEF.Count == 0)
										{
											continue;
										}
										GACCAKLLHJB gACCAKLLHJB3 = FPPGOOOHKBL(NMEDPJGNNGC, item2, item13.NAIJCLKMPEF);
										if (KHJKGLJKEFI(item13.BLGEHPHBKPD, array3))
										{
											gACCAKLLHJB3.FFGKAHJEJMD.Add(array4[0]);
											gACCAKLLHJB3.FFGKAHJEJMD.Add(array4[2]);
											gACCAKLLHJB3.FFGKAHJEJMD.Add(array4[1]);
											num4 += 36;
											num5++;
										}
										else
										{
											num4 += (long)item13.BLGEHPHBKPD.Length * 96L + (long)(item13.BLGEHPHBKPD.Length - 2) * 36L;
											BCKADPIHAGF(num4, EHCIGDNEDMC);
											int count = NMEDPJGNNGC.JDEPPHKMMHG.Count;
											GOOAOGCPNHL.CELNEHJGCNI[] bLGEHPHBKPD = item13.BLGEHPHBKPD;
											foreach (GOOAOGCPNHL.CELNEHJGCNI pLBJLNMMDCI2 in bLGEHPHBKPD)
											{
												MDEBODHNDPD(NMEDPJGNNGC, pLBJLNMMDCI2, EAMEOAILMGL(NMEDPJGNNGC, array3, array4, pLBJLNMMDCI2), aEMKOCOCIOP, ref DFADCJIPDON);
											}
											for (int num19 = 1; num19 + 1 < item13.BLGEHPHBKPD.Length; num19++)
											{
												gACCAKLLHJB3.FFGKAHJEJMD.Add(count);
												gACCAKLLHJB3.FFGKAHJEJMD.Add(count + num19 + 1);
												gACCAKLLHJB3.FFGKAHJEJMD.Add(count + num19);
												num5++;
											}
										}
										BCKADPIHAGF(num4, EHCIGDNEDMC);
									}
								}
							}
						}
					}
				}
			}
		}
		NMEDPJGNNGC.FDHAKJMAHMA.Sort((GACCAKLLHJB a, GACCAKLLHJB b) =>
		{
			int num20 = a.FKIACENIBCI.CompareTo(b.FKIACENIBCI);
			int num21 = 0;
			while (num20 == 0 && num21 < a.KCDKNPMIAGC.Length && num21 < b.KCDKNPMIAGC.Length)
			{
				num20 = a.KCDKNPMIAGC[num21].CompareTo(b.KCDKNPMIAGC[num21]);
				num21++;
			}
			return (num20 == 0) ? a.KCDKNPMIAGC.Length.CompareTo(b.KCDKNPMIAGC.Length) : num20;
		});
		BCKADPIHAGF(NMEDPJGNNGC.IDGLBCKIDOD, EHCIGDNEDMC);
		NMEDPJGNNGC.ICAIFHAMNOA(NMEDPJGNNGC.JDEPPHKMMHG.Count, DFADCJIPDON, flag);
		return new NOFMMDKDODG
		{
			JLDBMLDLEKN = num5,
			LHBBBAIFCPN = lHBBBAIFCPN
		};
	}

	private static void CJLLBBJILPI(GOOAOGCPNHL.CELNEHJGCNI[] NKFABGILHOB, GOOAOGCPNHL.CELNEHJGCNI[] BCDLGENOHEG, List<GOOAOGCPNHL.CELNEHJGCNI[]> PIDKCNDGKEF, GOOAOGCPNHL.ANHBHIAOMMH GLCCCIMHHDB)
	{
		GOOAOGCPNHL.CELNEHJGCNI[] bLGEHPHBKPD = NKFABGILHOB;
		for (int i = 0; i < BCDLGENOHEG.Length; i++)
		{
			if (!GIPHEOLMLBM(bLGEHPHBKPD))
			{
				break;
			}
			PDLAPMBMENC CS_0024_003C_003E8__locals7 = new PDLAPMBMENC();
			CS_0024_003C_003E8__locals7.a = BCDLGENOHEG[i];
			CS_0024_003C_003E8__locals7.b = BCDLGENOHEG[(i + 1) % BCDLGENOHEG.Length];
			bLGEHPHBKPD = JJPJFHEJFGH(bLGEHPHBKPD, (GOOAOGCPNHL.CELNEHJGCNI point) => DNPPFGPGIGC(CS_0024_003C_003E8__locals7.a, CS_0024_003C_003E8__locals7.b, point), 0.0, GKMAKFGNCGJ: false, GLCCCIMHHDB);
		}
		if (!GIPHEOLMLBM(bLGEHPHBKPD))
		{
			PIDKCNDGKEF.Add(NKFABGILHOB);
			return;
		}
		GOOAOGCPNHL.CELNEHJGCNI[] bLGEHPHBKPD2 = NKFABGILHOB;
		for (int num = 0; num < BCDLGENOHEG.Length; num++)
		{
			if (!GIPHEOLMLBM(bLGEHPHBKPD2))
			{
				break;
			}
			MDMFKBDPPFK CS_0024_003C_003E8__locals5 = new MDMFKBDPPFK();
			CS_0024_003C_003E8__locals5.a = BCDLGENOHEG[num];
			CS_0024_003C_003E8__locals5.b = BCDLGENOHEG[(num + 1) % BCDLGENOHEG.Length];
			GOOAOGCPNHL.CELNEHJGCNI[] array = JJPJFHEJFGH(bLGEHPHBKPD2, (GOOAOGCPNHL.CELNEHJGCNI point) =>
			{
				//IL_0004: Invalid comparison between Unknown and F4
				//IL_000a: Invalid comparison between Unknown and I8
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((object[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (object)/*Error near IL_0003: Stack underflow*/;
				if ((float)/*Error near IL_0006: Stack underflow*/ <= (float)/*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0008: Stack underflow*/ < /*Error near IL_0008: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((double[])/*Error near IL_0009: Stack underflow*/)[/*Error near IL_0009: Stack underflow*/] = (double)/*Error near IL_0009: Stack underflow*/;
				if ((long)/*Error near IL_000c: Stack underflow*/ < (long)/*Error near IL_000a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000e: Stack underflow*/ > /*Error near IL_000e: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0010: Stack underflow*/ < /*Error near IL_0010: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0012: Stack underflow*/ <= /*Error near IL_0012: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0012: Read out of bounds.*/;
			}, 0.0, GKMAKFGNCGJ: true, GLCCCIMHHDB);
			if (GIPHEOLMLBM(array))
			{
				PIDKCNDGKEF.Add(array);
			}
			bLGEHPHBKPD2 = JJPJFHEJFGH(bLGEHPHBKPD2, (GOOAOGCPNHL.CELNEHJGCNI point) =>
			{
				//IL_0004: Invalid comparison between Unknown and F4
				//IL_000a: Invalid comparison between Unknown and I8
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((object[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (object)/*Error near IL_0003: Stack underflow*/;
				if ((float)/*Error near IL_0006: Stack underflow*/ <= (float)/*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0008: Stack underflow*/ < /*Error near IL_0008: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((double[])/*Error near IL_0009: Stack underflow*/)[/*Error near IL_0009: Stack underflow*/] = (double)/*Error near IL_0009: Stack underflow*/;
				if ((long)/*Error near IL_000c: Stack underflow*/ < (long)/*Error near IL_000a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000e: Stack underflow*/ > /*Error near IL_000e: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0010: Stack underflow*/ < /*Error near IL_0010: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0012: Stack underflow*/ <= /*Error near IL_0012: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0012: Read out of bounds.*/;
			}, 0.0, GKMAKFGNCGJ: false, GLCCCIMHHDB);
		}
		int num2 = 0;
		foreach (GOOAOGCPNHL.CELNEHJGCNI[] item in PIDKCNDGKEF)
		{
			num2 += item.Length;
		}
		if (num2 <= 4096)
		{
			return;
		}
		throw new InvalidOperationException("Support triangle splitting exceeds its primitive budget.");
	}

	private static List<MPKJJPDOJOK> NKIDCJJNAMD(List<MPKJJPDOJOK> PNALLAKPGFB, GOOAOGCPNHL.CELNEHJGCNI[] BCDLGENOHEG, int IMJEPJKHLDA, GOOAOGCPNHL.ANHBHIAOMMH GLCCCIMHHDB)
	{
		List<MPKJJPDOJOK> list = new List<MPKJJPDOJOK>();
		foreach (MPKJJPDOJOK item in PNALLAKPGFB)
		{
			GOOAOGCPNHL.CELNEHJGCNI[] bLGEHPHBKPD = OLKBNJGGEAD(item.BLGEHPHBKPD, BCDLGENOHEG, GLCCCIMHHDB);
			if (!GIPHEOLMLBM(bLGEHPHBKPD))
			{
				list.Add(item);
				continue;
			}
			List<GOOAOGCPNHL.CELNEHJGCNI[]> list2 = new List<GOOAOGCPNHL.CELNEHJGCNI[]>();
			CJLLBBJILPI(item.BLGEHPHBKPD, BCDLGENOHEG, list2, GLCCCIMHHDB);
			foreach (GOOAOGCPNHL.CELNEHJGCNI[] item2 in list2)
			{
				list.Add(new MPKJJPDOJOK
				{
					BLGEHPHBKPD = item2,
					NAIJCLKMPEF = new List<int>(item.NAIJCLKMPEF)
				});
			}
			List<int> list3 = new List<int>(item.NAIJCLKMPEF);
			if (!list3.Contains(IMJEPJKHLDA))
			{
				list3.Add(IMJEPJKHLDA);
			}
			list3.Sort();
			list.Add(new MPKJJPDOJOK
			{
				BLGEHPHBKPD = bLGEHPHBKPD,
				NAIJCLKMPEF = list3
			});
		}
		int num = 0;
		foreach (MPKJJPDOJOK item3 in list)
		{
			num += item3.BLGEHPHBKPD.Length;
		}
		if (num > 4096)
		{
			throw new InvalidOperationException("Support participant splitting exceeds its primitive budget.");
		}
		return list;
	}

	private static bool KHJKGLJKEFI(GOOAOGCPNHL.CELNEHJGCNI[] LAPECPONGPF, GOOAOGCPNHL.CELNEHJGCNI[] HDONKAAPFGN)
	{
		if (LAPECPONGPF.Length != HDONKAAPFGN.Length)
		{
			return false;
		}
		for (int i = 0; i < LAPECPONGPF.Length; i++)
		{
			if (!LAPECPONGPF[i].Equals(HDONKAAPFGN[i]))
			{
				return false;
			}
		}
		return true;
	}

	private static Vector3 EAMEOAILMGL(PAGPEGGKCKL NMEDPJGNNGC, GOOAOGCPNHL.CELNEHJGCNI[] MGGAMAAKFEI, int[] FFGKAHJEJMD, GOOAOGCPNHL.CELNEHJGCNI PLBJLNMMDCI)
	{
		double num = DNPPFGPGIGC(MGGAMAAKFEI[0], MGGAMAAKFEI[1], MGGAMAAKFEI[2]);
		double num2 = DNPPFGPGIGC(MGGAMAAKFEI[0], PLBJLNMMDCI, MGGAMAAKFEI[2]) / num;
		double num3 = DNPPFGPGIGC(MGGAMAAKFEI[0], MGGAMAAKFEI[1], PLBJLNMMDCI) / num;
		Vector3 vector = NMEDPJGNNGC.JDEPPHKMMHG.get_Item(FFGKAHJEJMD[0]);
		Vector3 vector2 = NMEDPJGNNGC.JDEPPHKMMHG.get_Item(FFGKAHJEJMD[1]);
		Vector3 vector3 = NMEDPJGNNGC.JDEPPHKMMHG.get_Item(FFGKAHJEJMD[2]);
		return NMEDPJGNNGC.EEICGDNBCHC.TransformPoint(vector + (vector2 - vector) * (float)num2 + (vector3 - vector) * (float)num3);
	}

	internal static bool HBDKFENHMFK(GBILFDIJNJE IPIKHBEBLAK, GBILFDIJNJE CHAHKBPGMPI, GBILFDIJNJE MIJLBKFOIMN, NCEPPACEDIK JLGHAFBMMJN)
	{
		if (!IPIKHBEBLAK.LOILLEENKPO || !CHAHKBPGMPI.LOILLEENKPO || !MIJLBKFOIMN.LOILLEENKPO)
		{
			return false;
		}
		float num = Mathf.Min(IPIKHBEBLAK.NNFGGLHEJEH.y, Mathf.Min(CHAHKBPGMPI.NNFGGLHEJEH.y, MIJLBKFOIMN.NNFGGLHEJEH.y));
		if (Mathf.Max(IPIKHBEBLAK.NNFGGLHEJEH.y, Mathf.Max(CHAHKBPGMPI.NNFGGLHEJEH.y, MIJLBKFOIMN.NNFGGLHEJEH.y)) - num > JLGHAFBMMJN.ENFMCJKEMPL)
		{
			return false;
		}
		if (JLGHAFBMMJN.DPBFIOHPPIN < 180f)
		{
			if (Vector3.Angle(IPIKHBEBLAK.OCNBOFBKLEH, CHAHKBPGMPI.OCNBOFBKLEH) > JLGHAFBMMJN.DPBFIOHPPIN)
			{
				return false;
			}
			if (Vector3.Angle(CHAHKBPGMPI.OCNBOFBKLEH, MIJLBKFOIMN.OCNBOFBKLEH) > JLGHAFBMMJN.DPBFIOHPPIN)
			{
				return false;
			}
			if (Vector3.Angle(IPIKHBEBLAK.OCNBOFBKLEH, MIJLBKFOIMN.OCNBOFBKLEH) > JLGHAFBMMJN.DPBFIOHPPIN)
			{
				return false;
			}
		}
		if (JLGHAFBMMJN.LPOJHGAINOJ && (IPIKHBEBLAK.FHOOBIFDDGD || CHAHKBPGMPI.FHOOBIFDDGD || MIJLBKFOIMN.FHOOBIFDDGD || IPIKHBEBLAK.CPOBKKEACHD != CHAHKBPGMPI.CPOBKKEACHD || CHAHKBPGMPI.CPOBKKEACHD != MIJLBKFOIMN.CPOBKKEACHD))
		{
			return false;
		}
		return true;
	}

	private static GACCAKLLHJB GBHKIMDDIBI(PAGPEGGKCKL NMEDPJGNNGC, int GBHHJDCNCLH, int HPFIIAAENEO)
	{
		foreach (GACCAKLLHJB item in NMEDPJGNNGC.DGCPMMBAIHC)
		{
			if (item.FKIACENIBCI == GBHHJDCNCLH && item.CGNLLOMBNLC.Contains(HPFIIAAENEO))
			{
				return item;
			}
		}
		return null;
	}

	private static GOOAOGCPNHL.CELNEHJGCNI FMGBEOFMIDM(GBILFDIJNJE DCMKMAKLBDF)
	{
		return new GOOAOGCPNHL.CELNEHJGCNI(DCMKMAKLBDF.NEBBDNDPPHF.x, DCMKMAKLBDF.NEBBDNDPPHF.z);
	}

	private static void JLJEPMBGHOD(List<GOOAOGCPNHL.CELNEHJGCNI> MGGAMAAKFEI, GOOAOGCPNHL.CELNEHJGCNI IMBDBDFDNLH)
	{
		if (MGGAMAAKFEI.Count == 0 || !MGGAMAAKFEI.get_Item(MGGAMAAKFEI.Count - 1).Equals(IMBDBDFDNLH))
		{
			MGGAMAAKFEI.Add(IMBDBDFDNLH);
		}
	}

	public void JCHGGADFJFH(PAGPEGGKCKL NMEDPJGNNGC, int PCLNDLHAMKN, int IGGPKDNEDOE, OKINAGCOKEO PJAICFJAHNK, global::HPFAEOBHMDM<GBILFDIJNJE> GOBPPKCDJKI, List<DJFEGKEOLEE> CALGLMJKFMC)
	{
		CALGLMJKFMC.Clear();
		LKKKMIGEILM.Clear();
		for (int i = 0; i < NMEDPJGNNGC.CGNLLOMBNLC.Count; i++)
		{
			Vector2Int vector2Int = NMEDPJGNNGC.KKIAMDKCEGG(i, PCLNDLHAMKN);
			for (int j = 0; j <= IGGPKDNEDOE; j++)
			{
				for (int k = 0; k <= IGGPKDNEDOE; k++)
				{
					JOECGLAHBAP jOECGLAHBAP = LKMDGFLPPJO.KKIJPLIMBBF(vector2Int, NMEDPJGNNGC.OMLJOLDNBOE, IGGPKDNEDOE, k, j);
					if (!GOBPPKCDJKI.HJIKLJHBBCE(jOECGLAHBAP) && LKKKMIGEILM.Add(jOECGLAHBAP))
					{
						bool flag = jOECGLAHBAP.FLPBGHJNCKL != int.MinValue;
						float num = (flag ? ((float)jOECGLAHBAP.FLPBGHJNCKL * 0.001f) : PJAICFJAHNK.KEEEHFNDALF.y);
						CALGLMJKFMC.Add(new DJFEGKEOLEE
						{
							JJHIEGJDPCP = jOECGLAHBAP,
							NEBBDNDPPHF = OOMFCJKACDF(vector2Int, IGGPKDNEDOE, k, j, PJAICFJAHNK, num),
							OKDABHFINID = flag,
							JAIEDBHFIBL = num
						});
					}
				}
			}
		}
	}

	private static GOOAOGCPNHL.CELNEHJGCNI[] MCFOICOBNEJ(GOOAOGCPNHL.CELNEHJGCNI[] BLGEHPHBKPD, AEMKOCOCIOP LAPECPONGPF, AEMKOCOCIOP HDONKAAPFGN, double BHLKFAOFBKK, GOOAOGCPNHL.ANHBHIAOMMH GLCCCIMHHDB)
	{
		FEFJKNKJHBG fEFJKNKJHBG = new FEFJKNKJHBG();
		fEFJKNKJHBG.first = LAPECPONGPF;
		fEFJKNKJHBG.second = HDONKAAPFGN;
		Func<GOOAOGCPNHL.CELNEHJGCNI, double> iMBDBDFDNLH = (GOOAOGCPNHL.CELNEHJGCNI point) => fEFJKNKJHBG.first.EIDIBPDDAPG(point) - fEFJKNKJHBG.second.EIDIBPDDAPG(point);
		return JJPJFHEJFGH(JJPJFHEJFGH(BLGEHPHBKPD, iMBDBDFDNLH, BHLKFAOFBKK, GKMAKFGNCGJ: true, GLCCCIMHHDB), iMBDBDFDNLH, 0.0 - BHLKFAOFBKK, GKMAKFGNCGJ: false, GLCCCIMHHDB);
	}
}
