using System;
using System.Collections.Generic;
using UnityEngine;

internal sealed class GOOAOGCPNHL
{
	internal sealed class ANHBHIAOMMH
	{
		public const int KJBFEKJFJFD = 4096;

		private int KCDHABCBIFB = 1000000;

		public void PCNIAOLNFKG(int CCFNJIAIHMB = 1)
		{
			KCDHABCBIFB -= CCFNJIAIHMB;
			if (KCDHABCBIFB < 0)
			{
				throw new InvalidOperationException("Effective region operation exceeded its geometry work budget.");
			}
		}
	}

	internal struct MGEFAPIEFOM
	{
		public double AONBOMAEOHM;

		public double GBOCHNIMIFF;

		public double IPECNGCHNGO;

		public double KNANNLAAHBJ;

		public static MGEFAPIEFOM KCACOICILOO => new MGEFAPIEFOM
		{
			AONBOMAEOHM = double.PositiveInfinity,
			GBOCHNIMIFF = double.PositiveInfinity,
			IPECNGCHNGO = double.NegativeInfinity,
			KNANNLAAHBJ = double.NegativeInfinity
		};

		public bool IFJABGMAMOB(double MDLJCPCEJCM, double JNMGEKPDOCF)
		{
			if (MDLJCPCEJCM >= AONBOMAEOHM && MDLJCPCEJCM <= IPECNGCHNGO && JNMGEKPDOCF >= GBOCHNIMIFF)
			{
				return JNMGEKPDOCF <= KNANNLAAHBJ;
			}
			return false;
		}

		public void PJPDJEEDDJD(double MDLJCPCEJCM, double JNMGEKPDOCF)
		{
			AONBOMAEOHM = Math.Min(AONBOMAEOHM, MDLJCPCEJCM);
			GBOCHNIMIFF = Math.Min(GBOCHNIMIFF, JNMGEKPDOCF);
			IPECNGCHNGO = Math.Max(IPECNGCHNGO, MDLJCPCEJCM);
			KNANNLAAHBJ = Math.Max(KNANNLAAHBJ, JNMGEKPDOCF);
		}

		public bool FDKPODBCEFD(MGEFAPIEFOM FAGMGGJEEDO)
		{
			if (AONBOMAEOHM <= FAGMGGJEEDO.IPECNGCHNGO && IPECNGCHNGO >= FAGMGGJEEDO.AONBOMAEOHM && GBOCHNIMIFF <= FAGMGGJEEDO.KNANNLAAHBJ)
			{
				return KNANNLAAHBJ >= FAGMGGJEEDO.GBOCHNIMIFF;
			}
			return false;
		}
	}

	internal sealed class CELNEHJGCNI : IEquatable<CELNEHJGCNI>
	{
		public readonly double MDLJCPCEJCM;

		public readonly double JNMGEKPDOCF;

		public CELNEHJGCNI(double MDLJCPCEJCM, double JNMGEKPDOCF)
		{
			this.MDLJCPCEJCM = MDLJCPCEJCM;
			this.JNMGEKPDOCF = JNMGEKPDOCF;
		}

		public bool Equals(CELNEHJGCNI FAGMGGJEEDO)
		{
			if (FAGMGGJEEDO != null && MDLJCPCEJCM == FAGMGGJEEDO.MDLJCPCEJCM)
			{
				return JNMGEKPDOCF == FAGMGGJEEDO.JNMGEKPDOCF;
			}
			return false;
		}

		public override bool Equals(object FAGMGGJEEDO)
		{
			return Equals(FAGMGGJEEDO as CELNEHJGCNI);
		}

		public override int GetHashCode()
		{
			return (MDLJCPCEJCM.GetHashCode() * 397) ^ JNMGEKPDOCF.GetHashCode();
		}
	}

	internal struct HGBAFIJPFMB : IEquatable<HGBAFIJPFMB>
	{
		public readonly double MDLJCPCEJCM;

		public readonly double JNMGEKPDOCF;

		public readonly double KKLLNAOJDIL;

		public bool Equals(HGBAFIJPFMB FAGMGGJEEDO)
		{
			if (MDLJCPCEJCM == FAGMGGJEEDO.MDLJCPCEJCM && JNMGEKPDOCF == FAGMGGJEEDO.JNMGEKPDOCF)
			{
				return KKLLNAOJDIL == FAGMGGJEEDO.KKLLNAOJDIL;
			}
			return false;
		}

		public HGBAFIJPFMB(Vector2 OEKBDIEELED, float KKLLNAOJDIL)
		{
			MDLJCPCEJCM = OEKBDIEELED.x;
			JNMGEKPDOCF = OEKBDIEELED.y;
			this.KKLLNAOJDIL = KKLLNAOJDIL;
		}

		public CELNEHJGCNI FMGBEOFMIDM(double DHGMFPJDFNG)
		{
			return new CELNEHJGCNI(MDLJCPCEJCM + Math.Cos(DHGMFPJDFNG) * KKLLNAOJDIL, JNMGEKPDOCF + Math.Sin(DHGMFPJDFNG) * KKLLNAOJDIL);
		}

		public double IONGNCKDGBP(CELNEHJGCNI PLBJLNMMDCI)
		{
			return BDOIKGFFFLP(Math.Atan2(PLBJLNMMDCI.JNMGEKPDOCF - JNMGEKPDOCF, PLBJLNMMDCI.MDLJCPCEJCM - MDLJCPCEJCM));
		}
	}

	internal sealed class CBGPACILIOH
	{
		public readonly HGBAFIJPFMB LJCDACMECBD;

		public readonly bool FAJNEFJMMPF;

		public readonly double CDDIJBKAPEL;

		public readonly double GHHBJEEFPKO;

		public readonly CELNEHJGCNI CONEILLICCH;

		public readonly CELNEHJGCNI JCECOLIPJCB;

		public readonly MGEFAPIEFOM DFADCJIPDON;

		public CELNEHJGCNI FFGLHACAEEK
		{
			get
			{
				if (!FAJNEFJMMPF)
				{
					return LJCDACMECBD.FMGBEOFMIDM(CDDIJBKAPEL + GHHBJEEFPKO * 0.5);
				}
				return new CELNEHJGCNI((CONEILLICCH.MDLJCPCEJCM + JCECOLIPJCB.MDLJCPCEJCM) * 0.5, (CONEILLICCH.JNMGEKPDOCF + JCECOLIPJCB.JNMGEKPDOCF) * 0.5);
			}
		}

		public double FONCCCCJNHI
		{
			get
			{
				if (!FAJNEFJMMPF)
				{
					return CDDIJBKAPEL + ((GHHBJEEFPKO > 0.0) ? (Math.PI / 2.0) : (-Math.PI / 2.0));
				}
				return Math.Atan2(JCECOLIPJCB.JNMGEKPDOCF - CONEILLICCH.JNMGEKPDOCF, JCECOLIPJCB.MDLJCPCEJCM - CONEILLICCH.MDLJCPCEJCM);
			}
		}

		public double GHEKNOPCJOB
		{
			get
			{
				if (!FAJNEFJMMPF)
				{
					return FONCCCCJNHI + GHHBJEEFPKO;
				}
				return FONCCCCJNHI;
			}
		}

		public bool ACPPPCLNIDM(double DHGMFPJDFNG)
		{
			if (!(Math.Abs(GHHBJEEFPKO) >= Math.PI * 2.0))
			{
				return ((GHHBJEEFPKO > 0.0) ? BDOIKGFFFLP(DHGMFPJDFNG - CDDIJBKAPEL) : BDOIKGFFFLP(CDDIJBKAPEL - DHGMFPJDFNG)) <= Math.Abs(GHHBJEEFPKO);
			}
			return true;
		}

		public bool IIEJCIIICGD(CELNEHJGCNI PLBJLNMMDCI)
		{
			if (!FAJNEFJMMPF)
			{
				return false;
			}
			double num = JCECOLIPJCB.MDLJCPCEJCM - CONEILLICCH.MDLJCPCEJCM;
			double num2 = JCECOLIPJCB.JNMGEKPDOCF - CONEILLICCH.JNMGEKPDOCF;
			double num3 = Math.Sqrt(num * num + num2 * num2);
			double num4 = Math.Max(1.0, Math.Max(Math.Abs(PLBJLNMMDCI.MDLJCPCEJCM), Math.Abs(PLBJLNMMDCI.JNMGEKPDOCF)) + num3) * 7.105427357601002E-15;
			if (num3 == 0.0 || Math.Abs(num * (PLBJLNMMDCI.JNMGEKPDOCF - CONEILLICCH.JNMGEKPDOCF) - num2 * (PLBJLNMMDCI.MDLJCPCEJCM - CONEILLICCH.MDLJCPCEJCM)) > num4 * num3)
			{
				return false;
			}
			double num5 = ((PLBJLNMMDCI.MDLJCPCEJCM - CONEILLICCH.MDLJCPCEJCM) * num + (PLBJLNMMDCI.JNMGEKPDOCF - CONEILLICCH.JNMGEKPDOCF) * num2) / num3;
			if (num5 >= 0.0 - num4)
			{
				return num5 <= num3 + num4;
			}
			return false;
		}

		public double CBMMNJHIOLH(double MDLJCPCEJCM, double JNMGEKPDOCF)
		{
			if (FAJNEFJMMPF)
			{
				double num = JCECOLIPJCB.MDLJCPCEJCM - CONEILLICCH.MDLJCPCEJCM;
				double num2 = JCECOLIPJCB.JNMGEKPDOCF - CONEILLICCH.JNMGEKPDOCF;
				double num3 = num * num + num2 * num2;
				double num4 = ((num3 == 0.0) ? 0.0 : Math.Max(0.0, Math.Min(1.0, ((MDLJCPCEJCM - CONEILLICCH.MDLJCPCEJCM) * num + (JNMGEKPDOCF - CONEILLICCH.JNMGEKPDOCF) * num2) / num3)));
				double num5 = MDLJCPCEJCM - CONEILLICCH.MDLJCPCEJCM - num4 * num;
				double num6 = JNMGEKPDOCF - CONEILLICCH.JNMGEKPDOCF - num4 * num2;
				return Math.Sqrt(num5 * num5 + num6 * num6);
			}
			double num7 = MDLJCPCEJCM - LJCDACMECBD.MDLJCPCEJCM;
			double num8 = JNMGEKPDOCF - LJCDACMECBD.JNMGEKPDOCF;
			if (ACPPPCLNIDM(BDOIKGFFFLP(Math.Atan2(num8, num7))))
			{
				return Math.Abs(Math.Sqrt(num7 * num7 + num8 * num8) - LJCDACMECBD.KKLLNAOJDIL);
			}
			double num9 = MDLJCPCEJCM - CONEILLICCH.MDLJCPCEJCM;
			double num10 = JNMGEKPDOCF - CONEILLICCH.JNMGEKPDOCF;
			double num11 = MDLJCPCEJCM - JCECOLIPJCB.MDLJCPCEJCM;
			double num12 = JNMGEKPDOCF - JCECOLIPJCB.JNMGEKPDOCF;
			return Math.Sqrt(Math.Min(num9 * num9 + num10 * num10, num11 * num11 + num12 * num12));
		}

