using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Lobby.World;
using LogEngine;
using UnityEngine;
using UnityEngine.Rendering;

[ExecuteAlways]
public class LODCustomGroup : MonoBehaviour
{
	[Serializable]
	public struct LODCustom
	{
		public int Level;

		public float Distance;

		public Renderer[] Renderers;
	}

	[CompilerGenerated]
	private sealed class NBAJGEBEOKD
	{
		public Renderer _renderer;

		public NBAJGEBEOKD()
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

		internal bool JOEAGIEFJJC(KeyValuePair<int, string> x)
		{
			return _renderer.name.ToLower().Contains("_" + x.Value);
		}
	}

	[CompilerGenerated]
	private sealed class IEGBONIOJOK
	{
		public LODCustomGroup _003C_003E4__this;

		public int curLod;

		internal void NNLOHAFJKNN()
		{
			_003C_003E4__this.FOILKELLMPC(curLod);
		}

		public IEGBONIOJOK()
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

	[SerializeField]
	private LODCustom[] LOD;

	[SerializeField]
	[JDIMOFDFJIA]
	private int[] ValidateLODLevels;

	[JDIMOFDFJIA]
	private int LBOOOJFNAMC = -1;

	private int POCCLBFFOJA;

	private int EDJMGDPIJGD = 4096;

	public const int lodm0Index = 5;

	[JDIMOFDFJIA]
	private Camera NBKOHMKKJII;

	[JDIMOFDFJIA]
	private bool PNJOFKKKMLA;

	[JDIMOFDFJIA]
	private bool DEMMAJOEILK;

	public Action<int> OnLodChange;

	public static Dictionary<int, string> lodLevelNames = new Dictionary<int, string>
	{
		[0] = "lod0",
		[1] = "lod1",
		[5] = "lodm0"
	};

	private int[] NLFPCABHKEC = new int[3] { 0, 5, 1 };

	private bool PHPBJPGLIJM;

	private RoleMeshRes CMLMGOOFAPN;

	private ENDBMFFELDC DFAFAFIBKOB;

	private ReplaceableModel HKMPOODINGH;

	private float AEANLCDHLNI;

	private const float JBJBEOGGJBA = 1f;

	private bool PACBFJDJONK = true;

	private Dictionary<Renderer, List<Transform>> NAKKMAAFDFP = new Dictionary<Renderer, List<Transform>>();

	private Dictionary<Renderer, bool> POLCBJCIICD = new Dictionary<Renderer, bool>();

	private Dictionary<string, string> KDGLKLHDACL = new Dictionary<string, string>();

	private Dictionary<string, string> OOBCAJPIBPA = new Dictionary<string, string>();

	private Dictionary<string, string> KEFOJLAAJDM = new Dictionary<string, string>();

	private bool MMOAHFJAIIN;

	private bool GIFCBGIKKPP;

	private readonly Queue<Action> HPGACKJLHBE = new Queue<Action>();

	public Func<int, bool> EnableIfUsedforShadow = (int x) =>
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	};

	private bool AJOEHDNACCD;

	private bool BIMPNAOMKGN;

	private float JNODENGNIAI = 5f;

	private float HHENJGEBGHG;

	private List<int> NKBMMFIPDKL = new List<int>();

	private HashSet<string> JEIDGGMGOKB = new HashSet<string>();

	private bool FMCDBOKGCBJ;

	private Dictionary<int, int> DBFLABNJCBB = new Dictionary<int, int>();

	public int checkCount;

	public LODCustom[] NDGAMKJAKOP => LOD;

	private RoleMeshRes DCAPJGFNDFA
	{
		get
		{
			if (null == CMLMGOOFAPN)
			{
				CMLMGOOFAPN = transform.GetComponent<RoleMeshRes>();
			}
			return CMLMGOOFAPN;
		}
	}

	private ReplaceableModel FHEPOACPFIF
	{
		get
		{
			if (null == HKMPOODINGH)
			{
				HKMPOODINGH = transform.GetComponent<ReplaceableModel>();
			}
			return HKMPOODINGH;
		}
	}

