using System;
using System.Buffers;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using GF.DarKov.FogOfWar;
using LogEngine;
using UnityEngine;

public sealed class FKMCBLNGOEE
{
	[CompilerGenerated]
	private sealed class OEPPCLHBJAG
	{
		public FKMCBLNGOEE _003C_003E4__this;

		public Vector2 origin;

		public float yawDeg;

		public float fovDeg;

		public float R;

		public int candidateCount;

		public IPEDLAJPMKD[] rentedVerts;

		public VisionConfig cfgSnap;

		public int agentId;

		public FLGIOKLJFOH shape;

		internal void PMOEBLCEOKD()
		{
			try
			{
				_003C_003E4__this.IPBNAOFJPPB(origin, yawDeg, fovDeg, R, _003C_003E4__this.MENCOFHNLFI, candidateCount, rentedVerts, cfgSnap.MaxAngleSegments, out var JHGHBOCNHPJ);
				lock (_003C_003E4__this.ONKJAOFBFGE)
				{
					if (!_003C_003E4__this.DEDCBHFBOGK.TryGetValue(agentId, out var value))
					{
						value = new OIHFOICIAGF();
						_003C_003E4__this.DEDCBHFBOGK.Add(agentId, value);
					}
					IPEDLAJPMKD[] iKKDMMPBHEL = value.IKKDMMPBHEL;
					value.LAAAPEMFIIJ = origin;
					value.IKKDMMPBHEL = rentedVerts;
					value.IALHGLODPEO = JHGHBOCNHPJ;
					_003C_003E4__this.DEDCBHFBOGK.set_Item(agentId, value);
					value.CKPOOPLNFIO = yawDeg;
					value.ACJGEPGAMBI = fovDeg;
					value.HFMEINEPBBE = shape;
					value.EAEOCKOMKAO = R;
					value.POECDIGJPJM = 1f;
					if (iKKDMMPBHEL != null && iKKDMMPBHEL != rentedVerts)
					{
						_003C_003E4__this.OMDEEBNKIKL.Return(iKKDMMPBHEL);
					}
				}
			}
			catch (Exception arg)
			{
				_003C_003E4__this.OMDEEBNKIKL.Return(rentedVerts);
				LoggerHelper.Error($"[DarKov FOW] Task exception:\n{arg}");
			}
		}

		public OEPPCLHBJAG()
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct DIKIGLMABCD
	{
		public float half;

		public int angleCount;

		public FKMCBLNGOEE _003C_003E4__this;

		public float[] angL;

		public Vector2 origin;

		public float yawDeg;
	}

	private readonly GBBAGAGHLGJ BMJLHGPADPD;

	private readonly Func<int, Segment2> LGJNGNFAPLO;

	private VisionConfig PHGJGKIAINH;

	private readonly List<int> HJLLILMNAIM;

	private readonly Segment2[] MENCOFHNLFI;

	private Task JFOLKDNMDIG;

	private readonly object ONKJAOFBFGE = new object();

	private readonly Dictionary<int, OIHFOICIAGF> DEDCBHFBOGK = new Dictionary<int, OIHFOICIAGF>(64);

	private readonly Dictionary<int, KBLAGPPMDEP> OFMILDMFOGI = new Dictionary<int, KBLAGPPMDEP>(64);

	private readonly ArrayPool<IPEDLAJPMKD> OMDEEBNKIKL = ArrayPool<IPEDLAJPMKD>.Shared;

	private float[] FICFOGHEGJI;

	private float[] AHJBOBLGHEE;

	private int[] KPLPNAJPINO;

	private int DIBFMKFLANC;

	private const float MLICHOHKHKK = 0.0006f;

	private const float CNFNFKMBODP = 5E-05f;

	private void CDPCBCOHLEB(int LDFMAIOEKAF)
	{
		int num = Mathf.Max(256, LDFMAIOEKAF * 8);
		if (DIBFMKFLANC < num)
		{
			DIBFMKFLANC = num;
			FICFOGHEGJI = new float[DIBFMKFLANC];
			AHJBOBLGHEE = new float[DIBFMKFLANC];
			KPLPNAJPINO = new int[DIBFMKFLANC];
		}
	}

	private static void DDMLICGMAEB(IPEDLAJPMKD[] NECKPKCEBJM, int[] GNNGDFJKJGG, float[] BNGMCPJOAFE, ref int CCFNJIAIHMB, int LADEAMDNBOM, int DHDMBDDJIIN, IPEDLAJPMKD HFJICCIEGMG, int DEOFIKELGBK, float GLIOANLEAEG)
	{
		if (CCFNJIAIHMB < LADEAMDNBOM)
		{
			if (DHDMBDDJIIN < 0)
			{
				DHDMBDDJIIN = 0;
			}
			if (DHDMBDDJIIN > CCFNJIAIHMB)
			{
				DHDMBDDJIIN = CCFNJIAIHMB;
			}
			for (int num = CCFNJIAIHMB; num > DHDMBDDJIIN; num--)
			{
				NECKPKCEBJM[num] = NECKPKCEBJM[num - 1];
				GNNGDFJKJGG[num] = GNNGDFJKJGG[num - 1];
				BNGMCPJOAFE[num] = BNGMCPJOAFE[num - 1];
			}
			NECKPKCEBJM[DHDMBDDJIIN] = HFJICCIEGMG;
			GNNGDFJKJGG[DHDMBDDJIIN] = DEOFIKELGBK;
			BNGMCPJOAFE[DHDMBDDJIIN] = GLIOANLEAEG;
			CCFNJIAIHMB++;
		}
	}

	private static bool JEGADEFCAIA(Segment2[] FNKONFFJOBC, int CDEJNHNFINO, int OPAKFJIBNHC)
	{
		if (CDEJNHNFINO < 0 || OPAKFJIBNHC < 0)
		{
			return false;
		}
		return CDEJNHNFINO == OPAKFJIBNHC;
	}

