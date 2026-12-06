using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using GF2.FixedMath;
using LogEngine;
using UnityEngine;

public class ICNKKIBOOAG
{
	public class NMIEEMMOGEP
	{
		private struct FBKFCAJNGCF
		{
			public FPMEMJGMAJF EKNGGLBKLLF;

			public int FKDGELDHGHP;

			public string DAHALLJDAKL;
		}

		private uint PNDLHOPEPDH;

		private uint DNBJLAGFMHB;

		private bool CHFBOEEFIPB;

		private uint LHEPECFJKCB;

		private uint JBJKAMEGPLC;

		private bool FDIIJBPOLJK;

		private long MHDKHEDCGPJ;

		private readonly Stopwatch FDLNLFMDEBB = new Stopwatch();

		private uint EGKCHBGEJCA;

		private PNJKHCPAPLG FPMLGFPIDDI;

		private Queue<NKMHBGCEJKM> DEACMKOCNLI;

		private CIOJINGFKPP FOMMMLCOMEN;

		private OHJCFDMMDFN LMNKCDKOFIM;

		public readonly ENEIJCLMEKG DOEOEJNCDHJ;

		public const int NHIBNCBECEC = 2000;

		public const int NIALAPGNLCB = 300;

		public const int MAEFOLCEGAC = 300;

		internal static bool OECCIEKONDD = true;

		private IHHBDHENHNO BIDAOKJLHHC;

		private AJKNCHEJGEA NKAEDIJMIBJ;

		private bool KFJBILDGMPJ;

		private uint BDNDOMHPAOD;

		private bool OCLIMBALAJF;

		private int EBEGKIPIFMF;

		private List<FBKFCAJNGCF> ALCGOEMIBHM = new List<FBKFCAJNGCF>(8);

		private readonly CMCCFGIMAEE DKHJOAHEHJO = new CMCCFGIMAEE();

		private const long DCHIEDOPEOB = 16L;

		public uint ENIPBCKKFFB => EGKCHBGEJCA;

		internal CMCCFGIMAEE PNDOMLBMJHC => DKHJOAHEHJO;

		internal bool NFNGGFIAHMF => DMAIBPDOCDD.GLGAAMDOICB?.CJMIODAMPAK ?? false;

		private bool AHCMGHLIPGN => ACICDLHOIDK.MPECJJEOJEI != 0;

		private float EIADCFHFEKE => (float)PNDLHOPEPDH / 1000f;

		public TDarKovOperationSend LBNEBCGOFEG<TDarKovOperationSend>() where TDarKovOperationSend : CJPBKHCEOHB, new()
		{
			TDarKovOperationSend val = FOMMMLCOMEN.CPHAJOBJLKL<TDarKovOperationSend>();
			LIMCBNNFDOJ(val);
			return val;
		}

		public void JMLKFCHANJE()
		{
			PHAMBNPEHFF.DGONAJCENOE();
			KJNFLOPIICB();
			try
			{
				FPMLGFPIDDI.GDDMCBKGHCA(GPAMNKMLKMG: false);
			}
			finally
			{
				DPMNNDLMEKJ();
			}
		}

		private void BHMJADMMANG()
		{
			if (KFJBILDGMPJ)
			{
				BIDAOKJLHHC.NIJCKENBIHJ();
			}
			else
			{
				if (!BIDAOKJLHHC.DGNIOFIBODL)
				{
					return;
				}
				if (!NFNGGFIAHMF)
				{
					BIDAOKJLHHC.NIJCKENBIHJ();
					return;
				}
				List<IHHBDHENHNO.IIEBCMCIJIG> list = BIDAOKJLHHC.IKHMEBMEGGK(AHCMGHLIPGN);
				FDCOPLDGOMO(list);
				if (list.Count != 0)
				{
					DKIJCLFDOCJ(list);
				}
			}
		}

