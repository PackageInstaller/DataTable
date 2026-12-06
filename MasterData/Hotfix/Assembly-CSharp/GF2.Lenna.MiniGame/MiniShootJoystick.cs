using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GF2.Lenna.MiniGame;

public class MiniShootJoystick : JoystickBase, IPointerDownHandler, IEventSystemHandler, IDragHandler, IPointerUpHandler
{
	public IBDMHNIPKOL joyType;

	private int CFINCANEPGB = int.MinValue;

	public RectTransform dotGrey;

	public RectTransform dotOrange;

	public RectTransform joyStickGameObject;

	private RectTransform NLGHNHHHONL;

	private RectTransform AJEODDCKAGE;

	private Vector3 KFHEEMFJMJP;

	private Vector2 ACEDCBDGEDK;

	private bool KGJKKGFMJLC;

	public uint moveMaxRadius = 100u;

	public uint innerRadius = 6u;

	private bool HPMNJGCPLIO;

	[Range(0f, 1f)]
	public float smallMoveRatio = 0.7f;

	[Range(0f, 1f)]
	public float bigMoveRatio = 0.5f;

	private Camera CHDILGJOOFN;

	public int EDPGPOMIBJB => CFINCANEPGB;

	public bool OCIOEKODNBC => CFINCANEPGB != int.MinValue;

