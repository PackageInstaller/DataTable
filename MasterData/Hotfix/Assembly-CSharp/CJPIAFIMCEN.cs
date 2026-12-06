using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF2.FixedMath;
using LogEngine;
using UnityEngine;

public class CJPIAFIMCEN
{
	public class AOAHFBLGGMN : DAOMBDEIFKC
	{
		private uint OBINIMLLPNB;

		private long CIGPMAFCFBN;

		private fix64 BHLCLHGOHGN = fix64.MEKONCAOKFG(0);

		private fix64 KGJHKEHOOKK = fix64.MEKONCAOKFG(0);

		private const int AJHJDGFFFAE = 1000;

		private fix64 LBAAEDFHIFJ = fix64.MEKONCAOKFG(0);

		private IHPIHOKKCBN NOKEAHBFNDD;

		private Queue<PMHMCBAEMPA> DEACMKOCNLI;

		private AFHABCKPEMN FOMMMLCOMEN;

		private GJDMKBLOFFG LMNKCDKOFIM;

		public readonly BDMBBEEBBJP AGFOOEIJDHF;

		public readonly LJLPGFLLMNC DOEOEJNCDHJ;

		public const int NHIBNCBECEC = 2000;

		public const int NIALAPGNLCB = 300;

		private HashSet<Type> HHHKBMHDANB = new HashSet<Type>
		{
			typeof(CABPENCPKPH),
			typeof(PHBBMDDNEHA),
			typeof(GIOFPJDBOGH),
			typeof(CKIBGNPMLIO),
			typeof(LJFFAGMIOEE),
			typeof(LLONFIOKGFC)
		};

		public bool KACFPBGMEPG<TDzOperationSend>(TDzOperationSend MEOJCIHJJNN) where TDzOperationSend : BCAKHCALEFL
		{
			EBFFMGAMCAD();
			switch (MEOJCIHJJNN.IBFNLPOKECA())
			{
			case DPELOKPGIHO.Forbid:
				MEOJCIHJJNN.GCOIBHGFMOC();
				return false;
			case DPELOKPGIHO.EnterWait:
				DOEOEJNCDHJ.OOGLEBGMADC(MEOJCIHJJNN);
				NOKEAHBFNDD.NLIBNJNPNKI(MEOJCIHJJNN);
				NOKEAHBFNDD.LIMIJNKDFCD();
				break;
			}
			return true;
		}

		public void JMLKFCHANJE()
		{
			NOKEAHBFNDD.HHIAEDMDLCC();
		}

		private void EBFFMGAMCAD()
		{
			bool flag = false;
			int num = 300;
			if (NOKEAHBFNDD.PJIBIGHAIAM() > num)
			{
				LoggerHelper.Error($"！！！！等待队列过长 超过 {num} 跳等待服务器更新的数据 直接清除所有队列 QA 仅参考");
				DPGMNNBHIID();
				return;
			}
			bool flag2 = false;
			while (DEACMKOCNLI.Count > 0)
			{
				PMHMCBAEMPA pMHMCBAEMPA = DEACMKOCNLI.Dequeue();
				var (lFJEPIOIMDJ, cDLDCDKPEIL) = NOKEAHBFNDD.JJBJDMMGIPC(pMHMCBAEMPA);
				if (pMHMCBAEMPA.KFBBKDNAHNC != MAJJKGOBIAC.LCJGKPGCDHA.AGAANHMLNFO.Normal && JPOJDNIBNHD(pMHMCBAEMPA.IAFJDOGNNLM))
				{
					flag2 = true;
				}
				switch (lFJEPIOIMDJ)
				{
				case LFJEPIOIMDJ.Skip:
				{
					PGAHGHHACAL();
					string pGJKIKKCAPJ = FPHJPCEHOJO(pMHMCBAEMPA.KFBBKDNAHNC);
					cDLDCDKPEIL?.NDBFAJKKLHK(pGJKIKKCAPJ);
					pMHMCBAEMPA.NDBFAJKKLHK(pGJKIKKCAPJ);
					pMHMCBAEMPA.GCOIBHGFMOC();
					cDLDCDKPEIL?.GCOIBHGFMOC();
					break;
				}
				case LFJEPIOIMDJ.MergeSuccess:
					cDLDCDKPEIL?.GCOIBHGFMOC();
					pMHMCBAEMPA.GCOIBHGFMOC();
					break;
				case LFJEPIOIMDJ.MergeConflict:
					cDLDCDKPEIL?.NDBFAJKKLHK("MergeConflict");
					pMHMCBAEMPA?.NDBFAJKKLHK("MergeConflict");
					cDLDCDKPEIL?.GCOIBHGFMOC();
					if (!NOKEAHBFNDD.PEEBHPDKCGB(pMHMCBAEMPA.IAFJDOGNNLM))
					{
						flag = true;
					}
					DEACMKOCNLI.Enqueue(pMHMCBAEMPA);
					break;
				}
				if (flag)
				{
					NOKEAHBFNDD.HHIAEDMDLCC();
					DPGMNNBHIID();
				}
			}
			if (flag2)
			{
				DMAIBPDOCDD.LIIIFJKJDEC.JONPPGGOPGF();
			}
		}

