using System;
using System.Collections.Generic;
using Framework.Model;
using GF.DarKov.Cutscene;
using UnityEngine;

internal sealed class OPJFGALNKKG
{
	internal sealed class GPGNAEELAJC
	{
		internal DarKovCutsceneMarkParam DDFILLABJKL;

		internal ONCCJEMAPMK KKGEHCPMFDC;

		internal float FHGFCABIMMN;

		internal float BPOANGDNLAK;

		internal bool PKKLJIOCBBI;

		internal bool ILBKIEGBEHB;

		internal Vector3 IGNBLLBFLNL;

		internal readonly List<GameObject> ABADANFNFMN = new List<GameObject>();

		internal readonly List<GameObject> JAGBKIGFKAN = new List<GameObject>();

		internal readonly List<Vector3> LPKAKCPPOAK = new List<Vector3>();

		internal readonly List<ParticleSystem> AODAOEDBLDB = new List<ParticleSystem>();

		internal readonly List<ParticleSystem> PCBJHMOOMJG = new List<ParticleSystem>();

		internal AudioSource PFMGBJIDGNE;

		public bool JKPOJKJHLAM;

		public string HCACLDKOOCC;
	}

	private struct HJLMBBPAJNF
	{
		public GameObject BJPHPFFLPPA;

		public Transform FMGBEOFMIDM;

		public bool ACBDMCHPHCH;

		public Vector3 OJCMHBFMPAM;
	}

	private readonly LOPOFCPMEJA HMGPPAMNGCA;

	private readonly List<Transform> PJBCOOJBJCP = new List<Transform>();

	private readonly List<GPGNAEELAJC> JBAHLHMEKGC = new List<GPGNAEELAJC>();

	private readonly List<string> CKICIMJNOKG = new List<string>();

	private GameObject ELEFKMKHLJM;

	private GameObject DKFENKLJPOP;

	private GameObject IFCLFLNGOBI;

	private GameObject CMIGEEAKGCL;

	private AudioClip GKOLDPGENGJ;

	private ModelLgpBehaviour CMECDKOABMA;

	private readonly List<HJLMBBPAJNF> KGGDNMKCJNF = new List<HJLMBBPAJNF>();

	private Vector3? CPLODCGINKN;

	private uint CLIGJGHMHEE;

	private bool FEKGKFDGHOF;

	public bool CJMIODAMPAK => PJBCOOJBJCP.Count > 0;

	public void OKLKJLAPMGP(float PHLIBECGKMO)
	{
		for (int num = JBAHLHMEKGC.Count - 1; num >= 0; num--)
		{
			GPGNAEELAJC gPGNAEELAJC = JBAHLHMEKGC.get_Item(num);
			if (!gPGNAEELAJC.JKPOJKJHLAM)
			{
				try
				{
					JLDEADOIBLM(gPGNAEELAJC, PHLIBECGKMO);
				}
				catch (Exception ex)
				{
					gPGNAEELAJC.HCACLDKOOCC = ex.Message;
					FLKHFKCODLD(gPGNAEELAJC);
				}
			}
		}
	}

	private T HCNACLAIJAB<T>(string LJOKKHADJFE, bool HJJNNIOKCPP) where T : UnityEngine.Object
	{
		if (string.IsNullOrEmpty(LJOKKHADJFE))
		{
			return null;
		}
		CKICIMJNOKG.Add(LJOKKHADJFE);
		T val = PBBDCHLHEGL.EOOJPPCBNLE<T>(LJOKKHADJFE);
		if (val == null)
		{
			throw new InvalidOperationException("Shot asset failed: " + LJOKKHADJFE);
		}
		GameObject gameObject = val as GameObject;
		if ((gameObject != null) & HJJNNIOKCPP)
		{
			BBFDOOFIOEO(gameObject, LJOKKHADJFE);
		}
		return val;
	}

