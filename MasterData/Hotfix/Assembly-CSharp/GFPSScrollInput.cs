using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(ScrollRect))]
public class GFPSScrollInput : HIDInputMono, ONNDCBOHEOB
{
	private HIDInputBindMainPage MAHPHEKDJFC;

	private ScrollRect CAIECOMPLCA;

	private bool OKPHLIKEDFL;

	public float scrollSpeed = 1f;

	public ECONNJEHKNO scrollMode = ECONNJEHKNO.Float;

	public NDLPBGGFIIO.AMPBGAJFEGK scrollActionGroup = NDLPBGGFIIO.AMPBGAJFEGK.RightStick;

	public float defaultAxisValue = 1f;

	public float scrollSensitive = 0.01f;

	private float KMFGHFPLLAE = -1f;

	protected override void AADOHGMEKHM()
	{
		if (MAHPHEKDJFC == null)
		{
			MAHPHEKDJFC = GetComponentInParent<HIDInputBindMainPage>();
		}
		if (MAHPHEKDJFC != null)
		{
			MAHPHEKDJFC.MBFOOHDEIMF(this);
		}
	}

	public NDLPBGGFIIO.AMPBGAJFEGK BGJPCMHCFKK()
	{
		return scrollActionGroup;
	}

	public virtual bool OnScroll()
	{
		float num = ACIBCKBEFJB.AEJJFEKGPAA(scrollActionGroup, CAIECOMPLCA.vertical, defaultAxisValue);
		float kDNDAFFEELL = 1f;
		if (Mathf.Abs(num) > 0.75f)
		{
			if (KMFGHFPLLAE < 0f)
			{
				KMFGHFPLLAE = Time.unscaledTime;
			}
			float num2 = Time.unscaledTime - KMFGHFPLLAE;
			kDNDAFFEELL = Mathf.Clamp(1f + num2 * 0.75f + Mathf.Floor(num2 / 1f), 1f, 5f);
		}
		else
		{
			KMFGHFPLLAE = -1f;
		}
		if (Mathf.Abs(num) >= scrollSensitive)
		{
			CPKMPFHDBDO(num * scrollSpeed, kDNDAFFEELL);
		}
		return true;
	}

	protected override void PMMCMFCDMEI()
	{
		if (MAHPHEKDJFC != null)
		{
			MAHPHEKDJFC.KBCOFCELADD(this);
		}
	}

	public virtual bool CPKMPFHDBDO(float HBKIONFJDOI, float KDNDAFFEELL)
	{
		if (CAIECOMPLCA != null)
		{
			if (CAIECOMPLCA is ScrollRectWrap)
			{
				PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
				if (CAIECOMPLCA.vertical)
				{
					pointerEventData.scrollDelta = new Vector2(0f, HBKIONFJDOI);
				}
				else
				{
					pointerEventData.scrollDelta = new Vector2(HBKIONFJDOI, 0f);
				}
				if ((double)pointerEventData.scrollDelta.sqrMagnitude <= 1E-06)
				{
					return true;
				}
				CAIECOMPLCA.OnScroll(pointerEventData);
			}
			else if (scrollMode == ECONNJEHKNO.Clamp)
			{
				CAIECOMPLCA?.CPKMPFHDBDO(HBKIONFJDOI, KDNDAFFEELL);
			}
			else
			{
				PointerEventData pointerEventData2 = new PointerEventData(EventSystem.current);
				if (CAIECOMPLCA.vertical)
				{
					pointerEventData2.scrollDelta = new Vector2(0f, HBKIONFJDOI);
				}
				else
				{
					pointerEventData2.scrollDelta = new Vector2(HBKIONFJDOI, 0f);
				}
				CAIECOMPLCA.OnScroll(pointerEventData2);
			}
			return true;
		}
		return false;
	}

	public void EPKGKLEKBCK()
	{
	}

	public void JHPBPHNNDNB()
	{
		enabled = true;
	}

	public void Reset()
	{
		KMFGHFPLLAE = -1f;
	}

	protected override void ENJOHBDDLGM()
	{
		CAIECOMPLCA = GetComponent<ScrollRect>();
		OKPHLIKEDFL = CAIECOMPLCA is ScrollRectEx;
	}

	public void ILLIIPANEOH()
	{
		enabled = false;
	}
}
