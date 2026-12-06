using System;
using System.Collections.Generic;
using UnityEngine;

public class DBHPNIOBBHP : PFBMJGNNMAN
{
	public class EMDLEKHMEEH : IDisposable
	{
		public IBBABBMMAEF[] HCPEGCJLEOB;

		public KLDJJBGBKKG AGFOOEIJDHF;

		public bool NMBFAHLNFFF = true;

		public bool ANAAMHBIMOI;

		public bool AKAPLJFEKGI;

		public Vector3 OPADFCOKLIM;

		public Quaternion LLKOLAIIBDB = Quaternion.identity;

		public Action<MGFNFBHHFIB> JLPJEHIIIOL;

		public Action<MGFNFBHHFIB> AOEHFDFNGDK;

		public void Dispose()
		{
			NMBFAHLNFFF = false;
			HCPEGCJLEOB = null;
			AGFOOEIJDHF = null;
			JLPJEHIIIOL = null;
			AOEHFDFNGDK = null;
		}
	}

	public struct MGFNFBHHFIB
	{
		public Vector3 PLBJLNMMDCI;

		public KLDJJBGBKKG OCFPBMHKNFO;

		public KLDJJBGBKKG IEELGIJIDAL;
	}

	public struct IBBABBMMAEF
	{
		public NDJIBPPAONH PAPJDGEPNMB;

		public Vector3 OEKBDIEELED;

		public Vector3 MICLJJNHJEA;

		public float EAEOCKOMKAO()
		{
			float a = 0f;
			switch (PAPJDGEPNMB)
			{
			case NDJIBPPAONH.Sphere:
				return OEKBDIEELED.magnitude + MICLJJNHJEA.x;
			case NDJIBPPAONH.Pyramid:
			{
				float num = MICLJJNHJEA.z / Mathf.Tan(MICLJJNHJEA.x / 2f);
				float num2 = MICLJJNHJEA.z / Mathf.Tan(MICLJJNHJEA.y / 2f);
				return Mathf.Sqrt(num * num + num2 * num2 + MICLJJNHJEA.z * MICLJJNHJEA.z);
			}
			case NDJIBPPAONH.Sector:
				return OEKBDIEELED.magnitude + MICLJJNHJEA.x;
			case NDJIBPPAONH.Capsule:
				return (OEKBDIEELED + new Vector3(0f, MICLJJNHJEA.x + MICLJJNHJEA.y, 0f)).magnitude;
			default:
				a = Mathf.Max(a, (OEKBDIEELED + MICLJJNHJEA / 2f).magnitude);
				return Mathf.Max(a, (OEKBDIEELED - MICLJJNHJEA / 2f).magnitude);
			}
		}
	}

	private class ADAFCBCAJMA
	{
		public int IHCHOJFOAAJ;

		public int FLHHINJJAOG;

		public IBBABBMMAEF[] HCPEGCJLEOB;

		public float KKLLNAOJDIL;

		public Vector3 OPADFCOKLIM;

		public Quaternion LLKOLAIIBDB;

		public Matrix4x4 NLPINCIMJDH;

		public Matrix4x4 AHLMNAPDHKP;

		public HashSet<int> ANKBHJMEHPC;

		public void JKFMGBIILGJ(EMDLEKHMEEH FAMFIJKJMEL)
		{
			FAMFIJKJMEL.AKAPLJFEKGI = false;
			FLHHINJJAOG = FAMFIJKJMEL.HCPEGCJLEOB.Length;
			HCPEGCJLEOB = FAMFIJKJMEL.HCPEGCJLEOB;
			for (int i = 0; i < HCPEGCJLEOB.Length; i++)
			{
				KKLLNAOJDIL = Mathf.Max(KKLLNAOJDIL, HCPEGCJLEOB[i].EAEOCKOMKAO());
			}
		}

		public ADAFCBCAJMA()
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

		public void GGMBBFPLMHH()
		{
			IHCHOJFOAAJ = 0;
			FLHHINJJAOG = 0;
			HCPEGCJLEOB = null;
			KKLLNAOJDIL = 0f;
			OPADFCOKLIM = Vector3.zero;
			LLKOLAIIBDB = Quaternion.identity;
			NLPINCIMJDH = Matrix4x4.identity;
			AHLMNAPDHKP = Matrix4x4.identity;
			ANKBHJMEHPC.Clear();
		}

