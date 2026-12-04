using System;
using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class CrosshairPanel_MG_AimFire_Pkp : CrosshairPanelBase_V1
{
	private MonoCrosshairPanel_MG_AimFire_Pkp monoData;

	[Header("策划配置 | 一级距离分档，用于显示第一个距离角标")]
	public Vector2 firstDistanceSection = new Vector2(0f, 10f);

	[Header("策划配置 | 二级距离分档，用于显示第二个距离角标")]
	public Vector2 secondDistanceSection = new Vector2(10f, 35f);

	[Header("策划配置 | 三级距离分档，用于显示第三个距离角标")]
	public Vector2 thirdDistanceSection = new Vector2(35f, 100f);

	[Header("策划配置 | 距离角标激活显示颜色")]
	public Color distanceShowColor;

	[Header("策划配置 | 距离角标基础显示颜色")]
	public Color distanceShowBaseColor;

	[Header("初始阶段")]
	public Color color0 = Color.yellow;

	[Header("过热阶段")]
	public Color color100 = Color.red;

	private Vector3 midNormalLocation;

	private Vector3 topNormalLocation;

	private Vector3 botNormalLocation;

	private Vector3 leftNormalLocation;

	private Vector3 rightNormalLocation;

	private Vector3 leftFrameNormalLocation;

	private Vector3 rightFrameNormalLocation;

	private Vector3 leftSpreadLocation;

	private Vector3 rightSpreadLocation;

	private RectTransform trans_mid;

	private RectTransform trans_top;

	private RectTransform trans_bot;

	private RectTransform trans_left;

	private RectTransform trans_right;

	private RectTransform trans_leftFrame;

	private RectTransform trans_rightFrame;

	private RectTransform trans_leftSpread;

	private RectTransform trans_rightSpread;

	private GameObject go_grpMain;

	private GameObject go_LoadLimit;

	private bool bOverheat;

	protected override void Initialize()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoCrosshairPanel_MG_AimFire_Pkp>();
		}
		go_grpMain = monoData.goGrpMain;
		go_LoadLimit = monoData.goLoadLimit;
		trans_mid = monoData.imgMid.GetComponent<RectTransform>();
		trans_top = monoData.imgTop.GetComponent<RectTransform>();
		trans_bot = monoData.imgBot.GetComponent<RectTransform>();
		trans_left = monoData.imgLeft.GetComponent<RectTransform>();
		trans_right = monoData.imgRight.GetComponent<RectTransform>();
		trans_leftFrame = monoData.imgFrame1.GetComponent<RectTransform>();
		trans_rightFrame = monoData.imgFrame2.GetComponent<RectTransform>();
		trans_leftSpread = monoData.imgSpreadLeftArrow.GetComponent<RectTransform>();
		trans_rightSpread = monoData.imgSpreadRightArrow.GetComponent<RectTransform>();
		midNormalLocation = trans_mid.localPosition;
		topNormalLocation = trans_top.localPosition;
		botNormalLocation = trans_bot.localPosition;
		leftNormalLocation = trans_left.localPosition;
		rightNormalLocation = trans_right.localPosition;
		leftFrameNormalLocation = trans_leftFrame.localPosition;
		rightFrameNormalLocation = trans_rightFrame.localPosition;
		leftSpreadLocation = trans_leftSpread.localPosition;
		rightSpreadLocation = trans_rightSpread.localPosition;
		CenterPointOffset = true;
		base.Initialize();
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		ShowPlayerHud(monoData.transHpInfo);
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

	protected override void SetDistanceShow()
	{
		if (Distance.HasValue)
		{
			monoData.txtDis.text = IntToStringCache.ToStringCached((int)Distance.Value);
			if (Distance >= firstDistanceSection.x)
			{
				monoData.imgArrow1.color = distanceShowColor;
			}
			else
			{
				monoData.imgArrow1.color = distanceShowBaseColor;
			}
			if (Distance >= secondDistanceSection.x)
			{
				monoData.imgArrow2.color = distanceShowColor;
			}
			else
			{
				monoData.imgArrow2.color = distanceShowBaseColor;
			}
			if (Distance >= thirdDistanceSection.x)
			{
				monoData.imgArrow3.color = distanceShowColor;
			}
			else
			{
				monoData.imgArrow3.color = distanceShowBaseColor;
			}
		}
		else
		{
			monoData.txtDis.text = "∞";
		}
	}

	protected override void RefreshCurAmmoCountUI()
	{
		if (weapon == null || !(weapon.GetComponent<BaseCombatActorComponent>().BaseCombatActor is CombatActorWeapon combatActorWeapon))
		{
			return;
		}
		WeaponAdditionOverheatComponent weaponAdditionOverheatComponent = combatActorWeapon.GetWeaponAdditionOverheatComponent();
		if (weaponAdditionOverheatComponent == null)
		{
			return;
		}
		float? num = weaponAdditionOverheatComponent.OverheatPointsTotalAmount;
		if (!num.HasValue)
		{
			return;
		}
		float num2 = weaponAdditionOverheatComponent.CurrentOverheatPoint / num.Value;
		Color color = Color.Lerp(color0, color100, num2);
		monoData.imgFillColor.color = color;
		monoData.sliderBullet.value = num2;
		monoData.imgBullet.color = color;
		if (!bOverheat && weaponAdditionOverheatComponent.OverheatState == EOverheatState.CompletelyOverheat)
		{
			bOverheat = true;
		}
		if (!bOverheat)
		{
			return;
		}
		if (weaponAdditionOverheatComponent.OverheatState == EOverheatState.CompletelyOverheat)
		{
			if (go_grpMain.activeSelf)
			{
				go_grpMain.SetActive(value: false);
			}
			if (!go_LoadLimit.activeSelf)
			{
				go_LoadLimit.SetActive(value: true);
			}
		}
		else
		{
			go_grpMain.SetActive(value: true);
			go_LoadLimit.SetActive(value: false);
			bOverheat = false;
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
		trans_top.localPosition = topNormalLocation;
		trans_bot.localPosition = botNormalLocation;
		trans_leftFrame.localPosition = leftFrameNormalLocation;
		trans_rightFrame.localPosition = rightFrameNormalLocation;
		trans_leftSpread.localPosition = leftSpreadLocation;
		trans_rightSpread.localPosition = rightSpreadLocation;
	}

	protected override void UpdateUISpread()
	{
		float num = SpreadCoeff * fireLogic.m_TotalSpread_Final;
		Vector3 vector = new Vector3(0f - num, 0f, 0f);
		Vector3 vector2 = new Vector3(num, 0f, 0f);
		float num2 = num * Mathf.Cos(MathF.PI / 4f);
		float num3 = num * Mathf.Sin(MathF.PI / 4f);
		trans_leftFrame.localPosition = leftFrameNormalLocation + vector;
		trans_rightFrame.localPosition = rightFrameNormalLocation + vector2;
		trans_leftSpread.localPosition = leftSpreadLocation + vector;
		trans_rightSpread.localPosition = rightSpreadLocation + vector;
		trans_left.localPosition = leftNormalLocation + new Vector3(0f - num2, 0f - num3, 0f);
		trans_right.localPosition = rightNormalLocation + new Vector3(num2, num3, 0f);
		trans_top.localPosition = topNormalLocation + new Vector3(0f - num2, num3, 0f);
		trans_bot.localPosition = botNormalLocation + new Vector3(num2, 0f - num3, 0f);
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
			monoData = GetComponent<MonoCrosshairPanel_MG_AimFire_Pkp>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