		public int HIDOPCJCDLH(double MDLJCPCEJCM, double JNMGEKPDOCF)
		{
			if (FAJNEFJMMPF)
			{
				int num = ((CONEILLICCH.JNMGEKPDOCF <= JNMGEKPDOCF && JNMGEKPDOCF < JCECOLIPJCB.JNMGEKPDOCF) ? 1 : ((JCECOLIPJCB.JNMGEKPDOCF <= JNMGEKPDOCF && JNMGEKPDOCF < CONEILLICCH.JNMGEKPDOCF) ? (-1) : 0));
				if (num == 0)
				{
					return 0;
				}
				if (!(CONEILLICCH.MDLJCPCEJCM + (JNMGEKPDOCF - CONEILLICCH.JNMGEKPDOCF) * (JCECOLIPJCB.MDLJCPCEJCM - CONEILLICCH.MDLJCPCEJCM) / (JCECOLIPJCB.JNMGEKPDOCF - CONEILLICCH.JNMGEKPDOCF) > MDLJCPCEJCM))
				{
					return 0;
				}
				return num;
			}
			double num2 = CDDIJBKAPEL + GHHBJEEFPKO;
			double num3 = CDDIJBKAPEL;
			int num4 = 0;
			for (int i = 0; i < 4; i++)
			{
				if (!((GHHBJEEFPKO > 0.0) ? (num3 < num2) : (num3 > num2)))
				{
					break;
				}
				double val = ((GHHBJEEFPKO > 0.0) ? (Math.PI / 2.0 + (Math.Floor((num3 - Math.PI / 2.0) / Math.PI) + 1.0) * Math.PI) : (Math.PI / 2.0 + (Math.Ceiling((num3 - Math.PI / 2.0) / Math.PI) - 1.0) * Math.PI));
				val = ((GHHBJEEFPKO > 0.0) ? Math.Min(val, num2) : Math.Max(val, num2));
				double num5 = ((i == 0) ? CONEILLICCH.JNMGEKPDOCF : (LJCDACMECBD.JNMGEKPDOCF + LJCDACMECBD.KKLLNAOJDIL * Math.Sin(num3)));
				double num6 = ((val == num2) ? JCECOLIPJCB.JNMGEKPDOCF : (LJCDACMECBD.JNMGEKPDOCF + LJCDACMECBD.KKLLNAOJDIL * Math.Sin(val)));
				int num7 = ((num5 <= JNMGEKPDOCF && JNMGEKPDOCF < num6) ? 1 : ((num6 <= JNMGEKPDOCF && JNMGEKPDOCF < num5) ? (-1) : 0));
				if (num7 != 0)
				{
					double num8 = JNMGEKPDOCF - LJCDACMECBD.JNMGEKPDOCF;
					double num9 = Math.Sqrt(Math.Max(0.0, LJCDACMECBD.KKLLNAOJDIL * LJCDACMECBD.KKLLNAOJDIL - num8 * num8));
					if (LJCDACMECBD.MDLJCPCEJCM + ((Math.Cos((num3 + val) * 0.5) >= 0.0) ? num9 : (0.0 - num9)) > MDLJCPCEJCM)
					{
						num4 += num7;
					}
				}
				num3 = val;
			}
			return num4;
		}

		public CBGPACILIOH(HGBAFIJPFMB LJCDACMECBD, double CDDIJBKAPEL, double GHHBJEEFPKO, CELNEHJGCNI CONEILLICCH, CELNEHJGCNI JCECOLIPJCB)
		{
			this.LJCDACMECBD = LJCDACMECBD;
			FAJNEFJMMPF = false;
			this.CDDIJBKAPEL = BDOIKGFFFLP(CDDIJBKAPEL);
			this.GHHBJEEFPKO = GHHBJEEFPKO;
			this.CONEILLICCH = CONEILLICCH;
			this.JCECOLIPJCB = JCECOLIPJCB;
			MGEFAPIEFOM dFADCJIPDON = MGEFAPIEFOM.KCACOICILOO;
			dFADCJIPDON.PJPDJEEDDJD(CONEILLICCH.MDLJCPCEJCM, CONEILLICCH.JNMGEKPDOCF);
			dFADCJIPDON.PJPDJEEDDJD(JCECOLIPJCB.MDLJCPCEJCM, JCECOLIPJCB.JNMGEKPDOCF);
			for (int i = 0; i < 4; i++)
			{
				double dHGMFPJDFNG = (double)i * Math.PI * 0.5;
				if (ACPPPCLNIDM(dHGMFPJDFNG))
				{
					CELNEHJGCNI cELNEHJGCNI = LJCDACMECBD.FMGBEOFMIDM(dHGMFPJDFNG);
					dFADCJIPDON.PJPDJEEDDJD(cELNEHJGCNI.MDLJCPCEJCM, cELNEHJGCNI.JNMGEKPDOCF);
				}
			}
			DFADCJIPDON = dFADCJIPDON;
		}

		public CBGPACILIOH(CELNEHJGCNI CONEILLICCH, CELNEHJGCNI JCECOLIPJCB)
		{
			this.CONEILLICCH = CONEILLICCH;
			this.JCECOLIPJCB = JCECOLIPJCB;
			LJCDACMECBD = default;
			CDDIJBKAPEL = (GHHBJEEFPKO = 0.0);
			FAJNEFJMMPF = true;
			MGEFAPIEFOM dFADCJIPDON = MGEFAPIEFOM.KCACOICILOO;
			dFADCJIPDON.PJPDJEEDDJD(CONEILLICCH.MDLJCPCEJCM, CONEILLICCH.JNMGEKPDOCF);
			dFADCJIPDON.PJPDJEEDDJD(JCECOLIPJCB.MDLJCPCEJCM, JCECOLIPJCB.JNMGEKPDOCF);
			DFADCJIPDON = dFADCJIPDON;
		}
	}

	internal sealed class ONKHONDJKDB
	{
		public readonly CBGPACILIOH[] BHAMKEMOGPE;

		public readonly MGEFAPIEFOM DFADCJIPDON;

		public readonly double FHPEIBHNCNJ;

		public ONKHONDJKDB(CBGPACILIOH[] BHAMKEMOGPE)
		{
			this.BHAMKEMOGPE = BHAMKEMOGPE;
			MGEFAPIEFOM dFADCJIPDON = MGEFAPIEFOM.KCACOICILOO;
			double num = 0.0;
			double num2 = 0.0;
			double mDLJCPCEJCM = BHAMKEMOGPE[0].CONEILLICCH.MDLJCPCEJCM;
			double jNMGEKPDOCF = BHAMKEMOGPE[0].CONEILLICCH.JNMGEKPDOCF;
			foreach (CBGPACILIOH cBGPACILIOH in BHAMKEMOGPE)
			{
				dFADCJIPDON.PJPDJEEDDJD(cBGPACILIOH.DFADCJIPDON.AONBOMAEOHM, cBGPACILIOH.DFADCJIPDON.GBOCHNIMIFF);
				dFADCJIPDON.PJPDJEEDDJD(cBGPACILIOH.DFADCJIPDON.IPECNGCHNGO, cBGPACILIOH.DFADCJIPDON.KNANNLAAHBJ);
				double cDDIJBKAPEL = cBGPACILIOH.CDDIJBKAPEL;
				double num3 = cDDIJBKAPEL + cBGPACILIOH.GHHBJEEFPKO;
				double num4 = (cBGPACILIOH.FAJNEFJMMPF ? ((cBGPACILIOH.CONEILLICCH.MDLJCPCEJCM - mDLJCPCEJCM) * (cBGPACILIOH.JCECOLIPJCB.JNMGEKPDOCF - jNMGEKPDOCF) - (cBGPACILIOH.CONEILLICCH.JNMGEKPDOCF - jNMGEKPDOCF) * (cBGPACILIOH.JCECOLIPJCB.MDLJCPCEJCM - mDLJCPCEJCM)) : ((cBGPACILIOH.LJCDACMECBD.MDLJCPCEJCM - mDLJCPCEJCM) * cBGPACILIOH.LJCDACMECBD.KKLLNAOJDIL * (Math.Sin(num3) - Math.Sin(cDDIJBKAPEL)) + (cBGPACILIOH.LJCDACMECBD.JNMGEKPDOCF - jNMGEKPDOCF) * cBGPACILIOH.LJCDACMECBD.KKLLNAOJDIL * (Math.Cos(cDDIJBKAPEL) - Math.Cos(num3)) + cBGPACILIOH.LJCDACMECBD.KKLLNAOJDIL * cBGPACILIOH.LJCDACMECBD.KKLLNAOJDIL * cBGPACILIOH.GHHBJEEFPKO));
				num += num4;
				num2 += Math.Abs(num4);
			}
			if (Math.Abs(num) <= num2 * 7.105427357601002E-15 || double.IsNaN(num))
			{
				throw new InvalidOperationException("Effective region loop is below supported geometric precision.");
			}
			FHPEIBHNCNJ = num * 0.5;
			DFADCJIPDON = dFADCJIPDON;
		}

		public bool IFJABGMAMOB(double MDLJCPCEJCM, double JNMGEKPDOCF)
		{
			if (!DFADCJIPDON.IFJABGMAMOB(MDLJCPCEJCM, JNMGEKPDOCF))
			{
				return false;
			}
			int num = 0;
			CBGPACILIOH[] bHAMKEMOGPE = BHAMKEMOGPE;
			foreach (CBGPACILIOH cBGPACILIOH in bHAMKEMOGPE)
			{
				num += cBGPACILIOH.HIDOPCJCDLH(MDLJCPCEJCM, JNMGEKPDOCF);
			}
			return num != 0;
		}
	}

	internal sealed class OONICELIMIC
	{
		public readonly ONKHONDJKDB GCDPFPAPGKE;

		public readonly ONKHONDJKDB[] HGDEDGMPPGC;

