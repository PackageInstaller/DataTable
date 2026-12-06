using System.Text;
using Cinemachine;
using GF.DarKov;
using UnityEngine;

internal sealed class FADFKMOAJAG
{
	private readonly StringBuilder FIMGJFKPPOO = new StringBuilder(128);

	private GameObject IGAHMOGJDHJ;

	private CinemachineVirtualCamera HIMMNANLLNP;

	private Transform BCJOCFGJIIN;

	private Transform KJHHCGJLKKA;

	private Vector3 ICMFBPPPCLK;

	private Vector3 NOKKGPADENC;

	private Quaternion DCJKBPCJHNE = Quaternion.identity;

	private ALMAEPFPMNA CCAHDMJKLIO;

	private NIMGAKAGLBC BHDEHJKGHLH;

	private Vector3 LIFEOFFPOHK;

	private Transform BBKFIEFNCCB;

	private float DCDOJKCHEIA;

	private float IAKOJOKBDMB;

	private bool JOBNFBJPGFK;

	public bool JMPMDLNJKKJ
	{
		get
		{
			if (IGAHMOGJDHJ != null)
			{
				return !JOBNFBJPGFK;
			}
			return false;
		}
	}

	public bool HMODLKIMCFE => IGAHMOGJDHJ == null;

	public CinemachineVirtualCamera BDBNOABOLEK => HIMMNANLLNP;

	public Vector3 BNCPPBLJPDE
	{
		get
		{
			if (CCAHDMJKLIO != ALMAEPFPMNA.Free)
			{
				return LIFEOFFPOHK;
			}
			return NOKKGPADENC;
		}
	}

	public float BJJCMMIKCGG
	{
		get
		{
			if (!(HIMMNANLLNP != null))
			{
				return KBDCDBHBCLF();
			}
			return HIMMNANLLNP.m_Lens.FieldOfView;
		}
	}

	private void CMFFJJCDHPH()
	{
		JOBNFBJPGFK = false;
		IAKOJOKBDMB = 0f;
		if (!(IGAHMOGJDHJ == null))
		{
			GameObject iGAHMOGJDHJ = IGAHMOGJDHJ;
			IGAHMOGJDHJ = null;
			HIMMNANLLNP = null;
			iGAHMOGJDHJ.SetActive(value: false);
			Object.Destroy(iGAHMOGJDHJ);
		}
	}

	public void OKLKJLAPMGP(float MDIJHOFAPFM)
	{
		if (IGAHMOGJDHJ == null)
		{
			return;
		}
		if (!JOBNFBJPGFK)
		{
			if (BCJOCFGJIIN != null || KJHHCGJLKKA != null || BBKFIEFNCCB != null)
			{
				FPLMPKGLEGL();
			}
			return;
		}
		IAKOJOKBDMB -= MDIJHOFAPFM;
		if (!(IAKOJOKBDMB > 0f))
		{
			CMFFJJCDHPH();
		}
	}

	private void AIBLCDDCHNH()
	{
		ICMFBPPPCLK = ((BCJOCFGJIIN != null) ? (NOKKGPADENC - BCJOCFGJIIN.position) : Vector3.zero);
	}