		private void NBAOBBEDELA(AIPBLAMJKAE FJIJPJEHALB)
		{
			_ = FJIJPJEHALB.LPPHEOJGKCO;
			BAHDMNOPHGH bAHDMNOPHGH = LMNKCDKOFIM.GMBACJEEACH();
			LIMCBNNFDOJ(bAHDMNOPHGH);
			bAHDMNOPHGH.COLDJCAAFOG(FJIJPJEHALB);
			KNNGIKHOMDP kNNGIKHOMDP = new KNNGIKHOMDP(DMIHKOCAINA.CPBCCELOMJJ?.HIAOJFFNJJP);
			DIIDLPJHJEO(bAHDMNOPHGH);
			kNNGIKHOMDP.OFCHJEBIIKP(OCCKGIHAAML.OpAck);
		}

		private void DKIJCLFDOCJ(List<IHHBDHENHNO.IIEBCMCIJIG> IINEHHIDJBB)
		{
			int num = 0;
			bool flag = false;
			for (int i = 0; i < IINEHHIDJBB.Count; i++)
			{
				if (IINEHHIDJBB.get_Item(i).LOICCCNFFCA != null && IINEHHIDJBB.get_Item(i).LOICCCNFFCA.EPEONHAPBCG)
				{
					if (i > num)
					{
						MFEJENNKHNB(IINEHHIDJBB.GetRange(num, i - num));
					}
					MFEJENNKHNB(IINEHHIDJBB.GetRange(i, 1));
					num = i + 1;
					flag = true;
				}
			}
			if (!flag)
			{
				MFEJENNKHNB(IINEHHIDJBB);
			}
			else if (num < IINEHHIDJBB.Count)
			{
				MFEJENNKHNB(IINEHHIDJBB.GetRange(num, IINEHHIDJBB.Count - num));
			}
		}

		public void BGEOHDGJPOC()
		{
			KAIODCAECCC();
			FOMMMLCOMEN.BGEOHDGJPOC();
			LMNKCDKOFIM.BGEOHDGJPOC();
		}

		private void EBFFMGAMCAD()
		{
			KJNFLOPIICB();
			try
			{
				KOFLGCIOGBB();
			}
			finally
			{
				DPMNNDLMEKJ();
			}
		}

		public NMIEEMMOGEP()
		{
			FPMLGFPIDDI = new PNJKHCPAPLG(DKHJOAHEHJO);
			DEACMKOCNLI = new Queue<NKMHBGCEJKM>(10);
			DOEOEJNCDHJ = new ENEIJCLMEKG();
			FOMMMLCOMEN = new CIOJINGFKPP();
			LMNKCDKOFIM = new OHJCFDMMDFN();
			BIDAOKJLHHC = new IHHBDHENHNO((CJPBKHCEOHB s) =>
			{
				s.GCOIBHGFMOC();
			});
			Singleton<OLOPEGPBALI>.Instance.DEFAPKIAIML<AIPBLAMJKAE>(AFKDMDMGOAJ.MsgScDarkovOp, NBAOBBEDELA);
		}

		public bool KACFPBGMEPG<TDarKovOperationSend>(TDarKovOperationSend MEOJCIHJJNN) where TDarKovOperationSend : CJPBKHCEOHB
		{
			if (KFJBILDGMPJ)
			{
				if (MEOJCIHJJNN is PGMKEDJOELM pGMKEDJOELM)
				{
					pGMKEDJOELM.DGIBEADBNLC("AdmissionBlocked reason=OperationSysClosed");
				}
				MEOJCIHJJNN?.GCOIBHGFMOC();
				return false;
			}
			EBFFMGAMCAD();
			if (MEOJCIHJJNN.EPEONHAPBCG && BIDAOKJLHHC.DGNIOFIBODL)
			{
				GJEMGJGPNAJ();
			}
			CMPOAHIFIBA cMPOAHIFIBA;
			try
			{
				cMPOAHIFIBA = MEOJCIHJJNN.IBFNLPOKECA();
			}
			catch (Exception arg)
			{
				LoggerHelper.Error($"[DarKovOp] TryExecute 异常 type={MEOJCIHJJNN.GetType().Name}\n{arg}");
				MEOJCIHJJNN.GCOIBHGFMOC();
				return false;
			}
			switch (cMPOAHIFIBA)
			{
			case CMPOAHIFIBA.Forbid:
				MEOJCIHJJNN.GCOIBHGFMOC();
				return false;
			case CMPOAHIFIBA.LocalOnly:
				MEOJCIHJJNN.JLMICOGNMBA(GLMMPCMMOAN.LocalOnly, null, JMHJIGNADOP.FGKDCDDGFPB.PFDEDHDHDGC.Normal);
				MEOJCIHJJNN.GCOIBHGFMOC();
				return true;
			default:
				if (MEOJCIHJJNN.EPEONHAPBCG || MEOJCIHJJNN.KCLLOMLOGLL)
				{
					GJEMGJGPNAJ();
				}
				return true;
			}
		}

