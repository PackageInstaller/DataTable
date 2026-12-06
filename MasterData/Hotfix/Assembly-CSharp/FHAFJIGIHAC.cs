using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

internal static class FHAFJIGIHAC
{
	private enum COHCICANIGK
	{
		EOF,
		Int,
		Ident,
		Plus,
		Minus,
		Star,
		Slash,
		Greater,
		GreaterEq,
		Less,
		LessEq,
		EqEq,
		AndAnd,
		OrOr,
		LParen,
		RParen,
		Comma,
		UnaryMinus
	}

	private readonly struct KMJOCKGAEDC
	{
		[CompilerGenerated]
		private readonly COHCICANIGK ONMIBHLGKEH__BackingField;

		[CompilerGenerated]
		private readonly string KCFHGOJABHK__BackingField;

		[CompilerGenerated]
		private readonly long KCGKONOBKFC__BackingField;

		public COHCICANIGK HPJHGCMDJAB
		{
			[CompilerGenerated]
			get
			{
				return ONMIBHLGKEH__BackingField;
			}
		}

		public string ODABMLGKIBL
		{
			[CompilerGenerated]
			get
			{
				return KCFHGOJABHK__BackingField;
			}
		}

		public long MFJLEDDOPPL
		{
			[CompilerGenerated]
			get
			{
				return KCGKONOBKFC__BackingField;
			}
		}

		public KMJOCKGAEDC(COHCICANIGK KAAFGNGLFGL, string EFAOABPGIJN, long AANCOLACKNB)
		{
			ONMIBHLGKEH__BackingField = KAAFGNGLFGL;
			KCFHGOJABHK__BackingField = EFAOABPGIJN;
			KCGKONOBKFC__BackingField = AANCOLACKNB;
		}
	}

	private sealed class GHBAEOLELKL
	{
		private readonly string HPFHPKIFOCM;

		private int DFKJJDLKFCL;

