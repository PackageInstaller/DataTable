using System.Collections.Generic;
using System.Diagnostics;
using CommonFrameWork;
using UnityEngine;

public class JPPLKBBLOBL
{
	private GameObject COAFHLEADCK;

	private DzSphereCollider AKONKICDCBO;

	private float OMFAENJDLEP;

	private RaycastHit[] HCAMKFEPJJI = new RaycastHit[10];

	private Dictionary<GameObject, GIAFIJKGNLF> LNPDDGIKNIN = new Dictionary<GameObject, GIAFIJKGNLF>();

	private Dictionary<GameObject, GIAFIJKGNLF> EFMOJLNPJMI = new Dictionary<GameObject, GIAFIJKGNLF>();

	private Dictionary<GameObject, GIAFIJKGNLF> HAGMDCJKBFI = new Dictionary<GameObject, GIAFIJKGNLF>();

	private List<GameObject> BPGGNMNCOGL = new List<GameObject>();

	private const string HOPLHHHBNLN = "TransparentHigh";

	private const string LICNAKEAHHC = "Transparent";

	public void FKBEHNIDJED()
	{
		Object.Destroy(COAFHLEADCK);
	}

	private void LDENAHJILPK(Collider KILFPECINGN)
	{
		if (!(KILFPECINGN.tag != "Transparent") && KILFPECINGN.gameObject.CompareTag("Transparent"))
		{
			if (HAGMDCJKBFI.ContainsKey(KILFPECINGN.gameObject))
			{
				GIAFIJKGNLF gIAFIJKGNLF = HAGMDCJKBFI.get_Item(KILFPECINGN.gameObject);
				gIAFIJKGNLF.GKJAFNGKAPM(KILFPECINGN.gameObject);
				gIAFIJKGNLF.JIKJPMLPDOH();
			}
			else
			{
				GIAFIJKGNLF gIAFIJKGNLF2 = new GIAFIJKGNLF(AJNLBAPOCCC(KILFPECINGN.transform));
				gIAFIJKGNLF2.GKJAFNGKAPM(KILFPECINGN.gameObject);
				gIAFIJKGNLF2.JIKJPMLPDOH();
				HAGMDCJKBFI.Add(KILFPECINGN.gameObject, gIAFIJKGNLF2);
			}
		}
	}

	public void CICFFGADENF()
	{
		if (DMAIBPDOCDD.CNEGNMJOJDI.KBJEEOMGKAI)
		{
			return;
		}
		Singleton<IMMEAJFCEDG>.Instance.CKIPFBIEOBL(Time.deltaTime);
		if (!(Time.time > OMFAENJDLEP + 0.5f))
		{
			return;
		}
		Transform transform = BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL.DIMLPEDMIBI.FMFKPIGFEJD;
		if (NKKIJGDCLGA.NKAPEHMHMDB == null || transform == null)
		{
			return;
		}
		int num = KBEBLHEANKM.GFJCCOEIJJN(NKKIJGDCLGA.NKAPEHMHMDB, transform.transform.position, 1100f, KBEBLHEANKM.LNJIDJEFONH(), HCAMKFEPJJI);
		for (int i = 0; i < num; i++)
		{
			if (HCAMKFEPJJI[i].collider == null)
			{
				continue;
			}
			if (EFMOJLNPJMI.ContainsKey(HCAMKFEPJJI[i].collider.gameObject))
			{
				EFMOJLNPJMI.get_Item(HCAMKFEPJJI[i].collider.gameObject).JIKJPMLPDOH();
			}
			else
			{
				if (!HCAMKFEPJJI[i].collider.gameObject.CompareTag("TransparentHigh"))
				{
					continue;
				}
				if (LNPDDGIKNIN.ContainsKey(HCAMKFEPJJI[i].collider.gameObject))
				{
					EFMOJLNPJMI.Add(HCAMKFEPJJI[i].collider.gameObject, LNPDDGIKNIN.get_Item(HCAMKFEPJJI[i].collider.gameObject));
					LNPDDGIKNIN.get_Item(HCAMKFEPJJI[i].collider.gameObject).JIKJPMLPDOH();
					continue;
				}
				GIAFIJKGNLF gIAFIJKGNLF;
				if (HAGMDCJKBFI.ContainsKey(HCAMKFEPJJI[i].collider.gameObject))
				{
					gIAFIJKGNLF = HAGMDCJKBFI.get_Item(HCAMKFEPJJI[i].collider.gameObject);
				}
				else
				{
					gIAFIJKGNLF = new GIAFIJKGNLF(AJNLBAPOCCC(HCAMKFEPJJI[i].collider.transform));
					HAGMDCJKBFI.Add(HCAMKFEPJJI[i].collider.gameObject, gIAFIJKGNLF);
				}
				gIAFIJKGNLF.GKJAFNGKAPM(HCAMKFEPJJI[i].collider.gameObject);
				LNPDDGIKNIN.Add(HCAMKFEPJJI[i].collider.gameObject, gIAFIJKGNLF);
				gIAFIJKGNLF.JIKJPMLPDOH();
				EFMOJLNPJMI.Add(HCAMKFEPJJI[i].collider.gameObject, gIAFIJKGNLF);
			}
		}
		foreach (GameObject key in EFMOJLNPJMI.Keys)
		{
			bool flag = false;
			for (int j = 0; j < num; j++)
			{
				if (!(HCAMKFEPJJI[j].collider == null) && key == HCAMKFEPJJI[j].collider.gameObject)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				EFMOJLNPJMI.get_Item(key).BJAJKNKDBCK();
				BPGGNMNCOGL.Add(key);
			}
		}
		if (BPGGNMNCOGL.Count <= 0)
		{
			return;
		}
		foreach (GameObject item in BPGGNMNCOGL)
		{
			EFMOJLNPJMI.Remove(item);
		}
		BPGGNMNCOGL.Clear();
	}

