using System.Runtime.CompilerServices;
using LogEngine;
using UnityEngine;

public class RuntimeCharacterTimelineTestOriginManager : MonoBehaviour
{
	public const string NodeName = "[CharacterTestOriginManager]";

	private const string KPPGNCCKGGF = "[OriginContent]";

	private const string GLDHGJMFBNL = "[OriginGizmo]";

	private const float EKPCMJMPOHK = 12f;

	private const float DBKMMLHJILD = 16f;

	[CompilerGenerated]
	private static RuntimeCharacterTimelineTestOriginManager DHBKPJJECND__BackingField;

	[CompilerGenerated]
	private Transform IKELJIGBFMB__BackingField;

	[CompilerGenerated]
	private bool PPDHFGMEBPP__BackingField = true;

	private RuntimeCharacterTimelineTestOriginGizmo KELLLDEOOIB;

	private Camera PPKDMMALEGB;

	private int IJBDPHMDNDB = -1;

	private bool CJFDIONJLJH;

	private int ODBMMIKBEBH = -1;

	private Vector3 GKNABEDHLMO;

	private float KLHILPJGOCP;

	private float GCOIDIJPJEJ;

	private Vector3 MOCCOIKNIEK;

	private Plane DMOPMJDGBPP;

	public static RuntimeCharacterTimelineTestOriginManager IMEHFOJFKKB
	{
		[CompilerGenerated]
		get
		{
			return DHBKPJJECND__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DHBKPJJECND__BackingField = value;
		}
	}

	public Transform MNHIJJIIIKO
	{
		[CompilerGenerated]
		get
		{
			return IKELJIGBFMB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IKELJIGBFMB__BackingField = value;
		}
	}

	public bool HHOBBGALFIF
	{
		[CompilerGenerated]
		get
		{
			return PPDHFGMEBPP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PPDHFGMEBPP__BackingField = value;
		}
	}

	public Vector3 BMPKMJAHGJB
	{
		get
		{
			if (!(MNHIJJIIIKO != null))
			{
				return Vector3.zero;
			}
			return MNHIJJIIIKO.position;
		}
	}

	public Vector3 HNLAGKMMKHI
	{
		get
		{
			if (!(MNHIJJIIIKO != null))
			{
				return Vector3.zero;
			}
			return MNHIJJIIIKO.eulerAngles;
		}
	}

	private Camera PJGIMOGAPPF
	{
		get
		{
			if (PPKDMMALEGB == null)
			{
				RuntimeCharacterTimelineTestCameraManager runtimeCharacterTimelineTestCameraManager = RuntimeCharacterTimelineTestCameraManager.IMEHFOJFKKB;
				if (runtimeCharacterTimelineTestCameraManager != null && BarrackHelper.JPLAOKPLEJF != null)
				{
					PPKDMMALEGB = runtimeCharacterTimelineTestCameraManager.HCLHKANHJGB;
				}
			}
			return PPKDMMALEGB;
		}
	}

	private void OONOPAJNACL(Vector2 AMBLOPCAENB, Camera NBKOHMKKJII)
	{
		if (ODBMMIKBEBH == 3)
		{
			Vector3 vector = CBLFEMABJHN(AMBLOPCAENB, NBKOHMKKJII, DMOPMJDGBPP);
			IKFEKJOELCN(GKNABEDHLMO + (vector - MOCCOIKNIEK));
			return;
		}
		float num = FKICFBBIFMB(AMBLOPCAENB, NBKOHMKKJII, GKNABEDHLMO, NHEPINFLGOH(ODBMMIKBEBH));
		if (!float.IsNaN(num))
		{
			Vector3 gKNABEDHLMO = GKNABEDHLMO;
			gKNABEDHLMO.set_Item(ODBMMIKBEBH, KLHILPJGOCP + (num - GCOIDIJPJEJ));
			IKFEKJOELCN(gKNABEDHLMO);
		}
	}