	private static GameObject JLKACOMDNID(GPGNAEELAJC CDDCHHGDLIP, GameObject JOKHGFMKLHL, Vector3 OPADFCOKLIM, Quaternion LLKOLAIIBDB)
	{
		if (JOKHGFMKLHL == null)
		{
			return null;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(JOKHGFMKLHL, OPADFCOKLIM, LLKOLAIIBDB);
		CDDCHHGDLIP.ABADANFNFMN.Add(gameObject);
		Collider[] componentsInChildren = gameObject.GetComponentsInChildren<Collider>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].enabled = false;
		}
		ParticleSystem[] componentsInChildren2 = gameObject.GetComponentsInChildren<ParticleSystem>(includeInactive: true);
		foreach (ParticleSystem particleSystem in componentsInChildren2)
		{
			particleSystem.Pause(withChildren: false);
			CDDCHHGDLIP.AODAOEDBLDB.Add(particleSystem);
		}
		return gameObject;
	}

	public void GCOIBHGFMOC()
	{
		foreach (GPGNAEELAJC item in JBAHLHMEKGC)
		{
			FLKHFKCODLD(item);
		}
		JBAHLHMEKGC.Clear();
		PJBCOOJBJCP.Clear();
		if (ELEFKMKHLJM != null)
		{
			ELEFKMKHLJM.SetActive(value: false);
			UnityEngine.Object.Destroy(ELEFKMKHLJM);
			ELEFKMKHLJM = null;
		}
		foreach (string item2 in CKICIMJNOKG)
		{
			PBBDCHLHEGL.DEAGFOOGAHP(item2);
		}
		CKICIMJNOKG.Clear();
		DKFENKLJPOP = null;
		IFCLFLNGOBI = null;
		CMIGEEAKGCL = null;
		GKOLDPGENGJ = null;
		CMECDKOABMA = null;
		KGGDNMKCJNF.Clear();
		CPLODCGINKN = null;
		CLIGJGHMHEE = 0u;
		FEKGKFDGHOF = false;
	}

	private GameObject GDIJMOKCDPD(GPGNAEELAJC CDDCHHGDLIP, Vector3 OPADFCOKLIM, Quaternion LLKOLAIIBDB)
	{
		if (IFCLFLNGOBI == null)
		{
			return null;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(IFCLFLNGOBI, OPADFCOKLIM, LLKOLAIIBDB);
		CDDCHHGDLIP.ABADANFNFMN.Add(gameObject);
		Collider[] componentsInChildren = gameObject.GetComponentsInChildren<Collider>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].enabled = false;
		}
		ParticleSystem[] componentsInChildren2 = gameObject.GetComponentsInChildren<ParticleSystem>(includeInactive: true);
		foreach (ParticleSystem particleSystem in componentsInChildren2)
		{
			particleSystem.Clear(withChildren: false);
			particleSystem.Play(withChildren: false);
			if (FEKGKFDGHOF)
			{
				particleSystem.Pause(withChildren: false);
			}
			CDDCHHGDLIP.PCBJHMOOMJG.Add(particleSystem);
		}
		return gameObject;
	}

	public void ELJPMFFNPDB(int MOOIAKONNFG = -1)
	{
		foreach (GPGNAEELAJC item in JBAHLHMEKGC)
		{
			if (!item.PKKLJIOCBBI && (MOOIAKONNFG < 0 || item.DDFILLABJKL.layerIndex == MOOIAKONNFG))
			{
				FLKHFKCODLD(item);
			}
		}
	}

	private T HCNACLAIJAB<T>(string LJOKKHADJFE) where T : UnityEngine.Object
	{
		return HCNACLAIJAB<T>(LJOKKHADJFE, HJJNNIOKCPP: true);
	}

	private static void BBFDOOFIOEO(GameObject JOKHGFMKLHL, string LJOKKHADJFE)
	{
		Component[] componentsInChildren = JOKHGFMKLHL.GetComponentsInChildren<Component>(includeInactive: true);
		foreach (Component component in componentsInChildren)
		{
			if (component == null || (!(component is Transform) && !(component is Renderer) && !(component is MeshFilter) && !(component is ParticleSystem) && !(component is LODGroup)))
			{
				throw new InvalidOperationException("Shot assets require renderer/particle-only prefabs: " + LJOKKHADJFE);
			}
		}
	}

	private void KFJJMEEHBIJ(GameObject FPGEFLMBLHH, List<PIMILFHPNJI> MGGAMAAKFEI)
	{
		ModelLgpBehaviour modelLgpBehaviour = (CMECDKOABMA = FPGEFLMBLHH.GetComponentInChildren<ModelLgpBehaviour>(includeInactive: true));
		if (modelLgpBehaviour == null)
		{
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Story))
			{
				ICGIBJMKKJL.JDBICMFCDPD("[Cutscene] spawn actor has no ModelLgpBehaviour, shoot unavailable model=" + FPGEFLMBLHH.name);
			}
			return;
		}
		for (int i = 0; i < MGGAMAAKFEI.Count; i++)
		{
			Transform transform = modelLgpBehaviour.EDMBEPIGOKE(MGGAMAAKFEI.get_Item(i));
			if (transform == null)
			{
				if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Story))
				{
					ICGIBJMKKJL.JDBICMFCDPD($"[Cutscene] spawn actor muzzle point missing point={MGGAMAAKFEI.get_Item(i)} model={FPGEFLMBLHH.name}");
				}
			}
			else
			{
				PJBCOOJBJCP.Add(transform);
			}
		}
	}

	private void JLDEADOIBLM(GPGNAEELAJC CDDCHHGDLIP, float PHLIBECGKMO)
	{
		CDDCHHGDLIP.BPOANGDNLAK += PHLIBECGKMO;
		if (!CDDCHHGDLIP.PKKLJIOCBBI && CDDCHHGDLIP.BPOANGDNLAK >= CDDCHHGDLIP.DDFILLABJKL.fireDelay)
		{
			if (CDDCHHGDLIP.KKGEHCPMFDC != null && !CDDCHHGDLIP.KKGEHCPMFDC.CBMHAIPELEG)
			{
				FLKHFKCODLD(CDDCHHGDLIP);
				return;
			}
			CDDCHHGDLIP.PKKLJIOCBBI = true;
			CDDCHHGDLIP.IGNBLLBFLNL = ((CDDCHHGDLIP.KKGEHCPMFDC != null) ? CDDCHHGDLIP.KKGEHCPMFDC.MEEDMDMIPFM.TransformPoint(CDDCHHGDLIP.DDFILLABJKL.target.ToVector3()) : CDDCHHGDLIP.DDFILLABJKL.target.ToVector3());
			foreach (Transform item in PJBCOOJBJCP)
			{
				Vector3 forward = CDDCHHGDLIP.IGNBLLBFLNL - item.position;
				Quaternion lLKOLAIIBDB = ((forward.sqrMagnitude > 0f) ? Quaternion.LookRotation(forward) : item.rotation);
				JLKACOMDNID(CDDCHHGDLIP, DKFENKLJPOP, item.position, lLKOLAIIBDB);
				GameObject gameObject = GDIJMOKCDPD(CDDCHHGDLIP, item.position, lLKOLAIIBDB);
				if (gameObject != null)
				{
					CDDCHHGDLIP.JAGBKIGFKAN.Add(gameObject);
					CDDCHHGDLIP.LPKAKCPPOAK.Add(item.position);
				}
			}
			foreach (HJLMBBPAJNF item2 in KGGDNMKCJNF)
			{
				if (!(item2.FMGBEOFMIDM == null))
				{
					Vector3 forward2 = CDDCHHGDLIP.IGNBLLBFLNL - item2.FMGBEOFMIDM.position;
					Quaternion lLKOLAIIBDB2 = ((item2.ACBDMCHPHCH && forward2.sqrMagnitude > 0f) ? Quaternion.LookRotation(forward2) : item2.FMGBEOFMIDM.rotation);
					GameObject gameObject2 = JLKACOMDNID(CDDCHHGDLIP, item2.BJPHPFFLPPA, item2.FMGBEOFMIDM.position, lLKOLAIIBDB2);
					if (gameObject2 != null)
					{
						gameObject2.transform.localScale = item2.OJCMHBFMPAM;
					}
				}
			}
			if (GKOLDPGENGJ != null)
			{
				GameObject gameObject3 = new GameObject("CutsceneShotAudio");
				gameObject3.transform.position = PJBCOOJBJCP.get_Item(0).position;
				CDDCHHGDLIP.ABADANFNFMN.Add(gameObject3);
				CDDCHHGDLIP.PFMGBJIDGNE = gameObject3.AddComponent<AudioSource>();
				CDDCHHGDLIP.PFMGBJIDGNE.clip = GKOLDPGENGJ;
				CDDCHHGDLIP.PFMGBJIDGNE.spatialBlend = 1f;
				CDDCHHGDLIP.PFMGBJIDGNE.Play();
			}
			else if (CLIGJGHMHEE != 0)
			{
				GameObject gameObject4 = new GameObject("CutsceneShotAudio");
				gameObject4.transform.position = PJBCOOJBJCP.get_Item(0).position;
				CDDCHHGDLIP.ABADANFNFMN.Add(gameObject4);
				DMAIBPDOCDD.OMLANIIKPJL.JDDBLLKLDCF(gameObject4, CLIGJGHMHEE);
			}
		}
		if (CDDCHHGDLIP.PKKLJIOCBBI)
		{
			float flightSeconds = CDDCHHGDLIP.DDFILLABJKL.flightSeconds;
			float num = ((flightSeconds > 0f) ? Mathf.Clamp01((CDDCHHGDLIP.BPOANGDNLAK - CDDCHHGDLIP.DDFILLABJKL.fireDelay) / flightSeconds) : 1f);
			for (int i = 0; i < CDDCHHGDLIP.JAGBKIGFKAN.Count; i++)
			{
				if (CDDCHHGDLIP.JAGBKIGFKAN.get_Item(i) != null)
				{
					CDDCHHGDLIP.JAGBKIGFKAN.get_Item(i).transform.position = Vector3.Lerp(CDDCHHGDLIP.LPKAKCPPOAK.get_Item(i), CDDCHHGDLIP.IGNBLLBFLNL, num);
				}
			}
			if (num >= 1f && !CDDCHHGDLIP.ILBKIEGBEHB)
			{
				CDDCHHGDLIP.ILBKIEGBEHB = true;
				foreach (GameObject item3 in CDDCHHGDLIP.JAGBKIGFKAN)
				{
					if (item3 != null)
					{
						item3.SetActive(value: false);
					}
				}
				GameObject gameObject5 = JLKACOMDNID(CDDCHHGDLIP, CMIGEEAKGCL, CDDCHHGDLIP.IGNBLLBFLNL, Quaternion.identity);
				if (gameObject5 != null && CPLODCGINKN.HasValue)
				{
					gameObject5.transform.localScale = CPLODCGINKN.Value;
				}
				if (CDDCHHGDLIP.KKGEHCPMFDC is LOPOFCPMEJA { CBMHAIPELEG: not false } lOPOFCPMEJA && !string.IsNullOrEmpty(CDDCHHGDLIP.DDFILLABJKL.reactionClip) && !lOPOFCPMEJA.JPOBKIBCMGF(CDDCHHGDLIP.DDFILLABJKL.reactionClip, CDDCHHGDLIP.DDFILLABJKL.reactionLayer, CDDCHHGDLIP.DDFILLABJKL.deathReaction))
				{
					throw new InvalidOperationException("Shot reaction animation is missing");
				}
			}
		}
		foreach (ParticleSystem item4 in CDDCHHGDLIP.AODAOEDBLDB)
		{
			if (item4 != null)
			{
				item4.Simulate(PHLIBECGKMO, withChildren: false, restart: false, fixedTimeStep: false);
			}
		}
		if (CDDCHHGDLIP.BPOANGDNLAK >= CDDCHHGDLIP.FHGFCABIMMN)
		{
			FLKHFKCODLD(CDDCHHGDLIP);
		}
	}

	public OPJFGALNKKG(LOPOFCPMEJA HLENOEFFOKD)
	{
		HMGPPAMNGCA = HLENOEFFOKD;
	}

	public bool EFOFNHDAKPN(GameObject FPGEFLMBLHH, DarKovCutsceneCastData CPKFOMPAIPO, List<PIMILFHPNJI> EHCGPOEHOMJ, MDJOKPHOJDC OOANMPFNIHH, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		try
		{
			Transform transform = FPGEFLMBLHH.transform;
			if (EHCGPOEHOMJ != null)
			{
				KFJJMEEHBIJ(FPGEFLMBLHH, EHCGPOEHOMJ);
			}
			else if (!string.IsNullOrEmpty(CPKFOMPAIPO.weaponPath))
			{
				GameObject original = HCNACLAIJAB<GameObject>(CPKFOMPAIPO.weaponPath);
				Transform transform2 = FPGEFLMBLHH.transform.Find(CPKFOMPAIPO.weaponMountPath ?? string.Empty);
				if (transform2 == null)
				{
					throw new InvalidOperationException("Weapon mount is missing: " + CPKFOMPAIPO.weaponMountPath);
				}
				ELEFKMKHLJM = UnityEngine.Object.Instantiate(original, transform2, worldPositionStays: false);
				Collider[] componentsInChildren = ELEFKMKHLJM.GetComponentsInChildren<Collider>(includeInactive: true);
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].enabled = false;
				}
				transform = ELEFKMKHLJM.transform;
			}
			if (EHCGPOEHOMJ == null && CPKFOMPAIPO.muzzlePaths != null)
			{
				foreach (string muzzlePath in CPKFOMPAIPO.muzzlePaths)
				{
					Transform transform3 = transform.Find(muzzlePath ?? string.Empty);
					if (transform3 == null)
					{
						throw new InvalidOperationException("Muzzle is missing: " + muzzlePath);
					}
					PJBCOOJBJCP.Add(transform3);
				}
			}
			DKFENKLJPOP = HCNACLAIJAB<GameObject>(CPKFOMPAIPO.muzzleEffectPath);
			IFCLFLNGOBI = HCNACLAIJAB<GameObject>(CPKFOMPAIPO.projectilePath);
			CMIGEEAKGCL = HCNACLAIJAB<GameObject>(CPKFOMPAIPO.impactEffectPath);
			GKOLDPGENGJ = HCNACLAIJAB<AudioClip>(CPKFOMPAIPO.shotAudioPath);
			if (OOANMPFNIHH != null)
			{
				ODBIKEOIOHI(CPKFOMPAIPO, OOANMPFNIHH);
			}
			return true;
		}
		catch (Exception ex)
		{
			PGJKIKKCAPJ = ex.Message;
			return false;
		}
	}

	private void ODBIKEOIOHI(DarKovCutsceneCastData CPKFOMPAIPO, MDJOKPHOJDC OCPBPALBNNG)
	{
		if (string.IsNullOrEmpty(CPKFOMPAIPO.projectilePath))
		{
			IFCLFLNGOBI = HCNACLAIJAB<GameObject>(OCPBPALBNNG.PEIJBDEMIGC, HJJNNIOKCPP: false);
		}
		if (string.IsNullOrEmpty(CPKFOMPAIPO.impactEffectPath) && !string.IsNullOrEmpty(OCPBPALBNNG.PINCLEFNGPK.LJOKKHADJFE))
		{
			CMIGEEAKGCL = HCNACLAIJAB<GameObject>(OCPBPALBNNG.PINCLEFNGPK.LJOKKHADJFE, HJJNNIOKCPP: false);
			CPLODCGINKN = OCPBPALBNNG.PINCLEFNGPK.NLEPJEHDPIN;
		}
		if (string.IsNullOrEmpty(CPKFOMPAIPO.shotAudioPath))
		{
			CLIGJGHMHEE = OCPBPALBNNG.LLJLKKMOJMF;
		}
		if (!string.IsNullOrEmpty(CPKFOMPAIPO.muzzleEffectPath))
		{
			return;
		}
		foreach (OCPKMAPNEAI item in OCPBPALBNNG.JNJIJPILDHP)
		{
			Transform transform = ((CMECDKOABMA != null) ? CMECDKOABMA.EDMBEPIGOKE((PIMILFHPNJI)item.KELOPNCEKHO) : null);
			if (transform == null)
			{
				if (PJBCOOJBJCP.Count == 0)
				{
					continue;
				}
				transform = PJBCOOJBJCP.get_Item(0);
			}
			KGGDNMKCJNF.Add(new HJLMBBPAJNF
			{
				BJPHPFFLPPA = HCNACLAIJAB<GameObject>(item.LJOKKHADJFE, HJJNNIOKCPP: false),
				FMGBEOFMIDM = transform,
				ACBDMCHPHCH = PJBCOOJBJCP.Contains(transform),
				OJCMHBFMPAM = item.NLEPJEHDPIN
			});
		}
	}

	public GPGNAEELAJC DPKIFEBIKEK(DarKovCutsceneMarkParam BLBAOLKJKLI, ONCCJEMAPMK IEELGIJIDAL, float MKLGCENPBKL)
	{
		if (HMGPPAMNGCA.LADOMFNPHAO)
		{
			return new GPGNAEELAJC
			{
				JKPOJKJHLAM = true
			};
		}
		if (PJBCOOJBJCP.Count == 0 || string.IsNullOrEmpty(BLBAOLKJKLI.clipName) || BLBAOLKJKLI.fireDelay < 0f || BLBAOLKJKLI.flightSeconds < 0f || MKLGCENPBKL < BLBAOLKJKLI.fireDelay + BLBAOLKJKLI.flightSeconds)
		{
			throw new InvalidOperationException("Shot requires muzzles, animation and valid timing");
		}
		foreach (GPGNAEELAJC item in JBAHLHMEKGC)
		{
			if (!item.JKPOJKJHLAM && item.DDFILLABJKL.layerIndex == BLBAOLKJKLI.layerIndex)
			{
				throw new InvalidOperationException("Overlapping shots on the same animation layer");
			}
		}
		if (!HMGPPAMNGCA.JCAGGFOAOOJ(BLBAOLKJKLI.clipName, BLBAOLKJKLI.layerIndex, BLBAOLKJKLI.fadeSeconds, null))
		{
			throw new InvalidOperationException("Shot animation is missing: " + BLBAOLKJKLI.clipName);
		}
		GPGNAEELAJC gPGNAEELAJC = new GPGNAEELAJC
		{
			DDFILLABJKL = BLBAOLKJKLI,
			KKGEHCPMFDC = IEELGIJIDAL,
			FHGFCABIMMN = MKLGCENPBKL
		};
		JBAHLHMEKGC.Add(gPGNAEELAJC);
		return gPGNAEELAJC;
	}

	public void CHBLGEFAGEE(bool LFPOKKAEMHH)
	{
		FEKGKFDGHOF = LFPOKKAEMHH;
		foreach (GPGNAEELAJC item in JBAHLHMEKGC)
		{
			if (LFPOKKAEMHH && item.PFMGBJIDGNE != null)
			{
				item.PFMGBJIDGNE.Stop();
			}
			foreach (ParticleSystem item2 in item.PCBJHMOOMJG)
			{
				if (!(item2 == null))
				{
					if (LFPOKKAEMHH)
					{
						item2.Pause(withChildren: false);
					}
					else
					{
						item2.Play(withChildren: false);
					}
				}
			}
		}
	}

	public void FLKHFKCODLD(GPGNAEELAJC CDDCHHGDLIP)
	{
		if (CDDCHHGDLIP == null || CDDCHHGDLIP.JKPOJKJHLAM)
		{
			return;
		}
		CDDCHHGDLIP.JKPOJKJHLAM = true;
		foreach (GameObject item in CDDCHHGDLIP.ABADANFNFMN)
		{
			if (item != null)
			{
				item.SetActive(value: false);
				UnityEngine.Object.Destroy(item);
			}
		}
		CDDCHHGDLIP.ABADANFNFMN.Clear();
		CDDCHHGDLIP.AODAOEDBLDB.Clear();
		CDDCHHGDLIP.PCBJHMOOMJG.Clear();
		CDDCHHGDLIP.KKGEHCPMFDC = null;
	}
}
