using CustomGamePlay;
using UnityEngine;
using UnityEngine.UI;
using cfg.GamePlay;

namespace CSnap.Client;

public class CrosshairPanel_SMG_HipFire_Mp7 : CrosshairPanelBase_V1
{
	private MonoCrosshairPanel_SMG_HipFire_Mp7 monoData;

	private Vector3 midNormalLocation;

	private Vector3 leftNormalLocation;

	private Vector3 rightNormalLocation;

	private Vector3 leftSpreadLocation;

	private Vector3 rightSpreadLocation;

	private RectTransform trans_mid;

	private RectTransform trans_left;

	private RectTransform trans_right;

	private RectTransform trans_leftSpread;

	private RectTransform trans_rightSpread;

	protected override void Initialize()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoCrosshairPanel_SMG_HipFire_Mp7>();
		}
		trans_mid = monoData.imgMid.GetComponent<RectTransform>();
		trans_left = monoData.imgLeft.GetComponent<RectTransform>();
		trans_right = monoData.imgRight.GetComponent<RectTransform>();
		trans_leftSpread = monoData.imgSpreadLeftArrow.GetComponent<RectTransform>();
		trans_rightSpread = monoData.imgSpreadRightArrow.GetComponent<RectTransform>();
		midNormalLocation = trans_mid.localPosition;
		leftNormalLocation = trans_left.localPosition;
		rightNormalLocation = trans_right.localPosition;
		leftSpreadLocation = trans_leftSpread.localPosition;
		rightSpreadLocation = trans_rightSpread.localPosition;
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
		trans_mid.localPosition = midNormalLocation;
		trans_left.localPosition = leftNormalLocation;
		trans_right.localPosition = rightNormalLocation;
		trans_leftSpread.localPosition = leftSpreadLocation;
		trans_rightSpread.localPosition = rightSpreadLocation;
	}

	protected override void UpdateUISpread()
	{
		float num = SpreadCoeff * fireLogic.m_TotalSpread_Final;
		Vector3 vector = new Vector3(0f - num, 0f, 0f);
		Vector3 vector2 = new Vector3(num, 0f, 0f);
		trans_left.localPosition = leftNormalLocation + vector;
		trans_leftSpread.localPosition = leftSpreadLocation + vector;
		trans_right.localPosition = rightNormalLocation + vector2;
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
			monoData = GetComponent<MonoCrosshairPanel_SMG_HipFire_Mp7>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