	public int COPMILIKEJJ()
	{
		int num = 0;
		LODCustom[] lOD = LOD;
		for (int i = 0; i < lOD.Length; i++)
		{
			Renderer[] renderers = lOD[i].Renderers;
			for (int j = 0; j < renderers.Length; j++)
			{
				if (renderers[j] == null)
				{
					num++;
				}
			}
		}
		return num;
	}

	public void FICMJINLINC(Action HLNAIILEOGK = null)
	{
		AJOEHDNACCD = true;
		MEBMDNBBBGB(HLNAIILEOGK);
		GIFCBGIKKPP = false;
		EGIAGDDGAAC();
		if (DCAPJGFNDFA != null)
		{
			DCAPJGFNDFA.FECGFMOMJLH(BNKKCKHIANB, NAKKMAAFDFP, POLCBJCIICD, PHPBJPGLIJM, OOBCAJPIBPA);
		}
		else
		{
			BNKKCKHIANB(DAEMJHOIEDL: false, DCAPJGFNDFA);
		}
	}

	public void GCOIBHGFMOC()
	{
		NAKKMAAFDFP.Clear();
		POLCBJCIICD.Clear();
		PACBFJDJONK = true;
		MMOAHFJAIIN = false;
		if (DFAFAFIBKOB != null)
		{
			DFAFAFIBKOB.GCOIBHGFMOC();
		}
		if (null != DCAPJGFNDFA)
		{
			DCAPJGFNDFA.GCOIBHGFMOC();
		}
	}

	public void FCPBGGKCBJF(int JJDBINEHHEK, bool EEHMCOEDBDI = false, bool COCPLDFPOOD = false)
	{
		JJDBINEHHEK = BPBPIJHCNCA(JJDBINEHHEK);
		CFAPKILOADL(JJDBINEHHEK, EEHMCOEDBDI, COCPLDFPOOD, ACJEJGGOAJF: true);
	}

