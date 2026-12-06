using GF.DarKov.ECS;

public sealed class AIIIDGEAPCF
{
	private IPCBIHODBIF KKNDGHFFLND;

	private NOIBENINIII DNCPDCJEAIG;

	private readonly byte[] LCIAGDPKKEA = new byte[22];

	public bool LILPLCJDLOI => KKNDGHFFLND != null;

	public uint BINEPHJJIBM
	{
		get
		{
			if (KKNDGHFFLND != null)
			{
				return KKNDGHFFLND.FLOHCGGJBDH();
			}
			return 0u;
		}
	}

	private uint DGFCIHCNDKP(uint PCJIAOGNKIF, MLOPDAPGEGH OJENLAIMHNF, CINLKLCKIKM MOCNOCHBIGD = CINLKLCKIKM.StateChallenge)
	{
		uint num = 0u;
		DarKovBehaviorMatrixAsset runtime = DarKovBehaviorMatrixAsset.Runtime;
		MLOPDAPGEGH KAAFGNGLFGL;
		while (IPCBIHODBIF.CMEKIMAIDPO(ref PCJIAOGNKIF, out KAAFGNGLFGL))
		{
			bool flag = runtime.EDANDEHOMEB(KAAFGNGLFGL);
			bool flag2 = (flag ? KKNDGHFFLND.GPEJFPNDJJG(KAAFGNGLFGL) : KKNDGHFFLND.DEOLKPJOOIJ(KAAFGNGLFGL, MOCNOCHBIGD));
			if (flag)
			{
				LCIAGDPKKEA[(uint)KAAFGNGLFGL] = (byte)OJENLAIMHNF;
			}
			if (flag2)
			{
				num |= (uint)(1 << (int)KAAFGNGLFGL);
			}
		}
		return num;
	}

	public bool ECKGNKLKFPL(uint BCDLGENOHEG, NHMIALIMBEH NJLELAOLJLP, out MLOPDAPGEGH BEBJAKLBNOM)
	{
		BEBJAKLBNOM = MLOPDAPGEGH.None;
		if (NJLELAOLJLP == NHMIALIMBEH.None || KKNDGHFFLND == null)
		{
			return true;
		}
		DarKovBehaviorMatrixAsset runtime = DarKovBehaviorMatrixAsset.Runtime;
		MLOPDAPGEGH KAAFGNGLFGL;
		while (IPCBIHODBIF.CMEKIMAIDPO(ref BCDLGENOHEG, out KAAFGNGLFGL))
		{
			LFOEDDOIEMJ lFOEDDOIEMJ = KKNDGHFFLND.GMBACJEEACH(KAAFGNGLFGL);
			if ((lFOEDDOIEMJ == null || !lFOEDDOIEMJ.NCKFOIBOKLB()) && (!HCMBJEDKDHL(KAAFGNGLFGL) || !runtime.FENLMHJFDPP(KAAFGNGLFGL, NJLELAOLJLP)))
			{
				BEBJAKLBNOM = KAAFGNGLFGL;
				return false;
			}
		}
		return true;
	}

	public LFOEDDOIEMJ DAKHGPKNHDI(MLOPDAPGEGH KAAFGNGLFGL)
	{
		if (KKNDGHFFLND != null)
		{
			return KKNDGHFFLND.GMBACJEEACH(KAAFGNGLFGL);
		}
		return null;
	}

	public bool HKLFMHMOHPG(out MLOPDAPGEGH BEBJAKLBNOM)
	{
		BEBJAKLBNOM = MLOPDAPGEGH.None;
		if (KKNDGHFFLND == null)
		{
			return true;
		}
		DarKovBehaviorMatrixAsset runtime = DarKovBehaviorMatrixAsset.Runtime;
		uint BCDLGENOHEG = KKNDGHFFLND.FLOHCGGJBDH();
		MLOPDAPGEGH KAAFGNGLFGL;
		while (IPCBIHODBIF.CMEKIMAIDPO(ref BCDLGENOHEG, out KAAFGNGLFGL))
		{
			if (runtime.HKLFMHMOHPG(KAAFGNGLFGL))
			{
				LFOEDDOIEMJ lFOEDDOIEMJ = KKNDGHFFLND.GMBACJEEACH(KAAFGNGLFGL);
				if (lFOEDDOIEMJ == null || !lFOEDDOIEMJ.GMFNKDFJLLB())
				{
					continue;
				}
			}
			BEBJAKLBNOM = KAAFGNGLFGL;
			return false;
		}
		return true;
	}

