using System;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

[Obsolete]
public class CrosshairPanel_point : CrosshairPanelBase
{
	private MonoCrosshairPanel_point monoData;

	protected override void Initialize()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoCrosshairPanel_point>();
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
	}

	protected override void UpdateCrosshairHitEnemyEtc_Impl()
	{
	}

	protected override void ShowCompleteCrosshair()
	{
		monoData.imgmid.gameObject.SetActive(value: true);
	}

	protected override void ShowReloadUIOnly()
	{
		monoData.imgmid.gameObject.SetActive(value: false);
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