		public void PJPBPFOKGPP<TDzOperationSend>(TDzOperationSend MEOJCIHJJNN) where TDzOperationSend : BCAKHCALEFL
		{
			FOMMMLCOMEN.GCOIBHGFMOC(MEOJCIHJJNN);
		}

		public bool KACFPBGMEPG<TDzOperationSend>() where TDzOperationSend : BCAKHCALEFL, new()
		{
			TDzOperationSend mEOJCIHJJNN = LBNEBCGOFEG<TDzOperationSend>();
			return KACFPBGMEPG(mEOJCIHJJNN);
		}

		public bool LELIBNLAOIB()
		{
			return !NOKEAHBFNDD.DIOPNNGLKMP();
		}

		private void FOOAANFDKOO(PCNNNNDACJB FJIJPJEHALB)
		{
			if (FJIJPJEHALB.HBCDMCHLCLP != null && FJIJPJEHALB.HBCDMCHLCLP.INOJGDPNGII != 0)
			{
				ACMLKHCFCNF aCMLKHCFCNF = LMNKCDKOFIM.GMBACJEEACH();
				LIMCBNNFDOJ(aCMLKHCFCNF);
				aCMLKHCFCNF.COLDJCAAFOG(FJIJPJEHALB);
				DIIDLPJHJEO(aCMLKHCFCNF);
			}
		}

		private bool JPOJDNIBNHD(BINMPMKIDCG CIKJEHLNBCI)
		{
			if (Mathf.Abs(CIKJEHLNBCI.OOEDINBLIKF - CIKJEHLNBCI.IMOAPLKEEPN) > 2000f)
			{
				ICGIBJMKKJL.JDBICMFCDPD("延迟过大  执行时间修正  clientTime {0} - serverTime {1} - max {2}", CIKJEHLNBCI.OOEDINBLIKF, CIKJEHLNBCI.IMOAPLKEEPN, 2000);
				return true;
			}
			return false;
		}

		public void PJPBPFOKGPP(ACMLKHCFCNF JFAIPJCDMOA)
		{
			LMNKCDKOFIM.GCOIBHGFMOC(JFAIPJCDMOA);
		}

		public void BFAONBCJNCE(float PHLIBECGKMO)
		{
			BHLCLHGOHGN = fix64.PFGINIDOEPH(BHLCLHGOHGN, fix64.MEKONCAOKFG(PHLIBECGKMO * 1000f));
			if (fix64.FNCJFNAMCBH(BHLCLHGOHGN, fix64.MEKONCAOKFG(1000)))
			{
				BHLCLHGOHGN = fix64.MEKONCAOKFG(1000);
			}
		}

		private void LIMCBNNFDOJ(CJPIAFIMCEN MEOJCIHJJNN)
		{
			MEOJCIHJJNN.JEHJMALFIAP = this;
		}

		public bool CLENDAAGPIH()
		{
			foreach (Type item in HHHKBMHDANB)
			{
				if (DOEOEJNCDHJ.PIGBKLHFGHF(item))
				{
					return true;
				}
			}
			return false;
		}

		public void AMMKJEMOPGE(float PHLIBECGKMO)
		{
		}

		public void IEGGEFPMHCG(CJPIAFIMCEN KDGDMMJAFJI)
		{
			LBAAEDFHIFJ = DEGOLEDFFJK();
			LBAAEDFHIFJ = fix64.MEKONCAOKFG(Math.Max(LBAAEDFHIFJ.OLBDLEAPAFK(), 1000L));
			CIGPMAFCFBN = NBGBKMLCCMI() + LBAAEDFHIFJ.OLBDLEAPAFK();
			BINMPMKIDCG iMBDBDFDNLH = default;
			iMBDBDFDNLH.CKGCAOMHEGM = ++OBINIMLLPNB;
			iMBDBDFDNLH.OOEDINBLIKF = CIGPMAFCFBN;
			iMBDBDFDNLH.IMOAPLKEEPN = 0L;
			KDGDMMJAFJI.IAFJDOGNNLM = iMBDBDFDNLH;
		}

