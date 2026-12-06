using UnityEngine;
using UnityEngine.EventSystems;

namespace Hocold;

public class HocoldJoyStick : JoystickBase, IPointerDownHandler, IEventSystemHandler, IDragHandler, IPointerUpHandler
{
	private int CFINCANEPGB = int.MinValue;

	public RectTransform dotGrey;

	public RectTransform dotOrange;

	public RectTransform joyStickGameObject;

	private RectTransform NLGHNHHHONL;

	private RectTransform AJEODDCKAGE;

	private Vector3 KFHEEMFJMJP;

	private Vector2 ACEDCBDGEDK;

	private bool HJKKMHAPLAN;

	public uint movwMaxRadius = 100u;

	[Range(0f, 1f)]
	public float smallMoveRatio = 0.7f;

	[Range(0f, 1f)]
	public float bigMoveRatio = 0.5f;

	private Camera CHDILGJOOFN;

	public bool OCIOEKODNBC => CFINCANEPGB != int.MinValue;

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

	void IPointerDownHandler.OnPointerDown(PointerEventData IKDKPBFGCLO)
	{
		if (IKDKPBFGCLO.pointerId >= -1 && !OCIOEKODNBC)
		{
			CFINCANEPGB = IKDKPBFGCLO.pointerId;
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

	private void CLGIGBJFFBF(DNJBEJGCEKM IHIJNGMLPPK)
	{
		CFINCANEPGB = int.MinValue;
		joyStickGameObject.gameObject.SetActive(value: false);
		joyStickGameObject.localPosition = KFHEEMFJMJP;
		dotGrey.gameObject.SetActive(value: true);
		NLGHNHHHONL.gameObject.SetActive(value: false);
		dotOrange.localPosition = Vector3.zero;
	}

	private void Awake()
	{
		HJKKMHAPLAN = true;
		AJEODDCKAGE = joyStickGameObject.parent.GetComponent<RectTransform>();
		NLGHNHHHONL = dotOrange.parent.GetComponent<RectTransform>();
		KNCCAHNFCIP(null);
		joyStickGameObject.gameObject.SetActive(value: false);
		joyStickGameObject.localPosition = KFHEEMFJMJP;
		dotGrey.gameObject.SetActive(value: true);
		NLGHNHHHONL.gameObject.SetActive(value: false);
	}

	private void OnApplicationPause(bool KCILNKKMMAA)
	{
	}

	private void KNCCAHNFCIP(DNJBEJGCEKM IHIJNGMLPPK)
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
			OnValueChanged.Invoke(normalized);
		}
	}

	public void OnDestroy()
	{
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
		}
	}
}
