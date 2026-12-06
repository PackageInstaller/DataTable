using System;
using System.Collections.Generic;
using UnityEngine;

public class FKKHFCIBBJF
{
	private struct KOBHBOPJECL
	{
		public int LEPFEOJODJI;
	}

	private struct JJEGNKFIIOB
	{
		public int LEPFEOJODJI;

		public bool IMBDBDFDNLH;
	}

	private struct PFCPLEJJFFC
	{
		public int LEPFEOJODJI;

		public float IMBDBDFDNLH;
	}

	private struct LEDMDGBLJHI
	{
		public int LEPFEOJODJI;

		public int IMBDBDFDNLH;
	}

	private struct EHKNEIMEGLB
	{
		public int NKDBPJLCMGJ;

		public float ADMNLHCIEIB;

		public bool NMPKENNJCGG;
	}

	private struct MLFKLLOOAOM
	{
		public int PPDCFMMNJGJ;

		public float OMHLFLCLCKC;

		public float CEAEGJDOPAM;

		public float CJBDDJGBEGH;
	}

	private struct BLPOMJALHLJ
	{
		public string LPKNPCOLKDJ;

		public Vector3 BMPKMJAHGJB;

		public Quaternion MBBACMGANGM;

		public Vector3 OJCMHBFMPAM;
	}

	private readonly EHKNEIMEGLB[] HLBABPHKILA;

	private readonly MLFKLLOOAOM[] HBOCFBEKHPI;

	private readonly JJEGNKFIIOB[] EHHEBPANBJP;

	private readonly KOBHBOPJECL[] HKPBOAMHFBD;

	private readonly PFCPLEJJFFC[] FPCCCHBIHFM;

	private readonly LEDMDGBLJHI[] NLIECDPJDMG;

	private BLPOMJALHLJ[] OABIMHCJHIL;

	private float[] AAHMKMACCOM;

