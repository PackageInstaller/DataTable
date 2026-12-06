using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using RootMotion.FinalIK;
using UniRx;
using UnityEngine;

public class LoungeCameraController : MonoBehaviour
{
	public bool isDebug;

	public float ScaleSensity;

	public float RotateSensity;

	public float NearestDistanceZ;

	public float FarthestDistanceZ;

	public Vector2 HorizontalRotateAngleRange = new Vector2(-15f, 15f);

	public Vector2 VerticalRotateAngleRange = new Vector2(-30f, 30f);

	public GameObject ShowCameraRoot;

	private Action ABGMAFOLEKP;

	private Action EDCFHGGPNBP;

	private Action<float> GJMDELOBJLN;

	private Transform NHEDLOKHMLG;

	private Transform BCNGBEBOJGN;

	private GameObject KNDBJGOJMAN;

	private GameObject JLKLCLJAJKC;

	private GameObject NOAPAPDMBEN;

	private GameObject KBNFHBDPGMF;

	private LookAtIK PAFJKMAEENJ;

	private LookAtIKFixer ICOEMLMFECF;

	private LimbIK JKBLLHNDHBM;

	private float JAFJKMHJDCG = 1f;

	[NonSerialized]
	public float maxFocalLength = 1f;

	private float KABHKFJCAGK = 0.5f;

	private bool JGKFCPJJMGG;

	private bool LHGJODMEICO;

	private bool CDGBDNNFGLB;

	private bool HJPCDOKAENP;

	private bool OJIAGNBGECE;

	private Vector3 KAONPOHPAOG;

	private Vector3 KODLGAGLEHA;

	private float KGIOPJJPHML;

	private float BEHDGAENBPI;

	private float GFNDAMPJIBE;

	private float IOOMCHEMOAK;

	private Camera HMJGBFDBIAE;

	private Action PLLKDHGGFEN;

	private bool ACIGGKHGKEI;

	public bool GPKMFMCGOBP
	{
		get
		{
			return HJPCDOKAENP;
		}
		set
		{
			HJPCDOKAENP = value;
		}
	}

	protected void IHEEMFMFCPH(float FLDADPFIHPL, float EIKCADFNADP)
	{
		GELHCKHFBNI(EIKCADFNADP);
	}

	public void IFIMHCALEOC()
	{
		Singleton<KCKFAOPPOGK>.Instance.NEJDFHJHFGB -= GELHCKHFBNI;
		Singleton<KCKFAOPPOGK>.Instance.GKFKNEJDNNC -= IHEEMFMFCPH;
		Singleton<KCKFAOPPOGK>.Instance.FDMKNGNFHJC -= NNLHDFNIOBC;
		Singleton<KCKFAOPPOGK>.Instance.NHFANPHGCOD -= NGFICGABBKB;
		Singleton<KCKFAOPPOGK>.Instance.BOJPFIKEOBN -= BICEMMFBHPA;
		ACIGGKHGKEI = false;
	}

	public void EKOJCPEFAJK()
	{
		string[] array = PlayerPrefs.GetString("LoungeCameraScaleRange").Split(FOLNGIKNDAM.BMJKGGMKMKC);
		if (float.TryParse(array[0], out var result))
		{
			NearestDistanceZ = result;
		}
		else
		{
			NearestDistanceZ = -1f;
		}
		if (float.TryParse(array[1], out var result2))
		{
			FarthestDistanceZ = result2;
		}
		else
		{
			FarthestDistanceZ = 1f;
		}
	}

