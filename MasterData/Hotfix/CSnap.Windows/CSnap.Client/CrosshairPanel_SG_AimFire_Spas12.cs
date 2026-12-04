using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using UnityEngine;
using UnityEngine.UI;
using cfg.GamePlay;

namespace CSnap.Client;

public class CrosshairPanel_SG_AimFire_Spas12 : CrosshairPanelBase_V1
{
	private MonoCrosshairPanel_SG_AimFire_Spas12 monoData;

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

	private Vector3 midNormalLocation;

	private Vector3 leftNormalLocation;

	private Vector3 rightNormalLocation;

	private Vector3 topNormalLocation;

	private Vector3 botNormalLocation;

	private Vector3 leftSpreadLocation;

	private Vector3 rightSpreadLocation;

	private Image midImage;

	private Image topImage;

	private Image botImage;

	private Image leftImage;

	private Image rightImage;

	private RectTransform trans_mid;

	private RectTransform trans_left;

	private RectTransform trans_right;

	private RectTransform trans_top;

	private RectTransform trans_bot;

	private RectTransform trans_leftSpread;

	private RectTransform trans_rightSpread;

	private List<GameObject> bullets;

	private UIList bulletItemList;

	[Header("强化子弹显示准星颜色")]
	public Color strongerBulletColor;

	[Header("普通子弹显示准星颜色")]
	public Color normalBulletColor;

	protected override void Initialize()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoCrosshairPanel_SG_AimFire_Spas12>();
		}
		trans_mid = monoData.imgMid.GetComponent<RectTransform>();
		trans_left = monoData.imgLeft.GetComponent<RectTransform>();
		trans_right = monoData.imgRight.GetComponent<RectTransform>();
		trans_top = monoData.imgTop.GetComponent<RectTransform>();
		trans_bot = monoData.imgBot.GetComponent<RectTransform>();
		trans_leftSpread = monoData.imgSpreadLeftArrow.GetComponent<RectTransform>();
		trans_rightSpread = monoData.imgSpreadRightArrow.GetComponent<RectTransform>();
		midImage = monoData.imgMid.GetComponent<Image>();
		topImage = monoData.imgTop.GetComponent<Image>();
		botImage = monoData.imgBot.GetComponent<Image>();
		leftImage = monoData.imgLeft.GetComponent<Image>();
		rightImage = monoData.imgRight.GetComponent<Image>();
		midNormalLocation = trans_mid.localPosition;
		leftNormalLocation = trans_left.localPosition;
		rightNormalLocation = trans_right.localPosition;
		topNormalLocation = trans_top.localPosition;
		botNormalLocation = trans_bot.localPosition;
		leftSpreadLocation = trans_leftSpread.localPosition;
		rightSpreadLocation = trans_rightSpread.localPosition;
		CenterPointOffset = true;
		bulletItemList = monoData.contentBullet.GetComponent<UIList>();
		bullets = CollectionPool<List<GameObject>, GameObject>.Get();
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
		monoData.txtNum.text = IntToStringCache.ToStringCached(curAmmoCount);
		ShowBulletGo();
	}

	private void ShowBulletGo()
	{
		BaseFireLogicConfigData weaponFireLogicValue = WeaponConfigManager.Manager.GetWeaponFireLogicValue(world, weapon, fireLogic.m_FireMode);
		if (weaponFireLogicValue == null)
		{
			return;
		}
		ushort finalMaxClipAmmo = WeaponUtil.GetFinalMaxClipAmmo(world, weapon, role, weaponFireLogicValue.ClipAmmoCount);
		if (bullets == null)
		{
			bullets = CollectionPool<List<GameObject>, GameObject>.Get();
		}
		if (bullets.Count < finalMaxClipAmmo)
		{
			while (bullets.Count < finalMaxClipAmmo)
			{
				if (bulletItemList != null)
				{
					bullets.Add(bulletItemList.AddListItem());
				}
			}
		}
		for (int i = 0; i < finalMaxClipAmmo; i++)
		{
			if (i < curAmmoCount)
			{
				bullets.get_Item(i).SetActive(value: true);
			}
			else
			{
				bullets.get_Item(i).SetActive(value: false);
			}
		}
		if (((int)weapon.GetComponent<WeaponFireStateComponent>().m_FireCountPersist + 1) % 3 == 0)
		{
			Image image = leftImage;
			Image image2 = rightImage;
			Image image3 = topImage;
			Color color = (botImage.color = strongerBulletColor);
			Color color3 = (image3.color = color);
			Color color5 = (image2.color = color3);
			image.color = color5;
		}
		else
		{
			Image image4 = leftImage;
			Image image5 = rightImage;
			Image image6 = topImage;
			Color color = (botImage.color = normalBulletColor);
			Color color3 = (image6.color = color);
			Color color5 = (image5.color = color3);
			image4.color = color5;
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
		trans_leftSpread.localPosition = leftSpreadLocation;
		trans_rightSpread.localPosition = rightSpreadLocation;
		Image image = leftImage;
		Image image2 = rightImage;
		Image image3 = topImage;
		Color color = (botImage.color = normalBulletColor);
		Color color3 = (image3.color = color);
		Color color5 = (image2.color = color3);
		image.color = color5;
	}

	protected override void UpdateUISpread()
	{
		float num = SpreadCoeff * fireLogic.m_TotalSpread_Final;
		Vector3 vector = new Vector3(0f - num, 0f, 0f);
		Vector3 vector2 = new Vector3(num, 0f, 0f);
		Vector3 vector3 = new Vector3(0f, num, 0f);
		Vector3 vector4 = new Vector3(0f, 0f - num, 0f);
		trans_left.localPosition = leftNormalLocation + vector;
		trans_leftSpread.localPosition = leftSpreadLocation + vector;
		trans_right.localPosition = rightNormalLocation + vector2;
		trans_rightSpread.localPosition = rightSpreadLocation + vector;
		trans_top.localPosition = topNormalLocation + vector3;
		trans_bot.localPosition = botNormalLocation + vector4;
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

	protected override void OnClose()
	{
		bulletItemList.IdleAll();
		CollectionPool<List<GameObject>, GameObject>.Release(bullets);
		base.OnClose();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoCrosshairPanel_SG_AimFire_Spas12>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
