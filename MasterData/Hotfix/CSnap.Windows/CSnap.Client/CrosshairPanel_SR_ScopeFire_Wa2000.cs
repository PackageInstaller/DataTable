using CSnap.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class CrosshairPanel_SR_ScopeFire_Wa2000 : CrosshairPanelBase_V1
{
	private MonoCrosshairPanel_SR_ScopeFire_Wa2000 monoData;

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

	private Vector3 leftSpreadLocation;

	private Vector3 rightSpreadLocation;

	private RectTransform trans_leftSpread;

	private RectTransform trans_rightSpread;

	private RectTransform trans_mid;

	protected override void Initialize()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoCrosshairPanel_SR_ScopeFire_Wa2000>();
		}
		trans_mid = monoData.imgMid.GetComponent<RectTransform>();
		trans_leftSpread = monoData.imgSpreadLeftArrow.GetComponent<RectTransform>();
		trans_rightSpread = monoData.imgSpreadRightArrow.GetComponent<RectTransform>();
		leftSpreadLocation = trans_leftSpread.localPosition;
		rightSpreadLocation = trans_rightSpread.localPosition;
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
	}

	protected override void DoSpreadAnim()
	{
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
			monoData = GetComponent<MonoCrosshairPanel_SR_ScopeFire_Wa2000>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