	public void MGHDACJBGGG(OMGODOJBKKM PDIEKMGFAGI)
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	public void BGPBDDNKLPL(OMGODOJBKKM OFFFMKNJADK)
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	public void MEKNOEFKGIO(OMGODOJBKKM CJHAGJGHOKB)
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	protected void Update()
	{
		if (isDebug && ShowCameraRoot != null && HMJGBFDBIAE == null)
		{
			HMJGBFDBIAE = ShowCameraRoot.GetComponentInChildren<Camera>();
			KAONPOHPAOG = ShowCameraRoot.transform.position;
			KODLGAGLEHA = ShowCameraRoot.transform.eulerAngles;
			KGIOPJJPHML = HMJGBFDBIAE.transform.localPosition.z;
		}
	}

	private void DIKINDPJIKO()
	{
		if (ShowCameraRoot != null && HMJGBFDBIAE != null)
		{
			KAONPOHPAOG = ShowCameraRoot.transform.position;
			KODLGAGLEHA = ShowCameraRoot.transform.eulerAngles;
			KGIOPJJPHML = HMJGBFDBIAE.transform.localPosition.z;
			return;
		}
		Debug.LogError("休息室 记录相机位置和旋转失败");
		if (ShowCameraRoot == null)
		{
			Debug.LogError("检查是否有挂相机注视点");
		}
		else if (HMJGBFDBIAE == null)
		{
			Debug.LogError("检查相机注视点下是否有相机");
		}
	}

	public void GCNLDKJNFJM(Action BIFEBCABGOD)
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	public void ILNDBPPCKGH()
	{
		string value = ScaleSensity.ToString();
		PlayerPrefs.SetString("LoungeCameraScaleSensity", value);
	}

	public void ILEKGMCEOAA()
	{
		string[] array = PlayerPrefs.GetString("LoungeCameraHorizontalRotationRange").Split(FOLNGIKNDAM.BMJKGGMKMKC);
		if (float.TryParse(array[0], out var result))
		{
			HorizontalRotateAngleRange.x = result;
		}
		else
		{
			HorizontalRotateAngleRange.x = 10f;
		}
		if (float.TryParse(array[1], out var result2))
		{
			HorizontalRotateAngleRange.y = result2;
		}
		else
		{
			HorizontalRotateAngleRange.y = 10f;
		}
	}

	public void FNECHHLCDAL(OMGODOJBKKM CJHAGJGHOKB)
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	protected void LateUpdate()
	{
		if (isDebug && ShowCameraRoot != null)
		{
			ShowCameraRoot.transform.position = KAONPOHPAOG;
			Vector3 eulerAngles = ShowCameraRoot.transform.eulerAngles;
			eulerAngles = OAIBNFKDPLA(eulerAngles);
			ShowCameraRoot.transform.eulerAngles = new Vector3(eulerAngles.x, eulerAngles.y, 0f);
		}
	}

	public void JLNLHNHODGH(Action BIFEBCABGOD)
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	public void HBEGNEPOFBC()
	{
		string value = RotateSensity.ToString();
		PlayerPrefs.SetString("LoungeCameraRotateSensity", value);
	}

	public void MECABDOEBDF()
	{
		string value = HorizontalRotateAngleRange.x + ";" + HorizontalRotateAngleRange.y;
		PlayerPrefs.SetString("LoungeCameraHorizontalRotationRange", value);
	}

