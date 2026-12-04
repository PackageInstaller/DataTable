using System;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

[Obsolete]
public class CrosshairPanel : CrosshairPanelBase
{
	[Header("策划配置 | 基础间距")]
	public float BaseInterval = 20f;

	[Header("策划配置 | 准星UI十字瞄准敌人等时的颜色")]
	public Color Color_HitEnemyEtc = Color.red;

	[Header("策划配置 | 准星UI十字未瞄准敌人等时的颜色")]
	public Color Color_NotHitEnemyEtc = Color.white;

	private RectTransform up;

	private RectTransform down;

	private RectTransform left;

	private RectTransform right;

	protected MonoCrosshairPanel monoData;

	private RectTransform Up
	{
		get
		{
			if (!up)
			{
				return up = monoData.imgcrosshairup.rectTransform;
			}
			return up;
		}
	}

	private RectTransform Down
	{
		get
		{
			if (!down)
			{
				return down = monoData.imgcrosshairdown.rectTransform;
			}
			return down;
		}
	}

	private RectTransform Left
	{
		get
		{
			if (!left)
			{
				return left = monoData.imgcrosshairleft.rectTransform;
			}
			return left;
		}
	}

	private RectTransform Right
	{
		get
		{
			if (!right)
			{
				return right = monoData.imgcrosshairright.rectTransform;
			}
			return right;
		}
	}

	protected override void Initialize()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoCrosshairPanel>();
		}
		base.Initialize();
	}

	protected override Image GetCenterPoint()
	{
		return monoData.imgpoint;
	}

	protected override void UpdateUISpread()
	{
		float num = BaseInterval * (1f + CurrentSpreadValue);
		Up.anchoredPosition = new Vector2(Up.anchoredPosition.x, num);
		Down.anchoredPosition = new Vector2(Down.anchoredPosition.x, 0f - num);
		Left.anchoredPosition = new Vector2(0f - num, Left.anchoredPosition.y);
		Right.anchoredPosition = new Vector2(num, Right.anchoredPosition.y);
	}

	protected override void UpdateCrosshairHitEnemyEtc_Impl()
	{
		if (crosshairHitEnemyEtc)
		{
			monoData.imgcrosshairup.color = Color_HitEnemyEtc;
			monoData.imgcrosshairdown.color = Color_HitEnemyEtc;
			monoData.imgcrosshairleft.color = Color_HitEnemyEtc;
			monoData.imgcrosshairright.color = Color_HitEnemyEtc;
		}
		else
		{
			monoData.imgcrosshairup.color = Color_NotHitEnemyEtc;
			monoData.imgcrosshairdown.color = Color_NotHitEnemyEtc;
			monoData.imgcrosshairleft.color = Color_NotHitEnemyEtc;
			monoData.imgcrosshairright.color = Color_NotHitEnemyEtc;
		}
	}

	protected override void ShowCompleteCrosshair()
	{
		monoData.imgpoint.gameObject.SetActive(value: true);
		monoData.imgcrosshairup.gameObject.SetActive(value: true);
		monoData.imgcrosshairdown.gameObject.SetActive(value: true);
		monoData.imgcrosshairleft.gameObject.SetActive(value: true);
		monoData.imgcrosshairright.gameObject.SetActive(value: true);
	}

	protected override void ShowReloadUIOnly()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void OnClose()
	{
	}
}
