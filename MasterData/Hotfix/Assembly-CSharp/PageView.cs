using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PageView : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IEndDragHandler
{
	public RectTransform content;

	public float smooting = 4f;

	public float sensitivity;

	public Action<int> OnPageChanged;

	private List<float> NFEOMLKHAJG = new List<float>();

	private ScrollRect ODKMBEEDKME;

	private float LIGEGPFJHJA;

	private bool EKPLKIGMJEJ;

	private int PHBMBEDCNNH = -1;

	private bool BBFLCGFKEII = true;

	private float BKAHDCCPEHL;

	private float AALAAGEKCMA;

	private bool LNAICIINNOP;

	private float FIKGBNBAOAI = 5f;

	private float PHLIBECGKMO;

	public void BIDGFNEEBJG(int JFDBEBMJNEE)
	{
		if (LNAICIINNOP && JFDBEBMJNEE >= 0 && JFDBEBMJNEE < NFEOMLKHAJG.Count)
		{
			LIGEGPFJHJA = NFEOMLKHAJG.get_Item(JFDBEBMJNEE);
			EKPLKIGMJEJ = false;
			BKAHDCCPEHL = 0f;
			BBFLCGFKEII = false;
			GICOPECEKOF(JFDBEBMJNEE);
		}
	}

	public void LPGHBBNLIFA(float GIANBBJADPH, Action<int> LOMJMBCLAMB)
	{
		ODKMBEEDKME = transform.GetComponent<ScrollRect>();
		RectTransform component = GetComponent<RectTransform>();
		float y = (float)content.transform.childCount * component.rect.height;
		content.sizeDelta = new Vector2(component.rect.width, y);
		float num = content.rect.height - component.rect.height;
		for (int i = 0; i < ODKMBEEDKME.content.transform.childCount; i++)
		{
			NFEOMLKHAJG.Add(component.rect.height * (float)i / num);
		}
		PHBMBEDCNNH = content.transform.childCount - 1;
		FIKGBNBAOAI = GIANBBJADPH;
		OnPageChanged = LOMJMBCLAMB;
		LNAICIINNOP = true;
	}

	public void OnBeginDrag(PointerEventData IKDKPBFGCLO)
	{
		if (LNAICIINNOP)
		{
			EKPLKIGMJEJ = true;
			AALAAGEKCMA = ODKMBEEDKME.verticalNormalizedPosition;
		}
	}

	public void OnEndDrag(PointerEventData IKDKPBFGCLO)
	{
		if (!LNAICIINNOP)
		{
			return;
		}
		float verticalNormalizedPosition = ODKMBEEDKME.verticalNormalizedPosition;
		verticalNormalizedPosition += (verticalNormalizedPosition - AALAAGEKCMA) * sensitivity;
		verticalNormalizedPosition = ((verticalNormalizedPosition < 1f) ? verticalNormalizedPosition : 1f);
		verticalNormalizedPosition = ((verticalNormalizedPosition > 0f) ? verticalNormalizedPosition : 0f);
		int num = 0;
		float num2 = Mathf.Abs(NFEOMLKHAJG.get_Item(num) - verticalNormalizedPosition);
		for (int i = 1; i < NFEOMLKHAJG.Count; i++)
		{
			float num3 = Mathf.Abs(NFEOMLKHAJG.get_Item(i) - verticalNormalizedPosition);
			if (num3 < num2)
			{
				num = i;
				num2 = num3;
			}
		}
		GICOPECEKOF(num);
		LIGEGPFJHJA = NFEOMLKHAJG.get_Item(num);
		EKPLKIGMJEJ = false;
		BKAHDCCPEHL = 0f;
		BBFLCGFKEII = false;
	}

	private void GICOPECEKOF(int JFDBEBMJNEE)
	{
		if (PHBMBEDCNNH != JFDBEBMJNEE)
		{
			PHBMBEDCNNH = JFDBEBMJNEE;
			if (OnPageChanged != null)
			{
				OnPageChanged(JFDBEBMJNEE);
			}
		}
	}

	private void Update()
	{
		if (!LNAICIINNOP)
		{
			return;
		}
		PHLIBECGKMO += Time.deltaTime;
		if (PHLIBECGKMO > FIKGBNBAOAI)
		{
			int jFDBEBMJNEE = ((PHBMBEDCNNH - 1 < 0) ? (content.transform.childCount - 1) : (PHBMBEDCNNH - 1));
			BIDGFNEEBJG(jFDBEBMJNEE);
			PHLIBECGKMO = 0f;
		}
		if (!EKPLKIGMJEJ && !BBFLCGFKEII)
		{
			BKAHDCCPEHL += Time.deltaTime;
			float num = BKAHDCCPEHL * smooting;
			ODKMBEEDKME.verticalNormalizedPosition = Mathf.Lerp(ODKMBEEDKME.verticalNormalizedPosition, LIGEGPFJHJA, num);
			if (num >= 1f)
			{
				BBFLCGFKEII = true;
				PHLIBECGKMO = 0f;
			}
		}
	}
}