	public static Transform DAEJCPIIMEE(Transform HHENFOPAKGD)
	{
		RuntimeCharacterTimelineTestOriginManager runtimeCharacterTimelineTestOriginManager = IMEHFOJFKKB;
		if (runtimeCharacterTimelineTestOriginManager != null && runtimeCharacterTimelineTestOriginManager.MNHIJJIIIKO != null)
		{
			return runtimeCharacterTimelineTestOriginManager.MNHIJJIIIKO;
		}
		return HHENFOPAKGD;
	}

	public void KDDMCCFCPPM()
	{
		RuntimeCharacterTimelineTestManager.BILNIAFOJML(MNHIJJIIIKO);
	}

	private static Vector3 NHEPINFLGOH(int AINAKKLMPEA)
	{
		return AINAKKLMPEA switch
		{
			1 => Vector3.up, 
			2 => Vector3.forward, 
			_ => Vector3.right, 
		};
	}

	public void DHIBCONONGP(bool KGLHBNLBMMA)
	{
		HHOBBGALFIF = KGLHBNLBMMA;
		if (KELLLDEOOIB != null)
		{
			KELLLDEOOIB.FCHGPGONDMM(KGLHBNLBMMA);
		}
		if (!KGLHBNLBMMA)
		{
			FIKBFIPGNJJ();
		}
	}

	private int ODDMLHJIHPJ(Vector2 AMBLOPCAENB, Camera NBKOHMKKJII)
	{
		if (MNHIJJIIIKO == null)
		{
			return -1;
		}
		Vector3 position = MNHIJJIIIKO.position;
		Vector3 vector = NBKOHMKKJII.WorldToScreenPoint(position);
		if (vector.z <= 0f)
		{
			return -1;
		}
		int result = -1;
		float num = float.MaxValue;
		float num2 = Vector2.Distance(AMBLOPCAENB, vector);
		if (num2 <= 16f)
		{
			result = 3;
			num = num2;
		}
		float num3 = ((KELLLDEOOIB != null) ? KELLLDEOOIB.GEGIMODDGBI : 0f);
		for (int i = 0; i < 3; i++)
		{
			Vector3 vector2 = NBKOHMKKJII.WorldToScreenPoint(position + NHEPINFLGOH(i) * num3);
			if (!(vector2.z <= 0f))
			{
				float num4 = MDLBFGMLMLC(AMBLOPCAENB, vector, vector2);
				if (!(num4 > 12f) && !(num4 >= num))
				{
					result = i;
					num = num4;
				}
			}
		}
		return result;
	}

	private void FNIEIENOKMH(int AINAKKLMPEA)
	{
		if (IJBDPHMDNDB != AINAKKLMPEA)
		{
			IJBDPHMDNDB = AINAKKLMPEA;
			if (KELLLDEOOIB != null)
			{
				KELLLDEOOIB.FPJAMOLLBHO(AINAKKLMPEA);
			}
		}
	}

	private static float FKICFBBIFMB(Vector2 AMBLOPCAENB, Camera NBKOHMKKJII, Vector3 CEDJAGIJLGK, Vector3 AINAKKLMPEA)
	{
		Ray ray = NBKOHMKKJII.ScreenPointToRay(AMBLOPCAENB);
		Vector3 rhs = ray.origin - CEDJAGIJLGK;
		float num = Vector3.Dot(ray.direction, AINAKKLMPEA);
		float num2 = Vector3.Dot(ray.direction, rhs);
		float num3 = Vector3.Dot(AINAKKLMPEA, rhs);
		float num4 = 1f - num * num;
		if (Mathf.Abs(num4) < 0.0001f)
		{
			return float.NaN;
		}
		return (num3 - num * num2) / num4;
	}