		public OONICELIMIC(ONKHONDJKDB GCDPFPAPGKE, ONKHONDJKDB[] HGDEDGMPPGC)
		{
			this.GCDPFPAPGKE = GCDPFPAPGKE;
			this.HGDEDGMPPGC = HGDEDGMPPGC;
		}

		public bool IFJABGMAMOB(double MDLJCPCEJCM, double JNMGEKPDOCF)
		{
			if (!GCDPFPAPGKE.IFJABGMAMOB(MDLJCPCEJCM, JNMGEKPDOCF))
			{
				return false;
			}
			ONKHONDJKDB[] hGDEDGMPPGC = HGDEDGMPPGC;
			for (int i = 0; i < hGDEDGMPPGC.Length; i++)
			{
				if (hGDEDGMPPGC[i].IFJABGMAMOB(MDLJCPCEJCM, JNMGEKPDOCF))
				{
					return false;
				}
			}
			return true;
		}
	}

	private struct DDCFFFMJAPN
	{
		public double DHGMFPJDFNG;

		public CELNEHJGCNI CFGCMFJLFID;
	}

	private sealed class MBDBPMELIEB
	{
		public HGBAFIJPFMB LJCDACMECBD;

		public readonly List<DDCFFFMJAPN> OEJGAILBJDG = new List<DDCFFFMJAPN>();
	}

	private sealed class MOMOMLKGOFE
	{
		public CBGPACILIOH OCMBBOHMIPN;

		public readonly List<DDCFFFMJAPN> OEJGAILBJDG = new List<DDCFFFMJAPN>();
	}

	private struct OEHIIKBICHA : IEquatable<OEHIIKBICHA>
	{
		public CELNEHJGCNI CONEILLICCH;

		public CELNEHJGCNI JCECOLIPJCB;

		public bool Equals(OEHIIKBICHA FAGMGGJEEDO)
		{
			if (CONEILLICCH.Equals(FAGMGGJEEDO.CONEILLICCH))
			{
				return JCECOLIPJCB.Equals(FAGMGGJEEDO.JCECOLIPJCB);
			}
			return false;
		}

		public override bool Equals(object FAGMGGJEEDO)
		{
			if (FAGMGGJEEDO is OEHIIKBICHA)
			{
				return Equals((OEHIIKBICHA)FAGMGGJEEDO);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return (CONEILLICCH.GetHashCode() * 397) ^ JCECOLIPJCB.GetHashCode();
		}
	}

	internal const double CLIPMDMICIH = Math.PI * 2.0;

	private const double FDMMGLPEOFJ = 7.105427357601002E-15;

	public static readonly GOOAOGCPNHL KCACOICILOO = new GOOAOGCPNHL(new OONICELIMIC[0]);

	public readonly OONICELIMIC[] ILMGCCFPDEN;

	public readonly CBGPACILIOH[] BHAMKEMOGPE;

	public readonly MGEFAPIEFOM DFADCJIPDON;

	public bool ACICCCDGLIF => ILMGCCFPDEN.Length == 0;

	public static GOOAOGCPNHL CJLLBBJILPI(GOOAOGCPNHL MDANKFBCFDK, GOOAOGCPNHL KOKKONFAHHP, ANHBHIAOMMH GLCCCIMHHDB)
	{
		if (MDANKFBCFDK.ACICCCDGLIF || KOKKONFAHHP.ACICCCDGLIF || !MDANKFBCFDK.DFADCJIPDON.FDKPODBCEFD(KOKKONFAHHP.DFADCJIPDON))
		{
			return MDANKFBCFDK;
		}
		CBGPACILIOH[] array = HCOMCMLAKIM(new GOOAOGCPNHL[2] { MDANKFBCFDK, KOKKONFAHHP }, HPNBPNACLNB: true, null, GLCCCIMHHDB);
		if (array.Length == 0)
		{
			return KCACOICILOO;
		}
		return GKNKHMENOEP(array, GLCCCIMHHDB);
	}

	private static GOOAOGCPNHL GKNKHMENOEP(CBGPACILIOH[] PMMLMFADNNA, ANHBHIAOMMH GLCCCIMHHDB)
	{
		bool[] array = new bool[PMMLMFADNNA.Length];
		List<ONKHONDJKDB> list = new List<ONKHONDJKDB>();
		List<ONKHONDJKDB> list2 = new List<ONKHONDJKDB>();
		for (int i = 0; i < PMMLMFADNNA.Length; i++)
		{
			if (array[i])
			{
				continue;
			}
			List<CBGPACILIOH> list3 = new List<CBGPACILIOH>();
			int num = i;
			while (true)
			{
				if (array[num])
				{
					throw new InvalidOperationException("Effective region boundary is not a closed contour.");
				}
				array[num] = true;
				CBGPACILIOH cBGPACILIOH = PMMLMFADNNA[num];
				list3.Add(cBGPACILIOH);
				if (cBGPACILIOH.JCECOLIPJCB == PMMLMFADNNA[i].CONEILLICCH)
				{
					break;
				}
				int num2 = -1;
				double num3 = double.PositiveInfinity;
				double num4 = cBGPACILIOH.GHEKNOPCJOB + Math.PI;
				for (int j = 0; j < PMMLMFADNNA.Length; j++)
				{
					GLCCCIMHHDB.PCNIAOLNFKG();
					CBGPACILIOH cBGPACILIOH2 = PMMLMFADNNA[j];
					if (!array[j] && cBGPACILIOH2.CONEILLICCH == cBGPACILIOH.JCECOLIPJCB)
					{
						if (JPNBBPDAILA(cBGPACILIOH, cBGPACILIOH2))
						{
							num2 = j;
							break;
						}
						double num5 = cBGPACILIOH2.FONCCCCJNHI;
						double num6 = BDOIKGFFFLP(num4 - num5);
						if (num6 < num3)
						{
							num3 = num6;
							num2 = j;
						}
					}
				}
				if (num2 < 0)
				{
					throw new InvalidOperationException("Effective region boundary endpoint has no continuation.");
				}
				num = num2;
			}
			EAIMIEJHALE(list3);
			ONKHONDJKDB oNKHONDJKDB = new ONKHONDJKDB(list3.ToArray());
			if (oNKHONDJKDB.FHPEIBHNCNJ > 0.0)
			{
				list.Add(oNKHONDJKDB);
			}
			else
			{
				list2.Add(oNKHONDJKDB);
			}
		}
		List<ONKHONDJKDB>[] array2 = new List<ONKHONDJKDB>[list.Count];
		for (int k = 0; k < array2.Length; k++)
		{
			array2[k] = new List<ONKHONDJKDB>();
		}
		foreach (ONKHONDJKDB item in list2)
		{
			int num7 = -1;
			double num8 = double.PositiveInfinity;
			CBGPACILIOH[] bHAMKEMOGPE = item.BHAMKEMOGPE;
			for (int l = 0; l < bHAMKEMOGPE.Length; l++)
			{
				CELNEHJGCNI cELNEHJGCNI = bHAMKEMOGPE[l].FFGLHACAEEK;
				for (int m = 0; m < list.Count; m++)
				{
					GLCCCIMHHDB.PCNIAOLNFKG(list.get_Item(m).BHAMKEMOGPE.Length);
					if (list.get_Item(m).FHPEIBHNCNJ < num8 && list.get_Item(m).IFJABGMAMOB(cELNEHJGCNI.MDLJCPCEJCM, cELNEHJGCNI.JNMGEKPDOCF))
					{
						num7 = m;
						num8 = list.get_Item(m).FHPEIBHNCNJ;
					}
				}
				if (num7 >= 0)
				{
					break;
				}
			}
			if (num7 < 0)
			{
				throw new InvalidOperationException("Effective region hole has no enclosing outer contour.");
			}
			array2[num7].Add(item);
		}
		OONICELIMIC[] array3 = new OONICELIMIC[list.Count];
		for (int n = 0; n < array3.Length; n++)
		{
			array3[n] = new OONICELIMIC(list.get_Item(n), array2[n].ToArray());
		}
		if (array3.Length != 0)
		{
			return new GOOAOGCPNHL(array3);
		}
		return KCACOICILOO;
	}

	private static void BGDHFLCBINH(MOMOMLKGOFE OIAPNLFMIFI, MGEFAPIEFOM NHEBPMLMIGG, List<CELNEHJGCNI> JDEPPHKMMHG, ANHBHIAOMMH GLCCCIMHHDB)
	{
		CBGPACILIOH oCMBBOHMIPN = OIAPNLFMIFI.OCMBBOHMIPN;
		double num = oCMBBOHMIPN.JCECOLIPJCB.MDLJCPCEJCM - oCMBBOHMIPN.CONEILLICCH.MDLJCPCEJCM;
		double num2 = oCMBBOHMIPN.JCECOLIPJCB.JNMGEKPDOCF - oCMBBOHMIPN.CONEILLICCH.JNMGEKPDOCF;
		for (int i = 0; i < 4; i++)
		{
			double num3 = ((i < 2) ? num : num2);
			if (num3 != 0.0)
			{
				double num4 = (i switch
				{
					2 => NHEBPMLMIGG.GBOCHNIMIFF, 
					1 => NHEBPMLMIGG.IPECNGCHNGO, 
					0 => NHEBPMLMIGG.AONBOMAEOHM, 
					_ => NHEBPMLMIGG.KNANNLAAHBJ, 
				} - ((i < 2) ? oCMBBOHMIPN.CONEILLICCH.MDLJCPCEJCM : oCMBBOHMIPN.CONEILLICCH.JNMGEKPDOCF)) / num3;
				if (num4 > 0.0 && num4 < 1.0)
				{
					NHNGHKHMLBJ(OIAPNLFMIFI, new CELNEHJGCNI(oCMBBOHMIPN.CONEILLICCH.MDLJCPCEJCM + num * num4, oCMBBOHMIPN.CONEILLICCH.JNMGEKPDOCF + num2 * num4), JDEPPHKMMHG, GLCCCIMHHDB);
				}
			}
		}
	}

