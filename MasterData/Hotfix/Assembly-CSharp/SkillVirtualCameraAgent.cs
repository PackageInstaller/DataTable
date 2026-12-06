using System;
using System.Collections.Generic;
using Cinemachine;
using CommonFrameWork;
using GF2.FixedMath;
using UnityEngine;

public class SkillVirtualCameraAgent : MonoBehaviour
{
	public CinemachineVirtualCamera virtualCamera;

	public CinemachineTargetGroup cinemachineTargetGroup;

	[SerializeField]
	private OOOGCOOALJL follow;

	[SerializeField]
	private DIINLJAIGAI followOffset = DIINLJAIGAI.kAdaptive;

	[SerializeField]
	private float customeDistance = 20f;

	public AJMBLMFINJD LookAtMethod;

	[SerializeField]
	private PIMILFHPNJI lookAtLgp;

	[SerializeField]
	private OODCGAFFCGG lookAt;

	[SerializeField]
	private OODCGAFFCGG[] targetGroup = new OODCGAFFCGG[0];

	[SerializeField]
	private OODCGAFFCGG DeafultTarget = OODCGAFFCGG.kTargetPoint;

	private int DOFKHJDCHMA;

	public bool depthBlur;

	public bool cameraSpaceConstraints;

	public bool enablePitchLimits;

	private Dictionary<OODCGAFFCGG, Transform> GLMBDFKPCNB = new Dictionary<OODCGAFFCGG, Transform>();

	private void HNEKJOLMFPK(HOOKCBGHHLC LKALAAJENMF, Vector3 EBMBKEMFICN, Transform IEELGIJIDAL)
	{
		Vector3[] array = LNFHBPPGKGH(LKALAAJENMF, EBMBKEMFICN, IEELGIJIDAL.position);
		for (int i = 0; i < 4; i++)
		{
			Transform transform = GADDJKJLIEC($"p{DOFKHJDCHMA++}");
			transform.position = array[i];
			cinemachineTargetGroup.AddMember(transform, 1f, 1f);
		}
	}

	private Transform GADDJKJLIEC(string LOFOELMBDBM)
	{
		Transform transform = base.transform.Find(LOFOELMBDBM);
		if (transform == null)
		{
			transform = new GameObject(LOFOELMBDBM).transform;
			transform.SetParent(base.transform);
		}
		return transform;
	}

	private void CMMMENEIDKN(List<BGEFDIBBKBF> DLDDFLGAKPC)
	{
		foreach (BGEFDIBBKBF item in DLDDFLGAKPC)
		{
			if (item.IEELGIJIDAL != null)
			{
				cinemachineTargetGroup.AddMember(item.IEELGIJIDAL, 1f, item.KKLLNAOJDIL);
			}
			else if (item.PLBJLNMMDCI != Vector3.zero)
			{
				Transform transform = GADDJKJLIEC($"p{DOFKHJDCHMA++}");
				transform.position = item.PLBJLNMMDCI;
				cinemachineTargetGroup.AddMember(transform, 1f, item.KKLLNAOJDIL);
			}
		}
	}

