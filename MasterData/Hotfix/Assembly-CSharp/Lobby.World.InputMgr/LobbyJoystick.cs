using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace Lobby.World.InputMgr;

public class LobbyJoystick : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IDragHandler, IPointerUpHandler, IBeginDragHandler, IEndDragHandler
{
	public class GKIFHHONDIK : UnityEvent<Vector2, float>
	{
	}

	public GKIFHHONDIK OnValueChanged = new GKIFHHONDIK();

	public GKIFHHONDIK OnPointerDown = new GKIFHHONDIK();

	public GKIFHHONDIK OnPointerUp = new GKIFHHONDIK();

	private int CFINCANEPGB = int.MinValue;

	private INLNOKLKKLJ NKJPCIIEFCH;

	public bool StarOnDrag;

	public bool NeedSimulateDrag;

	public RectTransform dotGrey;

	public RectTransform dotOrange;

	public RectTransform smallOrangeRing;

	public RectTransform bigOrangeRing;

	public RectTransform joyStickGameObject;

	private RectTransform NLGHNHHHONL;

	private RectTransform AJEODDCKAGE;

	private Vector3 KFHEEMFJMJP;

	private Vector2 ACEDCBDGEDK;

	private Vector2 AABPGADIDOP;

	public uint moveMaxRadius = 100u;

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