	public bool JIHNEEDEIEC(uint BCDLGENOHEG, MLOPDAPGEGH IDKBMJHFLLJ, out MLOPDAPGEGH BEBJAKLBNOM)
	{
		BEBJAKLBNOM = MLOPDAPGEGH.None;
		if (KKNDGHFFLND == null)
		{
			return true;
		}
		if (!KKLCDLIJPOO.AFFJPPPMDLD(IDKBMJHFLLJ))
		{
			return false;
		}
		DarKovBehaviorMatrixAsset runtime = DarKovBehaviorMatrixAsset.Runtime;
		LFOEDDOIEMJ lFOEDDOIEMJ = KKNDGHFFLND.GMBACJEEACH(IDKBMJHFLLJ);
		BCDLGENOHEG &= (uint)(~(1 << (int)IDKBMJHFLLJ));
		MLOPDAPGEGH KAAFGNGLFGL;
		while (IPCBIHODBIF.CMEKIMAIDPO(ref BCDLGENOHEG, out KAAFGNGLFGL))
		{
			if (lFOEDDOIEMJ != null && KKNDGHFFLND.GMBACJEEACH(KAAFGNGLFGL) == lFOEDDOIEMJ)
			{
				continue;
			}
			LFOEDDOIEMJ lFOEDDOIEMJ2 = KKNDGHFFLND.GMBACJEEACH(KAAFGNGLFGL);
			if ((lFOEDDOIEMJ2 != null && lFOEDDOIEMJ2.NCKFOIBOKLB()) || MMKDJKLKBOM(KAAFGNGLFGL, IDKBMJHFLLJ))
			{
				continue;
			}
			if (!HCMBJEDKDHL(KAAFGNGLFGL))
			{
				LFOEDDOIEMJ lFOEDDOIEMJ3 = KKNDGHFFLND.GMBACJEEACH(KAAFGNGLFGL);
				if (lFOEDDOIEMJ3 == null || !lFOEDDOIEMJ3.FIBNHIMCNMD(IDKBMJHFLLJ))
				{
					BEBJAKLBNOM = KAAFGNGLFGL;
					return false;
				}
			}
			else if (!runtime.EDIHDDEOMGA(KAAFGNGLFGL, IDKBMJHFLLJ))
			{
				BEBJAKLBNOM = KAAFGNGLFGL;
				return false;
			}
		}
		return true;
	}

	public bool IKFDKECLEGM(MLOPDAPGEGH IDKBMJHFLLJ)
	{
		if (!JIHNEEDEIEC(BINEPHJJIBM, IDKBMJHFLLJ, out var _))
		{
			return false;
		}
		return true;
	}

	public uint DOPLPBBKJNN(uint MIONCIKCIGL)
	{
		if (KKNDGHFFLND == null || MIONCIKCIGL == 0)
		{
			return 0u;
		}
		uint BCDLGENOHEG = KKNDGHFFLND.FLOHCGGJBDH() & MIONCIKCIGL;
		uint num = 0u;
		MLOPDAPGEGH KAAFGNGLFGL;
		while (IPCBIHODBIF.CMEKIMAIDPO(ref BCDLGENOHEG, out KAAFGNGLFGL))
		{
			if (GKHOAKDBCCJ.BFMMDEHEPPO(KAAFGNGLFGL))
			{
				LCIAGDPKKEA[(uint)KAAFGNGLFGL] = 0;
				if (KKNDGHFFLND.DEOLKPJOOIJ(KAAFGNGLFGL))
				{
					num |= (uint)(1 << (int)KAAFGNGLFGL);
				}
			}
		}
		return num;
	}

