using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class AutoFadeGridCtrl : HotBehaviour
{
	public Image Img;

	private Sequence _seq;

	private void OnEnable()
	{
		Img.color = new Color(1f, 1f, 1f, 0f);
		float delay = Random.Range(0f, 0.5f);
		float duration = Random.Range(1f, 2f);
		_seq = DOTween.Sequence();
		_seq.SetDelay(delay);
		_seq.Append(Img.DOFade(1f, duration));
		_seq.Append(Img.DOFade(0f, duration));
		_seq.SetLoops(-1);
	}

	private void OnDisable()
	{
		_seq.Complete();
		_seq = null;
	}
}