	private void OnApplicationPause(bool KCILNKKMMAA)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.ForceReleaseMoveKey, null, null);
	}

	public void GGADIJFDKPJ(Vector2 HIBJHKBGELE)
	{
		AABPGADIDOP = HIBJHKBGELE;
		PointerEventData eventData = new PointerEventData(EventSystem.current)
		{
			pointerId = CFINCANEPGB,
			position = HIBJHKBGELE
		};
		ExecuteEvents.Execute(gameObject, eventData, ExecuteEvents.dragHandler);
	}

	private void OnDisable()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.ForceReleaseMoveKey, null, null);
	}

	public void OnBeginDrag(PointerEventData IKDKPBFGCLO)
	{
	}

	private void Update()
	{
		if (OCIOEKODNBC)
		{
			_ = NeedSimulateDrag;
		}
	}

	private void HBOCIKGFBPB(DNJBEJGCEKM IHIJNGMLPPK)
	{
		LoggerHelper.Info($"[LobbyTutorial] ForceSimulateDragEvent: LobbJoystick {Time.time}");
		if (StarOnDrag && OCIOEKODNBC)
		{
			NeedSimulateDrag = true;
		}
		LoggerHelper.Info($"[LobbyTutorial] ForceSimulateDragEvent End: LobbJoystick {Time.time} - {NeedSimulateDrag}");
	}

	public void OnEndDrag(PointerEventData IKDKPBFGCLO)
	{
	}

	private void Awake()
	{
		AJEODDCKAGE = joyStickGameObject.parent.GetComponent<RectTransform>();
		NLGHNHHHONL = dotOrange.parent.GetComponent<RectTransform>();
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.ForceReleaseMoveKey, CLGIGBJFFBF);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.ForceSimulateDragEvent, HBOCIKGFBPB);
		StarOnDrag = false;
		NeedSimulateDrag = false;
	}

	private void Start()
	{
		NKJPCIIEFCH = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr;
		OnValueChanged.AddListener(NKJPCIIEFCH.BJBMHPDPNIE);
		OnPointerUp.AddListener(NKJPCIIEFCH.AABKBDMJANA);
		OnPointerDown.AddListener(NKJPCIIEFCH.BODJKGJNCML);
	}

	private void OnApplicationFocus(bool FACMABGMPMI)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.ForceReleaseMoveKey, null, null);
	}

	void IPointerUpHandler.OnPointerUp(PointerEventData IKDKPBFGCLO)
	{
		LoggerHelper.Info($"[LobbyTutorial] OnPointerUp: LobbJoystick {Time.time} - {CFINCANEPGB}");
		NeedSimulateDrag = false;
		if (CFINCANEPGB == IKDKPBFGCLO.pointerId)
		{
			CFINCANEPGB = int.MinValue;
			StarOnDrag = false;
			OPCDGLLEOHL = false;
			joyStickGameObject.gameObject.SetActive(value: false);
			joyStickGameObject.localPosition = KFHEEMFJMJP;
			dotGrey.gameObject.SetActive(value: true);
			NLGHNHHHONL.gameObject.SetActive(value: false);
			Vector2 normalized = (IKDKPBFGCLO.position - ACEDCBDGEDK).normalized;
			OnPointerUp.Invoke(normalized, 0f);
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
		StarOnDrag = false;
		NeedSimulateDrag = false;
	}

	public void EALJGLGPLJL(Vector2 HIBJHKBGELE)
	{
		LoggerHelper.Info($"[LobbyTutorial] SimulateOnPointerUp: LobbJoystick {Time.time}");
		PointerEventData eventData = new PointerEventData(EventSystem.current)
		{
			pointerId = CFINCANEPGB,
			position = HIBJHKBGELE
		};
		ExecuteEvents.Execute(gameObject, eventData, ExecuteEvents.pointerUpHandler);
		NeedSimulateDrag = false;
	}

	public void OnDestroy()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.ForceReleaseMoveKey, CLGIGBJFFBF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.ForceSimulateDragEvent, HBOCIKGFBPB);
		if (NKJPCIIEFCH != null)
		{
			OnValueChanged.RemoveListener(NKJPCIIEFCH.BJBMHPDPNIE);
			OnPointerUp.RemoveListener(NKJPCIIEFCH.AABKBDMJANA);
			OnPointerDown.RemoveListener(NKJPCIIEFCH.BODJKGJNCML);
			NKJPCIIEFCH = null;
		}
	}

	void IDragHandler.OnDrag(PointerEventData IKDKPBFGCLO)
	{
		if (CFINCANEPGB == IKDKPBFGCLO.pointerId)
		{
			StarOnDrag = true;
			Vector2 vector = IKDKPBFGCLO.position - ACEDCBDGEDK;
			Vector2 normalized = vector.normalized;
			float sqrMagnitude = vector.sqrMagnitude;
			float num = sqrMagnitude / (float)(moveMaxRadius * moveMaxRadius);
			num = ((num > 1f) ? 1f : num);
			Vector2 screenPoint = ((sqrMagnitude > (float)(moveMaxRadius * moveMaxRadius)) ? (ACEDCBDGEDK + normalized * moveMaxRadius) : IKDKPBFGCLO.position);
			float z = Vector2.SignedAngle(Vector2.up, normalized);
			smallOrangeRing.localRotation = Quaternion.Euler(0f, 0f, z);
			RectTransformUtility.ScreenPointToLocalPointInRectangle(NLGHNHHHONL, screenPoint, NPDMJDHNAMK, out var localPoint);
			dotOrange.localPosition = localPoint;
			smallOrangeRing.localPosition = localPoint * smallMoveRatio;
			bigOrangeRing.localPosition = localPoint * bigMoveRatio;
			if (!useMoveThreshold || OPCDGLLEOHL || !(sqrMagnitude < moveThreshold * moveThreshold))
			{
				OPCDGLLEOHL = true;
				OnValueChanged.Invoke(normalized, num);
			}
		}
	}

	void IPointerDownHandler.OnPointerDown(PointerEventData IKDKPBFGCLO)
	{
		LoggerHelper.Info($"[LobbyTutorial] OnPointerDown: LobbJoystick {Time.time}");
		NeedSimulateDrag = false;
		if (IKDKPBFGCLO.pointerId >= -1 && !OCIOEKODNBC)
		{
			CFINCANEPGB = IKDKPBFGCLO.pointerId;
			LoggerHelper.Info($"[LobbyTutorial] OnPointerDown: LobbJoystick {Time.time} ,fingerId = {CFINCANEPGB}");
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
			OnPointerDown.Invoke(Vector2.zero, 0f);
		}
	}
}