	private static float LGCOMBBGLOM(in AABB2 BMIAACKDMFK, in Vector2 PDHMIFOADMN)
	{
		float num = 0f;
		if (PDHMIFOADMN.x < BMIAACKDMFK.Min.x)
		{
			num = BMIAACKDMFK.Min.x - PDHMIFOADMN.x;
		}
		else if (PDHMIFOADMN.x > BMIAACKDMFK.Max.x)
		{
			num = PDHMIFOADMN.x - BMIAACKDMFK.Max.x;
		}
		float num2 = 0f;
		if (PDHMIFOADMN.y < BMIAACKDMFK.Min.y)
		{
			num2 = BMIAACKDMFK.Min.y - PDHMIFOADMN.y;
		}
		else if (PDHMIFOADMN.y > BMIAACKDMFK.Max.y)
		{
			num2 = PDHMIFOADMN.y - BMIAACKDMFK.Max.y;
		}
		return num * num + num2 * num2;
	}

	private static int PFFLLEFONIM(IPEDLAJPMKD[] NECKPKCEBJM, int CCFNJIAIHMB, float JJHIEGJDPCP)
	{
		int num = 0;
		int num2 = CCFNJIAIHMB;
		while (num < num2)
		{
			int num3 = num + num2 >> 1;
			if (NECKPKCEBJM[num3].LLJFHBMOEID < JJHIEGJDPCP)
			{
				num = num3 + 1;
			}
			else
			{
				num2 = num3;
			}
		}
		return num;
	}

	private static bool ENMELDJGIKM(Vector2 FPCBBCBABEO, Vector2 ACCPPFCJFKG, float HKKCHDFLGMM, Segment2[] FNKONFFJOBC, int NNDILJBJDEE, out float PFDEMPPLFOA, out int CDOIOPBHBEM)
	{
		PFDEMPPLFOA = HKKCHDFLGMM;
		CDOIOPBHBEM = -1;
		bool result = false;
		for (int i = 0; i < NNDILJBJDEE; i++)
		{
			ref Segment2 reference = ref FNKONFFJOBC[i];
			if (reference.Enabled && LEMACEBGCCO(FPCBBCBABEO, ACCPPFCJFKG, reference.A, reference.B, out var NAAPAHMDGHI) && NAAPAHMDGHI <= HKKCHDFLGMM && NAAPAHMDGHI < PFDEMPPLFOA)
			{
				PFDEMPPLFOA = NAAPAHMDGHI;
				CDOIOPBHBEM = i;
				result = true;
			}
		}
		return result;
	}

	[CompilerGenerated]
	private void HCEJNGIOFIN(Vector2 PDHMIFOADMN, ref DIKIGLMABCD P_1)
	{
		Vector2 vector = PDHMIFOADMN - P_1.origin;
		if (!(vector.sqrMagnitude <= 1E-10f))
		{
			float target = Mathf.Atan2(vector.x, vector.y) * 57.29578f;
			float num = Mathf.DeltaAngle(P_1.yawDeg, target);
			DECHPIHLAGM(num - 0.0006f, ref P_1);
			DECHPIHLAGM(num, ref P_1);
			DECHPIHLAGM(num + 0.0006f, ref P_1);
		}
	}

