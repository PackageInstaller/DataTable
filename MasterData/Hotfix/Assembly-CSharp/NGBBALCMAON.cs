using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class NGBBALCMAON : OJEFGJCPPNL
{
	private LGKMBNOLPKP FCGJEKEGEOE;

	private DILDPKDBBIP MEAGDMFNLOK;

	private Queue<bool> NGIPGAHFKCJ;

	private Queue<int> CGGKOLKAFFA;

	private Queue<long> OENCLKMBCDM;

	private Queue<float> MLEFABDNALB;

	private Queue<double> NDIBIHLPPDP;

	private Queue<string> CPJHIGGDLPB;

	private Queue<Vector3> ODFOEHALLCG;

	private Queue<object> KEMOLCNFPFC;

	public void IPCBHMLDHIO(int LMOJOLOLOCJ)
	{
		CGGKOLKAFFA.Enqueue(LMOJOLOLOCJ);
	}

	private void BJMMLCALFGP()
	{
		NGIPGAHFKCJ = new Queue<bool>();
		CGGKOLKAFFA = new Queue<int>();
		OENCLKMBCDM = new Queue<long>();
		MLEFABDNALB = new Queue<float>();
		NDIBIHLPPDP = new Queue<double>();
		CPJHIGGDLPB = new Queue<string>();
		ODFOEHALLCG = new Queue<Vector3>();
		KEMOLCNFPFC = new Queue<object>();
	}

	private void GJPOHAHHJHK()
	{
		CGGKOLKAFFA.Clear();
		OENCLKMBCDM.Clear();
		MLEFABDNALB.Clear();
		NDIBIHLPPDP.Clear();
		CPJHIGGDLPB.Clear();
		ODFOEHALLCG.Clear();
		KEMOLCNFPFC.Clear();
	}

	private void CAPMPBKICPJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAC*/;
	}

	public void NIJCKENBIHJ()
	{
		CAPMPBKICPJ();
		FCGJEKEGEOE = null;
		MEAGDMFNLOK = null;
	}

	public void IPCBHMLDHIO(string ILNNHDBMNMF)
	{
		CPJHIGGDLPB.Enqueue(ILNNHDBMNMF);
	}

	public void LPGHBBNLIFA(LGKMBNOLPKP BBMNEBPFMPL, PIEGPGMPLMB GEMDGMLOLHC)
	{
		BJMMLCALFGP();
		FCGJEKEGEOE = BBMNEBPFMPL;
		MEAGDMFNLOK = new DILDPKDBBIP();
		MEAGDMFNLOK.KIGDHMBICMG = this;
		Singleton<LLDABKLNGOM>.Instance.ABDOKEBKDLK(MEAGDMFNLOK, GEMDGMLOLHC);
	}

	public void IPCBHMLDHIO(bool FMDHHEJLPML)
	{
		NGIPGAHFKCJ.Enqueue(FMDHHEJLPML);
	}

	public void IPCBHMLDHIO(object BPHHALPPCME)
	{
		KEMOLCNFPFC.Enqueue(BPHHALPPCME);
	}

	public void LBFOMBBHDIB()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAC*/;
	}

	public void IPCBHMLDHIO(double GLMFLEDLPEK)
	{
		NDIBIHLPPDP.Enqueue(GLMFLEDLPEK);
	}

	public void IPCBHMLDHIO(long EPKAPFGDHLC)
	{
		OENCLKMBCDM.Enqueue(EPKAPFGDHLC);
	}

	public void IPCBHMLDHIO(Vector3 DPAELDAPDIF)
	{
		ODFOEHALLCG.Enqueue(DPAELDAPDIF);
	}

	public void IPCBHMLDHIO(float PPOHPBNCOJC)
	{
		MLEFABDNALB.Enqueue(PPOHPBNCOJC);
	}

	public NGBBALCMAON()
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

	public void BDKJJNGHLPO(CMAOBAABMGF PAPJDGEPNMB)
	{
		if (FCGJEKEGEOE != null)
		{
			switch (PAPJDGEPNMB)
			{
			case CMAOBAABMGF.ExpChange:
			{
				int gOLBJICPKEE = CGGKOLKAFFA.Dequeue();
				int mPIPLOOAEOJ = CGGKOLKAFFA.Dequeue();
				FCGJEKEGEOE.FDKEDBNANJA(gOLBJICPKEE, mPIPLOOAEOJ);
				break;
			}
			case CMAOBAABMGF.HpChange:
			{
				float dFEOLOMNKLF = MLEFABDNALB.Dequeue();
				float cFKGIFJJKNC = MLEFABDNALB.Dequeue();
				FCGJEKEGEOE.AFKGFHLHAOA(dFEOLOMNKLF, cFKGIFJJKNC);
				break;
			}
			case CMAOBAABMGF.ShowTips:
			{
				int jFAFDFMNDAA = CGGKOLKAFFA.Dequeue();
				FCGJEKEGEOE.IHFGDHGIMHD((OBPIFHLLOOA)jFAFDFMNDAA);
				break;
			}
			case CMAOBAABMGF.ShowBuff:
			{
				LJPIDECHBCG hCPOADIFHII = KEMOLCNFPFC.Dequeue() as LJPIDECHBCG;
				FCGJEKEGEOE.JEECHHBMPHO(hCPOADIFHII);
				break;
			}
			case CMAOBAABMGF.GoldChange:
			{
				int hMJMLANKEED = CGGKOLKAFFA.Dequeue();
				FCGJEKEGEOE.DBIEOIPJEMN(hMJMLANKEED);
				break;
			}
			case CMAOBAABMGF.BattleEnd:
				FCGJEKEGEOE.KABFGAGGGIN();
				break;
			case CMAOBAABMGF.ScoreChange:
			{
				int oAHCNFKCEAL = CGGKOLKAFFA.Dequeue();
				FCGJEKEGEOE.EKBDOEHHIKL(oAHCNFKCEAL);
				break;
			}
			case CMAOBAABMGF.KillNum:
			{
				int nGNBKGPOOIK = CGGKOLKAFFA.Dequeue();
				FCGJEKEGEOE.OFADMHEICCI(nGNBKGPOOIK);
				break;
			}
			case CMAOBAABMGF.CollectDropNum:
			{
				int dFDGINAKJLM = CGGKOLKAFFA.Dequeue();
				int mIKJOIALAGJ = CGGKOLKAFFA.Dequeue();
				FCGJEKEGEOE.LEEPJONMOHH(dFDGINAKJLM, mIKJOIALAGJ);
				break;
			}
			case CMAOBAABMGF.PlayVoice:
			{
				int iFPDFDCEJPI = CGGKOLKAFFA.Dequeue();
				FCGJEKEGEOE.BDMJNEDNEBM(iFPDFDCEJPI);
				break;
			}
			case CMAOBAABMGF.SystemPause:
			{
				bool mPPODPFAKAE = NGIPGAHFKCJ.Dequeue();
				FCGJEKEGEOE.CCIIHBPNODO(mPPODPFAKAE);
				break;
			}
			case CMAOBAABMGF.ShowBossTip:
			{
				List<Vector2> gDEJJHPFNBE = KEMOLCNFPFC.Dequeue() as List<Vector2>;
				FCGJEKEGEOE.JOOJEAENBOE(gDEJJHPFNBE);
				break;
			}
			case CMAOBAABMGF.KillWithBuffId:
			{
				int jDIOPLGDMBD = CGGKOLKAFFA.Dequeue();
				int iNBEPFFJIJG = CGGKOLKAFFA.Dequeue();
				FCGJEKEGEOE.HAPAKLGKGIA(jDIOPLGDMBD, iNBEPFFJIJG);
				break;
			}
			case CMAOBAABMGF.ShowDanmu:
			{
				int hMIHMPPKAEK = CGGKOLKAFFA.Dequeue();
				FCGJEKEGEOE.CFLNOIIGIGM(hMIHMPPKAEK);
				break;
			}
			}
		}
	}
}
