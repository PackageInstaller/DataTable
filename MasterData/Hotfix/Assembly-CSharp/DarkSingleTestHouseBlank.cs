using System.Collections.Generic;
using System.Diagnostics;
using Cinemachine;
using CommonFrameWork;
using UnityEngine;

public class DarkSingleTestHouseBlank : MonoBehaviour
{
	public static DarkSingleTestHouseBlank Instance;

	public Camera m_MainCamera;

	public CinemachineVirtualCamera m_CinemachineVirtualCamera;

	public GameObject m_TargetPlayer;

	public GameObject m_CameraTarget;

	public DzSphereCollider SpCollider;

	private CinemachineFramingTransposer BEJIBECJMGP;

	private RaycastHit[] HCAMKFEPJJI = new RaycastHit[10];

	public Dictionary<GameObject, GIAFIJKGNLF> houseDic = new Dictionary<GameObject, GIAFIJKGNLF>();

	private Dictionary<GameObject, GIAFIJKGNLF> EFMOJLNPJMI = new Dictionary<GameObject, GIAFIJKGNLF>();

	private Dictionary<GameObject, GIAFIJKGNLF> HAGMDCJKBFI = new Dictionary<GameObject, GIAFIJKGNLF>();

	private List<GameObject> BPGGNMNCOGL = new List<GameObject>();

	private const string NNCIPBKBIIG = "TransparentHigh";

	private const string DANAEJKFDAJ = "Transparent";

	public float Speed = 1f;

	private void OnApplicationQuit()
	{
		LHEMJAPJPEP();
	}

