using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommonFrameWork;
using GF2.FixedMath;
using UnityEngine;
using UnityEngine.Animations;

public abstract class KMBHCBGEHHO : JEDDCELOEPH.CLFPKNOMCEK
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct IPAMCNKCOBF
	{
		public AAAJCPJMFMI triggerTargets;
	}

	protected GEDOJPFMCMG HPAFCLOADNP;

	protected GEDOJPFMCMG CBIJMMCFJHF;

	protected long OFFAKJBBJKM;

	protected Vector3 DJBLFJKCJLB;

	protected BOJFGPGNBNC MPMAPCFLIBO;

	private List<HBLOAPNMMHD> OJIEDANAOGO;

	protected HOOKCBGHHLC EEHCHIFFHAA;

	private NKHLABCOKNA MODDFOIKNPA;

	private bool LFBMIHFAFGL;

	private AAAJCPJMFMI NOGPKGLFCOO;

	private List<JEMOHMDKCNI> CHNPCMDGHMM = new List<JEMOHMDKCNI>();

	private List<JEMOHMDKCNI> DMOFGDDFFPP = new List<JEMOHMDKCNI>();

	public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, global::LKIEDBJHDOG<HGIFCJABNKJ> PPDCFMMNJGJ)
	{
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		if (LFBMIHFAFGL)
		{
			Singleton<GHGCBIIEHFO>.Instance.EKPPLAFCKAO();
			LFBMIHFAFGL = false;
		}
		FNNNLPCCLJI();
	}

	[CompilerGenerated]
	internal static bool DNPHANOLACP(long IHCHOJFOAAJ, ref IPAMCNKCOBF P_1)
	{
		foreach (HBLOAPNMMHD item in P_1.triggerTargets)
		{
			if (item.KALMAAAPHMK(IHCHOJFOAAJ))
			{
				return true;
			}
		}
		return false;
	}

	protected void FNNNLPCCLJI()
	{
		foreach (JEMOHMDKCNI item in CHNPCMDGHMM)
		{
			Singleton<INILNBIPACN>.Instance.GHFKEKEHHMO(item.GPNEDNDNELJ, KGLHBNLBMMA: true);
			if (item.FGHIOHCPJCF is HCMEGELGGDA hCMEGELGGDA)
			{
				hCMEGELGGDA.KJJPACNHDDO(NDFEHLFMKEE.All, JMIBAFKJDJF: true);
			}
			item.OGBAHCALEMB = false;
		}
		CHNPCMDGHMM.Clear();
		foreach (JEMOHMDKCNI item2 in DMOFGDDFFPP)
		{
			item2.AOJJHIILIGN(IMBDBDFDNLH: true);
		}
		DMOFGDDFFPP.Clear();
	}

	protected Transform GNLNKDHEIOH(SkillVirtualCameraAgent EBDEMDMMCBO, Vector3 HIBJHKBGELE, Vector3 MKEMAJFGGCH)
	{
		Transform transform = EBDEMDMMCBO.transform.Find("CameraTarget");
		if (transform == null)
		{
			transform = new GameObject("CameraTarget").transform;
			transform.SetParent(EBDEMDMMCBO.transform);
		}
		transform.position = HIBJHKBGELE;
		transform.forward = -MKEMAJFGGCH;
		return transform;
	}

	public override void GBFEFEANGBB(bool ECACABAAFDJ)
	{
		base.GBFEFEANGBB(ECACABAAFDJ);
		if (!ECACABAAFDJ && LFBMIHFAFGL)
		{
			Singleton<GHGCBIIEHFO>.Instance.EKPPLAFCKAO();
			LFBMIHFAFGL = false;
		}
	}

	protected void MPCNKJNKGOL(DNJBEJGCEKM IHIJNGMLPPK)
	{
		HPAFCLOADNP = IHIJNGMLPPK.JOKJKBCBJAG("SkillAttacker") as GEDOJPFMCMG;
		CBIJMMCFJHF = IHIJNGMLPPK.JOKJKBCBJAG("SkillTargetRole") as GEDOJPFMCMG;
		OFFAKJBBJKM = 0L;
		DJBLFJKCJLB = (Vector3)IHIJNGMLPPK.JOKJKBCBJAG("SkillTargetPos");
		if (CBIJMMCFJHF != null)
		{
			OFFAKJBBJKM = CBIJMMCFJHF.GPNEDNDNELJ;
		}
		else
		{
			DJBLFJKCJLB += new Vector3(0f, 0.5f, 0f);
		}
		MPMAPCFLIBO = HPAFCLOADNP.AEMIODFJKKJ as BOJFGPGNBNC;
		OJIEDANAOGO = IHIJNGMLPPK.JOKJKBCBJAG("SkillCameraBatchTargets") as List<HBLOAPNMMHD>;
		if (IHIJNGMLPPK.NGKDJOAJPGD is NKHLABCOKNA nKHLABCOKNA)
		{
			EEHCHIFFHAA = nKHLABCOKNA.HNOBDDMAMNP;
			MODDFOIKNPA = nKHLABCOKNA;
		}
		else
		{
			EEHCHIFFHAA = IHIJNGMLPPK.JOKJKBCBJAG("SkillCameraBattleData") as HOOKCBGHHLC;
			MODDFOIKNPA = null;
		}
		NOGPKGLFCOO = IHIJNGMLPPK.JOKJKBCBJAG("TriggerTargets") as AAAJCPJMFMI;
	}

	private List<Transform> BJICJNCHKBB()
	{
		if (MODDFOIKNPA == null || MODDFOIKNPA.HNOBDDMAMNP.IJIKJPIEEGG != BNHJPKNHGOC.VolleyFire)
		{
			return null;
		}
		IReadOnlyList<GGIAAFEAFKI> readOnlyList = MODDFOIKNPA.BJAKBBCDHGF;
		if (readOnlyList == null || readOnlyList.Count == 0)
		{
			return null;
		}
		List<Transform> list = new List<Transform>(readOnlyList.Count);
		JPIBEPHOMCD jPIBEPHOMCD = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI;
		foreach (GGIAAFEAFKI item in readOnlyList)
		{
			if (jPIBEPHOMCD.FCEHIPINJJN(item.GPNEDNDNELJ) is HCMEGELGGDA { JEMOHMDKCNI: not null } hCMEGELGGDA && hCMEGELGGDA.JEMOHMDKCNI.JLJJLHALGAD is GameObject gameObject)
			{
				list.Add(gameObject.transform);
			}
		}
		if (list.Count <= 0)
		{
			return null;
		}
		return list;
	}

	protected void FHCBHIKEEMO(SkillVirtualCameraAgent EBDEMDMMCBO)
	{
		EBDEMDMMCBO.virtualCamera.transform.position = DOOKJHKEONF.JHHCDCPEHGA;
		Vector3 vector = DJBLFJKCJLB - MPMAPCFLIBO.BMPKMJAHGJB;
		vector.y = 0f;
		float magnitude = vector.magnitude;
		vector = vector.normalized;
		IJBKALPFKGK(EEHCHIFFHAA, NOGPKGLFCOO, DJBLFJKCJLB);
		Transform transform = GNLNKDHEIOH(EBDEMDMMCBO, DJBLFJKCJLB, vector);
		FollowConstraint componentInChildren = EBDEMDMMCBO.GetComponentInChildren<FollowConstraint>();
		Transform transform2;
		if (componentInChildren != null)
		{
			componentInChildren.MPCNKJNKGOL(MPMAPCFLIBO.HFGLPCNFDFP(), transform);
			transform2 = componentInChildren.transform;
			CameraAngel componentInChildren2 = HPNEGFGKGCA.GetComponentInChildren<CameraAngel>();
			if (componentInChildren2 != null)
			{
				componentInChildren2.source = componentInChildren.transform;
				componentInChildren2.target = transform;
				componentInChildren2.virtualCamera = AIMBMNHBDAE;
			}
		}
		else
		{
			PositionConstraint positionConstraint = KINLHOPGGPC(EBDEMDMMCBO.transform, "CameraFollow", MPMAPCFLIBO.BIMLIPCAPBJ);
			transform2 = positionConstraint.transform;
			if (magnitude < 0.2f)
			{
				positionConstraint.transform.forward = MPMAPCFLIBO.KEDKDBNFCJF;
			}
			else
			{
				positionConstraint.transform.forward = vector;
			}
		}
		Transform iKNLPIPNKEC = null;
		if (null != MPMAPCFLIBO.HGHLEDBPONB)
		{
			Transform transform3 = KINLHOPGGPC(HPNEGFGKGCA.transform, "CameraAttackFoot", MPMAPCFLIBO.HGHLEDBPONB).transform;
			transform3.forward = vector;
			iKNLPIPNKEC = transform3;
		}
		List<BGEFDIBBKBF> list = new List<BGEFDIBBKBF>(NOGPKGLFCOO?.PLOJGEPEHHL ?? 0);
		if (NOGPKGLFCOO != null)
		{
			foreach (HBLOAPNMMHD item in NOGPKGLFCOO)
			{
				if (item.MAIFGBJHICL(out var LIJJOLOBPEF))
				{
					list.Add(LIJJOLOBPEF);
				}
			}
			foreach (HBLOAPNMMHD item2 in OJIEDANAOGO)
			{
				if (item2.MAIFGBJHICL(out var LIJJOLOBPEF2))
				{
					list.Add(LIJJOLOBPEF2);
				}
			}
		}
		Transform jICAPEPNJOI = null;
		if (HPAFCLOADNP is JLHMKBPLDGB jLHMKBPLDGB)
		{
			jICAPEPNJOI = jLHMKBPLDGB.JEMOHMDKCNI.BIMLIPCAPBJ;
		}
		else if (HPAFCLOADNP is OAPGPFCGHPA oAPGPFCGHPA)
		{
			jICAPEPNJOI = ((JLHMKBPLDGB)Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(oAPGPFCGHPA.HAGCIPIKHFH)).JEMOHMDKCNI.HGHLEDBPONB;
		}
		List<Transform> jNLNHFJIEJB = BJICJNCHKBB();
		EBDEMDMMCBO.MPCNKJNKGOL(MPMAPCFLIBO, transform2, MPMAPCFLIBO.BIMLIPCAPBJ, transform, DOOKJHKEONF.PGMDKDCJLPH, EEHCHIFFHAA, list, iKNLPIPNKEC, jICAPEPNJOI, HPAFCLOADNP.BHHDFGNPJGE, jNLNHFJIEJB);
		if (EBDEMDMMCBO.depthBlur && DOOKJHKEONF.ECACABAAFDJ)
		{
			Singleton<GHGCBIIEHFO>.Instance.NKJGKHAJDBN(MPMAPCFLIBO.BMPKMJAHGJB, DJBLFJKCJLB);
			LFBMIHFAFGL = true;
		}
	}

	private void IJBKALPFKGK(HOOKCBGHHLC LKALAAJENMF, AAAJCPJMFMI DLDDFLGAKPC, Vector3 AFEANGCIHIP)
	{
		IPAMCNKCOBF iPAMCNKCOBF = default;
		iPAMCNKCOBF.triggerTargets = DLDDFLGAKPC;
		CHNPCMDGHMM.Clear();
		DMOFGDDFFPP.Clear();
		if (!DOOKJHKEONF.ECACABAAFDJ || !LKALAAJENMF.GEGFPOOFMCO.LLFAJDLKHGG)
		{
			return;
		}
		MLGCBFDMNPA mLGCBFDMNPA = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM;
		List<NCNLJOAEJGK> list = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
		PJMCJFAEDFP pGBOJOIBNEE = mLGCBFDMNPA.JINMJKMEGOE.KEAOCKHLLPJ();
		OEOECJDKKGM.MAAEMEEONAF(fixV3.MEKONCAOKFG(MPMAPCFLIBO.BMPKMJAHGJB), fixV3.MEKONCAOKFG(AFEANGCIHIP), pGBOJOIBNEE, list);
		for (int i = 0; i < list.Count; i++)
		{
			long num = mLGCBFDMNPA.PHOLBPNDNGM.HIHGMJKGBID(list.get_Item(i).GPNEDNDNELJ);
			if (num == 0L || num == HPAFCLOADNP.GPNEDNDNELJ || num == OFFAKJBBJKM || DNPHANOLACP(num, ref iPAMCNKCOBF))
			{
				continue;
			}
			HCMEGELGGDA hCMEGELGGDA = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(num);
			if (hCMEGELGGDA != null && !hCMEGELGGDA.LADOMFNPHAO && hCMEGELGGDA.JEMOHMDKCNI != null && !hCMEGELGGDA.JEMOHMDKCNI.OGBAHCALEMB && (!(HPAFCLOADNP is OAPGPFCGHPA oAPGPFCGHPA) || oAPGPFCGHPA.HAGCIPIKHFH != hCMEGELGGDA.GPNEDNDNELJ))
			{
				if (CBIJMMCFJHF is OAPGPFCGHPA oAPGPFCGHPA2 && oAPGPFCGHPA2.HAGCIPIKHFH == hCMEGELGGDA.GPNEDNDNELJ)
				{
					hCMEGELGGDA.JEMOHMDKCNI.AOJJHIILIGN(IMBDBDFDNLH: false);
					DMOFGDDFFPP.Add(hCMEGELGGDA.JEMOHMDKCNI);
					continue;
				}
				Singleton<INILNBIPACN>.Instance.GHFKEKEHHMO(hCMEGELGGDA.GPNEDNDNELJ, KGLHBNLBMMA: false);
				hCMEGELGGDA.KJJPACNHDDO(NDFEHLFMKEE.All, JMIBAFKJDJF: false);
				hCMEGELGGDA.JEMOHMDKCNI.OGBAHCALEMB = true;
				CHNPCMDGHMM.Add(hCMEGELGGDA.JEMOHMDKCNI);
			}
		}
		global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.ReleaseGlobal(list);
	}
}
