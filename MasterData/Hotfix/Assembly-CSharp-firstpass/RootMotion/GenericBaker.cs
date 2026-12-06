using System;
using UnityEngine;

namespace RootMotion;

public class GenericBaker : Baker
{
	[Tooltip("If true, produced AnimationClips will be marked as Legacy and usable with the Legacy animation system.")]
	public bool markAsLegacy;

	[Tooltip("Root Transform of the hierarchy to bake.")]
	public Transform root;

	[Tooltip("Root Node used for root motion.")]
	public Transform rootNode;

	[Tooltip("List of Transforms to ignore, rotation curves will not be baked for these Transforms.")]
	public Transform[] ignoreList;

	[Tooltip("LocalPosition curves will be baked for these Transforms only. If you are baking a character, the pelvis bone should be added to this array.")]
	public Transform[] bakePositionList;

	private BakerTransform[] CAAMAFJCLDL = new BakerTransform[0];

	private BakerTransform NBOLINJOPPP;

	private int CHJMPIKFMNJ = -1;

	protected override Transform IFIFIHNJHHI()
	{
		return root;
	}

	private void Awake()
	{
		Transform[] componentsInChildren = root.GetComponentsInChildren<Transform>();
		CAAMAFJCLDL = new BakerTransform[0];
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (!FAFGMIPPJLA(componentsInChildren[i]))
			{
				Array.Resize(ref CAAMAFJCLDL, CAAMAFJCLDL.Length + 1);
				bool flag = componentsInChildren[i] == rootNode;
				if (flag)
				{
					CHJMPIKFMNJ = CAAMAFJCLDL.Length - 1;
				}
				CAAMAFJCLDL[CAAMAFJCLDL.Length - 1] = new BakerTransform(componentsInChildren[i], root, CIJGEBHIBNH(componentsInChildren[i]), flag);
			}
		}
	}

	private bool CIJGEBHIBNH(Transform GIANBBJADPH)
	{
		for (int i = 0; i < bakePositionList.Length; i++)
		{
			if (GIANBBJADPH == bakePositionList[i])
			{
				return true;
			}
		}
		return false;
	}

	protected override void GNCGPJELIIJ(float LMPKNNDBFFF, bool LPCOKAGDMKK)
	{
		for (int i = 0; i < CAAMAFJCLDL.Length; i++)
		{
			CAAMAFJCLDL[i].KDCOOAJANOL(LMPKNNDBFFF);
		}
	}

	protected override void MALIPOALMLO(float LMPKNNDBFFF)
	{
		for (int i = 0; i < CAAMAFJCLDL.Length; i++)
		{
			CAAMAFJCLDL[i].BAEHKJCHFBI(LMPKNNDBFFF);
		}
	}

	protected override void DBFBGIDLCCO(ref AnimationClip LPGLJLFKGKP)
	{
		for (int i = 0; i < CAAMAFJCLDL.Length; i++)
		{
			CAAMAFJCLDL[i].KNDBODFEIIN(ref LPGLJLFKGKP);
		}
	}

	protected override void ODBBKOHOCIG()
	{
		for (int i = 0; i < CAAMAFJCLDL.Length; i++)
		{
			CAAMAFJCLDL[i].GGMBBFPLMHH();
			if (i == CHJMPIKFMNJ)
			{
				CAAMAFJCLDL[i].MGBNHDNAOBD(root.position, root.rotation);
			}
		}
	}

	private bool FAFGMIPPJLA(Transform GIANBBJADPH)
	{
		for (int i = 0; i < ignoreList.Length; i++)
		{
			if (GIANBBJADPH == ignoreList[i])
			{
				return true;
			}
		}
		return false;
	}
}
