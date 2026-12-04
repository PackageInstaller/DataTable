using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class UTCAAmmoBlockOperator : IUTCAMonoOperator<UTCAAmmoParam>, IUTCAMonoOperatorBase, IResetable, IUTCARequestData, IUTCATickable
{
	private UTCAAmmoDataCollection _ammoDataCollection;

	private List<RectTransform> bullets;

	private bool isLowAmmoAnim;

	private bool alphaUping;

	private float tempdelay;

	private Color initColor = Color.white;

	private RectTransform LayoutParent;

	private RectTransform tempElement;

	private int cacheMaxAmmoCount;

	public UTCALowAmmoConfig Config;

	public int MaxBulletListCount = 20;

	public UIList bulletItemList;

	public CanvasGroup CanvasGroup;

	public List<Image> SliderColor;

	public void RequestProgressDataCollection(UTCAController controller)
	{
		_ammoDataCollection = controller.RequestProgressDataCollection<UTCAAmmoDataCollection>();
	}

	public void Init()
	{
	}

	public void OperateMono(UTCAAmmoParam param)
	{
		int maxAmmoCount = param.maxAmmoCount;
		if (maxAmmoCount > MaxBulletListCount)
		{
			return;
		}
		if (cacheMaxAmmoCount != param.maxAmmoCount)
		{
			InitBulletSize(param);
			cacheMaxAmmoCount = param.maxAmmoCount;
		}
		if (bullets == null)
		{
			bullets = CollectionPool<List<RectTransform>, RectTransform>.Get();
		}
		if (SliderColor == null)
		{
			SliderColor = CollectionPool<List<Image>, Image>.Get();
		}
		if (bullets.Count < maxAmmoCount && bulletItemList != null)
		{
			while (bullets.Count < maxAmmoCount)
			{
				RectTransform rectTransform = bulletItemList.AddListItem()?.GetComponent<RectTransform>();
				if (!(rectTransform != null))
				{
					break;
				}
				bullets.Add(rectTransform);
				Image componentInChildren = rectTransform.GetComponentInChildren<Image>();
				if (componentInChildren != null)
				{
					initColor = componentInChildren.color;
					SliderColor.Add(componentInChildren);
				}
			}
		}
		float num = 0f;
		for (int i = 0; i < bullets.Count; i++)
		{
			RectTransform rectTransform2 = bullets.get_Item(i);
			if (i < param.curAmmoCount)
			{
				rectTransform2.gameObject.SetActive(value: true);
				rectTransform2.localPosition = new Vector3(num, rectTransform2.localPosition.y);
				num += 2f;
				num += rectTransform2.sizeDelta.x;
			}
			else
			{
				rectTransform2.gameObject.SetActive(value: false);
			}
		}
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
		if (SliderColor == null)
		{
			return;
		}
		if ((float)param.curAmmoCount <= (float)param.maxAmmoCount * Config.LowAmmoPercentRange)
		{
			foreach (Image item in SliderColor)
			{
				item.color = Config.LowAmmoPercentColor;
			}
			return;
		}
		foreach (Image item2 in SliderColor)
		{
			item2.color = initColor;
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

	private void InitBulletSize(UTCAAmmoParam ammoParam)
	{
		int maxAmmoCount = ammoParam.maxAmmoCount;
		if (CanvasGroup == null || bulletItemList == null || bulletItemList.TemplateItem == null)
		{
			return;
		}
		LayoutParent = CanvasGroup.GetComponent<RectTransform>();
		tempElement = bulletItemList.TemplateItem.GetComponent<RectTransform>();
		if (LayoutParent == null || tempElement == null)
		{
			return;
		}
		float num = (maxAmmoCount - 1) * 2;
		float num2 = (LayoutParent.sizeDelta.x - num) / (float)maxAmmoCount;
		if (num2 <= 1f)
		{
			return;
		}
		tempElement.sizeDelta = new Vector2(num2, tempElement.sizeDelta.y);
		if (bullets == null)
		{
			return;
		}
		foreach (RectTransform bullet in bullets)
		{
			RectTransform component = bullet.GetComponent<RectTransform>();
			if (component != null)
			{
				component.sizeDelta = new Vector2(num2, component.sizeDelta.y);
			}
		}
	}

	private void TickAlpha()
	{
		if (!CanvasGroup)
		{
			return;
		}
		if (alphaUping)
		{
			CanvasGroup.alpha += Time.deltaTime / Config.LowAmmoAlphaTime;
			if (CanvasGroup.alpha >= 1f)
			{
				alphaUping = false;
			}
		}
		else
		{
			CanvasGroup.alpha -= Time.deltaTime / Config.LowAmmoAlphaTime;
			if (CanvasGroup.alpha <= 0f)
			{
				alphaUping = true;
			}
		}
	}

	private void RevertAlpha()
	{
		if ((bool)CanvasGroup)
		{
			CanvasGroup.alpha = 1f;
		}
	}

	public void Dispose()
	{
		RevertAlpha();
		_ammoDataCollection = null;
		if (SliderColor != null)
		{
			foreach (Image item in SliderColor)
			{
				item.color = initColor;
			}
		}
		isLowAmmoAnim = false;
		alphaUping = false;
		tempdelay = 0f;
		initColor = Color.white;
		cacheMaxAmmoCount = 0;
		bulletItemList.RemoveAll();
		bullets?.Clear();
		SliderColor?.Clear();
	}

	public void Reset()
	{
	}
}
