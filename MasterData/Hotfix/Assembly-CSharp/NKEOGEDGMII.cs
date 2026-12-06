using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Lenna.MiniGame.AIBehaviorTree;
using UnityEngine;

public class NKEOGEDGMII
{
	private List<AJKNCHEJGEA> LEMLCOCEAMA = new List<AJKNCHEJGEA>();

	private List<AJKNCHEJGEA> FHGHFIFDFII = new List<AJKNCHEJGEA>();

	public int BJOJECODFEJ;

	private Func<string, string, string, PIODBEFPPLA, Transform> MFHOEHJOOCB;

	private List<GBKHJPLILON> JFHHINLCCPG = new List<GBKHJPLILON>();

	private Transform KNPPPMHCHIL;

	public MiniShootBTHelper CAPFEJMBMHK;

	private void AIKCNCFPALP(ICDFCOGBEKM PLIAKPIMEOB)
	{
		AJKNCHEJGEA item = Singleton<KDKFCFONNNI>.Instance.IGEEDENCGJL(PLIAKPIMEOB.GKMGBNOHFFP, NLIMPHIJKII, PLIAKPIMEOB);
		LEMLCOCEAMA.Add(item);
	}

	private void LCBIAIAMCKB(object BPNAMLNEDMJ)
	{
		ICDFCOGBEKM iCDFCOGBEKM = BPNAMLNEDMJ as ICDFCOGBEKM;
		for (int i = 0; i < iCDFCOGBEKM.FJMLGHKEKDK; i++)
		{
			JPODAEMLIHE dataById = LKPKEOCIFAI.BJJHKPBDEIA.GetDataById(iCDFCOGBEKM.GEEGCDFMLFE);
			if (BJOJECODFEJ >= LKPKEOCIFAI.FMPFNFEDJJM.IMHAGAPJHCN && dataById.EOOIAAJDIFK != 2)
			{
				break;
			}
			int index = UnityEngine.Random.Range(0, iCDFCOGBEKM.OMDGCBEDBJH.Count - 1);
			LJLOBGKBOFK(iCDFCOGBEKM.GEEGCDFMLFE, (int)iCDFCOGBEKM.OMDGCBEDBJH[index]);
		}
	}

	private void NLIMPHIJKII(object BPNAMLNEDMJ)
	{
		ICDFCOGBEKM iCDFCOGBEKM = BPNAMLNEDMJ as ICDFCOGBEKM;
		int jJPNBBMLPBG = Mathf.CeilToInt((float)((double)(iCDFCOGBEKM.FEMODDLOBEC - iCDFCOGBEKM.GKMGBNOHFFP) / iCDFCOGBEKM.JJBGBNHILAD));
		AJKNCHEJGEA item = Singleton<KDKFCFONNNI>.Instance.IGEEDENCGJL((float)iCDFCOGBEKM.JJBGBNHILAD, LCBIAIAMCKB, iCDFCOGBEKM, jJPNBBMLPBG);
		FHGHFIFDFII.Add(item);
	}

	public void LPGHBBNLIFA(List<GBKHJPLILON> LNHLNNNNGJC, Transform EPJMHDPGOAF)
	{
		JFHHINLCCPG = LNHLNNNNGJC;
		KNPPPMHCHIL = EPJMHDPGOAF;
	}