	public static string AJNLBAPOCCC(Transform OIAPNLFMIFI)
	{
		string text = "";
		Transform transform = null;
		do
		{
			if (transform == null)
			{
				text = OIAPNLFMIFI.name + text;
				transform = OIAPNLFMIFI.parent;
			}
			else
			{
				text = transform.name + "/" + text;
				transform = transform.parent;
			}
		}
		while (!(transform == null));
		return text;
	}

	private void NKGMBFDKLEO(Collider KILFPECINGN)
	{
		if (!(KILFPECINGN.tag != "Transparent") && HAGMDCJKBFI.ContainsKey(KILFPECINGN.gameObject))
		{
			HAGMDCJKBFI.get_Item(KILFPECINGN.gameObject).BJAJKNKDBCK();
			HAGMDCJKBFI.Remove(KILFPECINGN.gameObject);
		}
	}

	[Conditional("UNITY_EDITOR")]
	private void DMBMGOFAAHK(Transform IMJEPJKHLDA, GameObject IEELGIJIDAL)
	{
		UnityEngine.Debug.DrawLine(IMJEPJKHLDA.transform.position, IEELGIJIDAL.transform.position, Color.red);
	}

	public void LPGHBBNLIFA()
	{
		COAFHLEADCK = new GameObject("empty");
		COAFHLEADCK.transform.SetParent(NKKIJGDCLGA.NKAPEHMHMDB.transform);
		COAFHLEADCK.transform.localPosition = Vector3.zero;
		Rigidbody rigidbody = COAFHLEADCK.AddComponent<Rigidbody>();
		rigidbody.useGravity = false;
		rigidbody.isKinematic = true;
		SphereCollider sphereCollider = COAFHLEADCK.AddComponent<SphereCollider>();
		sphereCollider.isTrigger = true;
		sphereCollider.radius = 2f;
		AKONKICDCBO = COAFHLEADCK.AddComponent<DzSphereCollider>();
		AKONKICDCBO.mask = 1 << KBEBLHEANKM.GDFHLAADJHN;
		AKONKICDCBO.FBPMMFLFPFK += LDENAHJILPK;
		AKONKICDCBO.FMNAJEPJBCC += NKGMBFDKLEO;
		for (int i = 0; i < HCAMKFEPJJI.Length; i++)
		{
			HCAMKFEPJJI[i] = default;
		}
		GIAFIJKGNLF.CCBOOPMKCKD = (float)LKPKEOCIFAI.CAHFMCNKGKL.OOKPEGLAMKA;
		GIAFIJKGNLF.MIJDDALKKNN = (float)LKPKEOCIFAI.CAHFMCNKGKL.BOHAMLFGPBP;
		GIAFIJKGNLF.LLLNEHEEFCM = (float)LKPKEOCIFAI.CAHFMCNKGKL.LHBNFLBKEIB;
		GIAFIJKGNLF.HEEDANLIAIP = (float)LKPKEOCIFAI.CAHFMCNKGKL.AEMBPKOGNNK;
	}

	[Conditional("UNITY_EDITOR")]
	private void DMBMGOFAAHK(GameObject IMJEPJKHLDA, GameObject IEELGIJIDAL)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF4*/;
	}
}
