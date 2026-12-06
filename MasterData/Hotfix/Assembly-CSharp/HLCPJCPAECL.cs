using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class HLCPJCPAECL
{
	[Flags]
	public enum CGOCOBDBGDC
	{
		kNone = 0,
		kForward = 1,
		kBack = 2,
		kLeft = 4,
		kRight = 8
	}

	private Camera NBKOHMKKJII;

	private Vector3 JOCGDIPOMPL;

	private Vector3 FHDFHKEHMFL;

	private Vector3 KJHBGFCCFCE;

	private Quaternion LLKOLAIIBDB;

	private Vector3 OPADFCOKLIM;

	private Vector2 HCBPJENGBJG;

	private float OGLKEKGIPAH;

	public float EOPBNLEPEJE;

	private Vector3 ADNNHKGDPGC = Vector3.zero;

	[CompilerGenerated]
	private bool ODEHJNPGACJ__BackingField;

	public bool OLNJLCGMCGL
	{
		[CompilerGenerated]
		get
		{
			return ODEHJNPGACJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ODEHJNPGACJ__BackingField = value;
		}
	}

	private void PIPEKLFNOLG(DNJBEJGCEKM IHIJNGMLPPK)
	{
		bool iMBDBDFDNLH = (bool)IHIJNGMLPPK.PGLIFEADPLM;
		OLNJLCGMCGL = iMBDBDFDNLH;
	}

	private void JPEJKLPOGCP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		OLNJLCGMCGL = true;
	}

	public void NPAPANEAGIO(Camera NBKOHMKKJII, Vector2 KPPBENJHOAO, float DHGMFPJDFNG)
	{
		OGLKEKGIPAH = DHGMFPJDFNG;
		this.NBKOHMKKJII = NBKOHMKKJII;
		Transform transform = NBKOHMKKJII.transform;
		KJHBGFCCFCE = transform.forward;
		LLKOLAIIBDB = transform.rotation;
		OPADFCOKLIM = transform.position;
		FHDFHKEHMFL = GHPGJAFGAKD(KPPBENJHOAO);
		JOCGDIPOMPL = GHPGJAFGAKD(new Vector2((float)Screen.width * 0.5f, (float)Screen.height * 0.5f));
		FHDFHKEHMFL -= JOCGDIPOMPL;
	}

	public bool OOOJPFKLHJD(ref Vector3 IEELGIJIDAL, bool LHKCDPBEJFI, Transform NBKOHMKKJII, float AANEOANGHGB)
	{
		if (OLNJLCGMCGL)
		{
			return false;
		}
		bool flag = !Singleton<OGNDAJIEOHA>.Instance.ENGPICKCHCL.LENNFEDODFI(OBNOPBOOFPD.Camera);
		CGOCOBDBGDC cGOCOBDBGDC = CGOCOBDBGDC.kNone;
		Vector2 vector = GFInput.mousePosition;
		if (KBEBLHEANKM.JMCMDBIOGOP())
		{
			return false;
		}
		if (vector.y > (float)(Screen.height - GlobalConfig.Instance.screenEdgeSize) && vector.y < (float)(Screen.height + GlobalConfig.Instance.screenEdgeSize))
		{
			cGOCOBDBGDC |= CGOCOBDBGDC.kForward;
		}
		else if (vector.y < (float)GlobalConfig.Instance.screenEdgeSize && vector.y > (float)(-GlobalConfig.Instance.screenEdgeSize))
		{
			cGOCOBDBGDC |= CGOCOBDBGDC.kBack;
		}
		if (vector.x > (float)(Screen.width - GlobalConfig.Instance.screenEdgeSize) && vector.x < (float)(Screen.width + GlobalConfig.Instance.screenEdgeSize))
		{
			cGOCOBDBGDC |= CGOCOBDBGDC.kRight;
		}
		else if (vector.x < (float)GlobalConfig.Instance.screenEdgeSize && vector.x > (float)(-GlobalConfig.Instance.screenEdgeSize))
		{
			cGOCOBDBGDC |= CGOCOBDBGDC.kLeft;
		}
		if (!Screen.fullScreen)
		{
			cGOCOBDBGDC = CGOCOBDBGDC.kNone;
		}
		if (GlobalConfig.Instance.translationHotKeyEnabled && cGOCOBDBGDC == CGOCOBDBGDC.kNone && !flag)
		{
			if (Input.GetKey(GlobalConfig.Instance.forwardKeyCode) || Input.GetKey(KeyCode.UpArrow))
			{
				cGOCOBDBGDC |= CGOCOBDBGDC.kForward;
			}
			if (Input.GetKey(GlobalConfig.Instance.backKeyCode) || Input.GetKey(KeyCode.DownArrow))
			{
				cGOCOBDBGDC |= CGOCOBDBGDC.kBack;
			}
			if (Input.GetKey(GlobalConfig.Instance.leftKeyCode) || Input.GetKey(KeyCode.LeftArrow))
			{
				cGOCOBDBGDC |= CGOCOBDBGDC.kLeft;
			}
			if (Input.GetKey(GlobalConfig.Instance.rightKeyCode) || Input.GetKey(KeyCode.RightArrow))
			{
				cGOCOBDBGDC |= CGOCOBDBGDC.kRight;
			}
		}
		if ((cGOCOBDBGDC != CGOCOBDBGDC.kNone) & LHKCDPBEJFI)
		{
			ADNNHKGDPGC = Vector3.zero;
			if (cGOCOBDBGDC.BEBNEFOFODJ(CGOCOBDBGDC.kForward) && !cGOCOBDBGDC.BEBNEFOFODJ(CGOCOBDBGDC.kBack))
			{
				Vector3 forward = NBKOHMKKJII.forward;
				forward.y = 0f;
				ADNNHKGDPGC += forward.normalized;
			}
			else if (!cGOCOBDBGDC.BEBNEFOFODJ(CGOCOBDBGDC.kForward) && cGOCOBDBGDC.BEBNEFOFODJ(CGOCOBDBGDC.kBack))
			{
				Vector3 forward2 = NBKOHMKKJII.forward;
				forward2.y = 0f;
				ADNNHKGDPGC -= forward2.normalized;
			}
			if (cGOCOBDBGDC.BEBNEFOFODJ(CGOCOBDBGDC.kRight) && !cGOCOBDBGDC.BEBNEFOFODJ(CGOCOBDBGDC.kLeft))
			{
				Vector3 right = NBKOHMKKJII.right;
				right.y = 0f;
				ADNNHKGDPGC += right.normalized;
			}
			else if (!cGOCOBDBGDC.BEBNEFOFODJ(CGOCOBDBGDC.kRight) && cGOCOBDBGDC.BEBNEFOFODJ(CGOCOBDBGDC.kLeft))
			{
				Vector3 right2 = NBKOHMKKJII.right;
				right2.y = 0f;
				ADNNHKGDPGC -= right2.normalized;
			}
			EOPBNLEPEJE = Mathf.Clamp01(EOPBNLEPEJE + AANEOANGHGB / GlobalConfig.Instance.translationEasingStartDuration);
			Vector3 vector2 = ADNNHKGDPGC.normalized * (AANEOANGHGB * GlobalConfig.Instance.translationStartCurve.Evaluate(EOPBNLEPEJE) * GlobalConfig.Instance.translationMaxSpeed);
			IEELGIJIDAL += vector2;
		}
		else if (LHKCDPBEJFI)
		{
			EOPBNLEPEJE = Mathf.Clamp01(EOPBNLEPEJE - AANEOANGHGB / GlobalConfig.Instance.translationEasingEndDuration);
			if (EOPBNLEPEJE > 0f)
			{
				Vector3 vector3 = ADNNHKGDPGC.normalized * (AANEOANGHGB * GlobalConfig.Instance.translationEndCurve.Evaluate(EOPBNLEPEJE) * GlobalConfig.Instance.translationMaxSpeed);
				IEELGIJIDAL += vector3;
			}
		}
		else
		{
			EOPBNLEPEJE = 0f;
		}
		return EOPBNLEPEJE > 0f;
	}

	private void BKMPHPDCINM(DNJBEJGCEKM IHIJNGMLPPK)
	{
		OLNJLCGMCGL = false;
	}

	public void BJBFLKCMOIG(Camera NBKOHMKKJII, Vector2 KPPBENJHOAO, Vector3 IELCECJECBE)
	{
		this.NBKOHMKKJII = NBKOHMKKJII;
		Transform transform = NBKOHMKKJII.transform;
		KJHBGFCCFCE = transform.forward;
		LLKOLAIIBDB = transform.rotation;
		OPADFCOKLIM = transform.position;
		FHDFHKEHMFL = GHPGJAFGAKD(KPPBENJHOAO);
		JOCGDIPOMPL = IELCECJECBE;
	}

	public HLCPJCPAECL(bool HACOGMHEFEM = false, bool FEHOHIKHBAL = false)
	{
		HCBPJENGBJG = new Vector2((!HACOGMHEFEM) ? 1 : (-1), (!FEHOHIKHBAL) ? 1 : (-1));
		Singleton<MessageSystemEx>.Instance.AddListener(101115u, JPEJKLPOGCP);
		Singleton<MessageSystemEx>.Instance.AddListener(101141u, BKMPHPDCINM);
		Singleton<MessageSystemEx>.Instance.AddListener(101142u, JPEJKLPOGCP);
		Singleton<MessageSystemEx>.Instance.AddListener(101143u, BKMPHPDCINM);
		Singleton<MessageSystemEx>.Instance.AddListener(101214u, PIPEKLFNOLG);
	}

	public float OIDALJBPLMD(float MBHJNKJFEFG, float JJMFDGMBAJI, float HFPGPHJPJNK, float PHIKECOFBJP)
	{
		if (OLNJLCGMCGL)
		{
			return 0f;
		}
		float num = 120f;
		return Mathf.Clamp(MBHJNKJFEFG + JJMFDGMBAJI * num / (float)Screen.height, HFPGPHJPJNK, PHIKECOFBJP);
	}

	public float GJJIDDNKKEG(Vector2 KPPBENJHOAO)
	{
		Vector3 vector = GHPGJAFGAKD(KPPBENJHOAO);
		return OGLKEKGIPAH + GLOHNDDICHG.OEOEOIIONHD(FHDFHKEHMFL, vector - JOCGDIPOMPL);
	}

	public Vector3 JHHKBEGIHCL(Vector2 KPPBENJHOAO)
	{
		if (OLNJLCGMCGL)
		{
			return JOCGDIPOMPL;
		}
		Vector3 vector = GHPGJAFGAKD(KPPBENJHOAO) - FHDFHKEHMFL;
		vector.x *= HCBPJENGBJG.x;
		vector.z *= HCBPJENGBJG.y;
		return JOCGDIPOMPL - vector;
	}

	public Vector3 CLCCMFOBNME(Vector2 MAFGBGEHLBJ)
	{
		if (OLNJLCGMCGL)
		{
			return JOCGDIPOMPL;
		}
		Vector3 vector = new Vector3(MAFGBGEHLBJ.x, 0f, MAFGBGEHLBJ.y);
		return JOCGDIPOMPL += vector;
	}

	public void FPCFHDCJEIK(Camera NBKOHMKKJII, Vector3 IELCECJECBE)
	{
		this.NBKOHMKKJII = NBKOHMKKJII;
		Transform transform = NBKOHMKKJII.transform;
		KJHBGFCCFCE = transform.forward;
		LLKOLAIIBDB = transform.rotation;
		OPADFCOKLIM = transform.position;
		JOCGDIPOMPL = IELCECJECBE;
	}

	~HLCPJCPAECL()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(101115u, JPEJKLPOGCP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101141u, BKMPHPDCINM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101142u, JPEJKLPOGCP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101143u, BKMPHPDCINM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101214u, PIPEKLFNOLG);
	}

	public Vector2 GMMOLLLLLEC(float BDBADHNFEKG, float OKAIBLABKNI, Vector2 CMHNBBFFCJL, float HFPGPHJPJNK, float PHIKECOFBJP, float OJLCGKNNBPI, float MGMOMCOKFMG)
	{
		if (OLNJLCGMCGL)
		{
			return Vector2.zero;
		}
		BDBADHNFEKG = OIDALJBPLMD(BDBADHNFEKG, CMHNBBFFCJL.y, HFPGPHJPJNK, PHIKECOFBJP);
		float num = AJOOKCLJMAP.PPGBFFEELMB(CMHNBBFFCJL.x);
		OKAIBLABKNI = ((DOIAAKIFOEE.FPGMLHJBCMP != 0) ? (OKAIBLABKNI - Mathf.Sign(CMHNBBFFCJL.x) * num) : (OKAIBLABKNI + Mathf.Sign(CMHNBBFFCJL.x) * num));
		OKAIBLABKNI = (OKAIBLABKNI % 360f + 360f) % 360f;
		OKAIBLABKNI = Mathf.Clamp(OKAIBLABKNI, OJLCGKNNBPI, MGMOMCOKFMG);
		return new Vector2(BDBADHNFEKG, OKAIBLABKNI);
	}

	private Vector3 GHPGJAFGAKD(Vector2 HPAFDLBKJEA, float KLCPEBDGJAM = 0f)
	{
		if (NBKOHMKKJII == null)
		{
			return Vector3.zero;
		}
		float num = HPAFDLBKJEA.y / (float)Screen.height;
		float num2 = HPAFDLBKJEA.x / (float)Screen.width;
		Vector3 vector;
		Vector3 vector2;
		if (NBKOHMKKJII.orthographic || !NBKOHMKKJII.usePhysicalProperties)
		{
			float num3 = (NBKOHMKKJII.orthographic ? NBKOHMKKJII.orthographicSize : Mathf.Tan(NBKOHMKKJII.fieldOfView * ((float)Math.PI / 180f) * 0.5f));
			float x = num3 * (float)Screen.width / (float)Screen.height * (2f * num2 - 1f);
			float y = num3 * (2f * num - 1f);
			vector = (NBKOHMKKJII.orthographic ? KJHBGFCCFCE : (LLKOLAIIBDB * new Vector3(x, y, 1f)));
			if (vector.y == 0f)
			{
				return Vector3.zero;
			}
			vector2 = (NBKOHMKKJII.orthographic ? (OPADFCOKLIM + LLKOLAIIBDB * new Vector3(x, y, 0f)) : OPADFCOKLIM);
		}
		else
		{
			float x2 = NBKOHMKKJII.sensorSize.x;
			float num4 = x2 * (float)Screen.height / (float)Screen.width;
			float x3 = x2 * (2f * (num2 + NBKOHMKKJII.lensShift.x) - 1f);
			float y2 = num4 * (2f * num - 1f) + NBKOHMKKJII.lensShift.y * NBKOHMKKJII.sensorSize.y * 2f;
			vector = LLKOLAIIBDB * new Vector3(x3, y2, 100f);
			if (vector.y == 0f)
			{
				return Vector3.zero;
			}
			vector2 = OPADFCOKLIM;
		}
		return vector2 + vector * ((KLCPEBDGJAM - vector2.y) / vector.y);
	}
}