	public static void KOGMJPCKPPI()
	{
		Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD("Assets/Editor/DarkZoneLevelTools/DarkSingleTest/DarkSingleTest.prefab");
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

	private void Update()
	{
		CICFFGADENF();
		BNGHEICJEDA();
		HGFBBNMGFCN();
	}

	private void BNGHEICJEDA()
	{
		float axis = Input.GetAxis("Mouse X");
		float num = 0f - Input.GetAxis("Mouse Y");
		if (Input.GetKey(KeyCode.Mouse1))
		{
			transform.RotateAround(m_CameraTarget.transform.position, Vector3.up, axis * 2f);
		}
		if (Input.GetKey(KeyCode.Mouse1))
		{
			m_CinemachineVirtualCamera.transform.RotateAround(m_CameraTarget.transform.position, m_CinemachineVirtualCamera.transform.right, num * 1f);
		}
	}

	private void NKGMBFDKLEO(Collider KILFPECINGN)
	{
		if (!(KILFPECINGN == null) && !(KILFPECINGN.gameObject == null) && KILFPECINGN.gameObject.CompareTag("Transparent") && HAGMDCJKBFI.ContainsKey(KILFPECINGN.gameObject))
		{
			HAGMDCJKBFI.get_Item(KILFPECINGN.gameObject).BJAJKNKDBCK();
			HAGMDCJKBFI.Remove(KILFPECINGN.gameObject);
		}
	}

	private void Awake()
	{
		if (LKPKEOCIFAI.CAHFMCNKGKL == null)
		{
			LKPKEOCIFAI.LBMFBKMKOMM(FFHMEDHDOCG.DDEILPGDLMM());
		}
		Singleton<AHLDGDCHIPA>.Instance.EAMPKFNDMHK();
		Instance = this;
		KADNLMFJIGG();
		BEJIBECJMGP = m_CinemachineVirtualCamera.GetCinemachineComponent<CinemachineFramingTransposer>();
	}

	private void CICFFGADENF()
	{
		if (m_MainCamera == null)
		{
			return;
		}
		Singleton<IMMEAJFCEDG>.Instance.CKIPFBIEOBL(Time.deltaTime);
		int num = KBEBLHEANKM.GFJCCOEIJJN(m_MainCamera, m_CameraTarget.transform.position, 1100f, KBEBLHEANKM.LNJIDJEFONH(), HCAMKFEPJJI);
		for (int i = 0; i < num; i++)
		{
			if (HCAMKFEPJJI[i].collider == null)
			{
				continue;
			}
			GameObject gameObject = HCAMKFEPJJI[i].collider.gameObject;
			if (EFMOJLNPJMI.ContainsKey(gameObject))
			{
				EFMOJLNPJMI.get_Item(gameObject).JIKJPMLPDOH();
			}
			else
			{
				if (!gameObject.CompareTag("TransparentHigh"))
				{
					continue;
				}
				if (houseDic.ContainsKey(gameObject))
				{
					EFMOJLNPJMI.Add(gameObject, houseDic.get_Item(gameObject));
					houseDic.get_Item(gameObject).JIKJPMLPDOH();
					continue;
				}
				if (!HAGMDCJKBFI.ContainsKey(gameObject))
				{
					HAGMDCJKBFI.Add(gameObject, new GIAFIJKGNLF(JPPLKBBLOBL.AJNLBAPOCCC(gameObject.transform)));
				}
				GIAFIJKGNLF gIAFIJKGNLF = HAGMDCJKBFI.get_Item(gameObject);
				gIAFIJKGNLF.GKJAFNGKAPM(gameObject);
				houseDic.Add(gameObject, gIAFIJKGNLF);
				gIAFIJKGNLF.JIKJPMLPDOH();
				EFMOJLNPJMI.Add(gameObject, gIAFIJKGNLF);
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

	private static void LHEMJAPJPEP()
	{
		if (Instance == null)
		{
			return;
		}
		DarkSingleTestHouseBlank[] array = Object.FindObjectsOfType<DarkSingleTestHouseBlank>();
		if (array != null)
		{
			for (int num = array.Length - 1; num >= 0; num--)
			{
				Object.DestroyImmediate(array[num].gameObject, allowDestroyingAssets: true);
			}
		}
		Instance = null;
	}

	private void LDENAHJILPK(Collider KILFPECINGN)
	{
		if (!(KILFPECINGN == null) && !(KILFPECINGN.gameObject == null) && KILFPECINGN.gameObject.CompareTag("Transparent") && KILFPECINGN.gameObject.CompareTag("Transparent") && !HAGMDCJKBFI.ContainsKey(KILFPECINGN.gameObject))
		{
			GIAFIJKGNLF gIAFIJKGNLF = new GIAFIJKGNLF(JPPLKBBLOBL.AJNLBAPOCCC(KILFPECINGN.transform));
			gIAFIJKGNLF.GKJAFNGKAPM(KILFPECINGN.gameObject);
			gIAFIJKGNLF.JIKJPMLPDOH();
			HAGMDCJKBFI.Add(KILFPECINGN.gameObject, gIAFIJKGNLF);
		}
	}

	private void KADNLMFJIGG()
	{
		GameObject gameObject = new GameObject("empty");
		gameObject.transform.parent = m_MainCamera.transform;
		gameObject.transform.localPosition = Vector3.zero;
		Rigidbody rigidbody = gameObject.AddComponent<Rigidbody>();
		rigidbody.useGravity = false;
		rigidbody.isKinematic = true;
		SphereCollider sphereCollider = gameObject.AddComponent<SphereCollider>();
		sphereCollider.isTrigger = true;
		sphereCollider.radius = 2f;
		SpCollider = gameObject.AddComponent<DzSphereCollider>();
		SpCollider.mask = 1 << KBEBLHEANKM.GDFHLAADJHN;
		SpCollider.FBPMMFLFPFK += LDENAHJILPK;
		SpCollider.FMNAJEPJBCC += NKGMBFDKLEO;
		for (int i = 0; i < HCAMKFEPJJI.Length; i++)
		{
			HCAMKFEPJJI[i] = default;
		}
		GIAFIJKGNLF.CCBOOPMKCKD = (float)LKPKEOCIFAI.CAHFMCNKGKL.OOKPEGLAMKA;
		GIAFIJKGNLF.MIJDDALKKNN = (float)LKPKEOCIFAI.CAHFMCNKGKL.BOHAMLFGPBP;
		GIAFIJKGNLF.LLLNEHEEFCM = (float)LKPKEOCIFAI.CAHFMCNKGKL.LHBNFLBKEIB;
		GIAFIJKGNLF.HEEDANLIAIP = (float)LKPKEOCIFAI.CAHFMCNKGKL.AEMBPKOGNNK;
	}

	private void HGFBBNMGFCN()
	{
		if (Input.GetAxis("Mouse ScrollWheel") > 0f)
		{
			BEJIBECJMGP.m_CameraDistance += 0.6f;
		}
		if (Input.GetAxis("Mouse ScrollWheel") < 0f)
		{
			BEJIBECJMGP.m_CameraDistance -= 0.6f;
		}
	}

	public void JGGPDIGENJL(GameObject FMPHJABEMIB)
	{
		if (!(FMPHJABEMIB == null))
		{
			Vector3 position = FMPHJABEMIB.transform.position;
			position.y = 0f;
			m_TargetPlayer.transform.position = position;
		}
	}
}