		public bool DGCEFLMMBHK(uint ALOAMFEFOGN, out int MDHBGKDNBIA, out int ODOOLIEKIBE, out int BBBMLJFNKPB)
		{
			return BIDAOKJLHHC.DGCEFLMMBHK(ALOAMFEFOGN, out MDHBGKDNBIA, out ODOOLIEKIBE, out BBBMLJFNKPB);
		}

		private void LIMCBNNFDOJ(ICNKKIBOOAG MEOJCIHJJNN)
		{
			MEOJCIHJJNN.JEHJMALFIAP = this;
		}

		public void PJPBPFOKGPP<TDarKovOperationSend>(TDarKovOperationSend MEOJCIHJJNN) where TDarKovOperationSend : CJPBKHCEOHB
		{
			FOMMMLCOMEN.GCOIBHGFMOC(MEOJCIHJJNN);
		}

		private void KHGFDFIMKFJ(object NAPOICNDPCB)
		{
			KJNFLOPIICB();
			try
			{
				long eABCADAOLGF = NBGBKMLCCMI();
				FPMLGFPIDDI.MDNPDCJPFFO(eABCADAOLGF, 2000L);
				FPMLGFPIDDI.EIJKEGCGHJP(eABCADAOLGF, 300);
				if (BIDAOKJLHHC.DGNIOFIBODL)
				{
					GJEMGJGPNAJ();
				}
			}
			catch (Exception arg)
			{
				LoggerHelper.Error($"[DarKovOp] 挤压/超时清扫异常\n{arg}");
			}
			finally
			{
				NKAEDIJMIBJ?.ACKDNDALPJL(NMNMNHLIDEH());
				DPMNNDLMEKJ();
			}
		}

		private void KOFLGCIOGBB()
		{
			long eABCADAOLGF = NBGBKMLCCMI();
			FPMLGFPIDDI.MDNPDCJPFFO(eABCADAOLGF, 2000L);
			while (DEACMKOCNLI.Count > 0)
			{
				if (DEACMKOCNLI.Dequeue() is BAHDMNOPHGH bAHDMNOPHGH)
				{
					if (LEPKEAGPBKO.JEKKLONAJKK)
					{
						LEPKEAGPBKO.CMHFCBLMKEL($"AckTrace seq={bAHDMNOPHGH.IAFJDOGNNLM.CKGCAOMHEGM} results={bAHDMNOPHGH.BCPKHBFOPCD} batches={FPMLGFPIDDI.NALBNEIPEFA}");
					}
					FPMLGFPIDDI.KPLGDDEOFEJ(bAHDMNOPHGH.IAFJDOGNNLM.CKGCAOMHEGM, bAHDMNOPHGH, eABCADAOLGF, HCGIDICFNGM.CPBCCELOMJJ);
					bAHDMNOPHGH.GCOIBHGFMOC();
				}
			}
			if (FPMLGFPIDDI.BOJPBKKAMKH > 300)
			{
				LoggerHelper.Error($"[DarKovOp] waiting queue over {300} ops after acks, expiring all unacked batches");
				DPGMNNBHIID();
			}
			else
			{
				FPMLGFPIDDI.EIJKEGCGHJP(eABCADAOLGF, 300);
			}
		}

		public void KBEJJBLILMO(uint ALOAMFEFOGN, Vector3 OPADFCOKLIM, Quaternion LLKOLAIIBDB, JKALMNLNOGN DCNCKLOKFJM)
		{
			if (!KFJBILDGMPJ && !IJDJMLLMIBM(ALOAMFEFOGN))
			{
				EBFFMGAMCAD();
				CDHDNPIGLFM(ALOAMFEFOGN, OPADFCOKLIM, LLKOLAIIBDB, DCNCKLOKFJM);
			}
		}

