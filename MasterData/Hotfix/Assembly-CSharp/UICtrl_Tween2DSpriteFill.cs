using UnityEngine;

public class UICtrl_Tween2DSpriteFill : UITweener
{
	public float From;

	public float To = 1f;

	private UI2DSprite[] _array2DSprite;

	protected override void OnUpdate(float factor, bool isFinished)
	{
		float fill = From * (1f - factor) + To * factor;
		setFill(fill);
	}

	private void Awake()
	{
		init();
	}

	private void init()
	{
		_array2DSprite = gameObject.GetComponentsInChildren<UI2DSprite>(includeInactive: true);
	}

	private void setFill(float in_fill)
	{
		in_fill = Mathf.Clamp(in_fill, 0f, 1f);
		if (_array2DSprite != null)
		{
			for (int i = 0; i < _array2DSprite.Length; i++)
			{
				_array2DSprite[i].fillAmount = in_fill;
			}
		}
	}
}
