using UnityEngine;

public class VideoPanelAspectRatioCtrl : MonoBehaviour
{
	public float maxAspectRatio = 2.17f;

	public RectTransform referenceRectTrans;

	private RectTransform ENKDIIPOMBE;

	private const float LDHBHFAHONK = 2.17f;

	private void Start()
	{
		ENKDIIPOMBE = transform.parent as RectTransform;
		if (referenceRectTrans == null)
		{
			referenceRectTrans = ENKDIIPOMBE;
		}
		maxAspectRatio = 2.17f;
	}

	public void Update()
	{
		if (!(referenceRectTrans == null))
		{
			float width = referenceRectTrans.rect.width;
			float height = referenceRectTrans.rect.height;
			if (width / height > maxAspectRatio)
			{
				float num = maxAspectRatio * height;
				(transform as RectTransform).sizeDelta = new Vector2(num - width, 0f);
			}
		}
	}
}