	public void EPLGNEJCIEJ(OMGODOJBKKM OFFFMKNJADK)
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	private void OLBIOGOEEOH()
	{
		if (ShowCameraRoot != null && HMJGBFDBIAE != null)
		{
			string[] array = PlayerPrefs.GetString("LoungeCameraPosition").Split(FOLNGIKNDAM.BMJKGGMKMKC);
			Vector3 zero = Vector3.zero;
			if (float.TryParse(array[0], out var result))
			{
				zero.x = result;
			}
			else
			{
				zero.x = 0f;
			}
			if (float.TryParse(array[1], out var result2))
			{
				zero.y = result2;
			}
			else
			{
				zero.y = 0f;
			}
			if (float.TryParse(array[2], out var result3))
			{
				zero.z = result3;
			}
			else
			{
				zero.z = 0f;
			}
			KAONPOHPAOG = zero;
			ShowCameraRoot.transform.position = zero;
			string[] array2 = PlayerPrefs.GetString("LoungeCameraRotation").Split(FOLNGIKNDAM.BMJKGGMKMKC);
			_ = Vector3.zero;
			if (float.TryParse(array2[0], out var result4))
			{
				zero.x = result4;
			}
			else
			{
				zero.x = 0f;
			}
			if (float.TryParse(array2[1], out var result5))
			{
				zero.y = result5;
			}
			else
			{
				zero.y = 0f;
			}
			if (float.TryParse(array2[2], out var result6))
			{
				zero.z = result6;
			}
			else
			{
				zero.z = 0f;
			}
			KODLGAGLEHA = zero;
			ShowCameraRoot.transform.eulerAngles = zero;
			if (float.TryParse(PlayerPrefs.GetString("LoungeCameraOffset"), out var result7))
			{
				KGIOPJJPHML = result7;
			}
			else
			{
				KGIOPJJPHML = 0f;
			}
			Vector3 localPosition = HMJGBFDBIAE.transform.localPosition;
			HMJGBFDBIAE.transform.localPosition = new Vector3(localPosition.x, localPosition.y, KGIOPJJPHML);
		}
		else
		{
			Debug.LogError("休息室 加载相机位置和旋转失败");
			if (ShowCameraRoot == null)
			{
				Debug.LogError("检查是否有挂相机注视点");
			}
			else if (HMJGBFDBIAE == null)
			{
				Debug.LogError("检查相机注视点下是否有相机");
			}
		}
	}

	public void DJOLMCABCBB(Vector3 HIBJHKBGELE)
	{
		if (ShowCameraRoot != null)
		{
			ShowCameraRoot.transform.position = HIBJHKBGELE;
		}
	}

	public void PFEHFFGILNM(OMGODOJBKKM PDIEKMGFAGI)
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	protected void NNLHDFNIOBC(Vector2 IGMLPMEPABC, Vector2 CMHNBBFFCJL)
	{
		if (ShowCameraRoot != null && HMJGBFDBIAE != null && isDebug)
		{
			CMHNBBFFCJL.y = 0f - CMHNBBFFCJL.y;
			bool flag = Mathf.Abs(CMHNBBFFCJL.x) > Mathf.Abs(CMHNBBFFCJL.y);
			float num = (flag ? (CMHNBBFFCJL.x * RotateSensity) : (CMHNBBFFCJL.y * RotateSensity));
			Vector3 eulers = (flag ? Vector3.up : Vector3.right) * num;
			ShowCameraRoot.transform.Rotate(eulers);
		}
	}

	protected void OnDestroy()
	{
		IFIMHCALEOC();
	}

	public void ECGOAFGFLMC(HLLKGCFLJNO AMCCJFEOHPK)
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	public void LJCEGMNMCOC(Action EABBEAIOHII = null)
	{
		if (!ACIGGKHGKEI)
		{
			PLLKDHGGFEN = EABBEAIOHII;
			Singleton<KCKFAOPPOGK>.Instance.FDMKNGNFHJC += NNLHDFNIOBC;
			Singleton<KCKFAOPPOGK>.Instance.NHFANPHGCOD += NGFICGABBKB;
			Singleton<KCKFAOPPOGK>.Instance.NEJDFHJHFGB += GELHCKHFBNI;
			Singleton<KCKFAOPPOGK>.Instance.GKFKNEJDNNC += IHEEMFMFCPH;
			Singleton<KCKFAOPPOGK>.Instance.BOJPFIKEOBN += BICEMMFBHPA;
			ACIGGKHGKEI = true;
		}
	}

