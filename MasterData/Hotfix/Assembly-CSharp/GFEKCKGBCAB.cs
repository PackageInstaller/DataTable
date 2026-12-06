using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class GFEKCKGBCAB : CCFMAICOEKF
{
	internal const uint MNOIDLEOICK = 0u;

	internal const uint CJFNBLKMPFA = 1u;

	internal const uint GKCOPLCHBLN = 2u;

	private readonly Dictionary<string, DIBNAMHNDIH> KABAAJFPNHH = new Dictionary<string, DIBNAMHNDIH>();

	private readonly HashSet<string> CGJBBOFJEOP = new HashSet<string>();

	private readonly ADHEICPFDLI CCHAHNKCIIK = new ADHEICPFDLI();

	private readonly List<LIGDLENKEBD> DFCIJNMGOPP = new List<LIGDLENKEBD>();

	private readonly List<GDNBCLFFKIK> EOCPJOBENBM = new List<GDNBCLFFKIK>();

	private CFJNEFGKILH EGCCICKHHND;

	public string EEONDHPKNNN => "表格装配器";

	internal static bool POGGKICJPKK(uint FOMFAONJJPG, bool CNNDFDNKAJM)
	{
		if (FOMFAONJJPG == 0)
		{
			return true;
		}
		if (!CNNDFDNKAJM)
		{
			return FOMFAONJJPG == 1;
		}
		return FOMFAONJJPG == 2;
	}

	private static int GAOGBOHEIMD(GDNBCLFFKIK ACCGGGPIHAM, GDNBCLFFKIK FMDHHEJLPML)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xCC*/;
	}

	public bool ACNBGDGCHPN(string MOFINOEMDNB, ADHEICPFDLI HHFNBNJIJJB, out DIBNAMHNDIH CKDEHPPKOEB)
	{
		CKDEHPPKOEB = null;
		if (string.IsNullOrEmpty(MOFINOEMDNB) || !MOFINOEMDNB.StartsWith("es:", StringComparison.Ordinal))
		{
			return false;
		}
		try
		{
			bool flag = JKPCJNMACIC(MOFINOEMDNB, HHFNBNJIJJB, out CKDEHPPKOEB);
			if (flag)
			{
				CGJBBOFJEOP.Remove(MOFINOEMDNB);
			}
			else
			{
				CGJBBOFJEOP.Add(MOFINOEMDNB);
			}
			return flag;
		}
		catch (Exception ex)
		{
			CGJBBOFJEOP.Add(MOFINOEMDNB);
			HHFNBNJIJJB?.KEOEILEBBKO(EEONDHPKNNN, MOFINOEMDNB, -1, "装配", "装配过程抛出异常:" + ex.Message + "。请对照日志堆栈检查表数据。");
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} table assemble exception flow={1} err={2}", "[DarKovGuide]", MOFINOEMDNB, ex));
			return false;
		}
	}

	internal static void EJBBKLEIMOJ(out uint PAPNJOHELJJ, out int CNIAKPFKFJF)
	{
		PAPNJOHELJJ = 0u;
		CNIAKPFKFJF = -1;
		BKMDJICAOOE bKMDJICAOOE = DMAIBPDOCDD.PFHNHIIOKBJ?.ODCBCLAGCEA<BKMDJICAOOE>();
		if (bKMDJICAOOE != null)
		{
			PAPNJOHELJJ = bKMDJICAOOE.ILBMFDOIADL;
			CNIAKPFKFJF = bKMDJICAOOE.BJHDNLKHMDJ;
		}
	}

	public void KLIDMIBDLPB(List<string> PLDNADKNAIA)
	{
		if (PLDNADKNAIA == null)
		{
			return;
		}
		try
		{
			ELDBLFAKLKC(PLDNADKNAIA);
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} table collect flow ids failed err={1}", "[DarKovGuide]", arg));
		}
	}

	private bool JKPCJNMACIC(string MOFINOEMDNB, ADHEICPFDLI HHFNBNJIJJB, out DIBNAMHNDIH CKDEHPPKOEB)
	{
		if (KABAAJFPNHH.TryGetValue(MOFINOEMDNB, out CKDEHPPKOEB))
		{
			return true;
		}
		if (HHFNBNJIJJB == null && CGJBBOFJEOP.Contains(MOFINOEMDNB))
		{
			return false;
		}
		string text = MOFINOEMDNB.Substring("es:".Length);
		if (!uint.TryParse(text, out var result) || result == 0)
		{
			HHFNBNJIJJB?.KEOEILEBBKO(EEONDHPKNNN, MOFINOEMDNB, -1, "flowId", "流程标识里的组 id「" + text + "」不是有效数字。表格流程标识形如 es:9001。");
			return false;
		}
		LIGDLENKEBD dataById = LKPKEOCIFAI.PAFNMANNPCO.GetDataById(result, ignoreEmpty: true);
		if (dataById == null)
		{
			HHFNBNJIJJB?.KEOEILEBBKO(EEONDHPKNNN, MOFINOEMDNB, -1, "group", "引导组 " + result + " 在 es_tutorial_group 里查不到。请确认组 id 已配置且表已打出。");
			return false;
		}
		EGFBNKLLCJI dataById2 = LKPKEOCIFAI.GBDHAMMCEBC.GetDataById(result, ignoreEmpty: true);
		if (dataById2 == null || dataById2.BJHIGAPDGBP.Count == 0)
		{
			HHFNBNJIJJB?.KEOEILEBBKO(EEONDHPKNNN, MOFINOEMDNB, -1, "group", "引导组 " + result + " 在 tutorial_page 里一页都没有。请至少给该组配一行引导页。");
			return false;
		}
		EOCPJOBENBM.Clear();
		for (int i = 0; i < dataById2.BJHIGAPDGBP.Count; i++)
		{
			GDNBCLFFKIK dataById3 = LKPKEOCIFAI.MHBMMLAPJCJ.GetDataById(dataById2.BJHIGAPDGBP[i], ignoreEmpty: true);
			if (dataById3 == null)
			{
				HHFNBNJIJJB?.KEOEILEBBKO(EEONDHPKNNN, MOFINOEMDNB, -1, "page", "引导页 " + dataById2.BJHIGAPDGBP[i] + " 在反查里登记了却查不到行数据,表数据断链。请重打表核对。");
				EOCPJOBENBM.Clear();
				return false;
			}
			EOCPJOBENBM.Add(dataById3);
		}
		EOCPJOBENBM.Sort(GAOGBOHEIMD);
		ADHEICPFDLI hHFNBNJIJJB = HHFNBNJIJJB ?? CCHAHNKCIIK;
		if (HHFNBNJIJJB == null)
		{
			CCHAHNKCIIK.NIJCKENBIHJ();
		}
		bool flag = FNKIIADNNAA.BAIOGMPCNNN(dataById, EOCPJOBENBM, MOFINOEMDNB, hHFNBNJIJJB, out var CKDEHPPKOEB2);
		EOCPJOBENBM.Clear();
		if (!flag)
		{
			return false;
		}
		if (!NCEKBDFFCLG.DPDOMOFBFAB(CKDEHPPKOEB2, EEONDHPKNNN, EGCCICKHHND, hHFNBNJIJJB))
		{
			return false;
		}
		KABAAJFPNHH.set_Item(MOFINOEMDNB, CKDEHPPKOEB2);
		CKDEHPPKOEB = CKDEHPPKOEB2;
		return true;
	}

	private void ELDBLFAKLKC(List<string> PLDNADKNAIA)
	{
		List<LIGDLENKEBD> list = LKPKEOCIFAI.PAFNMANNPCO.GetList();
		if (list == null || list.Count == 0)
		{
			return;
		}
		EJBBKLEIMOJ(out var PAPNJOHELJJ, out var CNIAKPFKFJF);
		bool cNNDFDNKAJM = LKANAIOLNNM();
		DFCIJNMGOPP.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			LIGDLENKEBD lIGDLENKEBD = list.get_Item(i);
			if (lIGDLENKEBD != null && lIGDLENKEBD.NBIFPAEECFE == 22 && POGGKICJPKK(lIGDLENKEBD.APCHGALNNDA, cNNDFDNKAJM) && (lIGDLENKEBD.GICFPAGICGE == 0 || lIGDLENKEBD.GICFPAGICGE == PAPNJOHELJJ) && (lIGDLENKEBD.MMDABBJGEAC == 0 || (CNIAKPFKFJF >= 0 && lIGDLENKEBD.MMDABBJGEAC == (uint)CNIAKPFKFJF)))
			{
				DFCIJNMGOPP.Add(lIGDLENKEBD);
			}
		}
		DFCIJNMGOPP.Sort(NOINDKOBLEB);
		for (int j = 0; j < DFCIJNMGOPP.Count; j++)
		{
			PLDNADKNAIA.Add("es:" + DFCIJNMGOPP.get_Item(j).BJHIGAPDGBP);
		}
		DFCIJNMGOPP.Clear();
	}

	private static int NOINDKOBLEB(LIGDLENKEBD ACCGGGPIHAM, LIGDLENKEBD FMDHHEJLPML)
	{
		int num = ACCGGGPIHAM.GMMDDKGEFAI.CompareTo(FMDHHEJLPML.GMMDDKGEFAI);
		if (num == 0)
		{
			return ACCGGGPIHAM.BJHIGAPDGBP.CompareTo(FMDHHEJLPML.BJHIGAPDGBP);
		}
		return num;
	}

	public void BINMAMMDPFN(CFJNEFGKILH OCNLNDDDMFI)
	{
		EGCCICKHHND = OCNLNDDDMFI;
	}

	public void DBFIIBDCIDN(EFIHPCHBFAM JGOHFGILPLF)
	{
		if (JGOHFGILPLF == null)
		{
			return;
		}
		try
		{
			List<ADOHBPCLFNO> list = LKPKEOCIFAI.HJKGFJIJHCP.GetList();
			if (list == null)
			{
				return;
			}
			int num = 0;
			for (int i = 0; i < list.Count; i++)
			{
				ADOHBPCLFNO aDOHBPCLFNO = list.get_Item(i);
				if (aDOHBPCLFNO != null && aDOHBPCLFNO.BJHIGAPDGBP != 0)
				{
					JGOHFGILPLF.HBADCEFODGB(aDOHBPCLFNO.BJHIGAPDGBP.ToString(), new Vector3(aDOHBPCLFNO.BDFDDDMNJBL, aDOHBPCLFNO.BOMFNOBHNJA, aDOHBPCLFNO.AOHJHBNOAIM) / 100f);
					num++;
				}
			}
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Guide);
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} table anchors register failed err={1}", "[DarKovGuide]", arg));
		}
	}

	internal static bool LKANAIOLNNM()
	{
		DHGFHPBEKHN dHGFHPBEKHN = DMAIBPDOCDD.FGBACJJCFIB;
		if (dHGFHPBEKHN != null)
		{
			if (dHGFHPBEKHN.AODCMHPPFDK(DCILKJOMDEC.ESMainMobilePanel) != null)
			{
				return true;
			}
			if (dHGFHPBEKHN.AODCMHPPFDK(DCILKJOMDEC.ESMainPCPanel) != null)
			{
				return false;
			}
		}
		return LBKIEKEGODH.KAKGOBDGHCI();
	}

	public void GEHJGFDABCI()
	{
		KABAAJFPNHH.Clear();
		CGJBBOFJEOP.Clear();
	}

	public bool OIMGKOACCLO(uint DONIJOKCEHD, out string MOFINOEMDNB)
	{
		MOFINOEMDNB = null;
		if (DONIJOKCEHD == 0 || LKPKEOCIFAI.PAFNMANNPCO.GetDataById(DONIJOKCEHD, ignoreEmpty: true) == null)
		{
			return false;
		}
		MOFINOEMDNB = "es:" + DONIJOKCEHD;
		return true;
	}
}