	private void IPBNAOFJPPB(Vector2 FPCBBCBABEO, float OHIPLHDLPNE, float OGGOMBMLIJF, float KKLLNAOJDIL, Segment2[] FNKONFFJOBC, int NNDILJBJDEE, IPEDLAJPMKD[] FHMBOLGPFHJ, int FJBFHOHFEDL, out int JHGHBOCNHPJ)
	{
		DIKIGLMABCD dIKIGLMABCD = default;
		dIKIGLMABCD._003C_003E4__this = this;
		dIKIGLMABCD.origin = FPCBBCBABEO;
		dIKIGLMABCD.yawDeg = OHIPLHDLPNE;
		JHGHBOCNHPJ = 0;
		dIKIGLMABCD.half = Mathf.Clamp(OGGOMBMLIJF * 0.5f, 0.01f, 179.9f);
		dIKIGLMABCD.angleCount = 0;
		dIKIGLMABCD.angL = FICFOGHEGJI;
		DECHPIHLAGM(0f - dIKIGLMABCD.half, ref dIKIGLMABCD);
		DECHPIHLAGM(0f - dIKIGLMABCD.half - 0.0006f, ref dIKIGLMABCD);
		DECHPIHLAGM(0f - dIKIGLMABCD.half + 0.0006f, ref dIKIGLMABCD);
		DECHPIHLAGM(dIKIGLMABCD.half, ref dIKIGLMABCD);
		DECHPIHLAGM(dIKIGLMABCD.half - 0.0006f, ref dIKIGLMABCD);
		DECHPIHLAGM(dIKIGLMABCD.half + 0.0006f, ref dIKIGLMABCD);
		float num = dIKIGLMABCD.yawDeg - dIKIGLMABCD.half;
		float num2 = dIKIGLMABCD.yawDeg + dIKIGLMABCD.half;
		float f = num * ((float)Math.PI / 180f);
		float f2 = num2 * ((float)Math.PI / 180f);
		Vector2 aCCPPFCJFKG = new Vector2(Mathf.Sin(f), Mathf.Cos(f));
		Vector2 aCCPPFCJFKG2 = new Vector2(Mathf.Sin(f2), Mathf.Cos(f2));
		for (int i = 0; i < NNDILJBJDEE; i++)
		{
			ref Segment2 reference = ref FNKONFFJOBC[i];
			if (reference.Enabled)
			{
				HCEJNGIOFIN(reference.A, ref dIKIGLMABCD);
				HCEJNGIOFIN(reference.B, ref dIKIGLMABCD);
				if (LEMACEBGCCO(dIKIGLMABCD.origin, aCCPPFCJFKG, reference.A, reference.B, out var NAAPAHMDGHI) && NAAPAHMDGHI > 0f && NAAPAHMDGHI <= KKLLNAOJDIL)
				{
					DECHPIHLAGM(0f - dIKIGLMABCD.half - 0.0006f, ref dIKIGLMABCD);
					DECHPIHLAGM(0f - dIKIGLMABCD.half, ref dIKIGLMABCD);
					DECHPIHLAGM(0f - dIKIGLMABCD.half + 0.0006f, ref dIKIGLMABCD);
				}
				if (LEMACEBGCCO(dIKIGLMABCD.origin, aCCPPFCJFKG2, reference.A, reference.B, out var NAAPAHMDGHI2) && NAAPAHMDGHI2 > 0f && NAAPAHMDGHI2 <= KKLLNAOJDIL)
				{
					DECHPIHLAGM(dIKIGLMABCD.half - 0.0006f, ref dIKIGLMABCD);
					DECHPIHLAGM(dIKIGLMABCD.half, ref dIKIGLMABCD);
					DECHPIHLAGM(dIKIGLMABCD.half + 0.0006f, ref dIKIGLMABCD);
				}
				if (OGOCOFNOJOE(reference.A, reference.B, dIKIGLMABCD.origin, KKLLNAOJDIL, out var BPNGJFLNKEA, out var IOBJJHNEPDJ) > 0)
				{
					NLFMLGMDNLG(BPNGJFLNKEA, ref dIKIGLMABCD);
					NLFMLGMDNLG(IOBJJHNEPDJ, ref dIKIGLMABCD);
				}
			}
		}
		if (dIKIGLMABCD.angleCount <= 0)
		{
			return;
		}
		Array.Sort(dIKIGLMABCD.angL, 0, dIKIGLMABCD.angleCount);
		dIKIGLMABCD.angleCount = ALMHLHFDHDM(dIKIGLMABCD.angL, dIKIGLMABCD.angleCount, 5E-05f);
		int CCFNJIAIHMB = 0;
		for (int j = 0; j < dIKIGLMABCD.angleCount; j++)
		{
			if (CCFNJIAIHMB >= FJBFHOHFEDL)
			{
				break;
			}
			if (CCFNJIAIHMB >= DIBFMKFLANC)
			{
				break;
			}
			float num3 = dIKIGLMABCD.angL[j];
			float f3 = (dIKIGLMABCD.yawDeg + num3) * ((float)Math.PI / 180f);
			if (ENMELDJGIKM(ACCPPFCJFKG: new Vector2(Mathf.Sin(f3), Mathf.Cos(f3)), FPCBBCBABEO: dIKIGLMABCD.origin, HKKCHDFLGMM: KKLLNAOJDIL, FNKONFFJOBC: FNKONFFJOBC, NNDILJBJDEE: NNDILJBJDEE, PFDEMPPLFOA: out var PFDEMPPLFOA, CDOIOPBHBEM: out var CDOIOPBHBEM))
			{
				FHMBOLGPFHJ[CCFNJIAIHMB] = new IPEDLAJPMKD
				{
					LLJFHBMOEID = num3,
					DFKCKONFBEC = PFDEMPPLFOA,
					NOIONHMEMJM = 0u
				};
				KPLPNAJPINO[CCFNJIAIHMB] = CDOIOPBHBEM;
				AHJBOBLGHEE[CCFNJIAIHMB] = PFDEMPPLFOA;
				CCFNJIAIHMB++;
			}
		}
		if (CCFNJIAIHMB <= 0)
		{
			int num4 = Mathf.Min(2, FJBFHOHFEDL);
			if (num4 >= 1)
			{
				FHMBOLGPFHJ[0] = new IPEDLAJPMKD
				{
					LLJFHBMOEID = 0f - dIKIGLMABCD.half,
					DFKCKONFBEC = KKLLNAOJDIL,
					NOIONHMEMJM = 0u
				};
			}
			if (num4 >= 2)
			{
				FHMBOLGPFHJ[1] = new IPEDLAJPMKD
				{
					LLJFHBMOEID = dIKIGLMABCD.half,
					DFKCKONFBEC = KKLLNAOJDIL,
					NOIONHMEMJM = 0u
				};
			}
			if (num4 >= 1)
			{
				KPLPNAJPINO[0] = -1;
				AHJBOBLGHEE[0] = KKLLNAOJDIL;
			}
			if (num4 >= 2)
			{
				KPLPNAJPINO[1] = -1;
				AHJBOBLGHEE[1] = KKLLNAOJDIL;
			}
			JHGHBOCNHPJ = num4;
			return;
		}
		PCIPDMBILMC(FHMBOLGPFHJ, KPLPNAJPINO, AHJBOBLGHEE, CCFNJIAIHMB);
		for (int k = 0; k < 6; k++)
		{
			bool flag = false;
			for (int l = 0; l < CCFNJIAIHMB - 1; l++)
			{
				int num5 = KPLPNAJPINO[l];
				int num6 = KPLPNAJPINO[l + 1];
				if (num5 == num6)
				{
					continue;
				}
				float lLJFHBMOEID = FHMBOLGPFHJ[l].LLJFHBMOEID;
				float lLJFHBMOEID2 = FHMBOLGPFHJ[l + 1].LLJFHBMOEID;
				if (!(Mathf.Abs(lLJFHBMOEID2 - lLJFHBMOEID) <= 0.0024f))
				{
					float num7 = 0.5f * (lLJFHBMOEID + lLJFHBMOEID2);
					flag |= LLBJKKIFOEI(dIKIGLMABCD.origin, dIKIGLMABCD.yawDeg, KKLLNAOJDIL, dIKIGLMABCD.half, num7, FNKONFFJOBC, NNDILJBJDEE, FHMBOLGPFHJ, KPLPNAJPINO, AHJBOBLGHEE, ref CCFNJIAIHMB, FJBFHOHFEDL);
					flag |= LLBJKKIFOEI(dIKIGLMABCD.origin, dIKIGLMABCD.yawDeg, KKLLNAOJDIL, dIKIGLMABCD.half, num7 - 0.0006f, FNKONFFJOBC, NNDILJBJDEE, FHMBOLGPFHJ, KPLPNAJPINO, AHJBOBLGHEE, ref CCFNJIAIHMB, FJBFHOHFEDL);
					flag |= LLBJKKIFOEI(dIKIGLMABCD.origin, dIKIGLMABCD.yawDeg, KKLLNAOJDIL, dIKIGLMABCD.half, num7 + 0.0006f, FNKONFFJOBC, NNDILJBJDEE, FHMBOLGPFHJ, KPLPNAJPINO, AHJBOBLGHEE, ref CCFNJIAIHMB, FJBFHOHFEDL);
					if (CCFNJIAIHMB >= FJBFHOHFEDL - 3)
					{
						break;
					}
				}
			}
			if (!flag)
			{
				break;
			}
		}
		PCIPDMBILMC(FHMBOLGPFHJ, KPLPNAJPINO, AHJBOBLGHEE, CCFNJIAIHMB);
		CCFNJIAIHMB = FFBMBOIEIKN(dIKIGLMABCD.origin, dIKIGLMABCD.yawDeg, KKLLNAOJDIL, FNKONFFJOBC, NNDILJBJDEE, FHMBOLGPFHJ, KPLPNAJPINO, AHJBOBLGHEE, CCFNJIAIHMB, FJBFHOHFEDL);
		CCFNJIAIHMB = LAOHOMFMHDG(dIKIGLMABCD.origin, dIKIGLMABCD.yawDeg, FNKONFFJOBC, FHMBOLGPFHJ, KPLPNAJPINO, AHJBOBLGHEE, CCFNJIAIHMB);
		CHFOEMAKBOE(FHMBOLGPFHJ, KPLPNAJPINO, FNKONFFJOBC, CCFNJIAIHMB);
		JHGHBOCNHPJ = CCFNJIAIHMB;
	}

