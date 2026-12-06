using System;
using System.Collections.Generic;
using Darkov.Common;
using UnityEngine;

public class HMIIBBJDHCE : NNMDFGDHBIO
{
	public struct NPMDDONACHN
	{
		public GAOIAFMJJNA EOOGFICNNAN;

		public Vector3 BMPKMJAHGJB;

		public uint GIBDKHGPEMH;

		public uint DECAHODEMEC;
	}

	private EMNMIEHMDCH OMNGJOGKHCF;

	private List<NOIBENINIII> DCCEMOHLLOM = new List<NOIBENINIII>();

	private List<NOIBENINIII> GAEHEMMKHBK = new List<NOIBENINIII>();

	private readonly List<uint> FGOHEGNBCKP = new List<uint>();

	private const int KHEPNDFKKPG = 401;

	public Vector3 HGIKCDLBACE
	{
		get
		{
			CGPOAPOLCBL(out var PLBJLNMMDCI);
			return PLBJLNMMDCI;
		}
	}

	public void GDHMAOJKBJI()
	{
		foreach (NOIBENINIII item in GAEHEMMKHBK)
		{
			item.LJLGPNJMHOH?.LPPAJJGAGKC(MECPMNFJJNA.Dead);
		}
		GAEHEMMKHBK.Clear();
	}

	public DEADNLFFIOM? EBNAEJAJIGC(JCKMLKBLMDJ JKLAMMCFAPA)
	{
		if (JKLAMMCFAPA == null)
		{
			return null;
		}
		PEMFKELGDOC pEMFKELGDOC = PMOPOAMOAHO.KKEFBKJAOGA<PEMFKELGDOC>();
		if (pEMFKELGDOC == null)
		{
			return null;
		}
		DEADNLFFIOM value = pEMFKELGDOC.JODFMCKMELC(JKLAMMCFAPA);
		if (value.DECAHODEMEC == 0)
		{
			return null;
		}
		return value;
	}

	public override void DMACILDKJIL()
	{
	}

	public void AGJJILOMFML(Action<NOIBENINIII> JJKNCOLEFOO)
	{
		foreach (NOIBENINIII item in DCCEMOHLLOM)
		{
			JJKNCOLEFOO(item);
		}
	}

	public DEADNLFFIOM? EBNAEJAJIGC(Vector3 OPADFCOKLIM, uint KAADGAMFEPM, uint CNIAKPFKFJF, uint CGHLOLKOIKH)
	{
		JCKMLKBLMDJ jKLAMMCFAPA = NGDIJPDKLBN(OPADFCOKLIM, KAADGAMFEPM, (int)CNIAKPFKFJF, CGHLOLKOIKH);
		return EBNAEJAJIGC(jKLAMMCFAPA);
	}

	public DEADNLFFIOM? EBNAEJAJIGC(Vector3 OPADFCOKLIM, uint KAADGAMFEPM)
	{
		JCKMLKBLMDJ jKLAMMCFAPA = NGDIJPDKLBN(OPADFCOKLIM, KAADGAMFEPM, -1, 0u);
		return EBNAEJAJIGC(jKLAMMCFAPA);
	}

	public void KEMIAGFMJKO(EMNMIEHMDCH IAIFFMAPALJ)
	{
		OMNGJOGKHCF = IAIFFMAPALJ;
	}

	public override void HFDIIEGCJFF()
	{
		JCFBEKBMEJI.AFHDFIAFOOI.KPBJKCGABCO();
	}

	private static JCKMLKBLMDJ GLCHFDMKLMO(Vector3 OPADFCOKLIM, uint KAADGAMFEPM, int CNIAKPFKFJF, uint CGHLOLKOIKH, FHCOGMKFCOD KIPKCBBNAHF, BJDKAJNLCPA HNMAKIIFAMF)
	{
		return new JCKMLKBLMDJ
		{
			ONACGFGNJJF = KAADGAMFEPM,
			MMDABBJGEAC = CNIAKPFKFJF,
			CBLHHMLLKCE = CGHLOLKOIKH,
			IJDOCFBBHPN = OPADFCOKLIM,
			DIHCNFDOPII = Vector3.zero,
			JPKOJNKLDOP = (OAJMNCFBCPF)KIPKCBBNAHF.LHLFAFMGAAP,
			HNMAKIIFAMF = HNMAKIIFAMF
		};
	}

