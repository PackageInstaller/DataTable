using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.EventSystems;

public class DarkJoystick : JoystickBase, IPointerDownHandler, IEventSystemHandler, IDragHandler, IPointerUpHandler
{
	private int CFINCANEPGB = int.MinValue;

	public RectTransform dotGrey;

	public RectTransform dotOrange;

	public RectTransform smallOrangeRing;

	public RectTransform bigOrangeRing;

	public RectTransform joyStickGameObject;

	private RectTransform NLGHNHHHONL;

	private RectTransform AJEODDCKAGE;

	private Vector3 KFHEEMFJMJP;

	private Vector2 ACEDCBDGEDK;

	public uint movwMaxRadius = 100u;

	[Range(0f, 1f)]
	public float smallMoveRatio = 0.7f;

	[Range(0f, 1f)]
	public float bigMoveRatio = 0.5f;

	private Camera CHDILGJOOFN;

	[SerializeField]
	private bool useMoveThreshold = true;

	[SerializeField]
	private float moveThreshold = 20f;

	private bool OPCDGLLEOHL;

	public bool OCIOEKODNBC => CFINCANEPGB != int.MinValue;

	private Camera NPDMJDHNAMK
	{
		get
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		}
	}

	void IPointerUpHandler.OnPointerUp(PointerEventData IKDKPBFGCLO)
	{
		if (CFINCANEPGB == IKDKPBFGCLO.pointerId)
		{
			CFINCANEPGB = int.MinValue;
			OPCDGLLEOHL = false;
			joyStickGameObject.gameObject.SetActive(value: false);
			joyStickGameObject.localPosition = KFHEEMFJMJP;
			dotGrey.gameObject.SetActive(value: true);
			NLGHNHHHONL.gameObject.SetActive(value: false);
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
		smallOrangeRing.localPosition = Vector3.zero;
		bigOrangeRing.localPosition = Vector3.zero;
		OPCDGLLEOHL = false;
	}

	public void OnDestroy()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000079u, CLGIGBJFFBF);
	}

	private void OnApplicationPause(bool KCILNKKMMAA)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1000079u, null);
	}

	void IDragHandler.OnDrag(PointerEventData IKDKPBFGCLO)
	{
		if (CFINCANEPGB == IKDKPBFGCLO.pointerId)
		{
			Vector2 vector = IKDKPBFGCLO.position - ACEDCBDGEDK;
			OPCDGLLEOHL = true;
			Vector2 normalized = vector.normalized;
			float sqrMagnitude = vector.sqrMagnitude;
			Vector2 screenPoint = ((sqrMagnitude > (float)(movwMaxRadius * movwMaxRadius)) ? (ACEDCBDGEDK + normalized * movwMaxRadius) : IKDKPBFGCLO.position);
			float z = Vector2.SignedAngle(Vector2.up, normalized);
			smallOrangeRing.localRotation = Quaternion.Euler(0f, 0f, z);
			RectTransformUtility.ScreenPointToLocalPointInRectangle(NLGHNHHHONL, screenPoint, NPDMJDHNAMK, out var localPoint);
			dotOrange.localPosition = localPoint;
			smallOrangeRing.localPosition = localPoint * smallMoveRatio;
			bigOrangeRing.localPosition = localPoint * bigMoveRatio;
			if (!useMoveThreshold || OPCDGLLEOHL || !(sqrMagnitude < moveThreshold))
			{
				OnValueChanged.Invoke(normalized);
			}
		}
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
			smallOrangeRing.localPosition = localPoint2 * smallMoveRatio;
			bigOrangeRing.localPosition = localPoint2 * bigMoveRatio;
			NLGHNHHHONL.gameObject.SetActive(value: true);
			OnPointerDown.Invoke(Vector2.zero);
		}
	}

	private void Start()
	{
		if (DMAIBPDOCDD.DBHMFICPLEC.BDNPKEKMODL)
		{
			OnValueChanged.AddListener(DMAIBPDOCDD.OCMIDJMDFNE.BJBMHPDPNIE);
			OnPointerUp.AddListener(DMAIBPDOCDD.OCMIDJMDFNE.AABKBDMJANA);
		}
	}

	private void OnApplicationFocus(bool FACMABGMPMI)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1000079u, null);
	}

	private void Awake()
	{
		AJEODDCKAGE = joyStickGameObject.parent.GetComponent<RectTransform>();
		NLGHNHHHONL = dotOrange.parent.GetComponent<RectTransform>();
		Singleton<MessageSystemEx>.Instance.AddListener(1000079u, CLGIGBJFFBF);
	}
}