	private static int LAOHOMFMHDG(Vector2 FPCBBCBABEO, float OHIPLHDLPNE, Segment2[] FNKONFFJOBC, IPEDLAJPMKD[] NECKPKCEBJM, int[] GNNGDFJKJGG, float[] BNGMCPJOAFE, int CCFNJIAIHMB)
	{
		if (CCFNJIAIHMB <= 2)
		{
			return CCFNJIAIHMB;
		}
		int num = 0;
		int num2 = 0;
		while (num2 < CCFNJIAIHMB)
		{
			int num3 = GNNGDFJKJGG[num2];
			int i;
			for (i = num2 + 1; i < CCFNJIAIHMB && GNNGDFJKJGG[i] == num3; i++)
			{
			}
			if (i - num2 == 1 || num3 < 0)
			{
				NECKPKCEBJM[num] = NECKPKCEBJM[num2];
				GNNGDFJKJGG[num] = GNNGDFJKJGG[num2];
				BNGMCPJOAFE[num] = BNGMCPJOAFE[num2];
				num++;
			}
			else
			{
				ref Segment2 reference = ref FNKONFFJOBC[num3];
				Vector2 a = reference.A;
				Vector2 b = reference.B;
				Vector2 vector = b - a;
				float num4 = Vector2.Dot(vector, vector);
				if (num4 <= 1E-12f)
				{
					NECKPKCEBJM[num] = NECKPKCEBJM[num2];
					GNNGDFJKJGG[num] = GNNGDFJKJGG[num2];
					BNGMCPJOAFE[num] = BNGMCPJOAFE[num2];
					num++;
				}
				else
				{
					float num5 = float.MaxValue;
					float num6 = float.MinValue;
					for (int j = num2; j < i; j++)
					{
						float f = (OHIPLHDLPNE + NECKPKCEBJM[j].LLJFHBMOEID) * ((float)Math.PI / 180f);
						Vector2 vector2 = new Vector2(Mathf.Sin(f), Mathf.Cos(f));
						float value = Vector2.Dot(FPCBBCBABEO + vector2 * NECKPKCEBJM[j].DFKCKONFBEC - a, vector) / num4;
						value = Mathf.Clamp01(value);
						if (value < num5)
						{
							num5 = value;
						}
						if (value > num6)
						{
							num6 = value;
						}
					}
					if (num6 - num5 <= 1E-06f)
					{
						Vector2 pDHMIFOADMN = Vector2.Lerp(a, b, 0.5f * (num5 + num6));
						BIMPCKGAOMF(FPCBBCBABEO, OHIPLHDLPNE, pDHMIFOADMN, out NECKPKCEBJM[num]);
						GNNGDFJKJGG[num] = num3;
						BNGMCPJOAFE[num] = NECKPKCEBJM[num].DFKCKONFBEC;
						num++;
					}
					else
					{
						Vector2 pDHMIFOADMN2 = Vector2.Lerp(a, b, num5);
						Vector2 pDHMIFOADMN3 = Vector2.Lerp(a, b, num6);
						BIMPCKGAOMF(FPCBBCBABEO, OHIPLHDLPNE, pDHMIFOADMN2, out var NECKPKCEBJM2);
						BIMPCKGAOMF(FPCBBCBABEO, OHIPLHDLPNE, pDHMIFOADMN3, out var NECKPKCEBJM3);
						if (NECKPKCEBJM2.LLJFHBMOEID <= NECKPKCEBJM3.LLJFHBMOEID)
						{
							NECKPKCEBJM[num] = NECKPKCEBJM2;
							GNNGDFJKJGG[num] = num3;
							BNGMCPJOAFE[num] = NECKPKCEBJM2.DFKCKONFBEC;
							num++;
							if (Mathf.Abs(NECKPKCEBJM3.LLJFHBMOEID - NECKPKCEBJM2.LLJFHBMOEID) > 0.0002f)
							{
								NECKPKCEBJM[num] = NECKPKCEBJM3;
								GNNGDFJKJGG[num] = num3;
								BNGMCPJOAFE[num] = NECKPKCEBJM3.DFKCKONFBEC;
								num++;
							}
						}
						else
						{
							NECKPKCEBJM[num] = NECKPKCEBJM3;
							GNNGDFJKJGG[num] = num3;
							BNGMCPJOAFE[num] = NECKPKCEBJM3.DFKCKONFBEC;
							num++;
							if (Mathf.Abs(NECKPKCEBJM2.LLJFHBMOEID - NECKPKCEBJM3.LLJFHBMOEID) > 0.0002f)
							{
								NECKPKCEBJM[num] = NECKPKCEBJM2;
								GNNGDFJKJGG[num] = num3;
								BNGMCPJOAFE[num] = NECKPKCEBJM2.DFKCKONFBEC;
								num++;
							}
						}
					}
				}
			}
			num2 = i;
		}
		return num;
	}