		public TDzOperationSend LBNEBCGOFEG<TDzOperationSend>() where TDzOperationSend : BCAKHCALEFL, new()
		{
			TDzOperationSend val = FOMMMLCOMEN.CPHAJOBJLKL<TDzOperationSend>();
			LIMCBNNFDOJ(val);
			return val;
		}

		private void PGAHGHHACAL()
		{
			KGJHKEHOOKK = fix64.MEKONCAOKFG(0);
			BHLCLHGOHGN = fix64.MEKONCAOKFG(0);
			CIGPMAFCFBN = -1L;
		}

		private string FPHJPCEHOJO(MAJJKGOBIAC.LCJGKPGCDHA.AGAANHMLNFO JPBOFNDEEKN)
		{
			switch (JPBOFNDEEKN)
			{
			case MAJJKGOBIAC.LCJGKPGCDHA.AGAANHMLNFO.StateError:
				return $"DarkZoneOp.Types.Code StateError = {JPBOFNDEEKN}";
			case MAJJKGOBIAC.LCJGKPGCDHA.AGAANHMLNFO.BattleError:
				return $"DarkZoneOp.Types.Code error = {JPBOFNDEEKN}";
			case MAJJKGOBIAC.LCJGKPGCDHA.AGAANHMLNFO.TakeCoverError:
				return $"DarkZoneOp.Types.Code.TakeCoverErro = {JPBOFNDEEKN}";
			case MAJJKGOBIAC.LCJGKPGCDHA.AGAANHMLNFO.LadderNotExistError:
			case MAJJKGOBIAC.LCJGKPGCDHA.AGAANHMLNFO.NotInLadderAreaError:
				return $"DarkZoneOp.Types.Code = {JPBOFNDEEKN}";
			default:
				return $"DarkZoneOp.Types.Code error = {JPBOFNDEEKN}";
			}
		}

		public void BGEOHDGJPOC()
		{
			HBHODJPFKLG();
			LPODCIIGHID.GGBAEPMBPOH<PCNNNNDACJB>(AFKDMDMGOAJ.MsgScDarkZoneOp, FOOAANFDKOO, FPDPCLKGMJF.DarkZone);
			FOMMMLCOMEN.BGEOHDGJPOC();
			LMNKCDKOFIM.BGEOHDGJPOC();
			OBINIMLLPNB = 0u;
		}

		private void DPGMNNBHIID()
		{
			NOKEAHBFNDD.DHNEKGOPOCE();
			PMHMCBAEMPA pMHMCBAEMPA = null;
			if (DEACMKOCNLI.Count > 0)
			{
				pMHMCBAEMPA = DEACMKOCNLI.Dequeue();
				while (DEACMKOCNLI.Count > 1)
				{
					pMHMCBAEMPA.GCOIBHGFMOC();
					pMHMCBAEMPA = DEACMKOCNLI.Dequeue();
				}
			}
			PGAHGHHACAL();
			pMHMCBAEMPA?.NDBFAJKKLHK("SyncMarge 执行版本跳过阶段时 发现 版本号匹配的对象无法完成合并，请检查实现逻辑");
			DOEOEJNCDHJ.DLKGHFNBBEP();
			pMHMCBAEMPA?.DCIENLOAKHP();
			pMHMCBAEMPA?.GCOIBHGFMOC();
			BOPPAKADOPI();
		}

		public void BHPBDAAIEKP(BCAKHCALEFL MEOJCIHJJNN)
		{
			fix64 fix65 = fix64.MEKONCAOKFG((double)(MEOJCIHJJNN.IAFJDOGNNLM.OOEDINBLIKF - CIGPMAFCFBN) * 0.001);
			long num = NBGBKMLCCMI();
			fix64 magnitude = fixV3.LIPKFHHPDOF(AGFOOEIJDHF.COAJIAIFHLN.OPADFCOKLIM, AGFOOEIJDHF.COAJIAIFHLN.KFPNLCCHJJB).magnitude;
			fix64 fix66 = fix64.NHLIFFEIEPA(magnitude, fix64.MEKONCAOKFG(4));
			fix64 fix67 = fix64.EPKDOJLJKKD(fix66, fix64.MEKONCAOKFG(1.2));
			bool flag = fix64.EADCAHOAADH(fix65, fix67);
			LoggerHelper.Error($"op = {GetType()}" + $" 当前移动步长 = {magnitude}  " + $"版本号 {MEOJCIHJJNN.IAFJDOGNNLM} " + $"当前需求时{fix66} " + $"无补偿版本号 = {num} " + $"总的补偿时  = {fix64.EPKDOJLJKKD(KGJHKEHOOKK, fix64.MEKONCAOKFG(0.001))} " + $"积累的帧耗时{fix64.EPKDOJLJKKD(BHLCLHGOHGN, fix64.MEKONCAOKFG(0.001))}" + $"当前补偿时 = {fix64.EPKDOJLJKKD(LBAAEDFHIFJ, fix64.MEKONCAOKFG(0.001))} " + $"是否通过校验 ok = {flag} " + $"最大耗时 = {fix67}" + $"间隔 = {fix65}");
		}