	private GOOAOGCPNHL(OONICELIMIC[] ILMGCCFPDEN)
	{
		this.ILMGCCFPDEN = ILMGCCFPDEN;
		List<CBGPACILIOH> list = new List<CBGPACILIOH>();
		MGEFAPIEFOM dFADCJIPDON = MGEFAPIEFOM.KCACOICILOO;
		foreach (OONICELIMIC oONICELIMIC in ILMGCCFPDEN)
		{
			list.AddRange(oONICELIMIC.GCDPFPAPGKE.BHAMKEMOGPE);
			ONKHONDJKDB[] hGDEDGMPPGC = oONICELIMIC.HGDEDGMPPGC;
			foreach (ONKHONDJKDB oNKHONDJKDB in hGDEDGMPPGC)
			{
				list.AddRange(oNKHONDJKDB.BHAMKEMOGPE);
			}
			dFADCJIPDON.PJPDJEEDDJD(oONICELIMIC.GCDPFPAPGKE.DFADCJIPDON.AONBOMAEOHM, oONICELIMIC.GCDPFPAPGKE.DFADCJIPDON.GBOCHNIMIFF);
			dFADCJIPDON.PJPDJEEDDJD(oONICELIMIC.GCDPFPAPGKE.DFADCJIPDON.IPECNGCHNGO, oONICELIMIC.GCDPFPAPGKE.DFADCJIPDON.KNANNLAAHBJ);
		}
		if (list.Count > 4096)
		{
			throw new InvalidOperationException("Effective region exceeds the 4096 boundary primitive budget.");
		}
		BHAMKEMOGPE = list.ToArray();
		DFADCJIPDON = dFADCJIPDON;
	}

	internal bool HBBLHPJICAE(GroundAlignedGridCircleData NJLELAOLJLP)
	{
		if (BHAMKEMOGPE.Length == 1 && !BHAMKEMOGPE[0].FAJNEFJMMPF && BHAMKEMOGPE[0].GHHBJEEFPKO == Math.PI * 2.0 && BHAMKEMOGPE[0].LJCDACMECBD.MDLJCPCEJCM == (double)NJLELAOLJLP.center.x && BHAMKEMOGPE[0].LJCDACMECBD.JNMGEKPDOCF == (double)NJLELAOLJLP.center.y)
		{
			return BHAMKEMOGPE[0].LJCDACMECBD.KKLLNAOJDIL == (double)NJLELAOLJLP.radius;
		}
		return false;
	}

	private static void EAIMIEJHALE(List<CBGPACILIOH> HIHEBIDDNAP)
	{
		int num = HIHEBIDDNAP.Count - 1;
		while (num >= 0 && HIHEBIDDNAP.Count > 1)
		{
			int num2 = (num + 1) % HIHEBIDDNAP.Count;
			CBGPACILIOH cBGPACILIOH = HIHEBIDDNAP.get_Item(num);
			CBGPACILIOH cBGPACILIOH2 = HIHEBIDDNAP.get_Item(num2);
			if (JPNBBPDAILA(cBGPACILIOH, cBGPACILIOH2))
			{
				if (cBGPACILIOH.FAJNEFJMMPF)
				{
					CBGPACILIOH value = new CBGPACILIOH(cBGPACILIOH.CONEILLICCH, cBGPACILIOH2.JCECOLIPJCB);
					if (num2 == 0)
					{
						HIHEBIDDNAP.set_Item(num, value);
						HIHEBIDDNAP.RemoveAt(0);
					}
					else
					{
						HIHEBIDDNAP.set_Item(num, value);
						HIHEBIDDNAP.RemoveAt(num2);
					}
				}
				else
				{
					double value2 = cBGPACILIOH.GHHBJEEFPKO + cBGPACILIOH2.GHHBJEEFPKO;
					if (Math.Abs(value2) > 6.283185307179593)
					{
						throw new InvalidOperationException("Effective region contains a repeated circular boundary.");
					}
					value2 = (double)Math.Sign(value2) * Math.Min(Math.PI * 2.0, Math.Abs(value2));
					CBGPACILIOH value3 = new CBGPACILIOH(cBGPACILIOH.LJCDACMECBD, cBGPACILIOH.CDDIJBKAPEL, value2, cBGPACILIOH.CONEILLICCH, cBGPACILIOH2.JCECOLIPJCB);
					if (num2 == 0)
					{
						HIHEBIDDNAP.set_Item(num, value3);
						HIHEBIDDNAP.RemoveAt(0);
					}
					else
					{
						HIHEBIDDNAP.set_Item(num, value3);
						HIHEBIDDNAP.RemoveAt(num2);
					}
				}
			}
			num--;
		}
	}

	private static void BGDHFLCBINH(MBDBPMELIEB OIAPNLFMIFI, MGEFAPIEFOM NHEBPMLMIGG, List<CELNEHJGCNI> JDEPPHKMMHG, ANHBHIAOMMH GLCCCIMHHDB)
	{
		HGBAFIJPFMB lJCDACMECBD = OIAPNLFMIFI.LJCDACMECBD;
		double[] array = new double[4] { NHEBPMLMIGG.AONBOMAEOHM, NHEBPMLMIGG.IPECNGCHNGO, NHEBPMLMIGG.GBOCHNIMIFF, NHEBPMLMIGG.KNANNLAAHBJ };
		for (int i = 0; i < 4; i++)
		{
			double num = array[i] - ((i < 2) ? lJCDACMECBD.MDLJCPCEJCM : lJCDACMECBD.JNMGEKPDOCF);
			if (!(Math.Abs(num) >= lJCDACMECBD.KKLLNAOJDIL))
			{
				double num2 = Math.Sqrt(Math.Max(0.0, lJCDACMECBD.KKLLNAOJDIL * lJCDACMECBD.KKLLNAOJDIL - num * num));
				NHNGHKHMLBJ(OIAPNLFMIFI, (i < 2) ? new CELNEHJGCNI(array[i], lJCDACMECBD.JNMGEKPDOCF - num2) : new CELNEHJGCNI(lJCDACMECBD.MDLJCPCEJCM - num2, array[i]), JDEPPHKMMHG, GLCCCIMHHDB);
				NHNGHKHMLBJ(OIAPNLFMIFI, (i < 2) ? new CELNEHJGCNI(array[i], lJCDACMECBD.JNMGEKPDOCF + num2) : new CELNEHJGCNI(lJCDACMECBD.MDLJCPCEJCM + num2, array[i]), JDEPPHKMMHG, GLCCCIMHHDB);
			}
		}
	}

	private static CELNEHJGCNI ELJHMJAOHAE(CELNEHJGCNI PLBJLNMMDCI, double KKLLNAOJDIL, List<CELNEHJGCNI> JDEPPHKMMHG, ANHBHIAOMMH GLCCCIMHHDB)
	{
		double num = Math.Max(1.0, Math.Max(Math.Abs(PLBJLNMMDCI.MDLJCPCEJCM), Math.Abs(PLBJLNMMDCI.JNMGEKPDOCF)) + KKLLNAOJDIL) * 7.105427357601002E-15;
		CELNEHJGCNI cELNEHJGCNI = null;
		foreach (CELNEHJGCNI item in JDEPPHKMMHG)
		{
			GLCCCIMHHDB.PCNIAOLNFKG();
			if (Math.Abs(item.MDLJCPCEJCM - PLBJLNMMDCI.MDLJCPCEJCM) <= num && Math.Abs(item.JNMGEKPDOCF - PLBJLNMMDCI.JNMGEKPDOCF) <= num)
			{
				cELNEHJGCNI = item;
				break;
			}
		}
		if (cELNEHJGCNI == null)
		{
			cELNEHJGCNI = PLBJLNMMDCI;
			JDEPPHKMMHG.Add(cELNEHJGCNI);
		}
		return cELNEHJGCNI;
	}

	public static GOOAOGCPNHL OLKBNJGGEAD(GOOAOGCPNHL MDANKFBCFDK, GOOAOGCPNHL KOKKONFAHHP, ANHBHIAOMMH GLCCCIMHHDB)
	{
		if (MDANKFBCFDK.ACICCCDGLIF || KOKKONFAHHP.ACICCCDGLIF || !MDANKFBCFDK.DFADCJIPDON.FDKPODBCEFD(KOKKONFAHHP.DFADCJIPDON))
		{
			return KCACOICILOO;
		}
		CBGPACILIOH[] array = HCOMCMLAKIM(new GOOAOGCPNHL[2] { MDANKFBCFDK, KOKKONFAHHP }, HPNBPNACLNB: false, null, GLCCCIMHHDB, IFHACAKBAGL: true);
		if (array.Length != 0)
		{
			return GKNKHMENOEP(array, GLCCCIMHHDB);
		}
		return KCACOICILOO;
	}

	public GOOAOGCPNHL MLOGMAKDOEA(MGEFAPIEFOM NHEBPMLMIGG)
	{
		List<OONICELIMIC> list = new List<OONICELIMIC>();
		OONICELIMIC[] iLMGCCFPDEN = ILMGCCFPDEN;
		foreach (OONICELIMIC oONICELIMIC in iLMGCCFPDEN)
		{
			if (oONICELIMIC.GCDPFPAPGKE.DFADCJIPDON.FDKPODBCEFD(NHEBPMLMIGG))
			{
				list.Add(oONICELIMIC);
			}
		}
		if (list.Count != ILMGCCFPDEN.Length)
		{
			if (list.Count != 0)
			{
				return new GOOAOGCPNHL(list.ToArray());
			}
			return KCACOICILOO;
		}
		return this;
	}

	internal static double BDOIKGFFFLP(double DHGMFPJDFNG)
	{
		DHGMFPJDFNG %= Math.PI * 2.0;
		if (!(DHGMFPJDFNG < 0.0))
		{
			return DHGMFPJDFNG;
		}
		return DHGMFPJDFNG + Math.PI * 2.0;
	}

	private static bool JPNBBPDAILA(CBGPACILIOH ACCGGGPIHAM, CBGPACILIOH FMDHHEJLPML)
	{
		if (ACCGGGPIHAM.FAJNEFJMMPF != FMDHHEJLPML.FAJNEFJMMPF)
		{
			return false;
		}
		if (!ACCGGGPIHAM.FAJNEFJMMPF)
		{
			if (ACCGGGPIHAM.LJCDACMECBD.Equals(FMDHHEJLPML.LJCDACMECBD))
			{
				return Math.Sign(ACCGGGPIHAM.GHHBJEEFPKO) == Math.Sign(FMDHHEJLPML.GHHBJEEFPKO);
			}
			return false;
		}
		double num = ACCGGGPIHAM.JCECOLIPJCB.MDLJCPCEJCM - ACCGGGPIHAM.CONEILLICCH.MDLJCPCEJCM;
		double num2 = ACCGGGPIHAM.JCECOLIPJCB.JNMGEKPDOCF - ACCGGGPIHAM.CONEILLICCH.JNMGEKPDOCF;
		double num3 = FMDHHEJLPML.JCECOLIPJCB.MDLJCPCEJCM - FMDHHEJLPML.CONEILLICCH.MDLJCPCEJCM;
		double num4 = FMDHHEJLPML.JCECOLIPJCB.JNMGEKPDOCF - FMDHHEJLPML.CONEILLICCH.JNMGEKPDOCF;
		if (num * num3 + num2 * num4 > 0.0)
		{
			return Math.Abs(num * num4 - num2 * num3) <= Math.Sqrt((num * num + num2 * num2) * (num3 * num3 + num4 * num4)) * 7.105427357601002E-15;
		}
		return false;
	}

