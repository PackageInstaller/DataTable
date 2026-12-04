using System.Collections;
using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class UTCAPlayerHUDOperator : IUTCAMonoOperator<UTCAPlayerHUDCreateParam>, IUTCAMonoOperatorBase, IResetable, IUTCARequestData
{
	public int HealthUnitValue = 150;

	public int HealthMinUnitNum = 4;

	public int HealthMaxUnitNum = 30;

	public int HealthShadowOffset = 2;

	public int ArmorUnitValue = 100;

	public int ArmorMinUnitNum = 6;

	public int ArmorMaxUnitNum = 30;

	public int ArmorShadowOffset = 2;

	public float ColorDurationTime = 1f;

	public Color32 Color_Normal = new Color32(115, byte.MaxValue, 220, byte.MaxValue);

	public float WarnThreshold = 0.7f;

	public Color32 Color_Warn = new Color32(byte.MaxValue, 164, 115, byte.MaxValue);

	public float ErrorThreshold = 0.35f;

	public Color32 Color_Error = new Color32(byte.MaxValue, 115, 115, byte.MaxValue);

	public Image img_bg;

	public Image img_hpTrue;

	public UICircleBarController sliderHpShadow;

	public UICircleBarController sliderHpTrue;

	public UICircleBarController sliderArmorShadow;

	public UICircleBarController sliderArmorTrue;

	public UITextMeshPro txtNum;

	public UITextMeshPro txtPercent;

	private uint m_timerId;

	private UTCAWeaponBaseDataCollection _weaponData;

	private UTCARoleDataCollection _roleDataCollection;

	private float m_maxHealth;

	private float m_maxArmor;

	private short m_curHpStage;

	public Color startColor;

	public Color endColor;

	public void Init()
	{
		OnChangeColor(0, immediately: true);
	}

	public void RequestProgressDataCollection(UTCAController controller)
	{
		_weaponData = controller.RequestProgressDataCollection<UTCAWeaponBaseDataCollection>();
		_roleDataCollection = controller.RequestProgressDataCollection<UTCARoleDataCollection>();
	}

	public void OperateMono(UTCAPlayerHUDCreateParam param)
	{
		RefreshUI(param.type);
	}

	public void Dispose()
	{
		if (m_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(m_timerId);
		}
		_weaponData = null;
		_roleDataCollection = null;
	}

	public void Reset()
	{
	}

	private void RefreshUI(EPropertyEnum type)
	{
		if (_roleDataCollection.role != null)
		{
			switch (type)
			{
			case EPropertyEnum.Health:
			{
				float finalPropertyValue10 = GamePlayStaticUtils.GetFinalPropertyValue(_weaponData.world, _roleDataCollection.role.ID, EPropertyEnum.Health);
				SetHealth(finalPropertyValue10);
				break;
			}
			case EPropertyEnum.MaxHealth:
			{
				float finalPropertyValue8 = GamePlayStaticUtils.GetFinalPropertyValue(_weaponData.world, _roleDataCollection.role.ID, EPropertyEnum.MaxHealth);
				float finalPropertyValue9 = GamePlayStaticUtils.GetFinalPropertyValue(_weaponData.world, _roleDataCollection.role.ID, EPropertyEnum.Health);
				InitHealth(finalPropertyValue8);
				SetHealth(finalPropertyValue9);
				break;
			}
			case EPropertyEnum.Armor:
			{
				float finalPropertyValue7 = GamePlayStaticUtils.GetFinalPropertyValue(_weaponData.world, _roleDataCollection.role.ID, EPropertyEnum.Armor);
				SetArmor(finalPropertyValue7);
				break;
			}
			case EPropertyEnum.MaxArmor:
			{
				float finalPropertyValue5 = GamePlayStaticUtils.GetFinalPropertyValue(_weaponData.world, _roleDataCollection.role.ID, EPropertyEnum.MaxArmor);
				float finalPropertyValue6 = GamePlayStaticUtils.GetFinalPropertyValue(_weaponData.world, _roleDataCollection.role.ID, EPropertyEnum.Armor);
				InitArmor(finalPropertyValue5);
				SetArmor(finalPropertyValue6);
				break;
			}
			default:
			{
				float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(_weaponData.world, _roleDataCollection.role.ID, EPropertyEnum.MaxHealth);
				float finalPropertyValue2 = GamePlayStaticUtils.GetFinalPropertyValue(_weaponData.world, _roleDataCollection.role.ID, EPropertyEnum.Health);
				InitHealth(finalPropertyValue);
				SetHealth(finalPropertyValue2, immediately: true);
				float finalPropertyValue3 = GamePlayStaticUtils.GetFinalPropertyValue(_weaponData.world, _roleDataCollection.role.ID, EPropertyEnum.MaxArmor);
				float finalPropertyValue4 = GamePlayStaticUtils.GetFinalPropertyValue(_weaponData.world, _roleDataCollection.role.ID, EPropertyEnum.Armor);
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
		txtNum.SetText(IntToStringCache.ToStringCached(value2));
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
		txtNum.color = targetColor;
		txtPercent.color = targetColor;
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
}
