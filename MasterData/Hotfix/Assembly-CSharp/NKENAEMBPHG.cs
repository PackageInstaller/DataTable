using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class NKENAEMBPHG : BOKNLBMHDEO, KOBDBDHMMAP
{
	public HashSet<GAOIAFMJJNA> PDOCJOHOKPJ = new HashSet<GAOIAFMJJNA>();

	private GCHPAJJBLFN PEGPEAJNLFF;

	private BNLDIHEGMIB NNKDMCBIHLA;

	[CompilerGenerated]
	private Vector3 BLMJBGALILB__BackingField;

	[CompilerGenerated]
	private bool CEEGEOKAKHC__BackingField;

	[CompilerGenerated]
	private bool COABFPNNFKO__BackingField;

	private bool IHFFLIADFLE;

	public HashSet<GAOIAFMJJNA> NLNCLPNFFIP => PDOCJOHOKPJ;

	public Vector3 ADFJIOPPCGK
	{
		[CompilerGenerated]
		get
		{
			return BLMJBGALILB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BLMJBGALILB__BackingField = value;
		}
	}

	public bool CFHCDPHLFGL
	{
		[CompilerGenerated]
		get
		{
			return CEEGEOKAKHC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CEEGEOKAKHC__BackingField = value;
		}
	}

	public bool JPEDDOIHDMO
	{
		[CompilerGenerated]
		get
		{
			return COABFPNNFKO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			COABFPNNFKO__BackingField = value;
		}
	}

	public void JFDNGNLAPGA(in List<NOIBENINIII> EFNMHDGBFLO)
	{
		PEGPEAJNLFF?.JFDNGNLAPGA(in EFNMHDGBFLO);
	}

	public override void LPGHBBNLIFA()
	{
		PDOCJOHOKPJ.Add(GAOIAFMJJNA.UnitCharacter);
		PEGPEAJNLFF = new GCHPAJJBLFN(GDFIIIIBNKO, FBDBFEKKMLF, JPGGJIDOMLD);
		CGKHNJMOKCF cGKHNJMOKCF = DNCPDCJEAIG.MAOHHLJACDI.ENJLGCDCFFB<CGKHNJMOKCF>();
		CMPEJBMILLI dataById = LKPKEOCIFAI.JGHEOKGBLBC.GetDataById(cGKHNJMOKCF.NBFMAIGCMHB);
		if (!KOGHHNJMGHO.JBDHNJBNNEA(dataById?.ICAKIBHOOPD, out var DGOMDDPAONH) && IAFIIOHONGP.MKAAGLIIIPI("hint_collision:" + dataById.IHCHOJFOAAJ))
		{
			ICGIBJMKKJL.JDBICMFCDPD($"hint_collision 无法解析为搜索范围，已生成一个默认范围, id:{dataById.IHCHOJFOAAJ}");
		}
		NNKDMCBIHLA = DGOMDDPAONH.FJABCJPEOOM(DNCPDCJEAIG.FMFKPIGFEJD.position);
	}

	public void DFDGLBKDCCA()
	{
		PEGPEAJNLFF?.GCOIBHGFMOC();
	}

	public override void GCOIBHGFMOC()
	{
		DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK.PNNOCLNCJMC.MKLNJNKBMMD.KPOBJBNKLJP(DNCPDCJEAIG.MAOHHLJACDI, NFHLFNJAIIO: false);
		JKHKOKJMJBK(IJGFEIPLPLK: false);
	}

	public void EHHDIGMOFAA(Vector3 MLLILHEGNEM, bool FOAEHGBJICG)
	{
		ADFJIOPPCGK = MLLILHEGNEM;
		CFHCDPHLFGL = FOAEHGBJICG;
	}

	private void FBDBFEKKMLF(NOIBENINIII DKCCIKDMMLJ)
	{
		JPEDDOIHDMO = false;
		DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK.PNNOCLNCJMC.LOEFADCEKOI(DNCPDCJEAIG.MAOHHLJACDI);
	}

	private bool JPGGJIDOMLD(NOIBENINIII DKCCIKDMMLJ)
	{
		return !BFHNJOHEMDK.GPINJKGCFKN(DNCPDCJEAIG.MAOHHLJACDI);
	}

	private void GDFIIIIBNKO(NOIBENINIII DKCCIKDMMLJ)
	{
		JPEDDOIHDMO = true;
		DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK.PNNOCLNCJMC.MDHFFMJDCAJ(DNCPDCJEAIG.MAOHHLJACDI);
	}

	public bool OBBEFMNDGCK()
	{
		return IHFFLIADFLE;
	}

	public BNLDIHEGMIB FJABCJPEOOM()
	{
		Transform transform = DNCPDCJEAIG.PECNJHLPLBO.transform;
		if (NNKDMCBIHLA is EKECIPHMAMD eKECIPHMAMD)
		{
			eKECIPHMAMD.IJBDMFAILJC(transform.position, transform.rotation);
		}
		else
		{
			NNKDMCBIHLA.ENGLIKKKHOB(transform.position);
		}
		return NNKDMCBIHLA;
	}

	public void JKHKOKJMJBK(bool IJGFEIPLPLK)
	{
		if (IHFFLIADFLE != IJGFEIPLPLK)
		{
			PNFIPJOHGPC pNFIPJOHGPC = DMAIBPDOCDD.FDBKGLOJOMP.OACLLBBOHCP<PNFIPJOHGPC>();
			if (IJGFEIPLPLK)
			{
				pNFIPJOHGPC.PJOLDGINECL(this);
			}
			else
			{
				pNFIPJOHGPC.KAHPDLCHJAH(this);
				DFDGLBKDCCA();
			}
			IHFFLIADFLE = IJGFEIPLPLK;
		}
	}

	private void MDBDNPFCHJA(in List<NOIBENINIII> EFNMHDGBFLO)
	{
		JFDNGNLAPGA(in EFNMHDGBFLO);
	}

	void KOBDBDHMMAP.JFDNGNLAPGA(in List<NOIBENINIII> EFNMHDGBFLO)
	{
		//ILSpy generated this explicit interface implementation from .override directive in MDBDNPFCHJA
		this.MDBDNPFCHJA(in EFNMHDGBFLO);
	}
}