	public bool IJICDPCAINL(int LCOENBNFJBE, out OIHFOICIAGF PLDNADKNAIA)
	{
		lock (ONKJAOFBFGE)
		{
			return DEDCBHFBOGK.TryGetValue(LCOENBNFJBE, out PLDNADKNAIA);
		}
	}

	private int FFBMBOIEIKN(Vector2 FPCBBCBABEO, float OHIPLHDLPNE, float KKLLNAOJDIL, Segment2[] FNKONFFJOBC, int NNDILJBJDEE, IPEDLAJPMKD[] NECKPKCEBJM, int[] GNNGDFJKJGG, float[] BNGMCPJOAFE, int CCFNJIAIHMB, int LADEAMDNBOM, int NLEAJLKMGND = 2)
	{
		if (CCFNJIAIHMB < 2)
		{
			return CCFNJIAIHMB;
		}
		int num = 0;
		while (num++ < NLEAJLKMGND && CCFNJIAIHMB < LADEAMDNBOM)
		{
			bool flag = false;
			for (int i = 0; i < CCFNJIAIHMB - 1; i++)
			{
				if (CCFNJIAIHMB >= LADEAMDNBOM)
				{
					break;
				}
				int num2 = GNNGDFJKJGG[i];
				int num3 = GNNGDFJKJGG[i + 1];
				if (num2 < 0 || num3 < 0 || num2 == num3)
				{
					continue;
				}
				float lLJFHBMOEID = NECKPKCEBJM[i].LLJFHBMOEID;
				float lLJFHBMOEID2 = NECKPKCEBJM[i + 1].LLJFHBMOEID;
				if (lLJFHBMOEID2 - lLJFHBMOEID <= 1E-05f)
				{
					continue;
				}
				float num4 = 0.5f * (lLJFHBMOEID + lLJFHBMOEID2) + 0f;
				float f = (OHIPLHDLPNE + num4) * ((float)Math.PI / 180f);
				Vector2 aCCPPFCJFKG = new Vector2(Mathf.Sin(f), Mathf.Cos(f));
				if (ENMELDJGIKM(FPCBBCBABEO, aCCPPFCJFKG, KKLLNAOJDIL, FNKONFFJOBC, NNDILJBJDEE, out var PFDEMPPLFOA, out var CDOIOPBHBEM))
				{
					bool num5 = CDOIOPBHBEM != num2 && CDOIOPBHBEM != num3;
					bool flag2 = (CDOIOPBHBEM == num2 && Mathf.Abs(PFDEMPPLFOA - BNGMCPJOAFE[i]) > 0.001f) || (CDOIOPBHBEM == num3 && Mathf.Abs(PFDEMPPLFOA - BNGMCPJOAFE[i + 1]) > 0.001f);
					if ((num5 || flag2) && !(Mathf.Abs(num4 - lLJFHBMOEID) <= 1E-05f) && !(Mathf.Abs(lLJFHBMOEID2 - num4) <= 1E-05f))
					{
						DDMLICGMAEB(NECKPKCEBJM, GNNGDFJKJGG, BNGMCPJOAFE, ref CCFNJIAIHMB, LADEAMDNBOM, i + 1, new IPEDLAJPMKD
						{
							LLJFHBMOEID = num4,
							DFKCKONFBEC = PFDEMPPLFOA,
							NOIONHMEMJM = 0u
						}, CDOIOPBHBEM, PFDEMPPLFOA);
						flag = true;
						i++;
					}
				}
			}
			if (!flag)
			{
				break;
			}
		}
		return CCFNJIAIHMB;
	}

	private static void BIMPCKGAOMF(Vector2 FPCBBCBABEO, float OHIPLHDLPNE, Vector2 PDHMIFOADMN, out IPEDLAJPMKD NECKPKCEBJM)
	{
		Vector2 vector = PDHMIFOADMN - FPCBBCBABEO;
		float magnitude = vector.magnitude;
		float target = Mathf.Atan2(vector.x, vector.y) * 57.29578f;
		float lLJFHBMOEID = Mathf.DeltaAngle(OHIPLHDLPNE, target);
		NECKPKCEBJM = new IPEDLAJPMKD
		{
			LLJFHBMOEID = lLJFHBMOEID,
			DFKCKONFBEC = magnitude,
			NOIONHMEMJM = 0u
		};
	}

	public void LEFEMHFPPKA(VisionConfig KJLDMPIDMEC)
	{
		PHGJGKIAINH = KJLDMPIDMEC;
		CDPCBCOHLEB(KJLDMPIDMEC.MaxAngleSegments);
	}

	[CompilerGenerated]
	private void DECHPIHLAGM(float ACCGGGPIHAM, ref DIKIGLMABCD P_1)
	{
		if (ACCGGGPIHAM < 0f - P_1.half)
		{
			ACCGGGPIHAM = 0f - P_1.half;
		}
		else if (ACCGGGPIHAM > P_1.half)
		{
			ACCGGGPIHAM = P_1.half;
		}
		if (P_1.angleCount < DIBFMKFLANC)
		{
			P_1.angL[P_1.angleCount++] = ACCGGGPIHAM;
		}
	}