	private static float MDLBFGMLMLC(Vector2 PLBJLNMMDCI, Vector2 FEJNILNCPEL, Vector2 BHPNAHLMIHE)
	{
		Vector2 vector = BHPNAHLMIHE - FEJNILNCPEL;
		float sqrMagnitude = vector.sqrMagnitude;
		if (sqrMagnitude < 0.0001f)
		{
			return Vector2.Distance(PLBJLNMMDCI, FEJNILNCPEL);
		}
		float num = Mathf.Clamp01(Vector2.Dot(PLBJLNMMDCI - FEJNILNCPEL, vector) / sqrMagnitude);
		return Vector2.Distance(PLBJLNMMDCI, FEJNILNCPEL + vector * num);
	}

	private void LLOGDGPNFNJ(int AINAKKLMPEA, Vector2 AMBLOPCAENB, Camera NBKOHMKKJII)
	{
		Vector3 position = MNHIJJIIIKO.position;
		Plane plane;
		Vector3 mOCCOIKNIEK;
		float kLHILPJGOCP;
		float num;
		if (AINAKKLMPEA == 3)
		{
			plane = new Plane(-NBKOHMKKJII.transform.forward, position);
			mOCCOIKNIEK = CBLFEMABJHN(AMBLOPCAENB, NBKOHMKKJII, plane);
			kLHILPJGOCP = 0f;
			num = 0f;
		}
		else
		{
			num = FKICFBBIFMB(AMBLOPCAENB, NBKOHMKKJII, position, NHEPINFLGOH(AINAKKLMPEA));
			if (float.IsNaN(num))
			{
				return;
			}
			kLHILPJGOCP = JCMLLHBEBGK(position, AINAKKLMPEA);
			mOCCOIKNIEK = Vector3.zero;
			plane = default;
		}
		CJFDIONJLJH = true;
		ODBMMIKBEBH = AINAKKLMPEA;
		GKNABEDHLMO = position;
		KLHILPJGOCP = kLHILPJGOCP;
		GCOIDIJPJEJ = num;
		MOCCOIKNIEK = mOCCOIKNIEK;
		DMOPMJDGBPP = plane;
		FNIEIENOKMH(AINAKKLMPEA);
	}

	public void APDLHCNBKOH(int AINAKKLMPEA, float IMBDBDFDNLH)
	{
		Vector3 oPADFCOKLIM = BMPKMJAHGJB;
		oPADFCOKLIM.set_Item(AINAKKLMPEA, IMBDBDFDNLH);
		IKFEKJOELCN(oPADFCOKLIM);
	}

	public void LDDAGPILMGO(Vector3 NHOLIFGCJGI)
	{
		if (!(MNHIJJIIIKO == null))
		{
			MNHIJJIIIKO.rotation = Quaternion.Euler(NHOLIFGCJGI);
		}
	}

	private void Update()
	{
		JKDIJFNFPAA();
		GBMJMKLJPOG();
	}

	private void GBMJMKLJPOG()
	{
		RuntimeCharacterTimelineTestInputManager runtimeCharacterTimelineTestInputManager = RuntimeCharacterTimelineTestInputManager.IMEHFOJFKKB;
		Camera camera = PJGIMOGAPPF;
		if (runtimeCharacterTimelineTestInputManager == null || camera == null || KELLLDEOOIB == null)
		{
			return;
		}
		if (!HHOBBGALFIF)
		{
			FIKBFIPGNJJ();
			return;
		}
		if (!runtimeCharacterTimelineTestInputManager.POHFGGMNJJI)
		{
			FIKBFIPGNJJ();
			FNIEIENOKMH(ODDMLHJIHPJ(runtimeCharacterTimelineTestInputManager.ABKDEKFECPD, camera));
			return;
		}
		if (CJFDIONJLJH)
		{
			OONOPAJNACL(runtimeCharacterTimelineTestInputManager.ABKDEKFECPD, camera);
			return;
		}
		int num = ODDMLHJIHPJ(runtimeCharacterTimelineTestInputManager.ABKDEKFECPD, camera);
		RuntimeCharacterTimelineTestUIManager runtimeCharacterTimelineTestUIManager = RuntimeCharacterTimelineTestUIManager.IMEHFOJFKKB;
		bool flag = runtimeCharacterTimelineTestUIManager != null && runtimeCharacterTimelineTestUIManager.MIJIPBGMMOP(runtimeCharacterTimelineTestInputManager.ABKDEKFECPD);
		if (runtimeCharacterTimelineTestInputManager.BHNGFOKMCNL)
		{
			LoggerHelper.Info($"[OriginGizmo] 指针按下 pos=({runtimeCharacterTimelineTestInputManager.ABKDEKFECPD.x:0},{runtimeCharacterTimelineTestInputManager.ABKDEKFECPD.y:0}) " + $"命中轴={num} 压在界面上={flag} 右键={runtimeCharacterTimelineTestInputManager.ILBOLDKOONP}");
		}
		if (num != -1 && !flag)
		{
			LLOGDGPNFNJ(num, runtimeCharacterTimelineTestInputManager.ABKDEKFECPD, camera);
		}
	}