		public KMJOCKGAEDC MCHDLFOLIFB()
		{
			while (DFKJJDLKFCL < HPFHPKIFOCM.Length && char.IsWhiteSpace(HPFHPKIFOCM.get_Chars(DFKJJDLKFCL)))
			{
				DFKJJDLKFCL++;
			}
			if (DFKJJDLKFCL >= HPFHPKIFOCM.Length)
			{
				return new KMJOCKGAEDC(COHCICANIGK.EOF, string.Empty, 0L);
			}
			char c = HPFHPKIFOCM.get_Chars(DFKJJDLKFCL);
			if (c >= '0' && c <= '9')
			{
				int dFKJJDLKFCL = DFKJJDLKFCL;
				while (DFKJJDLKFCL < HPFHPKIFOCM.Length && HPFHPKIFOCM.get_Chars(DFKJJDLKFCL) >= '0' && HPFHPKIFOCM.get_Chars(DFKJJDLKFCL) <= '9')
				{
					DFKJJDLKFCL++;
				}
				string text = HPFHPKIFOCM.Substring(dFKJJDLKFCL, DFKJJDLKFCL - dFKJJDLKFCL);
				if (!long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
				{
					return new KMJOCKGAEDC(COHCICANIGK.EOF, string.Empty, 0L);
				}
				return new KMJOCKGAEDC(COHCICANIGK.Int, text, result);
			}
			if (char.IsLetter(c) || c == '_')
			{
				int dFKJJDLKFCL2 = DFKJJDLKFCL;
				while (DFKJJDLKFCL < HPFHPKIFOCM.Length && (char.IsLetter(HPFHPKIFOCM.get_Chars(DFKJJDLKFCL)) || char.IsDigit(HPFHPKIFOCM.get_Chars(DFKJJDLKFCL)) || HPFHPKIFOCM.get_Chars(DFKJJDLKFCL) == '_'))
				{
					DFKJJDLKFCL++;
				}
				string eFAOABPGIJN = HPFHPKIFOCM.Substring(dFKJJDLKFCL2, DFKJJDLKFCL - dFKJJDLKFCL2);
				return new KMJOCKGAEDC(COHCICANIGK.Ident, eFAOABPGIJN, 0L);
			}
			DFKJJDLKFCL++;
			switch (c)
			{
			case '+':
				return new KMJOCKGAEDC(COHCICANIGK.Plus, "+", 0L);
			case '-':
				return new KMJOCKGAEDC(COHCICANIGK.Minus, "-", 0L);
			case '*':
				return new KMJOCKGAEDC(COHCICANIGK.Star, "*", 0L);
			case '/':
				return new KMJOCKGAEDC(COHCICANIGK.Slash, "/", 0L);
			case '>':
				if (DFKJJDLKFCL < HPFHPKIFOCM.Length && HPFHPKIFOCM.get_Chars(DFKJJDLKFCL) == '=')
				{
					DFKJJDLKFCL++;
					return new KMJOCKGAEDC(COHCICANIGK.GreaterEq, ">=", 0L);
				}
				return new KMJOCKGAEDC(COHCICANIGK.Greater, ">", 0L);
			case '<':
				if (DFKJJDLKFCL < HPFHPKIFOCM.Length && HPFHPKIFOCM.get_Chars(DFKJJDLKFCL) == '=')
				{
					DFKJJDLKFCL++;
					return new KMJOCKGAEDC(COHCICANIGK.LessEq, "<=", 0L);
				}
				return new KMJOCKGAEDC(COHCICANIGK.Less, "<", 0L);
			case '=':
				if (DFKJJDLKFCL < HPFHPKIFOCM.Length && HPFHPKIFOCM.get_Chars(DFKJJDLKFCL) == '=')
				{
					DFKJJDLKFCL++;
					return new KMJOCKGAEDC(COHCICANIGK.EqEq, "==", 0L);
				}
				return new KMJOCKGAEDC(COHCICANIGK.EOF, string.Empty, 0L);
			case '&':
				if (DFKJJDLKFCL < HPFHPKIFOCM.Length && HPFHPKIFOCM.get_Chars(DFKJJDLKFCL) == '&')
				{
					DFKJJDLKFCL++;
					return new KMJOCKGAEDC(COHCICANIGK.AndAnd, "&&", 0L);
				}
				return new KMJOCKGAEDC(COHCICANIGK.EOF, string.Empty, 0L);
			case '|':
				if (DFKJJDLKFCL < HPFHPKIFOCM.Length && HPFHPKIFOCM.get_Chars(DFKJJDLKFCL) == '|')
				{
					DFKJJDLKFCL++;
					return new KMJOCKGAEDC(COHCICANIGK.OrOr, "||", 0L);
				}
				return new KMJOCKGAEDC(COHCICANIGK.EOF, string.Empty, 0L);
			case '(':
				return new KMJOCKGAEDC(COHCICANIGK.LParen, "(", 0L);
			case ')':
				return new KMJOCKGAEDC(COHCICANIGK.RParen, ")", 0L);
			case ',':
				return new KMJOCKGAEDC(COHCICANIGK.Comma, ",", 0L);
			default:
				return new KMJOCKGAEDC(COHCICANIGK.EOF, string.Empty, 0L);
			}
		}

		public GHBAEOLELKL(string ILNNHDBMNMF)
		{
			HPFHPKIFOCM = ILNNHDBMNMF ?? string.Empty;
			DFKJJDLKFCL = 0;
		}
	}

	private enum KNFNBCIACJP
	{
		Const,
		Op,
		Call
	}