		public void BGICJNKDNEK(EMDLEKHMEEH FAMFIJKJMEL)
		{
			FAMFIJKJMEL.ANAAMHBIMOI = false;
			HCPEGCJLEOB = FAMFIJKJMEL.HCPEGCJLEOB;
			OPADFCOKLIM = FAMFIJKJMEL.OPADFCOKLIM;
			LLKOLAIIBDB = FAMFIJKJMEL.LLKOLAIIBDB;
			Matrix4x4 matrix4x = (NLPINCIMJDH = Matrix4x4.TRS(FAMFIJKJMEL.OPADFCOKLIM, FAMFIJKJMEL.LLKOLAIIBDB, Vector3.one));
			AHLMNAPDHKP = matrix4x.inverse;
		}

		public void LPGHBBNLIFA(EMDLEKHMEEH FAMFIJKJMEL)
		{
			JKFMGBIILGJ(FAMFIJKJMEL);
			ANKBHJMEHPC = new HashSet<int>();
		}
	}

	public static bool HAKBEIMCGAD = true;

	private DMKAGLOIINC COJLDMANDAI;

	private List<int[]> BGFNOFMMMPG;

	private List<int[]> FCKAEDNIBNC;

	private bool IOMAGDKGCHJ = true;

	private bool KPGAKHIKMJC;

	private int CDNIHCKJHKI = 100;

	private Dictionary<int, EMDLEKHMEEH> LCBHMFEIEDN;

	private Queue<ADAFCBCAJMA> CHBHPOMDKJA;

	private Dictionary<int, ADAFCBCAJMA> EHODHHHMJIH;

	private Dictionary<int, HashSet<int>> NAIMOFHHOKO;

	private Dictionary<int, HashSet<int>> BDFCOLAPMEF;

	private Dictionary<int, HashSet<int>> BMPEEOGNBIB;

	private bool LKOKHMGFBLB(ADAFCBCAJMA IBNOFECCLNF, ADAFCBCAJMA BCPOJLAGKHL, ref Vector3 PLBJLNMMDCI)
	{
		for (int i = 0; i < IBNOFECCLNF.FLHHINJJAOG; i++)
		{
			for (int j = 0; j < BCPOJLAGKHL.FLHHINJJAOG; j++)
			{
				if (COJLDMANDAI.DNNAFAGLMKF(IBNOFECCLNF.NLPINCIMJDH, IBNOFECCLNF.AHLMNAPDHKP, IBNOFECCLNF.HCPEGCJLEOB[i].PAPJDGEPNMB, IBNOFECCLNF.HCPEGCJLEOB[i].OEKBDIEELED, IBNOFECCLNF.HCPEGCJLEOB[i].MICLJJNHJEA, BCPOJLAGKHL.NLPINCIMJDH, BCPOJLAGKHL.AHLMNAPDHKP, BCPOJLAGKHL.HCPEGCJLEOB[j].PAPJDGEPNMB, BCPOJLAGKHL.HCPEGCJLEOB[j].OEKBDIEELED, BCPOJLAGKHL.HCPEGCJLEOB[j].MICLJJNHJEA, ref PLBJLNMMDCI))
				{
					return true;
				}
			}
		}
		return false;
	}

	public override void NICOKPIEMHN()
	{
		IOMAGDKGCHJ = true;
		KPGAKHIKMJC = false;
		COJLDMANDAI.FKBEHNIDJED();
		COJLDMANDAI = null;
		BGFNOFMMMPG.Clear();
		BGFNOFMMMPG = null;
		LCBHMFEIEDN.Clear();
		LCBHMFEIEDN = null;
		EHODHHHMJIH.Clear();
		EHODHHHMJIH = null;
		CHBHPOMDKJA.Clear();
		CHBHPOMDKJA = null;
		BDFCOLAPMEF.Clear();
		BDFCOLAPMEF = null;
		BMPEEOGNBIB.Clear();
		BMPEEOGNBIB = null;
		NAIMOFHHOKO.Clear();
		NAIMOFHHOKO = null;
	}