	private Vector3 OAIBNFKDPLA(Vector3 HFDILEPLOHE)
	{
		Vector3 result = HFDILEPLOHE;
		float num = HFDILEPLOHE.x - KODLGAGLEHA.x;
		float num2 = HFDILEPLOHE.y - KODLGAGLEHA.y;
		num %= 360f;
		num2 %= 360f;
		if (num > 180f)
		{
			num -= 360f;
		}
		if (num2 > 180f)
		{
			num2 -= 360f;
		}
		num = ((num > VerticalRotateAngleRange.y) ? VerticalRotateAngleRange.y : num);
		num = ((num < VerticalRotateAngleRange.x) ? VerticalRotateAngleRange.x : num);
		num2 = ((num2 > HorizontalRotateAngleRange.y) ? HorizontalRotateAngleRange.y : num2);
		num2 = ((num2 < HorizontalRotateAngleRange.x) ? HorizontalRotateAngleRange.x : num2);
		result.y = KODLGAGLEHA.y + num2;
		result.x = KODLGAGLEHA.x + num;
		return result;
	}

	public void EJAEPKKPELP(HLLKGCFLJNO AMCCJFEOHPK)
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	private void DGAMEHFLGCO()
	{
		EOBDNCJHFLP();
		EBBKEBCJDAP();
		ILEKGMCEOAA();
		LHHHPKKHNPC();
		EKOJCPEFAJK();
	}

	private void PCHGANCLLNO()
	{
		if (HMJGBFDBIAE != null)
		{
			HMJGBFDBIAE.transform.localEulerAngles = Vector3.zero;
		}
	}

	private void HLILDMPJHCB()
	{
		if (ShowCameraRoot != null && HMJGBFDBIAE != null)
		{
			KAONPOHPAOG = ShowCameraRoot.transform.position;
			KODLGAGLEHA = ShowCameraRoot.transform.eulerAngles;
			KGIOPJJPHML = HMJGBFDBIAE.transform.localPosition.z;
			PlayerPrefs.SetString("LoungeCameraPosition", KAONPOHPAOG.x + ";" + KAONPOHPAOG.y + ";" + KAONPOHPAOG.z);
			PlayerPrefs.SetString("LoungeCameraRotation", KODLGAGLEHA.x + ";" + KODLGAGLEHA.y + ";" + KODLGAGLEHA.z);
			PlayerPrefs.SetString("LoungeCameraOffset", KGIOPJJPHML.ToString());
		}
		else
		{
			Debug.LogError("休息室 保存相机位置和旋转失败");
			if (ShowCameraRoot == null)
			{
				Debug.LogError("检查是否有挂相机注视点");
			}
			else if (HMJGBFDBIAE == null)
			{
				Debug.LogError("检查相机注视点下是否有相机");
			}
		}
	}

	protected void NGFICGABBKB(Vector2 HLENNIOOPDO)
	{
	}

	public void EBBKEBCJDAP()
	{
		if (float.TryParse(PlayerPrefs.GetString("LoungeCameraRotateSensity"), out var result))
		{
			RotateSensity = result;
		}
		else
		{
			RotateSensity = 0.01f;
		}
	}

	public void EOBDNCJHFLP()
	{
		if (float.TryParse(PlayerPrefs.GetString("LoungeCameraScaleSensity"), out var result))
		{
			ScaleSensity = result;
		}
		else
		{
			ScaleSensity = 0.1f;
		}
	}

	public void NICICHJDDCC()
	{
		string value = NearestDistanceZ + ";" + FarthestDistanceZ;
		PlayerPrefs.SetString("LoungeCameraScaleRange", value);
	}

	public void GPHFPPMPPHO(OMGODOJBKKM PDIEKMGFAGI)
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	public void MPBNIDGMMGN()
	{
		string value = VerticalRotateAngleRange.x + ";" + VerticalRotateAngleRange.y;
		PlayerPrefs.SetString("LoungeCameraVerticalRotationRange", value);
	}

	public void MEEEPCNDJBN(Vector3 HIBJHKBGELE, Vector3 DHGMFPJDFNG)
	{
		DJOLMCABCBB(HIBJHKBGELE);
		PEOBDILNGEF(DHGMFPJDFNG);
	}

