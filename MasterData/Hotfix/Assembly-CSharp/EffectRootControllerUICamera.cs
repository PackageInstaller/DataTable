using UnityEngine;

public class EffectRootControllerUICamera : MonoBehaviour
{
	private RectTransform BHJFJHFEIJP;

	public float scale = 1f;

	[SerializeField]
	private float width;

	[SerializeField]
	private float height;

	private void DENBIDPHKCB()
	{
		if (BHJFJHFEIJP != null)
		{
			width = BHJFJHFEIJP.rect.width;
			height = BHJFJHFEIJP.rect.height;
			transform.localScale = new Vector3(width * scale, height * scale, 1f);
		}
	}

	private void Awake()
	{
		BHJFJHFEIJP = transform.parent.GetComponent<RectTransform>();
	}
}