	public void HLHCCAOPBDN(uint PAPNJOHELJJ, Func<string, string, string, PIODBEFPPLA, Transform> MDFLAEFHIEB)
	{
		MFHOEHJOOCB = MDFLAEFHIEB;
		BJOJECODFEJ = 0;
		CKPMLJPHPNA dataById = LKPKEOCIFAI.OHCLNJCLKFK.GetDataById(PAPNJOHELJJ);
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			ICDFCOGBEKM dataById2 = LKPKEOCIFAI.BJEKOIGPMDL.GetDataById(dataById.BJHIGAPDGBP[i]);
			AIKCNCFPALP(dataById2);
		}
		CAPFEJMBMHK = global::MHBIAGNFBKD<MiniShootBTHelper>.EEHDNOKMDPB();
	}

	public bool HBPHEIILNLA(Vector3 HIBJHKBGELE)
	{
		if (HIBJHKBGELE.y > OMMJIBKJKGE.NLKMCAIAPEJ || HIBJHKBGELE.y < 0f - OMMJIBKJKGE.NLKMCAIAPEJ || HIBJHKBGELE.x > OMMJIBKJKGE.AJPDHGEJOHN || HIBJHKBGELE.x < 0f - OMMJIBKJKGE.AJPDHGEJOHN)
		{
			return false;
		}
		return true;
	}

	public void LJLOBGKBOFK(uint HPHLKCHOPPC, int FDFDMHAIGAM)
	{
		JPODAEMLIHE dataById = LKPKEOCIFAI.BJJHKPBDEIA.GetDataById(HPHLKCHOPPC);
		GBKHJPLILON gBKHJPLILON = Singleton<FOIODEOPAEC>.Instance.GMBACJEEACH<GBKHJPLILON>();
		JFHHINLCCPG.Add(gBKHJPLILON);
		gBKHJPLILON.MPCNKJNKGOL(HPHLKCHOPPC);
		gBKHJPLILON.CDPLKDCPBLG(DGKDNCJNPGJ);
		Transform transform = MFHOEHJOOCB(dataById.PEJHJCMIFHL, dataById.BJPHPFFLPPA, dataById.FEKIJHAGONK, PIODBEFPPLA.Monster_Spine);
		transform.position = GPLNPIGGKDK(FDFDMHAIGAM);
		transform.localScale = new Vector3((float)dataById.NLEPJEHDPIN, (float)dataById.NLEPJEHDPIN, transform.localScale.z);
		gBKHJPLILON.AHPPCKAIMPI(transform);
		Collider component = transform.Find("Spine/AutoGenerate_Scene(Clone)").GetComponent<Collider>();
		Collider component2 = transform.GetComponent<Collider>();
		if (component2 != null)
		{
			component2.isTrigger = false;
		}
		if (component != null)
		{
			component.enabled = false;
		}
		BJOJECODFEJ++;
		HLOFELBABKB.MOCIFMCAHLK(NBCKPKBLDHA.MonsterBorn, Singleton<LLDABKLNGOM>.Instance.PPBOFMPEBEC().FLAEIHHNCPF, gBKHJPLILON);
		List<NDJJBNPAELA> list = Singleton<LLDABKLNGOM>.Instance.PPBOFMPEBEC().PHPBJHLOKGP();
		for (int i = 0; i < list.Count; i++)
		{
			HLOFELBABKB.MOCIFMCAHLK(NBCKPKBLDHA.MonsterBorn, list.get_Item(i), gBKHJPLILON);
		}
		for (int j = 0; j < dataById.HEENKKEOHHD.Count; j++)
		{
			Singleton<OPBJLPKHLLO>.Instance.GEJCCALCACH((uint)dataById.HEENKKEOHHD[j], gBKHJPLILON);
		}
	}

	public void HAMEMBJNMJB()
	{
		for (int i = 0; i < LEMLCOCEAMA.Count; i++)
		{
			if (LEMLCOCEAMA.get_Item(i) != null)
			{
				LEMLCOCEAMA.get_Item(i).OFCHJEBIIKP();
			}
		}
		for (int j = 0; j < FHGHFIFDFII.Count; j++)
		{
			if (FHGHFIFDFII.get_Item(j) != null)
			{
				FHGHFIFDFII.get_Item(j).OFCHJEBIIKP();
			}
		}
		LEMLCOCEAMA.Clear();
		FHGHFIFDFII.Clear();
	}

	public void GDGJKAAONEA()
	{
		CAPFEJMBMHK.UnloadAssets();
	}

	public Vector3 GPLNPIGGKDK(int LMOJOLOLOCJ)
	{
		Vector3 vector = new Vector3(KNPPPMHCHIL.position.x + OMMJIBKJKGE.GHOJOBCEANM.get_Item((HBOBNINIPGL)LMOJOLOLOCJ).x + (float)UnityEngine.Random.Range(1, 5), KNPPPMHCHIL.position.y + OMMJIBKJKGE.GHOJOBCEANM.get_Item((HBOBNINIPGL)LMOJOLOLOCJ).y + (float)UnityEngine.Random.Range(1, 5), 0f);
		int num = 1;
		while (!HBPHEIILNLA(vector) && num < 16)
		{
			HBOBNINIPGL key = (HBOBNINIPGL)num;
			vector = new Vector3(KNPPPMHCHIL.position.x + OMMJIBKJKGE.GHOJOBCEANM.get_Item(key).x + (float)UnityEngine.Random.Range(1, 5), KNPPPMHCHIL.position.y + OMMJIBKJKGE.GHOJOBCEANM.get_Item(key).y + (float)UnityEngine.Random.Range(1, 5), 0f);
			num++;
		}
		return vector;
	}

	public void DGKDNCJNPGJ()
	{
		BJOJECODFEJ--;
		if (BJOJECODFEJ < 0)
		{
			BJOJECODFEJ = 0;
		}
	}
}
