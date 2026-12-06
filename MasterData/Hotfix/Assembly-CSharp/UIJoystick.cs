using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIJoystick : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IDragHandler, IPointerUpHandler
{
	private RectTransform ILKJMGLLLAJ;

	private RectTransform NMLBEEDEFAK;

	private Image JEKEBALMFGM;

	private Image BGDHCEPALGE;

	private float PLNBBDBPFCI;

	private float LJDPJKFBAAM;

	private bool GCNDMMGJBHC;

	private Vector2 KMLEACGJLPK;

	[CompilerGenerated]
	private Vector2 NEEBBMGPBFL__BackingField;

	public Vector2 DNKINNAGKKE
	{
		[CompilerGenerated]
		get
		{
			return NEEBBMGPBFL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NEEBBMGPBFL__BackingField = value;
		}
	}

	public void LPGHBBNLIFA(RectTransform FHPEIBHNCNJ, RectTransform CENCAOEDONG, float KKLLNAOJDIL, Image JDCOHPIGGPM, Image CGALHDLHCPB)
	{
		ILKJMGLLLAJ = FHPEIBHNCNJ;
		NMLBEEDEFAK = CENCAOEDONG;
		JEKEBALMFGM = JDCOHPIGGPM;
		BGDHCEPALGE = CGALHDLHCPB;
		PLNBBDBPFCI = Mathf.Max(KKLLNAOJDIL, 1f);
		LJDPJKFBAAM = ((NMLBEEDEFAK != null) ? Mathf.Max(KKLLNAOJDIL - NMLBEEDEFAK.sizeDelta.x * 0.5f, 0f) : KKLLNAOJDIL);
	}

	public void OnPointerUp(PointerEventData IKDKPBFGCLO)
	{
		GCNDMMGJBHC = false;
		FPJAMOLLBHO(BMOHPPJLGFH: false);
		DNKINNAGKKE = Vector2.zero;
	}

	private void KHHAIAPMDAF(PointerEventData IKDKPBFGCLO)
	{
		if (!(ILKJMGLLLAJ == null) && RectTransformUtility.ScreenPointToLocalPointInRectangle(ILKJMGLLLAJ, IKDKPBFGCLO.position, IKDKPBFGCLO.pressEventCamera, out var localPoint))
		{
			Vector2 iMBDBDFDNLH = localPoint / PLNBBDBPFCI;
			if (iMBDBDFDNLH.sqrMagnitude > 1f)
			{
				iMBDBDFDNLH = iMBDBDFDNLH.normalized;
			}
			DNKINNAGKKE = iMBDBDFDNLH;
		}
	}

	private void OnDisable()
	{
		GCNDMMGJBHC = false;
		DNKINNAGKKE = Vector2.zero;
	}

	private void FPJAMOLLBHO(bool BMOHPPJLGFH)
	{
		if (JEKEBALMFGM != null)
		{
			JEKEBALMFGM.color = (BMOHPPJLGFH ? new Color(1.2f, 1.3f, 1.45f, 1f) : Color.white);
		}
		if (BGDHCEPALGE != null)
		{
			BGDHCEPALGE.color = (BMOHPPJLGFH ? new Color(1.7f, 1.95f, 2.4f, 1f) : Color.white);
		}
	}

	public UIJoystick()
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

	public void OnPointerDown(PointerEventData IKDKPBFGCLO)
	{
		GCNDMMGJBHC = true;
		FPJAMOLLBHO(BMOHPPJLGFH: true);
		KHHAIAPMDAF(IKDKPBFGCLO);
	}

	public void OnDrag(PointerEventData IKDKPBFGCLO)
	{
		KHHAIAPMDAF(IKDKPBFGCLO);
	}

	private void Update()
	{
		if (NMLBEEDEFAK == null)
		{
			return;
		}
		if (GCNDMMGJBHC)
		{
			KMLEACGJLPK = DNKINNAGKKE * LJDPJKFBAAM;
		}
		else if (KMLEACGJLPK != Vector2.zero)
		{
			KMLEACGJLPK = Vector2.Lerp(KMLEACGJLPK, Vector2.zero, Time.unscaledDeltaTime * 16f);
			if (KMLEACGJLPK.sqrMagnitude < 0.01f)
			{
				KMLEACGJLPK = Vector2.zero;
			}
		}
		NMLBEEDEFAK.anchoredPosition = KMLEACGJLPK;
	}
}
