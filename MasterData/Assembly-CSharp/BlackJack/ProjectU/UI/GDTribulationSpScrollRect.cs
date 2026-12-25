using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationSpScrollRect : ScrollRect
{
	public float EmptyItemTotalWidth;

	private Tweener m_defaultTweener;

	public override void OnEndDrag(PointerEventData p1)
	{
		base.OnEndDrag(p1);
		if (EmptyItemTotalWidth < float.Epsilon)
		{
			return;
		}
		float width = viewport.rect.width;
		float width2 = content.rect.width;
		float num = Mathf.Clamp01((width2 - EmptyItemTotalWidth - width) / (width2 - width));
		if (horizontalNormalizedPosition > num)
		{
			m_defaultTweener = DOTween.To(() => horizontalNormalizedPosition, (float num2) =>
			{
				horizontalNormalizedPosition = num2;
			}, num, 0.5f);
			m_defaultTweener.SetEase(DOTween.defaultEaseType);
			horizontalNormalizedPosition = num;
		}
	}

	public override void OnBeginDrag(PointerEventData p1)
	{
		ResetTweener(m_defaultTweener);
		base.OnBeginDrag(p1);
	}

	private void ResetTweener(Tweener p1, bool p2 = false)
	{
		if (p1 != null && p1.active && p1.IsPlaying())
		{
			p1.Kill(p2);
		}
	}
}