	public bool CFGGMMBJKJH(NHMIALIMBEH NJLELAOLJLP, out MLOPDAPGEGH BEBJAKLBNOM)
	{
		return !ECKGNKLKFPL(BINEPHJJIBM, NJLELAOLJLP, out BEBJAKLBNOM);
	}

	public bool LEGGPMNJFIM(MLOPDAPGEGH OCFPBMHKNFO)
	{
		uint num = BINEPHJJIBM;
		uint BCDLGENOHEG = num & (uint)(~(1 << (int)OCFPBMHKNFO));
		MLOPDAPGEGH KAAFGNGLFGL;
		while (IPCBIHODBIF.CMEKIMAIDPO(ref BCDLGENOHEG, out KAAFGNGLFGL))
		{
			if (PGDGDIJAMJA(OCFPBMHKNFO, KAAFGNGLFGL))
			{
				return true;
			}
		}
		if (!JIHNEEDEIEC(num, OCFPBMHKNFO, out var _))
		{
			return true;
		}
		return false;
	}

	public uint PLLLIFCOIID(CINLKLCKIKM MOCNOCHBIGD, MLOPDAPGEGH IDKBMJHFLLJ)
	{
		if (KKNDGHFFLND == null)
		{
			return 0u;
		}
		DarKovBehaviorMatrixAsset runtime = DarKovBehaviorMatrixAsset.Runtime;
		uint BCDLGENOHEG = KKNDGHFFLND.FLOHCGGJBDH();
		if (KKLCDLIJPOO.AFFJPPPMDLD(IDKBMJHFLLJ))
		{
			BCDLGENOHEG &= (uint)(~(1 << (int)IDKBMJHFLLJ));
		}
		uint num = 0u;
		MLOPDAPGEGH KAAFGNGLFGL;
		while (IPCBIHODBIF.CMEKIMAIDPO(ref BCDLGENOHEG, out KAAFGNGLFGL))
		{
			if (GKHOAKDBCCJ.BFMMDEHEPPO(KAAFGNGLFGL) && MOCNOCHBIGD switch
			{
				CINLKLCKIKM.CancelByX => runtime.AIOCONJCHIP(KAAFGNGLFGL), 
				CINLKLCKIKM.UiOverlay => runtime.HJGIJMDGLDE(KAAFGNGLFGL), 
				CINLKLCKIKM.SwapLeader => runtime.CJNMNOBOAEM(KAAFGNGLFGL), 
				_ => PGDGDIJAMJA(KAAFGNGLFGL, IDKBMJHFLLJ) || (!MMKDJKLKBOM(KAAFGNGLFGL, IDKBMJHFLLJ) && runtime.EDIHDDEOMGA(KAAFGNGLFGL, IDKBMJHFLLJ)), 
			})
			{
				num |= (uint)(1 << (int)KAAFGNGLFGL);
			}
		}
		return DGFCIHCNDKP(num, IDKBMJHFLLJ, MOCNOCHBIGD);
	}

	public uint ABEKNPFMDKJ()
	{
		if (KKNDGHFFLND == null)
		{
			return 0u;
		}
		DarKovBehaviorMatrixAsset runtime = DarKovBehaviorMatrixAsset.Runtime;
		uint num = 0u;
		for (int i = 1; i < 22; i++)
		{
			if (LCIAGDPKKEA[i] == 0)
			{
				continue;
			}
			MLOPDAPGEGH mLOPDAPGEGH = (MLOPDAPGEGH)i;
			if (!runtime.EDANDEHOMEB(mLOPDAPGEGH))
			{
				LCIAGDPKKEA[i] = 0;
			}
			else if (KKNDGHFFLND.JMPMDLNJKKJ(mLOPDAPGEGH))
			{
				LCIAGDPKKEA[i] = 0;
			}
			else
			{
				if (KKNDGHFFLND.JMPMDLNJKKJ((MLOPDAPGEGH)LCIAGDPKKEA[i]))
				{
					continue;
				}
				LCIAGDPKKEA[i] = 0;
				if (mLOPDAPGEGH == MLOPDAPGEGH.Run)
				{
					if (DNCPDCJEAIG != null && DNCPDCJEAIG.HPMHAMDGPII != null && DNCPDCJEAIG.HPMHAMDGPII.JKCMHNKEAMM(EGJMJPGDGIL: true))
					{
						num |= (uint)(1 << i);
					}
				}
				else if (IKFDKECLEGM(mLOPDAPGEGH))
				{
					LFOEDDOIEMJ lFOEDDOIEMJ = KKNDGHFFLND.GMBACJEEACH(mLOPDAPGEGH);
					if (lFOEDDOIEMJ != null && lFOEDDOIEMJ.EKELMLFAEFL())
					{
						num |= (uint)(1 << i);
					}
				}
			}
		}
		return num;
	}

