using System.Collections;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class PlayerHudItem2D : AUIItemView
{
	[SerializeField]
	[Header("生命值单元对应血量")]
	private int HealthUnitValue = 150;

	[SerializeField]
	[Header("生命值最小单元数")]
	[Range(1f, 100f)]
	private int HealthMinUnitNum = 4;

	[SerializeField]
	[Header("生命值最大单元数")]
	[Range(1f, 100f)]
	private int HealthMaxUnitNum = 30;

	[SerializeField]
	[Header("生命值单元阴影偏移")]
	private int HealthShadowOffset = 2;

	[SerializeField]
	[Header("护盾值单元对应护盾量")]
	private int ArmorUnitValue = 100;

	[SerializeField]
	[Header("护盾值最小单元数")]
	[Range(1f, 100f)]
	private int ArmorMinUnitNum = 6;

	[SerializeField]
	[Header("护盾值最大单元数")]
	[Range(1f, 100f)]
	private int ArmorMaxUnitNum = 30;

	[SerializeField]
	[Header("护盾值单元阴影偏移")]
	private int ArmorShadowOffset = 2;

	[SerializeField]
	[Header("过渡时间")]
	private float ColorDurationTime = 1f;

	[SerializeField]
	[Header("健康色值")]
	private Color32 Color_Normal = new Color32(115, byte.MaxValue, 220, byte.MaxValue);

	[SerializeField]
	[Header("黄血警告阈值")]
	[Range(0f, 1f)]
	private float WarnThreshold = 0.7f;

	[SerializeField]
	[Header("黄血色值")]
	private Color32 Color_Warn = new Color32(byte.MaxValue, 164, 115, byte.MaxValue);

	[SerializeField]
	[Header("红血警告阈值")]
	[Range(0f, 1f)]
	private float ErrorThreshold = 0.35f;

	[SerializeField]
	[Header("红血色值")]
	private Color32 Color_Error = new Color32(byte.MaxValue, 115, 115, byte.MaxValue);

	private MonoPlayerHudItem2D monoData;

	private World _ownerWorld;

	private Entity _ownerEntity;

	public Image img_bg;

	public Image img_hpTrue;

	public UICircleBarController sliderHpShadow;

	public UICircleBarController sliderHpTrue;

	public UICircleBarController sliderArmorShadow;

	public UICircleBarController sliderArmorTrue;

	private bool isInit;

	private bool isListener;

	[SerializeField]
	[Header("血量")]
	private float m_maxHealth;

	[SerializeField]
	[Header("护盾")]
	private float m_maxArmor;

	private short m_curHpStage;

	private uint m_timerId;

	public Color startColor;

	public Color endColor;

	protected override void OnInit()
	{
		base.OnInit();
		if (!isInit)
		{
			InitUI();
		}
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		if (!isInit)
		{
			InitUI();
		}
		_ownerWorld = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (_ownerWorld != null)
		{
			_ownerEntity = PawnUtil.LocalRoleEntity(_ownerWorld);
			if (_ownerEntity != null)
			{
				AddListener();
			}
		}
	}

	protected override void OnClose()
	{
		base.OnClose();
		RemoveListener();
		if (m_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(m_timerId);
		}
	}

	protected override void OnClear()
	{
		base.OnClear();
		RemoveListener();
		if (m_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(m_timerId);
		}
	}

	private void AddListener()
	{
		if (!isListener && _ownerEntity != null)
		{
			isListener = true;
			_ownerEntity.GetComponent<PropertyComponent, Game>().RegisterOnValueChangeEvent(EPropertyEnum.Health, OnCharacterHealthChange);
			_ownerEntity.GetComponent<PropertyComponent, Game>().RegisterOnValueChangeEvent(EPropertyEnum.MaxHealth, OnCharacterMaxHealthChange);
			_ownerEntity.GetComponent<PropertyComponent, Game>().RegisterOnValueChangeEvent(EPropertyEnum.Armor, OnCharacterArmorChange);
			_ownerEntity.GetComponent<PropertyComponent, Game>().RegisterOnValueChangeEvent(EPropertyEnum.MaxArmor, OnCharacterMaxArmorChange);
			OnChangeColor(0, immediately: true);
			RefreshUI(EPropertyEnum.None);
		}
	}

	private void RemoveListener()
	{
		if (_ownerEntity != null)
		{
			isListener = false;
			_ownerEntity.GetComponent<PropertyComponent, Game>()?.UnRegisterOnValueChangeEvent(EPropertyEnum.Health, OnCharacterHealthChange);
			_ownerEntity.GetComponent<PropertyComponent, Game>()?.UnRegisterOnValueChangeEvent(EPropertyEnum.MaxHealth, OnCharacterMaxHealthChange);
			_ownerEntity.GetComponent<PropertyComponent, Game>()?.UnRegisterOnValueChangeEvent(EPropertyEnum.Armor, OnCharacterArmorChange);
			_ownerEntity.GetComponent<PropertyComponent, Game>()?.UnRegisterOnValueChangeEvent(EPropertyEnum.MaxArmor, OnCharacterMaxArmorChange);
		}
	}

	private void InitUI()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoPlayerHudItem2D>();
		}
		img_bg = monoData.imgSlider;
		img_hpTrue = monoData.imgHPSlider;
		sliderHpShadow = monoData.imgHPShadow.GetComponent<UICircleBarController>();
		sliderHpTrue = monoData.imgHPSlider.GetComponent<UICircleBarController>();
		sliderArmorShadow = monoData.imgARShadow.GetComponent<UICircleBarController>();
		sliderArmorTrue = monoData.imgARSlider.GetComponent<UICircleBarController>();
	}

	private void RefreshUI(EPropertyEnum type)
	{
		if (_ownerEntity != null)
		{
			switch (type)
			{
			case EPropertyEnum.Health:
			{
				float finalPropertyValue10 = GamePlayStaticUtils.GetFinalPropertyValue(_ownerWorld, _ownerEntity.ID, EPropertyEnum.Health);
				SetHealth(finalPropertyValue10);
				break;
			}
			case EPropertyEnum.MaxHealth:
			{
				float finalPropertyValue8 = GamePlayStaticUtils.GetFinalPropertyValue(_ownerWorld, _ownerEntity.ID, EPropertyEnum.MaxHealth);
				float finalPropertyValue9 = GamePlayStaticUtils.GetFinalPropertyValue(_ownerWorld, _ownerEntity.ID, EPropertyEnum.Health);
				InitHealth(finalPropertyValue8);
				SetHealth(finalPropertyValue9);
				break;
			}
			case EPropertyEnum.Armor:
			{
				float finalPropertyValue7 = GamePlayStaticUtils.GetFinalPropertyValue(_ownerWorld, _ownerEntity.ID, EPropertyEnum.Armor);
				SetArmor(finalPropertyValue7);
				break;
			}
			case EPropertyEnum.MaxArmor:
			{
				float finalPropertyValue5 = GamePlayStaticUtils.GetFinalPropertyValue(_ownerWorld, _ownerEntity.ID, EPropertyEnum.MaxArmor);
				float finalPropertyValue6 = GamePlayStaticUtils.GetFinalPropertyValue(_ownerWorld, _ownerEntity.ID, EPropertyEnum.Armor);
				InitArmor(finalPropertyValue5);
				SetArmor(finalPropertyValue6);
				break;
			}
			default:
			{
				float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(_ownerWorld, _ownerEntity.ID, EPropertyEnum.MaxHealth);
				float finalPropertyValue2 = GamePlayStaticUtils.GetFinalPropertyValue(_ownerWorld, _ownerEntity.ID, EPropertyEnum.Health);
				InitHealth(finalPropertyValue);
				SetHealth(finalPropertyValue2, immediately: true);
				float finalPropertyValue3 = GamePlayStaticUtils.GetFinalPropertyValue(_ownerWorld, _ownerEntity.ID, EPropertyEnum.MaxArmor);
				float finalPropertyValue4 = GamePlayStaticUtils.GetFinalPropertyValue(_ownerWorld, _ownerEntity.ID, EPropertyEnum.Armor);
				InitArmor(finalPropertyValue3);
				SetArmor(finalPropertyValue4);
				break;
			}
			}
		}
	}

	private void InitHealth(float max)
	{
		m_maxHealth = max;
		int value = Mathf.CeilToInt(max / (float)HealthUnitValue);
		value = Mathf.Clamp(value, HealthMinUnitNum, HealthMaxUnitNum);
		sliderHpTrue.Density = value;
		value += HealthShadowOffset;
		value = Mathf.Clamp(value, HealthMinUnitNum, HealthMaxUnitNum);
		sliderHpShadow.Density = value;
	}

	private void InitArmor(float max)
	{
		m_maxArmor = max;
		bool flag = max > 0f;
		if (sliderArmorShadow.gameObject.activeSelf != flag)
		{
			sliderArmorTrue.gameObject.SetActive(flag);
			sliderArmorShadow.gameObject.SetActive(flag);
		}
		if (flag)
		{
			int value = Mathf.CeilToInt(max / (float)ArmorUnitValue);
			value = Mathf.Clamp(value, ArmorMinUnitNum, ArmorMaxUnitNum);
			sliderArmorTrue.Density = value;
			value += ArmorShadowOffset;
			value = Mathf.Clamp(value, ArmorMinUnitNum, ArmorMaxUnitNum);
			sliderArmorShadow.Density = value;
		}
	}

	private void SetHealth(float cur, bool immediately = false)
	{
		float value = cur / m_maxHealth;
		value = Mathf.Clamp(value, 0f, 1f);
		sliderHpTrue.ControlLerp = value;
		short hpStage = GetHpStage(value);
		if (hpStage != m_curHpStage)
		{
			OnChangeColor(hpStage, immediately);
		}
		int value2 = Mathf.CeilToInt(value * 100f);
		monoData.txtNum.SetText(IntToStringCache.ToStringCached(value2));
	}

	private void SetArmor(float cur)
	{
		float value = cur / m_maxArmor;
		value = Mathf.Clamp(value, 0f, 1f);
		sliderArmorTrue.ControlLerp = value;
	}

	private short GetHpStage(float value)
	{
		if (value > WarnThreshold)
		{
			return 0;
		}
		if (value > ErrorThreshold)
		{
			return 1;
		}
		return 2;
	}

	private void OnChangeColor(short hpStage, bool immediately = false)
	{
		m_curHpStage = hpStage;
		Color32 color = hpStage switch
		{
			2 => Color_Error, 
			1 => Color_Warn, 
			_ => Color_Normal, 
		};
		if (immediately)
		{
			ChangeColor(color);
			return;
		}
		if (m_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(m_timerId);
		}
		startColor = img_hpTrue.color;
		endColor = color;
		m_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(PlayColorLerp());
	}

	private void ChangeColor(Color targetColor)
	{
		img_hpTrue.color = targetColor;
		monoData.txtNum.color = targetColor;
		monoData.txtPercent.color = targetColor;
		targetColor.a = 0.25f;
		img_bg.color = targetColor;
	}

	private IEnumerator PlayColorLerp()
	{
		float elapsedTime = 0f;
		while (elapsedTime < ColorDurationTime)
		{
			elapsedTime += Time.deltaTime;
			float t = Mathf.Clamp01(elapsedTime / ColorDurationTime);
			Color targetColor = Color.Lerp(startColor, endColor, t);
			ChangeColor(targetColor);
			yield return null;
		}
		ChangeColor(endColor);
	}

	private void OnCharacterMaxHealthChange(PropertyChangeInfo propertyChangeInfo)
	{
		RefreshUI(EPropertyEnum.MaxHealth);
	}

	private void OnCharacterHealthChange(PropertyChangeInfo propertyChangeInfo)
	{
		RefreshUI(EPropertyEnum.Health);
	}

	private void OnCharacterMaxArmorChange(PropertyChangeInfo propertyChangeInfo)
	{
		RefreshUI(EPropertyEnum.MaxArmor);
	}

	private void OnCharacterArmorChange(PropertyChangeInfo propertyChangeInfo)
	{
		RefreshUI(EPropertyEnum.Armor);
	}
}
