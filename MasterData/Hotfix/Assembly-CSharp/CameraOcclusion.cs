using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class CameraOcclusion : MonoBehaviour, AANBDOODFMI, GBPPAFFPGME, KGBHAHGCDBB
{
	public const string SphereColliderRoot = "SphereCollider";

	public const string PyramidColliderRoot = "PyramidCollider";

	public const string TransparentTag = "Transparent";

	public const string TransparentHighTag = "TransparentHigh";

	public const string UntaggedTag = "Untagged";

	private SphereColliderHelper JHCOOBFNHPB;

	private PyramidColliderHelper BDHNLILNNGP;

	private Camera NOBOLIFIBCB;

	public bool IsLounge;

	private Dictionary<Collider, FCFLLAPJLBD> PLBHMDLFKFE = new Dictionary<Collider, FCFLLAPJLBD>();

	private Dictionary<GameObject, FCFLLAPJLBD> NJPMLGADPMB = new Dictionary<GameObject, FCFLLAPJLBD>();

	private Dictionary<long, DJMEPKHBNEJ> HMDMMLGAKGL = new Dictionary<long, DJMEPKHBNEJ>();

	private Dictionary<GameObject, EMIMGNDHDDB> IOPBGCIOAAH = new Dictionary<GameObject, EMIMGNDHDDB>();

	private Dictionary<Collider, EMIMGNDHDDB> GCLHBPPBMLB = new Dictionary<Collider, EMIMGNDHDDB>();

	private FBMPCFEEGEG HJHFIGFIFON;

	private OENGOKEKEAF HFDJMHEKFAG;

	private EAJJGLJAECB BLKAMGEACMA;

	private GNAFDAOMOHN NOKMKFGJGKL;

	[CompilerGenerated]
	private float BMKPAIFKAPI__BackingField;

	[CompilerGenerated]
	private float BCLANLNODNG__BackingField;

	[CompilerGenerated]
	private float CAAEAOPOHJC__BackingField;

	[CompilerGenerated]
	private float KKMNEEKJJKG__BackingField;

	[CompilerGenerated]
	private float PGNMIHKNJFK__BackingField;

	[CompilerGenerated]
	private float EJKHOMDCHLK__BackingField;

	[CompilerGenerated]
	private float FKOOOBENIDN__BackingField;

	private float DGFCDOIHAPK = 4f;

	private Vector3 EDBJKBMNKDI = Vector3.zero;

	private Vector3 BAPBCDCPPPD = Vector3.zero;

	private bool BCANHGHPPCB;

	private GHGIAPGPBJC AMHMEIDIBPK;

	private bool FCGEKIGMAEK;

	public bool NGNOJHBPLJD
	{
		get
		{
			if (AMHMEIDIBPK != null)
			{
				return AMHMEIDIBPK.OOMBBOOCGKH == BBBBFBEABIE.TPS;
			}
			return false;
		}
	}

	public float OOKPEGLAMKA
	{
		[CompilerGenerated]
		get
		{
			return BMKPAIFKAPI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BMKPAIFKAPI__BackingField = value;
		}
	}

	public float BOHAMLFGPBP
	{
		[CompilerGenerated]
		get
		{
			return BCLANLNODNG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BCLANLNODNG__BackingField = value;
		}
	}

	public float LPGNMNGKJHA
	{
		[CompilerGenerated]
		get
		{
			return CAAEAOPOHJC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CAAEAOPOHJC__BackingField = value;
		}
	}

	public float OGNFGOJPIJF
	{
		[CompilerGenerated]
		get
		{
			return KKMNEEKJJKG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KKMNEEKJJKG__BackingField = value;
		}
	}

	public float LHBNFLBKEIB
	{
		[CompilerGenerated]
		get
		{
			return PGNMIHKNJFK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PGNMIHKNJFK__BackingField = value;
		}
	}

	public float MJAKEHGHNBE
	{
		[CompilerGenerated]
		get
		{
			return EJKHOMDCHLK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EJKHOMDCHLK__BackingField = value;
		}
	}

	public float PHMDMOIPDJC
	{
		[CompilerGenerated]
		get
		{
			return FKOOOBENIDN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FKOOOBENIDN__BackingField = value;
		}
	}

	public bool DPOCHKMMPEO => BLKAMGEACMA.DPOCHKMMPEO;

	public bool POODNEMJLAH => FCGEKIGMAEK;

	public void HBKKOLAMBNO(bool NMBFAHLNFFF)
	{
		foreach (KeyValuePair<Collider, FCFLLAPJLBD> item in PLBHMDLFKFE)
		{
			if (NMBFAHLNFFF)
			{
				item.Value?.FAAEJELHCGO();
			}
			else
			{
				item.Value?.BIBLLGDHIOK();
			}
		}
		foreach (KeyValuePair<long, DJMEPKHBNEJ> item2 in HMDMMLGAKGL)
		{
			if (NMBFAHLNFFF)
			{
				item2.Value?.FAAEJELHCGO();
			}
			else
			{
				item2.Value?.BIBLLGDHIOK();
			}
		}
	}

	private bool HJAOKJBFILE(Collider IEELGIJIDAL, out EDODLFHKHPG NMHIDLMLBHE)
	{
		if (IEELGIJIDAL != null)
		{
			if (GCLHBPPBMLB.TryGetValue(IEELGIJIDAL, out var value))
			{
				NMHIDLMLBHE = value;
				return true;
			}
			int layer = IEELGIJIDAL.gameObject.layer;
			if (layer == KBEBLHEANKM.DACEOKOGHOD || layer == KBEBLHEANKM.GDFHLAADJHN || layer == KBEBLHEANKM.KPDAGMPMJAM)
			{
				if (PLBHMDLFKFE.TryGetValue(IEELGIJIDAL, out var value2))
				{
					NMHIDLMLBHE = value2;
					return true;
				}
			}
			else if (layer == KBEBLHEANKM.EKCHDEJJGGA || layer == KBEBLHEANKM.HFBHJCMDEBI)
			{
				GEDOJPFMCMG iOJPEFJHEJM = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.HEMPIMFMKFE(IEELGIJIDAL.gameObject);
				return HJAOKJBFILE(iOJPEFJHEJM, out NMHIDLMLBHE);
			}
		}
		NMHIDLMLBHE = null;
		return false;
	}

	private void NOCCNKPEPJM(GameObject BDGPFHMMOOE)
	{
		Collider[] componentsInChildren = BDGPFHMMOOE.GetComponentsInChildren<Collider>(includeInactive: true);
		KAICENMACIK(componentsInChildren, NJPMLGADPMB, PLBHMDLFKFE, KBEBLHEANKM.GDFHLAADJHN, "Transparent", JJOIFOADBCL: true);
		KAICENMACIK(componentsInChildren, NJPMLGADPMB, PLBHMDLFKFE, KBEBLHEANKM.DACEOKOGHOD, "Transparent", JJOIFOADBCL: false);
		KAICENMACIK(componentsInChildren, NJPMLGADPMB, PLBHMDLFKFE, KBEBLHEANKM.KPDAGMPMJAM, "Transparent", JJOIFOADBCL: false);
		ALMMLAPIKIE(NJPMLGADPMB);
	}

	private void COPDOBEJKKM()
	{
		foreach (KeyValuePair<Collider, FCFLLAPJLBD> item in PLBHMDLFKFE)
		{
			item.Value?.COPDOBEJKKM();
		}
		foreach (KeyValuePair<long, DJMEPKHBNEJ> item2 in HMDMMLGAKGL)
		{
			item2.Value?.COPDOBEJKKM();
		}
	}

	public bool PPOLEPAOFEE(Collider IEELGIJIDAL, bool FPHBDIAKPAP, out EDODLFHKHPG NMHIDLMLBHE)
	{
		if (HJAOKJBFILE(IEELGIJIDAL, out NMHIDLMLBHE))
		{
			NMHIDLMLBHE.OnTriggerEnter(FPHBDIAKPAP);
			return true;
		}
		return false;
	}

	private void AKMGJKILFJN()
	{
		List<Collider> list = new List<Collider>(64);
		GameObject gameObject = GameObject.Find("_ArtNode");
		if (gameObject != null)
		{
			list.AddRange(gameObject.GetComponentsInChildren<Collider>(includeInactive: true));
		}
		GameObject gameObject2 = GameObject.Find("_Object");
		if (gameObject2 != null)
		{
			list.AddRange(gameObject2.GetComponentsInChildren<Collider>(includeInactive: true));
		}
		GameObject gameObject3 = GameObject.Find("SceneEffect");
		if (gameObject3 != null)
		{
			list.AddRange(gameObject3.GetComponentsInChildren<Collider>(includeInactive: true));
		}
		if (IsLounge)
		{
			GameObject gameObject4 = GameObject.Find("_Environment");
			if (gameObject4 != null)
			{
				list.AddRange(gameObject4.GetComponentsInChildren<Collider>(includeInactive: true));
			}
			JHCOOBFNHPB.EAEOCKOMKAO = 1f;
			OOKPEGLAMKA = 0.2f;
		}
		PLBHMDLFKFE.Clear();
		NJPMLGADPMB.Clear();
		KAICENMACIK(list, NJPMLGADPMB, PLBHMDLFKFE, KBEBLHEANKM.GDFHLAADJHN, "TransparentHigh", JJOIFOADBCL: false);
		KAICENMACIK(list, NJPMLGADPMB, PLBHMDLFKFE, KBEBLHEANKM.DACEOKOGHOD, "TransparentHigh", JJOIFOADBCL: true);
		KAICENMACIK(list, NJPMLGADPMB, PLBHMDLFKFE, KBEBLHEANKM.KPDAGMPMJAM, "TransparentHigh", JJOIFOADBCL: false);
		BDHNLILNNGP.gameObject.SetActive(PLBHMDLFKFE.Count > 0);
		KAICENMACIK(list, NJPMLGADPMB, PLBHMDLFKFE, KBEBLHEANKM.GDFHLAADJHN, "Transparent", JJOIFOADBCL: true);
		KAICENMACIK(list, NJPMLGADPMB, PLBHMDLFKFE, KBEBLHEANKM.DACEOKOGHOD, "Transparent", JJOIFOADBCL: false);
		KAICENMACIK(list, NJPMLGADPMB, PLBHMDLFKFE, KBEBLHEANKM.KPDAGMPMJAM, "Transparent", JJOIFOADBCL: false);
		ALMMLAPIKIE(NJPMLGADPMB);
	}

	private void IJEBPKLPJLN(Collider IEELGIJIDAL)
	{
		if (PBIKGLMBAFK(IEELGIJIDAL))
		{
			DPMOHPKCPLG(IEELGIJIDAL, FPHBDIAKPAP: false);
		}
	}

	private void CMMDLBDMJOO(DNJBEJGCEKM IHIJNGMLPPK)
	{
		NOCCNKPEPJM(IHIJNGMLPPK.PGLIFEADPLM as GameObject);
	}

	private bool FFBBNJPIMBJ(Collider KILFPECINGN)
	{
		int layer = KILFPECINGN.gameObject.layer;
		if (layer == KBEBLHEANKM.DACEOKOGHOD || layer == KBEBLHEANKM.GDFHLAADJHN)
		{
			if (!KILFPECINGN.CompareTag("Transparent") && !KILFPECINGN.CompareTag("TransparentHigh"))
			{
				return KILFPECINGN.CompareTag("Untagged");
			}
			return true;
		}
		if (layer == KBEBLHEANKM.KPDAGMPMJAM)
		{
			if (!KILFPECINGN.CompareTag("Transparent"))
			{
				return KILFPECINGN.CompareTag("TransparentHigh");
			}
			return true;
		}
		return false;
	}

	public bool CLALIDLLIOC(GEDOJPFMCMG IOJPEFJHEJM, out EDODLFHKHPG NMHIDLMLBHE)
	{
		if (HJAOKJBFILE(IOJPEFJHEJM, out NMHIDLMLBHE))
		{
			NMHIDLMLBHE.OnTriggerEnter(FPHBDIAKPAP: false);
			return true;
		}
		return false;
	}

	public void AMOILJHFIGE(Vector3 DKGMOEBPAEL, int BJEEFAMCJLI)
	{
		Transform transform = NOBOLIFIBCB.transform;
		Vector3 oPADFCOKLIM = transform.position + transform.forward * DKGMOEBPAEL.z;
		HJHFIGFIFON.IAOOLHKJEIM(new IGFPCPINGJA
		{
			OPADFCOKLIM = oPADFCOKLIM,
			LLKOLAIIBDB = transform.rotation,
			BJEEFAMCJLI = BJEEFAMCJLI,
			DKGMOEBPAEL = DKGMOEBPAEL
		});
	}

	private void EBAKILHMPGM()
	{
		if (IOPBGCIOAAH.Count == 0)
		{
			return;
		}
		foreach (GameObject item in new List<GameObject>(IOPBGCIOAAH.Keys))
		{
			OOKBHLIAGPK(item);
		}
	}

	public void CJCIEPMHMND(IList<Collider> HCPEGCJLEOB, bool NMBFAHLNFFF)
	{
		foreach (Collider item in HCPEGCJLEOB)
		{
			int layer = item.gameObject.layer;
			if (layer == KBEBLHEANKM.DACEOKOGHOD || layer == KBEBLHEANKM.GDFHLAADJHN || layer == KBEBLHEANKM.KPDAGMPMJAM)
			{
				if (PLBHMDLFKFE.TryGetValue(item, out var value))
				{
					if (NMBFAHLNFFF)
					{
						value.FAAEJELHCGO();
					}
					else
					{
						value.BIBLLGDHIOK();
					}
				}
			}
			else if (layer == KBEBLHEANKM.EKCHDEJJGGA || layer == KBEBLHEANKM.HFBHJCMDEBI)
			{
				GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.HEMPIMFMKFE(item.gameObject);
				if (!HMDMMLGAKGL.TryGetValue(gEDOJPFMCMG.GPNEDNDNELJ, out var value2))
				{
					value2 = new DJMEPKHBNEJ(gEDOJPFMCMG, this);
					HMDMMLGAKGL.Add(gEDOJPFMCMG.GPNEDNDNELJ, value2);
				}
				if (NMBFAHLNFFF)
				{
					value2.FAAEJELHCGO();
				}
				else
				{
					value2.BIBLLGDHIOK();
				}
			}
		}
	}

	private void ALMMLAPIKIE(Dictionary<GameObject, FCFLLAPJLBD> OLHOLPKHIEI)
	{
		foreach (KeyValuePair<GameObject, FCFLLAPJLBD> item in OLHOLPKHIEI)
		{
			GameObject key = item.Key;
			if (!(key != null))
			{
				continue;
			}
			FCFLLAPJLBD value = item.Value;
			Transform parent = key.transform.parent;
			while (parent != null)
			{
				if (OLHOLPKHIEI.TryGetValue(parent.gameObject, out var value2))
				{
					value2.PPKGGIMBIIH(value);
					break;
				}
				parent = parent.parent;
			}
		}
	}

	public void IMHBIDPMKNF(bool PPNMBFDNBPB, FDJALNLHPJL[] LLALOKAAKJH)
	{
		BLKAMGEACMA.IAOOLHKJEIM(new PGDBPDECDLN
		{
			LLALOKAAKJH = LLALOKAAKJH,
			PPNMBFDNBPB = PPNMBFDNBPB
		});
	}

	public void MMBGGAAFHCF()
	{
		HJHFIGFIFON?.MMBGGAAFHCF();
		HFDJMHEKFAG?.MMBGGAAFHCF();
		BLKAMGEACMA?.MMBGGAAFHCF();
		NOKMKFGJGKL?.MMBGGAAFHCF();
	}

	private void Awake()
	{
		NOBOLIFIBCB = GetComponent<Camera>();
		Singleton<MessageSystemEx>.Instance.AddListener(221033u, CMMDLBDMJOO);
		Singleton<MessageSystemEx>.Instance.AddListener(221034u, OMMEMENILFN);
		Singleton<MessageSystemEx>.Instance.AddListener(221065u, JNFDBFKHMPM);
		Transform transform = NGNBAPENHAP(NOBOLIFIBCB.transform, "SphereCollider");
		DGFCDOIHAPK = (float)LKPKEOCIFAI.CAHFMCNKGKL.ELNEIKJCCGD * 0.5f;
		JHCOOBFNHPB = SphereColliderHelper.GMBACJEEACH(transform.gameObject);
		JHCOOBFNHPB.LPGHBBNLIFA((1 << KBEBLHEANKM.GDFHLAADJHN) | (1 << KBEBLHEANKM.DACEOKOGHOD) | (1 << KBEBLHEANKM.KPDAGMPMJAM), (float)LKPKEOCIFAI.CAHFMCNKGKL.OIBBJLGJNFK, FGGECBMBEDA, AHBHICGAHMP);
		Transform transform2 = NGNBAPENHAP(Camera.main.transform, "PyramidCollider");
		BDHNLILNNGP = PyramidColliderHelper.GMBACJEEACH(transform2.gameObject);
		BDHNLILNNGP.LPGHBBNLIFA((1 << KBEBLHEANKM.GDFHLAADJHN) | (1 << KBEBLHEANKM.DACEOKOGHOD) | (1 << KBEBLHEANKM.KPDAGMPMJAM), IJEBPKLPJLN, IECBGIMMCLH);
		OOKPEGLAMKA = (float)LKPKEOCIFAI.CAHFMCNKGKL.OOKPEGLAMKA;
		BOHAMLFGPBP = (float)LKPKEOCIFAI.CAHFMCNKGKL.BOHAMLFGPBP;
		LPGNMNGKJHA = 1f / BOHAMLFGPBP;
		OGNFGOJPIJF = (float)LKPKEOCIFAI.CAHFMCNKGKL.OGNFGOJPIJF;
		LHBNFLBKEIB = (float)LKPKEOCIFAI.CAHFMCNKGKL.LHBNFLBKEIB;
		MJAKEHGHNBE = (float)LKPKEOCIFAI.CAHFMCNKGKL.MJAKEHGHNBE;
		PHMDMOIPDJC = 1f / MJAKEHGHNBE;
		AKMGJKILFJN();
	}

	public bool GFGACIHGOAP(GameObject FPGEFLMBLHH)
	{
		if (FPGEFLMBLHH == null)
		{
			return false;
		}
		if (IOPBGCIOAAH.ContainsKey(FPGEFLMBLHH))
		{
			return true;
		}
		Collider[] componentsInChildren = FPGEFLMBLHH.GetComponentsInChildren<Collider>(includeInactive: true);
		if (componentsInChildren.Length == 0)
		{
			Debug.LogWarning("Camera occlusion model has no collider: " + FPGEFLMBLHH.name, FPGEFLMBLHH);
			return false;
		}
		if (FPGEFLMBLHH.GetComponentsInChildren<Renderer>(includeInactive: true).Length == 0)
		{
			Debug.LogWarning("Camera occlusion model has no renderer: " + FPGEFLMBLHH.name, FPGEFLMBLHH);
			return false;
		}
		Collider[] array = componentsInChildren;
		foreach (Collider collider in array)
		{
			if (collider != null && GCLHBPPBMLB.ContainsKey(collider))
			{
				Debug.LogWarning("Camera occlusion collider is already registered: " + collider.name, collider);
				return false;
			}
		}
		EMIMGNDHDDB eMIMGNDHDDB = new EMIMGNDHDDB(FPGEFLMBLHH, componentsInChildren, this);
		if (!eMIMGNDHDDB.AFFJPPPMDLD)
		{
			Debug.LogWarning("Failed to create material controller for camera occlusion model: " + FPGEFLMBLHH.name, FPGEFLMBLHH);
			return false;
		}
		array = componentsInChildren;
		foreach (Collider collider2 in array)
		{
			if (collider2 != null)
			{
				GCLHBPPBMLB.Add(collider2, eMIMGNDHDDB);
			}
		}
		eMIMGNDHDDB.KCCFLHAEGFG();
		IOPBGCIOAAH.Add(FPGEFLMBLHH, eMIMGNDHDDB);
		return true;
	}

	public void EEHGPPELAGH()
	{
		COPDOBEJKKM();
		HJHFIGFIFON?.NIJCKENBIHJ();
		HFDJMHEKFAG?.NIJCKENBIHJ();
		BLKAMGEACMA?.NIJCKENBIHJ();
		NOKMKFGJGKL?.NIJCKENBIHJ();
	}

	private bool HJAOKJBFILE(GEDOJPFMCMG IOJPEFJHEJM, out EDODLFHKHPG NMHIDLMLBHE)
	{
		if (IOJPEFJHEJM != null)
		{
			if (!HMDMMLGAKGL.TryGetValue(IOJPEFJHEJM.GPNEDNDNELJ, out var value))
			{
				value = new DJMEPKHBNEJ(IOJPEFJHEJM, this);
				HMDMMLGAKGL.Add(IOJPEFJHEJM.GPNEDNDNELJ, value);
				value.CPDGGPLMKMI();
			}
			NMHIDLMLBHE = value;
			return true;
		}
		NMHIDLMLBHE = null;
		return false;
	}

	private void AHBHICGAHMP(Collider KILFPECINGN)
	{
		if (FFBBNJPIMBJ(KILFPECINGN))
		{
			DDLNPFMGPFJ(KILFPECINGN, FPHBDIAKPAP: true);
		}
	}

	private void KAICENMACIK(IEnumerable HCPEGCJLEOB, Dictionary<GameObject, FCFLLAPJLBD> OLHOLPKHIEI, Dictionary<Collider, FCFLLAPJLBD> LFDMOFIHHII, int MOOIAKONNFG, string MEJNDHKJAEI, bool JJOIFOADBCL)
	{
		if (OLHOLPKHIEI == null)
		{
			OLHOLPKHIEI = new Dictionary<GameObject, FCFLLAPJLBD>();
		}
		foreach (Collider item in HCPEGCJLEOB)
		{
			GameObject gameObject = item.gameObject;
			if (gameObject.layer == MOOIAKONNFG && !OLHOLPKHIEI.ContainsKey(gameObject) && (gameObject.CompareTag(MEJNDHKJAEI) || (JJOIFOADBCL && gameObject.CompareTag("Untagged"))))
			{
				FCFLLAPJLBD value = new FCFLLAPJLBD(gameObject, this);
				OLHOLPKHIEI.Add(gameObject, value);
				Collider[] components = gameObject.GetComponents<Collider>();
				foreach (Collider key in components)
				{
					LFDMOFIHHII.Add(key, value);
				}
			}
		}
	}

	public CameraOcclusion()
	{
		HJHFIGFIFON = new FBMPCFEEGEG(this);
		HFDJMHEKFAG = new OENGOKEKEAF(this);
		BLKAMGEACMA = new EAJJGLJAECB(this);
		NOKMKFGJGKL = new GNAFDAOMOHN(this);
	}

	private void IECBGIMMCLH(Collider KILFPECINGN)
	{
		if (PBIKGLMBAFK(KILFPECINGN))
		{
			DDLNPFMGPFJ(KILFPECINGN, FPHBDIAKPAP: false);
		}
	}

	public void DLHBLAMJJOJ(GHGIAPGPBJC BCGBGNEEECD)
	{
		AMHMEIDIBPK = BCGBGNEEECD;
	}

	private void FGGECBMBEDA(Collider IEELGIJIDAL)
	{
		if (FFBBNJPIMBJ(IEELGIJIDAL))
		{
			DPMOHPKCPLG(IEELGIJIDAL, FPHBDIAKPAP: true);
		}
	}

	public void CJCIEPMHMND(GEDOJPFMCMG IOJPEFJHEJM, bool NMBFAHLNFFF)
	{
		if (!HMDMMLGAKGL.TryGetValue(IOJPEFJHEJM.GPNEDNDNELJ, out var value))
		{
			value = new DJMEPKHBNEJ(IOJPEFJHEJM, this);
			HMDMMLGAKGL.Add(IOJPEFJHEJM.GPNEDNDNELJ, value);
		}
		if (NMBFAHLNFFF)
		{
			value.FAAEJELHCGO();
		}
		else
		{
			value.BIBLLGDHIOK();
		}
	}

	private void OMMEMENILFN(DNJBEJGCEKM IHIJNGMLPPK)
	{
		CJLNFJLOKKP(IHIJNGMLPPK.PGLIFEADPLM as GameObject);
	}

	public void KOLGOMADMEO()
	{
		HMDMMLGAKGL.Clear();
	}

	private void CJLNFJLOKKP(GameObject BPNAMLNEDMJ)
	{
		Collider[] componentsInChildren = BPNAMLNEDMJ.GetComponentsInChildren<Collider>(includeInactive: true);
		foreach (Collider collider in componentsInChildren)
		{
			if (PLBHMDLFKFE.TryGetValue(collider, out var value))
			{
				value.EIDMPBHNJOE();
				PLBHMDLFKFE.Remove(collider);
			}
			if (NJPMLGADPMB.TryGetValue(collider.gameObject, out var value2))
			{
				value2.EIDMPBHNJOE();
				NJPMLGADPMB.Remove(collider.gameObject);
			}
		}
	}

	private void JNFDBFKHMPM(DNJBEJGCEKM IHIJNGMLPPK)
	{
		FCGEKIGMAEK = (bool)IHIJNGMLPPK.PGLIFEADPLM;
	}

	public void GCOIBHGFMOC()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(221033u, CMMDLBDMJOO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(221034u, OMMEMENILFN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(221065u, JNFDBFKHMPM);
		EBAKILHMPGM();
		if (JHCOOBFNHPB != null)
		{
			JHCOOBFNHPB.GCOIBHGFMOC();
			JHCOOBFNHPB = null;
		}
		if (BDHNLILNNGP != null)
		{
			BDHNLILNNGP.GCOIBHGFMOC();
			BDHNLILNNGP = null;
		}
		PLBHMDLFKFE.Clear();
		HMDMMLGAKGL.Clear();
		GCLHBPPBMLB.Clear();
		IOPBGCIOAAH.Clear();
		if (HJHFIGFIFON != null)
		{
			HJHFIGFIFON.NIJCKENBIHJ();
			HJHFIGFIFON.GCOIBHGFMOC();
			HJHFIGFIFON = null;
		}
		if (HFDJMHEKFAG != null)
		{
			HFDJMHEKFAG.NIJCKENBIHJ();
			HFDJMHEKFAG.GCOIBHGFMOC();
			HFDJMHEKFAG = null;
		}
		if (BLKAMGEACMA != null)
		{
			BLKAMGEACMA.NIJCKENBIHJ();
			BLKAMGEACMA.GCOIBHGFMOC();
			BLKAMGEACMA = null;
		}
		if (NOKMKFGJGKL != null)
		{
			NOKMKFGJGKL.NIJCKENBIHJ();
			NOKMKFGJGKL.GCOIBHGFMOC();
			NOKMKFGJGKL = null;
		}
	}

	public void DJMPOMGLPKE(Vector3 OPADFCOKLIM, float KKLLNAOJDIL, int BJEEFAMCJLI)
	{
		NOKMKFGJGKL.IAOOLHKJEIM(new FLEODDGAPJP
		{
			OPADFCOKLIM = OPADFCOKLIM,
			BJEEFAMCJLI = BJEEFAMCJLI,
			KKLLNAOJDIL = KKLLNAOJDIL
		});
	}

	public void PFGHMFEIOND(IList<Collider> HCPEGCJLEOB, bool NMBFAHLNFFF)
	{
		foreach (Collider item in HCPEGCJLEOB)
		{
			int layer = item.gameObject.layer;
			if ((layer == KBEBLHEANKM.DACEOKOGHOD || layer == KBEBLHEANKM.GDFHLAADJHN || layer == KBEBLHEANKM.KPDAGMPMJAM) && PLBHMDLFKFE.TryGetValue(item, out var value))
			{
				if (NMBFAHLNFFF)
				{
					value.PMAMIFNFFFL();
				}
				else
				{
					value.LCDMJKMIPPC();
				}
			}
		}
	}

	private Transform NGNBAPENHAP(Transform NMMILDIJDLE, string LOFOELMBDBM)
	{
		Transform transform = NMMILDIJDLE.Find(LOFOELMBDBM);
		if (transform != null)
		{
			Object.Destroy(transform.gameObject);
		}
		GameObject gameObject = new GameObject(LOFOELMBDBM);
		transform = gameObject.transform;
		transform.SetParent(NMMILDIJDLE);
		transform.localPosition = Vector3.zero;
		transform.localScale = Vector3.one;
		transform.localRotation = Quaternion.identity;
		gameObject.layer = LayerMask.NameToLayer("Camera");
		return transform;
	}

	public void OOKBHLIAGPK(GameObject FPGEFLMBLHH)
	{
		if ((object)FPGEFLMBLHH == null || !IOPBGCIOAAH.TryGetValue(FPGEFLMBLHH, out var value))
		{
			return;
		}
		Collider[] array = value.HCGOICAFHMJ;
		foreach (Collider collider in array)
		{
			if (!(collider == null) && GCLHBPPBMLB.TryGetValue(collider, out var value2) && value2 == value)
			{
				GCLHBPPBMLB.Remove(collider);
			}
		}
		value.KCCFLHAEGFG();
		IOPBGCIOAAH.Remove(FPGEFLMBLHH);
	}

	public void FIDIEHGJHFE(bool DOPNDNCHIAB)
	{
		if (BDHNLILNNGP == null || !BDHNLILNNGP.gameObject.activeSelf)
		{
			return;
		}
		if (DOPNDNCHIAB)
		{
			Transform transform = NOBOLIFIBCB.transform;
			if (BCANHGHPPCB && !(Vector3.Distance(EDBJKBMNKDI, transform.position) > 0.5f) && !(Vector3.Angle(transform.forward, BAPBCDCPPPD) > 1f))
			{
				return;
			}
			EDBJKBMNKDI = transform.position;
			BAPBCDCPPPD = transform.forward;
		}
		BCANHGHPPCB = DOPNDNCHIAB;
		BDHNLILNNGP.enabled = DOPNDNCHIAB;
		if (DOPNDNCHIAB)
		{
			BDHNLILNNGP.FDCHEKJPFDJ(NOBOLIFIBCB, DGFCDOIHAPK);
		}
	}

	private void DPMOHPKCPLG(Collider KILFPECINGN, bool FPHBDIAKPAP)
	{
		if (IsLounge)
		{
			if (KILFPECINGN.gameObject.layer == 20)
			{
				OOKPEGLAMKA = 0f;
			}
			else
			{
				OOKPEGLAMKA = 0.2f;
			}
		}
		PPOLEPAOFEE(KILFPECINGN, FPHBDIAKPAP, out var _);
	}

	private bool PBIKGLMBAFK(Collider KILFPECINGN)
	{
		int layer = KILFPECINGN.gameObject.layer;
		if (layer == KBEBLHEANKM.GDFHLAADJHN || layer == KBEBLHEANKM.KPDAGMPMJAM)
		{
			return KILFPECINGN.CompareTag("TransparentHigh");
		}
		if (layer == KBEBLHEANKM.DACEOKOGHOD)
		{
			if (!KILFPECINGN.CompareTag("Untagged"))
			{
				return KILFPECINGN.CompareTag("TransparentHigh");
			}
			return true;
		}
		return false;
	}

	public void KDBEGGHAILI(HCMEGELGGDA IOJPEFJHEJM)
	{
		HFDJMHEKFAG.IAOOLHKJEIM(IOJPEFJHEJM);
	}

	private void DDLNPFMGPFJ(Collider IEELGIJIDAL, bool FPHBDIAKPAP)
	{
		if (HJAOKJBFILE(IEELGIJIDAL, out var NMHIDLMLBHE))
		{
			NMHIDLMLBHE.OnTriggerExit(FPHBDIAKPAP);
		}
	}

	public void Update()
	{
		foreach (KeyValuePair<long, DJMEPKHBNEJ> item in HMDMMLGAKGL)
		{
			item.Value.Update();
		}
		foreach (KeyValuePair<GameObject, EMIMGNDHDDB> item2 in IOPBGCIOAAH)
		{
			item2.Value.Update();
		}
	}
}