	public bool DIELNFAIJCI(MLOPDAPGEGH KAAFGNGLFGL)
	{
		if (KKNDGHFFLND == null)
		{
			return false;
		}
		return DarKovBehaviorMatrixAsset.Runtime.LLNPPKKPLFI(KAAFGNGLFGL);
	}

	public static bool MMKDJKLKBOM(MLOPDAPGEGH DOEKJNCOPMC, MLOPDAPGEGH IDKBMJHFLLJ)
	{
		DarKovBehaviorStateRow darKovBehaviorStateRow = DarKovBehaviorMatrixAsset.Runtime.HNEDCOAMAEF(DOEKJNCOPMC);
		if (darKovBehaviorStateRow == null)
		{
			return false;
		}
		return JBCGDPHNOIO.AOPLGLFGGIA(darKovBehaviorStateRow.ParallelWith, IDKBMJHFLLJ);
	}

	public bool EDIHDDEOMGA(CINLKLCKIKM MOCNOCHBIGD, MLOPDAPGEGH IDKBMJHFLLJ, uint MIONCIKCIGL)
	{
		if (KKNDGHFFLND == null)
		{
			return false;
		}
		DarKovBehaviorMatrixAsset runtime = DarKovBehaviorMatrixAsset.Runtime;
		uint BCDLGENOHEG = KKNDGHFFLND.FLOHCGGJBDH();
		if (KKLCDLIJPOO.AFFJPPPMDLD(IDKBMJHFLLJ))
		{
			BCDLGENOHEG &= (uint)(~(1 << (int)IDKBMJHFLLJ));
		}
		MLOPDAPGEGH KAAFGNGLFGL;
		while (IPCBIHODBIF.CMEKIMAIDPO(ref BCDLGENOHEG, out KAAFGNGLFGL))
		{
			if (GKHOAKDBCCJ.BFMMDEHEPPO(KAAFGNGLFGL) && MOCNOCHBIGD switch
			{
				CINLKLCKIKM.CancelByX => runtime.AIOCONJCHIP(KAAFGNGLFGL), 
				CINLKLCKIKM.UiOverlay => runtime.HJGIJMDGLDE(KAAFGNGLFGL), 
				CINLKLCKIKM.SwapLeader => runtime.CJNMNOBOAEM(KAAFGNGLFGL), 
				_ => PGDGDIJAMJA(KAAFGNGLFGL, IDKBMJHFLLJ) || (!MMKDJKLKBOM(KAAFGNGLFGL, IDKBMJHFLLJ) && runtime.EDIHDDEOMGA(KAAFGNGLFGL, IDKBMJHFLLJ)), 
			} && ((uint)(1 << (int)KAAFGNGLFGL) & MIONCIKCIGL) != 0)
			{
				return true;
			}
		}
		return false;
	}

