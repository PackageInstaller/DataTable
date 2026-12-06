using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CenterOnChild : MonoBehaviour, IEndDragHandler, IEventSystemHandler, IDragHandler, IBeginDragHandler
{
	public ScrollRect scrollView;

	public float moveToCenterSpeed = 30f;

	public float ItemYOffset = 0.3f;

	private RectTransform FCMKJABEDAA;

	private bool OLHIPMDJAPN;

	private int AFGDJJIDNMO = -1;

	private int HJDHDKIKOEA = -1;

	private bool GJNDCOKIPLN;

	private void PNJJFEHLFLO()
	{
		scrollView.StopMovement();
		OLHIPMDJAPN = true;
	}

	public void OnDrag(PointerEventData IKDKPBFGCLO)
	{
		if (!OLHIPMDJAPN && GJNDCOKIPLN)
		{
			FKCEOOGILKB();
		}
	}

	public void OnBeginDrag(PointerEventData IKDKPBFGCLO)
	{
		OLHIPMDJAPN = false;
		GJNDCOKIPLN = true;
	}

	public void FKCEOOGILKB()
	{
		float num = float.MaxValue;
		Vector3 position = scrollView.viewport.position;
		int aFGDJJIDNMO = AFGDJJIDNMO;
		for (int i = 0; i < FCMKJABEDAA.childCount; i++)
		{
			FCMKJABEDAA.GetChild(i);
			float num2 = Mathf.Abs(FCMKJABEDAA.GetChild(i).position.x - position.x);
			if (num2 < num)
			{
				num = num2;
				AFGDJJIDNMO = i;
			}
		}
		if (aFGDJJIDNMO != AFGDJJIDNMO)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(41324u, AFGDJJIDNMO, AFGDJJIDNMO);
		}
	}

	public void OGJIHCFKCNO(int JFNMAMGKIDC)
	{
		AFGDJJIDNMO = JFNMAMGKIDC;
		PNJJFEHLFLO();
	}

	private void Start()
	{
		scrollView = GetComponent<ScrollRect>();
		FCMKJABEDAA = scrollView.content;
		scrollView.movementType = ScrollRect.MovementType.Unrestricted;
		AFGDJJIDNMO = 0;
	}

	public void OnEndDrag(PointerEventData IKDKPBFGCLO)
	{
		GJNDCOKIPLN = false;
		float num = float.MaxValue;
		Vector3 position = scrollView.viewport.position;
		HJDHDKIKOEA = AFGDJJIDNMO;
		for (int i = 0; i < FCMKJABEDAA.childCount; i++)
		{
			FCMKJABEDAA.GetChild(i);
			float num2 = Mathf.Abs(FCMKJABEDAA.GetChild(i).position.x - position.x);
			if (num2 < num)
			{
				num = num2;
				AFGDJJIDNMO = i;
			}
		}
		if (HJDHDKIKOEA != AFGDJJIDNMO)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(41324u, AFGDJJIDNMO, AFGDJJIDNMO);
		}
		PNJJFEHLFLO();
		GJNDCOKIPLN = false;
	}

	private void Update()
	{
		if (OLHIPMDJAPN)
		{
			Vector3 position = scrollView.viewport.position;
			FCMKJABEDAA.GetChild(AFGDJJIDNMO);
			float num = position.x - FCMKJABEDAA.GetChild(AFGDJJIDNMO).position.x;
			_ = FCMKJABEDAA.position;
			float num2 = FCMKJABEDAA.position.x + num;
			Vector3 b = new Vector3(num2, FCMKJABEDAA.position.y, FCMKJABEDAA.position.z);
			FCMKJABEDAA.position = Vector3.Lerp(FCMKJABEDAA.position, b, moveToCenterSpeed * Time.deltaTime);
			if (Mathf.Abs(FCMKJABEDAA.position.x - num2) < 0.01f)
			{
				OLHIPMDJAPN = false;
			}
		}
	}
}
