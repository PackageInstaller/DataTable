using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using UnityEngine.UI;
using cfg.GamePlay;

namespace CSnap.Client;

public class UTCAEnergyBuffOperator : IUTCAMonoOperator<UTCAEnergyBuffParam>, IUTCAMonoOperatorBase, IResetable, IUTCARequestData, IUTCATickable
{
	public Image ammoSlider;

	public RectTransform slider;

	public RectTransform LeftT;

	public RectTransform RightT;

	public Material animMat;

	public UTCAEnergyAnimConfig Config;

	private UTCAAmmoDataCollection _ammoDataCollection;

	private UTCAReloadDataCollection _reloadDataCollection;

	private UTCARoleDataCollection _roleDataCollection;

	private float CurAnimFrame;

	private float curAnimStopTime;

	public void RequestProgressDataCollection(UTCAController controller)
	{
		_ammoDataCollection = controller.RequestProgressDataCollection<UTCAAmmoDataCollection>();
		_reloadDataCollection = controller.RequestProgressDataCollection<UTCAReloadDataCollection>();
		_roleDataCollection = controller.RequestProgressDataCollection<UTCARoleDataCollection>();
	}

	public void Init()
	{
	}

	public void OperateMono(UTCAEnergyBuffParam param)
	{
		SetFillAmount();
	}

	private void SetFillAmount()
	{
		if (_ammoDataCollection == null || _ammoDataCollection.WeaponBaseDataCollection == null || _ammoDataCollection.WeaponBaseDataCollection.fireLogic == null)
		{
			return;
		}
		_ = _ammoDataCollection;
		UTCAWeaponBaseDataCollection weaponBaseDataCollection = _ammoDataCollection.WeaponBaseDataCollection;
		if (weaponBaseDataCollection == null || weaponBaseDataCollection.weapon == null || weaponBaseDataCollection.fireLogic == null)
		{
			return;
		}
		BaseCombatActorComponent component = weaponBaseDataCollection.weapon.GetComponent<BaseCombatActorComponent>();
		if (component == null || !(component.BaseCombatActor is CombatActorWeapon combatActorWeapon))
		{
			return;
		}
		WeaponAdditionEnergyBuffComponent weaponAdditionEnergyBuffComponent = combatActorWeapon.GetWeaponAdditionEnergyBuffComponent();
		if (weaponAdditionEnergyBuffComponent != null)
		{
			slider.sizeDelta = new Vector2(slider.sizeDelta.x, ammoSlider.rectTransform.rect.width * ammoSlider.fillAmount * Mathf.Clamp01(weaponAdditionEnergyBuffComponent.CurrentEnergyBuffPoint / (float)_ammoDataCollection.curAmmoCount));
			BaseFireLogicConfigData weaponFireLogicValue = WeaponConfigManager.Manager.GetWeaponFireLogicValue(weaponBaseDataCollection.world, weaponBaseDataCollection.weapon, weaponBaseDataCollection.fireLogic.m_FireMode);
			if (weaponFireLogicValue != null)
			{
				ushort finalMaxClipAmmo = WeaponUtil.GetFinalMaxClipAmmo(weaponBaseDataCollection.world, weaponBaseDataCollection.weapon, _roleDataCollection.role, weaponFireLogicValue.ClipAmmoCount);
				LeftT.localPosition = new Vector3(ammoSlider.rectTransform.rect.width * Mathf.Clamp01((float)(_ammoDataCollection.curAmmoCount - (int)weaponAdditionEnergyBuffComponent.CurrentEnergyBuffPoint) / (float)(int)finalMaxClipAmmo), 0f, 0f);
				RightT.localPosition = new Vector3(ammoSlider.rectTransform.rect.width * ammoSlider.fillAmount, 0f, 0f);
			}
		}
	}

	private void SetFillAmountOnReload()
	{
		if (_ammoDataCollection == null || _ammoDataCollection.WeaponBaseDataCollection == null || _ammoDataCollection.WeaponBaseDataCollection.fireLogic == null)
		{
			return;
		}
		_ = _ammoDataCollection;
		UTCAWeaponBaseDataCollection weaponBaseDataCollection = _ammoDataCollection.WeaponBaseDataCollection;
		if (weaponBaseDataCollection == null || weaponBaseDataCollection.weapon == null)
		{
			return;
		}
		BaseCombatActorComponent component = weaponBaseDataCollection.weapon.GetComponent<BaseCombatActorComponent>();
		if (component == null || !(component.BaseCombatActor is CombatActorWeapon combatActorWeapon))
		{
			return;
		}
		WeaponAdditionEnergyBuffComponent weaponAdditionEnergyBuffComponent = combatActorWeapon.GetWeaponAdditionEnergyBuffComponent();
		if (weaponAdditionEnergyBuffComponent != null)
		{
			slider.sizeDelta = new Vector2(slider.sizeDelta.x, ammoSlider.rectTransform.rect.width * ammoSlider.fillAmount * Mathf.Clamp01(weaponAdditionEnergyBuffComponent.CurrentEnergyBuffPoint / _reloadDataCollection.ReloadViewCurrentAmmoCount));
			BaseFireLogicConfigData weaponFireLogicValue = WeaponConfigManager.Manager.GetWeaponFireLogicValue(weaponBaseDataCollection.world, weaponBaseDataCollection.weapon, weaponBaseDataCollection.fireLogic.m_FireMode);
			if (weaponFireLogicValue != null)
			{
				ushort finalMaxClipAmmo = WeaponUtil.GetFinalMaxClipAmmo(weaponBaseDataCollection.world, weaponBaseDataCollection.weapon, _roleDataCollection.role, weaponFireLogicValue.ClipAmmoCount);
				LeftT.localPosition = new Vector3(ammoSlider.rectTransform.rect.width * Mathf.Clamp01((_reloadDataCollection.ReloadViewCurrentAmmoCount - (float)(int)weaponAdditionEnergyBuffComponent.CurrentEnergyBuffPoint) / (float)(int)finalMaxClipAmmo), 0f, 0f);
				RightT.localPosition = new Vector3(ammoSlider.rectTransform.rect.width * ammoSlider.fillAmount, 0f, 0f);
			}
		}
	}

	public void TickProgress()
	{
		if (_reloadDataCollection != null && _reloadDataCollection.bIsReloading)
		{
			SetFillAmountOnReload();
		}
		DoAnim();
	}

	public void DoAnim()
	{
		if (curAnimStopTime > 0f)
		{
			curAnimStopTime -= Time.deltaTime;
			return;
		}
		CurAnimFrame += 1f * Config.Speed;
		if (CurAnimFrame >= (float)Config.TotalFrame)
		{
			CurAnimFrame = 0f;
			animMat.SetFloat("_SequenceIndex", Config.TotalFrame);
			curAnimStopTime = Config.StopTime;
		}
		else
		{
			animMat.SetFloat("_SequenceIndex", (int)CurAnimFrame);
		}
	}

	public void Dispose()
	{
		CurAnimFrame = 0f;
		curAnimStopTime = 0f;
		slider = null;
		animMat = null;
		_ammoDataCollection = null;
		_reloadDataCollection = null;
		_roleDataCollection = null;
	}

	public void Reset()
	{
		slider = null;
		animMat = null;
	}
}