		public void AIJDIPCBEKJ(JMHJIGNADOP MEOJCIHJJNN, CJPBKHCEOHB KDGDMMJAFJI)
		{
			BIDAOKJLHHC.LDLOOKIHCMO(MEOJCIHJJNN, KDGDMMJAFJI);
		}

		private void GJEMGJGPNAJ()
		{
			KJNFLOPIICB();
			try
			{
				BHMJADMMANG();
			}
			finally
			{
				DPMNNDLMEKJ();
			}
		}

		public void GGJHMGFJIFA(FPMEMJGMAJF JJKNCOLEFOO = null)
		{
			if (KFJBILDGMPJ)
			{
				JJKNCOLEFOO?.Invoke(-1000001);
				return;
			}
			if (BIDAOKJLHHC.DGNIOFIBODL)
			{
				GJEMGJGPNAJ();
			}
			JJKNCOLEFOO?.Invoke(-1000001);
		}

		private void CDHDNPIGLFM(uint ALOAMFEFOGN, Vector3 OPADFCOKLIM, Quaternion LLKOLAIIBDB, JKALMNLNOGN DCNCKLOKFJM)
		{
			GMHPHGGHCAL gMHPHGGHCAL = DMAIBPDOCDD.DDIEJIKCEEN;
			if (gMHPHGGHCAL == null || !gMHPHGGHCAL.NJNAICOMIBM(ALOAMFEFOGN, out var DKCCIKDMMLJ) || DKCCIKDMMLJ == null || DKCCIKDMMLJ.FEFHBDAHJNK?.HLPEHODEAKL != true)
			{
				int num = fix64.KPIDMNAKHIJ(fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(OPADFCOKLIM.x), JDOHLMPODPI.HHFMPOOCNNB));
				int num2 = fix64.KPIDMNAKHIJ(fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(OPADFCOKLIM.y), JDOHLMPODPI.HHFMPOOCNNB));
				int num3 = fix64.KPIDMNAKHIJ(fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(OPADFCOKLIM.z), JDOHLMPODPI.HHFMPOOCNNB));
				int num4 = fix64.KPIDMNAKHIJ(fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(LLKOLAIIBDB.eulerAngles.y), JDOHLMPODPI.HHFMPOOCNNB));
				if (!BIDAOKJLHHC.IMBPLIOLFFO(ALOAMFEFOGN, num, num2, num3, num4, DCNCKLOKFJM))
				{
					JMHJIGNADOP jMHJIGNADOP = new JMHJIGNADOP
					{
						LPMBHAJLHEI = new OKIGDJPMENJ()
					};
					jMHJIGNADOP.LPMBHAJLHEI.FEEJPOONKEC.Add(new PDFENGHFFEP
					{
						ACIBPBNJPFD = ALOAMFEFOGN,
						BMPKMJAHGJB = new BNDOBNBJFBP
						{
							IKJFNPEOLAC = num,
							GDHJNDIODKJ = num2,
							EBPAPNPPMIB = num3,
							IONGNCKDGBP = num4
						},
						JDDACDPACHN = DCNCKLOKFJM
					});
					PILGEPCGFFN pILGEPCGFFN = LBNEBCGOFEG<PILGEPCGFFN>();
					pILGEPCGFFN?.HJPMEMJFBLG();
					BIDAOKJLHHC.KBEJJBLILMO(ALOAMFEFOGN, jMHJIGNADOP, pILGEPCGFFN);
				}
			}
		}

		public uint MGFFHDFKDFA()
		{
			if (DMAIBPDOCDD.GLGAAMDOICB != null && DMAIBPDOCDD.GLGAAMDOICB.PHBCILAELOM(out var OOAENABFEOF))
			{
				if (OOAENABFEOF > DNBJLAGFMHB)
				{
					DNBJLAGFMHB = OOAENABFEOF;
				}
				else if (OOAENABFEOF < DNBJLAGFMHB)
				{
					OPGEMJGJBOP.MKDOAJAIFLE(OOAENABFEOF, DNBJLAGFMHB);
				}
				return DNBJLAGFMHB;
			}
			if (!CHFBOEEFIPB)
			{
				CHFBOEEFIPB = true;
				LoggerHelper.Error("[DarKovOp] 对时未建立, seq_id 以 0 上报, 检查 SC_DarkovLoaded 是否下发四时间戳与 seq_interval_ms");
			}
			return 0u;
		}

		public void PJPBPFOKGPP(BAHDMNOPHGH JFAIPJCDMOA)
		{
			LMNKCDKOFIM.GCOIBHGFMOC(JFAIPJCDMOA);
		}

		internal static bool IJDJMLLMIBM(uint ALOAMFEFOGN)
		{
			return ALOAMFEFOGN == 0;
		}

		private void FDCOPLDGOMO(List<IHHBDHENHNO.IIEBCMCIJIG> IINEHHIDJBB)
		{
			if (HCGIDICFNGM.DOGHIDEMFJP(EGKCHBGEJCA))
			{
				return;
			}
			int num = 0;
			for (int i = 0; i < IINEHHIDJBB.Count; i++)
			{
				CJPBKHCEOHB lOICCCNFFCA = IINEHHIDJBB.get_Item(i).LOICCCNFFCA;
				if (lOICCCNFFCA != null && lOICCCNFFCA.BHMNKNMOPNK)
				{
					LEPKEAGPBKO.CMHFCBLMKEL($"DropStaleCombat 战斗包不属于当前对局 type={lOICCCNFFCA.GetType().Name} seed={EGKCHBGEJCA} current={HCGIDICFNGM.CPBCCELOMJJ}");
					lOICCCNFFCA.GCOIBHGFMOC();
				}
				else
				{
					IINEHHIDJBB.set_Item(num++, IINEHHIDJBB.get_Item(i));
				}
			}
			IINEHHIDJBB.RemoveRange(num, IINEHHIDJBB.Count - num);
		}

		private void DPGMNNBHIID()
		{
			FPMLGFPIDDI.GDDMCBKGHCA(GPAMNKMLKMG: true);
			BIDAOKJLHHC.NIJCKENBIHJ();
			DOEOEJNCDHJ.DLKGHFNBBEP();
		}

		private void KJNFLOPIICB()
		{
			EBEGKIPIFMF++;
		}

		public long NBGBKMLCCMI()
		{
			if (!FDLNLFMDEBB.IsRunning)
			{
				MHDKHEDCGPJ = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
				FDLNLFMDEBB.Restart();
			}
			return MHDKHEDCGPJ + FDLNLFMDEBB.ElapsedMilliseconds;
		}

		private void KIOMEBFMDDJ()
		{
			if (!KFJBILDGMPJ && NKAEDIJMIBJ == null && PNDLHOPEPDH != 0)
			{
				NKAEDIJMIBJ = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(EIADCFHFEKE, KHGFDFIMKFJ, null, -1);
			}
		}

		public void HBHODJPFKLG()
		{
			PHAMBNPEHFF.DGONAJCENOE();
			KJNFLOPIICB();
			try
			{
				FPMLGFPIDDI?.GDDMCBKGHCA(GPAMNKMLKMG: false);
				DOEOEJNCDHJ?.DLKGHFNBBEP();
				DEACMKOCNLI?.Clear();
				BIDAOKJLHHC?.NIJCKENBIHJ();
			}
			finally
			{
				DPMNNDLMEKJ();
			}
		}

		private long AEGPAKPCFJN(uint HKLLLEGIMJE)
		{
			long num = (long)((DMIHKOCAINA.CPBCCELOMJJ?.KFFDPKCLPJH?.JPAMMJKHJGE ?? 0f) * 1000f + 0.5f);
			if (num < 16)
			{
				num = 16L;
			}
			long num2 = HKLLLEGIMJE / 2;
			if (num > num2)
			{
				num = num2;
			}
			return num;
		}

		internal void LMACGKEBCNA(CJPBKHCEOHB KDGDMMJAFJI, KPFPCPAJJCE HHPODBOIGHF)
		{
			if (!BIDAOKJLHHC.BHDIILJPKIO(KDGDMMJAFJI, HHPODBOIGHF, out var ALOAMFEFOGN, out var MHPJPMCFOJJ) || KFJBILDGMPJ)
			{
				return;
			}
			GMHPHGGHCAL gMHPHGGHCAL = DMAIBPDOCDD.DDIEJIKCEEN;
			if (gMHPHGGHCAL != null && gMHPHGGHCAL.NJNAICOMIBM(ALOAMFEFOGN, out var DKCCIKDMMLJ) && DKCCIKDMMLJ?.COAJIAIFHLN != null)
			{
				AGHPFPLIHLN eFNIKCHMADF = DKCCIKDMMLJ.EFNIKCHMADF;
				if ((eFNIKCHMADF == null || !eFNIKCHMADF.LADOMFNPHAO) && !DKCCIKDMMLJ.COAJIAIFHLN.FJNNLOIDOAN)
				{
					CDHDNPIGLFM(ALOAMFEFOGN, DKCCIKDMMLJ.COAJIAIFHLN.NNIKPDKALCI, DKCCIKDMMLJ.COAJIAIFHLN.GKNDENADGJN, MHPJPMCFOJJ.BFNMHCFDELN);
				}
			}
		}

		public void GLCDOPJDDFH(uint CPNFNGANKLJ, long GPGFAAGOEBA = 0L, long BKFEGDOLPNJ = 0L, uint GDPHJJMLJAD = 0u)
		{
			if (CPNFNGANKLJ != 0)
			{
				PNDLHOPEPDH = CPNFNGANKLJ;
			}
			EGKCHBGEJCA = GDPHJJMLJAD;
			KIOMEBFMDDJ();
			if (GPGFAAGOEBA > 0 && BKFEGDOLPNJ > 0)
			{
				MHDKHEDCGPJ = GPGFAAGOEBA + (IHBGNKGIPJF.EAOHMLGKOBF() - BKFEGDOLPNJ);
				FDLNLFMDEBB.Restart();
			}
		}

		public uint OGFADCJMAAA(uint CNCKJIFCOPL)
		{
			if (!FDIIJBPOLJK || CNCKJIFCOPL != JBJKAMEGPLC)
			{
				LHEPECFJKCB = 0u;
				JBJKAMEGPLC = CNCKJIFCOPL;
				FDIIJBPOLJK = true;
			}
			return LHEPECFJKCB++;
		}

		public bool EDDIIGKPBBM(CJPBKHCEOHB MEOJCIHJJNN)
		{
			if (!KFJBILDGMPJ && MEOJCIHJJNN != null)
			{
				return MEOJCIHJJNN.FKPPIKMIPEP();
			}
			return false;
		}

		public bool KACFPBGMEPG<TDarKovOperationSend>() where TDarKovOperationSend : CJPBKHCEOHB, new()
		{
			TDarKovOperationSend mEOJCIHJJNN = LBNEBCGOFEG<TDarKovOperationSend>();
			return KACFPBGMEPG(mEOJCIHJJNN);
		}

		public void DIIDLPJHJEO(BAHDMNOPHGH FFGMMGJLELC)
		{
			DEACMKOCNLI.Enqueue(FFGMMGJLELC);
			EBFFMGAMCAD();
		}

		public void JOPPJNIEDBM(uint CDLABIBFLEI)
		{
			DNBJLAGFMHB = 0u;
			FDIIJBPOLJK = false;
			LHEPECFJKCB = 0u;
			if (CDLABIBFLEI == 0)
			{
				LoggerHelper.Error("[DarKovOp] 服务端未下发 seq_interval_ms, 本局无法上报 op");
				return;
			}
			PNDLHOPEPDH = CDLABIBFLEI;
			KIOMEBFMDDJ();
		}

		public void KAIODCAECCC()
		{
			if (!KFJBILDGMPJ)
			{
				KFJBILDGMPJ = true;
				NKAEDIJMIBJ?.OFCHJEBIIKP();
				NKAEDIJMIBJ = null;
				Singleton<OLOPEGPBALI>.Instance.DBOPODNCDBJ<AIPBLAMJKAE>(AFKDMDMGOAJ.MsgScDarkovOp, NBAOBBEDELA);
				HBHODJPFKLG();
			}
		}

		internal void AJMHIJEHCKN(FPMEMJGMAJF JJKNCOLEFOO, int CLPIBAHMDDP, string GEBCLELHECC)
		{
			if (EBEGKIPIFMF > 0)
			{
				ALCGOEMIBHM.Add(new FBKFCAJNGCF
				{
					EKNGGLBKLLF = JJKNCOLEFOO,
					FKDGELDHGHP = CLPIBAHMDDP,
					DAHALLJDAKL = GEBCLELHECC
				});
			}
			else
			{
				CJPBKHCEOHB.LCDOPKDHIPE(JJKNCOLEFOO, CLPIBAHMDDP, GEBCLELHECC);
			}
		}

		private float NMNMNHLIDEH()
		{
			CKCCGCCGMEH cKCCGCCGMEH = DMAIBPDOCDD.GLGAAMDOICB;
			uint pNDLHOPEPDH = PNDLHOPEPDH;
			if (pNDLHOPEPDH == 0 || cKCCGCCGMEH == null || !cKCCGCCGMEH.CJMIODAMPAK)
			{
				return EIADCFHFEKE;
			}
			long num = cKCCGCCGMEH.OFCPKDCIAPN();
			if (num <= 0)
			{
				return EIADCFHFEKE;
			}
			long num2 = pNDLHOPEPDH - num % pNDLHOPEPDH - AEGPAKPCFJN(pNDLHOPEPDH);
			if (num2 <= 0)
			{
				num2 += pNDLHOPEPDH;
			}
			return (float)num2 / 1000f;
		}

		private void DPMNNDLMEKJ()
		{
			if (--EBEGKIPIFMF > 0)
			{
				return;
			}
			while (ALCGOEMIBHM.Count > 0)
			{
				List<FBKFCAJNGCF> aLCGOEMIBHM = ALCGOEMIBHM;
				ALCGOEMIBHM = new List<FBKFCAJNGCF>(aLCGOEMIBHM.Count);
				for (int i = 0; i < aLCGOEMIBHM.Count; i++)
				{
					FBKFCAJNGCF fBKFCAJNGCF = aLCGOEMIBHM.get_Item(i);
					CJPBKHCEOHB.LCDOPKDHIPE(fBKFCAJNGCF.EKNGGLBKLLF, fBKFCAJNGCF.FKDGELDHGHP, fBKFCAJNGCF.DAHALLJDAKL);
				}
			}
		}

		private void MFEJENNKHNB(List<IHHBDHENHNO.IIEBCMCIJIG> IINEHHIDJBB)
		{
			uint num = MGFFHDFKDFA();
			long num2 = NBGBKMLCCMI();
			BADDCMBBKHO bADDCMBBKHO = new BADDCMBBKHO
			{
				LPPHEOJGKCO = num
			};
			bool oAPDEOBKCAC = OCLIMBALAJF && num == BDNDOMHPAOD;
			StringBuilder stringBuilder = LEPKEAGPBKO.PDGMKOOECGL();
			if (OECCIEKONDD)
			{
				FPMLGFPIDDI.PALNCDFIDBH(num, num2, HCGIDICFNGM.CPBCCELOMJJ);
			}
			try
			{
				HFMLCKIBLND iMBDBDFDNLH = default;
				for (int i = 0; i < IINEHHIDJBB.Count; i++)
				{
					IHHBDHENHNO.IIEBCMCIJIG iIEBCMCIJIG = IINEHHIDJBB.get_Item(i);
					CJPBKHCEOHB lOICCCNFFCA = iIEBCMCIJIG.LOICCCNFFCA;
					iMBDBDFDNLH.CKGCAOMHEGM = num;
					iMBDBDFDNLH.JFDBEBMJNEE = OGFADCJMAAA(num);
					iMBDBDFDNLH.OOEDINBLIKF = num2;
					iMBDBDFDNLH.IMOAPLKEEPN = 0L;
					lOICCCNFFCA.IAFJDOGNNLM = iMBDBDFDNLH;
					lOICCCNFFCA.PJIPLDBEADD = num2;
					try
					{
						lOICCCNFFCA.KDOAIAJNBPB(num);
					}
					catch (Exception arg)
					{
						LoggerHelper.Error($"[DarKovOp] SendOnSeq 异常 type={lOICCCNFFCA.GetType().Name} seq={num}\n{arg}");
					}
					iIEBCMCIJIG.JHOIKBGPPNG.JGHOMMNALCB = iMBDBDFDNLH.JFDBEBMJNEE;
					bADDCMBBKHO.JHOIKBGPPNG.Add(iIEBCMCIJIG.JHOIKBGPPNG);
					if (LEPKEAGPBKO.LKCNAFOBLND)
					{
						if (i > 0)
						{
							stringBuilder.Append(',');
						}
						stringBuilder.Append(iMBDBDFDNLH.JFDBEBMJNEE).Append(':').Append(lOICCCNFFCA.GetType().Name);
					}
					if (OECCIEKONDD)
					{
						FPMLGFPIDDI.EMIHFHCMNDI(lOICCCNFFCA);
						continue;
					}
					lOICCCNFFCA.IFEKDGBKCCE();
					lOICCCNFFCA.GCOIBHGFMOC();
				}
			}
			finally
			{
				if (OECCIEKONDD)
				{
					FPMLGFPIDDI.NJNNJGHMPKD();
				}
			}
			long lIENJMAIOCJ = (OCLIMBALAJF ? ((long)num - (long)BDNDOMHPAOD) : 0);
			uint oNKLGMCOHKE = ((IINEHHIDJBB.Count > 0) ? IINEHHIDJBB.get_Item(0).LOICCCNFFCA.IAFJDOGNNLM.JFDBEBMJNEE : 0u);
			LEPKEAGPBKO.LOICCCNFFCA(num, lIENJMAIOCJ, bADDCMBBKHO.JHOIKBGPPNG.Count, stringBuilder, oAPDEOBKCAC, oNKLGMCOHKE, FPMLGFPIDDI.NALBNEIPEFA);
			BDNDOMHPAOD = num;
			OCLIMBALAJF = true;
			ushort num3 = Singleton<OLOPEGPBALI>.Instance.KOBCNEKLFNO(bADDCMBBKHO);
			foreach (JMHJIGNADOP item in bADDCMBBKHO.JHOIKBGPPNG)
			{
				if (item.CCEIDPCNPDA != null)
				{
					NFAIGNKEFFH.CMHFCBLMKEL(string.Format("NetSend CS_DarkovOp regions=[{0}] seq={1} index={2} reqId={3} sendAccepted={4} frameAck={5}", string.Join(",", item.CCEIDPCNPDA.BJHIGAPDGBP), num, item.JGHOMMNALCB, num3, num3 != 0, OECCIEKONDD));
				}
			}
			if (BBPAEBCFJHG.FBPJDDNOMMK)
			{
				foreach (JMHJIGNADOP item2 in bADDCMBBKHO.JHOIKBGPPNG)
				{
					string text = BBPAEBCFJHG.LGPHKMIMBNI(item2);
					if (text != null)
					{
						BBPAEBCFJHG.CDJBPCBDBGM((num3 != 0) ? "ProtocolSent" : "ProtocolSendFailed", $"CS_DarkovOp seq={num} index={item2.JGHOMMNALCB} {text}");
					}
				}
			}
			LEPKEAGPBKO.CMHFCBLMKEL($"NetSend CS_DarkovOp seq={num} ops={bADDCMBBKHO.JHOIKBGPPNG.Count} reqId={num3}");
		}
	}

	[CompilerGenerated]
	private HFMLCKIBLND IPPEFBEFCNH__BackingField;

	protected NMIEEMMOGEP JEHJMALFIAP;

	public HFMLCKIBLND IAFJDOGNNLM
	{
		[CompilerGenerated]
		get
		{
			return IPPEFBEFCNH__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			IPPEFBEFCNH__BackingField = value;
		}
	}

	public ICNKKIBOOAG()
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
