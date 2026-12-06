using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;

public class EMLGNBOEBIJ
{
	[CompilerGenerated]
	private sealed class FAKCLFIADME
	{
		public EMLGNBOEBIJ _003C_003E4__this;

		public GameObject modelObject;

		public GFKFJCCPAGM effectType;

		public FAKCLFIADME()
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

		internal void LDGOKGIGLNH()
		{
			_003C_003E4__this.KNFFMILJLHG(modelObject, effectType);
		}
	}

	[CompilerGenerated]
	private sealed class HDOKGNGNEFH
	{
		public float lerp;

		public EMLGNBOEBIJ _003C_003E4__this;

		internal void BCLEHONBHPM()
		{
			_003C_003E4__this.JJGAAGCCDGM = null;
			_003C_003E4__this.BNMIMODLHDJ();
		}

		internal float LJOCDENBILO()
		{
			return lerp;
		}

		public HDOKGNGNEFH()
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

		internal void GOAOOJAGNDC(float x)
		{
			lerp = x;
			foreach (Material item in _003C_003E4__this.DFJOBDECBLF)
			{
				if (!(item == null))
				{
					item.SetFloat(FJHBAODIMPM.BAAMOHDFKMI, x);
					item.SetFloat(FJHBAODIMPM.JLNENFKIPCM, 1f - x);
				}
			}
		}
	}

	private GameObject BKGFENFIENG;

	private readonly List<Renderer> IGJHANONKDP = new List<Renderer>();

	private readonly List<Material> DFJOBDECBLF = new List<Material>();

	private static readonly Dictionary<GFKFJCCPAGM, Material> PAFKCLKPFKC = new Dictionary<GFKFJCCPAGM, Material>();

	private LODCustomGroup EGIHNNBCDAD;

	private readonly List<LODCustomGroup> NKFIOLJEKIL = new List<LODCustomGroup>();

	private Tween JJGAAGCCDGM;

	private const float MGJOMHFHCEA = 0.5f;

