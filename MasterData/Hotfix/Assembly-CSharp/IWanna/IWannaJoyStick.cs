using UnityEngine;
using UnityEngine.EventSystems;

namespace IWanna;

public class IWannaJoyStick : JoystickBase, IPointerDownHandler, IEventSystemHandler, IDragHandler, IPointerUpHandler
{
	public static IWannaJoyStick Instance;

	private int CFINCANEPGB = int.MinValue;

	public RectTransform dotGrey;

	public RectTransform dotOrange;

	public RectTransform joyStickGameObject;

	private RectTransform NLGHNHHHONL;

	public RectTransform leftHighlight;

	public RectTransform rightHighlight;

	private RectTransform AJEODDCKAGE;

	private Vector3 KFHEEMFJMJP;

	private Vector2 ACEDCBDGEDK;

	private bool HJKKMHAPLAN;

	public uint movwMaxRadius = 100u;

	[Range(0f, 1f)]
	public float smallMoveRatio = 0.7f;

	[Range(0f, 1f)]
	public float bigMoveRatio = 0.5f;

	private Vector2 HKPJNHDBKGL = Vector2.zero;

	private Camera CHDILGJOOFN;

	public bool OCIOEKODNBC => CFINCANEPGB != int.MinValue;

	public bool CAFLFBKFPLM => OCIOEKODNBC;

	private Camera NPDMJDHNAMK
	{
		get
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		}
	}

	private void OnApplicationFocus(bool FACMABGMPMI)
	{
	}

	private void OnDisable()
	{
		Instance = null;
	}

	public float JBKLKMMBJJD()
	{
		return HKPJNHDBKGL.x;
	}

	public void OnDestroy()
	{
	}

	private void OnApplicationPause(bool KCILNKKMMAA)
	{
	}

	void IDragHandler.OnDrag(PointerEventData IKDKPBFGCLO)
	{
		if (CFINCANEPGB == IKDKPBFGCLO.pointerId)
		{
			Vector2 vector = IKDKPBFGCLO.position - ACEDCBDGEDK;
			Vector2 normalized = vector.normalized;
			Vector2 screenPoint = ((vector.sqrMagnitude > (float)(movwMaxRadius * movwMaxRadius)) ? (ACEDCBDGEDK + normalized * movwMaxRadius) : IKDKPBFGCLO.position);
			Vector2.SignedAngle(Vector2.up, normalized);
			RectTransformUtility.ScreenPointToLocalPointInRectangle(NLGHNHHHONL, screenPoint, NPDMJDHNAMK, out var localPoint);
			dotOrange.localPosition = localPoint;
			HKPJNHDBKGL = normalized;
			OnValueChanged.Invoke(normalized);
			leftHighlight.KJKHOEOBEPE(normalized.x < 0f);
			rightHighlight.KJKHOEOBEPE(normalized.x >= 0f);
		}
	}

	private void OnEnable()
	{
		Instance = this;
	}

	private void Awake()
	{
		HJKKMHAPLAN = true;
		AJEODDCKAGE = joyStickGameObject.parent.GetComponent<RectTransform>();
		NLGHNHHHONL = dotOrange.parent.GetComponent<RectTransform>();
		KNCCAHNFCIP();
		joyStickGameObject.gameObject.SetActive(value: false);
		joyStickGameObject.localPosition = KFHEEMFJMJP;
		dotGrey.gameObject.SetActive(value: true);
		NLGHNHHHONL.gameObject.SetActive(value: false);
		HKPJNHDBKGL = Vector2.zero;
	}

	private void CLGIGBJFFBF()
	{
		CFINCANEPGB = int.MinValue;
		joyStickGameObject.gameObject.SetActive(value: false);
		joyStickGameObject.localPosition = KFHEEMFJMJP;
		dotGrey.gameObject.SetActive(value: true);
		NLGHNHHHONL.gameObject.SetActive(value: false);
		dotOrange.localPosition = Vector3.zero;
		HKPJNHDBKGL = Vector2.zero;
	}

	public void Reset()
	{
		if (HJKKMHAPLAN)
		{
			joyStickGameObject.gameObject.SetActive(value: false);
			joyStickGameObject.localPosition = KFHEEMFJMJP;
			dotGrey.gameObject.SetActive(value: true);
			NLGHNHHHONL.gameObject.SetActive(value: false);
			CFINCANEPGB = int.MinValue;
			HKPJNHDBKGL = Vector2.zero;
			leftHighlight.KJKHOEOBEPE(JLDANEKNAAH: false);
			rightHighlight.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	void IPointerDownHandler.OnPointerDown(PointerEventData IKDKPBFGCLO)
	{
		if (IKDKPBFGCLO.pointerId >= -1 && !OCIOEKODNBC)
		{
			CFINCANEPGB = IKDKPBFGCLO.pointerId;
			HKPJNHDBKGL = Vector2.zero;
			dotGrey.gameObject.SetActive(value: false);
			KFHEEMFJMJP = joyStickGameObject.localPosition;
			ACEDCBDGEDK = IKDKPBFGCLO.position;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(AJEODDCKAGE, ACEDCBDGEDK, NPDMJDHNAMK, out var localPoint);
			joyStickGameObject.localPosition = localPoint;
			joyStickGameObject.gameObject.SetActive(value: true);
			RectTransformUtility.ScreenPointToLocalPointInRectangle(NLGHNHHHONL, ACEDCBDGEDK, NPDMJDHNAMK, out var localPoint2);
			dotOrange.localPosition = localPoint2;
			NLGHNHHHONL.gameObject.SetActive(value: true);
			OnPointerDown.Invoke(Vector2.zero);
		}
	}

	void IPointerUpHandler.OnPointerUp(PointerEventData IKDKPBFGCLO)
	{
		if (CFINCANEPGB == IKDKPBFGCLO.pointerId)
		{
			CFINCANEPGB = int.MinValue;
			Reset();
			Vector2 normalized = (IKDKPBFGCLO.position - ACEDCBDGEDK).normalized;
			OnPointerUp.Invoke(normalized);
		}
	}

	private void KNCCAHNFCIP()
	{
	}
}