	public FKKHFCIBBJF(Animator JODIKCJCEIP, bool NIFPFLNHNKC = false)
	{
		if (NIFPFLNHNKC)
		{
			HashSet<Transform> hashSet = new HashSet<Transform>();
			SkinnedMeshRenderer[] componentsInChildren = JODIKCJCEIP.GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				Transform[] bones = componentsInChildren[i].bones;
				for (int j = 0; j < bones.Length; j++)
				{
					Transform transform = bones[j];
					while (transform != null && transform != JODIKCJCEIP.transform && transform.IsChildOf(JODIKCJCEIP.transform) && hashSet.Add(transform))
					{
						transform = transform.parent;
					}
				}
			}
			List<BLPOMJALHLJ> list = new List<BLPOMJALHLJ>(hashSet.Count);
			foreach (Transform item in hashSet)
			{
				string text = item.name;
				Transform parent = item.parent;
				while (parent != JODIKCJCEIP.transform)
				{
					text = parent.name + "/" + text;
					parent = parent.parent;
				}
				list.Add(new BLPOMJALHLJ
				{
					LPKNPCOLKDJ = text,
					BMPKMJAHGJB = item.localPosition,
					MBBACMGANGM = item.localRotation,
					OJCMHBFMPAM = item.localScale
				});
			}
			OABIMHCJHIL = list.ToArray();
		}
		int layerCount = JODIKCJCEIP.layerCount;
		AAHMKMACCOM = new float[layerCount];
		for (int k = 0; k < layerCount; k++)
		{
			AAHMKMACCOM[k] = JODIKCJCEIP.GetLayerWeight(k);
		}
		HLBABPHKILA = new EHKNEIMEGLB[layerCount];
		int num = 0;
		for (int l = 0; l < JODIKCJCEIP.layerCount; l++)
		{
			AnimatorStateInfo currentAnimatorStateInfo = JODIKCJCEIP.GetCurrentAnimatorStateInfo(l);
			HLBABPHKILA[l] = new EHKNEIMEGLB
			{
				NKDBPJLCMGJ = currentAnimatorStateInfo.fullPathHash,
				ADMNLHCIEIB = currentAnimatorStateInfo.normalizedTime,
				NMPKENNJCGG = JODIKCJCEIP.IsInTransition(l)
			};
			if (HLBABPHKILA[l].NMPKENNJCGG)
			{
				num++;
			}
		}
		HBOCFBEKHPI = new MLFKLLOOAOM[num];
		num = 0;
		for (int m = 0; m < JODIKCJCEIP.layerCount; m++)
		{
			if (HLBABPHKILA[m].NMPKENNJCGG)
			{
				AnimatorTransitionInfo animatorTransitionInfo = JODIKCJCEIP.GetAnimatorTransitionInfo(m);
				AnimatorStateInfo nextAnimatorStateInfo = JODIKCJCEIP.GetNextAnimatorStateInfo(m);
				HBOCFBEKHPI[num++] = new MLFKLLOOAOM
				{
					PPDCFMMNJGJ = nextAnimatorStateInfo.fullPathHash,
					OMHLFLCLCKC = animatorTransitionInfo.duration / nextAnimatorStateInfo.length,
					CEAEGJDOPAM = nextAnimatorStateInfo.normalizedTime,
					CJBDDJGBEGH = animatorTransitionInfo.normalizedTime
				};
			}
		}
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		AnimatorControllerParameter[] parameters = JODIKCJCEIP.parameters;
		foreach (AnimatorControllerParameter animatorControllerParameter in parameters)
		{
			switch (animatorControllerParameter.type)
			{
			case AnimatorControllerParameterType.Bool:
				num2++;
				break;
			case AnimatorControllerParameterType.Float:
				num3++;
				break;
			case AnimatorControllerParameterType.Int:
				num4++;
				break;
			case AnimatorControllerParameterType.Trigger:
				if (JODIKCJCEIP.GetBool(animatorControllerParameter.name))
				{
					num5++;
				}
				break;
			}
		}
		EHHEBPANBJP = ((num2 > 0) ? new JJEGNKFIIOB[num2] : Array.Empty<JJEGNKFIIOB>());
		FPCCCHBIHFM = ((num3 > 0) ? new PFCPLEJJFFC[num3] : Array.Empty<PFCPLEJJFFC>());
		NLIECDPJDMG = ((num4 > 0) ? new LEDMDGBLJHI[num4] : Array.Empty<LEDMDGBLJHI>());
		HKPBOAMHFBD = ((num5 > 0) ? new KOBHBOPJECL[num5] : Array.Empty<KOBHBOPJECL>());
		foreach (AnimatorControllerParameter animatorControllerParameter2 in parameters)
		{
			switch (animatorControllerParameter2.type)
			{
			case AnimatorControllerParameterType.Bool:
				EHHEBPANBJP[--num2] = new JJEGNKFIIOB
				{
					LEPFEOJODJI = animatorControllerParameter2.nameHash,
					IMBDBDFDNLH = JODIKCJCEIP.GetBool(animatorControllerParameter2.name)
				};
				break;
			case AnimatorControllerParameterType.Float:
				FPCCCHBIHFM[--num3] = new PFCPLEJJFFC
				{
					LEPFEOJODJI = animatorControllerParameter2.nameHash,
					IMBDBDFDNLH = JODIKCJCEIP.GetFloat(animatorControllerParameter2.name)
				};
				break;
			case AnimatorControllerParameterType.Int:
				NLIECDPJDMG[--num4] = new LEDMDGBLJHI
				{
					LEPFEOJODJI = animatorControllerParameter2.nameHash,
					IMBDBDFDNLH = JODIKCJCEIP.GetInteger(animatorControllerParameter2.name)
				};
				break;
			case AnimatorControllerParameterType.Trigger:
				if (JODIKCJCEIP.GetBool(animatorControllerParameter2.name))
				{
					HKPBOAMHFBD[--num5] = new KOBHBOPJECL
					{
						LEPFEOJODJI = animatorControllerParameter2.nameHash
					};
				}
				break;
			}
		}
	}

	public void KCCFLHAEGFG(Animator JODIKCJCEIP)
	{
		JJEGNKFIIOB[] eHHEBPANBJP = EHHEBPANBJP;
		for (int i = 0; i < eHHEBPANBJP.Length; i++)
		{
			JJEGNKFIIOB jJEGNKFIIOB = eHHEBPANBJP[i];
			JODIKCJCEIP.SetBool(jJEGNKFIIOB.LEPFEOJODJI, jJEGNKFIIOB.IMBDBDFDNLH);
		}
		PFCPLEJJFFC[] fPCCCHBIHFM = FPCCCHBIHFM;
		for (int i = 0; i < fPCCCHBIHFM.Length; i++)
		{
			PFCPLEJJFFC pFCPLEJJFFC = fPCCCHBIHFM[i];
			JODIKCJCEIP.SetFloat(pFCPLEJJFFC.LEPFEOJODJI, pFCPLEJJFFC.IMBDBDFDNLH);
		}
		LEDMDGBLJHI[] nLIECDPJDMG = NLIECDPJDMG;
		for (int i = 0; i < nLIECDPJDMG.Length; i++)
		{
			LEDMDGBLJHI lEDMDGBLJHI = nLIECDPJDMG[i];
			JODIKCJCEIP.SetInteger(lEDMDGBLJHI.LEPFEOJODJI, lEDMDGBLJHI.IMBDBDFDNLH);
		}
		AnimatorControllerParameter[] parameters = JODIKCJCEIP.parameters;
		foreach (AnimatorControllerParameter animatorControllerParameter in parameters)
		{
			if (animatorControllerParameter.type == AnimatorControllerParameterType.Trigger)
			{
				JODIKCJCEIP.ResetTrigger(animatorControllerParameter.nameHash);
			}
		}
		KOBHBOPJECL[] hKPBOAMHFBD = HKPBOAMHFBD;
		for (int i = 0; i < hKPBOAMHFBD.Length; i++)
		{
			KOBHBOPJECL kOBHBOPJECL = hKPBOAMHFBD[i];
			JODIKCJCEIP.SetTrigger(kOBHBOPJECL.LEPFEOJODJI);
		}
		for (int k = 0; k < Mathf.Min(AAHMKMACCOM.Length, JODIKCJCEIP.layerCount); k++)
		{
			JODIKCJCEIP.SetLayerWeight(k, AAHMKMACCOM[k]);
		}
		int num = 0;
		for (int l = 0; l < Mathf.Min(HLBABPHKILA.Length, JODIKCJCEIP.layerCount); l++)
		{
			EHKNEIMEGLB eHKNEIMEGLB = HLBABPHKILA[l];
			JODIKCJCEIP.Play(eHKNEIMEGLB.NKDBPJLCMGJ, l, eHKNEIMEGLB.ADMNLHCIEIB);
			JODIKCJCEIP.Update(1E-05f);
			if (eHKNEIMEGLB.NMPKENNJCGG)
			{
				MLFKLLOOAOM mLFKLLOOAOM = HBOCFBEKHPI[num++];
				JODIKCJCEIP.CrossFade(mLFKLLOOAOM.PPDCFMMNJGJ, mLFKLLOOAOM.OMHLFLCLCKC, l, mLFKLLOOAOM.CEAEGJDOPAM, mLFKLLOOAOM.CJBDDJGBEGH);
			}
		}
		JODIKCJCEIP.Update(1E-05f);
		if (OABIMHCJHIL == null)
		{
			return;
		}
		BLPOMJALHLJ[] oABIMHCJHIL = OABIMHCJHIL;
		for (int i = 0; i < oABIMHCJHIL.Length; i++)
		{
			BLPOMJALHLJ bLPOMJALHLJ = oABIMHCJHIL[i];
			Transform transform = JODIKCJCEIP.transform.Find(bLPOMJALHLJ.LPKNPCOLKDJ);
			if (!(transform == null))
			{
				transform.localPosition = bLPOMJALHLJ.BMPKMJAHGJB;
				transform.localRotation = bLPOMJALHLJ.MBBACMGANGM;
				transform.localScale = bLPOMJALHLJ.OJCMHBFMPAM;
			}
		}
	}
}