	public void LOIIOBLCEGL(Vector3 FACMABGMPMI, Transform PAHPBBBPIBC)
	{
		JOBNFBJPGFK = false;
		IAKOJOKBDMB = 0f;
		CCAHDMJKLIO = ALMAEPFPMNA.Focus;
		LIFEOFFPOHK = FACMABGMPMI;
		BBKFIEFNCCB = PAHPBBBPIBC;
		BCJOCFGJIIN = null;
		KJHHCGJLKKA = null;
		ICMFBPPPCLK = Vector3.zero;
		MDNKFPLIBDB();
		NFIOAAOEHHD();
		KDAAAPDPNBH();
		FPLMPKGLEGL();
		HFLLFKLFMJK();
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Story);
	}

	public void BLABHFLGDMK(Vector3 OPADFCOKLIM, Quaternion LLKOLAIIBDB)
	{
		CCAHDMJKLIO = ALMAEPFPMNA.Free;
		BBKFIEFNCCB = null;
		NOKKGPADENC = OPADFCOKLIM;
		DCJKBPCJHNE = LLKOLAIIBDB;
		AIBLCDDCHNH();
		FPLMPKGLEGL();
	}

	private void KDAAAPDPNBH()
	{
		if (!(HIMMNANLLNP == null))
		{
			HIMMNANLLNP.m_Lens.FieldOfView = KBDCDBHBCLF();
		}
	}

	public void OOAKAOGIKNM()
	{
		if (!(IGAHMOGJDHJ == null))
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Story);
			LNFFJAEMNND();
		}
	}

	private void HFLLFKLFMJK()
	{
		if (HIMMNANLLNP == null)
		{
			return;
		}
		int num = 0;
		CinemachineCore instance = CinemachineCore.Instance;
		if (instance != null)
		{
			int virtualCameraCount = instance.VirtualCameraCount;
			for (int i = 0; i < virtualCameraCount; i++)
			{
				CinemachineVirtualCameraBase virtualCamera = instance.GetVirtualCamera(i);
				if (!(virtualCamera == null) && (object)virtualCamera != HIMMNANLLNP && virtualCamera.Priority > num)
				{
					num = virtualCamera.Priority;
				}
			}
		}
		HIMMNANLLNP.Priority = num + 60;
	}

	public void GCOIBHGFMOC(float GDKBLIHMPAO)
	{
		if (!(IGAHMOGJDHJ == null) && !JOBNFBJPGFK)
		{
			JOBNFBJPGFK = true;
			if (IGAHMOGJDHJ.activeSelf)
			{
				IGAHMOGJDHJ.SetActive(value: false);
			}
			float num = ((GDKBLIHMPAO > 0f) ? GDKBLIHMPAO : 0.5f);
			IAKOJOKBDMB = num + 0.15f;
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Story);
		}
	}

	public void NFOIIMBNDPP(float LNCKHOIOCCK)
	{
		DCDOJKCHEIA = LNCKHOIOCCK;
		KDAAAPDPNBH();
	}

	private void NFIOAAOEHHD()
	{
		if (!(HIMMNANLLNP == null))
		{
			HIMMNANLLNP.Follow = BCJOCFGJIIN;
			HIMMNANLLNP.LookAt = KJHHCGJLKKA;
		}
	}

	public void KGCFLHBIACL(Vector3 FACMABGMPMI)
	{
		CCAHDMJKLIO = ALMAEPFPMNA.Focus;
		LIFEOFFPOHK = FACMABGMPMI;
		BBKFIEFNCCB = null;
		if (BCJOCFGJIIN != null || KJHHCGJLKKA != null)
		{
			BCJOCFGJIIN = null;
			KJHHCGJLKKA = null;
			NFIOAAOEHHD();
		}
		FPLMPKGLEGL();
	}

	public void MLCBIPNBJLE(Transform PAHPBBBPIBC, Transform IKDGCJIKAHK)
	{
		BCJOCFGJIIN = PAHPBBBPIBC;
		KJHHCGJLKKA = IKDGCJIKAHK;
		NFIOAAOEHHD();
		AIBLCDDCHNH();
		FPLMPKGLEGL();
	}

	public void LNFFJAEMNND()
	{
		CMFFJJCDHPH();
		BCJOCFGJIIN = null;
		KJHHCGJLKKA = null;
		BBKFIEFNCCB = null;
		ICMFBPPPCLK = Vector3.zero;
		CCAHDMJKLIO = ALMAEPFPMNA.Free;
		DCDOJKCHEIA = 0f;
	}

	private void MDNKFPLIBDB()
	{
		if (IGAHMOGJDHJ != null)
		{
			if (!IGAHMOGJDHJ.activeSelf)
			{
				FPLMPKGLEGL();
				IGAHMOGJDHJ.SetActive(value: true);
			}
			return;
		}
		BHDEHJKGHLH = NIMGAKAGLBC.FMGMCEJGNEJ(NKKIJGDCLGA.NKAPEHMHMDB);
		IGAHMOGJDHJ = new GameObject("DarKovCutsceneCameraRig");
		DarKovGameRoot ins = DarKovGameRoot.Ins;
		if (ins != null && ins.CutSceneRoot != null)
		{
			IGAHMOGJDHJ.transform.SetParent(ins.CutSceneRoot.transform, worldPositionStays: false);
		}
		FPLMPKGLEGL();
		HIMMNANLLNP = IGAHMOGJDHJ.AddComponent<CinemachineVirtualCamera>();
		KDAAAPDPNBH();
		NFIOAAOEHHD();
	}

	private void FPLMPKGLEGL()
	{
		if (IGAHMOGJDHJ == null)
		{
			return;
		}
		if (CCAHDMJKLIO != ALMAEPFPMNA.Free)
		{
			if (BBKFIEFNCCB != null)
			{
				LIFEOFFPOHK = BBKFIEFNCCB.position;
			}
			BHDEHJKGHLH.COAJIAIFHLN(LIFEOFFPOHK, 48f, 17f, 45f, out var OPADFCOKLIM, out var LLKOLAIIBDB);
			IGAHMOGJDHJ.transform.SetPositionAndRotation(OPADFCOKLIM, LLKOLAIIBDB);
			return;
		}
		Vector3 vector = ((BCJOCFGJIIN != null) ? (BCJOCFGJIIN.position + ICMFBPPPCLK) : NOKKGPADENC);
		Quaternion rotation = DCJKBPCJHNE;
		if (KJHHCGJLKKA != null)
		{
			Vector3 forward = KJHHCGJLKKA.position - vector;
			if (forward.sqrMagnitude > Mathf.Epsilon)
			{
				rotation = Quaternion.LookRotation(forward, Vector3.up);
			}
		}
		IGAHMOGJDHJ.transform.SetPositionAndRotation(vector, rotation);
	}

	public string KBDOGMLBANG()
	{
		FIMGJFKPPOO.Clear();
		FIMGJFKPPOO.Append("active=").Append(JMPMDLNJKKJ);
		FIMGJFKPPOO.Append(" releasing=").Append(JOBNFBJPGFK);
		FIMGJFKPPOO.Append(" recycleIn=").Append(IAKOJOKBDMB.ToString("F2"));
		FIMGJFKPPOO.Append(" priority=").Append((HIMMNANLLNP != null) ? HIMMNANLLNP.Priority : 0);
		FIMGJFKPPOO.Append(" mode=").Append(CCAHDMJKLIO);
		FIMGJFKPPOO.Append(" fov=").Append(BJJCMMIKCGG.ToString("F1"));
		if (CCAHDMJKLIO != ALMAEPFPMNA.Free)
		{
			FIMGJFKPPOO.Append(" focus=").Append(LIFEOFFPOHK.x.ToString("F1"));
			FIMGJFKPPOO.Append(',').Append(LIFEOFFPOHK.y.ToString("F1"));
			FIMGJFKPPOO.Append(',').Append(LIFEOFFPOHK.z.ToString("F1"));
			FIMGJFKPPOO.Append(" focusTarget=").Append((BBKFIEFNCCB != null) ? BBKFIEFNCCB.name : "-");
		}
		FIMGJFKPPOO.Append(" follow=").Append((BCJOCFGJIIN != null) ? BCJOCFGJIIN.name : "-");
		FIMGJFKPPOO.Append(" lookAt=").Append((KJHHCGJLKKA != null) ? KJHHCGJLKKA.name : "-");
		if (IGAHMOGJDHJ != null)
		{
			Vector3 position = IGAHMOGJDHJ.transform.position;
			FIMGJFKPPOO.Append(" pos=").Append(position.x.ToString("F1"));
			FIMGJFKPPOO.Append(',').Append(position.y.ToString("F1"));
			FIMGJFKPPOO.Append(',').Append(position.z.ToString("F1"));
		}
		return FIMGJFKPPOO.ToString();
	}

	public void KIOMHMGBHLJ(Vector3 OPADFCOKLIM, Quaternion LLKOLAIIBDB)
	{
		JOBNFBJPGFK = false;
		IAKOJOKBDMB = 0f;
		CCAHDMJKLIO = ALMAEPFPMNA.Free;
		BBKFIEFNCCB = null;
		NOKKGPADENC = OPADFCOKLIM;
		DCJKBPCJHNE = LLKOLAIIBDB;
		AIBLCDDCHNH();
		MDNKFPLIBDB();
		KDAAAPDPNBH();
		FPLMPKGLEGL();
		HFLLFKLFMJK();
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Story);
	}

	private float KBDCDBHBCLF()
	{
		if (DCDOJKCHEIA > 0f)
		{
			return DCDOJKCHEIA;
		}
		if (CCAHDMJKLIO == ALMAEPFPMNA.Free)
		{
			return 40f;
		}
		if (!BHDEHJKGHLH.JENNNLEINPI)
		{
			return 33f;
		}
		return BHDEHJKGHLH.DAMPHEOKIEN;
	}
}
