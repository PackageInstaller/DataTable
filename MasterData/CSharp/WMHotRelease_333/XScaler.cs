using UnityEngine;
using UnityEngine.UI;

public class XScaler : HotBehaviour
{
	public int XOrigin = 2340;

	public bool onlyMagnify;

	private CanvasScaler _canvasScaler;

	private float _lastMatchVal;

	private RectTransform _canvasRect;

	private void Start()
	{
		_canvasScaler = UIRootCtrl.inst.defaultCanvasScaler;
		_canvasRect = UIRootCtrl.inst.defaultCanvas.GetComponent<RectTransform>();
		Scaler();
	}

	public void Scaler()
	{
		_lastMatchVal = _canvasScaler.matchWidthOrHeight;
		Vector2 sizeDelta = _canvasRect.sizeDelta;
		if (onlyMagnify && sizeDelta.x < (float)XOrigin)
		{
			transform.localScale = Vector3.one;
		}
		else
		{
			transform.localScale = sizeDelta.x / (float)XOrigin * Vector3.one;
		}
	}

	public override void Update()
	{
		Scaler();
		if (Mathf.Abs(_lastMatchVal - _canvasScaler.matchWidthOrHeight) > 0.01f)
		{
			Scaler();
		}
	}
}
