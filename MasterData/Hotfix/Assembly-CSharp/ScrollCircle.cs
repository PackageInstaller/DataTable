using System;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ScrollCircle : ScrollRect
{
	public enum OPDIJBCBLBI
	{
		eNone,
		eDrag,
		eLeave,
		eEnd
	}

	[GFFHCFGPBIM]
	public delegate void MDJHADDOLAA(bool OCIDBBHAIGP);

	protected float LKMJECCHPGJ;

	public Transform controlOn;

	public Transform controlOff;

	private Vector2 BPPBCMKNNNN;

	private Transform CPFJJFPMDAC;

	private OPDIJBCBLBI LFEKFPAIIIB;

	private PointerEventData PHPOLBMMNIK;

	private Vector2 GCKHBMMDDBP;

	private int MAFGBGEHLBJ;

	public MDJHADDOLAA OnDragBegin;

	public MDJHADDOLAA OnDragEnd;

	public Action OnPressDown;

	public Action OnPressUp;

	private OPDIJBCBLBI AKNJKOFMJOE
	{
		get
		{
			return LFEKFPAIIIB;
		}
		set
		{
			LFEKFPAIIIB = value;
		}
	}

	public override void OnDrag(PointerEventData IKDKPBFGCLO)
	{
		PHPOLBMMNIK = IKDKPBFGCLO;
		if (AKNJKOFMJOE == OPDIJBCBLBI.eLeave)
		{
			return;
		}
		if (OCIOEKODNBC(IKDKPBFGCLO))
		{
			AKNJKOFMJOE = OPDIJBCBLBI.eDrag;
		}
		else
		{
			AKNJKOFMJOE = OPDIJBCBLBI.eEnd;
			DCLHGBMPIKF();
		}
		if (AKNJKOFMJOE == OPDIJBCBLBI.eDrag)
		{
			base.OnDrag(IKDKPBFGCLO);
			if (!RectTransformUtility.RectangleContainsScreenPoint(CPFJJFPMDAC.GetComponent<RectTransform>(), IKDKPBFGCLO.position))
			{
				OnEndDrag(IKDKPBFGCLO);
				AKNJKOFMJOE = OPDIJBCBLBI.eLeave;
			}
			else
			{
				EFGDOLAHAGJ(IKDKPBFGCLO);
				BPPBCMKNNNN = IKDKPBFGCLO.position;
			}
		}
	}

	public void Update()
	{
		if (AKNJKOFMJOE != OPDIJBCBLBI.eLeave && PHPOLBMMNIK != null && !PHPOLBMMNIK.IsPointerMoving())
		{
			AKNJKOFMJOE = OPDIJBCBLBI.eEnd;
			PHPOLBMMNIK = null;
			DCLHGBMPIKF();
		}
	}

	public override void OnEndDrag(PointerEventData IKDKPBFGCLO)
	{
		AKNJKOFMJOE = OPDIJBCBLBI.eEnd;
		controlOn.gameObject.SetActive(value: false);
		controlOff.gameObject.SetActive(value: true);
		base.OnEndDrag(IKDKPBFGCLO);
		DCLHGBMPIKF();
		OnPressUp?.Invoke();
	}

	public override void OnBeginDrag(PointerEventData IKDKPBFGCLO)
	{
		controlOn.gameObject.SetActive(value: true);
		controlOff.gameObject.SetActive(value: false);
		AKNJKOFMJOE = OPDIJBCBLBI.eDrag;
		base.OnBeginDrag(IKDKPBFGCLO);
		OnPressDown?.Invoke();
	}

	private void DCLHGBMPIKF()
	{
		if (MAFGBGEHLBJ == 1)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(221006u, true, false);
			OnDragEnd?.Invoke(OCIDBBHAIGP: true);
		}
		else if (MAFGBGEHLBJ == 2)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(221006u, false, false);
			OnDragEnd?.Invoke(OCIDBBHAIGP: false);
		}
	}

	protected bool OCIOEKODNBC(PointerEventData IKDKPBFGCLO)
	{
		return Vector2.Distance(IKDKPBFGCLO.position, BPPBCMKNNNN) > 0.1f;
	}

	protected override void Start()
	{
		controlOn = transform.Find("Btn/ViewControlBtn");
		controlOff = transform.Find("Btn/ViewControlBtnOFF");
		CPFJJFPMDAC = transform.Find("ViewControlBG");
		LKMJECCHPGJ = ((RectTransform)transform).sizeDelta.x * 0.7f;
		GCKHBMMDDBP = content.anchoredPosition;
	}

	private void EFGDOLAHAGJ(PointerEventData IKDKPBFGCLO)
	{
		Vector2 vector = content.anchoredPosition;
		if (vector.x < 0f && vector.x < vector.y)
		{
			vector = new Vector2(0f, 1f);
		}
		else if (vector.y < 0f && vector.y <= vector.x)
		{
			vector = new Vector2(1f, 0f);
		}
		vector = vector.normalized * LKMJECCHPGJ;
		content.anchoredPosition = vector;
		Vector2 vector2 = new Vector2(IKDKPBFGCLO.position.x - BPPBCMKNNNN.x, IKDKPBFGCLO.position.y - BPPBCMKNNNN.y);
		if ((int)Mathf.Sign(vector2.x) != (int)Mathf.Sign(vector2.y))
		{
			if (vector2.x > 0f || vector2.y < 0f)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(221006u, false, true);
				MAFGBGEHLBJ = 2;
				OnDragBegin?.Invoke(OCIDBBHAIGP: false);
			}
			else if (vector2.x < 0f || vector2.y > 0f)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(221006u, true, true);
				MAFGBGEHLBJ = 1;
				OnDragBegin?.Invoke(OCIDBBHAIGP: true);
			}
		}
	}
}
