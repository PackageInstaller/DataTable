using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class KAMKPIPINNP
{
	public static string LLGLAACHNGI = "LobbyIdle";

	public Dictionary<string, string> IAIIHPDIBLG;

	private Animator IOLNINABNNA;

	private AnimatorOverrideController PDOEMBOKHMO;

	public void FPKOPEDKJBM(RuntimeAnimatorController IPFDPDJILOE)
	{
		AnimatorOverrideController animatorOverrideController = new AnimatorOverrideController();
		animatorOverrideController.runtimeAnimatorController = IPFDPDJILOE;
		IOLNINABNNA.runtimeAnimatorController = animatorOverrideController;
		DEJOEGKIECJ();
	}

	public float CCKOPMKFFFO(string FIKNBIHIBGG)
	{
		AnimationClip animationClip = NPEGLAKCHKM(FIKNBIHIBGG);
		if (null == animationClip)
		{
			return 0f;
		}
		return animationClip.length;
	}

	public void MHEEICBDOEE()
	{
		if (null == IOLNINABNNA)
		{
			return;
		}
		AnimatorOverrideController animatorOverrideController = IOLNINABNNA.runtimeAnimatorController as AnimatorOverrideController;
		if (animatorOverrideController == null)
		{
			return;
		}
		foreach (KeyValuePair<string, string> item in IAIIHPDIBLG)
		{
			AnimationClip animationClip = animatorOverrideController.get_Item(item.Value);
			if (!(null == animationClip) && animationClip.name.StartsWith("c_"))
			{
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(animationClip);
			}
		}
	}

	public void FIEHMJNBJOO(string FIKNBIHIBGG)
	{
		if (IOLNINABNNA == null)
		{
			return;
		}
		AnimatorOverrideController animatorOverrideController = IOLNINABNNA.runtimeAnimatorController as AnimatorOverrideController;
		if (!(animatorOverrideController == null))
		{
			AnimationClip animationClip = animatorOverrideController.get_Item(FIKNBIHIBGG);
			if (animationClip != null && !animationClip.empty)
			{
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(animationClip);
			}
			animatorOverrideController.set_Item(FIKNBIHIBGG, (AnimationClip)null);
		}
	}

	public bool OLCMCKKBBLK(string FIKNBIHIBGG, AnimationClip OGJBIGNIFEL)
	{
		if (!IAIIHPDIBLG.ContainsKey(FIKNBIHIBGG))
		{
			return false;
		}
		IAIIHPDIBLG.set_Item(FIKNBIHIBGG, OGJBIGNIFEL.name);
		(IOLNINABNNA.runtimeAnimatorController as AnimatorOverrideController).set_Item(FIKNBIHIBGG, OGJBIGNIFEL);
		return true;
	}

	public KAMKPIPINNP(Animator JODIKCJCEIP, AnimationClip[] OOEGBLFHMIG)
	{
		IOLNINABNNA = JODIKCJCEIP;
		DEJOEGKIECJ(OOEGBLFHMIG);
	}

	public bool BKKMOGLLMNO(string FIKNBIHIBGG, AnimationClip OGJBIGNIFEL, bool JJEBFLMBMFK = true)
	{
		if (IOLNINABNNA == null)
		{
			return false;
		}
		if (IOLNINABNNA.runtimeAnimatorController == null)
		{
			return false;
		}
		if (!IAIIHPDIBLG.ContainsKey(FIKNBIHIBGG))
		{
			return false;
		}
		if (IAIIHPDIBLG.get_Item(FIKNBIHIBGG) == OGJBIGNIFEL.name && FIKNBIHIBGG != LLGLAACHNGI)
		{
			return false;
		}
		IAIIHPDIBLG.set_Item(FIKNBIHIBGG, OGJBIGNIFEL.name);
		(IOLNINABNNA.runtimeAnimatorController as AnimatorOverrideController).set_Item(FIKNBIHIBGG, OGJBIGNIFEL);
		if (JJEBFLMBMFK)
		{
			IOLNINABNNA.Rebind();
		}
		return true;
	}

	public KAMKPIPINNP(Animator JODIKCJCEIP)
	{
		IOLNINABNNA = JODIKCJCEIP;
	}

	public void DEJOEGKIECJ(AnimationClip[] OOEGBLFHMIG = null)
	{
		IAIIHPDIBLG = new Dictionary<string, string>();
		if (OOEGBLFHMIG == null)
		{
			OOEGBLFHMIG = IOLNINABNNA.runtimeAnimatorController.animationClips;
		}
		AnimationClip[] array = OOEGBLFHMIG;
		foreach (AnimationClip animationClip in array)
		{
			IAIIHPDIBLG.set_Item(animationClip.name, animationClip.name);
		}
	}

	public void PBEIAHHDAOP(AnimatorOverrideController LBDKKCNBCDK)
	{
		IOLNINABNNA.runtimeAnimatorController = LBDKKCNBCDK;
		DEJOEGKIECJ();
	}

	public AnimationClip NPEGLAKCHKM(string FIKNBIHIBGG)
	{
		if (IAIIHPDIBLG == null)
		{
			return null;
		}
		if (!IAIIHPDIBLG.ContainsKey(FIKNBIHIBGG))
		{
			return null;
		}
		if (IOLNINABNNA == null)
		{
			return null;
		}
		if (IOLNINABNNA.runtimeAnimatorController == null)
		{
			return null;
		}
		AnimationClip animationClip = (IOLNINABNNA.runtimeAnimatorController as AnimatorOverrideController).get_Item(FIKNBIHIBGG);
		if (null != animationClip)
		{
			return animationClip;
		}
		return null;
	}
}
