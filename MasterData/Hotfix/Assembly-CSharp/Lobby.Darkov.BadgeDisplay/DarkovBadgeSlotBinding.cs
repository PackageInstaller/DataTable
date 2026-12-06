using CommonFrameWork;
using Lobby.World;
using UnityEngine;

namespace Lobby.Darkov.BadgeDisplay;

[DisallowMultipleComponent]
public sealed class DarkovBadgeSlotBinding : MonoBehaviour
{
	private uint CBJNDIILHBB;

	private uint GLIJFPOLCGK;

	private GameObject POEDLAJBCBL;

	private LobbyOutlineEffectController.HDJEOFMOAME DIBFHPJAPJM;

	private Collider JHCGBAMFKJP;

	private BoxCollider GJPDBLONHAN;

	private JACOKDCNGBO PGICJMCBGPE;

	private bool FMKKAKOOKNN;

	private bool PBOKMEIDMBE;

	public uint DCPIPPLDOFG => CBJNDIILHBB;

	public Transform HINGBOIDAMA => transform;

	public GameObject OPOJFBGPFHI => POEDLAJBCBL;

	public Collider JKCANDGHPGP => JHCGBAMFKJP;

	public Collider GEKBBEJJKGN => GJPDBLONHAN;

	public void DLIPLDLNNPG(uint KOKKEMABOMA)
	{
		if (GLIJFPOLCGK == KOKKEMABOMA && (KOKKEMABOMA == 0 || POEDLAJBCBL != null))
		{
			DLPNNGDNBNA();
			KMHGJEGINMI();
			return;
		}
		EKDHDIDNPCD();
		if (POEDLAJBCBL != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(POEDLAJBCBL);
		}
		GLIJFPOLCGK = KOKKEMABOMA;
		if (KOKKEMABOMA == 0)
		{
			POEDLAJBCBL = null;
			DLPNNGDNBNA();
			KMHGJEGINMI();
			return;
		}
		KCECAPEFGIJ dataById = LKPKEOCIFAI.FPEAHFMGDOC.GetDataById(KOKKEMABOMA);
		if (dataById == null)
		{
			KMHGJEGINMI();
			return;
		}
		POEDLAJBCBL = Singleton<JIHMNDGPNMF>.Instance.DHEMOHEABAG(dataById.HHGDHMBOPGH);
		if (POEDLAJBCBL == null)
		{
			KMHGJEGINMI();
			return;
		}
		OCPKOJOMJJE.IBHLNCGFODE(POEDLAJBCBL, KBEBLHEANKM.HFBHJCMDEBI, DEGIKJNDPNE: true);
		Collider[] componentsInChildren = POEDLAJBCBL.GetComponentsInChildren<Collider>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].enabled = false;
		}
		POEDLAJBCBL.transform.SetParent(transform, worldPositionStays: false);
		POEDLAJBCBL.transform.localPosition = Vector3.zero;
		POEDLAJBCBL.transform.localRotation = Quaternion.identity;
		POEDLAJBCBL.transform.localScale = Vector3.one;
		POEDLAJBCBL.SetActive(value: true);
		DLPNNGDNBNA();
		KMHGJEGINMI();
	}

	public void CDMFBMOHKDM(bool PBKIFHNHAEO, bool CFACBHFGIJJ)
	{
		PGICJMCBGPE.DNIOJKPPCDI(PBKIFHNHAEO & CFACBHFGIJJ);
	}

	public void CFHMEDLOEGO(bool KGLHBNLBMMA)
	{
		FMKKAKOOKNN = KGLHBNLBMMA;
		PGICJMCBGPE.DNIOJKPPCDI(CJKGLABBHBE: false);
		DLPNNGDNBNA();
		KMHGJEGINMI();
	}

	public void NPDMGKJOMDO(uint IHCHOJFOAAJ)
	{
		CBJNDIILHBB = IHCHOJFOAAJ;
	}

	private void DLPNNGDNBNA()
	{
		bool flag = POEDLAJBCBL != null && POEDLAJBCBL.activeSelf;
		PGICJMCBGPE.FCHGPGONDMM(FMKKAKOOKNN && !flag);
	}

	public void IKFLJMHFNIH(GameObject JOKHGFMKLHL, BoxCollider DGLBHPNJJFF)
	{
		if (PGICJMCBGPE == null)
		{
			GameObject gameObject = Object.Instantiate(JOKHGFMKLHL, DGLBHPNJJFF.transform, worldPositionStays: false);
			Vector3 localPosition = DGLBHPNJJFF.transform.InverseTransformPoint(transform.position);
			localPosition.z = DGLBHPNJJFF.center.z + DGLBHPNJJFF.size.z * 0.5f;
			gameObject.transform.localPosition = localPosition;
			JHCGBAMFKJP = gameObject.GetComponentInChildren<Collider>(includeInactive: true);
			if (JHCGBAMFKJP == null)
			{
				BoxCollider boxCollider = gameObject.AddComponent<BoxCollider>();
				boxCollider.size = new Vector3(0.15f, 0.15f, 0.02f);
				JHCGBAMFKJP = boxCollider;
			}
			JHCGBAMFKJP.gameObject.layer = LayerMask.NameToLayer("Cover");
			JHCGBAMFKJP.enabled = false;
			GJPDBLONHAN = base.gameObject.AddComponent<BoxCollider>();
			GJPDBLONHAN.center = new Vector3(0f, 0f, 0.0025f);
			GJPDBLONHAN.size = new Vector3(0.045f, 0.045f, 0.005f);
			GJPDBLONHAN.enabled = false;
			base.gameObject.layer = LayerMask.NameToLayer("Cover");
			PGICJMCBGPE = new JACOKDCNGBO(gameObject.transform);
			PGICJMCBGPE.FCHGPGONDMM(KGLHBNLBMMA: false);
		}
	}

	private void KMHGJEGINMI()
	{
		bool flag = POEDLAJBCBL != null && POEDLAJBCBL.activeSelf;
		GJPDBLONHAN.enabled = FMKKAKOOKNN & flag;
		JHCGBAMFKJP.enabled = FMKKAKOOKNN && PBOKMEIDMBE;
	}

	public void DNIOJKPPCDI(bool CJKGLABBHBE)
	{
		if (CJKGLABBHBE)
		{
			PGICJMCBGPE.FCHGPGONDMM(KGLHBNLBMMA: true);
		}
		PGICJMCBGPE.DNIOJKPPCDI(CJKGLABBHBE);
		if (!CJKGLABBHBE)
		{
			DLPNNGDNBNA();
		}
	}

	public bool PMHNADPCLIN(out string PGJKIKKCAPJ)
	{
		if (CBJNDIILHBB == 0)
		{
			PGJKIKKCAPJ = "Slot " + name + " has an empty slot id.";
			return false;
		}
		if (JHCGBAMFKJP == null)
		{
			PGJKIKKCAPJ = $"Badge selector under slot {CBJNDIILHBB} is missing Collider.";
			return false;
		}
		PGJKIKKCAPJ = null;
		return true;
	}

	private void LateUpdate()
	{
		if (PGICJMCBGPE != null)
		{
			Camera camera = MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.CameraMgr?.IDIFDAKBCOE;
			PGICJMCBGPE.MEEDMDMIPFM.rotation = ((camera != null) ? camera.transform.rotation : transform.rotation);
		}
	}

	private void EKDHDIDNPCD()
	{
		DIBFHPJAPJM?.OFCHJEBIIKP();
		DIBFHPJAPJM = null;
	}

	public void FCFANABFKOH(bool KGLHBNLBMMA)
	{
		if (!KGLHBNLBMMA)
		{
			EKDHDIDNPCD();
		}
		if (POEDLAJBCBL != null)
		{
			POEDLAJBCBL.SetActive(KGLHBNLBMMA);
		}
		DLPNNGDNBNA();
		KMHGJEGINMI();
	}

	private void OnDestroy()
	{
		EKDHDIDNPCD();
		if (POEDLAJBCBL != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(POEDLAJBCBL);
		}
	}

	public void EEGBGOHJHHB(bool DOPNDNCHIAB)
	{
		PBOKMEIDMBE = DOPNDNCHIAB;
		KMHGJEGINMI();
	}

	public void IFOJEBBCDIM(LobbyOutlineEffectController PECHCGIGDGI)
	{
		EKDHDIDNPCD();
		if (PECHCGIGDGI != null && POEDLAJBCBL != null)
		{
			DIBFHPJAPJM = PECHCGIGDGI.INLIIPKOMLN(LobbyOutlineEffectController.HIDFBKMHOLG.Scan, POEDLAJBCBL.transform);
		}
	}

	public DarkovBadgeSlotBinding()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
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