	private void Awake()
	{
		IMEHFOJFKKB = this;
		MNHIJJIIIKO = new GameObject("[OriginContent]").transform;
		MNHIJJIIIKO.SetParent(transform, worldPositionStays: false);
		RuntimeCharacterTimelineTestManager.BILNIAFOJML(MNHIJJIIIKO);
		KELLLDEOOIB = RuntimeCharacterTimelineTestOriginGizmo.CPHAJOBJLKL(transform, "[OriginGizmo]");
		KELLLDEOOIB.FCHGPGONDMM(HHOBBGALFIF);
		JKDIJFNFPAA();
	}

	private void FIKBFIPGNJJ()
	{
		if (CJFDIONJLJH)
		{
			CJFDIONJLJH = false;
			ODBMMIKBEBH = -1;
		}
	}

	private void OnDestroy()
	{
		if (IMEHFOJFKKB == this)
		{
			IMEHFOJFKKB = null;
		}
	}

	private void JKDIJFNFPAA()
	{
		if (!(KELLLDEOOIB == null) && !(MNHIJJIIIKO == null))
		{
			Camera camera = PJGIMOGAPPF;
			float oGMJCCHPFJE = ((camera != null) ? Vector3.Distance(camera.transform.position, MNHIJJIIIKO.position) : 0f);
			KELLLDEOOIB.BIJDNGKHKAP(MNHIJJIIIKO.position, oGMJCCHPFJE);
		}
	}

	private static float JCMLLHBEBGK(Vector3 IMBDBDFDNLH, int AINAKKLMPEA)
	{
		return AINAKKLMPEA switch
		{
			1 => IMBDBDFDNLH.y, 
			0 => IMBDBDFDNLH.x, 
			_ => IMBDBDFDNLH.z, 
		};
	}

	private static Vector3 CBLFEMABJHN(Vector2 AMBLOPCAENB, Camera NBKOHMKKJII, Plane IBONGBHBMHO)
	{
		Ray ray = NBKOHMKKJII.ScreenPointToRay(AMBLOPCAENB);
		if (!IBONGBHBMHO.Raycast(ray, out var enter))
		{
			return IBONGBHBMHO.ClosestPointOnPlane(ray.origin);
		}
		return ray.GetPoint(enter);
	}

	public void IKFEKJOELCN(Vector3 OPADFCOKLIM)
	{
		if (!(MNHIJJIIIKO == null))
		{
			MNHIJJIIIKO.position = OPADFCOKLIM;
		}
	}

	public void KNKBADCAEFH(int AINAKKLMPEA, float IMBDBDFDNLH)
	{
		Vector3 nHOLIFGCJGI = HNLAGKMMKHI;
		nHOLIFGCJGI.set_Item(AINAKKLMPEA, IMBDBDFDNLH);
		LDDAGPILMGO(nHOLIFGCJGI);
	}
}
