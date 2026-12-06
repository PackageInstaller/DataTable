using System;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using UnityEngine;

public class LoungeFreeCameraControllerNew : MonoBehaviour
{
	public LoungeCameraPreObj CameraPreObj;

	public LoungeCameraObj CameraObj;

	public bool isDebug = true;

	private float AKCLENMNPLF = 0.1f;

	public float moveMouseSpeed = 1.5f;

	public float moveKeySpeed = 2f;

	public float rotateAroundSpeed = 2f;

	public float ShowDistanceMax = 3f;

	public float ShowDistanceMin = 1f;

	public string mouseX = "Mouse X";

	public string mouseY = "Mouse Y";

	private string HMGDKJJNBOP = "Mouse ScrollWheel";

	public float moveUnit = 1f;

	private float BADDCAGPNLF;

	private float NMEDEKHGCGI;

	private ContactPoint[] PGGININKOJB;

	private GameObject BHODPPFIIAO;

	private Vector3 IODEGCAFINK;

	private Vector3 DIMCPAFPFEM;

	private float FDEFNDBFDEF;

	public ScreenOrientation screenDirection;

	private bool HNGNGMHNMBK = true;

	public ScreenOrientation GMNOMDOFAIG
	{
		get
		{
			return screenDirection;
		}
		set
		{
			screenDirection = value;
			Screen.orientation = screenDirection;
		}
	}

	public float NKHPFEJAKMB
	{
		get
		{
			if (CameraObj != null)
			{
				return CameraObj.Camera.fieldOfView;
			}
			if (CameraPreObj != null)
			{
				return CameraPreObj.StartFOV;
			}
			return 0f;
		}
	}

	public void GBBCMGMHDKH()
	{
		if (Screen.orientation != screenDirection)
		{
			screenDirection = Screen.orientation;
			if (LoungeHelper.OKCIGDAPKMO.HNGNGMHNMBK)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(MHLBHAGNBMO.CameraDirChange, screenDirection, null);
			}
		}
	}

	public void NHAHIPPLBPN()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0003: Stack underflow*/>> (int)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void GALHEAOOGBF(GameObject PJIBLJBPEAO)
	{
		CameraObj = PJIBLJBPEAO.GGIKAPJFCNL<LoungeCameraObj>();
		NMEDEKHGCGI = CameraObj.Camera.nearClipPlane;
		KNBGMMPIOMB();
	}

	public void LAGIDKAGKLF()
	{
		CameraPreObj.transform.position = CameraObj.transform.position;
		CameraObj.transform.localPosition = Vector3.zero;
		CameraPreObj.CameraFocusObj.OFLKADAAIFJ();
	}

	private void CFHFIGOFJPC()
	{
		if (CameraObj != null && BHODPPFIIAO != null)
		{
			BJALGJGJKML(CameraObj.transform.position, BHODPPFIIAO.transform.position);
			_ = ShowDistanceMax * ShowDistanceMax;
		}
	}

	private float BJALGJGJKML(Vector3 ACCGGGPIHAM, Vector3 FMDHHEJLPML)
	{
		float num = (ACCGGGPIHAM.x - FMDHHEJLPML.x) * (ACCGGGPIHAM.x - FMDHHEJLPML.x);
		float num2 = (ACCGGGPIHAM.y - FMDHHEJLPML.y) * (ACCGGGPIHAM.y - FMDHHEJLPML.y);
		float num3 = (ACCGGGPIHAM.z - FMDHHEJLPML.z) * (ACCGGGPIHAM.z - FMDHHEJLPML.z);
		return num + num2 + num3;
	}

	public static void ACJOBJIEFBO(Transform AFCGAFKKCBL, Transform PHNHENOECNH)
	{
		Vector3 localPosition = PHNHENOECNH.localPosition;
		AFCGAFKKCBL.localPosition = NGFMJIBGKAD(localPosition);
		Vector3 localEulerAngles = PHNHENOECNH.localEulerAngles;
		localEulerAngles.z = 0f;
		AFCGAFKKCBL.localEulerAngles = NGFMJIBGKAD(localEulerAngles);
	}

	public void FNBHCJEFJDB()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0003: Stack underflow*/>> (int)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void JMCKOMCKCMH(bool ENJJOABNCPO)
	{
		HNGNGMHNMBK = ENJJOABNCPO;
	}

	public void FHFDFDFFOLH(bool LHAKAMMMCHM)
	{
		CameraPreObj.enabled = LHAKAMMMCHM;
	}

	public void KNBGMMPIOMB()
	{
		if (!(null == CameraPreObj) && !(null == CameraObj))
		{
			CameraObj.transform.SetParent(CameraPreObj.transform.parent);
			CameraObj.ACJOBJIEFBO();
			CameraObj.PLEICODNPJO(CameraPreObj);
		}
	}

	public void AJPLFJAOLDJ()
	{
		AKCLENMNPLF = moveMouseSpeed;
	}

	private void LateUpdate()
	{
		if (null != CameraPreObj)
		{
			CameraPreObj.OJOONBNCJHO();
		}
		if (isDebug)
		{
			CFHFIGOFJPC();
			if (null != CameraObj && null != CameraPreObj)
			{
				CameraObj.BGDHGLKDDDK();
			}
		}
	}

	public static float NGFMJIBGKAD(float IMBDBDFDNLH, int OHGNCLJIIIE = 2)
	{
		return (float)Math.Round(IMBDBDFDNLH, OHGNCLJIIIE);
	}

	public float OPPPPAMPPKM()
	{
		return AKCLENMNPLF;
	}

	private void OnDisable()
	{
		DOTween.Kill(CameraPreObj);
		Singleton<CBKFICBBIIB>.Instance.LKNDMLLFEOM(ONMEDFCHEMJ: false);
	}

	public static bool CJDLIGAOIIF(float IMBDBDFDNLH)
	{
		return Math.Abs(IMBDBDFDNLH) > Mathf.Epsilon;
	}

	public static Vector3 NGFMJIBGKAD(Vector3 IMBDBDFDNLH, int OHGNCLJIIIE = 3)
	{
		return new Vector3(NGFMJIBGKAD(IMBDBDFDNLH.x, OHGNCLJIIIE), NGFMJIBGKAD(IMBDBDFDNLH.y, OHGNCLJIIIE), NGFMJIBGKAD(IMBDBDFDNLH.z, OHGNCLJIIIE));
	}

	public void AEJBAHMAKIE(GameObject PJIBLJBPEAO)
	{
		BHODPPFIIAO = PJIBLJBPEAO;
	}

	public void NADMBLCOLOA(GameObject GHOGAOMOFMP)
	{
		CameraPreObj = GHOGAOMOFMP.GGIKAPJFCNL<LoungeCameraPreObj>();
		CameraPreObj.PEFPIKNIMCM();
		KNBGMMPIOMB();
	}

	private void OnEnable()
	{
	}

	private void Start()
	{
		screenDirection = Screen.orientation;
	}

	private void Update()
	{
		if (isDebug)
		{
			if (null != CameraPreObj)
			{
				CameraPreObj.CGODAIIELLK();
				CameraPreObj.BJAFLOLABHJ();
			}
			if (null != CameraObj)
			{
				CameraObj.GLLEICKCLEP();
			}
			GBBCMGMHDKH();
		}
	}

	private void FixedUpdate()
	{
		if (isDebug && null != CameraPreObj)
		{
			CameraPreObj.NCEPMMPDLDM();
		}
	}

	public void FCHENGIONDM()
	{
		AKCLENMNPLF = moveKeySpeed;
	}
}
