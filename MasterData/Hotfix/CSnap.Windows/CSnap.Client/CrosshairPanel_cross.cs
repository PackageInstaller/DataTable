using System;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

[Obsolete]
public class CrosshairPanel_cross : CrosshairPanelBase
{
	[Header("策划配置 | 基础间距")]
	public float BaseInterval = 20f;

	[Header("策划配置 | 准星UI十字瞄准敌人等时的颜色")]
	public Color Color_HitEnemyEtc = Color.red;

	[Header("策划配置 | 准星UI十字未瞄准敌人等时的颜色")]
	public Color Color_NotHitEnemyEtc = Color.white;

	protected MonoCrosshairPanel_cross_1 monoData;

	private RectTransform Up => monoData.imgtop.rectTransform;

	private RectTransform Down => monoData.imgbot.rectTransform;

	private RectTransform Left => monoData.imgleft.rectTransform;

	private RectTransform Right => monoData.imgright.rectTransform;

	protected override void Initialize()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoCrosshairPanel_cross_1>();
		}
		base.Initialize();
	}

	protected override Image GetCenterPoint()
	{
		return monoData.imgmid;
	}

	protected override RectTransform GetHitFeedback()
	{
		return monoData.hitFeedback;
	}

	protected override Image[] GetHitFeedbackImages()
	{
		if (_HitFeedbackImages != null)
		{
			return _HitFeedbackImages;
		}
		_HitFeedbackImages = new Image[4] { monoData.imghit1, monoData.imghit2, monoData.imghit3, monoData.imghit4 };
		return _HitFeedbackImages;
	}

	protected override Material GetAmmoCountMat()
	{
		return monoData.imgammocount.material;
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
			monoData.imgtop.color = Color_HitEnemyEtc;
			monoData.imgbot.color = Color_HitEnemyEtc;
			monoData.imgleft.color = Color_HitEnemyEtc;
			monoData.imgright.color = Color_HitEnemyEtc;
		}
		else
		{
			monoData.imgtop.color = Color_NotHitEnemyEtc;
			monoData.imgbot.color = Color_NotHitEnemyEtc;
			monoData.imgleft.color = Color_NotHitEnemyEtc;
			monoData.imgright.color = Color_NotHitEnemyEtc;
		}
	}

	protected override void ShowCompleteCrosshair()
	{
		monoData.imgmid.gameObject.SetActive(value: true);
		monoData.imgtop.gameObject.SetActive(value: true);
		monoData.imgbot.gameObject.SetActive(value: true);
		monoData.imgleft.gameObject.SetActive(value: true);
		monoData.imgright.gameObject.SetActive(value: true);
	}

	protected override void ShowReloadUIOnly()
	{
		monoData.imgmid.gameObject.SetActive(value: false);
		monoData.imgtop.gameObject.SetActive(value: false);
		monoData.imgbot.gameObject.SetActive(value: false);
		monoData.imgleft.gameObject.SetActive(value: false);
		monoData.imgright.gameObject.SetActive(value: false);
	}

	protected override void ShowAmmoCountUI()
	{
		monoData.imgammocount.gameObject.SetActive(value: true);
	}

	protected override void HideAmmoCountUI()
	{
		monoData.imgammocount.gameObject.SetActive(value: false);
	}
}