	private static bool ENCOPHEMLJE(IList<GOOAOGCPNHL> NKJJGLOLOFM, bool HPNBPNACLNB, bool IFHACAKBAGL, HGBAFIJPFMB LJCDACMECBD, double DHGMFPJDFNG, CELNEHJGCNI PLBJLNMMDCI, bool EEEOMOKFCGD, ANHBHIAOMMH GLCCCIMHHDB)
	{
		bool flag = false;
		for (int i = 0; i < NKJJGLOLOFM.Count; i++)
		{
			bool flag2 = NKJJGLOLOFM.get_Item(i).IHLEGKOMLHP(LJCDACMECBD, DHGMFPJDFNG, PLBJLNMMDCI, EEEOMOKFCGD, GLCCCIMHHDB);
			if (IFHACAKBAGL)
			{
				if (!flag2)
				{
					return false;
				}
				flag = true;
			}
			else if (HPNBPNACLNB)
			{
				flag = ((i != 0) ? (flag & !flag2) : flag2);
				if (!flag)
				{
					return false;
				}
			}
			else if (flag2)
			{
				return true;
			}
		}
		return flag;
	}

	private bool HGNCMOANJLL(CBGPACILIOH IKEGEMHHBDA, CELNEHJGCNI PLBJLNMMDCI, bool KOFHNDINMNL, ANHBHIAOMMH GLCCCIMHHDB)
	{
		CBGPACILIOH[] bHAMKEMOGPE = BHAMKEMOGPE;
		foreach (CBGPACILIOH cBGPACILIOH in bHAMKEMOGPE)
		{
			GLCCCIMHHDB.PCNIAOLNFKG();
			if (cBGPACILIOH.IIEJCIIICGD(PLBJLNMMDCI))
			{
				if (!((cBGPACILIOH.JCECOLIPJCB.MDLJCPCEJCM - cBGPACILIOH.CONEILLICCH.MDLJCPCEJCM) * (IKEGEMHHBDA.JCECOLIPJCB.MDLJCPCEJCM - IKEGEMHHBDA.CONEILLICCH.MDLJCPCEJCM) + (cBGPACILIOH.JCECOLIPJCB.JNMGEKPDOCF - cBGPACILIOH.CONEILLICCH.JNMGEKPDOCF) * (IKEGEMHHBDA.JCECOLIPJCB.JNMGEKPDOCF - IKEGEMHHBDA.CONEILLICCH.JNMGEKPDOCF) > 0.0))
				{
					return !KOFHNDINMNL;
				}
				return KOFHNDINMNL;
			}
		}
		GLCCCIMHHDB.PCNIAOLNFKG(BHAMKEMOGPE.Length);
		return IFJABGMAMOB(PLBJLNMMDCI.MDLJCPCEJCM, PLBJLNMMDCI.JNMGEKPDOCF);
	}

	public static CBGPACILIOH[] HCOMCMLAKIM(IList<GOOAOGCPNHL> NKJJGLOLOFM, bool HPNBPNACLNB, MGEFAPIEFOM? NHEBPMLMIGG, ANHBHIAOMMH GLCCCIMHHDB, bool IFHACAKBAGL = false)
	{
		List<MBDBPMELIEB> list = new List<MBDBPMELIEB>();
		List<MOMOMLKGOFE> list2 = new List<MOMOMLKGOFE>();
		List<CELNEHJGCNI> jDEPPHKMMHG = new List<CELNEHJGCNI>();
		foreach (GOOAOGCPNHL item in NKJJGLOLOFM)
		{
			CBGPACILIOH[] bHAMKEMOGPE = item.BHAMKEMOGPE;
			foreach (CBGPACILIOH cBGPACILIOH in bHAMKEMOGPE)
			{
				GLCCCIMHHDB.PCNIAOLNFKG();
				if (NHEBPMLMIGG.HasValue && !cBGPACILIOH.DFADCJIPDON.FDKPODBCEFD(NHEBPMLMIGG.Value))
				{
					continue;
				}
				if (cBGPACILIOH.FAJNEFJMMPF)
				{
					CELNEHJGCNI cELNEHJGCNI = ELJHMJAOHAE(cBGPACILIOH.CONEILLICCH, 0.0, jDEPPHKMMHG, GLCCCIMHHDB);
					CELNEHJGCNI cELNEHJGCNI2 = ELJHMJAOHAE(cBGPACILIOH.JCECOLIPJCB, 0.0, jDEPPHKMMHG, GLCCCIMHHDB);
					if (cELNEHJGCNI == cELNEHJGCNI2)
					{
						continue;
					}
					if (LABABNBDLBA(cELNEHJGCNI, cELNEHJGCNI2) > 0)
					{
						CELNEHJGCNI cELNEHJGCNI3 = cELNEHJGCNI;
						cELNEHJGCNI = cELNEHJGCNI2;
						cELNEHJGCNI2 = cELNEHJGCNI3;
					}
					bool flag = false;
					foreach (MOMOMLKGOFE item2 in list2)
					{
						GLCCCIMHHDB.PCNIAOLNFKG();
						if (item2.OCMBBOHMIPN.CONEILLICCH == cELNEHJGCNI && item2.OCMBBOHMIPN.JCECOLIPJCB == cELNEHJGCNI2)
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						MOMOMLKGOFE mOMOMLKGOFE = new MOMOMLKGOFE
						{
							OCMBBOHMIPN = new CBGPACILIOH(cELNEHJGCNI, cELNEHJGCNI2)
						};
						mOMOMLKGOFE.OEJGAILBJDG.Add(new DDCFFFMJAPN
						{
							DHGMFPJDFNG = 0.0,
							CFGCMFJLFID = cELNEHJGCNI
						});
						mOMOMLKGOFE.OEJGAILBJDG.Add(new DDCFFFMJAPN
						{
							DHGMFPJDFNG = 1.0,
							CFGCMFJLFID = cELNEHJGCNI2
						});
						list2.Add(mOMOMLKGOFE);
					}
					continue;
				}
				MBDBPMELIEB mBDBPMELIEB = null;
				foreach (MBDBPMELIEB item3 in list)
				{
					GLCCCIMHHDB.PCNIAOLNFKG();
					if (item3.LJCDACMECBD.Equals(cBGPACILIOH.LJCDACMECBD))
					{
						mBDBPMELIEB = item3;
						break;
					}
				}
				if (mBDBPMELIEB == null)
				{
					mBDBPMELIEB = new MBDBPMELIEB
					{
						LJCDACMECBD = cBGPACILIOH.LJCDACMECBD
					};
					list.Add(mBDBPMELIEB);
					NHNGHKHMLBJ(mBDBPMELIEB, mBDBPMELIEB.LJCDACMECBD.FMGBEOFMIDM(0.0), jDEPPHKMMHG, GLCCCIMHHDB);
				}
				NHNGHKHMLBJ(mBDBPMELIEB, cBGPACILIOH.CONEILLICCH, jDEPPHKMMHG, GLCCCIMHHDB);
				NHNGHKHMLBJ(mBDBPMELIEB, cBGPACILIOH.JCECOLIPJCB, jDEPPHKMMHG, GLCCCIMHHDB);
			}
		}
		list.Sort((MBDBPMELIEB a, MBDBPMELIEB b) => FDNOCGBGPAO(a.LJCDACMECBD, b.LJCDACMECBD));
		for (int num = 0; num < list.Count; num++)
		{
			if (NHEBPMLMIGG.HasValue)
			{
				BGDHFLCBINH(list.get_Item(num), NHEBPMLMIGG.Value, jDEPPHKMMHG, GLCCCIMHHDB);
			}
			for (int num2 = num + 1; num2 < list.Count; num2++)
			{
				GLCCCIMHHDB.PCNIAOLNFKG();
				CMLABBPDDOM(list.get_Item(num), list.get_Item(num2), jDEPPHKMMHG, GLCCCIMHHDB);
			}
		}
		list2.Sort((MOMOMLKGOFE a, MOMOMLKGOFE b) =>
		{
			int num9 = LABABNBDLBA(a.OCMBBOHMIPN.CONEILLICCH, b.OCMBBOHMIPN.CONEILLICCH);
			return (num9 == 0) ? LABABNBDLBA(a.OCMBBOHMIPN.JCECOLIPJCB, b.OCMBBOHMIPN.JCECOLIPJCB) : num9;
		});
		for (int num3 = 0; num3 < list2.Count; num3++)
		{
			if (NHEBPMLMIGG.HasValue)
			{
				BGDHFLCBINH(list2.get_Item(num3), NHEBPMLMIGG.Value, jDEPPHKMMHG, GLCCCIMHHDB);
			}
			foreach (MBDBPMELIEB item4 in list)
			{
				CMLABBPDDOM(item4, list2.get_Item(num3), jDEPPHKMMHG, GLCCCIMHHDB);
			}
			for (int num4 = num3 + 1; num4 < list2.Count; num4++)
			{
				CMLABBPDDOM(list2.get_Item(num3), list2.get_Item(num4), jDEPPHKMMHG, GLCCCIMHHDB);
			}
		}
		List<CBGPACILIOH> list3 = new List<CBGPACILIOH>();
		foreach (MBDBPMELIEB item5 in list)
		{
			item5.OEJGAILBJDG.Sort((DDCFFFMJAPN a, DDCFFFMJAPN b) => a.DHGMFPJDFNG.CompareTo(b.DHGMFPJDFNG));
			for (int num5 = item5.OEJGAILBJDG.Count - 1; num5 > 0; num5--)
			{
				if (item5.OEJGAILBJDG.get_Item(num5).CFGCMFJLFID == item5.OEJGAILBJDG.get_Item(num5 - 1).CFGCMFJLFID)
				{
					item5.OEJGAILBJDG.RemoveAt(num5);
				}
				else if (item5.OEJGAILBJDG.get_Item(num5).DHGMFPJDFNG - item5.OEJGAILBJDG.get_Item(num5 - 1).DHGMFPJDFNG <= 7.105427357601002E-15)
				{
					throw new InvalidOperationException("Distinct boundary intersections are below supported angular precision.");
				}
			}
			for (int num6 = 0; num6 < item5.OEJGAILBJDG.Count; num6++)
			{
				DDCFFFMJAPN dDCFFFMJAPN = item5.OEJGAILBJDG.get_Item(num6);
				DDCFFFMJAPN dDCFFFMJAPN2 = item5.OEJGAILBJDG.get_Item((num6 + 1) % item5.OEJGAILBJDG.Count);
				double num7 = ((num6 + 1 == item5.OEJGAILBJDG.Count) ? (dDCFFFMJAPN2.DHGMFPJDFNG + Math.PI * 2.0 - dDCFFFMJAPN.DHGMFPJDFNG) : (dDCFFFMJAPN2.DHGMFPJDFNG - dDCFFFMJAPN.DHGMFPJDFNG));
				if (num7 <= 0.0)
				{
					continue;
				}
				double dHGMFPJDFNG = BDOIKGFFFLP(dDCFFFMJAPN.DHGMFPJDFNG + num7 * 0.5);
				CELNEHJGCNI cELNEHJGCNI4 = item5.LJCDACMECBD.FMGBEOFMIDM(dHGMFPJDFNG);
				if (NHEBPMLMIGG.HasValue && !NHEBPMLMIGG.Value.IFJABGMAMOB(cELNEHJGCNI4.MDLJCPCEJCM, cELNEHJGCNI4.JNMGEKPDOCF))
				{
					continue;
				}
				bool flag2 = ENCOPHEMLJE(NKJJGLOLOFM, HPNBPNACLNB, IFHACAKBAGL, item5.LJCDACMECBD, dHGMFPJDFNG, cELNEHJGCNI4, EEEOMOKFCGD: true, GLCCCIMHHDB);
				bool flag3 = ENCOPHEMLJE(NKJJGLOLOFM, HPNBPNACLNB, IFHACAKBAGL, item5.LJCDACMECBD, dHGMFPJDFNG, cELNEHJGCNI4, EEEOMOKFCGD: false, GLCCCIMHHDB);
				if (flag2 != flag3)
				{
					list3.Add(flag2 ? new CBGPACILIOH(item5.LJCDACMECBD, dDCFFFMJAPN.DHGMFPJDFNG, num7, dDCFFFMJAPN.CFGCMFJLFID, dDCFFFMJAPN2.CFGCMFJLFID) : new CBGPACILIOH(item5.LJCDACMECBD, dDCFFFMJAPN2.DHGMFPJDFNG, 0.0 - num7, dDCFFFMJAPN2.CFGCMFJLFID, dDCFFFMJAPN.CFGCMFJLFID));
					if (list3.Count > 4096)
					{
						throw new InvalidOperationException("Effective boundary exceeds the 4096 primitive budget.");
					}
				}
			}
		}
		HashSet<OEHIIKBICHA> hashSet = new HashSet<OEHIIKBICHA>();
		foreach (MOMOMLKGOFE item6 in list2)
		{
			item6.OEJGAILBJDG.Sort((DDCFFFMJAPN a, DDCFFFMJAPN b) => a.DHGMFPJDFNG.CompareTo(b.DHGMFPJDFNG));
			for (int num8 = 0; num8 + 1 < item6.OEJGAILBJDG.Count; num8++)
			{
				DDCFFFMJAPN dDCFFFMJAPN3 = item6.OEJGAILBJDG.get_Item(num8);
				DDCFFFMJAPN dDCFFFMJAPN4 = item6.OEJGAILBJDG.get_Item(num8 + 1);
				if (dDCFFFMJAPN3.CFGCMFJLFID == dDCFFFMJAPN4.CFGCMFJLFID || dDCFFFMJAPN4.DHGMFPJDFNG <= dDCFFFMJAPN3.DHGMFPJDFNG)
				{
					continue;
				}
				CBGPACILIOH cBGPACILIOH2 = new CBGPACILIOH(dDCFFFMJAPN3.CFGCMFJLFID, dDCFFFMJAPN4.CFGCMFJLFID);
				CELNEHJGCNI cELNEHJGCNI5 = cBGPACILIOH2.FFGLHACAEEK;
				if (NHEBPMLMIGG.HasValue && !NHEBPMLMIGG.Value.IFJABGMAMOB(cELNEHJGCNI5.MDLJCPCEJCM, cELNEHJGCNI5.JNMGEKPDOCF))
				{
					continue;
				}
				bool flag4 = KFCOBCCFAKE(NKJJGLOLOFM, HPNBPNACLNB, IFHACAKBAGL, cBGPACILIOH2, cELNEHJGCNI5, KOFHNDINMNL: true, GLCCCIMHHDB);
				bool flag5 = KFCOBCCFAKE(NKJJGLOLOFM, HPNBPNACLNB, IFHACAKBAGL, cBGPACILIOH2, cELNEHJGCNI5, KOFHNDINMNL: false, GLCCCIMHHDB);
				if (flag4 == flag5)
				{
					continue;
				}
				CBGPACILIOH cBGPACILIOH3 = (flag4 ? cBGPACILIOH2 : new CBGPACILIOH(dDCFFFMJAPN4.CFGCMFJLFID, dDCFFFMJAPN3.CFGCMFJLFID));
				if (hashSet.Add(new OEHIIKBICHA
				{
					CONEILLICCH = cBGPACILIOH3.CONEILLICCH,
					JCECOLIPJCB = cBGPACILIOH3.JCECOLIPJCB
				}))
				{
					list3.Add(cBGPACILIOH3);
					if (list3.Count > 4096)
					{
						throw new InvalidOperationException("Effective boundary exceeds the 4096 primitive budget.");
					}
				}
			}
		}
		return list3.ToArray();
	}