	private static void CHFOEMAKBOE(IPEDLAJPMKD[] NECKPKCEBJM, int[] AIEDGKPIMCG, Segment2[] FNKONFFJOBC, int CCFNJIAIHMB)
	{
		if (CCFNJIAIHMB <= 0)
		{
			return;
		}
		uint num = 1u;
		NECKPKCEBJM[0].NOIONHMEMJM = num;
		for (int i = 0; i < CCFNJIAIHMB - 1; i++)
		{
			int cDEJNHNFINO = AIEDGKPIMCG[i];
			int oPAKFJIBNHC = AIEDGKPIMCG[i + 1];
			if (JEGADEFCAIA(FNKONFFJOBC, cDEJNHNFINO, oPAKFJIBNHC))
			{
				NECKPKCEBJM[i + 1].NOIONHMEMJM = NECKPKCEBJM[i].NOIONHMEMJM;
				continue;
			}
			num <<= 1;
			if (num == 0)
			{
				num = 1u;
			}
			NECKPKCEBJM[i + 1].NOIONHMEMJM = num;
		}
	}

	public void JJMIBOCHHEM(int NAOPAJELEDP, FLGIOKLJFOH FJGNLLKNIHD, Vector3 MJKKFAGFKPA, float OHIPLHDLPNE, float OGGOMBMLIJF, float KKLLNAOJDIL, float IIBCKMFOGGA)
	{
		OEPPCLHBJAG CS_0024_003C_003E8__locals56 = new OEPPCLHBJAG();
		CS_0024_003C_003E8__locals56._003C_003E4__this = this;
		CS_0024_003C_003E8__locals56.yawDeg = OHIPLHDLPNE;
		CS_0024_003C_003E8__locals56.fovDeg = OGGOMBMLIJF;
		CS_0024_003C_003E8__locals56.agentId = NAOPAJELEDP;
		CS_0024_003C_003E8__locals56.shape = FJGNLLKNIHD;
		if (JFOLKDNMDIG != null && !JFOLKDNMDIG.IsCompleted)
		{
			return;
		}
		OFMILDMFOGI.TryGetValue(CS_0024_003C_003E8__locals56.agentId, out var value);
		bool flag = IIBCKMFOGGA - value.CINGKCFMPDI >= PHGJGKIAINH.UpdateInterval;
		bool flag2 = (MJKKFAGFKPA - value.DOLJFHNLCOM).sqrMagnitude >= PHGJGKIAINH.MoveThreshold * PHGJGKIAINH.MoveThreshold;
		bool flag3 = CS_0024_003C_003E8__locals56.shape == FLGIOKLJFOH.Cone && Mathf.Abs(Mathf.DeltaAngle(CS_0024_003C_003E8__locals56.yawDeg, value.AJIIGDILFGE)) >= PHGJGKIAINH.YawThresholdDeg;
		if (!flag && !flag2 && !flag3)
		{
			return;
		}
		value.DOLJFHNLCOM = MJKKFAGFKPA;
		value.AJIIGDILFGE = CS_0024_003C_003E8__locals56.yawDeg;
		value.CINGKCFMPDI = IIBCKMFOGGA;
		OFMILDMFOGI.set_Item(CS_0024_003C_003E8__locals56.agentId, value);
		CS_0024_003C_003E8__locals56.origin = MJKKFAGFKPA.OHGJKNADPJK();
		CS_0024_003C_003E8__locals56.R = KKLLNAOJDIL;
		if (CS_0024_003C_003E8__locals56.shape == FLGIOKLJFOH.Circle)
		{
			lock (ONKJAOFBFGE)
			{
				if (!DEDCBHFBOGK.TryGetValue(CS_0024_003C_003E8__locals56.agentId, out var value2))
				{
					value2 = new OIHFOICIAGF();
					DEDCBHFBOGK.Add(CS_0024_003C_003E8__locals56.agentId, value2);
				}
				if (value2.IKKDMMPBHEL != null)
				{
					OMDEEBNKIKL.Return(value2.IKKDMMPBHEL);
				}
				value2.LAAAPEMFIIJ = CS_0024_003C_003E8__locals56.origin;
				value2.IKKDMMPBHEL = null;
				value2.IALHGLODPEO = 0;
				DEDCBHFBOGK.set_Item(CS_0024_003C_003E8__locals56.agentId, value2);
				value2.CKPOOPLNFIO = CS_0024_003C_003E8__locals56.yawDeg;
				value2.HFMEINEPBBE = CS_0024_003C_003E8__locals56.shape;
				value2.ACJGEPGAMBI = CS_0024_003C_003E8__locals56.fovDeg;
				value2.EAEOCKOMKAO = KKLLNAOJDIL;
				value2.POECDIGJPJM = 1f;
				return;
			}
		}
		HJLLILMNAIM.Clear();
		AABB2 KDDAENNBGDC = AABB2.KJGKNNEDDOD(in CS_0024_003C_003E8__locals56.origin, CS_0024_003C_003E8__locals56.R + PHGJGKIAINH.BvhQueryPadding);
		BMJLHGPADPD.EHMPPDHGAEJ(in KDDAENNBGDC, HJLLILMNAIM);
		CS_0024_003C_003E8__locals56.candidateCount = 0;
		int num = MENCOFHNLFI.Length;
		for (int i = 0; i < HJLLILMNAIM.Count; i++)
		{
			if (CS_0024_003C_003E8__locals56.candidateCount >= num)
			{
				break;
			}
			Segment2 segment = LGJNGNFAPLO(HJLLILMNAIM.get_Item(i));
			if (segment.Enabled && !(LGCOMBBGLOM(segment.Bounds, in CS_0024_003C_003E8__locals56.origin) > CS_0024_003C_003E8__locals56.R * CS_0024_003C_003E8__locals56.R))
			{
				MENCOFHNLFI[CS_0024_003C_003E8__locals56.candidateCount++] = segment;
			}
		}
		CDPCBCOHLEB(PHGJGKIAINH.MaxAngleSegments);
		CS_0024_003C_003E8__locals56.rentedVerts = OMDEEBNKIKL.Rent(PHGJGKIAINH.MaxAngleSegments);
		CS_0024_003C_003E8__locals56.cfgSnap = PHGJGKIAINH;
		JFOLKDNMDIG = Task.Run(() =>
		{
			try
			{
				CS_0024_003C_003E8__locals56._003C_003E4__this.IPBNAOFJPPB(CS_0024_003C_003E8__locals56.origin, CS_0024_003C_003E8__locals56.yawDeg, CS_0024_003C_003E8__locals56.fovDeg, CS_0024_003C_003E8__locals56.R, CS_0024_003C_003E8__locals56._003C_003E4__this.MENCOFHNLFI, CS_0024_003C_003E8__locals56.candidateCount, CS_0024_003C_003E8__locals56.rentedVerts, CS_0024_003C_003E8__locals56.cfgSnap.MaxAngleSegments, out var JHGHBOCNHPJ);
				lock (CS_0024_003C_003E8__locals56._003C_003E4__this.ONKJAOFBFGE)
				{
					if (!CS_0024_003C_003E8__locals56._003C_003E4__this.DEDCBHFBOGK.TryGetValue(CS_0024_003C_003E8__locals56.agentId, out var value3))
					{
						value3 = new OIHFOICIAGF();
						CS_0024_003C_003E8__locals56._003C_003E4__this.DEDCBHFBOGK.Add(CS_0024_003C_003E8__locals56.agentId, value3);
					}
					IPEDLAJPMKD[] iKKDMMPBHEL = value3.IKKDMMPBHEL;
					value3.LAAAPEMFIIJ = CS_0024_003C_003E8__locals56.origin;
					value3.IKKDMMPBHEL = CS_0024_003C_003E8__locals56.rentedVerts;
					value3.IALHGLODPEO = JHGHBOCNHPJ;
					CS_0024_003C_003E8__locals56._003C_003E4__this.DEDCBHFBOGK.set_Item(CS_0024_003C_003E8__locals56.agentId, value3);
					value3.CKPOOPLNFIO = CS_0024_003C_003E8__locals56.yawDeg;
					value3.ACJGEPGAMBI = CS_0024_003C_003E8__locals56.fovDeg;
					value3.HFMEINEPBBE = CS_0024_003C_003E8__locals56.shape;
					value3.EAEOCKOMKAO = CS_0024_003C_003E8__locals56.R;
					value3.POECDIGJPJM = 1f;
					if (iKKDMMPBHEL != null && iKKDMMPBHEL != CS_0024_003C_003E8__locals56.rentedVerts)
					{
						CS_0024_003C_003E8__locals56._003C_003E4__this.OMDEEBNKIKL.Return(iKKDMMPBHEL);
					}
				}
			}
			catch (Exception arg)
			{
				CS_0024_003C_003E8__locals56._003C_003E4__this.OMDEEBNKIKL.Return(CS_0024_003C_003E8__locals56.rentedVerts);
				LoggerHelper.Error($"[DarKov FOW] Task exception:\n{arg}");
			}
		});
	}