	public void AIBFAOKEHDA(NOIBENINIII IAFKOFHBCBI)
	{
		if (IAFKOFHBCBI != null)
		{
			switch (IAFKOFHBCBI.EOOGFICNNAN)
			{
			case GAOIAFMJJNA.EnemyEntity:
				GAEHEMMKHBK.Add(IAFKOFHBCBI);
				break;
			case GAOIAFMJJNA.InterationEntity:
				DCCEMOHLLOM.Add(IAFKOFHBCBI);
				break;
			}
		}
	}

	public void PJMAMFHNOPA()
	{
		PEMFKELGDOC pEMFKELGDOC = PMOPOAMOAHO.KKEFBKJAOGA<PEMFKELGDOC>();
		CHEAHDJOHAJ cHEAHDJOHAJ = pEMFKELGDOC?.MEBNEHKPNOP;
		List<uint> list = new List<uint>(GAEHEMMKHBK.Count);
		foreach (NOIBENINIII item in GAEHEMMKHBK)
		{
			if (item != null)
			{
				list.Add(item.DECAHODEMEC);
			}
		}
		foreach (uint item2 in list)
		{
			cHEAHDJOHAJ?.HDANHJCMGNF(item2);
		}
		GAEHEMMKHBK.Clear();
		foreach (uint item3 in FGOHEGNBCKP)
		{
			cHEAHDJOHAJ?.HDANHJCMGNF(item3);
			pEMFKELGDOC?.NKJOPIIPPCE(item3);
			pEMFKELGDOC?.BBFLBABAMJG?.BPHECINOEEH(item3);
		}
		FGOHEGNBCKP.Clear();
		pEMFKELGDOC?.ABKACOPCGEL();
		pEMFKELGDOC?.KIPJFHOIHOL(PFOODOBIPBM.Monster);
	}

	public bool CGPOAPOLCBL(out Vector3 PLBJLNMMDCI)
	{
		Transform transform = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL?.DIMLPEDMIBI?.FMFKPIGFEJD;
		if (transform != null)
		{
			PLBJLNMMDCI = transform.position;
			return true;
		}
		DarkovPlayerSpawnPointConfig darkovPlayerSpawnPointConfig = DMAIBPDOCDD.PFHNHIIOKBJ?.ODCBCLAGCEA<BKMDJICAOOE>()?.GIOBHAJFLIB();
		if (darkovPlayerSpawnPointConfig != null)
		{
			PLBJLNMMDCI = darkovPlayerSpawnPointConfig.position;
			return true;
		}
		PLBJLNMMDCI = Vector3.zero;
		return false;
	}

	public void EGNJDIPIEGK(Action<NOIBENINIII> JJKNCOLEFOO)
	{
		foreach (NOIBENINIII item in GAEHEMMKHBK)
		{
			JJKNCOLEFOO(item);
		}
	}

	private JCKMLKBLMDJ NGDIJPDKLBN(Vector3 OPADFCOKLIM, uint KAADGAMFEPM, int CNIAKPFKFJF, uint CGHLOLKOIKH)
	{
		if (KAADGAMFEPM == 0)
		{
			return null;
		}
		FHCOGMKFCOD dataById = LKPKEOCIFAI.KBIPJHOOKDL.GetDataById(KAADGAMFEPM);
		if (dataById == null || dataById.FPGEFLMBLHH == 0)
		{
			return null;
		}
		BJDKAJNLCPA bJDKAJNLCPA = new BJDKAJNLCPA(dataById.FPGEFLMBLHH);
		if (bJDKAJNLCPA.JCKANLNOLGO == null)
		{
			return null;
		}
		return GLCHFDMKLMO(OPADFCOKLIM, KAADGAMFEPM, CNIAKPFKFJF, CGHLOLKOIKH, dataById, bJDKAJNLCPA);
	}

	public override void BIAFEHHDHEF()
	{
	}

	public void EFGFLBECIAI(NOIBENINIII IAFKOFHBCBI)
	{
		if (IAFKOFHBCBI != null)
		{
			GAEHEMMKHBK.Remove(IAFKOFHBCBI);
			DCCEMOHLLOM.Remove(IAFKOFHBCBI);
			DMAIBPDOCDD.DDIEJIKCEEN?.KDKGEIJDIAG(IAFKOFHBCBI);
		}
	}
}
