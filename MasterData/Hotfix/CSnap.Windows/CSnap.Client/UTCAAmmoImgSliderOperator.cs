using CustomGamePlay;
using Entitas;
using UnityEngine;
using UnityEngine.UI;
using cfg.GamePlay;

namespace CSnap.Client;

public class UTCAAmmoImgSliderOperator : IUTCAMonoOperator<UTCAAmmoParam>, IUTCAMonoOperatorBase, IResetable, IUTCARequestData, IUTCATickable
{
	public RectTransform ammoRect;

	public Image slider;

	public CanvasGroup CanvasGroup;

	public Image SliderColor;

	public UTCALowAmmoConfig Config;

	private UTCAAmmoDataCollection _ammoDataCollection;

	private UTCARoleDataCollection _roleDataCollection;

	private UTCAReloadDataCollection _reloadDataCollection;

	private Vector2 ammoSize;

	private Color initColor;

	private bool isLowAmmoAnim;

	private bool alphaUping;

	private int cacheAmmo2Anim;

	private bool isReloadAmmoAnim;

	private float tempdelay;

	public void RequestProgressDataCollection(UTCAController controller)
	{
		_ammoDataCollection = controller.RequestProgressDataCollection<UTCAAmmoDataCollection>();
		_roleDataCollection = controller.RequestProgressDataCollection<UTCARoleDataCollection>();
		_reloadDataCollection = controller.RequestProgressDataCollection<UTCAReloadDataCollection>();
	}

	public void Init()
	{
		ammoSize = ammoRect.sizeDelta;
		initColor = SliderColor.color;
	}

	public void OperateMono(UTCAAmmoParam param)
	{
		if (_ammoDataCollection == null || _ammoDataCollection.WeaponBaseDataCollection == null || _ammoDataCollection.WeaponBaseDataCollection.fireLogic == null)
		{
			return;
		}
		UTCAAmmoDataCollection ammoDataCollection = _ammoDataCollection;
		UTCAWeaponBaseDataCollection weaponBaseDataCollection = _ammoDataCollection.WeaponBaseDataCollection;
		if (weaponBaseDataCollection == null || weaponBaseDataCollection.weapon == null)
		{
			return;
		}
		BaseFireLogicConfigData weaponFireLogicValue = WeaponConfigManager.Manager.GetWeaponFireLogicValue(weaponBaseDataCollection.world, weaponBaseDataCollection.weapon, weaponBaseDataCollection.fireLogic.m_FireMode);
		if (param.ReloadPercent != 0f)
		{
			isReloadAmmoAnim = true;
		}
		else
		{
			isReloadAmmoAnim = false;
		}
		if (weaponFireLogicValue != null && _roleDataCollection != null && _roleDataCollection.role != null)
		{
			ushort finalMaxClipAmmo = WeaponUtil.GetFinalMaxClipAmmo(weaponBaseDataCollection.world, weaponBaseDataCollection.weapon, _roleDataCollection.role, weaponFireLogicValue.ClipAmmoCount);
			float num = (float)ammoDataCollection.curAmmoCount / (float)(int)finalMaxClipAmmo;
			if (param.ReloadPercent != 0f)
			{
				float num2 = Mathf.Lerp(num, 1f, param.ReloadPercent);
				num = num2;
				_reloadDataCollection.ReloadViewCurrentAmmoCount = num2 * (float)(int)finalMaxClipAmmo;
			}
			slider.fillAmount = num;
		}
		if (param.ValueChanged)
		{
			if ((float)param.curAmmoCount <= (float)param.maxAmmoCount * Config.LowAmmoPercent)
			{
				isLowAmmoAnim = true;
				tempdelay = Config.LowAmmoDelayTime;
			}
			else
			{
				isLowAmmoAnim = false;
				RevertAlpha();
				tempdelay = 0f;
			}
		}
		if (isReloadAmmoAnim)
		{
			SliderColor.color = initColor;
		}
		else if ((float)param.curAmmoCount <= (float)param.maxAmmoCount * Config.LowAmmoPercentRange)
		{
			SliderColor.color = Config.LowAmmoPercentColor;
		}
		else
		{
			SliderColor.color = initColor;
		}
	}

	public void TickProgress()
	{
		if (isLowAmmoAnim)
		{
			if (tempdelay > 0f)
			{
				tempdelay -= Time.deltaTime;
			}
			else
			{
				TickAlpha();
			}
		}
	}

	private void TickAlpha()
	{
		if (!CanvasGroup)
		{
			return;
		}
		if (alphaUping)
		{
			CanvasGroup.alpha += Time.deltaTime / Config.LowAmmoAlphaTime;
			if (CanvasGroup.alpha >= 1f)
			{
				alphaUping = false;
			}
		}
		else
		{
			CanvasGroup.alpha -= Time.deltaTime / Config.LowAmmoAlphaTime;
			if (CanvasGroup.alpha <= 0f)
			{
				alphaUping = true;
			}
		}
	}

	private void RevertAlpha()
	{
		if ((bool)CanvasGroup)
		{
			CanvasGroup.alpha = 1f;
		}
	}

	public void Dispose()
	{
		RevertAlpha();
		slider.fillAmount = 0f;
		slider = null;
		ammoRect.sizeDelta = ammoSize;
		if ((bool)SliderColor)
		{
			SliderColor.color = initColor;
		}
		ammoRect = null;
		_ammoDataCollection = null;
		_roleDataCollection = null;
		SliderColor = null;
		CanvasGroup = null;
		isLowAmmoAnim = false;
		alphaUping = false;
		cacheAmmo2Anim = 0;
	}

	public void Reset()
	{
		slider = null;
	}
}
