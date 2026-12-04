using CSnap.Gameplay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class UTCAAmmoTextOperator : IUTCAMonoOperator<UTCAAmmoParam>, IUTCAMonoOperatorBase, IResetable, IUTCATickable
{
	public UITextMeshPro Text;

	public CanvasGroup textCanvasGroup;

	public bool LowAmmoColor = true;

	public UTCALowAmmoConfig Config;

	private Color initColor;

	private bool isLowAmmoAnim;

	private bool alphaUping;

	private float tempdelay;

	public void Init()
	{
		initColor = Text.color;
	}

	public void OperateMono(UTCAAmmoParam param)
	{
		Text.text = IntToStringCache.ToStringCached(param.curAmmoCount);
		if (param.ValueChanged)
		{
			if ((float)param.curAmmoCount <= (float)param.maxAmmoCount * Config.LowAmmoPercent)
			{
				isLowAmmoAnim = true;
				tempdelay = Config.LowAmmoDelayTime;
			}
			else
			{
				isLowAmmoAnim = false;
				tempdelay = 0f;
				RevertAlpha();
			}
		}
		if (LowAmmoColor)
		{
			if ((float)param.curAmmoCount <= (float)param.maxAmmoCount * Config.LowAmmoPercentRange)
			{
				Text.color = Config.LowAmmoPercentColor;
			}
			else
			{
				Text.color = Color.white;
			}
		}
	}

	public void TickProgress()
	{
		if (isLowAmmoAnim)
		{
			if (tempdelay > 0f)
			{
				tempdelay -= Time.deltaTime;
			}
			else
			{
				TickAlpha();
			}
		}
	}

	private void TickAlpha()
	{
		if (!textCanvasGroup)
		{
			return;
		}
		if (alphaUping)
		{
			textCanvasGroup.alpha += Time.deltaTime / Config.LowAmmoAlphaTime;
			if (textCanvasGroup.alpha >= 1f)
			{
				alphaUping = false;
			}
		}
		else
		{
			textCanvasGroup.alpha -= Time.deltaTime / Config.LowAmmoAlphaTime;
			if (textCanvasGroup.alpha <= 0f)
			{
				alphaUping = true;
			}
		}
	}

	private void RevertAlpha()
	{
		if ((bool)textCanvasGroup)
		{
			textCanvasGroup.alpha = 1f;
		}
	}

	public void Dispose()
	{
		RevertAlpha();
		Text.color = initColor;
		textCanvasGroup.alpha = 1f;
		textCanvasGroup = null;
		Text = null;
		LowAmmoColor = true;
		initColor = Color.white;
		isLowAmmoAnim = false;
		alphaUping = false;
		tempdelay = 0f;
	}

	public void Reset()
	{
	}
}
