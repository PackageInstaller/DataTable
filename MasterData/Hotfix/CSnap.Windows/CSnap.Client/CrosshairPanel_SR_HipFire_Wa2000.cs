using CustomGamePlay;
using UnityEngine;
using UnityEngine.UI;
using cfg.GamePlay;

namespace CSnap.Client;

public class CrosshairPanel_SR_HipFire_Wa2000 : CrosshairPanelBase_V1
{
	private MonoCrosshairPanel_SR_HipFire_Wa2000 monoData;

	private Vector3 leftSpreadLocation;

	private Vector3 rightSpreadLocation;

	private RectTransform trans_leftSpread;

	private RectTransform trans_rightSpread;

	private RectTransform trans_mid;

	protected override void Initialize()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoCrosshairPanel_SR_HipFire_Wa2000>();
		}
		trans_mid = monoData.imgMid.GetComponent<RectTransform>();
		trans_leftSpread = monoData.imgSpreadLeftArrow.GetComponent<RectTransform>();
		trans_rightSpread = monoData.imgSpreadRightArrow.GetComponent<RectTransform>();
		leftSpreadLocation = trans_leftSpread.localPosition;
		rightSpreadLocation = trans_rightSpread.localPosition;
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
		base.DoSpreadAnim();
	}

	protected override void DoShrinkAnim()
	{
	}

	protected override void RevertCrossHair()
	{
		trans_mid.localScale = Vector3.one;
		trans_leftSpread.localPosition = leftSpreadLocation;
		trans_rightSpread.localPosition = rightSpreadLocation;
	}

	protected override void UpdateUISpread()
	{
		float num = SpreadCoeff * fireLogic.m_TotalSpread_Final;
		Vector3 vector = new Vector3(0f - num, 0f, 0f);
		float num2 = 1f + num;
		trans_mid.localScale = new Vector3(num2, num2, 1f);
		trans_leftSpread.localPosition = leftSpreadLocation + vector;
		trans_rightSpread.localPosition = rightSpreadLocation + vector;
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
			monoData = GetComponent<MonoCrosshairPanel_SR_HipFire_Wa2000>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
