using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using Google.Protobuf.Collections;

public class FPNOAJFOKGN
{
	public uint BJHIGAPDGBP;

	public KANPPIMFNGK NNOHILKBAPC;

	public uint FMGBEOFMIDM;

	public HNOIJIAPLAD HPOFMLPILJM;

	public BEFANNEEEME DOJCGCIKACN;

	public IBMJMCGFLHG JADOEDOEMIB;

	public List<KIGIFPPMDJM> IIEFDNOKGLC;

	public List<LMGGHNEBIOA> LLFIFDBIBLI;

	public LMGGHNEBIOA CDGCKOPHGMA;

	public bool PCPFALMGEFF => GHPEBCJGJOO();

	public string AEIFFAGKIDP()
	{
		if (NNOHILKBAPC == null || JADOEDOEMIB == null)
		{
			return "";
		}
		if (PCPFALMGEFF)
		{
			return JADOEDOEMIB.LBAHFFPMGPP;
		}
		return "";
	}

	public void EDIEEOPCNLN(uint PLBJLNMMDCI)
	{
		FMGBEOFMIDM = PLBJLNMMDCI;
		if (FMGBEOFMIDM == 0 || LLFIFDBIBLI == null || LLFIFDBIBLI.Count <= 0)
		{
			return;
		}
		foreach (LMGGHNEBIOA item in LLFIFDBIBLI)
		{
			if (FMGBEOFMIDM >= item.DNFOLBANAFI)
			{
				CDGCKOPHGMA = item;
				continue;
			}
			break;
		}
		JADOEDOEMIB = LKPKEOCIFAI.LJJBKBHPMKF.GetDataById(CDGCKOPHGMA.HBAJGBJBAAD);
	}

	public FPNOAJFOKGN(uint IHCHOJFOAAJ)
	{
		BJHIGAPDGBP = IHCHOJFOAAJ;
		NNOHILKBAPC = LKPKEOCIFAI.KNKKICKJGDI.GetDataById(IHCHOJFOAAJ);
		if (NNOHILKBAPC == null)
		{
			return;
		}
		HPOFMLPILJM = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(NNOHILKBAPC.AKLDKDNDKIP);
		DOJCGCIKACN = LKPKEOCIFAI.ICLIMAPLMGB.GetDataById(NNOHILKBAPC.CEOICIIJGNG);
		RepeatedField<uint> repeatedField = HOMJKCMHFCE.NOILIBKKKNN(HOMJKCMHFCE.JPIBJONFMDH(HPOFMLPILJM.DABMILPHGHA).CJMNKOPNMGO);
		IIEFDNOKGLC = new List<KIGIFPPMDJM>();
		foreach (uint item2 in repeatedField)
		{
			KIGIFPPMDJM item = HOMJKCMHFCE.BCAMEMFLENF(item2);
			IIEFDNOKGLC.Add(item);
		}
		IPACIIMIKPO dataById = LKPKEOCIFAI.DLNJJOILNOF.GetDataById(NNOHILKBAPC.NLDIEBOKMDP);
		LLFIFDBIBLI = new List<LMGGHNEBIOA>();
		foreach (uint item3 in dataById.BJHIGAPDGBP)
		{
			LMGGHNEBIOA dataById2 = LKPKEOCIFAI.CIMOCEBPKIC.GetDataById(item3);
			LLFIFDBIBLI.Add(dataById2);
		}
		LLFIFDBIBLI = LLFIFDBIBLI.OrderBy((LMGGHNEBIOA o) => o.HBAJGBJBAAD).ToList();
	}

	public IBMJMCGFLHG IAKFAEMKGEL()
	{
		return JADOEDOEMIB;
	}

	public IBMJMCGFLHG GGOGHBGMHEJ(uint PLBJLNMMDCI)
	{
		LMGGHNEBIOA lMGGHNEBIOA = null;
		if (PLBJLNMMDCI != 0 && LLFIFDBIBLI != null && LLFIFDBIBLI.Count > 0)
		{
			foreach (LMGGHNEBIOA item in LLFIFDBIBLI)
			{
				if (PLBJLNMMDCI >= item.DNFOLBANAFI)
				{
					lMGGHNEBIOA = item;
					continue;
				}
				break;
			}
			if (lMGGHNEBIOA == null)
			{
				return null;
			}
			return LKPKEOCIFAI.LJJBKBHPMKF.GetDataById(lMGGHNEBIOA.HBAJGBJBAAD);
		}
		return null;
	}

	private bool GHPEBCJGJOO()
	{
		if (NNOHILKBAPC == null)
		{
			return false;
		}
		bool flag = true;
		if (NNOHILKBAPC.GMBJDMJJJJM != 0)
		{
			flag = Singleton<MBFIJOJKPEA>.Instance.ENFPOONEKIF(NNOHILKBAPC.GMBJDMJJJJM)?.CDGCKOPHGMA != null;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		bool flag2 = NNOHILKBAPC.EPLGFLLACCI < num;
		return flag & flag2;
	}

	public bool FPHNGGPBMCH()
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		return NNOHILKBAPC.EPLGFLLACCI < num;
	}
}
