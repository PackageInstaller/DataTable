using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class GLPNLDJOLPF : global::MMAJNENNFBA<GLPNLDJOLPF>
{
	[CompilerGenerated]
	private sealed class GFBPADFCCPL
	{
		public GLPNLDJOLPF _003C_003E4__this;

		public KGDDHPAALHE task;

		public Action onEndCallBack;

		public GFBPADFCCPL()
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

		internal void EPFAMGAFJBN(int preresVersion, bool canUpdate)
		{
			_003C_003E4__this.KOGHLOMKGFI = false;
			task.OFELCHAIOGD = onEndCallBack;
			task.EPIAJHEGNKJ = true;
			task.BBHNAIEALAD = preresVersion;
			task.ADOFLCOOHEC = canUpdate;
			task.LPGHBBNLIFA();
			task.Start();
			_003C_003E4__this.OLEKLGOMEEK.Add(task);
		}
	}

	private List<CDBNACFAIOK> OLEKLGOMEEK = new List<CDBNACFAIOK>();

	private List<CDBNACFAIOK> HPLLDOFFOML = new List<CDBNACFAIOK>();

	private bool KOGHLOMKGFI;

	public CDBNACFAIOK KGGHDKFCOEP(DMKMMCGGAKC GGJODPLAGIM, Action NGHACLILGML = null, bool HOCFLLMOHIJ = true)
	{
		List<DMKMMCGGAKC> gGJODPLAGIM = new List<DMKMMCGGAKC> { GGJODPLAGIM };
		return KGGHDKFCOEP(gGJODPLAGIM, NGHACLILGML, HOCFLLMOHIJ);
	}

	public CDBNACFAIOK MOHGDHFBNFL(Action NGHACLILGML = null, bool KHGIGPAOPDF = false)
	{
		if (!KMIFJOAJIIF(typeof(NNCDFPCMPJF)))
		{
			return null;
		}
		NNCDFPCMPJF nNCDFPCMPJF = new NNCDFPCMPJF();
		nNCDFPCMPJF.OFELCHAIOGD = NGHACLILGML;
		nNCDFPCMPJF.EPIAJHEGNKJ = true;
		nNCDFPCMPJF.LPGHBBNLIFA();
		nNCDFPCMPJF.Start();
		OLEKLGOMEEK.Add(nNCDFPCMPJF);
		return nNCDFPCMPJF;
	}

	public CDBNACFAIOK JILHHGEPGNP(Action NGHACLILGML = null)
	{
		GFBPADFCCPL CS_0024_003C_003E8__locals14 = new GFBPADFCCPL();
		CS_0024_003C_003E8__locals14._003C_003E4__this = this;
		CS_0024_003C_003E8__locals14.onEndCallBack = NGHACLILGML;
		if (!KMIFJOAJIIF(typeof(KGDDHPAALHE)) || KOGHLOMKGFI)
		{
			return null;
		}
		CS_0024_003C_003E8__locals14.task = new KGDDHPAALHE();
		KOGHLOMKGFI = true;
		ResUtils.GPPIEKLLEGG((int preresVersion, bool canUpdate) =>
		{
			CS_0024_003C_003E8__locals14._003C_003E4__this.KOGHLOMKGFI = false;
			CS_0024_003C_003E8__locals14.task.OFELCHAIOGD = CS_0024_003C_003E8__locals14.onEndCallBack;
			CS_0024_003C_003E8__locals14.task.EPIAJHEGNKJ = true;
			CS_0024_003C_003E8__locals14.task.BBHNAIEALAD = preresVersion;
			CS_0024_003C_003E8__locals14.task.ADOFLCOOHEC = canUpdate;
			CS_0024_003C_003E8__locals14.task.LPGHBBNLIFA();
			CS_0024_003C_003E8__locals14.task.Start();
			CS_0024_003C_003E8__locals14._003C_003E4__this.OLEKLGOMEEK.Add(CS_0024_003C_003E8__locals14.task);
		});
		return CS_0024_003C_003E8__locals14.task;
	}

	public CDBNACFAIOK LMCFOKBMDBB(List<OKEHCODINGJ> OHNGHIGIEDA, Action NGHACLILGML = null)
	{
		if (!KMIFJOAJIIF(typeof(EMBCLCCNIJC)))
		{
			return null;
		}
		EMBCLCCNIJC eMBCLCCNIJC = new EMBCLCCNIJC();
		eMBCLCCNIJC.OFELCHAIOGD = NGHACLILGML;
		eMBCLCCNIJC.EPIAJHEGNKJ = true;
		eMBCLCCNIJC.LPGHBBNLIFA(OHNGHIGIEDA);
		eMBCLCCNIJC.Start();
		OLEKLGOMEEK.Add(eMBCLCCNIJC);
		return eMBCLCCNIJC;
	}

	public CDBNACFAIOK LMCFOKBMDBB(uint PAPNJOHELJJ, Action NGHACLILGML = null)
	{
		AKDKJKAILNF dataById = LKPKEOCIFAI.AIPELNJKMBO.GetDataById(PAPNJOHELJJ);
		if (dataById == null)
		{
			return null;
		}
		uint item = dataById.MGKMNPILIHJ;
		List<OKEHCODINGJ> list = LKPKEOCIFAI.OOBIKNFMOIL.GetList();
		OKEHCODINGJ item2 = null;
		foreach (OKEHCODINGJ item3 in list)
		{
			if (item3.OJKIBICLLHK.Contains(item))
			{
				item2 = item3;
				break;
			}
		}
		return LMCFOKBMDBB(new List<OKEHCODINGJ> { item2 }, NGHACLILGML);
	}

	public CDBNACFAIOK ICBAFEPAPAP(List<OKEHCODINGJ> OHNGHIGIEDA, Action NGHACLILGML = null, bool HOCFLLMOHIJ = true)
	{
		if (!KMIFJOAJIIF(typeof(KJDHPBHHJBF)))
		{
			return null;
		}
		KJDHPBHHJBF kJDHPBHHJBF = new KJDHPBHHJBF();
		kJDHPBHHJBF.IHFGDHGIMHD = HOCFLLMOHIJ;
		kJDHPBHHJBF.OFELCHAIOGD = NGHACLILGML;
		kJDHPBHHJBF.KOIMMNKCGEE = OHNGHIGIEDA;
		kJDHPBHHJBF.LPGHBBNLIFA();
		kJDHPBHHJBF.Start();
		OLEKLGOMEEK.Add(kJDHPBHHJBF);
		return kJDHPBHHJBF;
	}

	public CDBNACFAIOK HLHAADMFFII(Action NGHACLILGML = null, bool KHGIGPAOPDF = false)
	{
		if (!KMIFJOAJIIF(typeof(FIILMHHNJKP)))
		{
			return null;
		}
		FIILMHHNJKP fIILMHHNJKP = new FIILMHHNJKP();
		fIILMHHNJKP.OFELCHAIOGD = NGHACLILGML;
		fIILMHHNJKP.EPIAJHEGNKJ = true;
		fIILMHHNJKP.LPGHBBNLIFA();
		fIILMHHNJKP.Start();
		OLEKLGOMEEK.Add(fIILMHHNJKP);
		return fIILMHHNJKP;
	}

	public CDBNACFAIOK KOJBFNAOFJP(uint JBNLGMDCFFI, Action NGHACLILGML = null)
	{
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(JBNLGMDCFFI);
		if (dataById == null)
		{
			return null;
		}
		uint item = dataById.MGKMNPILIHJ;
		List<OKEHCODINGJ> list = LKPKEOCIFAI.OOBIKNFMOIL.GetList();
		OKEHCODINGJ item2 = null;
		foreach (OKEHCODINGJ item3 in list)
		{
			if (item3.OJKIBICLLHK.Contains(item))
			{
				item2 = item3;
				break;
			}
		}
		return LMCFOKBMDBB(new List<OKEHCODINGJ> { item2 }, NGHACLILGML);
	}

	public bool HGNJNOBCBDL()
	{
		return OLEKLGOMEEK.Count > 0;
	}

	private bool KMIFJOAJIIF(Type PAPJDGEPNMB)
	{
		if (OLEKLGOMEEK.Count == 0)
		{
			return true;
		}
		foreach (CDBNACFAIOK item in OLEKLGOMEEK)
		{
			if (!item.KBDLKCCAOKG && !item.EJDNGDNKGOK())
			{
				Type type = item.GetType();
				if (type == PAPJDGEPNMB)
				{
					return false;
				}
				if (type.BaseType == PAPJDGEPNMB.BaseType)
				{
					return false;
				}
			}
		}
		return true;
	}

	public override void ClearSysData()
	{
		base.ClearSysData();
		if (OLEKLGOMEEK.Count != 0)
		{
			foreach (CDBNACFAIOK item in OLEKLGOMEEK)
			{
				item.GCOIBHGFMOC();
			}
		}
		OLEKLGOMEEK.Clear();
	}

	public CDBNACFAIOK KGGHDKFCOEP(List<DMKMMCGGAKC> GGJODPLAGIM, Action NGHACLILGML = null, bool HOCFLLMOHIJ = true)
	{
		if (!KMIFJOAJIIF(typeof(NMMNPLBJIGO)))
		{
			return null;
		}
		NMMNPLBJIGO nMMNPLBJIGO = new NMMNPLBJIGO();
		nMMNPLBJIGO.IHFGDHGIMHD = HOCFLLMOHIJ;
		nMMNPLBJIGO.OFELCHAIOGD = NGHACLILGML;
		nMMNPLBJIGO.LPGHBBNLIFA(GGJODPLAGIM);
		nMMNPLBJIGO.Start();
		OLEKLGOMEEK.Add(nMMNPLBJIGO);
		return nMMNPLBJIGO;
	}

	public override void HIMGLOBHPPI()
	{
		if (OLEKLGOMEEK.Count == 0)
		{
			return;
		}
		foreach (CDBNACFAIOK item in OLEKLGOMEEK)
		{
			item?.Update();
			if (item.EJDNGDNKGOK())
			{
				item.GCOIBHGFMOC();
				HPLLDOFFOML.Add(item);
			}
		}
		foreach (CDBNACFAIOK item2 in HPLLDOFFOML)
		{
			OLEKLGOMEEK.Remove(item2);
		}
	}

	public CDBNACFAIOK PALHMDLGKCB(DMKMMCGGAKC GGJODPLAGIM, Action NGHACLILGML = null)
	{
		if (!KMIFJOAJIIF(typeof(JHADPENEBJO)))
		{
			return null;
		}
		JHADPENEBJO jHADPENEBJO = new JHADPENEBJO();
		jHADPENEBJO.OFELCHAIOGD = NGHACLILGML;
		jHADPENEBJO.EPIAJHEGNKJ = true;
		jHADPENEBJO.LPGHBBNLIFA(GGJODPLAGIM);
		jHADPENEBJO.Start();
		OLEKLGOMEEK.Add(jHADPENEBJO);
		return jHADPENEBJO;
	}

	public CDBNACFAIOK MDDIKBMGHLK(Action NGHACLILGML = null, bool HOCFLLMOHIJ = true)
	{
		if (!KMIFJOAJIIF(typeof(GCGMLBBBHIK)))
		{
			return null;
		}
		GCGMLBBBHIK gCGMLBBBHIK = new GCGMLBBBHIK();
		gCGMLBBBHIK.OFELCHAIOGD = NGHACLILGML;
		gCGMLBBBHIK.IHFGDHGIMHD = HOCFLLMOHIJ;
		gCGMLBBBHIK.LPGHBBNLIFA();
		gCGMLBBBHIK.Start();
		OLEKLGOMEEK.Add(gCGMLBBBHIK);
		return gCGMLBBBHIK;
	}

	public CDBNACFAIOK POJNEKOHOFC(Action NGHACLILGML = null)
	{
		if (!KMIFJOAJIIF(typeof(KGAJOCOHMPP)))
		{
			return null;
		}
		KGAJOCOHMPP kGAJOCOHMPP = new KGAJOCOHMPP();
		kGAJOCOHMPP.IHFGDHGIMHD = true;
		kGAJOCOHMPP.OFELCHAIOGD = NGHACLILGML;
		kGAJOCOHMPP.LPGHBBNLIFA();
		kGAJOCOHMPP.Start();
		OLEKLGOMEEK.Add(kGAJOCOHMPP);
		return kGAJOCOHMPP;
	}
}
