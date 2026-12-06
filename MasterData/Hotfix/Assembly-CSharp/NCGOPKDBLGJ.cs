using UnityEngine;
using UnityEngine.UI;

public static class NCGOPKDBLGJ
{
	public const float IJCFJNNBBJI = 1f;

	internal static bool CGIOBPOKJAL(ScrollRect DGDEAALIDFK, RectTransform BDPDNFGINBA, Rect IEELGIJIDAL)
	{
		RectTransform rectTransform = DIMGECHGCHI(DGDEAALIDFK);
		if (rectTransform == null || DGDEAALIDFK.content == null || BDPDNFGINBA == null)
		{
			return false;
		}
		Rect rect = NPIGDAIBGEJ.KEJAMFCGLEA(BDPDNFGINBA, rectTransform, IEELGIJIDAL);
		float num = PNNHIFDCKHP(new Bounds(rect.center, rect.size), rectTransform.rect);
		if (Mathf.Approximately(num, 0f))
		{
			return true;
		}
		Vector2 anchoredPosition = DGDEAALIDFK.content.anchoredPosition;
		anchoredPosition.y += num;
		DGDEAALIDFK.StopMovement();
		DGDEAALIDFK.content.anchoredPosition = anchoredPosition;
		DGDEAALIDFK.verticalNormalizedPosition = Mathf.Clamp01(DGDEAALIDFK.verticalNormalizedPosition);
		return true;
	}

	public static bool CGIOBPOKJAL(ScrollRect DGDEAALIDFK, RectTransform PELLKEJMBKO)
	{
		RectTransform rectTransform = DIMGECHGCHI(DGDEAALIDFK);
		if (DGDEAALIDFK == null || rectTransform == null || DGDEAALIDFK.content == null || PELLKEJMBKO == null || !PELLKEJMBKO.gameObject.activeInHierarchy)
		{
			return false;
		}
		Canvas.ForceUpdateCanvases();
		float num = PNNHIFDCKHP(RectTransformUtility.CalculateRelativeRectTransformBounds(rectTransform, PELLKEJMBKO), rectTransform.rect);
		if (Mathf.Approximately(num, 0f))
		{
			return true;
		}
		Vector2 anchoredPosition = DGDEAALIDFK.content.anchoredPosition;
		anchoredPosition.y += num;
		DGDEAALIDFK.StopMovement();
		DGDEAALIDFK.content.anchoredPosition = anchoredPosition;
		DGDEAALIDFK.verticalNormalizedPosition = Mathf.Clamp01(DGDEAALIDFK.verticalNormalizedPosition);
		DGDEAALIDFK.velocity = Vector2.zero;
		return true;
	}

	public static bool JLGLMJDKBAB(ScrollRect DGDEAALIDFK, RectTransform PELLKEJMBKO)
	{
		RectTransform rectTransform = DIMGECHGCHI(DGDEAALIDFK);
		if (rectTransform == null || PELLKEJMBKO == null || !PELLKEJMBKO.gameObject.activeInHierarchy)
		{
			return false;
		}
		Canvas.ForceUpdateCanvases();
		Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(rectTransform, PELLKEJMBKO);
		Rect rect = rectTransform.rect;
		if (bounds.min.y >= rect.yMin - 1f)
		{
			return bounds.max.y <= rect.yMax + 1f;
		}
		return false;
	}

	public static ScrollRect DGOCNHCLOMA(Transform IMJEPJKHLDA)
	{
		Transform transform = IMJEPJKHLDA;
		while (transform != null)
		{
			ScrollRect component = transform.GetComponent<ScrollRect>();
			if (component != null)
			{
				return component;
			}
			transform = transform.parent;
		}
		return null;
	}

	public static bool LDBLIHCLJFN(ScrollRect DGDEAALIDFK, RectTransform PELLKEJMBKO)
	{
		RectTransform rectTransform = DIMGECHGCHI(DGDEAALIDFK);
		if (DGDEAALIDFK == null || rectTransform == null || DGDEAALIDFK.content == null || PELLKEJMBKO == null || !PELLKEJMBKO.gameObject.activeInHierarchy)
		{
			return false;
		}
		Canvas.ForceUpdateCanvases();
		float num = KOBMFCLNKHN(RectTransformUtility.CalculateRelativeRectTransformBounds(rectTransform, PELLKEJMBKO), rectTransform.rect);
		if (Mathf.Approximately(num, 0f))
		{
			return true;
		}
		Vector2 anchoredPosition = DGDEAALIDFK.content.anchoredPosition;
		anchoredPosition.y += num;
		DGDEAALIDFK.StopMovement();
		DGDEAALIDFK.content.anchoredPosition = anchoredPosition;
		DGDEAALIDFK.verticalNormalizedPosition = Mathf.Clamp01(DGDEAALIDFK.verticalNormalizedPosition);
		DGDEAALIDFK.velocity = Vector2.zero;
		return true;
	}

	private static float KOBMFCLNKHN(Bounds MGILJJMIMII, Rect JGDDFJNGHGF)
	{
		if (MGILJJMIMII.max.y <= JGDDFJNGHGF.yMin)
		{
			return JGDDFJNGHGF.yMin + 1f - MGILJJMIMII.max.y;
		}
		if (MGILJJMIMII.min.y >= JGDDFJNGHGF.yMax)
		{
			return JGDDFJNGHGF.yMax - 1f - MGILJJMIMII.min.y;
		}
		return 0f;
	}

	public static RectTransform DIMGECHGCHI(ScrollRect DGDEAALIDFK)
	{
		if (DGDEAALIDFK == null)
		{
			return null;
		}
		if (!(DGDEAALIDFK.viewport != null))
		{
			return DGDEAALIDFK.transform as RectTransform;
		}
		return DGDEAALIDFK.viewport;
	}

	private static float PNNHIFDCKHP(Bounds MGILJJMIMII, Rect JGDDFJNGHGF)
	{
		if (MGILJJMIMII.size.y > JGDDFJNGHGF.height + 1f)
		{
			if (MGILJJMIMII.max.y <= JGDDFJNGHGF.yMin)
			{
				return JGDDFJNGHGF.yMin + 1f - MGILJJMIMII.max.y;
			}
			if (MGILJJMIMII.min.y >= JGDDFJNGHGF.yMax)
			{
				return JGDDFJNGHGF.yMax - 1f - MGILJJMIMII.min.y;
			}
			return 0f;
		}
		if (MGILJJMIMII.min.y < JGDDFJNGHGF.yMin - 1f)
		{
			return JGDDFJNGHGF.yMin - MGILJJMIMII.min.y;
		}
		if (MGILJJMIMII.max.y > JGDDFJNGHGF.yMax + 1f)
		{
			return JGDDFJNGHGF.yMax - MGILJJMIMII.max.y;
		}
		return 0f;
	}
}