	private readonly struct MGOKDOODINI
	{
		[CompilerGenerated]
		private readonly KNFNBCIACJP ONMIBHLGKEH__BackingField;

		[CompilerGenerated]
		private readonly COHCICANIGK NDHDPEPIANP__BackingField;

		[CompilerGenerated]
		private readonly long FKCJHFBJDOE__BackingField;

		[CompilerGenerated]
		private readonly ushort HFJIKFDKGMA__BackingField;

		[CompilerGenerated]
		private readonly PAFJLEONFGO OECJJAPMJLN__BackingField;

		[CompilerGenerated]
		private readonly int CAFMAAPMAJP__BackingField;

		public KNFNBCIACJP HPJHGCMDJAB
		{
			[CompilerGenerated]
			get
			{
				return ONMIBHLGKEH__BackingField;
			}
		}

		public COHCICANIGK JHOIKBGPPNG
		{
			[CompilerGenerated]
			get
			{
				return NDHDPEPIANP__BackingField;
			}
		}

		public long FGGKLFIMKPG
		{
			[CompilerGenerated]
			get
			{
				return FKCJHFBJDOE__BackingField;
			}
		}

		public ushort DMNFLGOJGPC
		{
			[CompilerGenerated]
			get
			{
				return HFJIKFDKGMA__BackingField;
			}
		}

		public PAFJLEONFGO EKOPGNDPILG
		{
			[CompilerGenerated]
			get
			{
				return OECJJAPMJLN__BackingField;
			}
		}

		public int DGEPBBGCGPI
		{
			[CompilerGenerated]
			get
			{
				return CAFMAAPMAJP__BackingField;
			}
		}

		public MGOKDOODINI(KNFNBCIACJP KAAFGNGLFGL, COHCICANIGK MEOJCIHJJNN = COHCICANIGK.EOF, long KBDBECBHJCA = 0L, ushort LIIAEDJDEMG = 0, PAFJLEONFGO LAGEOALCBPK = default(PAFJLEONFGO), int MFOLKCPLDKF = 0)
		{
			ONMIBHLGKEH__BackingField = KAAFGNGLFGL;
			NDHDPEPIANP__BackingField = MEOJCIHJJNN;
			FKCJHFBJDOE__BackingField = KBDBECBHJCA;
			HFJIKFDKGMA__BackingField = LIIAEDJDEMG;
			OECJJAPMJLN__BackingField = LAGEOALCBPK;
			CAFMAAPMAJP__BackingField = MFOLKCPLDKF;
		}
	}

