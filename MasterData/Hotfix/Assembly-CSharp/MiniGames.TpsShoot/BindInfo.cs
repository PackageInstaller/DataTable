using System.Collections.Generic;
using Framework.Model;
using UI._3DModel.FacilityBarrack;
using UnityEngine;

namespace MiniGames.TpsShoot;

public class BindInfo : MonoBehaviour
{
	public ModelLgpBehaviour modelLgpBehaviour;

	public ModelBonesGroup modelBonesGroup;

	[Header("血条挂点")]
	public Transform hpBarRoot;

	[Header("枪口挂点")]
	public List<Transform> muzzleRoots = new List<Transform>();

	[Header("爆炸挂点")]
	public Transform burstRoot;

	[Header("攻击预警圈中心点")]
	public Transform earlyWarning;

	[Header("持续伤害特效挂点")]
	public Transform continuousDamageEffectRoot;

	[Header("弱点")]
	public List<Collider> foibleRoot = new List<Collider>();

	[Header("限时弱点")]
	public List<Collider> limitFoibleRoot = new List<Collider>();

	[Header("护盾特效")]
	public Transform shieldEffect;

	[Header("坏盾特效")]
	public Transform shieldLowEffect;

	[Header("爆盾特效")]
	public Transform shieldBreakEffect;

	[Header("自动射击目标点")]
	public Transform autoPlayTarget;

	private void DBLHIODFKJK()
	{
		foibleRoot.Clear();
		limitFoibleRoot.Clear();
		Collider[] componentsInChildren = transform.GetComponentsInChildren<Collider>(includeInactive: true);
		foreach (Collider collider in componentsInChildren)
		{
			if (collider.name == "Foible")
			{
				foibleRoot.Add(collider);
			}
			else if (collider.name == "LimitFoible" || collider.name == "Limit_Foible")
			{
				limitFoibleRoot.Add(collider);
			}
		}
	}

	private void DILBPLMINEP()
	{
		hpBarRoot = null;
		muzzleRoots.Clear();
		burstRoot = null;
		earlyWarning = null;
		continuousDamageEffectRoot = null;
		OEINGNCHKEE();
	}

	private void OEINGNCHKEE()
	{
		if (modelLgpBehaviour != null)
		{
			if (hpBarRoot == null)
			{
				hpBarRoot = modelLgpBehaviour.EDMBEPIGOKE(PIMILFHPNJI.NameplateNode);
			}
			if (muzzleRoots.Count == 0)
			{
				if (modelLgpBehaviour.EDMBEPIGOKE(PIMILFHPNJI.RightMuzzleNode) != null)
				{
					muzzleRoots.Add(modelLgpBehaviour.EDMBEPIGOKE(PIMILFHPNJI.RightMuzzleNode));
				}
				if (modelLgpBehaviour.EDMBEPIGOKE(PIMILFHPNJI.LeftMuzzleNode) != null)
				{
					muzzleRoots.Add(modelLgpBehaviour.EDMBEPIGOKE(PIMILFHPNJI.LeftMuzzleNode));
				}
			}
			if (burstRoot == null)
			{
				burstRoot = modelLgpBehaviour.EDMBEPIGOKE(PIMILFHPNJI.ChestNode);
			}
			if (continuousDamageEffectRoot == null)
			{
				continuousDamageEffectRoot = modelLgpBehaviour.EDMBEPIGOKE(PIMILFHPNJI.ChestNode);
			}
		}
		if (earlyWarning == null)
		{
			earlyWarning = LNBPCIDIPBG(0) ?? transform;
		}
	}

	public void IKDNDIPNMML(bool KCAIAIKAFIA)
	{
		if (limitFoibleRoot == null)
		{
			return;
		}
		foreach (Collider item in limitFoibleRoot)
		{
			if (item != null)
			{
				item.KJKHOEOBEPE(KCAIAIKAFIA);
			}
		}
	}

	public bool MLOENDMIBCJ(Collider HMLBDIMCBAK, Character NDAJIJLLPDN)
	{
		if (NDAJIJLLPDN.gun != null && NDAJIJLLPDN.gun is KCCNJPMMHIE && (NDAJIJLLPDN.gun as KCCNJPMMHIE).MGHNLPNDFNI)
		{
			return true;
		}
		if (!DKNBABMPMFM(HMLBDIMCBAK))
		{
			return JGBMMJCIOJM(HMLBDIMCBAK);
		}
		return true;
	}

	public Transform EDMBEPIGOKE(PIMILFHPNJI LNCJGPEEMGD)
	{
		if (modelLgpBehaviour == null)
		{
			return base.transform;
		}
		Transform transform = modelLgpBehaviour.EDMBEPIGOKE(LNCJGPEEMGD);
		if (transform == null)
		{
			return base.transform;
		}
		return transform;
	}

	public Transform LNBPCIDIPBG(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < muzzleRoots.Count)
		{
			return muzzleRoots.get_Item(JFDBEBMJNEE);
		}
		if (muzzleRoots.Count > 0)
		{
			return muzzleRoots.get_Item(0);
		}
		return null;
	}

	public bool DKNBABMPMFM(Collider HMLBDIMCBAK)
	{
		if (foibleRoot == null)
		{
			return false;
		}
		foreach (Collider item in foibleRoot)
		{
			if (item != null && item == HMLBDIMCBAK)
			{
				return true;
			}
		}
		return false;
	}

	private void Awake()
	{
		modelLgpBehaviour = GetComponent<ModelLgpBehaviour>();
		modelBonesGroup = GetComponent<ModelBonesGroup>();
		OEINGNCHKEE();
	}

	public bool JGBMMJCIOJM(Collider HMLBDIMCBAK)
	{
		if (limitFoibleRoot == null)
		{
			return false;
		}
		foreach (Collider item in limitFoibleRoot)
		{
			if (item != null && item == HMLBDIMCBAK)
			{
				return true;
			}
		}
		return false;
	}
}
