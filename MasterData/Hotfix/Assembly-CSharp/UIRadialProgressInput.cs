using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class UIRadialProgressInput : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IDragHandler, IPointerUpHandler
{
	[SerializeField]
	[Header("输入区域")]
	private RectTransform inputRoot;

	[Header("角度设置")]
	[Tooltip("角度修正,默认 -90 表示把正上方当作 0 度")]
	[SerializeField]
	private float angleOffset = -90f;

	[Tooltip("进度 0 的起始角度,配合 angleOffset 使用，默认 0 表示从正上方开始")]
	[SerializeField]
	private float startAngle;

	[SerializeField]
	[Tooltip("是否顺时针增加进度")]
	private bool clockwise = true;

	[SerializeField]
	[Tooltip("中心死区半径，避免点到圆心时角度抖动")]
	[Header("输入过滤")]
	private float deadZoneRadius = 5f;

	[SerializeField]
	[Tooltip("拖拽时是否将累计进度限制在一圈内；点击定位不受影响")]
	private bool limitDragToOneCircle;

	[Header("事件")]
	public UnityEvent<float> OnProgressChanged;

	[CompilerGenerated]
	private float LOCHEKIGDCP__BackingField;

	[CompilerGenerated]
	private float DNAKDIMMFHC__BackingField;

	[CompilerGenerated]
	private bool CKFJLHEFAFB__BackingField;

	[CompilerGenerated]
	private int ICCCGBFJJPC__BackingField;

	private bool DGEINHGOFPA;

	private float BOLGIJGLGEN;

	public float NAEJIDJEDKH
	{
		[CompilerGenerated]
		get
		{
			return LOCHEKIGDCP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LOCHEKIGDCP__BackingField = value;
		}
	}

	public float FNFLMGIEILM
	{
		[CompilerGenerated]
		get
		{
			return DNAKDIMMFHC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DNAKDIMMFHC__BackingField = value;
		}
	}

	public bool JKJPIGNMGBG
	{
		[CompilerGenerated]
		get
		{
			return CKFJLHEFAFB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CKFJLHEFAFB__BackingField = value;
		}
	}

	public int MLJGAPHPCKC
	{
		[CompilerGenerated]
		get
		{
			return ICCCGBFJJPC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ICCCGBFJJPC__BackingField = value;
		}
	}

	public void OnPointerDown(PointerEventData IKDKPBFGCLO)
	{
		JKJPIGNMGBG = true;
		if (!LIKAKKNCPHE(IKDKPBFGCLO, out var FHBKBEFAEFF))
		{
			DGEINHGOFPA = false;
			return;
		}
		MJKMIMKENOA(FHBKBEFAEFF);
		BOLGIJGLGEN = FHBKBEFAEFF;
		DGEINHGOFPA = true;
	}

	public void OnPointerUp(PointerEventData IKDKPBFGCLO)
	{
		JKJPIGNMGBG = false;
		DGEINHGOFPA = false;
	}

	public void INFDFPFJLGJ(float CDDIJBKAPEL = 0f)
	{
		startAngle = CDDIJBKAPEL;
		EFNODPDPDBH(0f);
	}

	public void CBOLAIGEPPC(bool DOPNDNCHIAB)
	{
		limitDragToOneCircle = DOPNDNCHIAB;
		DGEINHGOFPA = false;
	}

	private float MLNGOLPKPKL(float DHGMFPJDFNG)
	{
		while (DHGMFPJDFNG > 180f)
		{
			DHGMFPJDFNG -= 360f;
		}
		while (DHGMFPJDFNG <= -180f)
		{
			DHGMFPJDFNG += 360f;
		}
		return DHGMFPJDFNG;
	}

	public void GLFENEFBKDO(Vector2 IFGJNIKONIP, bool GCMCMBLPEDL = true)
	{
		if (PMJIAJICBAJ(IFGJNIKONIP, out var DHGMFPJDFNG))
		{
			MJKMIMKENOA(DHGMFPJDFNG, GCMCMBLPEDL);
		}
	}

	private void Awake()
	{
		if (inputRoot == null)
		{
			inputRoot = transform as RectTransform;
		}
		EFNODPDPDBH(0f, GCMCMBLPEDL: false);
	}

	private bool LIKAKKNCPHE(PointerEventData IKDKPBFGCLO, out float FHBKBEFAEFF)
	{
		FHBKBEFAEFF = 0f;
		if (inputRoot == null)
		{
			return false;
		}
		if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(inputRoot, IKDKPBFGCLO.position, IKDKPBFGCLO.pressEventCamera, out var localPoint))
		{
			return false;
		}
		return PMJIAJICBAJ(localPoint, out FHBKBEFAEFF);
	}

	private void PEMMABCAAJB(float DEFOAMHMDLH, float DHGMFPJDFNG, bool GCMCMBLPEDL)
	{
		DEFOAMHMDLH = Mathf.Clamp01(DEFOAMHMDLH);
		DHGMFPJDFNG = MLNGOLPKPKL(DHGMFPJDFNG);
		if (!Mathf.Approximately(NAEJIDJEDKH, DEFOAMHMDLH) || !Mathf.Approximately(FNFLMGIEILM, DHGMFPJDFNG))
		{
			NAEJIDJEDKH = DEFOAMHMDLH;
			FNFLMGIEILM = DHGMFPJDFNG;
			MLJGAPHPCKC++;
			if (GCMCMBLPEDL)
			{
				OnProgressChanged?.Invoke(NAEJIDJEDKH);
			}
		}
	}

	private void ADOHPKGDNIA(float FHBKBEFAEFF)
	{
		float num = Mathf.DeltaAngle(BOLGIJGLGEN, FHBKBEFAEFF);
		float num2 = (clockwise ? (0f - num) : num) / 360f;
		EFNODPDPDBH(Mathf.Clamp01(NAEJIDJEDKH + num2));
	}

	public void EFNODPDPDBH(float DEFOAMHMDLH, bool GCMCMBLPEDL = true)
	{
		DEFOAMHMDLH = Mathf.Clamp01(DEFOAMHMDLH);
		float num = DEFOAMHMDLH * 360f;
		float dHGMFPJDFNG = (clockwise ? (startAngle - num) : (startAngle + num));
		dHGMFPJDFNG = MLNGOLPKPKL(dHGMFPJDFNG);
		PEMMABCAAJB(DEFOAMHMDLH, dHGMFPJDFNG, GCMCMBLPEDL);
	}

	public void MJKMIMKENOA(float DHGMFPJDFNG, bool GCMCMBLPEDL = true)
	{
		float num = ((!clockwise) ? Mathf.Repeat(DHGMFPJDFNG - startAngle, 360f) : Mathf.Repeat(startAngle - DHGMFPJDFNG, 360f));
		float dEFOAMHMDLH = num / 360f;
		PEMMABCAAJB(dEFOAMHMDLH, DHGMFPJDFNG, GCMCMBLPEDL);
	}

	public float NLLPELMBOHJ(float DEFOAMHMDLH)
	{
		DEFOAMHMDLH = Mathf.Clamp01(DEFOAMHMDLH);
		float num = DEFOAMHMDLH * 360f;
		float dHGMFPJDFNG = (clockwise ? (startAngle - num) : (startAngle + num));
		return MLNGOLPKPKL(dHGMFPJDFNG);
	}

	private bool PMJIAJICBAJ(Vector2 IFGJNIKONIP, out float DHGMFPJDFNG)
	{
		DHGMFPJDFNG = 0f;
		if (IFGJNIKONIP.sqrMagnitude <= deadZoneRadius * deadZoneRadius)
		{
			return false;
		}
		DHGMFPJDFNG = Mathf.Atan2(IFGJNIKONIP.y, IFGJNIKONIP.x) * 57.29578f;
		DHGMFPJDFNG = MLNGOLPKPKL(DHGMFPJDFNG + angleOffset);
		return true;
	}

	public void OnDrag(PointerEventData IKDKPBFGCLO)
	{
		if (LIKAKKNCPHE(IKDKPBFGCLO, out var FHBKBEFAEFF))
		{
			if (limitDragToOneCircle && DGEINHGOFPA)
			{
				ADOHPKGDNIA(FHBKBEFAEFF);
			}
			else
			{
				MJKMIMKENOA(FHBKBEFAEFF);
			}
			BOLGIJGLGEN = FHBKBEFAEFF;
			DGEINHGOFPA = true;
		}
	}
}