	private Camera NPDMJDHNAMK
	{
		get
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		}
	}

	private void OnDisable()
	{
		if (CFINCANEPGB != int.MinValue)
		{
			CLGIGBJFFBF(null);
		}
	}

	private void CLGIGBJFFBF(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (CFINCANEPGB != int.MinValue)
		{
			CFINCANEPGB = int.MinValue;
			joyStickGameObject.gameObject.SetActive(value: false);
			joyStickGameObject.localPosition = KFHEEMFJMJP;
			dotGrey.gameObject.SetActive(value: true);
			NLGHNHHHONL.gameObject.SetActive(value: false);
			dotOrange.localPosition = Vector3.zero;
			LCNCPGLPACK(Vector2.zero);
		}
	}

	public void OAIOFELIGDJ(bool LHAKAMMMCHM, int OMENEABIBMB = -1, int BNBEKGDLHJJ = -1)
	{
		HPMNJGCPLIO = LHAKAMMMCHM;
		if (!HPMNJGCPLIO)
		{
			NLGHNHHHONL.localPosition = Vector3.zero;
		}
		if (OMENEABIBMB > 0)
		{
			moveMaxRadius = (uint)OMENEABIBMB;
		}
		else if (OMENEABIBMB == 0)
		{
			moveMaxRadius = (uint)(joyStickGameObject.rect.width - dotOrange.rect.width) / 2;
		}
		if (BNBEKGDLHJJ > 0)
		{
			innerRadius = (uint)BNBEKGDLHJJ;
		}
		else if (BNBEKGDLHJJ == 0)
		{
			innerRadius = (uint)(NLGHNHHHONL.rect.width - dotOrange.rect.width) / 2;
		}
	}

	public void ELDPDDBJMJI(Vector2 NECKPKCEBJM)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(LAMIONDELAC.MiniJoyStickPointerDown, joyType, NECKPKCEBJM);
	}

	void IPointerUpHandler.OnPointerUp(PointerEventData IKDKPBFGCLO)
	{
		if (CFINCANEPGB == IKDKPBFGCLO.pointerId)
		{
			CFINCANEPGB = int.MinValue;
			joyStickGameObject.gameObject.SetActive(value: false);
			joyStickGameObject.localPosition = KFHEEMFJMJP;
			dotGrey.gameObject.SetActive(value: true);
			NLGHNHHHONL.gameObject.SetActive(value: false);
			Vector2 normalized = (IKDKPBFGCLO.position - ACEDCBDGEDK).normalized;
			LCNCPGLPACK(normalized);
		}
	}

	private void OnApplicationFocus(bool FACMABGMPMI)
	{
		_ = 7;
		/*Error near IL_0001: Unknown opcode: 0xE3*/;
	}

	public void OCKEEBJCJCJ()
	{
		moveMaxRadius = (uint)(joyStickGameObject.rect.width - dotOrange.rect.width) / 2;
		innerRadius = (uint)(NLGHNHHHONL.rect.width - dotOrange.rect.width) / 2;
	}

	void IPointerDownHandler.OnPointerDown(PointerEventData IKDKPBFGCLO)
	{
		if (IKDKPBFGCLO.pointerId < -1 || OCIOEKODNBC)
		{
			return;
		}
		CFINCANEPGB = IKDKPBFGCLO.pointerId;
		Vector2 normalized = (IKDKPBFGCLO.position - ACEDCBDGEDK).normalized;
		dotGrey.gameObject.SetActive(value: false);
		KFHEEMFJMJP = joyStickGameObject.localPosition;
		ACEDCBDGEDK = IKDKPBFGCLO.position;
		RectTransformUtility.ScreenPointToLocalPointInRectangle(AJEODDCKAGE, ACEDCBDGEDK, NPDMJDHNAMK, out var localPoint);
		joyStickGameObject.localPosition = localPoint;
		joyStickGameObject.gameObject.SetActive(value: true);
		if (joyType == IBDMHNIPKOL.Move)
		{
			if (HPMNJGCPLIO)
			{
				RectTransformUtility.ScreenPointToLocalPointInRectangle(NLGHNHHHONL.parent.GetComponent<RectTransform>(), IKDKPBFGCLO.position, NPDMJDHNAMK, out var localPoint2);
				if (localPoint2.sqrMagnitude > (float)(moveMaxRadius * moveMaxRadius))
				{
					localPoint2 = localPoint2.normalized * moveMaxRadius;
				}
				float num = Vector2.SignedAngle(Vector2.up, localPoint2.normalized);
				NLGHNHHHONL.localRotation = Quaternion.Euler(0f, 0f, num);
				float magnitude = localPoint2.magnitude;
				if (magnitude <= (float)innerRadius)
				{
					NLGHNHHHONL.localPosition = Vector3.zero;
				}
				else
				{
					NLGHNHHHONL.localPosition = localPoint2.normalized * (magnitude - (float)innerRadius);
					localPoint2 = localPoint2.normalized * innerRadius;
				}
				dotOrange.localPosition = Quaternion.Euler(0f, 0f, 0f - num) * localPoint2;
			}
			else
			{
				RectTransformUtility.ScreenPointToLocalPointInRectangle(NLGHNHHHONL, ACEDCBDGEDK, NPDMJDHNAMK, out var localPoint3);
				dotOrange.localPosition = localPoint3;
			}
		}
		else if (joyType == IBDMHNIPKOL.Shoot)
		{
			float num2 = Mathf.Atan2(normalized.y, normalized.x) * 57.29578f;
			Quaternion localRotation = Quaternion.Euler(0f, 0f, num2 - 45f);
			dotOrange.localRotation = localRotation;
		}
		NLGHNHHHONL.gameObject.SetActive(value: true);
		ELDPDDBJMJI(normalized);
	}

	public void OnDestroy()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(LAMIONDELAC.ForceReleaseMoveKey, CLGIGBJFFBF);
	}

	public void GDCEDEJPNLN(IBDMHNIPKOL PAPJDGEPNMB)
	{
		joyType = PAPJDGEPNMB;
	}

	public void LCNCPGLPACK(Vector2 NECKPKCEBJM)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(LAMIONDELAC.MiniJoyStickPointerUp, joyType, NECKPKCEBJM);
	}

	public void OMKLADEKBIE(Vector2 NECKPKCEBJM)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(LAMIONDELAC.MiniJoyStickChanged, joyType, NECKPKCEBJM);
	}

	private void OnApplicationPause(bool KCILNKKMMAA)
	{
		_ = 7;
		/*Error near IL_0001: Unknown opcode: 0xE3*/;
	}

	private void Awake()
	{
		AJEODDCKAGE = joyStickGameObject.parent.GetComponent<RectTransform>();
		NLGHNHHHONL = dotOrange.parent.GetComponent<RectTransform>();
		Singleton<MessageSystemEx>.Instance.AddListener(LAMIONDELAC.ForceReleaseMoveKey, CLGIGBJFFBF);
	}

	void IDragHandler.OnDrag(PointerEventData IKDKPBFGCLO)
	{
		if (CFINCANEPGB != IKDKPBFGCLO.pointerId)
		{
			return;
		}
		Vector2 normalized = (IKDKPBFGCLO.position - ACEDCBDGEDK).normalized;
		if (joyType == IBDMHNIPKOL.Move)
		{
			if (HPMNJGCPLIO)
			{
				RectTransformUtility.ScreenPointToLocalPointInRectangle(NLGHNHHHONL.parent.GetComponent<RectTransform>(), IKDKPBFGCLO.position, NPDMJDHNAMK, out var localPoint);
				if (localPoint.sqrMagnitude > (float)(moveMaxRadius * moveMaxRadius))
				{
					localPoint = localPoint.normalized * moveMaxRadius;
				}
				float num = Vector2.SignedAngle(Vector2.up, localPoint.normalized);
				NLGHNHHHONL.localRotation = Quaternion.Euler(0f, 0f, num);
				float magnitude = localPoint.magnitude;
				if (magnitude <= (float)innerRadius)
				{
					NLGHNHHHONL.localPosition = Vector3.zero;
				}
				else
				{
					NLGHNHHHONL.localPosition = localPoint.normalized * (magnitude - (float)innerRadius);
					localPoint = localPoint.normalized * innerRadius;
				}
				dotOrange.localPosition = Quaternion.Euler(0f, 0f, 0f - num) * localPoint;
			}
			else
			{
				RectTransformUtility.ScreenPointToLocalPointInRectangle(NLGHNHHHONL, IKDKPBFGCLO.position, NPDMJDHNAMK, out var localPoint2);
				if (localPoint2.sqrMagnitude > (float)(moveMaxRadius * moveMaxRadius))
				{
					localPoint2 = localPoint2.normalized * moveMaxRadius;
				}
				dotOrange.localPosition = localPoint2;
			}
		}
		else if (joyType == IBDMHNIPKOL.Shoot)
		{
			float num2 = Mathf.Atan2(normalized.y, normalized.x) * 57.29578f;
			Quaternion localRotation = Quaternion.Euler(0f, 0f, num2 - 45f);
			dotOrange.localRotation = localRotation;
		}
		OMKLADEKBIE(normalized);
	}
}
