using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

[ExecuteInEditMode]
public class DarkZoneGridManager : MonoSn<DarkZoneGridManager>
{
	private float KADDJIMNEPN;

	private float LGPCNIDIFGL;

	public int[][] mapData;

	public float MapTileSize = 1f;

	[Header("房间以外的格子颜色")]
	public Color RoomOuterColor;

	private GUIStyle DPDJOIDLADE = new GUIStyle();

	private Func<Vector3Int, Vector3> HOCCFBEKALA;

	private List<Vector3> ALDHDGEDGEA = new List<Vector3>();

	private List<Vector3> MNCKPMHDMFN = new List<Vector3>();

	private List<string> AEJNEJEDBLJ = new List<string>();

	public void ELHKAJGPOPB(List<Vector3> FOHHIDGEGDH, List<Vector3> GFPHFHAHLKM, List<string> LCKOCMFAHDN)
	{
		ALDHDGEDGEA = FOHHIDGEGDH;
		MNCKPMHDMFN = GFPHFHAHLKM;
		AEJNEJEDBLJ = LCKOCMFAHDN;
	}

	public void EMAJPNEADIM(float FGCMPAFPBJP, float KLCPEBDGJAM)
	{
		KADDJIMNEPN = FGCMPAFPBJP;
		LGPCNIDIFGL = KLCPEBDGJAM;
		GetComponent<BoxCollider>().size = new Vector3(KADDJIMNEPN, 0.1f, LGPCNIDIFGL);
	}

	public bool PGCFBIKKDDL(Camera IGDNDKGPKKB, Vector3 IKHLMFFFDNL, float PPIOGCLHFFA, int OBBICPDEHIK, out RaycastHit PFMMHOHNIAA)
	{
		if (IGDNDKGPKKB == null)
		{
			PFMMHOHNIAA = default;
			return false;
		}
		return Physics.Raycast(IGDNDKGPKKB.ScreenPointToRay(IKHLMFFFDNL), out PFMMHOHNIAA, PPIOGCLHFFA, OBBICPDEHIK);
	}

	public void KODOLKEKNHL(Func<Vector3Int, Vector3> GLOMABFJPLO)
	{
		HOCCFBEKALA = GLOMABFJPLO;
	}

	public void IOHAAJNLMNN(int[][] DLMOEBDNHJC)
	{
		mapData = DLMOEBDNHJC;
	}

	public Vector3 FIGPIOGNICE(Event ILCDDLDDHCM, Camera NBKOHMKKJII)
	{
		Vector3 iKHLMFFFDNL = ILCDDLDDHCM.mousePosition;
		iKHLMFFFDNL.y = (float)NBKOHMKKJII.pixelHeight - iKHLMFFFDNL.y;
		if (PGCFBIKKDDL(NBKOHMKKJII, iKHLMFFFDNL, 5000f, KBEBLHEANKM.NMPBJOEJFHN(), out var PFMMHOHNIAA))
		{
			return PFMMHOHNIAA.point;
		}
		return Vector3.zero;
	}

	public void GANGLKIIGBO(Vector3 HIBJHKBGELE)
	{
		transform.position = HIBJHKBGELE;
		BoxCollider boxCollider = GetComponent<BoxCollider>();
		if (boxCollider == null)
		{
			boxCollider = gameObject.AddComponent<BoxCollider>();
		}
		boxCollider.center = new Vector3(0f, -0.1f, 0f);
	}

	public new void MHEEICBDOEE()
	{
		KADDJIMNEPN = 0f;
		LGPCNIDIFGL = 0f;
		mapData = null;
		MapTileSize = 0f;
	}

	private void Start()
	{
		RoomOuterColor = new Color(1f, 0f, 0f, 0.2f);
	}

	public void DDJBBHNHALK(float FAGNHPALAEN)
	{
		MapTileSize = FAGNHPALAEN;
	}

	public bool BKOOEELFODE(Vector3 HIBJHKBGELE)
	{
		float num = transform.position.x + KADDJIMNEPN / 2f;
		float num2 = transform.position.x - KADDJIMNEPN / 2f;
		float num3 = transform.position.z + LGPCNIDIFGL / 2f;
		float num4 = transform.position.z - LGPCNIDIFGL / 2f;
		if (HIBJHKBGELE.x < num && HIBJHKBGELE.x > num2 && HIBJHKBGELE.z < num3)
		{
			return HIBJHKBGELE.z > num4;
		}
		return false;
	}
}