	private bool PGDGDIJAMJA(MLOPDAPGEGH DOEKJNCOPMC, MLOPDAPGEGH IDKBMJHFLLJ)
	{
		if (KKNDGHFFLND == null || IDKBMJHFLLJ == MLOPDAPGEGH.None || IDKBMJHFLLJ == MLOPDAPGEGH.Stand || IDKBMJHFLLJ == MLOPDAPGEGH.Move)
		{
			return false;
		}
		LFOEDDOIEMJ lFOEDDOIEMJ = KKNDGHFFLND.GMBACJEEACH(DOEKJNCOPMC);
		if (lFOEDDOIEMJ != null && lFOEDDOIEMJ.NCKFOIBOKLB())
		{
			return lFOEDDOIEMJ != KKNDGHFFLND.GMBACJEEACH(IDKBMJHFLLJ);
		}
		return false;
	}

	public MLOPDAPGEGH BHECJICPFII(MLOPDAPGEGH KAAFGNGLFGL)
	{
		if (!KKLCDLIJPOO.AFFJPPPMDLD(KAAFGNGLFGL))
		{
			return MLOPDAPGEGH.None;
		}
		return (MLOPDAPGEGH)LCIAGDPKKEA[(uint)KAAFGNGLFGL];
	}

	public void NIJCKENBIHJ()
	{
		if (KKNDGHFFLND != null)
		{
			KKNDGHFFLND.NIJCKENBIHJ();
			KKNDGHFFLND = null;
		}
		DNCPDCJEAIG = null;
		for (int i = 0; i < LCIAGDPKKEA.Length; i++)
		{
			LCIAGDPKKEA[i] = 0;
		}
	}

	public void LCDPGLOIAGK(NOIBENINIII AGFOOEIJDHF, HOIHFEAEIED BEACCMAEOLE)
	{
		NIJCKENBIHJ();
		DarKovBehaviorMatrixAsset runtime = DarKovBehaviorMatrixAsset.Runtime;
		if (!(runtime == null) && runtime.States.Count != 0)
		{
			DNCPDCJEAIG = AGFOOEIJDHF;
			KKNDGHFFLND = IPCBIHODBIF.LCDPGLOIAGK(AGFOOEIJDHF, BEACCMAEOLE);
		}
	}

	public bool JMACNOAHBPJ(MLOPDAPGEGH IDKBMJHFLLJ)
	{
		if (!IKFDKECLEGM(IDKBMJHFLLJ))
		{
			return false;
		}
		if (KKNDGHFFLND == null)
		{
			return true;
		}
		uint BCDLGENOHEG = KKNDGHFFLND.FLOHCGGJBDH() & (uint)(~(1 << (int)IDKBMJHFLLJ));
		uint num = 0u;
		MLOPDAPGEGH KAAFGNGLFGL;
		while (IPCBIHODBIF.CMEKIMAIDPO(ref BCDLGENOHEG, out KAAFGNGLFGL))
		{
			if ((PGDGDIJAMJA(KAAFGNGLFGL, IDKBMJHFLLJ) || !MMKDJKLKBOM(KAAFGNGLFGL, IDKBMJHFLLJ)) && GKHOAKDBCCJ.BFMMDEHEPPO(KAAFGNGLFGL))
			{
				num |= (uint)(1 << (int)KAAFGNGLFGL);
			}
		}
		DGFCIHCNDKP(num, IDKBMJHFLLJ);
		return true;
	}

	public bool FENLMHJFDPP(NHMIALIMBEH NJLELAOLJLP)
	{
		MLOPDAPGEGH BEBJAKLBNOM;
		return ECKGNKLKFPL(BINEPHJJIBM, NJLELAOLJLP, out BEBJAKLBNOM);
	}

	private bool HCMBJEDKDHL(MLOPDAPGEGH DOEKJNCOPMC)
	{
		if (!DarKovBehaviorMatrixAsset.Runtime.PEOKGLBPDJM(DOEKJNCOPMC))
		{
			return true;
		}
		LFOEDDOIEMJ lFOEDDOIEMJ = KKNDGHFFLND.GMBACJEEACH(DOEKJNCOPMC);
		if (lFOEDDOIEMJ == null)
		{
			return true;
		}
		return !lFOEDDOIEMJ.LHKKAPHGOKF();
	}
}