	public int OJLPKPGJHGC(float PHPEJLOPMMA)
	{
		int result = 0;
		if (SystemInfo.systemMemorySize > EDJMGDPIJGD && !DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.LowLODMode))
		{
			PHPEJLOPMMA -= 5f;
		}
		if (!DebugCenter.BGCHEGAFLBB(EBCNKEFEGNE.LowLODMode))
		{
			PHPEJLOPMMA -= 5f;
		}
		PHPEJLOPMMA = Mathf.Max(PHPEJLOPMMA, 0f);
		for (int i = 0; i < LOD.Length; i++)
		{
			LODCustom lODCustom = LOD[i];
			if (lODCustom.Distance > 0f && PHPEJLOPMMA <= lODCustom.Distance)
			{
				result = LOD[i].Level;
				break;
			}
			if (i == LOD.Length - 1)
			{
				result = LOD[i].Level;
			}
		}
		return result;
	}

	private void FDFDEBEOPMI()
	{
		if (!BIMPNAOMKGN || !(HHENJGEBGHG > 0f) || !(Time.time - HHENJGEBGHG >= JNODENGNIAI))
		{
			return;
		}
		HHENJGEBGHG = Time.time;
		if (!(DCAPJGFNDFA != null))
		{
			return;
		}
		NKBMMFIPDKL.Clear();
		foreach (KeyValuePair<int, string> lodLevelName in lodLevelNames)
		{
			if (lodLevelName.Key != LBOOOJFNAMC && lodLevelName.Key != 1 && lodLevelNames.ContainsKey(lodLevelName.Key))
			{
				NKBMMFIPDKL.Add(lodLevelName.Key);
				DCAPJGFNDFA.JIACLGOPPIA(lodLevelNames.get_Item(lodLevelName.Key));
			}
		}
	}

	private void PIFCBHNBCMP()
	{
		OOBCAJPIBPA.Clear();
		LinkRelationMeshLoad component = gameObject.GetComponent<LinkRelationMeshLoad>();
		if (!(component != null))
		{
			return;
		}
		foreach (LinkRelationMeshLoad.LinkRelationItem linkRelation in component.LinkRelationList)
		{
			OOBCAJPIBPA.Add(linkRelation.LinkPrimitivePath, linkRelation.TransformPath);
		}
	}

	private void BCDJHBHKLIA(int JJDBINEHHEK)
	{
		JJDBINEHHEK = BPBPIJHCNCA(JJDBINEHHEK);
		if (!lodLevelNames.TryGetValue(JJDBINEHHEK, out var value))
		{
			return;
		}
		if ((bool)DCAPJGFNDFA && !DCAPJGFNDFA.BIHEJGCNEJG(value))
		{
			FMIGCLBEFLP(JJDBINEHHEK, BOGLNCMNGGG: false);
			return;
		}
		HFFAAICMNPK();
		if (DFAFAFIBKOB != null && !DFAFAFIBKOB.BIHEJGCNEJG(value))
		{
			FMIGCLBEFLP(JJDBINEHHEK, BOGLNCMNGGG: false);
		}
	}

	public void BCNHPKJELAJ(Action HLNAIILEOGK = null)
	{
		int lBOOOJFNAMC = LBOOOJFNAMC;
		MLMEEEDKBPA(DEGIKJNDPNE: true);
		if (lodLevelNames.ContainsKey(lBOOOJFNAMC))
		{
			if (LobbyHelper.OKCKBGDBJJG() && !AJOEHDNACCD)
			{
				ECIAMKMAGHP(JEIDGGMGOKB, HLNAIILEOGK);
			}
			else
			{
				FMIGCLBEFLP(lBOOOJFNAMC, AJOEHDNACCD, EEDDFJCHJJD: false, HLNAIILEOGK);
			}
			CFAPKILOADL(lBOOOJFNAMC, EEHMCOEDBDI: false, KAKLNCGPPBE: false, ACJEJGGOAJF: true);
		}
	}

	public bool KDMBKIDEFDC(int JJDBINEHHEK)
	{
		return KEGKMFKDOFH.IFJABGMAMOB(ValidateLODLevels, JJDBINEHHEK);
	}

	public Renderer[] GLLIKLGKAGO(int JJDBINEHHEK)
	{
		LODCustom[] lOD = LOD;
		for (int i = 0; i < lOD.Length; i++)
		{
			LODCustom lODCustom = lOD[i];
			if (lODCustom.Level == JJDBINEHHEK)
			{
				return lODCustom.Renderers;
			}
		}
		return null;
	}

	private void MEBMDNBBBGB(Action LBMGENDDBAI)
	{
		if (LBMGENDDBAI != null)
		{
			checkCount++;
			HPGACKJLHBE.Enqueue(LBMGENDDBAI);
		}
	}

	public void JNKAKEEANMB(int JJDBINEHHEK, Action HLNAIILEOGK)
	{
		MEBMDNBBBGB(HLNAIILEOGK);
		JNKAKEEANMB(JJDBINEHHEK);
	}

	public void CAAALDKMPDM(bool JMIBAFKJDJF)
	{
		if (LOD == null)
		{
			return;
		}
		LODCustom[] lOD = LOD;
		for (int i = 0; i < lOD.Length; i++)
		{
			Renderer[] renderers = lOD[i].Renderers;
			foreach (Renderer renderer in renderers)
			{
				if (!(renderer == null))
				{
					if (renderer is SkinnedMeshRenderer skinnedMeshRenderer)
					{
						skinnedMeshRenderer.shadowCastingMode = (JMIBAFKJDJF ? ShadowCastingMode.On : ShadowCastingMode.Off);
					}
					else if (renderer is MeshRenderer meshRenderer)
					{
						meshRenderer.shadowCastingMode = (JMIBAFKJDJF ? ShadowCastingMode.On : ShadowCastingMode.Off);
					}
				}
			}
		}
	}

	private void OnDestroy()
	{
		GCOIBHGFMOC();
	}

	private void PDCELFJIPBL()
	{
		IEGBONIOJOK CS_0024_003C_003E8__locals7 = new IEGBONIOJOK();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		if (PNJOFKKKMLA || NBKOHMKKJII == null)
		{
			return;
		}
		float pHPEJLOPMMA = Vector3.Distance(NBKOHMKKJII.transform.position, transform.position);
		CS_0024_003C_003E8__locals7.curLod = OJLPKPGJHGC(pHPEJLOPMMA);
		if (CS_0024_003C_003E8__locals7.curLod == LBOOOJFNAMC)
		{
			return;
		}
		if (BIMPNAOMKGN)
		{
			FMIGCLBEFLP(CS_0024_003C_003E8__locals7.curLod, BOGLNCMNGGG: false, EEDDFJCHJJD: false, () =>
			{
				CS_0024_003C_003E8__locals7._003C_003E4__this.FOILKELLMPC(CS_0024_003C_003E8__locals7.curLod);
			});
		}
		else
		{
			FOILKELLMPC(CS_0024_003C_003E8__locals7.curLod);
		}
	}

	private void HOEMDOBBJKK()
	{
		MLMEEEDKBPA(DEGIKJNDPNE: true);
	}

	private void IMOLCNKCLAA(bool DAEMJHOIEDL)
	{
		if (!DAEMJHOIEDL)
		{
			_ = (bool)this;
		}
		if ((GIFCBGIKKPP || !(null != DCAPJGFNDFA)) && (DFAFAFIBKOB == null || DFAFAFIBKOB.ONLPMPFPNBC()))
		{
			GPKIMPKLEEC();
		}
	}

	private void NEGPFEBAOEH()
	{
		KEFOJLAAJDM.Clear();
		WeaponAssembler componentInChildren = gameObject.GetComponentInChildren<WeaponAssembler>(includeInactive: true);
		if (!(componentInChildren != null))
		{
			return;
		}
		LinkRelationMeshLoad component = componentInChildren.GetComponent<LinkRelationMeshLoad>();
		if (!(component != null))
		{
			return;
		}
		foreach (LinkRelationMeshLoad.LinkRelationItem linkRelation in component.LinkRelationList)
		{
			KEFOJLAAJDM.Add(linkRelation.LinkPrimitivePath, linkRelation.TransformPath);
		}
	}

	public bool OLGJJLAAFOE()
	{
		return ONLPMPFPNBC();
	}

	public void GPKIMPKLEEC()
	{
		while (HPGACKJLHBE.Count > 0)
		{
			checkCount--;
			Action action = HPGACKJLHBE.Dequeue();
			try
			{
				action?.Invoke();
			}
			catch (Exception message)
			{
				LoggerHelper.Error(message);
			}
		}
	}

	private void Update()
	{
		if (MMOAHFJAIIN || LOD == null)
		{
			return;
		}
		LODCustom[] lOD = LOD;
		for (int i = 0; i < lOD.Length; i++)
		{
			LODCustom lODCustom = lOD[i];
			if (!DBFLABNJCBB.TryGetValue(lODCustom.Level, out var value) || value <= 0)
			{
				continue;
			}
			Dictionary<int, int> dBFLABNJCBB = DBFLABNJCBB;
			int level = lODCustom.Level;
			int num = dBFLABNJCBB.get_Item(level) - 1;
			dBFLABNJCBB.set_Item(level, num);
			if (num == 0)
			{
				Renderer[] renderers = lODCustom.Renderers;
				foreach (Renderer bCCCDEPMNEL in renderers)
				{
					MENAFHOOMJE(bCCCDEPMNEL);
				}
			}
		}
		PDCELFJIPBL();
		FDFDEBEOPMI();
	}

	private void GKMNMHBNHPK(bool JLDANEKNAAH)
	{
		LODCustom[] lOD = LOD;
		for (int i = 0; i < lOD.Length; i++)
		{
			Renderer[] renderers = lOD[i].Renderers;
			foreach (Renderer renderer in renderers)
			{
				if (!(null == renderer))
				{
					renderer.enabled = JLDANEKNAAH;
				}
			}
		}
		OLAKMJHCFOA(JLDANEKNAAH);
	}

	private void MENAFHOOMJE(Renderer BCCCDEPMNEL)
	{
		if (null == BCCCDEPMNEL || ((LBOOOJFNAMC == 0 || LBOOOJFNAMC == 5) && BCCCDEPMNEL.name.Contains("_face_lod0")))
		{
			return;
		}
		BCCCDEPMNEL.enabled = false;
		if (!NAKKMAAFDFP.TryGetValue(BCCCDEPMNEL, out var value))
		{
			return;
		}
		foreach (Transform item in value)
		{
			if (item.GetHashCode() != BCCCDEPMNEL.transform.GetHashCode())
			{
				item.gameObject.SetActive(value: false);
			}
		}
	}

	public void CFPLPPJHHFG(Camera IGDNDKGPKKB)
	{
		NBKOHMKKJII = IGDNDKGPKKB;
	}

	public void EGIAGDDGAAC(Action HLNAIILEOGK)
	{
		if (HLNAIILEOGK != null)
		{
			MEBMDNBBBGB(HLNAIILEOGK);
		}
		EGIAGDDGAAC();
	}

	public void JNKAKEEANMB(int JJDBINEHHEK)
	{
		HFFAAICMNPK();
		if (DFAFAFIBKOB == null)
		{
			IMOLCNKCLAA(DAEMJHOIEDL: true);
			return;
		}
		JJDBINEHHEK = BPBPIJHCNCA(JJDBINEHHEK);
		DFAFAFIBKOB.JNKAKEEANMB(lodLevelNames.get_Item(JJDBINEHHEK), IMOLCNKCLAA, NAKKMAAFDFP, POLCBJCIICD, KEFOJLAAJDM);
	}

	private void HFFAAICMNPK()
	{
		WeaponAssembler componentInChildren = gameObject.GetComponentInChildren<WeaponAssembler>(includeInactive: true);
		if (null != componentInChildren)
		{
			DFAFAFIBKOB = componentInChildren.HMBHJLNJCCC;
		}
		if (DFAFAFIBKOB != null)
		{
			DFAFAFIBKOB.NMHIABIAJEP();
		}
		NEGPFEBAOEH();
	}

	public void MLMEEEDKBPA(bool DEGIKJNDPNE = false)
	{
		Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<Renderer>(DEGIKJNDPNE);
		SortedDictionary<int, List<Renderer>> sortedDictionary = new SortedDictionary<int, List<Renderer>>();
		Renderer renderer = null;
		Renderer[] array = componentsInChildren;
		for (int i = 0; i < array.Length; i++)
		{
			NBAJGEBEOKD CS_0024_003C_003E8__locals6 = new NBAJGEBEOKD();
			CS_0024_003C_003E8__locals6._renderer = array[i];
			if (CS_0024_003C_003E8__locals6._renderer is ParticleSystemRenderer)
			{
				continue;
			}
			KeyValuePair<int, string> keyValuePair = lodLevelNames.FirstOrDefault((KeyValuePair<int, string> x) => CS_0024_003C_003E8__locals6._renderer.name.ToLower().Contains("_" + x.Value));
			if (keyValuePair.Value != null)
			{
				int key = keyValuePair.Key;
				if (key == 0 && CS_0024_003C_003E8__locals6._renderer.name.Contains("_face_lod0"))
				{
					renderer = CS_0024_003C_003E8__locals6._renderer;
				}
				if (!sortedDictionary.ContainsKey(key))
				{
					sortedDictionary.Add(key, new List<Renderer>());
				}
				sortedDictionary.get_Item(key).Add(CS_0024_003C_003E8__locals6._renderer);
			}
		}
		if (sortedDictionary.TryGetValue(5, out var value) && renderer != null)
		{
			value.Insert(0, renderer);
		}
		List<LODCustom> list = new List<LODCustom>();
		List<int> list2 = new List<int>();
		int[] nLFPCABHKEC = NLFPCABHKEC;
		foreach (int num in nLFPCABHKEC)
		{
			if (sortedDictionary.TryGetValue(num, out var value2) && value2.Count > 0)
			{
				list.Add(new LODCustom
				{
					Level = num,
					Distance = 0f,
					Renderers = value2.ToArray()
				});
				list2.Add(num);
			}
		}
		ValidateLODLevels = list2.ToArray();
		if (LOD != null)
		{
			for (int num2 = 0; num2 < list.Count; num2++)
			{
				for (int num3 = 0; num3 < LOD.Length; num3++)
				{
					if (LOD[num3].Level == list.get_Item(num2).Level)
					{
						LODCustom value3 = list.get_Item(num2);
						value3.Distance = LOD[num3].Distance;
						list.set_Item(num2, value3);
						break;
					}
				}
			}
		}
		LOD = list.ToArray();
		LODCustom[] lOD = LOD;
		for (int i = 0; i < lOD.Length; i++)
		{
			array = lOD[i].Renderers;
			foreach (Renderer renderer2 in array)
			{
				if (!NAKKMAAFDFP.ContainsKey(renderer2))
				{
					List<Transform> value4 = renderer2.GetComponentsInChildren<Transform>().ToList();
					NAKKMAAFDFP.Add(renderer2, value4);
				}
			}
		}
	}

	public void HKHJFNDOIAL(bool DBCDIBBKHFC)
	{
		BIMPNAOMKGN = DBCDIBBKHFC;
	}

	public void GGGBADMCHAC(bool OLNJLCGMCGL)
	{
		PNJOFKKKMLA = OLNJLCGMCGL;
	}

	private bool ONLPMPFPNBC()
	{
		if (!GIFCBGIKKPP)
		{
			return false;
		}
		if (DFAFAFIBKOB != null && !DFAFAFIBKOB.ONLPMPFPNBC())
		{
			return false;
		}
		return true;
	}

	private void BNKKCKHIANB(bool DAEMJHOIEDL, MeshResBase FMDEIKDDEHO)
	{
		if (!(DCAPJGFNDFA != null) || LBOOOJFNAMC < 0 || (lodLevelNames.TryGetValue(LBOOOJFNAMC, out var value) && !string.IsNullOrEmpty(value) && DCAPJGFNDFA.CIKDCMJGFKC(value)))
		{
			GIFCBGIKKPP = true;
			IMOLCNKCLAA(DAEMJHOIEDL: true);
		}
	}

	public void EGIAGDDGAAC()
	{
		HFFAAICMNPK();
		if (DFAFAFIBKOB == null)
		{
			IMOLCNKCLAA(DAEMJHOIEDL: true);
		}
		else
		{
			DFAFAFIBKOB.ELBHGENJMPK(IMOLCNKCLAA, NAKKMAAFDFP, POLCBJCIICD, PHPBJPGLIJM, KEFOJLAAJDM);
		}
	}

	public void OLAKMJHCFOA(bool ECACABAAFDJ)
	{
		PACBFJDJONK = ECACABAAFDJ;
		LODCustom[] lOD = LOD;
		for (int i = 0; i < lOD.Length; i++)
		{
			Renderer[] renderers = lOD[i].Renderers;
			foreach (Renderer renderer in renderers)
			{
				if (null == renderer || !NAKKMAAFDFP.ContainsKey(renderer))
				{
					continue;
				}
				foreach (Transform item in NAKKMAAFDFP.get_Item(renderer))
				{
					if (item.GetHashCode() != renderer.transform.GetHashCode())
					{
						item.gameObject.SetActive(PACBFJDJONK);
					}
				}
			}
		}
	}

	public void FOILKELLMPC(int JJDBINEHHEK, bool EEHMCOEDBDI = false, bool COCPLDFPOOD = false)
	{
		JJDBINEHHEK = BPBPIJHCNCA(JJDBINEHHEK);
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (JJDBINEHHEK != LBOOOJFNAMC || !(realtimeSinceStartup - AEANLCDHLNI < 1f))
		{
			AEANLCDHLNI = realtimeSinceStartup;
			CFAPKILOADL(JJDBINEHHEK, EEHMCOEDBDI, COCPLDFPOOD);
		}
	}

	private void CFAPKILOADL(int JJDBINEHHEK, bool EEHMCOEDBDI = false, bool KAKLNCGPPBE = false, bool ACJEJGGOAJF = false)
	{
		if (DEMMAJOEILK)
		{
			if (JJDBINEHHEK != LBOOOJFNAMC)
			{
				NKPCJIMOOLG.NHADPLDNKPF($"已锁定LOD，{name}当前LOD等级为{LBOOOJFNAMC}却试图修改LOD等级{JJDBINEHHEK}");
			}
			return;
		}
		int num = BPBPIJHCNCA(JJDBINEHHEK);
		if (num == -1 && !ACJEJGGOAJF)
		{
			return;
		}
		BCDJHBHKLIA(JJDBINEHHEK);
		LBOOOJFNAMC = num;
		HHENJGEBGHG = Time.time;
		if (MMOAHFJAIIN)
		{
			return;
		}
		HashSet<Renderer> hashSet = new HashSet<Renderer>();
		LODCustom[] lOD = LOD;
		for (int i = 0; i < lOD.Length; i++)
		{
			LODCustom lODCustom = lOD[i];
			if (lODCustom.Level != num)
			{
				continue;
			}
			Renderer[] renderers = lODCustom.Renderers;
			foreach (Renderer renderer in renderers)
			{
				if (renderer != null)
				{
					hashSet.Add(renderer);
				}
			}
		}
		lOD = LOD;
		for (int i = 0; i < lOD.Length; i++)
		{
			LODCustom lODCustom2 = lOD[i];
			Renderer[] renderers = lODCustom2.Renderers;
			foreach (Renderer renderer2 in renderers)
			{
				if (renderer2 == null)
				{
					continue;
				}
				bool flag = hashSet.Contains(renderer2);
				if ((EEHMCOEDBDI & flag) && !renderer2.gameObject.activeSelf && FHEPOACPFIF == null)
				{
					renderer2.gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
				}
				if (flag)
				{
					renderer2.enabled = true;
					if (NAKKMAAFDFP.ContainsKey(renderer2))
					{
						foreach (Transform item in NAKKMAAFDFP.get_Item(renderer2))
						{
							if (item.GetHashCode() != renderer2.transform.GetHashCode())
							{
								item.gameObject.SetActive(PACBFJDJONK);
							}
						}
					}
					DBFLABNJCBB.set_Item(lODCustom2.Level, 0);
				}
				else if (renderer2.enabled)
				{
					if (KAKLNCGPPBE)
					{
						MENAFHOOMJE(renderer2);
						DBFLABNJCBB.set_Item(lODCustom2.Level, 0);
					}
					else
					{
						DBFLABNJCBB.set_Item(lODCustom2.Level, 2);
					}
				}
			}
		}
		if (LobbyHelper.CPNLJKGNMAK())
		{
			PDJIJCBFNHM.ILIFIPLCMDL(this);
		}
		if ((LBOOOJFNAMC != POCCLBFFOJA) | ACJEJGGOAJF)
		{
			OnLodChange?.Invoke(LBOOOJFNAMC);
			POCCLBFFOJA = LBOOOJFNAMC;
		}
	}

	private int BPBPIJHCNCA(int JJDBINEHHEK)
	{
		int result = -1;
		int[] nLFPCABHKEC = NLFPCABHKEC;
		foreach (int num in nLFPCABHKEC)
		{
			if (KEGKMFKDOFH.IFJABGMAMOB(ValidateLODLevels, num))
			{
				result = num;
			}
			if (num == JJDBINEHHEK)
			{
				break;
			}
		}
		if ((IFONOONFFFM.NINHLFCPPEE && IFONOONFFFM.DHJHGPKPPKI() && IFONOONFFFM.CEDDLMPJLJD()) || DebugCenter.BGCHEGAFLBB(EBCNKEFEGNE.LowLODMode))
		{
			result = 1;
		}
		return result;
	}

	public int FMCPIGLPNFB()
	{
		return LBOOOJFNAMC;
	}

	public void FPFPMMGJCFD(bool OBIMIJEHMMO)
	{
		if (MMOAHFJAIIN != OBIMIJEHMMO)
		{
			MMOAHFJAIIN = OBIMIJEHMMO;
			if (OBIMIJEHMMO)
			{
				GKMNMHBNHPK(JLDANEKNAAH: false);
				return;
			}
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			AEANLCDHLNI = realtimeSinceStartup - 1f;
			FOILKELLMPC(LBOOOJFNAMC, EEHMCOEDBDI: false, COCPLDFPOOD: true);
		}
	}

	private void Awake()
	{
	}

	public void EBGKLAPGHNF(int CLNHKOKMOEG, float PHPEJLOPMMA)
	{
		for (int i = 0; i < LOD.Length; i++)
		{
			if (LOD[i].Level == CLNHKOKMOEG)
			{
				LOD[i].Distance = PHPEJLOPMMA;
				break;
			}
		}
	}

	private void ECIAMKMAGHP(HashSet<string> ADGOKMCPFAE, Action HLNAIILEOGK = null)
	{
		MEBMDNBBBGB(HLNAIILEOGK);
		GIFCBGIKKPP = false;
		EGIAGDDGAAC();
		if (DCAPJGFNDFA != null)
		{
			DCAPJGFNDFA.ILGOALPGMKA(ADGOKMCPFAE, BNKKCKHIANB, NAKKMAAFDFP, POLCBJCIICD, PHPBJPGLIJM);
		}
		else
		{
			BNKKCKHIANB(DAEMJHOIEDL: false, DCAPJGFNDFA);
		}
	}

	public void FFIIBAOPEDO(bool NBBDGFKNEIC)
	{
		PHPBJPGLIJM = NBBDGFKNEIC;
	}

	public void PACMNFKLLKH()
	{
		LODCustom[] lOD = LOD;
		for (int i = 0; i < lOD.Length; i++)
		{
			LODCustom lODCustom = lOD[i];
			if (lODCustom.Level == LBOOOJFNAMC)
			{
				continue;
			}
			Renderer[] renderers = lODCustom.Renderers;
			foreach (Renderer renderer in renderers)
			{
				if (renderer == null)
				{
					continue;
				}
				if (renderer is SkinnedMeshRenderer skinnedMeshRenderer)
				{
					skinnedMeshRenderer.sharedMesh = null;
				}
				else if (renderer is MeshRenderer)
				{
					MeshFilter component = renderer.GetComponent<MeshFilter>();
					if (component != null)
					{
						component.sharedMesh = null;
					}
				}
			}
		}
	}

	private void FKNBGJEFODL(object EFBNCCHMFCE)
	{
		if (!gameObject.DKGODJFHGNL().Contains("WeaponTransformRoot"))
		{
			LoggerHelper.Error(EFBNCCHMFCE);
		}
	}

	public void FHDNOHIPJCC(Action JJKNCOLEFOO)
	{
		if (ONLPMPFPNBC())
		{
			JJKNCOLEFOO?.Invoke();
		}
		else
		{
			MEBMDNBBBGB(JJKNCOLEFOO);
		}
	}

	public void FMIGCLBEFLP(int JJDBINEHHEK, bool BOGLNCMNGGG, bool EEDDFJCHJJD = false, Action HLNAIILEOGK = null)
	{
		PIFCBHNBCMP();
		if (BOGLNCMNGGG)
		{
			FICMJINLINC(HLNAIILEOGK);
			return;
		}
		JJDBINEHHEK = BPBPIJHCNCA(JJDBINEHHEK);
		if (!lodLevelNames.ContainsKey(JJDBINEHHEK))
		{
			LoggerHelper.Error("LODCustomGroup.LoadLodMesh level is not exist,   level:" + JJDBINEHHEK);
			HLNAIILEOGK?.Invoke();
			return;
		}
		JEIDGGMGOKB.Add(lodLevelNames.get_Item(JJDBINEHHEK));
		MEBMDNBBBGB(HLNAIILEOGK);
		GIFCBGIKKPP = false;
		JNKAKEEANMB(JJDBINEHHEK);
		if (DCAPJGFNDFA != null)
		{
			DCAPJGFNDFA.JMNBIJHEIBM(lodLevelNames.get_Item(JJDBINEHHEK), BNKKCKHIANB, NAKKMAAFDFP, POLCBJCIICD, OOBCAJPIBPA);
		}
		else
		{
			BNKKCKHIANB(DAEMJHOIEDL: false, DCAPJGFNDFA);
		}
	}

	public void KILMMKHFDNC(bool OLNJLCGMCGL)
	{
		DEMMAJOEILK = OLNJLCGMCGL;
	}
}
