using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;

public class IINJNLJECNL : IMACBEIAMOK.GGBGFEBMBIA
{
	public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, global::LKIEDBJHDOG<IMACBEIAMOK> PPDCFMMNJGJ)
	{
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		Singleton<OGNDAJIEOHA>.Instance.KGDOBEAFEIE = null;
		Singleton<BACPBJAAMDE>.Instance.IPKFIHBCGGK();
		OGAHJJLDFAI.EAHIPEEPLAN(ECACABAAFDJ: false);
		Singleton<MessageSystemEx>.Instance.SendMessage(101138u, this, true);
		IMGJCKONECM.LNPMLNGOOPK = true;
		OGAHJJLDFAI.AMIAGJJHPBP(IMBDBDFDNLH: true);
		Singleton<MessageSystemEx>.Instance.SendMessage(101208u, DOIAAKIFOEE.NMCKCGOLLLK);
	}

	private bool DFBHDHHPDCP(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		GALBCODFEAH();
		return true;
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		IFHCMLINJFP();
		GEDOJPFMCMG gEDOJPFMCMG = IMGJCKONECM.MPENGFBMNJI;
		EMCLPIGLAJB(IMBDBDFDNLH: false);
		if (gEDOJPFMCMG != null && gEDOJPFMCMG is MJDGGFCLNLM && (gEDOJPFMCMG as MJDGGFCLNLM).JMOLKKOFLPL)
		{
			if (DOIAAKIFOEE.HGIFCJABNKJ != JEDDCELOEPH.JEEDBIGHHOM.Performance)
			{
				OBLFJLMNIND(ABMFGNDBCDL.NamePlate, ABMFGNDBCDL.BossNameplate);
			}
			else
			{
				OBLFJLMNIND(ABMFGNDBCDL.BossNameplate);
				OGAHJJLDFAI.EAHIPEEPLAN(ECACABAAFDJ: true);
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(101138u, this, false);
		}
		else if (DOIAAKIFOEE.HGIFCJABNKJ != JEDDCELOEPH.JEEDBIGHHOM.Performance)
		{
			OBLFJLMNIND(ABMFGNDBCDL.NamePlate, ABMFGNDBCDL.BossNameplate);
		}
		else
		{
			OBLFJLMNIND(ABMFGNDBCDL.BossNameplate);
			OGAHJJLDFAI.EAHIPEEPLAN(ECACABAAFDJ: true);
		}
		Singleton<BACPBJAAMDE>.Instance.IPKFIHBCGGK();
		OBLFHACAKHE();
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		Singleton<MessageSystemEx>.Instance.SendMessage(619u, null);
		IMGJCKONECM.LNPMLNGOOPK = false;
		OGAHJJLDFAI.AMIAGJJHPBP(IMBDBDFDNLH: false);
		Singleton<MessageSystemEx>.Instance.SendMessage(101208u, false);
	}

	public override void FAGHHFMMNLH(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP)
	{
		base.FAGHHFMMNLH(FFFGAJGEOLP);
		POKNMPLHGLK(5001209u, DFBHDHHPDCP);
	}

	public IINJNLJECNL()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 440350196;
		/*Error: End of method reached without returning.*/;
	}

	protected override bool MKAJCPOOKGJ(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		bool flag = (bool)(LCHDHKPOFMB as DNJBEJGCEKM).NGKDJOAJPGD;
		GEDOJPFMCMG gEDOJPFMCMG = IMGJCKONECM.HIMPBGHLEBJ(HLMFEMPKOEP: false);
		bool flag2 = LKPKEOCIFAI.CAHFMCNKGKL.DOIAGNCMBNH;
		if (IMGJCKONECM.DKOAFMOOAJI.EPNMLFLMPJF(IMGJCKONECM.IMHKCEKGNAG) is HDNNIADDKFP)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(101220u, IMGJCKONECM.IMHKCEKGNAG);
			OBOONDNMPED<FAEAPMFPLHK>();
		}
		else if (gEDOJPFMCMG != null)
		{
			if (IMGJCKONECM.IMHKCEKGNAG != gEDOJPFMCMG.GPNEDNDNELJ)
			{
				IMGJCKONECM.IMHKCEKGNAG = 0L;
				IMGJCKONECM.CMJMHIBLKGH = false;
				OGAHJJLDFAI.KENCNNBIKJC();
				OGAHJJLDFAI.DIKFBIGDBGC.AKLGILMAPPG();
			}
			IMGJCKONECM.JONCJHGAKLE = gEDOJPFMCMG;
			IMGJCKONECM.MPENGFBMNJI = gEDOJPFMCMG;
			if (flag2 && !flag)
			{
				if (Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG == 0)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(221003u, IMGJCKONECM.JONCJHGAKLE, gEDOJPFMCMG);
				}
				if (Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG > 0)
				{
					OBOONDNMPED<FAEAPMFPLHK>();
				}
				else if (!DNNFJBICGJG())
				{
					IMGJCKONECM.JEGKFCOOABH = gEDOJPFMCMG.BHHDFGNPJGE;
					GLJBMJHEEPD();
				}
				gEDOJPFMCMG.AMKNLFKIFDO(PEJCAMCAJGM.eAutoSwitchRole);
			}
			else
			{
				OBOONDNMPED<FAEAPMFPLHK>();
			}
		}
		else
		{
			List<HDNNIADDKFP> list = global::CBJBMMNFNCJ<List<HDNNIADDKFP>>.BPNNBLKPKGL();
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.KAMNDFIFBOF(list);
			foreach (HDNNIADDKFP item in list)
			{
				if (item.OHAAPMNAEPF && item.NKILMNBFAHK())
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(101220u, item.GPNEDNDNELJ);
					OBOONDNMPED<FAEAPMFPLHK>();
					break;
				}
			}
			global::CBJBMMNFNCJ<List<HDNNIADDKFP>>.ReleaseGlobal(list);
		}
		return base.MKAJCPOOKGJ(FFFGAJGEOLP, KLEKEKBHFIK, LCHDHKPOFMB);
	}
}
