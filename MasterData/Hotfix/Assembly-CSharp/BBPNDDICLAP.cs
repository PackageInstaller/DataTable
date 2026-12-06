using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class BBPNDDICLAP
{
	public bool GNKDFOFLION;

	public bool OMNDFECODEL;

	public bool PIEMAIFKDFI = true;

	public bool FLALDOKDFIN;

	public bool FMBALMEJHFD;

	public bool DIIEKPHMJEH;

	public bool HKKILDNLJLL;

	public int IBDCOGICIAG = 1;

	public EHJPBJFCPOH PILNBAFEOMK;

	public Dictionary<uint, GameObject> EBGBKKNOIAG;

	public bool FJPPJJNCGLN;

	public bool IDNEKIDAJPJ = true;

	public bool MDAJNLKHONK = true;

	public GameObject EDHABDCCAGI;

	private KCHNLLDIIBC PKIDNMFEDKI;

	public GameObject LDODPLIDHMB
	{
		get
		{
			if (PKIDNMFEDKI == null)
			{
				return null;
			}
			return PKIDNMFEDKI.HPNCBABFHJB;
		}
	}

	private bool IGJNDBPMEBF(EHJPBJFCPOH FAGMGGJEEDO)
	{
		EHJPBJFCPOH pILNBAFEOMK = PILNBAFEOMK;
		return pILNBAFEOMK.JECAEOBFMFA(FAGMGGJEEDO);
	}

	public static BBPNDDICLAP EPBGECLOGCC()
	{
		BBPNDDICLAP bBPNDDICLAP = new BBPNDDICLAP();
		bBPNDDICLAP.PIEMAIFKDFI = true;
		bBPNDDICLAP.OMNDFECODEL = true;
		bBPNDDICLAP.PIEMAIFKDFI = true;
		bBPNDDICLAP.FLALDOKDFIN = false;
		bBPNDDICLAP.IBDCOGICIAG = 1;
		return bBPNDDICLAP;
	}

	public bool LPKOKEOFMCD(EHJPBJFCPOH LKKHHJNNCJD)
	{
		if (PKIDNMFEDKI == null)
		{
			return false;
		}
		if (!IGJNDBPMEBF(LKKHHJNNCJD) || PKIDNMFEDKI.EGOJEMFHDFD)
		{
			return false;
		}
		return true;
	}

	public Task<PFINFPEHDME> MJPFBJJGMND(GameObject KHIHPOCOBKE = null)
	{
		PKIDNMFEDKI = new KCHNLLDIIBC(this);
		PKIDNMFEDKI.HPNCBABFHJB = KHIHPOCOBKE;
		return PKIDNMFEDKI.HCNACLAIJAB();
	}

	public void HHEBKGAAHHB()
	{
		PKIDNMFEDKI?.GCOIBHGFMOC();
	}
}