	private static void NHNGHKHMLBJ(MOMOMLKGOFE OIAPNLFMIFI, CELNEHJGCNI PLBJLNMMDCI, List<CELNEHJGCNI> JDEPPHKMMHG, ANHBHIAOMMH GLCCCIMHHDB)
	{
		CELNEHJGCNI cELNEHJGCNI = ELJHMJAOHAE(PLBJLNMMDCI, 0.0, JDEPPHKMMHG, GLCCCIMHHDB);
		if (OIAPNLFMIFI.OCMBBOHMIPN.IIEJCIIICGD(cELNEHJGCNI))
		{
			double num = OIAPNLFMIFI.OCMBBOHMIPN.JCECOLIPJCB.MDLJCPCEJCM - OIAPNLFMIFI.OCMBBOHMIPN.CONEILLICCH.MDLJCPCEJCM;
			double num2 = OIAPNLFMIFI.OCMBBOHMIPN.JCECOLIPJCB.JNMGEKPDOCF - OIAPNLFMIFI.OCMBBOHMIPN.CONEILLICCH.JNMGEKPDOCF;
			double val = ((cELNEHJGCNI.MDLJCPCEJCM - OIAPNLFMIFI.OCMBBOHMIPN.CONEILLICCH.MDLJCPCEJCM) * num + (cELNEHJGCNI.JNMGEKPDOCF - OIAPNLFMIFI.OCMBBOHMIPN.CONEILLICCH.JNMGEKPDOCF) * num2) / (num * num + num2 * num2);
			OIAPNLFMIFI.OEJGAILBJDG.Add(new DDCFFFMJAPN
			{
				DHGMFPJDFNG = Math.Max(0.0, Math.Min(1.0, val)),
				CFGCMFJLFID = cELNEHJGCNI
			});
		}
	}

	private static void LCGGCCCCAAO(MOMOMLKGOFE OIAPNLFMIFI, CELNEHJGCNI PLBJLNMMDCI)
	{
		if (OIAPNLFMIFI.OCMBBOHMIPN.IIEJCIIICGD(PLBJLNMMDCI))
		{
			double num = OIAPNLFMIFI.OCMBBOHMIPN.JCECOLIPJCB.MDLJCPCEJCM - OIAPNLFMIFI.OCMBBOHMIPN.CONEILLICCH.MDLJCPCEJCM;
			double num2 = OIAPNLFMIFI.OCMBBOHMIPN.JCECOLIPJCB.JNMGEKPDOCF - OIAPNLFMIFI.OCMBBOHMIPN.CONEILLICCH.JNMGEKPDOCF;
			double num3 = ((PLBJLNMMDCI.MDLJCPCEJCM - OIAPNLFMIFI.OCMBBOHMIPN.CONEILLICCH.MDLJCPCEJCM) * num + (PLBJLNMMDCI.JNMGEKPDOCF - OIAPNLFMIFI.OCMBBOHMIPN.CONEILLICCH.JNMGEKPDOCF) * num2) / (num * num + num2 * num2);
			if (num3 > 0.0 && num3 < 1.0)
			{
				OIAPNLFMIFI.OEJGAILBJDG.Add(new DDCFFFMJAPN
				{
					DHGMFPJDFNG = num3,
					CFGCMFJLFID = PLBJLNMMDCI
				});
			}
		}
	}

