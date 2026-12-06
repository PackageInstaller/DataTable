using System.Collections.Generic;
using UnityEngine;

public class UICtrl_TweenAlpha : UITweener
{
	public float From;

	public float To = 1f;

	[Tooltip("是否相对控件alpha值淡入淡出")]
	public bool Relative;

	private List<UIWidget> _arrayWidgets;

	private List<float> _initAlphas;

	protected override void OnUpdate(float factor, bool isFinished)
	{
		float alpha = From * (1f - factor) + To * factor;
		setAlpha(alpha);
	}

	private void Awake()
	{
		init();
	}

	private void init()
	{
		_arrayWidgets = new List<UIWidget>();
		_arrayWidgets.AddRange(gameObject.GetComponentsInChildren<UISprite>(includeInactive: true));
		_arrayWidgets.AddRange(gameObject.GetComponentsInChildren<UI2DSprite>(includeInactive: true));
		_arrayWidgets.AddRange(gameObject.GetComponentsInChildren<UITexture>(includeInactive: true));
		_arrayWidgets.AddRange(gameObject.GetComponentsInChildren<UILabel>(includeInactive: true));
		_initAlphas = _arrayWidgets.ConvertAll((UIWidget i) => i.alpha);
	}

	private void setAlpha(float in_alpha)
	{
		in_alpha = Mathf.Clamp(in_alpha, 0f, 1f);
		for (int num = _arrayWidgets.Count - 1; num >= 0; num--)
		{
			float num2 = in_alpha;
			if (Relative)
			{
				num2 *= _initAlphas.get_Item(num);
			}
			_arrayWidgets.get_Item(num).alpha = num2;
		}
	}
}
