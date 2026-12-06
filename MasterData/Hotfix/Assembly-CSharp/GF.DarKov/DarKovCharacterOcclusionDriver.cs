using System.Collections.Generic;
using DarkSpace;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GF.DarKov;

[DisallowMultipleComponent]
[RequireComponent(typeof(DuckControlTest))]
public sealed class DarKovCharacterOcclusionDriver : MonoBehaviour
{
	private sealed class KMIOJHCCEHP
	{
		public DarKovSceneOcclusionCulling PEJNLIBHBFJ;

		public readonly List<BoxCollider> IKMMIINHKJK = new List<BoxCollider>();

		public bool AHFKBCLPINB;
	}

	private struct HEIEGAGKNAK
	{
		public BoxCollider KILFPECINGN;

		public bool DOPNDNCHIAB;
	}

	private const string CBBMGHEJDJK = "DarKovCharacterOcclusionDriver";

	[Header("检测")]
	[SerializeField]
	private DuckControlTest DuckControlTest;

	[SerializeField]
	private float detectionHeightOffset = 0.5f;

	[SerializeField]
	private bool includeInactiveOcclusions = true;

	[SerializeField]
	private bool disableAreaColliders = true;

	[SerializeField]
	[Header("Dither Fade")]
	private Camera gameplayCamera;

	[SerializeField]
	private bool initializeDitherFadeManager = true;

	[SerializeField]
	private bool disposeDitherFadeManagerOnDestroy = true;

	private readonly List<KMIOJHCCEHP> NEKKIPPOBPN = new List<KMIOJHCCEHP>();

	private readonly List<DarKovSceneOcclusionCulling> HLKBMCIPKMJ = new List<DarKovSceneOcclusionCulling>();

	private readonly List<HEIEGAGKNAK> BCLJFLHHEAD = new List<HEIEGAGKNAK>();

	private bool ACMJJOMIDMF;

	private bool OKFDBKFLLLA;

	private Camera JEDMEKKKDEN;

	private Camera CNJFOCEEMLB;