	public static Vector3[] LNFHBPPGKGH(HOOKCBGHHLC LKALAAJENMF, Vector3 EBMBKEMFICN, Vector3 IEELGIJIDAL, Vector3[] MDJGHNLBAGM = null)
	{
		if (MDJGHNLBAGM == null)
		{
			MDJGHNLBAGM = new Vector3[4];
		}
		DNKCFFFFHPM dNKCFFFFHPM = (DNKCFFFFHPM)LKALAAJENMF.FJGNLLKNIHD;
		if (dNKCFFFFHPM == DNKCFFFFHPM.eNone || dNKCFFFFHPM == DNKCFFFFHPM.eTarget || dNKCFFFFHPM == DNKCFFFFHPM.eSector || dNKCFFFFHPM == DNKCFFFFHPM.eLine || dNKCFFFFHPM == DNKCFFFFHPM.eRect)
		{
			for (int i = 0; i < 4; i++)
			{
				MDJGHNLBAGM[i] = IEELGIJIDAL;
			}
		}
		else
		{
			PJMCJFAEDFP pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.KEAOCKHLLPJ();
			switch (dNKCFFFFHPM)
			{
			case DNKCFFFFHPM.eFullMap:
				MDJGHNLBAGM[0] = pJMCJFAEDFP.KOABAJHAPNJ(pJMCJFAEDFP.OCOKJBLDFFD, pJMCJFAEDFP.BEMNKOPKJAG).DNDDFBCEICN;
				MDJGHNLBAGM[1] = pJMCJFAEDFP.KOABAJHAPNJ(pJMCJFAEDFP.OCOKJBLDFFD, pJMCJFAEDFP.AFLNLPINBHC).DNDDFBCEICN;
				MDJGHNLBAGM[2] = pJMCJFAEDFP.KOABAJHAPNJ(pJMCJFAEDFP.KCEBGBAJOJJ, pJMCJFAEDFP.BEMNKOPKJAG).DNDDFBCEICN;
				MDJGHNLBAGM[3] = pJMCJFAEDFP.KOABAJHAPNJ(pJMCJFAEDFP.KCEBGBAJOJJ, pJMCJFAEDFP.AFLNLPINBHC).DNDDFBCEICN;
				break;
			case DNKCFFFFHPM.eCustom:
			{
				List<NCNLJOAEJGK> PLDNADKNAIA = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
				PLDNADKNAIA.Clear();
				NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.HENIFNGPLIL(IEELGIJIDAL);
				NCNLJOAEJGK nCNLJOAEJGK2 = pJMCJFAEDFP.HENIFNGPLIL(EBMBKEMFICN);
				Vector3 gKJIFONJBBI = nCNLJOAEJGK.DNDDFBCEICN - nCNLJOAEJGK2.DNDDFBCEICN;
				gKJIFONJBBI.y = 0f;
				float iMBDBDFDNLH = GLOHNDDICHG.JMMDHFCPKEK(Vector3.forward, gKJIFONJBBI);
				CNCNIMPHOAM.ELAEOKOONPP(pJMCJFAEDFP, nCNLJOAEJGK, fix64.MEKONCAOKFG(iMBDBDFDNLH), LKALAAJENMF.EFCKECFGBJO, ref PLDNADKNAIA, (int)LKALAAJENMF.ANJJMECMLCM, null, (CNCNIMPHOAM.KIODIPANMDI?)null);
				ushort num3 = ((PLDNADKNAIA.Count > 0) ? PLDNADKNAIA.get_Item(0).HMAFMFPMMAA : nCNLJOAEJGK.HMAFMFPMMAA);
				ushort num4 = num3;
				ushort num5 = ((PLDNADKNAIA.Count > 0) ? PLDNADKNAIA.get_Item(0).PDJKLHDPGMC : nCNLJOAEJGK.PDJKLHDPGMC);
				ushort num6 = num5;
				int count = PLDNADKNAIA.Count;
				for (int j = 1; j < count; j++)
				{
					NCNLJOAEJGK nCNLJOAEJGK3 = PLDNADKNAIA.get_Item(j);
					if (pJMCJFAEDFP.BJLHJLFKMMM(nCNLJOAEJGK3))
					{
						if (nCNLJOAEJGK3.HMAFMFPMMAA < num3)
						{
							num3 = nCNLJOAEJGK3.HMAFMFPMMAA;
						}
						if (nCNLJOAEJGK3.HMAFMFPMMAA > num4)
						{
							num4 = nCNLJOAEJGK3.HMAFMFPMMAA;
						}
						if (nCNLJOAEJGK3.PDJKLHDPGMC < num5)
						{
							num5 = nCNLJOAEJGK3.PDJKLHDPGMC;
						}
						if (nCNLJOAEJGK3.PDJKLHDPGMC > num6)
						{
							num6 = nCNLJOAEJGK3.PDJKLHDPGMC;
						}
					}
				}
				NCNLJOAEJGK nCNLJOAEJGK4 = pJMCJFAEDFP.KOABAJHAPNJ(num3, num5);
				MDJGHNLBAGM[0] = nCNLJOAEJGK4.DNDDFBCEICN;
				NCNLJOAEJGK nCNLJOAEJGK5 = pJMCJFAEDFP.KOABAJHAPNJ(num4, num5);
				MDJGHNLBAGM[1] = nCNLJOAEJGK5.DNDDFBCEICN;
				NCNLJOAEJGK nCNLJOAEJGK6 = pJMCJFAEDFP.KOABAJHAPNJ(num3, num6);
				MDJGHNLBAGM[2] = nCNLJOAEJGK6.DNDDFBCEICN;
				NCNLJOAEJGK nCNLJOAEJGK7 = pJMCJFAEDFP.KOABAJHAPNJ(num4, num6);
				MDJGHNLBAGM[3] = nCNLJOAEJGK7.DNDDFBCEICN;
				global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.ReleaseGlobal(PLDNADKNAIA);
				break;
			}
			default:
			{
				float num = 0f;
				float num2 = 0f;
				switch (dNKCFFFFHPM)
				{
				case DNKCFFFFHPM.eSquare:
					num = (float)LKALAAJENMF.EFCKECFGBJO.BLBAOLKJKLI.Item1 * 0.01f * 1.8f * 0.5f;
					num2 = num;
					break;
				case DNKCFFFFHPM.eCircle:
					num = (float)LKALAAJENMF.EFCKECFGBJO.BLBAOLKJKLI.Item1 * 0.01f * 1.8f;
					num2 = num;
					break;
				}
				MDJGHNLBAGM[0] = IEELGIJIDAL + new Vector3(0f - num, 0f, 0f - num2);
				MDJGHNLBAGM[1] = IEELGIJIDAL + new Vector3(0f - num, 0f, num2);
				MDJGHNLBAGM[2] = IEELGIJIDAL + new Vector3(num, 0f, num2);
				MDJGHNLBAGM[3] = IEELGIJIDAL + new Vector3(num, 0f, 0f - num2);
				break;
			}
			}
		}
		return MDJGHNLBAGM;
	}

