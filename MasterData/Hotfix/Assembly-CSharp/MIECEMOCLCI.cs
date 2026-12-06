using System.Collections.Generic;
using GF.DarKov.ECS;
using UnityEngine;
using UnityEngine.AI;

public class MIECEMOCLCI : BOKNLBMHDEO, JCMIIHNGEBA, IAOOPEPOJDO
{
	private class FHKPIDEKPMH
	{
		public DkElevatorBlock AKFBPHIKGDJ;

		public Vector3 EDCPCDJKFEG;

		public NavMeshObstacle HLIKMCLCCBP;

		public uint FCMAJAJKKPG;

		public bool CLMHKIKNFKA;

		public FHKPIDEKPMH()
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

	private readonly List<FHKPIDEKPMH> FBMNLPLJCII = new List<FHKPIDEKPMH>();

	private int MBGHKIFMNKP = -1;

	public void LBDLCCAFBDM(KLEJAKJNEKA IMKMEEMFBJP)
	{
		NHCFJBINENH();
	}

	public override void GCOIBHGFMOC()
	{
		base.GCOIBHGFMOC();
		NHCFJBINENH();
	}

	public void OKGJPLHBPJC(KLEJAKJNEKA IMKMEEMFBJP)
	{
	}

	private void NHCFJBINENH()
	{
		GADAGKNKBLD gADAGKNKBLD = DNCPDCJEAIG?.MAOHHLJACDI?.DIJDNBIMFDD;
		for (int i = 0; i < FBMNLPLJCII.Count; i++)
		{
			FHKPIDEKPMH fHKPIDEKPMH = FBMNLPLJCII.get_Item(i);
			if (fHKPIDEKPMH.FCMAJAJKKPG != 0)
			{
				gADAGKNKBLD?.GIFNBCLLOAB(fHKPIDEKPMH.FCMAJAJKKPG);
				fHKPIDEKPMH.FCMAJAJKKPG = 0u;
			}
			if (fHKPIDEKPMH.HLIKMCLCCBP != null)
			{
				Object.Destroy(fHKPIDEKPMH.HLIKMCLCCBP);
				fHKPIDEKPMH.HLIKMCLCCBP = null;
			}
		}
		FBMNLPLJCII.Clear();
		MBGHKIFMNKP = -1;
	}

	public void HKNEPIEJNNK(KLEJAKJNEKA IMKMEEMFBJP)
	{
		PCNNFPOIJNN(IMKMEEMFBJP);
		int dCNCKLOKFJM = (int)(DNCPDCJEAIG.MAOHHLJACDI.EFNIKCHMADF?.CAALNAJGKJO ?? 0);
		AHFDAIKGOHE((uint)dCNCKLOKFJM, KOIOGLNOFPH: true);
	}

	private void PCNNFPOIJNN(KLEJAKJNEKA IMKMEEMFBJP)
	{
		NHCFJBINENH();
		if (!IMKMEEMFBJP.KABMFOHBPCK<DkElevatorBlock>(out var COAFHLEADCK) || COAFHLEADCK == null)
		{
			return;
		}
		Transform transform = DNCPDCJEAIG.FMFKPIGFEJD;
		DkElevatorBlock[] array = COAFHLEADCK;
		foreach (DkElevatorBlock dkElevatorBlock in array)
		{
			if (!(dkElevatorBlock == null))
			{
				FHKPIDEKPMH fHKPIDEKPMH = new FHKPIDEKPMH
				{
					AKFBPHIKGDJ = dkElevatorBlock,
					CLMHKIKNFKA = false
				};
				Vector3 position = dkElevatorBlock.transform.TransformPoint(dkElevatorBlock.Center);
				fHKPIDEKPMH.EDCPCDJKFEG = ((transform != null) ? transform.InverseTransformPoint(position) : dkElevatorBlock.Center);
				if (dkElevatorBlock.BlockMove)
				{
					fHKPIDEKPMH.HLIKMCLCCBP = PBMHOALHGPH(dkElevatorBlock);
				}
				FBMNLPLJCII.Add(fHKPIDEKPMH);
			}
		}
	}

