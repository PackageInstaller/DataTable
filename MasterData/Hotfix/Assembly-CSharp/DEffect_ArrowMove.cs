using DG.Tweening;
using UnityEngine;

public class DEffect_ArrowMove : MonoBehaviour
{
	private readonly float _up_posY = 30f;

	private readonly float _down_posY = 10f;

	private RectTransform _arrow;

	private void Start()
	{
		_arrow = GetComponent<RectTransform>();
		DoLoopTween();
	}

	private void DoLoopTween()
	{
		DOTween.To(() => _arrow.anchoredPosition, (Vector2 a) =>
		{
			_arrow.anchoredPosition = a;
		}, new Vector2(0f, _down_posY), 0.8f).OnComplete(() =>
		{
			DOTween.To(() => _arrow.anchoredPosition, (Vector2 a) =>
			{
				_arrow.anchoredPosition = a;
			}, new Vector2(0f, _up_posY), 0.8f).OnComplete(DoLoopTween);
		});
	}
}