	private bool OKGDKJKGKPE()
	{
		if (cinemachineTargetGroup != null)
		{
			return LookAtMethod == AJMBLMFINJD.kSpecifiedType;
		}
		return false;
	}

	private bool KEPGJBIMDAI()
	{
		return followOffset == DIINLJAIGAI.kCustom;
	}

	private bool INDBAEMHODP()
	{
		return LookAtMethod == AJMBLMFINJD.kModelForward;
	}

	private bool AAIJIKKFPFF()
	{
		if (cinemachineTargetGroup == null)
		{
			return LookAtMethod == AJMBLMFINJD.kSpecifiedType;
		}
		return false;
	}

	private bool LKGPAIHNDGE()
	{
		if (LookAtMethod != AJMBLMFINJD.kSpecifiedType)
		{
			return false;
		}
		OOOGCOOALJL oOOGCOOALJL = follow;
		if ((uint)(oOOGCOOALJL - 3) <= 1u || oOOGCOOALJL == OOOGCOOALJL.kHighGodPerspective)
		{
			return false;
		}
		return true;
	}

	public void MPCNKJNKGOL(ENCNFDNCNNN EDMCGLEJNAP, Transform NDAJIJLLPDN, Transform FEDLKFPPNEG, Transform IEELGIJIDAL, JFJNGOIGKHF KHDHHLAHOAH, HOOKCBGHHLC LKALAAJENMF, List<BGEFDIBBKBF> DLDDFLGAKPC, Transform IKNLPIPNKEC, Transform JICAPEPNJOI, NCNLJOAEJGK PKCPIOJNDCF, List<Transform> JNLNHFJIEJB = null)
	{
		if (virtualCamera == null)
		{
			return;
		}
		DOFKHJDCHMA = 0;
		GLMBDFKPCNB.Clear();
		GLMBDFKPCNB.Add(OODCGAFFCGG.kNone, null);
		GLMBDFKPCNB.Add(OODCGAFFCGG.kAttacker, NDAJIJLLPDN);
		GLMBDFKPCNB.Add(OODCGAFFCGG.kTargetPoint, IEELGIJIDAL);
		GLMBDFKPCNB.Add(OODCGAFFCGG.kTargetRange, IEELGIJIDAL);
		GLMBDFKPCNB.Add(OODCGAFFCGG.kSkillTargets, IEELGIJIDAL);
		GLMBDFKPCNB.Add(OODCGAFFCGG.kAttackerFoot, IKNLPIPNKEC);
		GLMBDFKPCNB.Add(OODCGAFFCGG.kMultiPartParent, JICAPEPNJOI);
		switch (follow)
		{
		case OOOGCOOALJL.kNone:
			virtualCamera.Follow = null;
			break;
		case OOOGCOOALJL.kAttacker:
			virtualCamera.Follow = NDAJIJLLPDN;
			break;
		case OOOGCOOALJL.kAttackerFoot:
			virtualCamera.Follow = IKNLPIPNKEC;
			break;
		case OOOGCOOALJL.kTargetPoint:
			virtualCamera.Follow = IEELGIJIDAL;
			break;
		case OOOGCOOALJL.kGodPerspective:
		{
			virtualCamera.Follow = null;
			Transform transform4 = virtualCamera.transform;
			transform4.position = FEDLKFPPNEG.position + KHDHHLAHOAH.CFPDNAKDNKH(enablePitchLimits);
			transform4.rotation = NKKIJGDCLGA.NKAPEHMHMDB.transform.rotation;
			break;
		}
		case OOOGCOOALJL.kHighGodPerspective:
		{
			virtualCamera.Follow = null;
			Transform transform3 = virtualCamera.transform;
			transform3.position = FEDLKFPPNEG.position + KHDHHLAHOAH.LBJAPELKOGO();
			transform3.rotation = NKKIJGDCLGA.NKAPEHMHMDB.transform.rotation;
			break;
		}
		case OOOGCOOALJL.kLastCameraPos:
		{
			virtualCamera.Follow = null;
			Transform transform = virtualCamera.transform;
			Transform transform2 = NKKIJGDCLGA.NKAPEHMHMDB.transform;
			transform.position = transform2.position;
			transform.rotation = transform2.rotation;
			break;
		}
		case OOOGCOOALJL.kTargetGroup:
			if (cinemachineTargetGroup != null)
			{
				virtualCamera.Follow = cinemachineTargetGroup.transform;
			}
			virtualCamera.transform.position = FEDLKFPPNEG.position + KHDHHLAHOAH.CFPDNAKDNKH(enablePitchLimits);
			virtualCamera.transform.rotation = NKKIJGDCLGA.NKAPEHMHMDB.transform.rotation;
			break;
		case OOOGCOOALJL.kAttackerCameraPoint:
			virtualCamera.Follow = FEDLKFPPNEG;
			break;
		}
		if (LKGPAIHNDGE() && followOffset != DIINLJAIGAI.kNone)
		{
			CinemachineTransposer cinemachineComponent = virtualCamera.GetCinemachineComponent<CinemachineTransposer>();
			if (cinemachineComponent != null)
			{
				switch (followOffset)
				{
				case DIINLJAIGAI.kAdaptive:
					cinemachineComponent.m_FollowOffset = KHDHHLAHOAH.CFPDNAKDNKH(enablePitchLimits);
					break;
				case DIINLJAIGAI.kCurrent:
					cinemachineComponent.m_FollowOffset = KHDHHLAHOAH.HMHGCBPAIPA(enablePitchLimits);
					break;
				case DIINLJAIGAI.kHigh:
					cinemachineComponent.m_FollowOffset = KHDHHLAHOAH.LBJAPELKOGO();
					break;
				case DIINLJAIGAI.kCustom:
					cinemachineComponent.m_FollowOffset = KHDHHLAHOAH.HMHGCBPAIPA(enablePitchLimits).normalized * customeDistance;
					break;
				}
			}
		}
		GFGroupComposer cinemachineComponent2 = virtualCamera.GetCinemachineComponent<GFGroupComposer>();
		if (cinemachineComponent2 != null)
		{
			cinemachineComponent2.MaxPosY = KHDHHLAHOAH.HJFIMOOEEJL();
			float num = 0f;
			switch (followOffset)
			{
			case DIINLJAIGAI.kAdaptive:
				num = Math.Max(KHDHHLAHOAH.MEEPBPJJGMN, KHDHHLAHOAH.HEDHMPEBDDO);
				break;
			case DIINLJAIGAI.kCurrent:
				num = KHDHHLAHOAH.MEEPBPJJGMN;
				break;
			case DIINLJAIGAI.kHigh:
				num = KHDHHLAHOAH.FLFFOBIOCPG;
				break;
			}
			cinemachineComponent2.MinPosY = ((num > 0f) ? (Mathf.Sin(KHDHHLAHOAH.MBHJNKJFEFG * ((float)Math.PI / 180f)) * num) : 0f);
		}
		if (LookAtMethod == AJMBLMFINJD.kForward)
		{
			Transform transform5 = base.transform.Find("CameraForward");
			if (transform5 == null)
			{
				transform5 = new GameObject("CameraForward").transform;
				transform5.SetParent(base.transform);
			}
			Vector3 forward = NDAJIJLLPDN.forward;
			forward.y = 0f;
			forward = forward.normalized;
			transform5.position = NDAJIJLLPDN.position + forward * 40f;
			virtualCamera.LookAt = transform5;
			return;
		}
		if (LookAtMethod == AJMBLMFINJD.kModelForward)
		{
			Transform eEICGDNBCHC = EDMCGLEJNAP.MPJKALMKEDE(lookAtLgp).EEICGDNBCHC;
			Transform transform6 = eEICGDNBCHC.Find("ModelForward");
			if (transform6 == null)
			{
				transform6 = new GameObject("ModelForward").transform;
				transform6.SetParent(eEICGDNBCHC);
			}
			Vector3 vector = EDMCGLEJNAP.KEDKDBNFCJF;
			vector.y = 0f;
			vector = vector.normalized;
			transform6.position = EDMCGLEJNAP.BMPKMJAHGJB + vector * 40f + new Vector3(0f, 2f, 0f);
			virtualCamera.LookAt = transform6;
			return;
		}
		if (cinemachineTargetGroup == null)
		{
			virtualCamera.LookAt = GLMBDFKPCNB.get_Item(lookAt);
			return;
		}
		cinemachineTargetGroup.m_Targets = Array.Empty<CinemachineTargetGroup.Target>();
		for (int i = 0; i < targetGroup.Length; i++)
		{
			if (targetGroup[i] == OODCGAFFCGG.kTargetRange)
			{
				HNEKJOLMFPK(LKALAAJENMF, PKCPIOJNDCF.DNDDFBCEICN, IEELGIJIDAL);
			}
			else if (targetGroup[i] == OODCGAFFCGG.kSkillTargets)
			{
				if (DLDDFLGAKPC != null && DLDDFLGAKPC.Count > 0)
				{
					CMMMENEIDKN(DLDDFLGAKPC);
				}
				else if (DeafultTarget == OODCGAFFCGG.kNone)
				{
					cinemachineTargetGroup.AddMember(GLMBDFKPCNB.get_Item(OODCGAFFCGG.kTargetPoint), 1f, 1f);
				}
				else if (DeafultTarget == OODCGAFFCGG.kTargetRange)
				{
					HNEKJOLMFPK(LKALAAJENMF, PKCPIOJNDCF.DNDDFBCEICN, IEELGIJIDAL);
				}
				else
				{
					cinemachineTargetGroup.AddMember(GLMBDFKPCNB.get_Item(DeafultTarget), 1f, 1f);
				}
			}
			else if (targetGroup[i] == OODCGAFFCGG.kMultiPartParent)
			{
				if (JICAPEPNJOI != null)
				{
					cinemachineTargetGroup.AddMember(GLMBDFKPCNB.get_Item(targetGroup[i]), 1f, 1f);
					continue;
				}
				Debug.LogError("当前角色不是多部件角色仍然配置了看向多部件主体，请检查");
				if (DeafultTarget == OODCGAFFCGG.kNone)
				{
					cinemachineTargetGroup.AddMember(GLMBDFKPCNB.get_Item(OODCGAFFCGG.kTargetPoint), 1f, 1f);
				}
				else if (DeafultTarget == OODCGAFFCGG.kTargetRange)
				{
					HNEKJOLMFPK(LKALAAJENMF, PKCPIOJNDCF.DNDDFBCEICN, IEELGIJIDAL);
				}
				else
				{
					cinemachineTargetGroup.AddMember(GLMBDFKPCNB.get_Item(DeafultTarget), 1f, 1f);
				}
			}
			else if (targetGroup[i] == OODCGAFFCGG.kCasterVolleySummon)
			{
				if (JNLNHFJIEJB == null)
				{
					continue;
				}
				foreach (Transform item in JNLNHFJIEJB)
				{
					if (item != null)
					{
						cinemachineTargetGroup.AddMember(item, 1f, 1f);
					}
				}
			}
			else
			{
				cinemachineTargetGroup.AddMember(GLMBDFKPCNB.get_Item(targetGroup[i]), 1f, 1f);
			}
		}
		virtualCamera.LookAt = cinemachineTargetGroup.transform;
		Vector3 eulerAngles = cinemachineTargetGroup.transform.rotation.eulerAngles;
		eulerAngles.y = KHDHHLAHOAH.BCJBNJOPFAF;
		cinemachineTargetGroup.transform.rotation = Quaternion.Euler(eulerAngles);
		cinemachineTargetGroup.AGDMHCHGDGN();
	}
}