	private static HashSet<Renderer> ILDNNAEJOII(Transform EIPIMJNNHOG)
	{
		HashSet<Renderer> hashSet = new HashSet<Renderer>();
		ShaderOverlayMarker[] componentsInChildren = EIPIMJNNHOG.GetComponentsInChildren<ShaderOverlayMarker>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Renderer[] componentsInChildren2 = componentsInChildren[i].GetComponentsInChildren<Renderer>(includeInactive: true);
			foreach (Renderer renderer in componentsInChildren2)
			{
				if (!(renderer is ParticleSystemRenderer))
				{
					hashSet.Add(renderer);
				}
			}
		}
		return hashSet;
	}

	private void JBAPBOPDAAF()
	{
		if (JJGAAGCCDGM != null)
		{
			JJGAAGCCDGM.Kill();
			JJGAAGCCDGM = null;
		}
	}

	private static HNLEPPBJLBO? LICFCEHDOPC(GFKFJCCPAGM PAPJDGEPNMB)
	{
		return PAPJDGEPNMB switch
		{
			GFKFJCCPAGM.Parasitism1 => (HNLEPPBJLBO?)HNLEPPBJLBO.eParasitism1, 
			GFKFJCCPAGM.Parasitism2 => HNLEPPBJLBO.eParasitism2, 
			GFKFJCCPAGM.Parasitism3 => HNLEPPBJLBO.eParasitism3, 
			GFKFJCCPAGM.PoisonGridLv1 => HNLEPPBJLBO.ePoisonGridLv1, 
			GFKFJCCPAGM.PoisonGridLv2 => HNLEPPBJLBO.ePoisonGridLv2, 
			GFKFJCCPAGM.PoisonGridLv3 => HNLEPPBJLBO.ePoisonGridLv3, 
			GFKFJCCPAGM.EnemyMirror => HNLEPPBJLBO.eEnemyMirror, 
			GFKFJCCPAGM.Freeze => HNLEPPBJLBO.eFreeze, 
			_ => null, 
		};
	}

	private void KILMMKHFDNC(bool OLNJLCGMCGL)
	{
		foreach (LODCustomGroup item in NKFIOLJEKIL)
		{
			if (item != null)
			{
				item.KILMMKHFDNC(OLNJLCGMCGL);
			}
		}
	}

	public void BGEOHDGJPOC()
	{
		JBAPBOPDAAF();
		LEOKCHMELJA();
		foreach (Renderer item in IGJHANONKDP)
		{
			if (CJMPIPFCDGB(item))
			{
				Object.DestroyImmediate(item.gameObject);
			}
		}
		IGJHANONKDP.Clear();
		if (BKGFENFIENG != null)
		{
			Object.DestroyImmediate(BKGFENFIENG);
			BKGFENFIENG = null;
		}
		KILMMKHFDNC(OLNJLCGMCGL: false);
		NKFIOLJEKIL.Clear();
		EGIHNNBCDAD = null;
	}

	private static bool OLLOGEFOOMJ(Transform PPJGFEAOAKE)
	{
		while (PPJGFEAOAKE != null)
		{
			if (PPJGFEAOAKE.CompareTag("PureEffect") || PPJGFEAOAKE.CompareTag("ModelEffect"))
			{
				return true;
			}
			PPJGFEAOAKE = PPJGFEAOAKE.parent;
		}
		return false;
	}

	public void FJCKNDEFDKB()
	{
		if (BKGFENFIENG != null)
		{
			BKGFENFIENG.SetActive(value: true);
		}
		foreach (Renderer item in IGJHANONKDP)
		{
			if (CJMPIPFCDGB(item))
			{
				item.gameObject.SetActive(value: true);
			}
		}
		KILMMKHFDNC(OLNJLCGMCGL: true);
	}

	private static Material HMOOHOCAGOI(GFKFJCCPAGM PAPJDGEPNMB)
	{
		if (!PAFKCLKPFKC.TryGetValue(PAPJDGEPNMB, out var value))
		{
			HNLEPPBJLBO? hNLEPPBJLBO = LICFCEHDOPC(PAPJDGEPNMB);
			if (hNLEPPBJLBO.HasValue)
			{
				value = APEBDBONLFN.OJBEACEOCJG(hNLEPPBJLBO.Value);
				PAFKCLKPFKC.set_Item(PAPJDGEPNMB, value);
			}
		}
		return value;
	}

	public void KNFFMILJLHG(GameObject LCBJCLDCEHI, GFKFJCCPAGM OMDPMFDBGBO)
	{
		FAKCLFIADME CS_0024_003C_003E8__locals11 = new FAKCLFIADME();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		CS_0024_003C_003E8__locals11.modelObject = LCBJCLDCEHI;
		CS_0024_003C_003E8__locals11.effectType = OMDPMFDBGBO;
		if (CS_0024_003C_003E8__locals11.modelObject == null)
		{
			return;
		}
		Material material = HMOOHOCAGOI(CS_0024_003C_003E8__locals11.effectType);
		if (material == null)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"[ShaderEffectOverlayManager] 不支持的 ShaderEffectType: {CS_0024_003C_003E8__locals11.effectType}");
			return;
		}
		if (BKGFENFIENG == null)
		{
			if (EGIHNNBCDAD == null)
			{
				EGIHNNBCDAD = CS_0024_003C_003E8__locals11.modelObject.GetComponentInParent<LODCustomGroup>();
			}
			if (EGIHNNBCDAD != null && !EGIHNNBCDAD.OLGJJLAAFOE())
			{
				EGIHNNBCDAD.FHDNOHIPJCC(() =>
				{
					CS_0024_003C_003E8__locals11._003C_003E4__this.KNFFMILJLHG(CS_0024_003C_003E8__locals11.modelObject, CS_0024_003C_003E8__locals11.effectType);
				});
				return;
			}
			if (!IMIHNCOLKDM(CS_0024_003C_003E8__locals11.modelObject))
			{
				return;
			}
		}
		OHCPCCJEIKG(material);
	}

	private bool CJMPIPFCDGB(Renderer PIKMELFJMGI)
	{
		if (PIKMELFJMGI != null)
		{
			if (!(BKGFENFIENG == null))
			{
				return PIKMELFJMGI.transform.parent != BKGFENFIENG.transform;
			}
			return true;
		}
		return false;
	}

	private static void IHMAEKLOIFG(GameObject MELACGDKKMF)
	{
		Component[] componentsInChildren = MELACGDKKMF.GetComponentsInChildren<Component>(includeInactive: true);
		foreach (Component component in componentsInChildren)
		{
			if (!(component == null) && !(component is Transform))
			{
				if (component is ParticleSystemRenderer)
				{
					Object.DestroyImmediate(component.gameObject);
				}
				else if (!(component is Renderer) && !(component is MeshFilter))
				{
					Object.DestroyImmediate(component);
				}
			}
		}
		Renderer[] componentsInChildren2 = MELACGDKKMF.GetComponentsInChildren<Renderer>(includeInactive: true);
		for (int j = 0; j < componentsInChildren2.Length; j++)
		{
			if (componentsInChildren2[j] != null && componentsInChildren2[j].gameObject != MELACGDKKMF)
			{
				Object.DestroyImmediate(componentsInChildren2[j].gameObject);
			}
		}
	}

	private void LEHMAHBMMHP(Renderer IKFIGPANENK, bool OANKALLMKCE)
	{
		if (!OANKALLMKCE && !AOGKHMKIPNM(IKFIGPANENK))
		{
			OANKALLMKCE = true;
		}
		Transform parent = (OANKALLMKCE ? IKFIGPANENK.transform : BKGFENFIENG.transform);
		GameObject gameObject = Object.Instantiate(IKFIGPANENK.gameObject, parent, worldPositionStays: true);
		IHMAEKLOIFG(gameObject);
		if (OANKALLMKCE && gameObject.GetComponent<RoleMaterialExclude>() == null)
		{
			gameObject.AddComponent<RoleMaterialExclude>();
		}
		if (gameObject.TryGetComponent<Renderer>(out var component))
		{
			IGJHANONKDP.Add(component);
		}
	}

	private void FNBFLPDDKFF(Material CHBEHMCJIID)
	{
		Texture texture = APEBDBONLFN.NEPNMLCOBMP(HICEHFOEPCO.eDisslove);
		foreach (Renderer item in IGJHANONKDP)
		{
			if (item == null)
			{
				continue;
			}
			Material[] sharedMaterials = item.sharedMaterials;
			if (sharedMaterials == null || sharedMaterials.Length == 0)
			{
				continue;
			}
			Material[] array = new Material[sharedMaterials.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new Material(CHBEHMCJIID);
				if (texture != null)
				{
					array[i].SetTexture(FJHBAODIMPM.KMBBHNGDDIE, texture);
				}
				array[i].SetFloat(FJHBAODIMPM.BAAMOHDFKMI, 0f);
				DFJOBDECBLF.Add(array[i]);
			}
			item.materials = array;
		}
	}

	private void OHCPCCJEIKG(Material CHBEHMCJIID)
	{
		JBAPBOPDAAF();
		LEOKCHMELJA();
		FNBFLPDDKFF(CHBEHMCJIID);
		FJCKNDEFDKB();
	}

	private static List<Renderer> DJDBMJLDCIF(Transform EIPIMJNNHOG)
	{
		Renderer[] componentsInChildren = EIPIMJNNHOG.GetComponentsInChildren<Renderer>(includeInactive: false);
		List<Renderer> list = new List<Renderer>(componentsInChildren.Length);
		Renderer[] array = componentsInChildren;
		foreach (Renderer renderer in array)
		{
			if (renderer.enabled && !(renderer is ParticleSystemRenderer) && !OLLOGEFOOMJ(renderer.transform))
			{
				list.Add(renderer);
			}
		}
		return list;
	}

	public void BNMIMODLHDJ()
	{
		if (BKGFENFIENG != null)
		{
			BKGFENFIENG.SetActive(value: false);
		}
		foreach (Renderer item in IGJHANONKDP)
		{
			if (CJMPIPFCDGB(item))
			{
				item.gameObject.SetActive(value: false);
			}
		}
		KILMMKHFDNC(OLNJLCGMCGL: false);
	}

	public static bool HPPOCDIBNNJ(GFKFJCCPAGM PAPJDGEPNMB)
	{
		return LICFCEHDOPC(PAPJDGEPNMB).HasValue;
	}

	private void LEOKCHMELJA()
	{
		foreach (Material item in DFJOBDECBLF)
		{
			if (item != null)
			{
				Object.DestroyImmediate(item);
			}
		}
		DFJOBDECBLF.Clear();
	}

	private static bool AOGKHMKIPNM(Renderer PIKMELFJMGI)
	{
		if (PIKMELFJMGI is SkinnedMeshRenderer { bones: not null } skinnedMeshRenderer)
		{
			return skinnedMeshRenderer.bones.Length != 0;
		}
		return false;
	}

	public void OLHFJCKFJBL()
	{
		HDOKGNGNEFH CS_0024_003C_003E8__locals7 = new HDOKGNGNEFH();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		if (BKGFENFIENG == null || DFJOBDECBLF.Count == 0 || !BKGFENFIENG.activeSelf)
		{
			BNMIMODLHDJ();
		}
		else
		{
			if (JJGAAGCCDGM != null && JJGAAGCCDGM.IsActive())
			{
				return;
			}
			JBAPBOPDAAF();
			FJCKNDEFDKB();
			CS_0024_003C_003E8__locals7.lerp = 0f;
			JJGAAGCCDGM = DOTween.To(() => CS_0024_003C_003E8__locals7.lerp, (float x) =>
			{
				CS_0024_003C_003E8__locals7.lerp = x;
				foreach (Material item in CS_0024_003C_003E8__locals7._003C_003E4__this.DFJOBDECBLF)
				{
					if (!(item == null))
					{
						item.SetFloat(FJHBAODIMPM.BAAMOHDFKMI, x);
						item.SetFloat(FJHBAODIMPM.JLNENFKIPCM, 1f - x);
					}
				}
			}, 1f, 0.5f).SetEase(Ease.Linear).OnComplete(() =>
			{
				CS_0024_003C_003E8__locals7._003C_003E4__this.JJGAAGCCDGM = null;
				CS_0024_003C_003E8__locals7._003C_003E4__this.BNMIMODLHDJ();
			});
		}
	}

	private bool IMIHNCOLKDM(GameObject LCBJCLDCEHI)
	{
		Transform transform = ((EGIHNNBCDAD != null) ? EGIHNNBCDAD.transform : LCBJCLDCEHI.transform);
		NKFIOLJEKIL.Clear();
		transform.GetComponentsInChildren(includeInactive: true, NKFIOLJEKIL);
		List<Renderer> list = DJDBMJLDCIF(transform);
		HashSet<Renderer> hashSet = ILDNNAEJOII(transform);
		if (list.Count == 0 && hashSet.Count == 0)
		{
			NKFIOLJEKIL.Clear();
			return false;
		}
		KILMMKHFDNC(OLNJLCGMCGL: true);
		BKGFENFIENG = new GameObject("ShaderEffectOverlay");
		BKGFENFIENG.AddComponent<RoleMaterialExclude>();
		BKGFENFIENG.transform.SetParent(transform, worldPositionStays: false);
		BKGFENFIENG.transform.MDCAEBBOIKK();
		HashSet<Renderer> hashSet2 = new HashSet<Renderer>();
		foreach (Renderer item in list)
		{
			if (item != null && hashSet2.Add(item))
			{
				LEHMAHBMMHP(item, hashSet.Contains(item));
			}
		}
		foreach (Renderer item2 in hashSet)
		{
			if (item2 != null && hashSet2.Add(item2))
			{
				LEHMAHBMMHP(item2, OANKALLMKCE: true);
			}
		}
		return true;
	}
}
