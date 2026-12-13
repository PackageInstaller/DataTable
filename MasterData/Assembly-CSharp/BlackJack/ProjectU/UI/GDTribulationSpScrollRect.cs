using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationSpScrollRect : ScrollRect
{
	public float EmptyItemTotalWidth;

	private Tweener m_defaultTweener;

	public override void OnEndDrag(PointerEventData _1)
	{
		base.OnEndDrag(_1);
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

	public override void OnBeginDrag(PointerEventData _1)
	{
		ResetTweener(m_defaultTweener);
		base.OnBeginDrag(_1);
	}

	private void ResetTweener(Tweener _1, bool _1 = false)
	{
		if (_1 != null && _1.active && _1.IsPlaying())
		{
			_1.Kill(_1);
		}
	}
}
