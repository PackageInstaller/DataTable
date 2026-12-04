using CustomGamePlay;
using UnityEngine;
using UnityEngine.UI;
using cfg.GamePlay;

namespace CSnap.Client;

public class CrosshairPanel_HG_HipFire_M1895 : CrosshairPanelBase_V1
{
	private MonoCrosshairPanel_HG_HipFire_M1895 monoData;

	private Vector3 midNormalLocation;

	protected override void Initialize()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoCrosshairPanel_HG_HipFire_M1895>();
		}
		midNormalLocation = monoData.imgMid.GetComponent<RectTransform>().localPosition;
		CenterPointOffset = true;
		base.Initialize();
	}

	protected override Image GetCenterPoint()
	{
		return monoData.imgMid;
	}

	protected override RectTransform GetHitFeedback()
	{
		return monoData.transHitFeedback.GetComponent<RectTransform>();
	}

	protected override Image[] GetHitFeedbackImages()
	{
		if (_HitFeedbackImages != null)
		{
			return _HitFeedbackImages;
		}
		_HitFeedbackImages = new Image[4] { monoData.imgHit1, monoData.imgHit2, monoData.imgHit3, monoData.imgHit4 };
		return _HitFeedbackImages;
	}

	protected override Material GetAmmoCountMat()
	{
		return monoData.imgAmmocount.material;
	}

	protected override void RefreshCurAmmoCountUI()
	{
		BaseFireLogicConfigData weaponFireLogicValue = WeaponConfigManager.Manager.GetWeaponFireLogicValue(world, weapon, fireLogic.m_FireMode);
		if (weaponFireLogicValue != null)
		{
			ushort finalMaxClipAmmo = WeaponUtil.GetFinalMaxClipAmmo(world, weapon, role, weaponFireLogicValue.ClipAmmoCount);
			float value = (float)curAmmoCount / (float)(int)finalMaxClipAmmo;
			monoData.sliderBullet.value = value;
		}
	}

	protected override void DoSpreadAnim()
	{
	}

	protected override void DoShrinkAnim()
	{
	}

	protected override void RevertCrossHair()
	{
		monoData.imgMid.GetComponent<RectTransform>().localPosition = midNormalLocation;
	}

	protected override void UpdateUISpread()
	{
	}

	protected override void UpdateCrosshairHitEnemyEtc_Impl()
	{
		if (crosshairHitEnemyEtc)
		{
			monoData.imgMid.color = Color_HitEnemyEtc;
		}
		else
		{
			monoData.imgMid.color = Color_NotHitEnemyEtc;
		}
	}

	protected override void ShowCompleteCrosshair()
	{
		monoData.imgMid.gameObject.SetActive(value: true);
	}

	protected override void ShowReloadUIOnly()
	{
		monoData.imgMid.gameObject.SetActive(value: false);
	}

	protected override void ShowAmmoCountUI()
	{
		monoData.imgAmmocount.gameObject.SetActive(value: true);
	}

	protected override void HideAmmoCountUI()
	{
		monoData.imgAmmocount.gameObject.SetActive(value: false);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoCrosshairPanel_HG_HipFire_M1895>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