	[CompilerGenerated]
	private void NLFMLGMDNLG(Vector2 PDHMIFOADMN, ref DIKIGLMABCD P_1)
	{
		Vector2 vector = PDHMIFOADMN - P_1.origin;
		if (!(vector.sqrMagnitude <= 1E-10f))
		{
			float target = Mathf.Atan2(vector.x, vector.y) * 57.29578f;
			float num = Mathf.DeltaAngle(P_1.yawDeg, target);
			if (!(num < 0f - P_1.half) && !(num > P_1.half))
			{
				DECHPIHLAGM(num - 0.0006f, ref P_1);
				DECHPIHLAGM(num, ref P_1);
				DECHPIHLAGM(num + 0.0006f, ref P_1);
			}
		}
	}

	private static bool LEMACEBGCCO(Vector2 FPCBBCBABEO, Vector2 ACCPPFCJFKG, Vector2 ACCGGGPIHAM, Vector2 FMDHHEJLPML, out float NAAPAHMDGHI)
	{
		Vector2 vector = FMDHHEJLPML - ACCGGGPIHAM;
		float num = ACCPPFCJFKG.x * vector.y - ACCPPFCJFKG.y * vector.x;
		if (Mathf.Abs(num) < 1E-08f)
		{
			NAAPAHMDGHI = 0f;
			return false;
		}
		Vector2 vector2 = ACCGGGPIHAM - FPCBBCBABEO;
		float num2 = (vector2.x * vector.y - vector2.y * vector.x) / num;
		float num3 = (vector2.x * ACCPPFCJFKG.y - vector2.y * ACCPPFCJFKG.x) / num;
		if (num2 >= -1E-05f && num3 >= -1E-05f && num3 <= 1.00001f)
		{
			NAAPAHMDGHI = Mathf.Max(0f, num2);
			return true;
		}
		NAAPAHMDGHI = 0f;
		return false;
	}

	private static int ALMHLHFDHDM(float[] NHHBDENOLPA, int CCFNJIAIHMB, float ILLPAJIHBBE)
	{
		if (CCFNJIAIHMB <= 1)
		{
			return CCFNJIAIHMB;
		}
		int result = 1;
		float num = NHHBDENOLPA[0];
		for (int i = 1; i < CCFNJIAIHMB; i++)
		{
			float num2 = NHHBDENOLPA[i];
			if (!(Mathf.Abs(num2 - num) <= ILLPAJIHBBE))
			{
				NHHBDENOLPA[result++] = num2;
				num = num2;
			}
		}
		return result;
	}

	private static void PCIPDMBILMC(IPEDLAJPMKD[] NECKPKCEBJM, int[] GNNGDFJKJGG, float[] BNGMCPJOAFE, int CCFNJIAIHMB)
	{
		for (int i = 1; i < CCFNJIAIHMB; i++)
		{
			IPEDLAJPMKD iPEDLAJPMKD = NECKPKCEBJM[i];
			int num = GNNGDFJKJGG[i];
			float num2 = BNGMCPJOAFE[i];
			int num3 = i - 1;
			while (num3 >= 0 && NECKPKCEBJM[num3].LLJFHBMOEID > iPEDLAJPMKD.LLJFHBMOEID)
			{
				NECKPKCEBJM[num3 + 1] = NECKPKCEBJM[num3];
				GNNGDFJKJGG[num3 + 1] = GNNGDFJKJGG[num3];
				BNGMCPJOAFE[num3 + 1] = BNGMCPJOAFE[num3];
				num3--;
			}
			NECKPKCEBJM[num3 + 1] = iPEDLAJPMKD;
			GNNGDFJKJGG[num3 + 1] = num;
			BNGMCPJOAFE[num3 + 1] = num2;
		}
	}

