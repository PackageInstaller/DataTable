using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BJAGCONLNCK
{
	public class MAFAOPGNFDC : MKDNIIHBJJO
	{
		public override bool CGMHIKNOBGK()
		{
			return true;
		}

		public override bool IEDJIMJOEHG()
		{
			PIFPDLFAIHL dataById = LKPKEOCIFAI.AIJEAGOAKEF.GetDataById(OIAPNLFMIFI.LPPNHNIELOA);
			if (dataById != null)
			{
				return dataById.JECGNLBOHDK.Count > 0;
			}
			return false;
		}

		public override void CFICCADAICH()
		{
			PIFPDLFAIHL dataById = LKPKEOCIFAI.AIJEAGOAKEF.GetDataById(OIAPNLFMIFI.LPPNHNIELOA);
			if (dataById == null)
			{
				return;
			}
			LNMKPLPEMGN dataById2 = LKPKEOCIFAI.BKLMFAHACEH.GetDataById(dataById.NCOHJEOJKMJ);
			if (dataById2 != null && dataById2.NOMENHIKNNL != null)
			{
				List<MHJIIPMGNOD.KHCACHCHBKD> list = new List<MHJIIPMGNOD.KHCACHCHBKD>();
				MHJIIPMGNOD.MKKJAEMBPBB(dataById2.NOMENHIKNNL.OMLJOLDNBOE, dataById2.NOMENHIKNNL.DNKINNAGKKE, list);
				MHJIIPMGNOD.LMALPLIFEDJ(list);
				for (int i = 0; i < list.Count; i++)
				{
					MHJIIPMGNOD.KHCACHCHBKD kHCACHCHBKD = list.get_Item(i);
					new IPEAPGEGGHD(GMDMEGELNOM.EBDMDODDBMM.GHHMGPGKEBD()).PKBKGFGNFBL(kHCACHCHBKD.DLKKBCBFDIO.LNCOPPOEFLL.EFBNCCHMFCE, MHJIIPMGNOD.CBLFCCPEIII((KPNIDJECOML)kHCACHCHBKD.DLKKBCBFDIO.IHCHOJFOAAJ, kHCACHCHBKD.DNKINNAGKKE));
				}
			}
			BNCGODHBJKK bNCGODHBJKK = dataById.AEAIPJMGEFN;
			if (bNCGODHBJKK?.OMLJOLDNBOE != null && bNCGODHBJKK.OMLJOLDNBOE.Count != 0)
			{
				List<MHJIIPMGNOD.ELKIKLMPENG> list2 = new List<MHJIIPMGNOD.ELKIKLMPENG>();
				MHJIIPMGNOD.CMKJPOAHDPB(bNCGODHBJKK.OMLJOLDNBOE, bNCGODHBJKK.DNKINNAGKKE, list2);
				for (int j = 0; j < list2.Count; j++)
				{
					MHJIIPMGNOD.ELKIKLMPENG eLKIKLMPENG = list2.get_Item(j);
					string lOFOELMBDBM = ((eLKIKLMPENG.DLKKBCBFDIO.NALBOGJHKLA != null) ? eLKIKLMPENG.DLKKBCBFDIO.NALBOGJHKLA.EFBNCCHMFCE : string.Empty);
					new IPEAPGEGGHD(GMDMEGELNOM.EBDMDODDBMM.GHHMGPGKEBD()).PKBKGFGNFBL(lOFOELMBDBM, MHJIIPMGNOD.NDPFIJAONAH((OBPBFIJDEHI)eLKIKLMPENG.AHJPDMPGKDO, eLKIKLMPENG.DNKINNAGKKE));
				}
			}
		}

		public override void JDMEPMBCMDL()
		{
			PIFPDLFAIHL dataById = LKPKEOCIFAI.AIJEAGOAKEF.GetDataById(OIAPNLFMIFI.LPPNHNIELOA);
			if (dataById == null || dataById.JECGNLBOHDK.Count == 0)
			{
				return;
			}
			for (int i = 0; i < dataById.JECGNLBOHDK.Count; i++)
			{
				uint num = dataById.JECGNLBOHDK[i];
				AIDEPNELMKP dataById2 = LKPKEOCIFAI.NCGIKCIFDFP.GetDataById(num);
				if (dataById2 == null)
				{
					break;
				}
				new CBCLKFGOEII.NOEANKOHNJB(GMDMEGELNOM.CJEBHIMIEIC.GHHMGPGKEBD()).MEGBENKDIPG(dataById2.LFGKLDPELDJ.EFBNCCHMFCE);
			}
		}
	}

	public class IHFODKFDOLJ : MKDNIIHBJJO
	{
		public override bool ACEELNDDBEC()
		{
			if (OIAPNLFMIFI == null)
			{
				return false;
			}
			KNAOGKHFFAI dataById = LKPKEOCIFAI.OHNOJKDECAP.GetDataById(OIAPNLFMIFI.LPPNHNIELOA);
			if (dataById == null)
			{
				return false;
			}
			return LKPKEOCIFAI.DPENCAIPCFP.GetDataById(dataById.NLCEOGLCJCH)?.BHMNLFMPAIH ?? false;
		}

		public override void JJOMPOFPFBP()
		{
			if (OIAPNLFMIFI == null || OIAPNLFMIFI.NMKNFHAPBBA == null || ADLMBONPCGK == null)
			{
				return;
			}
			GMDMEGELNOM.HBNIHLEKCIH.EJIOKCJNFOL(JMIBAFKJDJF: false);
			GMDMEGELNOM.CAMKGILJIKB.EJIOKCJNFOL(JMIBAFKJDJF: false);
			GMDMEGELNOM.COMDCHPBOIG.EJIOKCJNFOL(JMIBAFKJDJF: false);
			GMDMEGELNOM.JJAHKHMALCL.EJIOKCJNFOL(JMIBAFKJDJF: true);
			MBOFAAMLEDF mBOFAAMLEDF = OIAPNLFMIFI.NMKNFHAPBBA;
			int num = mBOFAAMLEDF.FGJNLDPGLHB;
			int num2 = mBOFAAMLEDF.ODKBLGEPPDD;
			if (num == num2)
			{
				GMDMEGELNOM.HBNIHLEKCIH.EJIOKCJNFOL(JMIBAFKJDJF: true);
				GMDMEGELNOM.JDJAHOKBCCJ.EJIOKCJNFOL(JMIBAFKJDJF: false);
				GMDMEGELNOM.HNOGHMMENPH.text = $"({(int)Math.Floor((double)num * LKPKEOCIFAI.PBKDJDIEMAG.HOBGJMDHBEG)}/{(int)Math.Floor((double)num2 * LKPKEOCIFAI.PBKDJDIEMAG.HOBGJMDHBEG)})";
				GMDMEGELNOM.JDOKFKAHKPI.fillAmount = 0f;
				GMDMEGELNOM.DMKCAJBIPPC.fillAmount = (float)num2 / (float)ADLMBONPCGK.GFEEDLACBNG;
			}
			else
			{
				GMDMEGELNOM.JDJAHOKBCCJ.EJIOKCJNFOL(JMIBAFKJDJF: true);
				GMDMEGELNOM.PEEJJDLFHDD.EJIOKCJNFOL(JMIBAFKJDJF: true);
				GMDMEGELNOM.CAMKGILJIKB.EJIOKCJNFOL(JMIBAFKJDJF: false);
				uint num3 = MHJIIPMGNOD.HJNKFNMOLIA(OIAPNLFMIFI);
				int num4 = MHJIIPMGNOD.HOHLDNCCMCF(OIAPNLFMIFI);
				if (num4 == 0)
				{
					GMDMEGELNOM.JDJAHOKBCCJ.text = HOMJKCMHFCE.OEFJKLGKDEC(2005058);
				}
				else
				{
					GMDMEGELNOM.JDJAHOKBCCJ.text = HOMJKCMHFCE.OEFJKLGKDEC(2005013, $"<color=#d0432d>-{num4}</color>");
				}
				int num5 = num2 - (int)num3;
				GMDMEGELNOM.HNOGHMMENPH.text = $"<color=#b5b5b5>({(int)Math.Floor((double)num * LKPKEOCIFAI.PBKDJDIEMAG.HOBGJMDHBEG)}</color>/{(int)Math.Floor((double)num2 * LKPKEOCIFAI.PBKDJDIEMAG.HOBGJMDHBEG)})";
				GMDMEGELNOM.COMDCHPBOIG.EJIOKCJNFOL(JMIBAFKJDJF: true);
				GMDMEGELNOM.AEKMDMMIAKO.text = $"<color=#b5b5b5>({(int)Math.Floor((double)num5 * LKPKEOCIFAI.PBKDJDIEMAG.HOBGJMDHBEG)}</color>/{(int)Math.Floor((double)num5 * LKPKEOCIFAI.PBKDJDIEMAG.HOBGJMDHBEG)})";
				GMDMEGELNOM.FGBCBELLCAI.fillAmount = (float)num2 / (float)ADLMBONPCGK.GFEEDLACBNG;
				GMDMEGELNOM.JDOKFKAHKPI.fillAmount = (float)num2 / (float)ADLMBONPCGK.GFEEDLACBNG;
				GMDMEGELNOM.DMKCAJBIPPC.fillAmount = (float)num / (float)ADLMBONPCGK.GFEEDLACBNG;
				GMDMEGELNOM.PIFBBHACOKM.FillAmount = 1f - (float)num5 / (float)ADLMBONPCGK.GFEEDLACBNG;
			}
			MHCKECCEIAH.DCCGIKDBLPO(GMDMEGELNOM.NLGIMNPKKKE).onClick = checked((GameObject BPHHALPPCME) =>
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				//IL_000d: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ >= (/*Error near IL_0004: Stack underflow*/ & (long)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_0006: ldloca 26 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_000a: stloc 30 (out-of-bounds)*/;
				if (/*Error near IL_0010: Stack underflow*/ > /*Error near IL_000e: Stack underflow*/- (byte)/*Error near IL_000d: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0010: Read out of bounds.*/;
			});
		}

		public override void CFICCADAICH()
		{
			KNAOGKHFFAI dataById = LKPKEOCIFAI.OHNOJKDECAP.GetDataById(OIAPNLFMIFI.LPPNHNIELOA);
			if (dataById == null)
			{
				return;
			}
			MMADDGJMDOH dataById2 = LKPKEOCIFAI.CDHEJEEJLFM.GetDataById(dataById.ABPPMKJLBDD);
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			if (dataById2?.CLFEOJOAPDG != null)
			{
				foreach (KeyValuePair<int, int> item in dataById2.CLFEOJOAPDG)
				{
					dictionary.set_Item(item.Key, MHJIIPMGNOD.OMPHPKNLEAE(OIAPNLFMIFI, item.Key, item.Value));
				}
			}
			Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
			if (dataById.GMODJEHJIFC?.OMLJOLDNBOE != null)
			{
				MHJIIPMGNOD.ACPJDBGBKKN(dictionary2, dataById.GMODJEHJIFC.OMLJOLDNBOE, dataById.GMODJEHJIFC.DNKINNAGKKE);
			}
			MHJIIPMGNOD.AOGMNDJBIKK(OIAPNLFMIFI, dictionary, dictionary2);
			List<MHJIIPMGNOD.KHCACHCHBKD> list = new List<MHJIIPMGNOD.KHCACHCHBKD>();
			foreach (KeyValuePair<int, int> item2 in dictionary)
			{
				MHJIIPMGNOD.BEIODNBKGJK(list, item2.Key, item2.Value);
			}
			MHJIIPMGNOD.LMALPLIFEDJ(list);
			for (int i = 0; i < list.Count; i++)
			{
				MHJIIPMGNOD.KHCACHCHBKD kHCACHCHBKD = list.get_Item(i);
				new IPEAPGEGGHD(GMDMEGELNOM.EBDMDODDBMM.GHHMGPGKEBD()).PKBKGFGNFBL(kHCACHCHBKD.DLKKBCBFDIO.LNCOPPOEFLL.EFBNCCHMFCE, MHJIIPMGNOD.CBLFCCPEIII((KPNIDJECOML)kHCACHCHBKD.DLKKBCBFDIO.IHCHOJFOAAJ, kHCACHCHBKD.DNKINNAGKKE));
			}
			List<MHJIIPMGNOD.ELKIKLMPENG> list2 = new List<MHJIIPMGNOD.ELKIKLMPENG>();
			MHJIIPMGNOD.CMKJPOAHDPB(dictionary2, list2);
			for (int j = 0; j < list2.Count; j++)
			{
				MHJIIPMGNOD.ELKIKLMPENG eLKIKLMPENG = list2.get_Item(j);
				string lOFOELMBDBM = ((eLKIKLMPENG.DLKKBCBFDIO.NALBOGJHKLA != null) ? eLKIKLMPENG.DLKKBCBFDIO.NALBOGJHKLA.EFBNCCHMFCE : string.Empty);
				new IPEAPGEGGHD(GMDMEGELNOM.EBDMDODDBMM.GHHMGPGKEBD()).PKBKGFGNFBL(lOFOELMBDBM, MHJIIPMGNOD.NDPFIJAONAH((OBPBFIJDEHI)eLKIKLMPENG.AHJPDMPGKDO, eLKIKLMPENG.DNKINNAGKKE));
			}
		}

		public override void JDMEPMBCMDL()
		{
			if (OIAPNLFMIFI == null)
			{
				return;
			}
			KNAOGKHFFAI dataById = LKPKEOCIFAI.OHNOJKDECAP.GetDataById(OIAPNLFMIFI.LPPNHNIELOA);
			if (dataById != null && dataById.FKHJJNNIENF != 0)
			{
				AIDEPNELMKP dataById2 = LKPKEOCIFAI.NCGIKCIFDFP.GetDataById(dataById.FKHJJNNIENF);
				if (dataById2 != null)
				{
					new CBCLKFGOEII.NOEANKOHNJB(GMDMEGELNOM.CJEBHIMIEIC.GHHMGPGKEBD()).MEGBENKDIPG(dataById2.LFGKLDPELDJ.EFBNCCHMFCE);
				}
			}
			uint num = LHKCCCDHKFL();
			if (num == 0)
			{
				return;
			}
			PIFPDLFAIHL dataById3 = LKPKEOCIFAI.AIJEAGOAKEF.GetDataById(num);
			if (dataById3?.JECGNLBOHDK == null)
			{
				return;
			}
			for (int i = 0; i < dataById3.JECGNLBOHDK.Count; i++)
			{
				uint num2 = dataById3.JECGNLBOHDK[i];
				AIDEPNELMKP dataById4 = LKPKEOCIFAI.NCGIKCIFDFP.GetDataById(num2);
				if (dataById4 != null)
				{
					new CBCLKFGOEII.NOEANKOHNJB(GMDMEGELNOM.CJEBHIMIEIC.GHHMGPGKEBD()).MEGBENKDIPG(dataById4.LFGKLDPELDJ.EFBNCCHMFCE);
				}
			}
		}

		public override void IEDFNGNFJHB()
		{
			if (OEDJAIAEONJ == null || OIAPNLFMIFI == null)
			{
				return;
			}
			if (OIAPNLFMIFI.NMKNFHAPBBA == null)
			{
				OIAPNLFMIFI.NMKNFHAPBBA = new MBOFAAMLEDF();
			}
			KNAOGKHFFAI dataById = LKPKEOCIFAI.OHNOJKDECAP.GetDataById(OIAPNLFMIFI.LPPNHNIELOA);
			if (dataById == null)
			{
				return;
			}
			HNIMGGOKOGD dataById2 = LKPKEOCIFAI.DPENCAIPCFP.GetDataById(dataById.NLCEOGLCJCH);
			if (dataById2 == null || !dataById2.BHMNLFMPAIH)
			{
				return;
			}
			DBOBBPFKBFN dBOBBPFKBFN = new DBOBBPFKBFN(GMDMEGELNOM.EHHIKKNIDLH.GHHMGPGKEBD());
			if (OIAPNLFMIFI.NMKNFHAPBBA.PNJDHEGNJDL.Count == 0 || OIAPNLFMIFI.NMKNFHAPBBA.PNJDHEGNJDL[0] == 0)
			{
				GMDMEGELNOM.DAIMCMNDIAB.text = HOMJKCMHFCE.OEFJKLGKDEC(2012001, 0);
				GMDMEGELNOM.BHEEAJONPDM.text = HOMJKCMHFCE.OEFJKLGKDEC(2012012, dataById2.LNCOPPOEFLL.EFBNCCHMFCE);
				dBOBBPFKBFN.FHFPHPPBEDL(0u, null, dataById2.JFDCJHCLCCB);
				return;
			}
			uint num = LHKCCCDHKFL();
			dBOBBPFKBFN.FHFPHPPBEDL(num, null, dataById2.JFDCJHCLCCB);
			OIJFLKHENML dataById3 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
			if (dataById3 != null)
			{
				GMDMEGELNOM.DAIMCMNDIAB.text = HOMJKCMHFCE.OEFJKLGKDEC(2012001, 1);
				GMDMEGELNOM.BHEEAJONPDM.text = dataById3.MOLMKCBPIAH.EFBNCCHMFCE;
			}
		}

		public override bool IEDJIMJOEHG()
		{
			if (OIAPNLFMIFI == null)
			{
				return false;
			}
			KNAOGKHFFAI dataById = LKPKEOCIFAI.OHNOJKDECAP.GetDataById(OIAPNLFMIFI.LPPNHNIELOA);
			if (dataById == null)
			{
				return false;
			}
			if (dataById.FKHJJNNIENF != 0)
			{
				return true;
			}
			uint num = LHKCCCDHKFL();
			if (num == 0)
			{
				return false;
			}
			PIFPDLFAIHL dataById2 = LKPKEOCIFAI.AIJEAGOAKEF.GetDataById(num);
			if (dataById2?.JECGNLBOHDK != null)
			{
				return dataById2.JECGNLBOHDK.Count > 0;
			}
			return false;
		}

		public override bool CGMHIKNOBGK()
		{
			return true;
		}

		public unsafe override bool EPPDFBBHIFJ()
		{
			//IL_0004: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
			if ((nint)/*Error near IL_0006: Stack underflow*/ >= (nint)checked((nuint)/*Error near IL_0004: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}

		[CompilerGenerated]
		private void PMIHFAJBBBO(GameObject BPHHALPPCME)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			checked
			{
				if (/*Error near IL_0006: Stack underflow*/ >= (/*Error near IL_0004: Stack underflow*/ & (long)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_0006: ldloca 26 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_000a: stloc 30 (out-of-bounds)*/;
				if (/*Error near IL_0010: Stack underflow*/ > /*Error near IL_000e: Stack underflow*/- (byte)/*Error near IL_000d: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0010: Read out of bounds.*/;
			}
		}

		private uint LHKCCCDHKFL()
		{
			if (OIAPNLFMIFI?.NMKNFHAPBBA != null && OIAPNLFMIFI.NMKNFHAPBBA.PNJDHEGNJDL.Count > 0)
			{
				return OIAPNLFMIFI.NMKNFHAPBBA.PNJDHEGNJDL[0];
			}
			return 0u;
		}
	}

	public class HJFCMKBIDEM : MKDNIIHBJJO
	{
		public override bool MPPLOHPENNI()
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}

		public override void JJOMPOFPFBP()
		{
			if (OIAPNLFMIFI == null || OIAPNLFMIFI.PEHCALJNMGF == null || ADLMBONPCGK == null)
			{
				return;
			}
			GMDMEGELNOM.HBNIHLEKCIH.EJIOKCJNFOL(JMIBAFKJDJF: false);
			GMDMEGELNOM.CAMKGILJIKB.EJIOKCJNFOL(JMIBAFKJDJF: false);
			GMDMEGELNOM.COMDCHPBOIG.EJIOKCJNFOL(JMIBAFKJDJF: false);
			GMDMEGELNOM.JJAHKHMALCL.EJIOKCJNFOL(JMIBAFKJDJF: true);
			HEKAMPMHNIM hEKAMPMHNIM = OIAPNLFMIFI.PEHCALJNMGF;
			int num = hEKAMPMHNIM.FGJNLDPGLHB;
			int num2 = hEKAMPMHNIM.ODKBLGEPPDD;
			if (num == num2)
			{
				GMDMEGELNOM.HBNIHLEKCIH.EJIOKCJNFOL(JMIBAFKJDJF: true);
				GMDMEGELNOM.JDJAHOKBCCJ.EJIOKCJNFOL(JMIBAFKJDJF: false);
				GMDMEGELNOM.HNOGHMMENPH.text = $"({(int)Math.Floor((double)num * LKPKEOCIFAI.PBKDJDIEMAG.HOBGJMDHBEG)} / {(int)Math.Floor((double)num2 * LKPKEOCIFAI.PBKDJDIEMAG.HOBGJMDHBEG)})";
				GMDMEGELNOM.JDOKFKAHKPI.fillAmount = 0f;
				GMDMEGELNOM.DMKCAJBIPPC.fillAmount = (float)num2 / (float)ADLMBONPCGK.GFEEDLACBNG;
			}
			else
			{
				GMDMEGELNOM.JDJAHOKBCCJ.EJIOKCJNFOL(JMIBAFKJDJF: true);
				GMDMEGELNOM.PEEJJDLFHDD.EJIOKCJNFOL(JMIBAFKJDJF: true);
				GMDMEGELNOM.CAMKGILJIKB.EJIOKCJNFOL(JMIBAFKJDJF: false);
				uint num3 = MHJIIPMGNOD.HJNKFNMOLIA(OIAPNLFMIFI);
				int num4 = MHJIIPMGNOD.HOHLDNCCMCF(OIAPNLFMIFI);
				if (num4 == 0)
				{
					GMDMEGELNOM.JDJAHOKBCCJ.text = HOMJKCMHFCE.OEFJKLGKDEC(2005058);
				}
				else
				{
					GMDMEGELNOM.JDJAHOKBCCJ.text = HOMJKCMHFCE.OEFJKLGKDEC(2005013, $"<color=#d0432d>-{num4}</color>");
				}
				int num5 = num2 - (int)num3;
				GMDMEGELNOM.HNOGHMMENPH.text = $"<color=#b5b5b5>({(int)Math.Floor((double)num * LKPKEOCIFAI.PBKDJDIEMAG.HOBGJMDHBEG)} </color>/ {(int)Math.Floor((double)num2 * LKPKEOCIFAI.PBKDJDIEMAG.HOBGJMDHBEG)})";
				GMDMEGELNOM.COMDCHPBOIG.EJIOKCJNFOL(JMIBAFKJDJF: true);
				GMDMEGELNOM.AEKMDMMIAKO.text = $"<color=#b5b5b5>({(int)Math.Floor((double)num5 * LKPKEOCIFAI.PBKDJDIEMAG.HOBGJMDHBEG)}</color>/{(int)Math.Floor((double)num5 * LKPKEOCIFAI.PBKDJDIEMAG.HOBGJMDHBEG)})";
				GMDMEGELNOM.FGBCBELLCAI.fillAmount = (float)num2 / (float)ADLMBONPCGK.GFEEDLACBNG;
				GMDMEGELNOM.JDOKFKAHKPI.fillAmount = (float)num2 / (float)ADLMBONPCGK.GFEEDLACBNG;
				GMDMEGELNOM.DMKCAJBIPPC.fillAmount = (float)num / (float)ADLMBONPCGK.GFEEDLACBNG;
				GMDMEGELNOM.PIFBBHACOKM.FillAmount = 1f - (float)num5 / (float)ADLMBONPCGK.GFEEDLACBNG;
			}
			MHCKECCEIAH.DCCGIKDBLPO(GMDMEGELNOM.NLGIMNPKKKE).onClick = checked((GameObject BPHHALPPCME) =>
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				//IL_000d: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ >= (/*Error near IL_0004: Stack underflow*/ & (long)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_0006: ldloca 26 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_000a: stloc 30 (out-of-bounds)*/;
				if (/*Error near IL_0010: Stack underflow*/ > /*Error near IL_000e: Stack underflow*/- (byte)/*Error near IL_000d: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0010: Read out of bounds.*/;
			});
		}

		public unsafe override void CFICCADAICH()
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			//IL_0097: Invalid comparison between Unknown and I8
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Expected I4, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected F8, but got Unknown
			//IL_0045: Invalid comparison between I4 and Unknown
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014->IL0045: Incompatible stack heights: 0 vs 2
			//IL_0050->IL0050: Incompatible stack heights: 1 vs 0
			_003F val;
			List<MHJIIPMGNOD.KHCACHCHBKD> list;
			if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
			{
				if (/*Error near IL_0006: Stack underflow*/ == /*Error near IL_0004: Stack underflow*/- (nint)((Array)/*Error near IL_0003: Stack underflow*/).LongLength)
				{
					if ((int)/*Error near IL_0009: Stack underflow*/ < 4)
					{
						if ((int)/*Error near IL_0029: Stack underflow*/ != 0)
						{
							/*Error: Invalid branch target*/;
						}
						switch ((int)/*Error near IL_00a2: Stack underflow*/)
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
						case 17:
							/*Error: Invalid branch target*/;
						case 18:
							/*Error: Invalid branch target*/;
						case 19:
							/*Error: Invalid branch target*/;
						case 20:
							/*Error: Invalid branch target*/;
						case 21:
							/*Error: Invalid branch target*/;
						case 22:
							/*Error: Invalid branch target*/;
						case 23:
							/*Error: Invalid branch target*/;
						case 24:
							/*Error: Invalid branch target*/;
						case 25:
							/*Error: Invalid branch target*/;
						case 26:
							/*Error: Invalid branch target*/;
						case 27:
							/*Error: Invalid branch target*/;
						case 28:
							/*Error: Invalid branch target*/;
						}
					}
					if (/*Error near IL_000b: Stack underflow*/ >= /*Error near IL_000b: Stack underflow*/)
					{
						int num = /*Error near IL_004e: Stack underflow*/% /*Error near IL_004e: Stack underflow*/;
						if (/*Error near IL_0054: Stack underflow*/ <= /*Error near IL_0054: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						_ = *(long*)(nint)/*Error near IL_0055: Stack underflow*/;
						/*Error near IL_0055: Invalid field token*/;
					}
					if (/*Error near IL_000f: Stack underflow*/ < /*Error near IL_000d: Stack underflow*/% checked((ulong)/*Error near IL_000c: Stack underflow*/))
					{
						((double[])/*Error near IL_0012: Stack underflow*/)[/*Error near IL_0012: Stack underflow*/] = checked(/*Error near IL_0011: Stack underflow*/ - 8);
						if (/*Error near IL_0014: Stack underflow*/ > /*Error near IL_0014: Stack underflow*/)
						{
							if (/*Error near IL_0019: Stack underflow*/ >= /*Error near IL_0019: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							_ = *(ushort*)(nint)/*Error near IL_001a: Stack underflow*/;
							/*Error near IL_001a: Not a type handle*/;
						}
						goto IL_0045;
					}
				}
				else
				{
					if (/*Error near IL_003b: Stack underflow*/ >= /*Error near IL_003b: Stack underflow*/)
					{
						if ((int)/*Error near IL_0077: Stack underflow*/ == 0)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_0079: Stack underflow*/ <= /*Error near IL_0079: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_007e: Stack underflow*/ == /*Error near IL_007e: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_0080: Stack underflow*/ < /*Error near IL_0080: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						list = (List<MHJIIPMGNOD.KHCACHCHBKD>)/*Error near IL_0081: Stack underflow*/;
						if ((int)/*Error near IL_0086: Stack underflow*/ == 0)
						{
							/*Error: Invalid branch target*/;
						}
						*(_003F*)(nint)/*Error near IL_0087: Stack underflow*/ = /*Error near IL_0087: Stack underflow*/;
						if (/*Error near IL_008a: Stack underflow*/ <= /*Error near IL_0088: Stack underflow*/>> (int)/*Error near IL_0088: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						_ = 3;
						return;
					}
					if (/*Error near IL_0040: Stack underflow*/ >= /*Error near IL_0040: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
				}
				if (/*Error near IL_0042: Stack underflow*/ < /*Error near IL_0042: Stack underflow*/)
				{
					val = /*Error near IL_0043: ldloc 163 (out-of-bounds)*/;
					goto IL_0045;
				}
				_ = /*Error near IL_0075: Stack underflow*/% /*Error near IL_0075: Stack underflow*/;
				/*Error near IL_0075: Unknown opcode: 0xB1*/;
			}
			goto IL_0050;
			IL_0045:
			if (7 == (int)val)
			{
				_ = 4471051030514833978L;
				goto IL_0050;
			}
			if (/*Error near IL_007d: Stack underflow*/ >= /*Error near IL_007d: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_007f: Stack underflow*/ > /*Error near IL_007f: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0080: Stack underflow*/ = /*Error near IL_0080: Stack underflow*/;
			list = (List<MHJIIPMGNOD.KHCACHCHBKD>)/*Error near IL_0081: Stack underflow*/;
			if ((int)/*Error near IL_0086: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0087: Stack underflow*/ = /*Error near IL_0087: Stack underflow*/;
			if (/*Error near IL_008a: Stack underflow*/ <= /*Error near IL_0088: Stack underflow*/>> (int)/*Error near IL_0088: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 3;
			return;
			IL_0050:
			if (/*Error near IL_0052: Stack underflow*/ > /*Error near IL_0052: Stack underflow*/)
			{
				if (/*Error near IL_0057: Stack underflow*/ < /*Error near IL_0057: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0059: Stack underflow*/ >= /*Error near IL_0059: Stack underflow*/)
				{
					_ = *(int*)(nint)/*Error near IL_005a: Stack underflow*/;
					/*Error near IL_005a: Unknown opcode: 0xBE*/;
				}
				if ((long)/*Error near IL_009c: Stack underflow*/ > (long)(ulong)/*Error near IL_0097: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_00a1: Stack underflow*/ <= /*Error near IL_00a1: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 7;
				/*Error: End of method reached without returning.*/;
			}
			if (/*Error near IL_0090: Stack underflow*/ >= /*Error near IL_0090: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 1;
			/*Error near IL_0091: Unknown opcode: 0xBF*/;
		}

		[CompilerGenerated]
		private void PMIHFAJBBBO(GameObject BPHHALPPCME)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			checked
			{
				if (/*Error near IL_0006: Stack underflow*/ >= (/*Error near IL_0004: Stack underflow*/ & (long)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_0006: ldloca 26 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_000a: stloc 30 (out-of-bounds)*/;
				if (/*Error near IL_0010: Stack underflow*/ > /*Error near IL_000e: Stack underflow*/- (byte)/*Error near IL_000d: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0010: Read out of bounds.*/;
			}
		}

		public override bool IEDJIMJOEHG()
		{
			return true;
		}

		public override bool CGMHIKNOBGK()
		{
			return true;
		}

		public unsafe override bool EPPDFBBHIFJ()
		{
			//IL_0004: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
			if ((nint)/*Error near IL_0006: Stack underflow*/ >= (nint)checked((nuint)/*Error near IL_0004: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}

		public override bool GFEOGEHONLO()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0004: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0006: Stack underflow*/ >= (nint)checked((nuint)(~/*Error near IL_0003: Stack underflow*/)))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}

		public override bool LHJOAEMDLGE()
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}

		public unsafe override bool AACAKBHGIHM()
		{
			//IL_0004: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
			if ((nint)/*Error near IL_0006: Stack underflow*/ >= (nint)checked((nuint)/*Error near IL_0004: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}

		public override void JDMEPMBCMDL()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0004: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0006: Stack underflow*/ >= (nint)checked((nuint)(/*Error near IL_0003: Stack underflow*/ & /*Error near IL_0003: Stack underflow*/)))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}
	}

	public class LFKOCIFKJLO : MKDNIIHBJJO
	{
		public override bool CGMHIKNOBGK()
		{
			return true;
		}

		[CompilerGenerated]
		private void PMIHFAJBBBO(GameObject BPHHALPPCME)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			checked
			{
				if (/*Error near IL_0006: Stack underflow*/ >= (/*Error near IL_0004: Stack underflow*/ & (long)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_0006: ldloca 26 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_000a: stloc 30 (out-of-bounds)*/;
				if (/*Error near IL_0010: Stack underflow*/ > /*Error near IL_000e: Stack underflow*/- (byte)/*Error near IL_000d: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0010: Read out of bounds.*/;
			}
		}

		public unsafe override bool EPPDFBBHIFJ()
		{
			//IL_0004: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
			if ((nint)/*Error near IL_0006: Stack underflow*/ >= (nint)checked((nuint)/*Error near IL_0004: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}

		public override void JDMEPMBCMDL()
		{
			if (OIAPNLFMIFI == null)
			{
				return;
			}
			IJJCGHOAMOD dataById = LKPKEOCIFAI.KFODGFEEHBF.GetDataById(OIAPNLFMIFI.LPPNHNIELOA);
			if (dataById != null && dataById.FKHJJNNIENF != 0)
			{
				AIDEPNELMKP dataById2 = LKPKEOCIFAI.NCGIKCIFDFP.GetDataById(dataById.FKHJJNNIENF);
				if (dataById2 != null)
				{
					new CBCLKFGOEII.NOEANKOHNJB(GMDMEGELNOM.CJEBHIMIEIC.GHHMGPGKEBD()).MEGBENKDIPG(dataById2.LFGKLDPELDJ.EFBNCCHMFCE);
				}
			}
		}

		public override bool IEDJIMJOEHG()
		{
			if (OIAPNLFMIFI == null)
			{
				return false;
			}
			IJJCGHOAMOD dataById = LKPKEOCIFAI.KFODGFEEHBF.GetDataById(OIAPNLFMIFI.LPPNHNIELOA);
			if (dataById != null)
			{
				return dataById.FKHJJNNIENF != 0;
			}
			return false;
		}

		public override void CFICCADAICH()
		{
			IJJCGHOAMOD dataById = LKPKEOCIFAI.KFODGFEEHBF.GetDataById(OIAPNLFMIFI.LPPNHNIELOA);
			if (dataById == null)
			{
				return;
			}
			FEFLNFPDAKK dataById2 = LKPKEOCIFAI.DFHEMHCEMCP.GetDataById(dataById.ABPPMKJLBDD);
			if (dataById2 != null && dataById2.NOMENHIKNNL.OMLJOLDNBOE.Count != 0)
			{
				List<MHJIIPMGNOD.KHCACHCHBKD> list = new List<MHJIIPMGNOD.KHCACHCHBKD>();
				MHJIIPMGNOD.MKKJAEMBPBB(dataById2.NOMENHIKNNL.OMLJOLDNBOE, dataById2.NOMENHIKNNL.DNKINNAGKKE, list);
				MHJIIPMGNOD.LMALPLIFEDJ(list);
				for (int i = 0; i < list.Count; i++)
				{
					MHJIIPMGNOD.KHCACHCHBKD kHCACHCHBKD = list.get_Item(i);
					int iMBDBDFDNLH = MHJIIPMGNOD.OMPHPKNLEAE(OIAPNLFMIFI, (int)kHCACHCHBKD.DLKKBCBFDIO.IHCHOJFOAAJ, kHCACHCHBKD.DNKINNAGKKE);
					new IPEAPGEGGHD(GMDMEGELNOM.EBDMDODDBMM.GHHMGPGKEBD()).PKBKGFGNFBL(kHCACHCHBKD.DLKKBCBFDIO.LNCOPPOEFLL.EFBNCCHMFCE, MHJIIPMGNOD.CBLFCCPEIII((KPNIDJECOML)kHCACHCHBKD.DLKKBCBFDIO.IHCHOJFOAAJ, iMBDBDFDNLH));
				}
			}
		}

		public override void JJOMPOFPFBP()
		{
			if (OIAPNLFMIFI == null || ADLMBONPCGK == null || OIAPNLFMIFI.JIJPHBCMPGO() == 0)
			{
				return;
			}
			GMDMEGELNOM.HBNIHLEKCIH.EJIOKCJNFOL(JMIBAFKJDJF: false);
			GMDMEGELNOM.CAMKGILJIKB.EJIOKCJNFOL(JMIBAFKJDJF: false);
			GMDMEGELNOM.COMDCHPBOIG.EJIOKCJNFOL(JMIBAFKJDJF: false);
			GMDMEGELNOM.JJAHKHMALCL.EJIOKCJNFOL(JMIBAFKJDJF: true);
			int num = OIAPNLFMIFI.JDCCMEEPBMJ();
			int num2 = OIAPNLFMIFI.JIJPHBCMPGO();
			if (num == num2)
			{
				GMDMEGELNOM.HBNIHLEKCIH.EJIOKCJNFOL(JMIBAFKJDJF: true);
				GMDMEGELNOM.JDJAHOKBCCJ.EJIOKCJNFOL(JMIBAFKJDJF: false);
				GMDMEGELNOM.HNOGHMMENPH.text = $"({(int)Math.Floor((double)num * LKPKEOCIFAI.PBKDJDIEMAG.HOBGJMDHBEG)}/{(int)Math.Floor((double)num2 * LKPKEOCIFAI.PBKDJDIEMAG.HOBGJMDHBEG)})";
				GMDMEGELNOM.JDOKFKAHKPI.fillAmount = 0f;
				GMDMEGELNOM.DMKCAJBIPPC.fillAmount = (float)num2 / (float)ADLMBONPCGK.GFEEDLACBNG;
			}
			else
			{
				GMDMEGELNOM.JDJAHOKBCCJ.EJIOKCJNFOL(JMIBAFKJDJF: true);
				GMDMEGELNOM.PEEJJDLFHDD.EJIOKCJNFOL(JMIBAFKJDJF: true);
				GMDMEGELNOM.CAMKGILJIKB.EJIOKCJNFOL(JMIBAFKJDJF: false);
				uint num3 = MHJIIPMGNOD.HJNKFNMOLIA(OIAPNLFMIFI);
				int num4 = MHJIIPMGNOD.HOHLDNCCMCF(OIAPNLFMIFI);
				if (num4 == 0)
				{
					GMDMEGELNOM.JDJAHOKBCCJ.text = HOMJKCMHFCE.OEFJKLGKDEC(2005058);
				}
				else
				{
					GMDMEGELNOM.JDJAHOKBCCJ.text = HOMJKCMHFCE.OEFJKLGKDEC(2005013, $"<color=#d0432d>-{num4}</color>");
				}
				int num5 = num2 - (int)num3;
				GMDMEGELNOM.HNOGHMMENPH.text = $"<color=#b5b5b5>({(int)Math.Floor((double)num * LKPKEOCIFAI.PBKDJDIEMAG.HOBGJMDHBEG)}</color>/{(int)Math.Floor((double)num2 * LKPKEOCIFAI.PBKDJDIEMAG.HOBGJMDHBEG)})";
				GMDMEGELNOM.COMDCHPBOIG.EJIOKCJNFOL(JMIBAFKJDJF: true);
				GMDMEGELNOM.AEKMDMMIAKO.text = $"<color=#b5b5b5>({(int)Math.Floor((double)num5 * LKPKEOCIFAI.PBKDJDIEMAG.HOBGJMDHBEG)}</color>/{(int)Math.Floor((double)num5 * LKPKEOCIFAI.PBKDJDIEMAG.HOBGJMDHBEG)})";
				GMDMEGELNOM.FGBCBELLCAI.fillAmount = (float)num2 / (float)ADLMBONPCGK.GFEEDLACBNG;
				GMDMEGELNOM.JDOKFKAHKPI.fillAmount = (float)num2 / (float)ADLMBONPCGK.GFEEDLACBNG;
				GMDMEGELNOM.DMKCAJBIPPC.fillAmount = (float)num / (float)ADLMBONPCGK.GFEEDLACBNG;
				GMDMEGELNOM.PIFBBHACOKM.FillAmount = 1f - (float)num5 / (float)ADLMBONPCGK.GFEEDLACBNG;
			}
			MHCKECCEIAH.DCCGIKDBLPO(GMDMEGELNOM.NLGIMNPKKKE).onClick = checked((GameObject BPHHALPPCME) =>
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				//IL_000d: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ >= (/*Error near IL_0004: Stack underflow*/ & (long)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_0006: ldloca 26 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_000a: stloc 30 (out-of-bounds)*/;
				if (/*Error near IL_0010: Stack underflow*/ > /*Error near IL_000e: Stack underflow*/- (byte)/*Error near IL_000d: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0010: Read out of bounds.*/;
			});
		}
	}

	public class KBGCHBDGLAI : MKDNIIHBJJO
	{
		public override bool IEDJIMJOEHG()
		{
			if (OIAPNLFMIFI == null)
			{
				return false;
			}
			CLCJGFIDCEL dataById = LKPKEOCIFAI.HAKGEHAHPBD.GetDataById(OIAPNLFMIFI.LPPNHNIELOA);
			if (dataById == null)
			{
				return false;
			}
			if (dataById.JECGNLBOHDK != null)
			{
				return dataById.JECGNLBOHDK.Count != 0;
			}
			return false;
		}

		public override void JDMEPMBCMDL()
		{
			if (OIAPNLFMIFI == null)
			{
				return;
			}
			CLCJGFIDCEL dataById = LKPKEOCIFAI.HAKGEHAHPBD.GetDataById(OIAPNLFMIFI.LPPNHNIELOA);
			if (dataById == null || dataById.JECGNLBOHDK == null || dataById.JECGNLBOHDK.Count == 0)
			{
				return;
			}
			if (dataById.NLCEOGLCJCH == 1 && GMDMEGELNOM.KIIAMEDCLCA != null && GMDMEGELNOM.LDCABDGLCAK != null && GMDMEGELNOM.JGKEACBIIMI != null)
			{
				AIDEPNELMKP dataById2 = LKPKEOCIFAI.NCGIKCIFDFP.GetDataById(dataById.JECGNLBOHDK[0]);
				if (dataById2 != null)
				{
					GMDMEGELNOM.KIIAMEDCLCA.KJKHOEOBEPE(JLDANEKNAAH: true);
					GMDMEGELNOM.LDCABDGLCAK.KJKHOEOBEPE(JLDANEKNAAH: true);
					GMDMEGELNOM.JGKEACBIIMI.text = dataById2.MOLMKCBPIAH.EFBNCCHMFCE;
				}
			}
			for (int i = 0; i < dataById.JECGNLBOHDK.Count; i++)
			{
				uint num = dataById.JECGNLBOHDK[i];
				AIDEPNELMKP dataById3 = LKPKEOCIFAI.NCGIKCIFDFP.GetDataById(num);
				if (dataById3 != null)
				{
					new CBCLKFGOEII.NOEANKOHNJB(GMDMEGELNOM.CJEBHIMIEIC.GHHMGPGKEBD()).MEGBENKDIPG(dataById3.LFGKLDPELDJ.EFBNCCHMFCE);
				}
			}
		}

		public override bool CGMHIKNOBGK()
		{
			if (OIAPNLFMIFI == null)
			{
				return false;
			}
			CLCJGFIDCEL dataById = LKPKEOCIFAI.HAKGEHAHPBD.GetDataById(OIAPNLFMIFI.LPPNHNIELOA);
			if (dataById == null)
			{
				return false;
			}
			CMPBBPJLIAE dataById2 = LKPKEOCIFAI.FIDKHGMPMFN.GetDataById(dataById.NCOHJEOJKMJ);
			if (dataById2?.NOMENHIKNNL == null || dataById2.NOMENHIKNNL.OMLJOLDNBOE.Count <= 0)
			{
				return GMEBKEBIJED.NNCENNLDIHO(OIAPNLFMIFI);
			}
			return true;
		}

		public override void CFICCADAICH()
		{
			if (OIAPNLFMIFI == null)
			{
				return;
			}
			CLCJGFIDCEL dataById = LKPKEOCIFAI.HAKGEHAHPBD.GetDataById(OIAPNLFMIFI.LPPNHNIELOA);
			if (dataById != null)
			{
				CMPBBPJLIAE dataById2 = LKPKEOCIFAI.FIDKHGMPMFN.GetDataById(dataById.NCOHJEOJKMJ);
				List<MHJIIPMGNOD.KHCACHCHBKD> list = new List<MHJIIPMGNOD.KHCACHCHBKD>();
				if (dataById2?.NOMENHIKNNL != null)
				{
					MHJIIPMGNOD.MKKJAEMBPBB(dataById2.NOMENHIKNNL.OMLJOLDNBOE, dataById2.NOMENHIKNNL.DNKINNAGKKE, list);
				}
				GMEBKEBIJED.HNIKOAAJFJB(OIAPNLFMIFI, list);
				MHJIIPMGNOD.LMALPLIFEDJ(list);
				for (int i = 0; i < list.Count; i++)
				{
					MHJIIPMGNOD.KHCACHCHBKD kHCACHCHBKD = list.get_Item(i);
					new IPEAPGEGGHD(GMDMEGELNOM.EBDMDODDBMM.GHHMGPGKEBD()).PKBKGFGNFBL(kHCACHCHBKD.DLKKBCBFDIO.LNCOPPOEFLL.EFBNCCHMFCE, MHJIIPMGNOD.CBLFCCPEIII((KPNIDJECOML)kHCACHCHBKD.DLKKBCBFDIO.IHCHOJFOAAJ, kHCACHCHBKD.DNKINNAGKKE));
				}
			}
		}
	}

	public class NCIKPOHHHNB : MKDNIIHBJJO
	{
		public override void ACFOLPLONOE()
		{
			if (OIAPNLFMIFI != null && !Singleton<MHJIIPMGNOD>.Instance.MAMFEAPPODC(OIAPNLFMIFI.LPPNHNIELOA))
			{
				GJOENLNLCCG();
			}
			else
			{
				base.ACFOLPLONOE();
			}
		}

		public unsafe override bool AACAKBHGIHM()
		{
			//IL_0004: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
			if ((nint)/*Error near IL_0006: Stack underflow*/ >= (nint)checked((nuint)/*Error near IL_0004: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}

		public unsafe override bool EPPDFBBHIFJ()
		{
			//IL_0004: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
			if ((nint)/*Error near IL_0006: Stack underflow*/ >= (nint)checked((nuint)/*Error near IL_0004: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}

		public override bool IEDJIMJOEHG()
		{
			return true;
		}

		public override void JDMEPMBCMDL()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0004: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0006: Stack underflow*/ >= (nint)checked((nuint)(/*Error near IL_0003: Stack underflow*/ & /*Error near IL_0003: Stack underflow*/)))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}

		[CompilerGenerated]
		private void IGGPKCCHGAP(GameObject BPHHALPPCME)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			checked
			{
				if (/*Error near IL_0006: Stack underflow*/ >= (/*Error near IL_0004: Stack underflow*/ & (long)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_0006: ldloca 26 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_000a: stloc 30 (out-of-bounds)*/;
				if (/*Error near IL_0010: Stack underflow*/ > /*Error near IL_000e: Stack underflow*/- (byte)/*Error near IL_000d: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0010: Read out of bounds.*/;
			}
		}

		public override void JJOMPOFPFBP()
		{
			if (OIAPNLFMIFI == null || OIAPNLFMIFI.PEHCALJNMGF == null || ADLMBONPCGK == null)
			{
				return;
			}
			GMDMEGELNOM.HBNIHLEKCIH.EJIOKCJNFOL(JMIBAFKJDJF: false);
			GMDMEGELNOM.CAMKGILJIKB.EJIOKCJNFOL(JMIBAFKJDJF: false);
			GMDMEGELNOM.COMDCHPBOIG.EJIOKCJNFOL(JMIBAFKJDJF: false);
			GMDMEGELNOM.JJAHKHMALCL.EJIOKCJNFOL(JMIBAFKJDJF: true);
			HEKAMPMHNIM hEKAMPMHNIM = OIAPNLFMIFI.PEHCALJNMGF;
			int num = hEKAMPMHNIM.FGJNLDPGLHB;
			int num2 = hEKAMPMHNIM.ODKBLGEPPDD;
			if (num == num2)
			{
				GMDMEGELNOM.HBNIHLEKCIH.EJIOKCJNFOL(JMIBAFKJDJF: true);
				GMDMEGELNOM.JDJAHOKBCCJ.EJIOKCJNFOL(JMIBAFKJDJF: false);
				GMDMEGELNOM.HNOGHMMENPH.text = $"({(int)Math.Floor((double)num * LKPKEOCIFAI.PBKDJDIEMAG.HOBGJMDHBEG)} / {(int)Math.Floor((double)num2 * LKPKEOCIFAI.PBKDJDIEMAG.HOBGJMDHBEG)})";
				GMDMEGELNOM.JDOKFKAHKPI.fillAmount = 0f;
				GMDMEGELNOM.DMKCAJBIPPC.fillAmount = (float)num2 / (float)ADLMBONPCGK.GFEEDLACBNG;
			}
			else
			{
				GMDMEGELNOM.JDJAHOKBCCJ.EJIOKCJNFOL(JMIBAFKJDJF: true);
				GMDMEGELNOM.PEEJJDLFHDD.EJIOKCJNFOL(JMIBAFKJDJF: true);
				GMDMEGELNOM.CAMKGILJIKB.EJIOKCJNFOL(JMIBAFKJDJF: false);
				uint num3 = MHJIIPMGNOD.HJNKFNMOLIA(OIAPNLFMIFI);
				int num4 = MHJIIPMGNOD.HOHLDNCCMCF(OIAPNLFMIFI);
				if (num4 == 0)
				{
					GMDMEGELNOM.JDJAHOKBCCJ.text = HOMJKCMHFCE.OEFJKLGKDEC(2005058);
				}
				else
				{
					GMDMEGELNOM.JDJAHOKBCCJ.text = HOMJKCMHFCE.OEFJKLGKDEC(2005013, $"<color=#d0432d>-{num4}</color>");
				}
				int num5 = num2 - (int)num3;
				GMDMEGELNOM.HNOGHMMENPH.text = $"<color=#b5b5b5>({(int)Math.Floor((double)num * LKPKEOCIFAI.PBKDJDIEMAG.HOBGJMDHBEG)} </color>/ {(int)Math.Floor((double)num2 * LKPKEOCIFAI.PBKDJDIEMAG.HOBGJMDHBEG)})";
				GMDMEGELNOM.COMDCHPBOIG.EJIOKCJNFOL(JMIBAFKJDJF: true);
				GMDMEGELNOM.AEKMDMMIAKO.text = $"<color=#b5b5b5>({(int)Math.Floor((double)num5 * LKPKEOCIFAI.PBKDJDIEMAG.HOBGJMDHBEG)}</color>/{(int)Math.Floor((double)num5 * LKPKEOCIFAI.PBKDJDIEMAG.HOBGJMDHBEG)})";
				GMDMEGELNOM.FGBCBELLCAI.fillAmount = (float)num2 / (float)ADLMBONPCGK.GFEEDLACBNG;
				GMDMEGELNOM.JDOKFKAHKPI.fillAmount = (float)num2 / (float)ADLMBONPCGK.GFEEDLACBNG;
				GMDMEGELNOM.DMKCAJBIPPC.fillAmount = (float)num / (float)ADLMBONPCGK.GFEEDLACBNG;
				GMDMEGELNOM.PIFBBHACOKM.FillAmount = 1f - (float)num5 / (float)ADLMBONPCGK.GFEEDLACBNG;
			}
			MHCKECCEIAH.DCCGIKDBLPO(GMDMEGELNOM.NLGIMNPKKKE).onClick = checked((GameObject BPHHALPPCME) =>
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				//IL_000d: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ >= (/*Error near IL_0004: Stack underflow*/ & (long)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_0006: ldloca 26 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_000a: stloc 30 (out-of-bounds)*/;
				if (/*Error near IL_0010: Stack underflow*/ > /*Error near IL_000e: Stack underflow*/- (byte)/*Error near IL_000d: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0010: Read out of bounds.*/;
			});
		}

		public unsafe override void CFICCADAICH()
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			//IL_0097: Invalid comparison between Unknown and I8
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Expected I4, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected F8, but got Unknown
			//IL_0045: Invalid comparison between I4 and Unknown
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014->IL0045: Incompatible stack heights: 0 vs 2
			//IL_0050->IL0050: Incompatible stack heights: 1 vs 0
			_003F val;
			List<MHJIIPMGNOD.KHCACHCHBKD> list;
			if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
			{
				if (/*Error near IL_0006: Stack underflow*/ == /*Error near IL_0004: Stack underflow*/- (nint)((Array)/*Error near IL_0003: Stack underflow*/).LongLength)
				{
					if ((int)/*Error near IL_0009: Stack underflow*/ < 4)
					{
						if ((int)/*Error near IL_0029: Stack underflow*/ != 0)
						{
							/*Error: Invalid branch target*/;
						}
						switch ((int)/*Error near IL_00a2: Stack underflow*/)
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
						case 17:
							/*Error: Invalid branch target*/;
						case 18:
							/*Error: Invalid branch target*/;
						case 19:
							/*Error: Invalid branch target*/;
						case 20:
							/*Error: Invalid branch target*/;
						case 21:
							/*Error: Invalid branch target*/;
						case 22:
							/*Error: Invalid branch target*/;
						case 23:
							/*Error: Invalid branch target*/;
						case 24:
							/*Error: Invalid branch target*/;
						case 25:
							/*Error: Invalid branch target*/;
						case 26:
							/*Error: Invalid branch target*/;
						case 27:
							/*Error: Invalid branch target*/;
						case 28:
							/*Error: Invalid branch target*/;
						}
					}
					if (/*Error near IL_000b: Stack underflow*/ >= /*Error near IL_000b: Stack underflow*/)
					{
						int num = /*Error near IL_004e: Stack underflow*/% /*Error near IL_004e: Stack underflow*/;
						if (/*Error near IL_0054: Stack underflow*/ <= /*Error near IL_0054: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						_ = *(long*)(nint)/*Error near IL_0055: Stack underflow*/;
						/*Error near IL_0055: Invalid field token*/;
					}
					if (/*Error near IL_000f: Stack underflow*/ < /*Error near IL_000d: Stack underflow*/% checked((ulong)/*Error near IL_000c: Stack underflow*/))
					{
						((double[])/*Error near IL_0012: Stack underflow*/)[/*Error near IL_0012: Stack underflow*/] = checked(/*Error near IL_0011: Stack underflow*/ - 8);
						if (/*Error near IL_0014: Stack underflow*/ > /*Error near IL_0014: Stack underflow*/)
						{
							if (/*Error near IL_0019: Stack underflow*/ >= /*Error near IL_0019: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							_ = *(ushort*)(nint)/*Error near IL_001a: Stack underflow*/;
							/*Error near IL_001a: Not a type handle*/;
						}
						goto IL_0045;
					}
				}
				else
				{
					if (/*Error near IL_003b: Stack underflow*/ >= /*Error near IL_003b: Stack underflow*/)
					{
						if ((int)/*Error near IL_0077: Stack underflow*/ == 0)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_0079: Stack underflow*/ <= /*Error near IL_0079: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_007e: Stack underflow*/ == /*Error near IL_007e: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_0080: Stack underflow*/ < /*Error near IL_0080: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						list = (List<MHJIIPMGNOD.KHCACHCHBKD>)/*Error near IL_0081: Stack underflow*/;
						if ((int)/*Error near IL_0086: Stack underflow*/ == 0)
						{
							/*Error: Invalid branch target*/;
						}
						*(_003F*)(nint)/*Error near IL_0087: Stack underflow*/ = /*Error near IL_0087: Stack underflow*/;
						if (/*Error near IL_008a: Stack underflow*/ <= /*Error near IL_0088: Stack underflow*/>> (int)/*Error near IL_0088: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						_ = 3;
						return;
					}
					if (/*Error near IL_0040: Stack underflow*/ >= /*Error near IL_0040: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
				}
				if (/*Error near IL_0042: Stack underflow*/ < /*Error near IL_0042: Stack underflow*/)
				{
					val = /*Error near IL_0043: ldloc 163 (out-of-bounds)*/;
					goto IL_0045;
				}
				_ = /*Error near IL_0075: Stack underflow*/% /*Error near IL_0075: Stack underflow*/;
				/*Error near IL_0075: Unknown opcode: 0xB1*/;
			}
			goto IL_0050;
			IL_0045:
			if (7 == (int)val)
			{
				_ = 4471051030514833978L;
				goto IL_0050;
			}
			if (/*Error near IL_007d: Stack underflow*/ >= /*Error near IL_007d: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_007f: Stack underflow*/ > /*Error near IL_007f: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0080: Stack underflow*/ = /*Error near IL_0080: Stack underflow*/;
			list = (List<MHJIIPMGNOD.KHCACHCHBKD>)/*Error near IL_0081: Stack underflow*/;
			if ((int)/*Error near IL_0086: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0087: Stack underflow*/ = /*Error near IL_0087: Stack underflow*/;
			if (/*Error near IL_008a: Stack underflow*/ <= /*Error near IL_0088: Stack underflow*/>> (int)/*Error near IL_0088: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 3;
			return;
			IL_0050:
			if (/*Error near IL_0052: Stack underflow*/ > /*Error near IL_0052: Stack underflow*/)
			{
				if (/*Error near IL_0057: Stack underflow*/ < /*Error near IL_0057: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0059: Stack underflow*/ >= /*Error near IL_0059: Stack underflow*/)
				{
					_ = *(int*)(nint)/*Error near IL_005a: Stack underflow*/;
					/*Error near IL_005a: Unknown opcode: 0xBE*/;
				}
				if ((long)/*Error near IL_009c: Stack underflow*/ > (long)(ulong)/*Error near IL_0097: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_00a1: Stack underflow*/ <= /*Error near IL_00a1: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 7;
				/*Error: End of method reached without returning.*/;
			}
			if (/*Error near IL_0090: Stack underflow*/ >= /*Error near IL_0090: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 1;
			/*Error near IL_0091: Unknown opcode: 0xBF*/;
		}

		public override bool MPPLOHPENNI()
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}

		public override bool GFEOGEHONLO()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0004: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0006: Stack underflow*/ >= (nint)checked((nuint)(~/*Error near IL_0003: Stack underflow*/)))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}

		public override bool CGMHIKNOBGK()
		{
			return true;
		}
	}

	public class MKDNIIHBJJO
	{
		protected BJAGCONLNCK GMDMEGELNOM;

		protected IIHJOOOFPJD AGFOOEIJDHF;

		protected NJEDNGHNLKB OIAPNLFMIFI;

		protected OIJFLKHENML OEDJAIAEONJ;

		protected CMEANPILAEG ADLMBONPCGK;

		protected IIHJOOOFPJD.FDODPNKJOIB GDKMOCDCIAP;

		protected IIHJOOOFPJD.DNPAJFIGKFA IBOGKECBFEI;

		public MKDNIIHBJJO()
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

		public virtual bool EPPDFBBHIFJ()
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}

		public void EIDIGKDAHNG()
		{
			if (EPPDFBBHIFJ() && GDKMOCDCIAP != IIHJOOOFPJD.FDODPNKJOIB.Handbook)
			{
				GMDMEGELNOM.NNECGDPFMLA.parent.EJIOKCJNFOL(JMIBAFKJDJF: true);
				GMDMEGELNOM.NNECGDPFMLA.EJIOKCJNFOL(JMIBAFKJDJF: true);
				GMDMEGELNOM.ALOAIHLOBPB.EJIOKCJNFOL(JMIBAFKJDJF: true);
				CHJLEOIHEEN();
			}
			if (MIGFBBOHOAM())
			{
				GMDMEGELNOM.PMDODLIHCME.EJIOKCJNFOL(JMIBAFKJDJF: true);
				PKHOAFBMKJM();
			}
			if (IEDJIMJOEHG())
			{
				GMDMEGELNOM.BHKFELNABHN.EJIOKCJNFOL(JMIBAFKJDJF: true);
				JDMEPMBCMDL();
			}
			if (GFEOGEHONLO())
			{
				GMDMEGELNOM.CGKKLPKCMJK.KJKHOEOBEPE(JLDANEKNAAH: true);
				JBMPOGAECHE();
			}
			if (CGMHIKNOBGK())
			{
				GMDMEGELNOM.GABCOLNABEA.EJIOKCJNFOL(JMIBAFKJDJF: true);
				CFICCADAICH();
			}
			GMDMEGELNOM.DOPELFCEDJC();
			if (MPPLOHPENNI())
			{
				GMDMEGELNOM.AMEGJGHKJMG.EJIOKCJNFOL(JMIBAFKJDJF: true);
				GMDMEGELNOM.PBLMHPAIIOB.text = ADLMBONPCGK.ECKHLPHGMAA.EFBNCCHMFCE;
			}
			if (AACAKBHGIHM())
			{
				GMDMEGELNOM.CHJEAOGDJPG.KJKHOEOBEPE(JLDANEKNAAH: true);
				GHOOKPPMEBC();
			}
			if (MGPFIIIFBOB())
			{
				CAJOABGFPHK();
			}
			if (LHJOAEMDLGE() && GDKMOCDCIAP != IIHJOOOFPJD.FDODPNKJOIB.Handbook)
			{
				GMDMEGELNOM.MNBJLOKNFBO.EJIOKCJNFOL(JMIBAFKJDJF: true);
				PJJBHKALDAK();
			}
			if (EONNDCAGHMH() && GDKMOCDCIAP != IIHJOOOFPJD.FDODPNKJOIB.Handbook)
			{
				GMDMEGELNOM.EKPMAKDJBBN.parent.EJIOKCJNFOL(JMIBAFKJDJF: true);
				GMDMEGELNOM.EKPMAKDJBBN.EJIOKCJNFOL(JMIBAFKJDJF: true);
				GMDMEGELNOM.ALOAIHLOBPB.EJIOKCJNFOL(JMIBAFKJDJF: true);
				FKLDFEAANNH();
			}
			if (ACEELNDDBEC() && GDKMOCDCIAP != IIHJOOOFPJD.FDODPNKJOIB.Handbook)
			{
				GMDMEGELNOM.LJOOLLOBHDA.EJIOKCJNFOL(JMIBAFKJDJF: true);
				IEDFNGNFJHB();
			}
			if (OEDJAIAEONJ.PAPJDGEPNMB == 323)
			{
				AFNLIALJFKH dataById = LKPKEOCIFAI.DKDJNIMAIJM.GetDataById(OIAPNLFMIFI.LPPNHNIELOA, ignoreEmpty: true);
				GMDMEGELNOM.BALPIFAECBK.text = ((dataById != null) ? dataById.LFGKLDPELDJ.EFBNCCHMFCE : JPKBLHJDOAI.MEKONCAOKFG(OEDJAIAEONJ.HPIFBBHAPHL));
			}
			else
			{
				GMDMEGELNOM.BALPIFAECBK.text = JPKBLHJDOAI.MEKONCAOKFG(OEDJAIAEONJ.HPIFBBHAPHL);
			}
		}

		public virtual void GHOOKPPMEBC()
		{
			if (OIAPNLFMIFI == null || GMDMEGELNOM.HFHDCFDFEGK == null)
			{
				return;
			}
			int num = KPEOEKKBPOE(OIAPNLFMIFI.LPPNHNIELOA);
			int num2 = 0;
			for (int i = 0; i < num; i++)
			{
				if (MHJIIPMGNOD.BOCFAOLPCHD(OIAPNLFMIFI, i) != 0)
				{
					num2++;
				}
			}
			if (GMDMEGELNOM.ELDJOEIIEKB != null)
			{
				GMDMEGELNOM.ELDJOEIIEKB.text = HOMJKCMHFCE.OEFJKLGKDEC(2028034, num2, num);
			}
			NJEDNGHNLKB oIAPNLFMIFI = OIAPNLFMIFI;
			for (int j = 0; j < num; j++)
			{
				bool flag = MHJIIPMGNOD.LMPKJCMNIEN(OIAPNLFMIFI.LPPNHNIELOA, j, out var _);
				uint num3 = (flag ? MHJIIPMGNOD.BOCFAOLPCHD(oIAPNLFMIFI, j) : 0u);
				DBOBBPFKBFN dBOBBPFKBFN = new DBOBBPFKBFN(GMDMEGELNOM.HFHDCFDFEGK.GHHMGPGKEBD());
				dBOBBPFKBFN.DBFJPDMOJFB(j, OIAPNLFMIFI.LPPNHNIELOA);
				if (num3 == 0)
				{
					dBOBBPFKBFN.PKBKGFGNFBL(0u);
					dBOBBPFKBFN.ILNKJDLPCLL(!flag);
				}
				else
				{
					dBOBBPFKBFN.PKBKGFGNFBL(num3);
				}
				dBOBBPFKBFN.GHFBIPNAGJM(NGADOECMJMP: false);
			}
		}

		protected bool KEJOEGOGMBA()
		{
			List<uint> list = new List<uint>();
			IEFKNIDHEFJ(list);
			return list.Count > 0;
		}

		public virtual void JDMEPMBCMDL()
		{
		}

		public virtual bool MPPLOHPENNI()
		{
			if (ADLMBONPCGK?.ECKHLPHGMAA != null && ADLMBONPCGK.ECKHLPHGMAA.BJHIGAPDGBP != 0L)
			{
				return !string.IsNullOrEmpty(ADLMBONPCGK.ECKHLPHGMAA.EFBNCCHMFCE);
			}
			return false;
		}

		public virtual bool GFEOGEHONLO()
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}

		public virtual void FKLDFEAANNH()
		{
			if (ADLMBONPCGK == null || OIAPNLFMIFI == null)
			{
				return;
			}
			if (GDKMOCDCIAP == IIHJOOOFPJD.FDODPNKJOIB.ShopBuy)
			{
				GMDMEGELNOM.FOGKFOPOFEG.text = $"{HOMJKCMHFCE.OEFJKLGKDEC(2001028)}({ADLMBONPCGK.GJFCJGGJDFM}/{ADLMBONPCGK.GJFCJGGJDFM})";
				GMDMEGELNOM.BIAJBBFCOBA.fillAmount = 1f;
				return;
			}
			int num = (int)ADLMBONPCGK.GJFCJGGJDFM;
			int num2 = num;
			if (num != 0)
			{
				if (OIAPNLFMIFI.NJDLDFPBDAJ != null && num > OIAPNLFMIFI.NJDLDFPBDAJ.MIHBFNAANKJ)
				{
					num2 = num - OIAPNLFMIFI.NJDLDFPBDAJ.MIHBFNAANKJ;
				}
				GMDMEGELNOM.FOGKFOPOFEG.text = $"{HOMJKCMHFCE.OEFJKLGKDEC(2001028)}({num2}/{num})";
				GMDMEGELNOM.BIAJBBFCOBA.fillAmount = (float)num2 / (float)num;
			}
		}

		public virtual bool MGPFIIIFBOB()
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}

		public virtual bool ACEELNDDBEC()
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}

		public virtual bool AACAKBHGIHM()
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}

		protected void IEFKNIDHEFJ(List<uint> HOGNMPHKFCO)
		{
			HOGNMPHKFCO.Clear();
			if (OIAPNLFMIFI == null || OIAPNLFMIFI.LPPNHNIELOA == 0 || !Singleton<MHJIIPMGNOD>.Instance.MAMFEAPPODC(OIAPNLFMIFI.LPPNHNIELOA))
			{
				return;
			}
			AFNLIALJFKH dataById = LKPKEOCIFAI.DKDJNIMAIJM.GetDataById(OIAPNLFMIFI.LPPNHNIELOA, ignoreEmpty: true);
			if (dataById != null && dataById.KNBHFLHNPHF != 0)
			{
				HOGNMPHKFCO.Add(dataById.KNBHFLHNPHF);
			}
			CKDBDGAELKE dataById2 = LKPKEOCIFAI.LJMPJECCEHB.GetDataById(OIAPNLFMIFI.LPPNHNIELOA, ignoreEmpty: true);
			RepeatedField<uint> repeatedField = dataById2?.BBPAAABFDGM;
			if (repeatedField == null)
			{
				return;
			}
			uint num = ((OIAPNLFMIFI.PEHCALJNMGF != null) ? OIAPNLFMIFI.PEHCALJNMGF.MLCJMJCOHCL : 0u);
			if (num == 0)
			{
				return;
			}
			for (int i = 0; i < repeatedField.Count; i++)
			{
				uint num2 = repeatedField[i];
				if (num2 != 0 && num2 == num)
				{
					uint num3 = 0u;
					if (dataById2.MHDKLCMDDBA != null && i < dataById2.MHDKLCMDDBA.Count)
					{
						num3 = dataById2.MHDKLCMDDBA[i];
					}
					if ((num3 == 0 || Singleton<FOPPEEBGHKL>.Instance.ONFNJBPPOMK(num3)) && !HOGNMPHKFCO.Contains(num2))
					{
						HOGNMPHKFCO.Add(num2);
					}
				}
			}
		}

		public virtual void ACFOLPLONOE()
		{
			if (MHHFJOCPBBF(OIAPNLFMIFI, GMDMEGELNOM.JDJAHOKBCCJ, GMDMEGELNOM.DMKCAJBIPPC, GMDMEGELNOM.JDOKFKAHKPI))
			{
				GMDMEGELNOM.NLGIMNPKKKE.EJIOKCJNFOL(JMIBAFKJDJF: false);
			}
		}

		public virtual void JBMPOGAECHE()
		{
			if (GMDMEGELNOM.KPFOMCLHNAD == null)
			{
				return;
			}
			List<uint> list = new List<uint>();
			IEFKNIDHEFJ(list);
			for (int i = 0; i < list.Count; i++)
			{
				AIDEPNELMKP dataById = LKPKEOCIFAI.NCGIKCIFDFP.GetDataById(list.get_Item(i));
				if (dataById != null)
				{
					new IGIBKBNINCB(GMDMEGELNOM.KPFOMCLHNAD.GHHMGPGKEBD()).PKBKGFGNFBL(dataById.MOLMKCBPIAH.EFBNCCHMFCE, dataById.LFGKLDPELDJ.EFBNCCHMFCE);
				}
			}
		}

		public virtual void IEDFNGNFJHB()
		{
		}

		protected bool JHPCKPKEOAM()
		{
			if (OIAPNLFMIFI == null || OIAPNLFMIFI.LPPNHNIELOA == 0)
			{
				return false;
			}
			return KPEOEKKBPOE(OIAPNLFMIFI.LPPNHNIELOA) > 0;
		}

		public virtual void PJJBHKALDAK()
		{
		}

		public virtual void CAJOABGFPHK()
		{
		}

		protected bool KOBANKLLPJI()
		{
			if (ADLMBONPCGK != null)
			{
				return ADLMBONPCGK.GFEEDLACBNG != 0;
			}
			return false;
		}

		public virtual bool MIGFBBOHOAM()
		{
			if (ADLMBONPCGK != null)
			{
				return ADLMBONPCGK.OBMPCABEPHF.Count > 0;
			}
			return false;
		}

		public void CHJLEOIHEEN()
		{
			if (GDKMOCDCIAP == IIHJOOOFPJD.FDODPNKJOIB.Repair)
			{
				JJOMPOFPFBP();
			}
			else if (GDKMOCDCIAP == IIHJOOOFPJD.FDODPNKJOIB.ShopBuy)
			{
				KFMKBCJKADH();
			}
			else if (GDKMOCDCIAP == IIHJOOOFPJD.FDODPNKJOIB.ShopSell || GDKMOCDCIAP == IIHJOOOFPJD.FDODPNKJOIB.Decompose || GDKMOCDCIAP == IIHJOOOFPJD.FDODPNKJOIB.AdvanceGun)
			{
				ACFOLPLONOE();
			}
		}

		protected static int KPEOEKKBPOE(uint EICKOKPLAJM)
		{
			_ = 6;
			/*Error near IL_0001: Unknown opcode: 0xEA*/;
		}

		public void PKBKGFGNFBL(NJEDNGHNLKB OIAPNLFMIFI, IIHJOOOFPJD.FDODPNKJOIB GDKMOCDCIAP, BJAGCONLNCK GMDMEGELNOM, IIHJOOOFPJD AGFOOEIJDHF, IIHJOOOFPJD.DNPAJFIGKFA BLBAOLKJKLI)
		{
			if (GMDMEGELNOM != null)
			{
				OEDJAIAEONJ = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(OIAPNLFMIFI.LPPNHNIELOA);
				if (OEDJAIAEONJ != null)
				{
					ADLMBONPCGK = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(OIAPNLFMIFI.LPPNHNIELOA, ignoreEmpty: true);
					this.OIAPNLFMIFI = OIAPNLFMIFI;
					this.GMDMEGELNOM = GMDMEGELNOM;
					this.AGFOOEIJDHF = AGFOOEIJDHF;
					this.GDKMOCDCIAP = GDKMOCDCIAP;
					IBOGKECBFEI = BLBAOLKJKLI;
					GMDMEGELNOM.CHMMHDJODBF();
					EIDIGKDAHNG();
				}
			}
		}

		public virtual void PKHOAFBMKJM()
		{
			if (ADLMBONPCGK == null)
			{
				return;
			}
			foreach (uint item in ADLMBONPCGK.OBMPCABEPHF)
			{
				HPCCMIFMEHI dataById = LKPKEOCIFAI.ICAEELAJGKC.GetDataById(item);
				if (dataById != null)
				{
					CBCLKFGOEII.PEPMIHMHOGF pEPMIHMHOGF = new CBCLKFGOEII.PEPMIHMHOGF(GMDMEGELNOM.GNLKOGDEBLP.GHHMGPGKEBD());
					pEPMIHMHOGF.MEGBENKDIPG(JPKBLHJDOAI.MEKONCAOKFG(dataById.BCHCDGFEOFA), dataById.JMINAJFPGHL);
					if (dataById.MICMKHPPDJB == 1)
					{
						pEPMIHMHOGF.LMLAAJIJLFG(dataById.OKBKLKCKPGJ);
					}
					else
					{
						pEPMIHMHOGF.GHGKLJLNOLJ(dataById.OKBKLKCKPGJ);
					}
					if (dataById.HJODIAIEPCJ != null && !MFOJJCADFLK.FNGCCMMKDEK(dataById.HJODIAIEPCJ))
					{
						pEPMIHMHOGF.HACMGHNIMIE(dataById.HJODIAIEPCJ);
					}
				}
			}
		}

		protected void GJOENLNLCCG()
		{
			if (ADLMBONPCGK != null && ADLMBONPCGK.GFEEDLACBNG != 0)
			{
				float num = (float)LKPKEOCIFAI.PBKDJDIEMAG.HOBGJMDHBEG;
				int num2 = (int)Math.Floor((float)ADLMBONPCGK.GFEEDLACBNG * num);
				GMDMEGELNOM.JDJAHOKBCCJ.text = HOMJKCMHFCE.OEFJKLGKDEC(2001011) + $"({num2}<color=#585959>/{num2})</color>";
				GMDMEGELNOM.JDOKFKAHKPI.fillAmount = 1f;
				GMDMEGELNOM.DMKCAJBIPPC.fillAmount = 1f;
				GMDMEGELNOM.NLGIMNPKKKE.EJIOKCJNFOL(JMIBAFKJDJF: false);
			}
		}

		public virtual bool LHJOAEMDLGE()
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}

		public virtual bool IEDJIMJOEHG()
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}

		public virtual void KFMKBCJKADH()
		{
			if (ADLMBONPCGK != null)
			{
				GMDMEGELNOM.JJAHKHMALCL.EJIOKCJNFOL(JMIBAFKJDJF: false);
				GMDMEGELNOM.JDJAHOKBCCJ.text = HOMJKCMHFCE.OEFJKLGKDEC(2001011) + $"({(int)Math.Floor((double)ADLMBONPCGK.GFEEDLACBNG * LKPKEOCIFAI.PBKDJDIEMAG.HOBGJMDHBEG)}<color=#585959>/{(int)Math.Floor((double)ADLMBONPCGK.GFEEDLACBNG * LKPKEOCIFAI.PBKDJDIEMAG.HOBGJMDHBEG)})</color>";
				GMDMEGELNOM.JDOKFKAHKPI.fillAmount = 1f;
				GMDMEGELNOM.DMKCAJBIPPC.fillAmount = 1f;
				GMDMEGELNOM.NLGIMNPKKKE.EJIOKCJNFOL(JMIBAFKJDJF: false);
			}
		}

		protected void EAADHHBDIPH()
		{
			if (OIAPNLFMIFI == null || GMDMEGELNOM.CJEBHIMIEIC == null)
			{
				return;
			}
			int num = MHJIIPMGNOD.GMLIHOJGGNB(OIAPNLFMIFI);
			for (int i = 0; i < num; i++)
			{
				uint num2 = MHJIIPMGNOD.BOCFAOLPCHD(OIAPNLFMIFI, i);
				if (num2 == 0)
				{
					continue;
				}
				CLCJGFIDCEL dataById = LKPKEOCIFAI.HAKGEHAHPBD.GetDataById(num2);
				if (dataById?.JECGNLBOHDK == null)
				{
					continue;
				}
				for (int j = 0; j < dataById.JECGNLBOHDK.Count; j++)
				{
					uint num3 = dataById.JECGNLBOHDK[j];
					if (num3 != 0)
					{
						AIDEPNELMKP dataById2 = LKPKEOCIFAI.NCGIKCIFDFP.GetDataById(num3);
						if (dataById2 != null)
						{
							new CBCLKFGOEII.NOEANKOHNJB(GMDMEGELNOM.CJEBHIMIEIC.GHHMGPGKEBD()).MEGBENKDIPG(dataById2.LFGKLDPELDJ.EFBNCCHMFCE);
						}
					}
				}
			}
		}

		public virtual void JJOMPOFPFBP()
		{
		}

		public virtual bool EONNDCAGHMH()
		{
			if (ADLMBONPCGK != null)
			{
				return ADLMBONPCGK.GJFCJGGJDFM != 0;
			}
			return false;
		}

		public virtual bool CGMHIKNOBGK()
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}

		public virtual void CFICCADAICH()
		{
		}
	}

	public class CDDEFAPBNKB : MKDNIIHBJJO
	{
		public override bool CGMHIKNOBGK()
		{
			EBDDOFJKHPB eBDDOFJKHPB = KEKBMBDLNEB(OIAPNLFMIFI);
			if (eBDDOFJKHPB?.NOMENHIKNNL != null)
			{
				return eBDDOFJKHPB.NOMENHIKNNL.OMLJOLDNBOE.Count > 0;
			}
			return false;
		}

		public override void CFICCADAICH()
		{
			EBDDOFJKHPB eBDDOFJKHPB = KEKBMBDLNEB(OIAPNLFMIFI);
			if (eBDDOFJKHPB?.NOMENHIKNNL == null)
			{
				return;
			}
			List<MHJIIPMGNOD.KHCACHCHBKD> list = new List<MHJIIPMGNOD.KHCACHCHBKD>();
			MHJIIPMGNOD.MKKJAEMBPBB(eBDDOFJKHPB.NOMENHIKNNL.OMLJOLDNBOE, eBDDOFJKHPB.NOMENHIKNNL.DNKINNAGKKE, list);
			MHJIIPMGNOD.LMALPLIFEDJ(list);
			if (list.Count == 0)
			{
				GMDMEGELNOM.GABCOLNABEA.EJIOKCJNFOL(JMIBAFKJDJF: false);
				return;
			}
			for (int i = 0; i < list.Count; i++)
			{
				MHJIIPMGNOD.KHCACHCHBKD kHCACHCHBKD = list.get_Item(i);
				new IPEAPGEGGHD(GMDMEGELNOM.EBDMDODDBMM.GHHMGPGKEBD()).PKBKGFGNFBL(kHCACHCHBKD.DLKKBCBFDIO.LNCOPPOEFLL.EFBNCCHMFCE, MHJIIPMGNOD.CBLFCCPEIII((KPNIDJECOML)kHCACHCHBKD.DLKKBCBFDIO.IHCHOJFOAAJ, kHCACHCHBKD.DNKINNAGKKE));
			}
		}

		private unsafe static EBDDOFJKHPB KEKBMBDLNEB(NJEDNGHNLKB HDELOEJHKGP)
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_0027: Invalid comparison between Unknown and I
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Invalid comparison between Unknown and F4
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_0027: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
			{
				if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
				{
					if (/*Error near IL_0005: Stack underflow*/ * /*Error near IL_0005: Stack underflow*/== /*Error near IL_0005: ldloc 3 (out-of-bounds)*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((float)/*Error near IL_0012: Stack underflow*/ > 3.1828035E-30f)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_0017: Stack underflow*/ != 0)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_001c: Stack underflow*/ >= /*Error near IL_001c: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_001c: stloc 2 (out-of-bounds)*/;
					if (/*Error near IL_001f: Stack underflow*/ > /*Error near IL_001f: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0024: Stack underflow*/ == /*Error near IL_0024: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					IntPtr intPtr = (nint)((Array)(/*Error near IL_0025: Stack underflow*/ * /*Error near IL_0025: Stack underflow*/)).LongLength;
					if ((nint)/*Error near IL_0029: Stack underflow*/ < (nint)intPtr)
					{
						/*Error: Invalid branch target*/;
					}
					if (2u != 0)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0036: Stack underflow*/ <= /*Error near IL_002f: ldarga 53 (out-of-bounds)*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0036: Invalid branch target*/;
				}
				/*Error near IL_0039: Metadata token must be either a methoddef, memberref or methodspec*/;
			}
			*(_003F*)(nint)/*Error near IL_001b: Stack underflow*/ = /*Error near IL_001b: Stack underflow*/;
			_ = ((Array)/*Error near IL_001c: Stack underflow*/).LongLength;
			/*Error near IL_001c: stloc 2 (out-of-bounds)*/;
			if (/*Error near IL_001f: Stack underflow*/ > /*Error near IL_001f: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0024: Stack underflow*/ == /*Error near IL_0024: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			IntPtr intPtr2 = (nint)((Array)(/*Error near IL_0025: Stack underflow*/ * /*Error near IL_0025: Stack underflow*/)).LongLength;
			if ((nint)/*Error near IL_0029: Stack underflow*/ < (nint)intPtr2)
			{
				/*Error: Invalid branch target*/;
			}
			if (2u != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0036: Stack underflow*/ <= /*Error near IL_002f: ldarga 53 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0036: Invalid branch target*/;
		}
	}

	public class ODKANIJMFDF : MKDNIIHBJJO
	{
		public override void JDMEPMBCMDL()
		{
			if (ADLMBONPCGK == null)
			{
				return;
			}
			uint num = ADLMBONPCGK.EIJHCFIFEOE.KBPCOLMMOPB();
			HNOFFIFIPPD dataById = LKPKEOCIFAI.EDOIMEFIFAG.GetDataById(num);
			if (dataById != null && dataById.AMOOGBFOCCJ != 0)
			{
				AIDEPNELMKP dataById2 = LKPKEOCIFAI.NCGIKCIFDFP.GetDataById(dataById.AMOOGBFOCCJ);
				if (dataById2 != null)
				{
					new CBCLKFGOEII.NOEANKOHNJB(GMDMEGELNOM.CJEBHIMIEIC.GHHMGPGKEBD()).MEGBENKDIPG(dataById2.LFGKLDPELDJ.EFBNCCHMFCE);
				}
			}
		}

		public override bool IEDJIMJOEHG()
		{
			if (ADLMBONPCGK == null)
			{
				return false;
			}
			uint num = ADLMBONPCGK.EIJHCFIFEOE.KBPCOLMMOPB();
			HNOFFIFIPPD dataById = LKPKEOCIFAI.EDOIMEFIFAG.GetDataById(num);
			if (dataById == null)
			{
				return false;
			}
			return dataById.AMOOGBFOCCJ != 0;
		}

		public override void CFICCADAICH()
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		}

		public override bool CGMHIKNOBGK()
		{
			return true;
		}
	}

	public class AHAAGNENBNC : MKDNIIHBJJO
	{
		public override void CFICCADAICH()
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		}

		public override void JDMEPMBCMDL()
		{
			FFMPPACFNIL dataById = LKPKEOCIFAI.FODNMOCLAPK.GetDataById(OIAPNLFMIFI.LPPNHNIELOA);
			if (dataById != null && dataById.LCGKCLFGIBA != 0)
			{
				AIDEPNELMKP dataById2 = LKPKEOCIFAI.NCGIKCIFDFP.GetDataById(dataById.LCGKCLFGIBA);
				if (dataById2 != null)
				{
					new CBCLKFGOEII.NOEANKOHNJB(GMDMEGELNOM.CJEBHIMIEIC.GHHMGPGKEBD()).MEGBENKDIPG(dataById2.LFGKLDPELDJ.EFBNCCHMFCE);
				}
			}
		}

		public override bool IEDJIMJOEHG()
		{
			FFMPPACFNIL dataById = LKPKEOCIFAI.FODNMOCLAPK.GetDataById(OIAPNLFMIFI.LPPNHNIELOA);
			if (dataById == null)
			{
				return false;
			}
			return dataById.LCGKCLFGIBA != 0;
		}

		public override bool CGMHIKNOBGK()
		{
			return true;
		}
	}

	private static Dictionary<int, MKDNIIHBJJO> NMKDHEIPNII = new Dictionary<int, MKDNIIHBJJO>
	{
		{
			305,
			new IHFODKFDOLJ()
		},
		{
			306,
			new LFKOCIFKJLO()
		},
		{
			337,
			new HJFCMKBIDEM()
		},
		{
			316,
			new MAFAOPGNFDC()
		},
		{
			323,
			new NCIKPOHHHNB()
		},
		{
			318,
			new KBGCHBDGLAI()
		},
		{
			303,
			new AHAAGNENBNC()
		},
		{
			313,
			new AHAAGNENBNC()
		},
		{
			301,
			new ODKANIJMFDF()
		},
		{
			307,
			new CDDEFAPBNKB()
		}
	};

	public Transform IIOABMACGMK;

	internal ScrollRect ODDKEKFADEO;

	internal RectTransform NNECGDPFMLA;

	internal RectTransform EKPMAKDJBBN;

	internal RectTransform FFALBLJFAAO;

	internal RectTransform ALOAIHLOBPB;

	internal ScrollListChild GNLKOGDEBLP;

	internal RectTransform BHKFELNABHN;

	internal RectTransform GABCOLNABEA;

	internal ScrollListChild EBDMDODDBMM;

	internal RectTransform AMEGJGHKJMG;

	internal Text PBLMHPAIIOB;

	internal RectTransform MNBJLOKNFBO;

	internal Text GAPBBEOBNKF;

	internal RectTransform IBGOADLAIBA;

	internal Text BALPIFAECBK;

	internal GFButton NLGIMNPKKKE;

	internal Text JDJAHOKBCCJ;

	internal Text CAMKGILJIKB;

	internal Text HBNIHLEKCIH;

	internal Image JFLDIPPLMDA;

	internal Image JDOKFKAHKPI;

	internal Image DMKCAJBIPPC;

	internal Text HNOGHMMENPH;

	internal RectTransform COMDCHPBOIG;

	internal Text AEKMDMMIAKO;

	internal RectTransform PMDODLIHCME;

	internal RectTransform JJAHKHMALCL;

	internal Text FOGKFOPOFEG;

	internal Image BIAJBBFCOBA;

	internal RectTransform PEEJJDLFHDD;

	internal Image FGBCBELLCAI;

	internal SmoothMask PIFBBHACOKM;

	internal ScrollListChild CJEBHIMIEIC;

	internal RectTransform LJOOLLOBHDA;

	internal ScrollListChild EHHIKKNIDLH;

	internal RectTransform EOFEMIFPBAB;

	internal ScrollListChild OEGFHOFBEPO;

	internal RectTransform BMAIFOCOKCA;

	internal ScrollListChild GEMEBPFDDCA;

	internal Text DAIMCMNDIAB;

	internal Text BHEEAJONPDM;

	internal RectTransform CHJEAOGDJPG;

	internal RectTransform CGKKLPKCMJK;

	internal ScrollListChild KPFOMCLHNAD;

	internal RectTransform KIIAMEDCLCA;

	internal ScrollListChild HFHDCFDFEGK;

	internal ScrollListChild AKJHEAMKBFP;

	internal Text ELDJOEIIEKB;

	internal Text JGKEACBIIMI;

	internal RectTransform LDCABDGLCAK;

	public void DOPELFCEDJC()
	{
		ScrollListChild eBDMDODDBMM = EBDMDODDBMM;
		if (eBDMDODDBMM == null)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < eBDMDODDBMM.transform.childCount; i++)
		{
			Transform child = eBDMDODDBMM.transform.GetChild(i);
			if (child != null && child.gameObject.activeSelf)
			{
				num++;
			}
		}
		eBDMDODDBMM.KJKHOEOBEPE(num > 0);
	}

	private void BNAOCPNKJKD()
	{
		if (!(NNECGDPFMLA == null))
		{
			bool jLDANEKNAAH = NNECGDPFMLA.gameObject.activeSelf || (EKPMAKDJBBN != null && EKPMAKDJBBN.gameObject.activeSelf);
			NNECGDPFMLA.parent.KJKHOEOBEPE(jLDANEKNAAH);
			FFALBLJFAAO.KJKHOEOBEPE(jLDANEKNAAH);
			ALOAIHLOBPB.KJKHOEOBEPE(jLDANEKNAAH);
		}
	}

	public void EHJEPNPMMLJ(bool KGLHBNLBMMA)
	{
		CHJEAOGDJPG.KJKHOEOBEPE(KGLHBNLBMMA);
	}

	public void GIOFLMPDLKM(bool KGLHBNLBMMA)
	{
		PMDODLIHCME.KJKHOEOBEPE(KGLHBNLBMMA);
	}

	public BJAGCONLNCK(Transform FMFJBODPOMN)
	{
		CABFAEFNFJI(FMFJBODPOMN);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		ODDKEKFADEO = IIHMKDNGOAA.GetComponent<ScrollRect>();
		Transform transform = IIHMKDNGOAA.Find("Viewport/Content");
		Transform transform2 = transform.Find("GrpProgress/Trans_Durability");
		Transform transform3 = transform2.Find("GrpNum");
		Transform transform4 = transform2.Find("GrpText");
		Transform transform5 = transform2.Find("GrpProgress/Root");
		Transform transform6 = transform5.Find("Trans_GrpMask");
		Transform transform7 = transform.Find("GrpProgress/Trans_UseNumber");
		Transform transform8 = transform.Find("GrpLine2");
		Transform transform9 = transform.Find("GrpLine3");
		Transform transform10 = transform.Find("GrpTag");
		Transform transform11 = transform.Find("GrpMainAttribute");
		Transform transform12 = transform.Find("GrpSource");
		Transform transform13 = transform.Find("GrpWeaponAddition");
		Transform transform14 = transform.Find("GrpDesText");
		Transform transform15 = transform.Find("GrpEffect");
		Transform transform16 = transform.Find("GrpPlugin");
		Transform transform17 = transform.Find("GrpPluginEffect");
		Transform transform18 = transform.Find("GrpPluginGain");
		Transform transform19 = transform.Find("GrpAdvanceGun");
		Transform transform20 = transform.Find("GrpAdvanceGunSkill");
		Transform transform21 = transform.Find("GrpAdvanceGunEffect");
		NNECGDPFMLA = transform2 as RectTransform;
		EKPMAKDJBBN = transform7 as RectTransform;
		FFALBLJFAAO = transform8 as RectTransform;
		ALOAIHLOBPB = transform9 as RectTransform;
		GNLKOGDEBLP = transform10.GetComponent<ScrollListChild>();
		BHKFELNABHN = transform15 as RectTransform;
		GABCOLNABEA = transform11 as RectTransform;
		EBDMDODDBMM = transform11.Find("GrpMainAttributeList").GetComponent<ScrollListChild>();
		AMEGJGHKJMG = transform12 as RectTransform;
		PBLMHPAIIOB = transform12.Find("GrpDes/Text_Des").GetComponent<Text>();
		MNBJLOKNFBO = transform13 as RectTransform;
		GAPBBEOBNKF = transform13.Find("GrpText/GrpLv/Text_Lv").GetComponent<Text>();
		IBGOADLAIBA = transform14 as RectTransform;
		BALPIFAECBK = transform14.Find("GrpDes/Text_Des").GetComponent<Text>();
		NLGIMNPKKKE = transform4.Find("GrpBtnDetails/Btn_Details").GetComponent<GFButton>();
		JDJAHOKBCCJ = transform4.Find("Trans_NameNormal").GetComponent<Text>();
		CAMKGILJIKB = transform4.Find("Trans_NameNotHarm").GetComponent<Text>();
		HBNIHLEKCIH = transform4.Find("Trans_NameMax").GetComponent<Text>();
		JFLDIPPLMDA = transform5.Find("Img_MaxBar").GetComponent<Image>();
		JDOKFKAHKPI = transform5.Find("Img_NowMaxBar").GetComponent<Image>();
		DMKCAJBIPPC = transform5.Find("Img_Bar").GetComponent<Image>();
		HNOGHMMENPH = transform3.Find("Text_Num").GetComponent<Text>();
		COMDCHPBOIG = transform3.Find("Trans_NewDurability") as RectTransform;
		AEKMDMMIAKO = COMDCHPBOIG.Find("Text_Num").GetComponent<Text>();
		PMDODLIHCME = transform10 as RectTransform;
		JJAHKHMALCL = transform3 as RectTransform;
		FOGKFOPOFEG = transform7.Find("GrpText/TextName").GetComponent<Text>();
		BIAJBBFCOBA = transform7.Find("GrpProgressBar/Img_ProgressBarBefore").GetComponent<Image>();
		PEEJJDLFHDD = transform6 as RectTransform;
		FGBCBELLCAI = transform6.Find("Img_ReduceBar").GetComponent<Image>();
		PIFBBHACOKM = transform6.GetComponent<SmoothMask>();
		CJEBHIMIEIC = transform15.Find("GrpDesList").GetComponent<ScrollListChild>();
		LJOOLLOBHDA = transform16 as RectTransform;
		EHHIKKNIDLH = transform16.Find("GrpPluginItem").GetComponent<ScrollListChild>();
		EOFEMIFPBAB = transform17 as RectTransform;
		OEGFHOFBEPO = transform17.Find("GrpDesList").GetComponent<ScrollListChild>();
		BMAIFOCOKCA = transform18 as RectTransform;
		GEMEBPFDDCA = transform18.Find("GrpPluginGainList").GetComponent<ScrollListChild>();
		DAIMCMNDIAB = transform16.Find("GrpText/TextName").GetComponent<Text>();
		BHEEAJONPDM = transform16.Find("GrpName/Text_Name").GetComponent<Text>();
		CHJEAOGDJPG = transform19 as RectTransform;
		CGKKLPKCMJK = transform20 as RectTransform;
		if (transform20 != null)
		{
			KPFOMCLHNAD = transform20.GetComponent<ScrollListChild>();
		}
		KIIAMEDCLCA = transform21 as RectTransform;
		if (transform19 != null)
		{
			ELDJOEIIEKB = transform19.Find("GrpText/Text_Name")?.GetComponent<Text>();
			HFHDCFDFEGK = transform19.Find("GrpItemInfo/GrpItemList")?.GetComponent<ScrollListChild>();
		}
		if (transform21 != null)
		{
			LDCABDGLCAK = transform21.Find("GrpText") as RectTransform;
			JGKEACBIIMI = transform21.Find("GrpText/TextName")?.GetComponent<Text>();
			AKJHEAMKBFP = transform21.Find("GrpDesList")?.GetComponent<ScrollListChild>();
		}
	}

	public void LLKKLGIOMMI(NJEDNGHNLKB OIAPNLFMIFI, IIHJOOOFPJD.FDODPNKJOIB GDKMOCDCIAP, IIHJOOOFPJD.DNPAJFIGKFA BLBAOLKJKLI, IIHJOOOFPJD AGFOOEIJDHF)
	{
		if (OIAPNLFMIFI == null)
		{
			return;
		}
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(OIAPNLFMIFI.LPPNHNIELOA);
		if (dataById != null)
		{
			if (NMKDHEIPNII.TryGetValue(dataById.NLCEOGLCJCH, out var value))
			{
				value.PKBKGFGNFBL(OIAPNLFMIFI, GDKMOCDCIAP, this, AGFOOEIJDHF, BLBAOLKJKLI);
			}
			else
			{
				new MKDNIIHBJJO().PKBKGFGNFBL(OIAPNLFMIFI, GDKMOCDCIAP, this, AGFOOEIJDHF, BLBAOLKJKLI);
			}
			BNAOCPNKJKD();
		}
	}

	[CompilerGenerated]
	private void BKDJDDIMEKJ(object BPHHALPPCME)
	{
		ODDKEKFADEO.verticalNormalizedPosition = 1f;
	}

	public void MHEEICBDOEE()
	{
	}

	public void CHMMHDJODBF()
	{
		NNECGDPFMLA.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		NNECGDPFMLA.KJKHOEOBEPE(JLDANEKNAAH: false);
		EKPMAKDJBBN.KJKHOEOBEPE(JLDANEKNAAH: false);
		FFALBLJFAAO.KJKHOEOBEPE(JLDANEKNAAH: false);
		ALOAIHLOBPB.KJKHOEOBEPE(JLDANEKNAAH: false);
		BHKFELNABHN.KJKHOEOBEPE(JLDANEKNAAH: false);
		GABCOLNABEA.KJKHOEOBEPE(JLDANEKNAAH: false);
		MNBJLOKNFBO.KJKHOEOBEPE(JLDANEKNAAH: false);
		PMDODLIHCME.KJKHOEOBEPE(JLDANEKNAAH: false);
		AMEGJGHKJMG.KJKHOEOBEPE(JLDANEKNAAH: false);
		JJAHKHMALCL.KJKHOEOBEPE(JLDANEKNAAH: false);
		PEEJJDLFHDD.KJKHOEOBEPE(JLDANEKNAAH: false);
		LJOOLLOBHDA.KJKHOEOBEPE(JLDANEKNAAH: false);
		EOFEMIFPBAB.KJKHOEOBEPE(JLDANEKNAAH: false);
		BMAIFOCOKCA.KJKHOEOBEPE(JLDANEKNAAH: false);
		CHJEAOGDJPG.KJKHOEOBEPE(JLDANEKNAAH: false);
		CGKKLPKCMJK.KJKHOEOBEPE(JLDANEKNAAH: false);
		KIIAMEDCLCA.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (ODDKEKFADEO != null)
		{
			Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object BPHHALPPCME) =>
			{
				ODDKEKFADEO.verticalNormalizedPosition = 1f;
			});
		}
		foreach (ScrollListChild item in new List<ScrollListChild> { GNLKOGDEBLP, EBDMDODDBMM, CJEBHIMIEIC, EHHIKKNIDLH, OEGFHOFBEPO, GEMEBPFDDCA, HFHDCFDFEGK, AKJHEAMKBFP, KPFOMCLHNAD })
		{
			if (item == null)
			{
				continue;
			}
			foreach (Transform item2 in item.transform)
			{
				if (item2.gameObject.activeSelf)
				{
					item2.KJKHOEOBEPE(JLDANEKNAAH: false);
					UnityEngine.Object.Destroy(item2.gameObject);
				}
			}
		}
	}

	public void GHLDBMEJCLN(bool KGLHBNLBMMA)
	{
		if (!(GABCOLNABEA == null))
		{
			GABCOLNABEA.Find("GrpText").KJKHOEOBEPE(KGLHBNLBMMA);
		}
	}

	public void EGOFGKOKMDB(bool KGLHBNLBMMA)
	{
		if (!(NNECGDPFMLA == null))
		{
			NNECGDPFMLA.KJKHOEOBEPE(KGLHBNLBMMA);
			BNAOCPNKJKD();
		}
	}

	public static bool MHHFJOCPBBF(NJEDNGHNLKB OIAPNLFMIFI, Text JFHFEMNCJFF, Image CLNILFOMDCL, Image NLIPDAMOOOE)
	{
		if (OIAPNLFMIFI == null || JFHFEMNCJFF == null || CLNILFOMDCL == null || NLIPDAMOOOE == null)
		{
			return false;
		}
		CMEANPILAEG dataById = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(OIAPNLFMIFI.LPPNHNIELOA, ignoreEmpty: true);
		if (dataById == null || dataById.GFEEDLACBNG == 0)
		{
			return false;
		}
		int num = OIAPNLFMIFI.JIJPHBCMPGO();
		int num2 = OIAPNLFMIFI.JDCCMEEPBMJ();
		double num3 = LKPKEOCIFAI.PBKDJDIEMAG.HOBGJMDHBEG;
		JFHFEMNCJFF.text = HOMJKCMHFCE.OEFJKLGKDEC(2001011) + $"({(int)Math.Floor((double)num2 * num3)}<color=#585959>/{(int)Math.Floor((double)num * num3)})</color>";
		NLIPDAMOOOE.fillAmount = (float)num / (float)dataById.GFEEDLACBNG;
		CLNILFOMDCL.fillAmount = (float)num2 / (float)dataById.GFEEDLACBNG;
		return true;
	}
}