	private bool LKOKHMGFBLB(ADAFCBCAJMA IBNOFECCLNF, ADAFCBCAJMA BCPOJLAGKHL)
	{
		for (int i = 0; i < IBNOFECCLNF.FLHHINJJAOG; i++)
		{
			for (int j = 0; j < BCPOJLAGKHL.FLHHINJJAOG; j++)
			{
				if (COJLDMANDAI.DNNAFAGLMKF(IBNOFECCLNF.NLPINCIMJDH, IBNOFECCLNF.AHLMNAPDHKP, IBNOFECCLNF.HCPEGCJLEOB[i].PAPJDGEPNMB, IBNOFECCLNF.HCPEGCJLEOB[i].OEKBDIEELED, IBNOFECCLNF.HCPEGCJLEOB[i].MICLJJNHJEA, BCPOJLAGKHL.NLPINCIMJDH, BCPOJLAGKHL.AHLMNAPDHKP, BCPOJLAGKHL.HCPEGCJLEOB[j].PAPJDGEPNMB, BCPOJLAGKHL.HCPEGCJLEOB[j].OEKBDIEELED, BCPOJLAGKHL.HCPEGCJLEOB[j].MICLJJNHJEA))
				{
					return true;
				}
			}
		}
		return false;
	}

	public unsafe override void ANNAMAKHFOD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		//Discarded unreachable code: IL_001f, IL_0024
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Could not find block for branch target IL_0024*/;
		}
		if ((int)/*Error near IL_0008: Stack underflow*/ >= (int)(*(uint*)(nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		switch ((int)/*Error near IL_0053: Stack underflow*/)
		{
		default:
			/*Error: End of method reached without returning.*/;
		case 0:
			/*Error: Invalid branch target*/;
		case 1:
			/*Error: Invalid branch target*/;
		case 2:
			/*Error: Invalid branch target*/;
		case 3:
			/*Error: Invalid branch target*/;
		case 4:
			/*Error: Invalid branch target*/;
		case 5:
			/*Error: Invalid branch target*/;
		case 6:
			/*Error: Invalid branch target*/;
		case 7:
			/*Error: Invalid branch target*/;
		case 8:
			/*Error: Invalid branch target*/;
		case 9:
			/*Error: Invalid branch target*/;
		case 10:
			/*Error: Invalid branch target*/;
		case 11:
			/*Error: Invalid branch target*/;
		case 12:
			/*Error: Invalid branch target*/;
		case 13:
			/*Error: Invalid branch target*/;
		case 14:
			/*Error: Invalid branch target*/;
		case 15:
			/*Error: Invalid branch target*/;
		case 16:
			/*Error: Invalid branch target*/;
		}
	}

	private bool MMMBMENKEFA(ADAFCBCAJMA IBNOFECCLNF, ADAFCBCAJMA BCPOJLAGKHL)
	{
		float num = IBNOFECCLNF.KKLLNAOJDIL + BCPOJLAGKHL.KKLLNAOJDIL;
		if ((IBNOFECCLNF.OPADFCOKLIM - BCPOJLAGKHL.OPADFCOKLIM).sqrMagnitude > num * num)
		{
			return false;
		}
		return true;
	}

	public unsafe override void GHPCAEGMIMN()
	{
		//Discarded unreachable code: IL_001f, IL_0024
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Could not find block for branch target IL_0024*/;
		}
		if ((int)/*Error near IL_0008: Stack underflow*/ >= (int)(*(uint*)(nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		switch ((int)/*Error near IL_0053: Stack underflow*/)
		{
		default:
			/*Error: End of method reached without returning.*/;
		case 0:
			/*Error: Invalid branch target*/;
		case 1:
			/*Error: Invalid branch target*/;
		case 2:
			/*Error: Invalid branch target*/;
		case 3:
			/*Error: Invalid branch target*/;
		case 4:
			/*Error: Invalid branch target*/;
		case 5:
			/*Error: Invalid branch target*/;
		case 6:
			/*Error: Invalid branch target*/;
		case 7:
			/*Error: Invalid branch target*/;
		case 8:
			/*Error: Invalid branch target*/;
		case 9:
			/*Error: Invalid branch target*/;
		case 10:
			/*Error: Invalid branch target*/;
		case 11:
			/*Error: Invalid branch target*/;
		case 12:
			/*Error: Invalid branch target*/;
		case 13:
			/*Error: Invalid branch target*/;
		case 14:
			/*Error: Invalid branch target*/;
		case 15:
			/*Error: Invalid branch target*/;
		case 16:
			/*Error: Invalid branch target*/;
		}
	}

	public void GGNIPKNAHKJ(int IHCHOJFOAAJ, HashSet<int> PAPJDGEPNMB)
	{
		if (!IOMAGDKGCHJ)
		{
			BMPEEOGNBIB.Add(IHCHOJFOAAJ, PAPJDGEPNMB);
		}
	}

	public override void FLEEKHBILKG()
	{
		COJLDMANDAI = new DMKAGLOIINC();
		COJLDMANDAI.LPGHBBNLIFA();
		BGFNOFMMMPG = new List<int[]>(4);
		CDNIHCKJHKI = 0;
		LCBHMFEIEDN = new Dictionary<int, EMDLEKHMEEH>(64);
		EHODHHHMJIH = new Dictionary<int, ADAFCBCAJMA>(64);
		NAIMOFHHOKO = new Dictionary<int, HashSet<int>>(4);
		BDFCOLAPMEF = new Dictionary<int, HashSet<int>>(32);
		BMPEEOGNBIB = new Dictionary<int, HashSet<int>>(32);
		CHBHPOMDKJA = new Queue<ADAFCBCAJMA>(64);
		IOMAGDKGCHJ = false;
	}

	public void AGGGGBFICJA(int ACCGGGPIHAM, int FMDHHEJLPML, bool BIJJOACKAEB = false)
	{
		if (!IOMAGDKGCHJ)
		{
			int[] item = new int[3]
			{
				ACCGGGPIHAM,
				FMDHHEJLPML,
				BIJJOACKAEB ? 1 : 0
			};
			if (!BGFNOFMMMPG.Contains(item))
			{
				BGFNOFMMMPG.Add(item);
			}
		}
	}

	private void EFOFNHDAKPN()
	{
		foreach (int key in LCBHMFEIEDN.Keys)
		{
			if (LCBHMFEIEDN.get_Item(key).ANAAMHBIMOI)
			{
				EHODHHHMJIH.get_Item(key).BGICJNKDNEK(LCBHMFEIEDN.get_Item(key));
			}
			if (LCBHMFEIEDN.get_Item(key).AKAPLJFEKGI)
			{
				EHODHHHMJIH.get_Item(key).JKFMGBIILGJ(LCBHMFEIEDN.get_Item(key));
			}
		}
	}

	public override void ECEHICEBJCD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		KPGAKHIKMJC = false;
		if (HAKBEIMCGAD)
		{
			foreach (EMDLEKHMEEH value in LCBHMFEIEDN.Values)
			{
				value.AGFOOEIJDHF?.EDCEFBKDCEF(IJGFEIPLPLK: true);
			}
		}
		foreach (KeyValuePair<int, ADAFCBCAJMA> item in EHODHHHMJIH)
		{
			item.Value.ANKBHJMEHPC.Clear();
		}
	}

	public void CHEOANDAGAM(int IHCHOJFOAAJ, HashSet<int> PAPJDGEPNMB)
	{
		if (!IOMAGDKGCHJ)
		{
			BDFCOLAPMEF.Add(IHCHOJFOAAJ, PAPJDGEPNMB);
		}
	}

	public int HAPGGBKAPNI(EMDLEKHMEEH FAMFIJKJMEL)
	{
		if (IOMAGDKGCHJ)
		{
			return 0;
		}
		CDNIHCKJHKI++;
		int cDNIHCKJHKI = CDNIHCKJHKI;
		LCBHMFEIEDN.Add(cDNIHCKJHKI, FAMFIJKJMEL);
		if (HAKBEIMCGAD && KPGAKHIKMJC)
		{
			FAMFIJKJMEL.AGFOOEIJDHF?.EDCEFBKDCEF(IJGFEIPLPLK: false);
		}
		ADAFCBCAJMA aDAFCBCAJMA = NFLLEDIBEIM();
		aDAFCBCAJMA.IHCHOJFOAAJ = cDNIHCKJHKI;
		aDAFCBCAJMA.LPGHBBNLIFA(FAMFIJKJMEL);
		aDAFCBCAJMA.BGICJNKDNEK(FAMFIJKJMEL);
		EHODHHHMJIH.Add(cDNIHCKJHKI, aDAFCBCAJMA);
		return cDNIHCKJHKI;
	}

	public override void IFEOEGOLKAI(float PHLIBECGKMO)
	{
		if (IOMAGDKGCHJ)
		{
			return;
		}
		if (BDFCOLAPMEF.Count > 0)
		{
			foreach (int key in BDFCOLAPMEF.Keys)
			{
				foreach (int item in BDFCOLAPMEF.get_Item(key))
				{
					if (!NAIMOFHHOKO.ContainsKey(item))
					{
						NAIMOFHHOKO.Add(item, new HashSet<int>());
					}
					NAIMOFHHOKO.get_Item(item).Add(key);
				}
			}
			BDFCOLAPMEF.Clear();
		}
		if (BMPEEOGNBIB.Count > 0)
		{
			foreach (int key2 in BMPEEOGNBIB.Keys)
			{
				foreach (int item2 in BMPEEOGNBIB.get_Item(key2))
				{
					NAIMOFHHOKO.get_Item(item2).Remove(key2);
				}
			}
			BMPEEOGNBIB.Clear();
		}
		if (KPGAKHIKMJC)
		{
			EFOFNHDAKPN();
			GHOPMJGMPIF();
		}
	}

	private ADAFCBCAJMA NFLLEDIBEIM()
	{
		if (CHBHPOMDKJA.Count > 0)
		{
			return CHBHPOMDKJA.Dequeue();
		}
		return new ADAFCBCAJMA();
	}

	public void FIBAAEDGHFC(int IHCHOJFOAAJ)
	{
		if (!IOMAGDKGCHJ)
		{
			if (LCBHMFEIEDN.ContainsKey(IHCHOJFOAAJ))
			{
				LCBHMFEIEDN.Remove(IHCHOJFOAAJ);
			}
			if (EHODHHHMJIH.TryGetValue(IHCHOJFOAAJ, out var value))
			{
				IFINLHPCHHL(value);
				EHODHHHMJIH.Remove(IHCHOJFOAAJ);
			}
		}
	}

	private void JECIOCPOCJC(ADAFCBCAJMA IBNOFECCLNF, ADAFCBCAJMA BCPOJLAGKHL, Vector3 PLBJLNMMDCI)
	{
		if (IBNOFECCLNF.ANKBHJMEHPC.Contains(BCPOJLAGKHL.IHCHOJFOAAJ))
		{
			IBNOFECCLNF.ANKBHJMEHPC.Remove(BCPOJLAGKHL.IHCHOJFOAAJ);
			LCBHMFEIEDN.get_Item(IBNOFECCLNF.IHCHOJFOAAJ).AOEHFDFNGDK?.Invoke(new MGFNFBHHFIB
			{
				PLBJLNMMDCI = Vector3.zero,
				OCFPBMHKNFO = LCBHMFEIEDN.get_Item(IBNOFECCLNF.IHCHOJFOAAJ).AGFOOEIJDHF,
				IEELGIJIDAL = LCBHMFEIEDN.get_Item(BCPOJLAGKHL.IHCHOJFOAAJ).AGFOOEIJDHF
			});
		}
		if (BCPOJLAGKHL.ANKBHJMEHPC.Contains(IBNOFECCLNF.IHCHOJFOAAJ))
		{
			BCPOJLAGKHL.ANKBHJMEHPC.Remove(IBNOFECCLNF.IHCHOJFOAAJ);
			LCBHMFEIEDN.get_Item(BCPOJLAGKHL.IHCHOJFOAAJ).AOEHFDFNGDK?.Invoke(new MGFNFBHHFIB
			{
				PLBJLNMMDCI = Vector3.zero,
				OCFPBMHKNFO = LCBHMFEIEDN.get_Item(BCPOJLAGKHL.IHCHOJFOAAJ).AGFOOEIJDHF,
				IEELGIJIDAL = LCBHMFEIEDN.get_Item(IBNOFECCLNF.IHCHOJFOAAJ).AGFOOEIJDHF
			});
		}
	}

	private void BCNCHJOHEBB(ADAFCBCAJMA IBNOFECCLNF, ADAFCBCAJMA BCPOJLAGKHL, Vector3 PLBJLNMMDCI)
	{
		if (!IBNOFECCLNF.ANKBHJMEHPC.Contains(BCPOJLAGKHL.IHCHOJFOAAJ))
		{
			IBNOFECCLNF.ANKBHJMEHPC.Add(BCPOJLAGKHL.IHCHOJFOAAJ);
			LCBHMFEIEDN.get_Item(IBNOFECCLNF.IHCHOJFOAAJ).JLPJEHIIIOL?.Invoke(new MGFNFBHHFIB
			{
				PLBJLNMMDCI = PLBJLNMMDCI,
				OCFPBMHKNFO = LCBHMFEIEDN.get_Item(IBNOFECCLNF.IHCHOJFOAAJ).AGFOOEIJDHF,
				IEELGIJIDAL = LCBHMFEIEDN.get_Item(BCPOJLAGKHL.IHCHOJFOAAJ).AGFOOEIJDHF
			});
		}
		if (!BCPOJLAGKHL.ANKBHJMEHPC.Contains(IBNOFECCLNF.IHCHOJFOAAJ))
		{
			BCPOJLAGKHL.ANKBHJMEHPC.Add(IBNOFECCLNF.IHCHOJFOAAJ);
			LCBHMFEIEDN.get_Item(BCPOJLAGKHL.IHCHOJFOAAJ).JLPJEHIIIOL?.Invoke(new MGFNFBHHFIB
			{
				PLBJLNMMDCI = PLBJLNMMDCI,
				OCFPBMHKNFO = LCBHMFEIEDN.get_Item(BCPOJLAGKHL.IHCHOJFOAAJ).AGFOOEIJDHF,
				IEELGIJIDAL = LCBHMFEIEDN.get_Item(IBNOFECCLNF.IHCHOJFOAAJ).AGFOOEIJDHF
			});
		}
	}

	public void NHHPOIPODGM(int ACCGGGPIHAM, int FMDHHEJLPML, bool BIJJOACKAEB = false)
	{
		if (!IOMAGDKGCHJ)
		{
			int[] item = new int[3]
			{
				ACCGGGPIHAM,
				FMDHHEJLPML,
				BIJJOACKAEB ? 1 : 0
			};
			if (BGFNOFMMMPG.Contains(item))
			{
				BGFNOFMMMPG.Remove(item);
			}
		}
	}

	private void GHOPMJGMPIF()
	{
		if (BGFNOFMMMPG.Count == 0)
		{
			return;
		}
		for (int i = 0; i < BGFNOFMMMPG.Count; i++)
		{
			if (!NAIMOFHHOKO.TryGetValue(BGFNOFMMMPG.get_Item(i)[0], out var value) || !NAIMOFHHOKO.TryGetValue(BGFNOFMMMPG.get_Item(i)[1], out var value2))
			{
				continue;
			}
			foreach (int item in value)
			{
				if (!LCBHMFEIEDN.TryGetValue(item, out var value3) || !value3.NMBFAHLNFFF)
				{
					continue;
				}
				bool flag = BGFNOFMMMPG.get_Item(i)[2] == 1;
				ADAFCBCAJMA iBNOFECCLNF = EHODHHHMJIH.get_Item(item);
				foreach (int item2 in value2)
				{
					if (!LCBHMFEIEDN.TryGetValue(item, out var value4) || !value4.NMBFAHLNFFF)
					{
						continue;
					}
					ADAFCBCAJMA bCPOJLAGKHL = EHODHHHMJIH.get_Item(item2);
					if (!MMMBMENKEFA(iBNOFECCLNF, bCPOJLAGKHL))
					{
						JECIOCPOCJC(iBNOFECCLNF, bCPOJLAGKHL, Vector3.zero);
					}
					else if (flag)
					{
						Vector3 PLBJLNMMDCI = Vector3.zero;
						if (LKOKHMGFBLB(iBNOFECCLNF, bCPOJLAGKHL, ref PLBJLNMMDCI))
						{
							BCNCHJOHEBB(iBNOFECCLNF, bCPOJLAGKHL, PLBJLNMMDCI);
						}
						else
						{
							JECIOCPOCJC(iBNOFECCLNF, bCPOJLAGKHL, Vector3.zero);
						}
					}
					else if (LKOKHMGFBLB(iBNOFECCLNF, bCPOJLAGKHL))
					{
						BCNCHJOHEBB(iBNOFECCLNF, bCPOJLAGKHL, Vector3.zero);
					}
					else
					{
						JECIOCPOCJC(iBNOFECCLNF, bCPOJLAGKHL, Vector3.zero);
					}
				}
			}
		}
	}

	private void IFINLHPCHHL(ADAFCBCAJMA MFEGNJHOFCM)
	{
		MFEGNJHOFCM.GGMBBFPLMHH();
		CHBHPOMDKJA.Enqueue(MFEGNJHOFCM);
	}
}