		private void BOPPAKADOPI()
		{
			AGFOOEIJDHF?.BKHNFNCGFCM();
		}

		public AOAHFBLGGMN(BDMBBEEBBJP DNCPDCJEAIG)
		{
			AGFOOEIJDHF = DNCPDCJEAIG;
			NOKEAHBFNDD = new IHPIHOKKCBN(10);
			DEACMKOCNLI = new Queue<PMHMCBAEMPA>(10);
			DOEOEJNCDHJ = new LJLPGFLLMNC();
			FOMMMLCOMEN = new AFHABCKPEMN();
			LMNKCDKOFIM = new GJDMKBLOFFG();
			OBINIMLLPNB = 0u;
			BHLCLHGOHGN = fix64.MEKONCAOKFG(0);
			LPODCIIGHID.LAJFHCIHOJL<PCNNNNDACJB>(AFKDMDMGOAJ.MsgScDarkZoneOp, FOOAANFDKOO, FPDPCLKGMJF.DarkZone);
		}

		public long NBGBKMLCCMI()
		{
			return DMAIBPDOCDD.LIIIFJKJDEC.LHBHOPPFPMG() - DMAIBPDOCDD.LIIIFJKJDEC.DJBFOIBNMOB();
		}

		public void HBHODJPFKLG()
		{
			NOKEAHBFNDD?.DHNEKGOPOCE();
			DOEOEJNCDHJ?.DLKGHFNBBEP();
			DEACMKOCNLI?.Clear();
			PGAHGHHACAL();
		}

		public void DIIDLPJHJEO(ACMLKHCFCNF FFGMMGJLELC)
		{
			if (DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.InDzGame))
			{
				DEACMKOCNLI.Enqueue(FFGMMGJLELC);
				EBFFMGAMCAD();
			}
		}

		private fix64 DEGOLEDFFJK()
		{
			if (CIGPMAFCFBN <= 0)
			{
				return fix64.MEKONCAOKFG(0);
			}
			fix64 bHLCLHGOHGN = BHLCLHGOHGN;
			BHLCLHGOHGN = fix64.MEKONCAOKFG(0);
			long iMBDBDFDNLH = NBGBKMLCCMI() - CIGPMAFCFBN;
			fix64 fix65 = fix64.LIPKFHHPDOF(bHLCLHGOHGN, fix64.MEKONCAOKFG(iMBDBDFDNLH));
			if (fix64.FNCJFNAMCBH(fix65, fix64.MEKONCAOKFG(0)))
			{
				KGJHKEHOOKK = fix64.MEKONCAOKFG(Mathf.Min(1000, fix65.MOKLNBFLMFP()));
				return fix65;
			}
			if (fix64.EADCAHOAADH(KGJHKEHOOKK, fix64.MEKONCAOKFG(0)))
			{
				return KGJHKEHOOKK;
			}
			fix64 mDLJCPCEJCM = fix64.PFGINIDOEPH(KGJHKEHOOKK, fix65);
			KGJHKEHOOKK = fix64.MEKONCAOKFG(0);
			if (fix64.GJFPPBMKEJA(mDLJCPCEJCM, fix64.MEKONCAOKFG(0)))
			{
				fix65 = fix64.MEKONCAOKFG(Mathf.Min(1000, -mDLJCPCEJCM.MOKLNBFLMFP()));
			}
			return fix65;
		}
	}

	[CompilerGenerated]
	private BINMPMKIDCG IPPEFBEFCNH__BackingField;

	protected AOAHFBLGGMN JEHJMALFIAP;

	public BINMPMKIDCG IAFJDOGNNLM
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

	public CJPIAFIMCEN()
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
