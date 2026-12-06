using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class DEffect_Shark : MonoBehaviour
{
	private Image _image;

	private void Start()
	{
		_image = GetComponent<Image>();
		DoLoopTween();
	}

	private void DoLoopTween()
	{
		DOTween.To(() => _image.color, (Color a) =>
		{
			_image.color = a;
		}, Color.clear, 0.8f).OnComplete(() =>
		{
			DOTween.To(() => _image.color, (Color a) =>
			{
				_image.color = a;
			}, Color.red, 0.8f).OnComplete(DoLoopTween);
		});
	}
}