	public void PMJGEMOPFGI(ref JHBBJCFBLBE IPGDKGJKDNO)
	{
		if (IPGDKGJKDNO.FJLCJIEGCKC == GNGCBBDALLC.StateChange)
		{
			AHFDAIKGOHE(KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC), KOIOGLNOFPH: false);
		}
	}

	private void AHFDAIKGOHE(uint DCNCKLOKFJM, bool KOIOGLNOFPH)
	{
		if (!KOIOGLNOFPH && MBGHKIFMNKP == (int)DCNCKLOKFJM)
		{
			return;
		}
		MBGHKIFMNKP = (int)DCNCKLOKFJM;
		for (int i = 0; i < FBMNLPLJCII.Count; i++)
		{
			FHKPIDEKPMH fHKPIDEKPMH = FBMNLPLJCII.get_Item(i);
			bool flag = fHKPIDEKPMH.AKFBPHIKGDJ != null && fHKPIDEKPMH.AKFBPHIKGDJ.KPFLJOKHAHN(DCNCKLOKFJM);
			if (KOIOGLNOFPH || flag != fHKPIDEKPMH.CLMHKIKNFKA)
			{
				fHKPIDEKPMH.CLMHKIKNFKA = flag;
				EKAFGBMMABM(fHKPIDEKPMH, flag);
			}
		}
	}

	private NavMeshObstacle PBMHOALHGPH(DkElevatorBlock OHOBGIGFMNL)
	{
		NavMeshObstacle navMeshObstacle = OHOBGIGFMNL.gameObject.GetComponent<NavMeshObstacle>();
		if (navMeshObstacle == null)
		{
			navMeshObstacle = OHOBGIGFMNL.gameObject.AddComponent<NavMeshObstacle>();
		}
		if (OHOBGIGFMNL.Shape == JJHIGFGHGMP.Sphere)
		{
			navMeshObstacle.shape = NavMeshObstacleShape.Capsule;
			navMeshObstacle.radius = OHOBGIGFMNL.Size.x * 0.5f;
			navMeshObstacle.height = OHOBGIGFMNL.Size.y;
		}
		else
		{
			navMeshObstacle.shape = NavMeshObstacleShape.Box;
			navMeshObstacle.size = OHOBGIGFMNL.Size;
		}
		navMeshObstacle.center = OHOBGIGFMNL.Center;
		navMeshObstacle.carving = true;
		navMeshObstacle.enabled = false;
		return navMeshObstacle;
	}

	private void EKAFGBMMABM(FHKPIDEKPMH HBPIDIGCCAA, bool ECACABAAFDJ)
	{
		DkElevatorBlock aKFBPHIKGDJ = HBPIDIGCCAA.AKFBPHIKGDJ;
		if (aKFBPHIKGDJ == null)
		{
			return;
		}
		if (aKFBPHIKGDJ.BlockMove && HBPIDIGCCAA.HLIKMCLCCBP != null)
		{
			HBPIDIGCCAA.HLIKMCLCCBP.enabled = ECACABAAFDJ;
		}
		if (!aKFBPHIKGDJ.BlockBullet)
		{
			return;
		}
		GADAGKNKBLD gADAGKNKBLD = DNCPDCJEAIG.MAOHHLJACDI?.DIJDNBIMFDD;
		if (gADAGKNKBLD == null)
		{
			return;
		}
		if (ECACABAAFDJ)
		{
			if (HBPIDIGCCAA.FCMAJAJKKPG == 0)
			{
				GBKHGKCNLLH.DDMOFGMNPKJ dDMOFGMNPKJ = gADAGKNKBLD.FEHOFIPDOFP(aKFBPHIKGDJ.Shape, HBPIDIGCCAA.EDCPCDJKFEG, aKFBPHIKGDJ.Size, 2u, null, null, DEPMOMBNFMD: true, IAJKGPBALMF.Dynamic);
				if (dDMOFGMNPKJ != null)
				{
					HBPIDIGCCAA.FCMAJAJKKPG = dDMOFGMNPKJ.BJHIGAPDGBP;
				}
			}
		}
		else if (HBPIDIGCCAA.FCMAJAJKKPG != 0)
		{
			gADAGKNKBLD.GIFNBCLLOAB(HBPIDIGCCAA.FCMAJAJKKPG);
			HBPIDIGCCAA.FCMAJAJKKPG = 0u;
		}
	}
}