	private void FHEMBEGBKKA()
	{
		ILNDBPPCKGH();
		HBEGNEPOFBC();
		MECABDOEBDF();
		MPBNIDGMMGN();
		NICICHJDDCC();
	}

	public static LoungeCameraController GMBACJEEACH(GameObject PJIBLJBPEAO)
	{
		LoungeCameraController loungeCameraController = PJIBLJBPEAO.GetComponent<LoungeCameraController>();
		if (loungeCameraController == null)
		{
			loungeCameraController = PJIBLJBPEAO.AddComponent<LoungeCameraController>();
		}
		return loungeCameraController;
	}

	protected void BICEMMFBHPA()
	{
	}

	public void Start()
	{
		this.ObserveEveryValueChanged((LoungeCameraController self) => self.JAFJKMHJDCG).Subscribe((float LMOJOLOLOCJ) =>
		{
			GJMDELOBJLN?.Invoke(LMOJOLOLOCJ);
		});
		LJCEGMNMCOC();
	}

	public void LHHHPKKHNPC()
	{
		string[] array = PlayerPrefs.GetString("LoungeCameraVerticalRotationRange").Split(FOLNGIKNDAM.BMJKGGMKMKC);
		if (float.TryParse(array[0], out var result))
		{
			VerticalRotateAngleRange.x = result;
		}
		else
		{
			VerticalRotateAngleRange.x = 10f;
		}
		if (float.TryParse(array[1], out var result2))
		{
			VerticalRotateAngleRange.y = result2;
		}
		else
		{
			VerticalRotateAngleRange.y = 10f;
		}
	}

	public void KNBGMMPIOMB()
	{
		if (ShowCameraRoot != null && HMJGBFDBIAE != null)
		{
			ShowCameraRoot.transform.position = KAONPOHPAOG;
			ShowCameraRoot.transform.eulerAngles = KODLGAGLEHA;
			HMJGBFDBIAE.transform.localPosition = new Vector3(0f, 0f, KGIOPJJPHML);
			HMJGBFDBIAE.transform.localEulerAngles = Vector3.zero;
			return;
		}
		Debug.LogError("休息室 相机回到初始状态失败");
		if (ShowCameraRoot == null)
		{
			Debug.LogError("检查是否有挂相机注视点");
		}
		else if (HMJGBFDBIAE == null)
		{
			Debug.LogError("检查相机注视点下是否有相机");
		}
	}

	protected void GELHCKHFBNI(float EIKCADFNADP)
	{
		if (ShowCameraRoot != null && HMJGBFDBIAE != null && isDebug)
		{
			float z = HMJGBFDBIAE.transform.localPosition.z;
			z += EIKCADFNADP * ScaleSensity;
			z = ((z < 0f - FarthestDistanceZ) ? (0f - FarthestDistanceZ) : z);
			z = ((z > 0f - NearestDistanceZ) ? (0f - NearestDistanceZ) : z);
			HMJGBFDBIAE.transform.localPosition = new Vector3(0f, 0f, z);
		}
	}

	private void HGMABEIMKEG()
	{
	}

	public void PEOBDILNGEF(Vector3 DHGMFPJDFNG)
	{
		if (ShowCameraRoot != null)
		{
			ShowCameraRoot.transform.eulerAngles = DHGMFPJDFNG;
		}
	}

	[CompilerGenerated]
	private void LFJMGJALPHI(float LMOJOLOLOCJ)
	{
		GJMDELOBJLN?.Invoke(LMOJOLOLOCJ);
	}

	public void GALHEAOOGBF(GameObject IIHMKDNGOAA)
	{
		ShowCameraRoot = IIHMKDNGOAA;
	}

	public void DBHIFDAFHDJ(OMGODOJBKKM PDIEKMGFAGI)
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}
}