	public static GOOAOGCPNHL BFEEFPNKBJO(IList<CELNEHJGCNI[]> CAALLGOCCBH, ANHBHIAOMMH GLCCCIMHHDB)
	{
		Dictionary<CELNEHJGCNI, CELNEHJGCNI> dictionary = new Dictionary<CELNEHJGCNI, CELNEHJGCNI>();
		Dictionary<OEHIIKBICHA, CBGPACILIOH> dictionary2 = new Dictionary<OEHIIKBICHA, CBGPACILIOH>();
		foreach (CELNEHJGCNI[] item in CAALLGOCCBH)
		{
			if (item.Length < 3)
			{
				continue;
			}
			for (int i = 0; i < item.Length; i++)
			{
				GLCCCIMHHDB.PCNIAOLNFKG();
				CELNEHJGCNI cELNEHJGCNI = item[i];
				CELNEHJGCNI cELNEHJGCNI2 = item[(i + 1) % item.Length];
				if (!cELNEHJGCNI.Equals(cELNEHJGCNI2))
				{
					if (dictionary.TryGetValue(cELNEHJGCNI, out var value))
					{
						cELNEHJGCNI = value;
					}
					else
					{
						dictionary.Add(cELNEHJGCNI, cELNEHJGCNI);
					}
					if (dictionary.TryGetValue(cELNEHJGCNI2, out value))
					{
						cELNEHJGCNI2 = value;
					}
					else
					{
						dictionary.Add(cELNEHJGCNI2, cELNEHJGCNI2);
					}
					OEHIIKBICHA key = new OEHIIKBICHA
					{
						CONEILLICCH = cELNEHJGCNI2,
						JCECOLIPJCB = cELNEHJGCNI
					};
					if (!dictionary2.Remove(key))
					{
						dictionary2.set_Item(new OEHIIKBICHA
						{
							CONEILLICCH = cELNEHJGCNI,
							JCECOLIPJCB = cELNEHJGCNI2
						}, new CBGPACILIOH(cELNEHJGCNI, cELNEHJGCNI2));
					}
					if (dictionary2.Count > 16384)
					{
						throw new InvalidOperationException("Projection patch boundary exceeds its temporary primitive budget.");
					}
				}
			}
		}
		List<CBGPACILIOH> list = new List<CBGPACILIOH>(dictionary2.Values);
		List<MOMOMLKGOFE> list2 = new List<MOMOMLKGOFE>();
		foreach (CBGPACILIOH item2 in list)
		{
			MOMOMLKGOFE mOMOMLKGOFE = new MOMOMLKGOFE
			{
				OCMBBOHMIPN = item2
			};
			mOMOMLKGOFE.OEJGAILBJDG.Add(new DDCFFFMJAPN
			{
				DHGMFPJDFNG = 0.0,
				CFGCMFJLFID = item2.CONEILLICCH
			});
			mOMOMLKGOFE.OEJGAILBJDG.Add(new DDCFFFMJAPN
			{
				DHGMFPJDFNG = 1.0,
				CFGCMFJLFID = item2.JCECOLIPJCB
			});
			list2.Add(mOMOMLKGOFE);
		}
		for (int j = 0; j < list2.Count; j++)
		{
			for (int k = j + 1; k < list2.Count; k++)
			{
				GLCCCIMHHDB.PCNIAOLNFKG();
				MOMOMLKGOFE mOMOMLKGOFE2 = list2.get_Item(j);
				MOMOMLKGOFE mOMOMLKGOFE3 = list2.get_Item(k);
				if (mOMOMLKGOFE2.OCMBBOHMIPN.DFADCJIPDON.FDKPODBCEFD(mOMOMLKGOFE3.OCMBBOHMIPN.DFADCJIPDON))
				{
					LCGGCCCCAAO(mOMOMLKGOFE2, mOMOMLKGOFE3.OCMBBOHMIPN.CONEILLICCH);
					LCGGCCCCAAO(mOMOMLKGOFE2, mOMOMLKGOFE3.OCMBBOHMIPN.JCECOLIPJCB);
					LCGGCCCCAAO(mOMOMLKGOFE3, mOMOMLKGOFE2.OCMBBOHMIPN.CONEILLICCH);
					LCGGCCCCAAO(mOMOMLKGOFE3, mOMOMLKGOFE2.OCMBBOHMIPN.JCECOLIPJCB);
				}
			}
		}
		dictionary2.Clear();
		foreach (MOMOMLKGOFE item3 in list2)
		{
			item3.OEJGAILBJDG.Sort((DDCFFFMJAPN a, DDCFFFMJAPN b) => a.DHGMFPJDFNG.CompareTo(b.DHGMFPJDFNG));
			for (int num = 0; num + 1 < item3.OEJGAILBJDG.Count; num++)
			{
				GLCCCIMHHDB.PCNIAOLNFKG();
				CELNEHJGCNI cFGCMFJLFID = item3.OEJGAILBJDG.get_Item(num).CFGCMFJLFID;
				CELNEHJGCNI cFGCMFJLFID2 = item3.OEJGAILBJDG.get_Item(num + 1).CFGCMFJLFID;
				if (!cFGCMFJLFID.Equals(cFGCMFJLFID2) && !dictionary2.Remove(new OEHIIKBICHA
				{
					CONEILLICCH = cFGCMFJLFID2,
					JCECOLIPJCB = cFGCMFJLFID
				}))
				{
					dictionary2.set_Item(new OEHIIKBICHA
					{
						CONEILLICCH = cFGCMFJLFID,
						JCECOLIPJCB = cFGCMFJLFID2
					}, new CBGPACILIOH(cFGCMFJLFID, cFGCMFJLFID2));
				}
			}
		}
		if (dictionary2.Count == 0)
		{
			return KCACOICILOO;
		}
		List<CBGPACILIOH> list3 = new List<CBGPACILIOH>(dictionary2.Values);
		list3.Sort((CBGPACILIOH a, CBGPACILIOH b) =>
		{
			int num2 = LABABNBDLBA(a.CONEILLICCH, b.CONEILLICCH);
			return (num2 == 0) ? LABABNBDLBA(a.JCECOLIPJCB, b.JCECOLIPJCB) : num2;
		});
		return GKNKHMENOEP(list3.ToArray(), GLCCCIMHHDB);
	}

	private static void NHNGHKHMLBJ(MBDBPMELIEB OIAPNLFMIFI, CELNEHJGCNI PLBJLNMMDCI, List<CELNEHJGCNI> JDEPPHKMMHG, ANHBHIAOMMH GLCCCIMHHDB)
	{
		CELNEHJGCNI cELNEHJGCNI = ELJHMJAOHAE(PLBJLNMMDCI, OIAPNLFMIFI.LJCDACMECBD.KKLLNAOJDIL, JDEPPHKMMHG, GLCCCIMHHDB);
		double dHGMFPJDFNG = OIAPNLFMIFI.LJCDACMECBD.IONGNCKDGBP(cELNEHJGCNI);
		OIAPNLFMIFI.OEJGAILBJDG.Add(new DDCFFFMJAPN
		{
			DHGMFPJDFNG = dHGMFPJDFNG,
			CFGCMFJLFID = cELNEHJGCNI
		});
	}

	private bool IHLEGKOMLHP(HGBAFIJPFMB LJCDACMECBD, double DHGMFPJDFNG, CELNEHJGCNI PLBJLNMMDCI, bool EEEOMOKFCGD, ANHBHIAOMMH GLCCCIMHHDB)
	{
		CBGPACILIOH[] bHAMKEMOGPE = BHAMKEMOGPE;
		foreach (CBGPACILIOH cBGPACILIOH in bHAMKEMOGPE)
		{
			GLCCCIMHHDB.PCNIAOLNFKG();
			if (!cBGPACILIOH.FAJNEFJMMPF && cBGPACILIOH.LJCDACMECBD.Equals(LJCDACMECBD) && cBGPACILIOH.ACPPPCLNIDM(DHGMFPJDFNG))
			{
				if (!(cBGPACILIOH.GHHBJEEFPKO > 0.0))
				{
					return !EEEOMOKFCGD;
				}
				return EEEOMOKFCGD;
			}
		}
		GLCCCIMHHDB.PCNIAOLNFKG(BHAMKEMOGPE.Length);
		return IFJABGMAMOB(PLBJLNMMDCI.MDLJCPCEJCM, PLBJLNMMDCI.JNMGEKPDOCF);
	}

	public bool IFJABGMAMOB(double MDLJCPCEJCM, double JNMGEKPDOCF)
	{
		OONICELIMIC[] iLMGCCFPDEN = ILMGCCFPDEN;
		for (int i = 0; i < iLMGCCFPDEN.Length; i++)
		{
			if (iLMGCCFPDEN[i].IFJABGMAMOB(MDLJCPCEJCM, JNMGEKPDOCF))
			{
				return true;
			}
		}
		return false;
	}

	private static void CMLABBPDDOM(MBDBPMELIEB MDANKFBCFDK, MBDBPMELIEB KOKKONFAHHP, List<CELNEHJGCNI> JDEPPHKMMHG, ANHBHIAOMMH GLCCCIMHHDB)
	{
		HGBAFIJPFMB lJCDACMECBD = MDANKFBCFDK.LJCDACMECBD;
		HGBAFIJPFMB lJCDACMECBD2 = KOKKONFAHHP.LJCDACMECBD;
		double num = lJCDACMECBD2.MDLJCPCEJCM - lJCDACMECBD.MDLJCPCEJCM;
		double num2 = lJCDACMECBD2.JNMGEKPDOCF - lJCDACMECBD.JNMGEKPDOCF;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 == 0.0 || num3 > lJCDACMECBD.KKLLNAOJDIL + lJCDACMECBD2.KKLLNAOJDIL || num3 < Math.Abs(lJCDACMECBD.KKLLNAOJDIL - lJCDACMECBD2.KKLLNAOJDIL))
		{
			return;
		}
		double num4 = (lJCDACMECBD.KKLLNAOJDIL * lJCDACMECBD.KKLLNAOJDIL - lJCDACMECBD2.KKLLNAOJDIL * lJCDACMECBD2.KKLLNAOJDIL + num3 * num3) / (2.0 * num3);
		double num5 = lJCDACMECBD.MDLJCPCEJCM + num * num4 / num3;
		double num6 = lJCDACMECBD.JNMGEKPDOCF + num2 * num4 / num3;
		if (num3 == lJCDACMECBD.KKLLNAOJDIL + lJCDACMECBD2.KKLLNAOJDIL || num3 == Math.Abs(lJCDACMECBD.KKLLNAOJDIL - lJCDACMECBD2.KKLLNAOJDIL))
		{
			CELNEHJGCNI pLBJLNMMDCI = new CELNEHJGCNI(num5, num6);
			NHNGHKHMLBJ(MDANKFBCFDK, pLBJLNMMDCI, JDEPPHKMMHG, GLCCCIMHHDB);
			NHNGHKHMLBJ(KOKKONFAHHP, pLBJLNMMDCI, JDEPPHKMMHG, GLCCCIMHHDB);
			return;
		}
		double num7 = Math.Sqrt(Math.Max(0.0, (lJCDACMECBD.KKLLNAOJDIL - num4) * (lJCDACMECBD.KKLLNAOJDIL + num4)));
		double num8 = Math.Max(1.0, Math.Max(Math.Abs(lJCDACMECBD.MDLJCPCEJCM), Math.Abs(lJCDACMECBD.JNMGEKPDOCF)) + lJCDACMECBD.KKLLNAOJDIL + lJCDACMECBD2.KKLLNAOJDIL);
		if (num7 <= num8 * 7.105427357601002E-15)
		{
			throw new InvalidOperationException("Circle intersection is below supported geometric precision.");
		}
		CELNEHJGCNI pLBJLNMMDCI2 = new CELNEHJGCNI(num5 - num2 * num7 / num3, num6 + num * num7 / num3);
		CELNEHJGCNI pLBJLNMMDCI3 = new CELNEHJGCNI(num5 + num2 * num7 / num3, num6 - num * num7 / num3);
		NHNGHKHMLBJ(MDANKFBCFDK, pLBJLNMMDCI2, JDEPPHKMMHG, GLCCCIMHHDB);
		NHNGHKHMLBJ(KOKKONFAHHP, pLBJLNMMDCI2, JDEPPHKMMHG, GLCCCIMHHDB);
		NHNGHKHMLBJ(MDANKFBCFDK, pLBJLNMMDCI3, JDEPPHKMMHG, GLCCCIMHHDB);
		NHNGHKHMLBJ(KOKKONFAHHP, pLBJLNMMDCI3, JDEPPHKMMHG, GLCCCIMHHDB);
	}