	public FKMCBLNGOEE(GBBAGAGHLGJ MBKGIDIFENJ, Func<int, Segment2> FMCAONHGMML, VisionConfig KJLDMPIDMEC)
	{
		BMJLHGPADPD = MBKGIDIFENJ;
		LGJNGNFAPLO = FMCAONHGMML;
		PHGJGKIAINH = KJLDMPIDMEC;
		int num = Mathf.Max(256, KJLDMPIDMEC.MaxCandidateSegments);
		HJLLILMNAIM = new List<int>(num * 2);
		MENCOFHNLFI = new Segment2[num];
		CDPCBCOHLEB(KJLDMPIDMEC.MaxAngleSegments);
	}

	private bool LLBJKKIFOEI(Vector2 FPCBBCBABEO, float OHIPLHDLPNE, float KKLLNAOJDIL, float GFJLMPOGPAJ, float HAJDJCHCDIJ, Segment2[] FNKONFFJOBC, int NNDILJBJDEE, IPEDLAJPMKD[] NECKPKCEBJM, int[] GNNGDFJKJGG, float[] BNGMCPJOAFE, ref int CCFNJIAIHMB, int LADEAMDNBOM)
	{
		if (CCFNJIAIHMB >= LADEAMDNBOM)
		{
			return false;
		}
		if (HAJDJCHCDIJ < 0f - GFJLMPOGPAJ)
		{
			HAJDJCHCDIJ = 0f - GFJLMPOGPAJ;
		}
		else if (HAJDJCHCDIJ > GFJLMPOGPAJ)
		{
			HAJDJCHCDIJ = GFJLMPOGPAJ;
		}
		int num = PFFLLEFONIM(NECKPKCEBJM, CCFNJIAIHMB, HAJDJCHCDIJ);
		if (num > 0 && Mathf.Abs(NECKPKCEBJM[num - 1].LLJFHBMOEID - HAJDJCHCDIJ) <= 0.0002f)
		{
			return false;
		}
		if (num < CCFNJIAIHMB && Mathf.Abs(NECKPKCEBJM[num].LLJFHBMOEID - HAJDJCHCDIJ) <= 0.0002f)
		{
			return false;
		}
		float f = (OHIPLHDLPNE + HAJDJCHCDIJ) * ((float)Math.PI / 180f);
		Vector2 aCCPPFCJFKG = new Vector2(Mathf.Sin(f), Mathf.Cos(f));
		if (!ENMELDJGIKM(FPCBBCBABEO, aCCPPFCJFKG, KKLLNAOJDIL, FNKONFFJOBC, NNDILJBJDEE, out var PFDEMPPLFOA, out var CDOIOPBHBEM))
		{
			return false;
		}
		for (int num2 = CCFNJIAIHMB; num2 > num; num2--)
		{
			NECKPKCEBJM[num2] = NECKPKCEBJM[num2 - 1];
			GNNGDFJKJGG[num2] = GNNGDFJKJGG[num2 - 1];
			BNGMCPJOAFE[num2] = BNGMCPJOAFE[num2 - 1];
		}
		NECKPKCEBJM[num] = new IPEDLAJPMKD
		{
			LLJFHBMOEID = HAJDJCHCDIJ,
			DFKCKONFBEC = PFDEMPPLFOA,
			NOIONHMEMJM = 0u
		};
		GNNGDFJKJGG[num] = CDOIOPBHBEM;
		BNGMCPJOAFE[num] = PFDEMPPLFOA;
		CCFNJIAIHMB++;
		return true;
	}

	private static int OGOCOFNOJOE(Vector2 PHEDDMOBEBD, Vector2 DKLDMOIJKBG, Vector2 FPCBBCBABEO, float BOHOHMJLCFC, out Vector2 BPNGJFLNKEA, out Vector2 IOBJJHNEPDJ)
	{
		Vector2 vector = DKLDMOIJKBG - PHEDDMOBEBD;
		Vector2 vector2 = PHEDDMOBEBD - FPCBBCBABEO;
		float num = Vector2.Dot(vector, vector);
		float num2 = 2f * Vector2.Dot(vector2, vector);
		float num3 = Vector2.Dot(vector2, vector2) - BOHOHMJLCFC * BOHOHMJLCFC;
		BPNGJFLNKEA = default;
		IOBJJHNEPDJ = default;
		if (num < 1E-12f)
		{
			return 0;
		}
		float num4 = num2 * num2 - 4f * num * num3;
		if (num4 < 0f)
		{
			return 0;
		}
		float num5 = Mathf.Sqrt(num4);
		float num6 = 0.5f / num;
		float num7 = (0f - num2 - num5) * num6;
		float num8 = (0f - num2 + num5) * num6;
		int num9 = 0;
		if (num7 >= -1E-06f && num7 <= 1.000001f)
		{
			float num10 = Mathf.Clamp(num7, 0f, 1f);
			BPNGJFLNKEA = PHEDDMOBEBD + vector * num10;
			num9 = 1;
		}
		if (num8 >= -1E-06f && num8 <= 1.000001f)
		{
			float num11 = Mathf.Clamp(num8, 0f, 1f);
			Vector2 vector3 = PHEDDMOBEBD + vector * num11;
			if (num9 == 0)
			{
				BPNGJFLNKEA = vector3;
				num9 = 1;
			}
			else if ((vector3 - BPNGJFLNKEA).sqrMagnitude > 1E-10f)
			{
				IOBJJHNEPDJ = vector3;
				num9 = 2;
			}
		}
		return num9;
	}
}