	private readonly struct HPBNBIALOCD
	{
		[CompilerGenerated]
		private readonly COHCICANIGK ONMIBHLGKEH__BackingField;

		[CompilerGenerated]
		private readonly string JNKOGDMDCHA__BackingField;

		[CompilerGenerated]
		private readonly bool MPMLHDNHGLC__BackingField;

		[CompilerGenerated]
		private readonly MPGBOFJGMBL IHCOJEKCGHO__BackingField;

		public COHCICANIGK HPJHGCMDJAB
		{
			[CompilerGenerated]
			get
			{
				return ONMIBHLGKEH__BackingField;
			}
		}

		public string KOHFDDDCJME
		{
			[CompilerGenerated]
			get
			{
				return JNKOGDMDCHA__BackingField;
			}
		}

		public bool KPANLOHNOMH
		{
			[CompilerGenerated]
			get
			{
				return MPMLHDNHGLC__BackingField;
			}
		}

		public MPGBOFJGMBL HDOJOODNCIK
		{
			[CompilerGenerated]
			get
			{
				return IHCOJEKCGHO__BackingField;
			}
		}

		public HPBNBIALOCD(COHCICANIGK KAAFGNGLFGL, string MDBPKAONCJJ = "", bool MMMKCMEAEEN = false, MPGBOFJGMBL JCFBMBNIKOC = default(MPGBOFJGMBL))
		{
			ONMIBHLGKEH__BackingField = KAAFGNGLFGL;
			JNKOGDMDCHA__BackingField = MDBPKAONCJJ;
			MPMLHDNHGLC__BackingField = MMMKCMEAEEN;
			IHCOJEKCGHO__BackingField = JCFBMBNIKOC;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct LLAFMAJBEMB
	{
		public Dictionary<long, ushort> constIndex;

		public List<long> consts;

		public List<PEACGBDOLKA> code;

		public int sp;

		public int maxSp;
	}

	private static List<MGOKDOODINI> HPEIDLELENH(string ECIOFFPAHHJ, FHMLOLGIBEK FAPBHCGKGLH)
	{
		GHBAEOLELKL gHBAEOLELKL = new GHBAEOLELKL(ECIOFFPAHHJ);
		List<MGOKDOODINI> list = new List<MGOKDOODINI>();
		List<HPBNBIALOCD> list2 = new List<HPBNBIALOCD>();
		List<int> list3 = new List<int>();
		KMJOCKGAEDC kMJOCKGAEDC = new KMJOCKGAEDC(COHCICANIGK.EOF, string.Empty, 0L);
		while (true)
		{
			KMJOCKGAEDC kMJOCKGAEDC2 = gHBAEOLELKL.MCHDLFOLIFB();
			switch (kMJOCKGAEDC2.HPJHGCMDJAB)
			{
			case COHCICANIGK.Int:
				list.Add(new MGOKDOODINI(KNFNBCIACJP.Const, COHCICANIGK.EOF, kMJOCKGAEDC2.MFJLEDDOPPL, 0));
				goto IL_0661;
			case COHCICANIGK.Ident:
			{
				string mDBPKAONCJJ = kMJOCKGAEDC2.ODABMLGKIBL.ToUpperInvariant();
				list2.Add(new HPBNBIALOCD(COHCICANIGK.Ident, mDBPKAONCJJ));
				goto IL_0661;
			}
			case COHCICANIGK.LParen:
				if (list2.Count > 0)
				{
					HPBNBIALOCD hPBNBIALOCD3 = list2.get_Item(list2.Count - 1);
					if (hPBNBIALOCD3.HPJHGCMDJAB == COHCICANIGK.Ident && !hPBNBIALOCD3.KPANLOHNOMH)
					{
						list2.RemoveAt(list2.Count - 1);
						if (!FAPBHCGKGLH.JLMICOGNMBA(hPBNBIALOCD3.KOHFDDDCJME, out var MIDLICMCNBB))
						{
							throw new AHHMGDAIBLI("unknown function: " + hPBNBIALOCD3.KOHFDDDCJME);
						}
						list2.Add(new HPBNBIALOCD(COHCICANIGK.Ident, hPBNBIALOCD3.KOHFDDDCJME, MMMKCMEAEEN: true, MIDLICMCNBB));
						list3.Add(0);
					}
				}
				list2.Add(new HPBNBIALOCD(COHCICANIGK.LParen));
				goto IL_0661;
			case COHCICANIGK.RParen:
				if (kMJOCKGAEDC.HPJHGCMDJAB == COHCICANIGK.Ident && list2.Count > 0)
				{
					HPBNBIALOCD hPBNBIALOCD8 = list2.get_Item(list2.Count - 1);
					if (hPBNBIALOCD8.HPJHGCMDJAB == COHCICANIGK.Ident && !hPBNBIALOCD8.KPANLOHNOMH)
					{
						list2.RemoveAt(list2.Count - 1);
						throw new AHHMGDAIBLI("unknown identifier: " + hPBNBIALOCD8.KOHFDDDCJME);
					}
				}
				while (list2.Count > 0 && list2.get_Item(list2.Count - 1).HPJHGCMDJAB != COHCICANIGK.LParen)
				{
					HPBNBIALOCD hPBNBIALOCD9 = list2.get_Item(list2.Count - 1);
					list2.RemoveAt(list2.Count - 1);
					if (hPBNBIALOCD9.KPANLOHNOMH)
					{
						throw new AHHMGDAIBLI("malformed function stack");
					}
					list.Add(new MGOKDOODINI(KNFNBCIACJP.Op, hPBNBIALOCD9.HPJHGCMDJAB, 0L, 0));
				}
				if (list2.Count == 0)
				{
					throw new AHHMGDAIBLI("mismatched ')'");
				}
				list2.RemoveAt(list2.Count - 1);
				if (list2.Count > 0 && list2.get_Item(list2.Count - 1).KPANLOHNOMH)
				{
					HPBNBIALOCD hPBNBIALOCD10 = list2.get_Item(list2.Count - 1);
					list2.RemoveAt(list2.Count - 1);
					if (list3.Count == 0)
					{
						throw new AHHMGDAIBLI("internal arg stack error");
					}
					int num5 = list3.get_Item(list3.Count - 1);
					list3.RemoveAt(list3.Count - 1);
					int num6 = ((kMJOCKGAEDC.HPJHGCMDJAB != COHCICANIGK.LParen) ? (num5 + 1) : 0);
					if (num6 != hPBNBIALOCD10.HDOJOODNCIK.DGEPBBGCGPI)
					{
						throw new AHHMGDAIBLI($"function {hPBNBIALOCD10.KOHFDDDCJME} expects {hPBNBIALOCD10.HDOJOODNCIK.DGEPBBGCGPI} args, got {num6}");
					}
					list.Add(new MGOKDOODINI(KNFNBCIACJP.Call, COHCICANIGK.EOF, 0L, 0, hPBNBIALOCD10.HDOJOODNCIK.BJHIGAPDGBP, num6));
				}
				goto IL_0661;
			case COHCICANIGK.Comma:
				if (list3.Count == 0)
				{
					throw new AHHMGDAIBLI("comma outside function call");
				}
				if (kMJOCKGAEDC.HPJHGCMDJAB == COHCICANIGK.Ident && list2.Count > 0)
				{
					HPBNBIALOCD hPBNBIALOCD4 = list2.get_Item(list2.Count - 1);
					if (hPBNBIALOCD4.HPJHGCMDJAB == COHCICANIGK.Ident && !hPBNBIALOCD4.KPANLOHNOMH)
					{
						throw new AHHMGDAIBLI("unknown identifier: " + hPBNBIALOCD4.KOHFDDDCJME);
					}
				}
				list3.get_Item(list3.Count - 1)++;
				while (list2.Count > 0 && list2.get_Item(list2.Count - 1).HPJHGCMDJAB != COHCICANIGK.LParen)
				{
					HPBNBIALOCD hPBNBIALOCD5 = list2.get_Item(list2.Count - 1);
					list2.RemoveAt(list2.Count - 1);
					list.Add(new MGOKDOODINI(KNFNBCIACJP.Op, hPBNBIALOCD5.HPJHGCMDJAB, 0L, 0));
				}
				goto IL_0661;
			case COHCICANIGK.Plus:
			case COHCICANIGK.Minus:
			case COHCICANIGK.Star:
			case COHCICANIGK.Slash:
			case COHCICANIGK.Greater:
			case COHCICANIGK.GreaterEq:
			case COHCICANIGK.Less:
			case COHCICANIGK.LessEq:
			case COHCICANIGK.EqEq:
			case COHCICANIGK.AndAnd:
			case COHCICANIGK.OrOr:
			{
				if (kMJOCKGAEDC.HPJHGCMDJAB == COHCICANIGK.Ident && list2.Count > 0)
				{
					HPBNBIALOCD hPBNBIALOCD6 = list2.get_Item(list2.Count - 1);
					if (hPBNBIALOCD6.HPJHGCMDJAB == COHCICANIGK.Ident && !hPBNBIALOCD6.KPANLOHNOMH)
					{
						throw new AHHMGDAIBLI("unknown identifier: " + hPBNBIALOCD6.KOHFDDDCJME);
					}
				}
				bool num2 = kMJOCKGAEDC.HPJHGCMDJAB == COHCICANIGK.EOF || kMJOCKGAEDC.HPJHGCMDJAB == COHCICANIGK.LParen || kMJOCKGAEDC.HPJHGCMDJAB == COHCICANIGK.Comma || kMJOCKGAEDC.HPJHGCMDJAB == COHCICANIGK.Plus || kMJOCKGAEDC.HPJHGCMDJAB == COHCICANIGK.Minus || kMJOCKGAEDC.HPJHGCMDJAB == COHCICANIGK.Star || kMJOCKGAEDC.HPJHGCMDJAB == COHCICANIGK.Slash || kMJOCKGAEDC.HPJHGCMDJAB == COHCICANIGK.Greater || kMJOCKGAEDC.HPJHGCMDJAB == COHCICANIGK.GreaterEq || kMJOCKGAEDC.HPJHGCMDJAB == COHCICANIGK.Less || kMJOCKGAEDC.HPJHGCMDJAB == COHCICANIGK.LessEq || kMJOCKGAEDC.HPJHGCMDJAB == COHCICANIGK.EqEq || kMJOCKGAEDC.HPJHGCMDJAB == COHCICANIGK.AndAnd || kMJOCKGAEDC.HPJHGCMDJAB == COHCICANIGK.OrOr || kMJOCKGAEDC.HPJHGCMDJAB == COHCICANIGK.UnaryMinus;
				COHCICANIGK cOHCICANIGK = kMJOCKGAEDC2.HPJHGCMDJAB;
				if (num2)
				{
					switch (cOHCICANIGK)
					{
					case COHCICANIGK.Plus:
						kMJOCKGAEDC = kMJOCKGAEDC2;
						goto end_IL_003b;
					case COHCICANIGK.Minus:
						break;
					default:
						throw new AHHMGDAIBLI("unexpected operator in unary context: " + kMJOCKGAEDC2.ODABMLGKIBL);
					}
					cOHCICANIGK = COHCICANIGK.UnaryMinus;
				}
				while (list2.Count > 0)
				{
					HPBNBIALOCD hPBNBIALOCD7 = list2.get_Item(list2.Count - 1);
					if (hPBNBIALOCD7.HPJHGCMDJAB == COHCICANIGK.LParen || hPBNBIALOCD7.KPANLOHNOMH || hPBNBIALOCD7.HPJHGCMDJAB == COHCICANIGK.Ident)
					{
						break;
					}
					int num3 = JEECDGFLFHO(cOHCICANIGK);
					int num4 = JEECDGFLFHO(hPBNBIALOCD7.HPJHGCMDJAB);
					if (num4 < num3 || (num4 == num3 && cOHCICANIGK == COHCICANIGK.UnaryMinus))
					{
						break;
					}
					list2.RemoveAt(list2.Count - 1);
					list.Add(new MGOKDOODINI(KNFNBCIACJP.Op, hPBNBIALOCD7.HPJHGCMDJAB, 0L, 0));
				}
				list2.Add(new HPBNBIALOCD(cOHCICANIGK));
				goto IL_0661;
			}
			default:
				throw new AHHMGDAIBLI("unexpected token: " + kMJOCKGAEDC2.ODABMLGKIBL);
			case COHCICANIGK.EOF:
				{
					if (kMJOCKGAEDC.HPJHGCMDJAB == COHCICANIGK.Ident && list2.Count > 0)
					{
						HPBNBIALOCD hPBNBIALOCD = list2.get_Item(list2.Count - 1);
						if (hPBNBIALOCD.HPJHGCMDJAB == COHCICANIGK.Ident && !hPBNBIALOCD.KPANLOHNOMH)
						{
							list2.RemoveAt(list2.Count - 1);
							throw new AHHMGDAIBLI("unknown identifier: " + hPBNBIALOCD.KOHFDDDCJME);
						}
					}
					for (int num = list2.Count - 1; num >= 0; num--)
					{
						HPBNBIALOCD hPBNBIALOCD2 = list2.get_Item(num);
						if (hPBNBIALOCD2.HPJHGCMDJAB == COHCICANIGK.LParen)
						{
							throw new AHHMGDAIBLI("mismatched '('");
						}
						if (hPBNBIALOCD2.KPANLOHNOMH || hPBNBIALOCD2.HPJHGCMDJAB == COHCICANIGK.Ident)
						{
							throw new AHHMGDAIBLI("dangling function/identifier");
						}
						list.Add(new MGOKDOODINI(KNFNBCIACJP.Op, hPBNBIALOCD2.HPJHGCMDJAB, 0L, 0));
					}
					return list;
				}
				IL_0661:
				kMJOCKGAEDC = kMJOCKGAEDC2;
				break;
				end_IL_003b:
				break;
			}
		}
	}

	private static int JEECDGFLFHO(COHCICANIGK BEHMKEPMCJI)
	{
		switch (BEHMKEPMCJI)
		{
		case COHCICANIGK.UnaryMinus:
			return 3;
		case COHCICANIGK.Star:
		case COHCICANIGK.Slash:
			return 2;
		case COHCICANIGK.Plus:
		case COHCICANIGK.Minus:
			return 1;
		case COHCICANIGK.Greater:
		case COHCICANIGK.GreaterEq:
		case COHCICANIGK.Less:
		case COHCICANIGK.LessEq:
		case COHCICANIGK.EqEq:
			return 0;
		case COHCICANIGK.AndAnd:
			return -1;
		case COHCICANIGK.OrOr:
			return -2;
		default:
			return 0;
		}
	}

	[CompilerGenerated]
	internal static void NEDPOKDMGDJ(long NECKPKCEBJM, ref LLAFMAJBEMB P_1)
	{
		if (!P_1.constIndex.TryGetValue(NECKPKCEBJM, out var value))
		{
			value = (ushort)P_1.consts.Count;
			P_1.consts.Add(NECKPKCEBJM);
			P_1.constIndex.set_Item(NECKPKCEBJM, value);
		}
		P_1.code.Add(new PEACGBDOLKA(IDCAHBEHAJO.Const, value));
		P_1.sp++;
		if (P_1.sp > P_1.maxSp)
		{
			P_1.maxSp = P_1.sp;
		}
	}

	private static BHMBLEANEGN EBCHJNICFJD(List<MGOKDOODINI> CMJFNFFDBIH)
	{
		LLAFMAJBEMB lLAFMAJBEMB = default;
		lLAFMAJBEMB.code = new List<PEACGBDOLKA>();
		lLAFMAJBEMB.consts = new List<long>();
		lLAFMAJBEMB.constIndex = new Dictionary<long, ushort>();
		lLAFMAJBEMB.sp = 0;
		lLAFMAJBEMB.maxSp = 0;
		foreach (MGOKDOODINI item in CMJFNFFDBIH)
		{
			switch (item.HPJHGCMDJAB)
			{
			case KNFNBCIACJP.Const:
				NEDPOKDMGDJ(item.FGGKLFIMKPG, ref lLAFMAJBEMB);
				break;
			case KNFNBCIACJP.Op:
				switch (item.JHOIKBGPPNG)
				{
				case COHCICANIGK.Plus:
					lLAFMAJBEMB.code.Add(new PEACGBDOLKA(IDCAHBEHAJO.Add, 0));
					break;
				case COHCICANIGK.Minus:
					lLAFMAJBEMB.code.Add(new PEACGBDOLKA(IDCAHBEHAJO.Sub, 0));
					break;
				case COHCICANIGK.Star:
					lLAFMAJBEMB.code.Add(new PEACGBDOLKA(IDCAHBEHAJO.Mul, 0));
					break;
				case COHCICANIGK.Slash:
					lLAFMAJBEMB.code.Add(new PEACGBDOLKA(IDCAHBEHAJO.Div, 0));
					break;
				case COHCICANIGK.UnaryMinus:
					if (lLAFMAJBEMB.sp < 1)
					{
						throw new AHHMGDAIBLI("stack underflow during compile (unary)");
					}
					lLAFMAJBEMB.code.Add(new PEACGBDOLKA(IDCAHBEHAJO.Neg, 0));
					goto end_IL_0051;
				case COHCICANIGK.Greater:
					lLAFMAJBEMB.code.Add(new PEACGBDOLKA(IDCAHBEHAJO.Gt, 0));
					break;
				case COHCICANIGK.GreaterEq:
					lLAFMAJBEMB.code.Add(new PEACGBDOLKA(IDCAHBEHAJO.Ge, 0));
					break;
				case COHCICANIGK.Less:
					lLAFMAJBEMB.code.Add(new PEACGBDOLKA(IDCAHBEHAJO.Lt, 0));
					break;
				case COHCICANIGK.LessEq:
					lLAFMAJBEMB.code.Add(new PEACGBDOLKA(IDCAHBEHAJO.Le, 0));
					break;
				case COHCICANIGK.EqEq:
					lLAFMAJBEMB.code.Add(new PEACGBDOLKA(IDCAHBEHAJO.Eq, 0));
					break;
				case COHCICANIGK.AndAnd:
					lLAFMAJBEMB.code.Add(new PEACGBDOLKA(IDCAHBEHAJO.And, 0));
					break;
				case COHCICANIGK.OrOr:
					lLAFMAJBEMB.code.Add(new PEACGBDOLKA(IDCAHBEHAJO.Or, 0));
					break;
				default:
					throw new AHHMGDAIBLI("unknown operator");
				}
				if (lLAFMAJBEMB.sp < 2)
				{
					throw new AHHMGDAIBLI("stack underflow during compile");
				}
				lLAFMAJBEMB.sp--;
				break;
			case KNFNBCIACJP.Call:
				switch (item.DGEPBBGCGPI)
				{
				case 0:
					lLAFMAJBEMB.code.Add(new PEACGBDOLKA(IDCAHBEHAJO.Call0, item.EKOPGNDPILG.DNKINNAGKKE));
					lLAFMAJBEMB.sp++;
					if (lLAFMAJBEMB.sp > lLAFMAJBEMB.maxSp)
					{
						lLAFMAJBEMB.maxSp = lLAFMAJBEMB.sp;
					}
					break;
				case 1:
					if (lLAFMAJBEMB.sp < 1)
					{
						throw new AHHMGDAIBLI("stack underflow during compile");
					}
					lLAFMAJBEMB.code.Add(new PEACGBDOLKA(IDCAHBEHAJO.Call1, item.EKOPGNDPILG.DNKINNAGKKE));
					break;
				case 2:
					if (lLAFMAJBEMB.sp < 2)
					{
						throw new AHHMGDAIBLI("stack underflow during compile");
					}
					lLAFMAJBEMB.code.Add(new PEACGBDOLKA(IDCAHBEHAJO.Call2, item.EKOPGNDPILG.DNKINNAGKKE));
					lLAFMAJBEMB.sp--;
					break;
				case 3:
					if (lLAFMAJBEMB.sp < 3)
					{
						throw new AHHMGDAIBLI("stack underflow during compile");
					}
					lLAFMAJBEMB.code.Add(new PEACGBDOLKA(IDCAHBEHAJO.Call3, item.EKOPGNDPILG.DNKINNAGKKE));
					lLAFMAJBEMB.sp -= 2;
					break;
				default:
					throw new AHHMGDAIBLI("only 0/1/2/3-arg functions supported");
				}
				break;
			default:
				{
					throw new AHHMGDAIBLI("unknown rpn item");
				}
				end_IL_0051:
				break;
			}
		}
		lLAFMAJBEMB.code.Add(new PEACGBDOLKA(IDCAHBEHAJO.Ret, 0));
		if (lLAFMAJBEMB.sp != 1)
		{
			throw new AHHMGDAIBLI($"expression must resolve to exactly one value (stack_depth={lLAFMAJBEMB.sp})");
		}
		if (lLAFMAJBEMB.maxSp == 0)
		{
			lLAFMAJBEMB.maxSp = 1;
		}
		return new BHMBLEANEGN(lLAFMAJBEMB.code.ToArray(), lLAFMAJBEMB.consts.ToArray(), lLAFMAJBEMB.maxSp);
	}

	public static BHMBLEANEGN KIEJAKPPPOK(string ECIOFFPAHHJ, FHMLOLGIBEK FAPBHCGKGLH)
	{
		if (ECIOFFPAHHJ == null)
		{
			throw new ArgumentNullException("expr");
		}
		if (FAPBHCGKGLH == null)
		{
			throw new ArgumentNullException("reg");
		}
		return EBCHJNICFJD(HPEIDLELENH(ECIOFFPAHHJ, FAPBHCGKGLH));
	}
}