	private static void CMLABBPDDOM(MOMOMLKGOFE ACCGGGPIHAM, MOMOMLKGOFE FMDHHEJLPML, List<CELNEHJGCNI> JDEPPHKMMHG, ANHBHIAOMMH GLCCCIMHHDB)
	{
		GLCCCIMHHDB.PCNIAOLNFKG();
		double num = ACCGGGPIHAM.OCMBBOHMIPN.JCECOLIPJCB.MDLJCPCEJCM - ACCGGGPIHAM.OCMBBOHMIPN.CONEILLICCH.MDLJCPCEJCM;
		double num2 = ACCGGGPIHAM.OCMBBOHMIPN.JCECOLIPJCB.JNMGEKPDOCF - ACCGGGPIHAM.OCMBBOHMIPN.CONEILLICCH.JNMGEKPDOCF;
		double num3 = FMDHHEJLPML.OCMBBOHMIPN.JCECOLIPJCB.MDLJCPCEJCM - FMDHHEJLPML.OCMBBOHMIPN.CONEILLICCH.MDLJCPCEJCM;
		double num4 = FMDHHEJLPML.OCMBBOHMIPN.JCECOLIPJCB.JNMGEKPDOCF - FMDHHEJLPML.OCMBBOHMIPN.CONEILLICCH.JNMGEKPDOCF;
		double num5 = FMDHHEJLPML.OCMBBOHMIPN.CONEILLICCH.MDLJCPCEJCM - ACCGGGPIHAM.OCMBBOHMIPN.CONEILLICCH.MDLJCPCEJCM;
		double num6 = FMDHHEJLPML.OCMBBOHMIPN.CONEILLICCH.JNMGEKPDOCF - ACCGGGPIHAM.OCMBBOHMIPN.CONEILLICCH.JNMGEKPDOCF;
		double num7 = num * num4 - num2 * num3;
		double num8 = Math.Sqrt((num * num + num2 * num2) * (num3 * num3 + num4 * num4)) * 7.105427357601002E-15;
		if (Math.Abs(num7) <= num8)
		{
			NHNGHKHMLBJ(ACCGGGPIHAM, FMDHHEJLPML.OCMBBOHMIPN.CONEILLICCH, JDEPPHKMMHG, GLCCCIMHHDB);
			NHNGHKHMLBJ(ACCGGGPIHAM, FMDHHEJLPML.OCMBBOHMIPN.JCECOLIPJCB, JDEPPHKMMHG, GLCCCIMHHDB);
			NHNGHKHMLBJ(FMDHHEJLPML, ACCGGGPIHAM.OCMBBOHMIPN.CONEILLICCH, JDEPPHKMMHG, GLCCCIMHHDB);
			NHNGHKHMLBJ(FMDHHEJLPML, ACCGGGPIHAM.OCMBBOHMIPN.JCECOLIPJCB, JDEPPHKMMHG, GLCCCIMHHDB);
			return;
		}
		double num9 = (num5 * num4 - num6 * num3) / num7;
		double num10 = (num5 * num2 - num6 * num) / num7;
		if (!(num9 < 0.0) && !(num9 > 1.0) && !(num10 < 0.0) && !(num10 > 1.0))
		{
			CELNEHJGCNI pLBJLNMMDCI = new CELNEHJGCNI(ACCGGGPIHAM.OCMBBOHMIPN.CONEILLICCH.MDLJCPCEJCM + num * num9, ACCGGGPIHAM.OCMBBOHMIPN.CONEILLICCH.JNMGEKPDOCF + num2 * num9);
			NHNGHKHMLBJ(ACCGGGPIHAM, pLBJLNMMDCI, JDEPPHKMMHG, GLCCCIMHHDB);
			NHNGHKHMLBJ(FMDHHEJLPML, pLBJLNMMDCI, JDEPPHKMMHG, GLCCCIMHHDB);
		}
	}

	private static void CMLABBPDDOM(MBDBPMELIEB LJCDACMECBD, MOMOMLKGOFE ODKPJDPIGOE, List<CELNEHJGCNI> JDEPPHKMMHG, ANHBHIAOMMH GLCCCIMHHDB)
	{
		GLCCCIMHHDB.PCNIAOLNFKG();
		CBGPACILIOH oCMBBOHMIPN = ODKPJDPIGOE.OCMBBOHMIPN;
		double num = oCMBBOHMIPN.JCECOLIPJCB.MDLJCPCEJCM - oCMBBOHMIPN.CONEILLICCH.MDLJCPCEJCM;
		double num2 = oCMBBOHMIPN.JCECOLIPJCB.JNMGEKPDOCF - oCMBBOHMIPN.CONEILLICCH.JNMGEKPDOCF;
		double num3 = num * num + num2 * num2;
		double num4 = LJCDACMECBD.LJCDACMECBD.MDLJCPCEJCM - oCMBBOHMIPN.CONEILLICCH.MDLJCPCEJCM;
		double num5 = LJCDACMECBD.LJCDACMECBD.JNMGEKPDOCF - oCMBBOHMIPN.CONEILLICCH.JNMGEKPDOCF;
		double num6 = (num4 * num + num5 * num2) / num3;
		double num7 = num4 * num2 - num5 * num;
		double num8 = LJCDACMECBD.LJCDACMECBD.KKLLNAOJDIL * LJCDACMECBD.LJCDACMECBD.KKLLNAOJDIL - num7 * num7 / num3;
		if (num8 < 0.0)
		{
			return;
		}
		double num9 = Math.Sqrt(num8 / num3);
		for (int i = 0; i < ((num9 == 0.0) ? 1 : 2); i++)
		{
			double num10 = num6 + ((i == 0) ? (0.0 - num9) : num9);
			if (!(num10 < 0.0) && !(num10 > 1.0))
			{
				CELNEHJGCNI pLBJLNMMDCI = new CELNEHJGCNI(oCMBBOHMIPN.CONEILLICCH.MDLJCPCEJCM + num10 * num, oCMBBOHMIPN.CONEILLICCH.JNMGEKPDOCF + num10 * num2);
				NHNGHKHMLBJ(LJCDACMECBD, pLBJLNMMDCI, JDEPPHKMMHG, GLCCCIMHHDB);
				NHNGHKHMLBJ(ODKPJDPIGOE, pLBJLNMMDCI, JDEPPHKMMHG, GLCCCIMHHDB);
			}
		}
	}

	private static bool KFCOBCCFAKE(IList<GOOAOGCPNHL> NKJJGLOLOFM, bool HPNBPNACLNB, bool IFHACAKBAGL, CBGPACILIOH IKEGEMHHBDA, CELNEHJGCNI PLBJLNMMDCI, bool KOFHNDINMNL, ANHBHIAOMMH GLCCCIMHHDB)
	{
		bool flag = false;
		for (int i = 0; i < NKJJGLOLOFM.Count; i++)
		{
			bool flag2 = NKJJGLOLOFM.get_Item(i).HGNCMOANJLL(IKEGEMHHBDA, PLBJLNMMDCI, KOFHNDINMNL, GLCCCIMHHDB);
			if (IFHACAKBAGL)
			{
				if (!flag2)
				{
					return false;
				}
				flag = true;
			}
			else if (HPNBPNACLNB)
			{
				flag = ((i != 0) ? (flag & !flag2) : flag2);
				if (!flag)
				{
					return false;
				}
			}
			else if (flag2)
			{
				return true;
			}
		}
		return flag;
	}

	private static int FDNOCGBGPAO(HGBAFIJPFMB ACCGGGPIHAM, HGBAFIJPFMB FMDHHEJLPML)
	{
		int num = ACCGGGPIHAM.MDLJCPCEJCM.CompareTo(FMDHHEJLPML.MDLJCPCEJCM);
		if (num != 0)
		{
			return num;
		}
		num = ACCGGGPIHAM.JNMGEKPDOCF.CompareTo(FMDHHEJLPML.JNMGEKPDOCF);
		if (num == 0)
		{
			return ACCGGGPIHAM.KKLLNAOJDIL.CompareTo(FMDHHEJLPML.KKLLNAOJDIL);
		}
		return num;
	}

	private static int LABABNBDLBA(CELNEHJGCNI ACCGGGPIHAM, CELNEHJGCNI FMDHHEJLPML)
	{
		int num = ACCGGGPIHAM.MDLJCPCEJCM.CompareTo(FMDHHEJLPML.MDLJCPCEJCM);
		if (num == 0)
		{
			return ACCGGGPIHAM.JNMGEKPDOCF.CompareTo(FMDHHEJLPML.JNMGEKPDOCF);
		}
		return num;
	}

	public static GOOAOGCPNHL KJGKNNEDDOD(GroundAlignedGridCircleData NJLELAOLJLP)
	{
		HGBAFIJPFMB lJCDACMECBD = new HGBAFIJPFMB(NJLELAOLJLP.center, NJLELAOLJLP.radius);
		double num = Math.Max(1.0, Math.Max(Math.Abs(lJCDACMECBD.MDLJCPCEJCM), Math.Abs(lJCDACMECBD.JNMGEKPDOCF)) + lJCDACMECBD.KKLLNAOJDIL);
		if (lJCDACMECBD.KKLLNAOJDIL <= num * 7.105427357601002E-15)
		{
			throw new InvalidOperationException("Circle radius is below supported world-coordinate precision.");
		}
		CELNEHJGCNI cELNEHJGCNI = lJCDACMECBD.FMGBEOFMIDM(0.0);
		ONKHONDJKDB gCDPFPAPGKE = new ONKHONDJKDB(new CBGPACILIOH[1]
		{
			new CBGPACILIOH(lJCDACMECBD, 0.0, Math.PI * 2.0, cELNEHJGCNI, cELNEHJGCNI)
		});
		return new GOOAOGCPNHL(new OONICELIMIC[1]
		{
			new OONICELIMIC(gCDPFPAPGKE, new ONKHONDJKDB[0])
		});
	}
}