	private static bool ABMOILKHFFE(IReadOnlyList<BoxCollider> IKMMIINHKJK, Vector3 NMKNAJPAIIM)
	{
		for (int i = 0; i < IKMMIINHKJK.Count; i++)
		{
			BoxCollider boxCollider = IKMMIINHKJK.get_Item(i);
			if (!(boxCollider == null))
			{
				Vector3 vector = boxCollider.transform.worldToLocalMatrix.MultiplyPoint3x4(NMKNAJPAIIM) - boxCollider.center;
				Vector3 vector2 = boxCollider.size * 0.5f;
				if (Mathf.Abs(vector.x) <= vector2.x && Mathf.Abs(vector.y) <= vector2.y && Mathf.Abs(vector.z) <= vector2.z)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void PCLBNAFNFMK()
	{
		for (int i = 0; i < BCLJFLHHEAD.Count; i++)
		{
			HEIEGAGKNAK hEIEGAGKNAK = BCLJFLHHEAD.get_Item(i);
			if (hEIEGAGKNAK.KILFPECINGN != null)
			{
				hEIEGAGKNAK.KILFPECINGN.enabled = hEIEGAGKNAK.DOPNDNCHIAB;
			}
		}
		BCLJFLHHEAD.Clear();
	}

	private bool JLCDPBNMKEK(BoxCollider PEOMDIHIEGP)
	{
		for (int i = 0; i < BCLJFLHHEAD.Count; i++)
		{
			if (BCLJFLHHEAD.get_Item(i).KILFPECINGN == PEOMDIHIEGP)
			{
				return true;
			}
		}
		return false;
	}

	private void GMDGJPMMKHG(DarKovSceneOcclusionCulling PEJNLIBHBFJ, List<BoxCollider> PLDNADKNAIA)
	{
		PLDNADKNAIA.Clear();
		PEJNLIBHBFJ.MCAIMGLIMBJ();
		IReadOnlyList<BoxCollider> readOnlyList = PEJNLIBHBFJ.JAABINEEHBK;
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			BoxCollider boxCollider = readOnlyList.get_Item(i);
			if (boxCollider != null && !PLDNADKNAIA.Contains(boxCollider))
			{
				PLDNADKNAIA.Add(boxCollider);
			}
		}
	}

	private void JMKLNJNEEAG()
	{
		HLKBMCIPKMJ.Clear();
		for (int i = 0; i < SceneManager.sceneCount; i++)
		{
			Scene sceneAt = SceneManager.GetSceneAt(i);
			if (!sceneAt.isLoaded)
			{
				continue;
			}
			GameObject[] rootGameObjects = sceneAt.GetRootGameObjects();
			for (int j = 0; j < rootGameObjects.Length; j++)
			{
				List<DarKovSceneOcclusionCulling> list = new List<DarKovSceneOcclusionCulling>();
				rootGameObjects[j].GetComponentsInChildren(includeInactiveOcclusions, list);
				for (int k = 0; k < list.Count; k++)
				{
					DarKovSceneOcclusionCulling darKovSceneOcclusionCulling = list.get_Item(k);
					if (darKovSceneOcclusionCulling != null && !HLKBMCIPKMJ.Contains(darKovSceneOcclusionCulling))
					{
						HLKBMCIPKMJ.Add(darKovSceneOcclusionCulling);
					}
				}
			}
		}
	}

	private void LateUpdate()
	{
		FLDGKOCHJNP();
		if (DuckControlTest == null)
		{
			DGHMNAJGPML();
			return;
		}
		Vector3 nMKNAJPAIIM = DuckControlTest.transform.position + Vector3.up * detectionHeightOffset;
		for (int num = NEKKIPPOBPN.Count - 1; num >= 0; num--)
		{
			KMIOJHCCEHP kMIOJHCCEHP = NEKKIPPOBPN.get_Item(num);
			if (kMIOJHCCEHP.PEJNLIBHBFJ == null)
			{
				NEKKIPPOBPN.RemoveAt(num);
			}
			else
			{
				bool flag = kMIOJHCCEHP.PEJNLIBHBFJ.isActiveAndEnabled && ABMOILKHFFE(kMIOJHCCEHP.PEJNLIBHBFJ.JAABINEEHBK, nMKNAJPAIIM);
				if (flag != kMIOJHCCEHP.AHFKBCLPINB || flag != kMIOJHCCEHP.PEJNLIBHBFJ.DNDOBEEJKNA)
				{
					kMIOJHCCEHP.AHFKBCLPINB = flag;
					if (flag)
					{
						kMIOJHCCEHP.PEJNLIBHBFJ.GDFIIIIBNKO();
					}
					else
					{
						kMIOJHCCEHP.PEJNLIBHBFJ.FAHBAIGEDHJ();
					}
				}
			}
		}
	}

	private void IBCJKLKEDGF(List<BoxCollider> IKMMIINHKJK)
	{
		if (!disableAreaColliders)
		{
			return;
		}
		for (int i = 0; i < IKMMIINHKJK.Count; i++)
		{
			BoxCollider boxCollider = IKMMIINHKJK.get_Item(i);
			if (!(boxCollider == null) && !JLCDPBNMKEK(boxCollider))
			{
				BCLJFLHHEAD.Add(new HEIEGAGKNAK
				{
					KILFPECINGN = boxCollider,
					DOPNDNCHIAB = boxCollider.enabled
				});
				boxCollider.enabled = false;
			}
		}
	}

	private void OnDisable()
	{
		SceneManager.sceneLoaded -= CKFNHCLHGPO;
		DGHMNAJGPML();
		PCLBNAFNFMK();
		CIOPKKFIKOI();
	}

	private void FLDGKOCHJNP()
	{
		Camera camera = ((gameplayCamera != null) ? gameplayCamera : Camera.main);
		if (camera == null)
		{
			CIOPKKFIKOI();
			return;
		}
		if (!OKFDBKFLLLA)
		{
			CNJFOCEEMLB = AEPBCEIOEAI.EIAFEBKMFFJ;
			OKFDBKFLLLA = true;
		}
		JEDMEKKKDEN = camera;
		AEPBCEIOEAI.BHNNKCGGBLK(camera);
		DFBFPIPEODI.IMEHFOJFKKB?.EAAOGEBCGMN(camera);
	}

	private void OnDestroy()
	{
		if (ACMJJOMIDMF && disposeDitherFadeManagerOnDestroy && DFBFPIPEODI.IIIIEDEGGIB)
		{
			DFBFPIPEODI.IMEHFOJFKKB.MFDOJCKKBOK(DOPNDNCHIAB: false, "DarKovCharacterOcclusionDriver");
			DFBFPIPEODI.FKBEHNIDJED("DarKovCharacterOcclusionDriver");
			ACMJJOMIDMF = false;
		}
	}

	private void CKFNHCLHGPO(Scene NKLOIHCAJOG, LoadSceneMode GDOKHMHOCKH)
	{
		HJAILMBKLNO();
	}

	private void Awake()
	{
		if (DuckControlTest == null)
		{
			DuckControlTest = GetComponent<DuckControlTest>();
		}
	}

	private void NLNFBGCBPOD()
	{
		if (!initializeDitherFadeManager)
		{
			return;
		}
		if (DFBFPIPEODI.IIIIEDEGGIB)
		{
			DFBFPIPEODI.IMEHFOJFKKB.MFDOJCKKBOK(DOPNDNCHIAB: true, "DarKovCharacterOcclusionDriver");
			DFBFPIPEODI.IMEHFOJFKKB.EBBEFOFELCI(gameObject.scene);
			return;
		}
		int num = LayerMask.NameToLayer("TransparentEnvironment");
		if (num < 0)
		{
			Debug.LogError("[DarKovCharacterOcclusionDriver] Missing TransparentEnvironment layer.", this);
			return;
		}
		int num2 = LayerMask.NameToLayer("TinyObjectsCulling");
		int num3 = 1 << num;
		if (num2 >= 0)
		{
			num3 |= 1 << num2;
		}
		AEPBCEIOEAI.KGMHJINBNED();
		DFBFPIPEODI.NPDMGKJOMDO(new DFBFPIPEODI.GGCJKDIOJPN
		{
			GFDENMIGMOJ = num3,
			OMLALAAODEJ = num2,
			MEMNBOEEDNJ = num,
			JKMAGDFHKPD = true,
			AJALBADPAKG = "DarKovCharacterOcclusionDriver"
		}, CMLPPHMFEGD: false);
		ACMJJOMIDMF = DFBFPIPEODI.IIIIEDEGGIB;
		DFBFPIPEODI.IMEHFOJFKKB?.EBBEFOFELCI(gameObject.scene);
	}

	private void OnEnable()
	{
		FLDGKOCHJNP();
		NLNFBGCBPOD();
		HJAILMBKLNO();
		SceneManager.sceneLoaded += CKFNHCLHGPO;
	}

	private void Reset()
	{
		DuckControlTest = GetComponent<DuckControlTest>();
	}

	public void HJAILMBKLNO()
	{
		DGHMNAJGPML();
		PCLBNAFNFMK();
		JMKLNJNEEAG();
		for (int i = 0; i < HLKBMCIPKMJ.Count; i++)
		{
			DarKovSceneOcclusionCulling darKovSceneOcclusionCulling = HLKBMCIPKMJ.get_Item(i);
			DarKovOverallDitherFade darKovOverallDitherFade = darKovSceneOcclusionCulling.GNCGGKLLICA();
			if (darKovOverallDitherFade == null)
			{
				Debug.LogWarning("[DarKovCharacterOcclusionDriver] No DarKovOverallDitherFade target found for " + darKovSceneOcclusionCulling.name + ".", darKovSceneOcclusionCulling);
			}
			KMIOJHCCEHP kMIOJHCCEHP = new KMIOJHCCEHP
			{
				PEJNLIBHBFJ = darKovSceneOcclusionCulling
			};
			GMDGJPMMKHG(darKovSceneOcclusionCulling, kMIOJHCCEHP.IKMMIINHKJK);
			if (kMIOJHCCEHP.IKMMIINHKJK.Count == 0)
			{
				Debug.LogWarning("[DarKovCharacterOcclusionDriver] No BoxCollider found on " + darKovSceneOcclusionCulling.name + ".", darKovSceneOcclusionCulling);
				continue;
			}
			if (darKovOverallDitherFade != null)
			{
				MONBGCLAHGL(darKovOverallDitherFade);
			}
			IBCJKLKEDGF(kMIOJHCCEHP.IKMMIINHKJK);
			NEKKIPPOBPN.Add(kMIOJHCCEHP);
		}
	}

	private void DGHMNAJGPML()
	{
		for (int i = 0; i < NEKKIPPOBPN.Count; i++)
		{
			if (NEKKIPPOBPN.get_Item(i).PEJNLIBHBFJ != null && NEKKIPPOBPN.get_Item(i).AHFKBCLPINB)
			{
				NEKKIPPOBPN.get_Item(i).PEJNLIBHBFJ.FAHBAIGEDHJ();
			}
		}
		NEKKIPPOBPN.Clear();
	}

	private void MONBGCLAHGL(DarKovOverallDitherFade FFOLJLKGMIB)
	{
		if (FFOLJLKGMIB.KOGDDPLFAPL.Count == 0)
		{
			FFOLJLKGMIB.CFILFAFFKMO();
		}
		if (DFBFPIPEODI.IIIIEDEGGIB)
		{
			DFBFPIPEODI.IMEHFOJFKKB.CPFAPCLPELN(FFOLJLKGMIB.KOGDDPLFAPL);
			FFOLJLKGMIB.IOCCFPHNMLN();
		}
	}

	private void CIOPKKFIKOI()
	{
		if (OKFDBKFLLLA)
		{
			if (AEPBCEIOEAI.EIAFEBKMFFJ == JEDMEKKKDEN)
			{
				AEPBCEIOEAI.BHNNKCGGBLK(CNJFOCEEMLB);
				DFBFPIPEODI.IMEHFOJFKKB?.EAAOGEBCGMN(CNJFOCEEMLB);
			}
			OKFDBKFLLLA = false;
			JEDMEKKKDEN = null;
			CNJFOCEEMLB = null;
		}
	}
}
