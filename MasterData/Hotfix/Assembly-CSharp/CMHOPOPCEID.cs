using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Model;
using LogEngine;
using UnityEngine;
using UnityEngine.Rendering;

public class CMHOPOPCEID
{
	private static List<Renderer> DPEBHCOCMDL = new List<Renderer>();

	private List<Renderer> LHAKGPLFPLL;

	private List<SkinnedMeshRenderer> IOHMACGDHJA;

	[CompilerGenerated]
	private GameObject LOJKNMKOPLM__BackingField;

	public readonly GameObject HHCCPINIOMA;

	private bool MNLHOAOHGCK;

	public IReadOnlyList<Renderer> BBMEMCMILHO => LHAKGPLFPLL;

	public GameObject AEMIODFJKKJ
	{
		[CompilerGenerated]
		get
		{
			return LOJKNMKOPLM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LOJKNMKOPLM__BackingField = value;
		}
	}

	private static bool KCJLNFHAPLE(Transform NMHIDLMLBHE, Transform IIHMKDNGOAA)
	{
		_ = 8;
		/*Error near IL_0001: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	private static void BGMAIJKGKKH(Transform NMHIDLMLBHE, Vector3 JIHAKLJLEHM, Vector3 JFOFGFIOLKC, bool KAEODKBHCMG, Transform MHABODPJHNG, Transform NMIHLHIIEPI)
	{
		try
		{
			List<TransformConstraint> list = ListPool<TransformConstraint>.Get();
			NMHIDLMLBHE.GetComponentsInChildren(includeInactive: true, list);
			foreach (TransformConstraint item in list)
			{
				if (!(NMIHLHIIEPI == item.transform))
				{
					if (KAEODKBHCMG)
					{
						item.source = MHABODPJHNG;
					}
					else
					{
						item.source = NMIHLHIIEPI;
					}
					if (!item.PJACDPADAIJ)
					{
						item.JEMOFFGIFJH(Quaternion.Euler(-JFOFGFIOLKC) * (item.transform.localPosition - JIHAKLJLEHM), -JFOFGFIOLKC);
						item.enabled = true;
					}
				}
			}
			ListPool<TransformConstraint>.Release(list);
		}
		catch (Exception message)
		{
			LoggerHelper.Error(message);
		}
	}

	private static void MNOAOMMNEGI(Transform KDMAJKEACFL)
	{
		if (KDMAJKEACFL == null)
		{
			return;
		}
		SkinnedMeshRenderer[] componentsInChildren = KDMAJKEACFL.GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true);
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
		{
			if (skinnedMeshRenderer.rootBone != null && !KCJLNFHAPLE(skinnedMeshRenderer.rootBone, KDMAJKEACFL))
			{
				Transform transform = MMJCJHGDHGJ.CEIBIMPNLPJ(KDMAJKEACFL, skinnedMeshRenderer.rootBone.name);
				if (transform != null)
				{
					skinnedMeshRenderer.rootBone = transform;
				}
			}
			Transform[] bones = skinnedMeshRenderer.bones;
			if (bones == null)
			{
				continue;
			}
			bool flag = false;
			for (int j = 0; j < bones.Length; j++)
			{
				Transform transform2 = bones[j];
				if (!(transform2 == null) && !KCJLNFHAPLE(transform2, KDMAJKEACFL))
				{
					Transform transform3 = MMJCJHGDHGJ.CEIBIMPNLPJ(KDMAJKEACFL, transform2.name);
					if (transform3 != null)
					{
						bones[j] = transform3;
						flag = true;
					}
				}
			}
			if (flag)
			{
				skinnedMeshRenderer.bones = bones;
			}
		}
	}

	public static List<Renderer> ENLBOFHCEDO(GameObject NIMHJKAOKPO, GameObject JFAPFGPBLIB, bool KAEODKBHCMG = true, bool MBHJIDNJNOF = true)
	{
		if (NIMHJKAOKPO == null)
		{
			Debug.LogError("角色模型为空，容错跳过合并！");
			return null;
		}
		if (JFAPFGPBLIB == null)
		{
			Debug.LogError("武器为空，容错跳过合并！");
			return null;
		}
		WeaponAssembler component = JFAPFGPBLIB.GetComponent<WeaponAssembler>();
		if (component != null)
		{
			component.COLDJCAAFOG(NIMHJKAOKPO);
		}
		WeaponMeshRes component2 = JFAPFGPBLIB.GetComponent<WeaponMeshRes>();
		if (component2 != null)
		{
			component2.COLDJCAAFOG(NIMHJKAOKPO);
		}
		Transform transform = JFAPFGPBLIB.transform;
		Transform transform2 = NIMHJKAOKPO.transform;
		transform.position = transform2.position;
		transform.rotation = transform2.rotation;
		Transform transform3 = transform.Find("Weapon");
		Vector3 localPosition = transform3.localPosition;
		Vector3 localEulerAngles = transform3.localEulerAngles;
		Transform transform4 = transform2.Find("Weapon");
		TransformConstraint transformConstraint = transform4?.GetComponent<TransformConstraint>();
		Transform transform5 = null;
		if (transformConstraint != null)
		{
			transform5 = transformConstraint.source;
		}
		if (!transform5)
		{
			LoggerHelper.Error(transform4.BFFGAPIMEGG() + " TransformConstraint Source is NULL，部分武器特效会偏移，请找人形策划配置老师 ");
			transform5 = transform4;
		}
		if ((bool)transform5 && (bool)transformConstraint)
		{
			transformConstraint.enabled = true;
		}
		BGMAIJKGKKH(transform4, localPosition, localEulerAngles, KAEODKBHCMG, transform5, transform4);
		DPEBHCOCMDL.Clear();
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			Renderer component3 = child.GetComponent<Renderer>();
			if (component3 != null && !MMJCJHGDHGJ.FJLJHJKBIBM(transform2, child.name))
			{
				DPEBHCOCMDL.Add(component3);
			}
		}
		List<Renderer> list = new List<Renderer>();
		foreach (Renderer item in DPEBHCOCMDL)
		{
			if (!(item is SkinnedMeshRenderer { bones: var bones } skinnedMeshRenderer))
			{
				list.Add(item);
				continue;
			}
			Transform[] array = new Transform[bones.Length];
			for (int j = 0; j < bones.Length; j++)
			{
				array[j] = WeaponAssembler.DJLAOKAKFJB(transform2, transform, bones[j]);
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(skinnedMeshRenderer.gameObject, transform2);
			gameObject.SetActive(value: true);
			gameObject.name = skinnedMeshRenderer.gameObject.name;
			SkinnedMeshRenderer component4 = gameObject.GetComponent<SkinnedMeshRenderer>();
			list.Add(component4);
			component4.rootBone = WeaponAssembler.DJLAOKAKFJB(transform2, transform, skinnedMeshRenderer.rootBone);
			component4.bones = array;
			component4.transform.localScale = Vector3.one;
			BGMAIJKGKKH(gameObject.gameObject.transform, localPosition, localEulerAngles, KAEODKBHCMG, transform5, transform4);
		}
		if (MBHJIDNJNOF)
		{
			Animator component5 = transform2.GetComponent<Animator>();
			if (component5 != null)
			{
				component5.Rebind();
			}
			WeaponAssembler component6 = transform2.GetComponent<WeaponAssembler>();
			if (component6 != null)
			{
				component6.BDPHMOJELMH();
			}
		}
		JFAPFGPBLIB.gameObject.SetActive(value: false);
		return list;
	}

	public void ENLBOFHCEDO(GameObject FPGEFLMBLHH, bool MBHJIDNJNOF = true, bool KAEODKBHCMG = true)
	{
		if (FPGEFLMBLHH == null)
		{
			Debug.LogError("角色模型为空， 容错跳过合并！");
		}
		else if (HHCCPINIOMA == null)
		{
			Debug.LogError("武器为空，容错跳过合并！");
		}
		else if (AEMIODFJKKJ != null)
		{
			if (AEMIODFJKKJ != FPGEFLMBLHH)
			{
				Debug.LogError($"武器{HHCCPINIOMA}与角色模型{AEMIODFJKKJ}还处于合并状态中，请先执行拆分操作！", HHCCPINIOMA);
			}
			else
			{
				Debug.LogError($"武器{HHCCPINIOMA}与指定角色模型{FPGEFLMBLHH}已经处于合并状态，请确定是否重复调用！", HHCCPINIOMA);
			}
		}
		else
		{
			AEMIODFJKKJ = FPGEFLMBLHH;
			LHAKGPLFPLL = ENLBOFHCEDO(AEMIODFJKKJ, HHCCPINIOMA, KAEODKBHCMG: true, MBHJIDNJNOF);
			MNLHOAOHGCK = LHAKGPLFPLL != null;
		}
	}

	public CMHOPOPCEID(GameObject JFAPFGPBLIB)
	{
		HHCCPINIOMA = JFAPFGPBLIB;
	}

	public void GGMBBFPLMHH()
	{
		if (HHCCPINIOMA == null)
		{
			Debug.LogWarning("武器对象为空 or 在外部被删除 ，无法执行拆分重置！");
			return;
		}
		if (!MNLHOAOHGCK)
		{
			Debug.LogError($"武器{HHCCPINIOMA}没有合并记录，请确定调用逻辑是否正确！", HHCCPINIOMA);
			return;
		}
		if (LHAKGPLFPLL == null)
		{
			Debug.LogError($"武器{HHCCPINIOMA}合并数据异常，请检查是否错误释放！", HHCCPINIOMA);
			return;
		}
		if (AEMIODFJKKJ == null)
		{
			Debug.LogError($"武器{HHCCPINIOMA}绑定的角色模型为空，请确定模型是否被意外销毁！", HHCCPINIOMA);
			return;
		}
		Transform transform = HHCCPINIOMA.transform;
		Transform transform2 = AEMIODFJKKJ.transform;
		WeaponAssembler component = HHCCPINIOMA.GetComponent<WeaponAssembler>();
		if (component != null)
		{
			component.JPEOELOLPLM(AEMIODFJKKJ);
		}
		foreach (Renderer item in LHAKGPLFPLL)
		{
			if (item is SkinnedMeshRenderer)
			{
				GameObject gameObject = item.gameObject;
				gameObject.transform.SetParent(null);
				UnityEngine.Object.Destroy(gameObject);
			}
		}
		LHAKGPLFPLL.Clear();
		MNOAOMMNEGI(transform);
		ModelLgpBehaviour component2 = AEMIODFJKKJ.GetComponent<ModelLgpBehaviour>();
		if (component2 != null)
		{
			component2.KCCFLHAEGFG();
		}
		Animator component3 = transform2.GetComponent<Animator>();
		if (component3 != null)
		{
			component3.Rebind();
		}
		MNLHOAOHGCK = false;
		AEMIODFJKKJ = null;
	}
}
