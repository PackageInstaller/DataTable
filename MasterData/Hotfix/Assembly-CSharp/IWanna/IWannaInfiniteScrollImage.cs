using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace IWanna;

public class IWannaInfiniteScrollImage : MonoBehaviour
{
	[Tooltip("滚动速度（像素/秒），正值向左，负值向右")]
	public float speed = 100f;

	private RectTransform NJHFANBJEAP;

	private Image FEFGGIJEMEP;

	private Image OHDAANIPOPJ;

	private Image DPGDMHONNPE;

	private float LGEDPLAMPIP;

	private float JHBGCJJJGBK;

	private List<RectTransform> CPPELMCDCIB = new List<RectTransform>();

	private float MHCHOBHPHEC;

	private float BFJOPKPDACO;

	private void OnDestroy()
	{
	}

	private void Awake()
	{
		FEFGGIJEMEP = GetComponent<Image>();
		if (FEFGGIJEMEP == null)
		{
			return;
		}
		NJHFANBJEAP = transform.parent as RectTransform;
		if (!(NJHFANBJEAP == null))
		{
			LGEDPLAMPIP = FEFGGIJEMEP.rectTransform.rect.width;
			if (LGEDPLAMPIP <= 0f)
			{
				LGEDPLAMPIP = NJHFANBJEAP.rect.width;
			}
			Vector2 anchoredPosition = FEFGGIJEMEP.rectTransform.anchoredPosition;
			transform.SetParent(NJHFANBJEAP, worldPositionStays: false);
			FEFGGIJEMEP.rectTransform.anchoredPosition = anchoredPosition;
			OHDAANIPOPJ = NNGNGEBHELD(0f - LGEDPLAMPIP);
			DPGDMHONNPE = NNGNGEBHELD(LGEDPLAMPIP);
			CPPELMCDCIB.Add(FEFGGIJEMEP.rectTransform);
			CPPELMCDCIB.Add(OHDAANIPOPJ.rectTransform);
			CPPELMCDCIB.Add(DPGDMHONNPE.rectTransform);
		}
	}

	public void EGLJGOFGGEE(Sprite PAAGKCEAOCH)
	{
		FEFGGIJEMEP.sprite = PAAGKCEAOCH;
		OHDAANIPOPJ.sprite = PAAGKCEAOCH;
		DPGDMHONNPE.sprite = PAAGKCEAOCH;
	}

	private void BEKGJNDGOFL(float LNMBPJHDCHD, Image PAAGKCEAOCH)
	{
		float num = PAAGKCEAOCH.rectTransform.anchoredPosition.x - LNMBPJHDCHD;
		if (num <= MHCHOBHPHEC)
		{
			num = BFJOPKPDACO - LNMBPJHDCHD;
		}
		PAAGKCEAOCH.rectTransform.anchoredPosition = new Vector2(num, PAAGKCEAOCH.rectTransform.anchoredPosition.y);
	}

	private void Update()
	{
		if (!(NJHFANBJEAP == null))
		{
			MHCHOBHPHEC = (0f - (LGEDPLAMPIP + NJHFANBJEAP.rect.width)) / 2f;
			BFJOPKPDACO = 0f - MHCHOBHPHEC;
			float lNMBPJHDCHD = speed * Time.deltaTime;
			BEKGJNDGOFL(lNMBPJHDCHD, FEFGGIJEMEP);
			BEKGJNDGOFL(lNMBPJHDCHD, OHDAANIPOPJ);
			BEKGJNDGOFL(lNMBPJHDCHD, DPGDMHONNPE);
			IMKLLHHDCAK();
		}
	}

	private void IMKLLHHDCAK()
	{
		CPPELMCDCIB.Sort((RectTransform a, RectTransform b) => a.anchoredPosition.x.CompareTo(b.anchoredPosition.x));
		CPPELMCDCIB.get_Item(1).anchoredPosition = new Vector2(CPPELMCDCIB.get_Item(0).anchoredPosition.x + LGEDPLAMPIP, CPPELMCDCIB.get_Item(1).anchoredPosition.y);
		CPPELMCDCIB.get_Item(2).anchoredPosition = new Vector2(CPPELMCDCIB.get_Item(1).anchoredPosition.x + LGEDPLAMPIP, CPPELMCDCIB.get_Item(2).anchoredPosition.y);
	}

	private Image NNGNGEBHELD(float AIJEGINEDJP)
	{
		GameObject gameObject = new GameObject(base.gameObject.name + "_Clone");
		gameObject.transform.SetParent(NJHFANBJEAP, worldPositionStays: false);
		Image image = gameObject.AddComponent<Image>();
		image.sprite = FEFGGIJEMEP.sprite;
		image.material = FEFGGIJEMEP.material;
		image.color = FEFGGIJEMEP.color;
		image.type = FEFGGIJEMEP.type;
		image.raycastTarget = false;
		RectTransform rectTransform = image.rectTransform;
		RectTransform rectTransform2 = FEFGGIJEMEP.rectTransform;
		rectTransform.anchorMin = rectTransform2.anchorMin;
		rectTransform.anchorMax = rectTransform2.anchorMax;
		rectTransform.pivot = rectTransform2.pivot;
		rectTransform.sizeDelta = rectTransform2.sizeDelta;
		rectTransform.localScale = rectTransform2.localScale;
		rectTransform.anchoredPosition = new Vector2(rectTransform2.anchoredPosition.x + AIJEGINEDJP, rectTransform2.anchoredPosition.y);
		return image;
	}
}
