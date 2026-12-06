using UnityEngine;

[ExecuteInEditMode]
public class SliceSpriteSlider : MonoBehaviour
{
	[SerializeField]
	[HideInInspector]
	private float _oriLeftBorder;

	[SerializeField]
	[HideInInspector]
	private float _oriRightBorder;

	[SerializeField]
	[HideInInspector]
	private int _oriLength;

	private UI2DSprite _uiSprite;

	public UI2DSprite UiSprite
	{
		get
		{
			if (_uiSprite == null)
			{
				_uiSprite = gameObject.GetComponent<UI2DSprite>();
			}
			return _uiSprite;
		}
	}

	public void SetPhase(float in_phase)
	{
		if (UiSprite == null)
		{
			return;
		}
		float num = Mathf.Clamp(in_phase, 0f, 1f);
		int num2 = (int)((float)_oriLength * num);
		if (num2 == 0)
		{
			NGUITools.SetActive(UiSprite.gameObject, state: false);
			return;
		}
		NGUITools.SetActive(UiSprite.gameObject, state: true);
		if ((float)num2 >= _oriLeftBorder + _oriRightBorder)
		{
			UiSprite.border = new Vector4(_oriLeftBorder, UiSprite.border.y, _oriRightBorder, UiSprite.border.w);
		}
		else if (UiSprite.pivot == UIWidget.Pivot.Left || UiSprite.pivot == UIWidget.Pivot.BottomLeft || UiSprite.pivot == UIWidget.Pivot.TopLeft)
		{
			float z = Mathf.Max(0f, (float)num2 - _oriLeftBorder);
			float x = Mathf.Min(_oriLeftBorder, num2);
			UiSprite.border = new Vector4(x, UiSprite.border.y, z, UiSprite.border.w);
		}
		else if (UiSprite.pivot == UIWidget.Pivot.Right || UiSprite.pivot == UIWidget.Pivot.BottomRight || UiSprite.pivot == UIWidget.Pivot.TopRight)
		{
			float x2 = Mathf.Max(0f, (float)num2 - _oriRightBorder);
			float z2 = Mathf.Min(_oriRightBorder, num2);
			UiSprite.border = new Vector4(x2, UiSprite.border.y, z2, UiSprite.border.w);
		}
		else
		{
			float x3 = num2 / 2;
			float z3 = num2 / 2;
			UiSprite.border = new Vector4(x3, UiSprite.border.y, z3, UiSprite.border.w);
		}
		UiSprite.width = num2;
	}
}
