using UnityEngine;
using UnityEngine.UI;

public class LoginScaler : HotBehaviour
{
	public Vector2 textureOriginSize = new Vector2(2048f, 1024f);

	public int extraSize;

	private CanvasScaler _canvasScaler;

	private float _lastMatchVal;

	private void Start()
	{
		Scaler();
	}

	public void Scaler()
	{
		_canvasScaler = UIRootCtrl.inst.defaultCanvasScaler;
		_lastMatchVal = _canvasScaler.matchWidthOrHeight;
		Vector2 sizeDelta = UIRootCtrl.inst.defaultCanvas.GetComponent<RectTransform>().sizeDelta;
		float num = sizeDelta.x / sizeDelta.y;
		Vector2 vector = textureOriginSize;
		float num2 = vector.x / vector.y;
		RectTransform rectTransform = (RectTransform)transform;
		Vector2 zero = Vector2.zero;
		if (num2 > num)
		{
			zero.y = Mathf.CeilToInt(sizeDelta.y);
			zero.x = Mathf.CeilToInt(zero.y / vector.y * vector.x);
		}
		else
		{
			zero.x = Mathf.CeilToInt(sizeDelta.x);
			zero.y = Mathf.CeilToInt(zero.x / vector.x * vector.y);
		}
		zero.y += extraSize;
		zero.x += num2 * (float)extraSize;
		rectTransform.transform.localScale = new Vector3(zero.x / vector.x, zero.y / vector.y, 1f);
	}

	public void UpdateSize(Vector2 size)
	{
		textureOriginSize = size;
		Scaler();
	}

	public override void Update()
	{
		Scaler();
	}
}
