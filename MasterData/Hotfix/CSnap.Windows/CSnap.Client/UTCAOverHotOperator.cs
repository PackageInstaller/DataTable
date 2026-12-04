using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class UTCAOverHotOperator : IUTCAMonoOperator<UTCAOverHotParam>, IUTCAMonoOperatorBase, IResetable, IUTCARequestData, IUTCATickable
{
	public Image imgFillColor;

	public Image sliderImage;

	public Image imgProhibit;

	public Color Hotcolor0 = Color.yellow;

	public Color Hotcolor100 = Color.red;

	private UTCAWeaponBaseDataCollection _collection;

	private UTCARoleDataCollection _roleCollection;

	private bool bOverheat;

	private float targetValue;

	private Color targetColor = Color.white;

	private const float smoothTime = 0.1f;

	private float velocity = 5f;

	public void RequestProgressDataCollection(UTCAController controller)
	{
		_collection = controller.RequestProgressDataCollection<UTCAWeaponBaseDataCollection>();
		_roleCollection = controller.RequestProgressDataCollection<UTCARoleDataCollection>();
	}

	public void Init()
	{
		imgProhibit.enabled = false;
		sliderImage.fillAmount = 0f;
	}

	public void TickProgress()
	{
		if (!Mathf.Approximately(targetValue, sliderImage.fillAmount))
		{
			if (sliderImage.fillAmount < targetValue)
			{
				sliderImage.fillAmount = targetValue;
			}
			sliderImage.fillAmount = Mathf.SmoothDamp(sliderImage.fillAmount, targetValue, ref velocity, 0.1f);
			if ((bool)imgFillColor)
			{
				imgFillColor.color = Color.Lerp(imgFillColor.color, targetColor, Time.deltaTime / 0.1f);
			}
		}
	}

	public void OperateMono(UTCAOverHotParam param)
	{
		if (_collection.weapon == null)
		{
			return;
		}
		BaseCombatActorComponent component = _collection.weapon.GetComponent<BaseCombatActorComponent>();
		if (component == null || !(component.BaseCombatActor is CombatActorWeapon combatActorWeapon))
		{
			return;
		}
		WeaponAdditionOverheatComponent weaponAdditionOverheatComponent = combatActorWeapon.GetWeaponAdditionOverheatComponent();
		if (weaponAdditionOverheatComponent == null)
		{
			return;
		}
		targetColor = Color.Lerp(t: targetValue = weaponAdditionOverheatComponent.CurrentOverheatPoint / weaponAdditionOverheatComponent.OverheatPointsTotalAmount, a: Hotcolor0, b: Hotcolor100);
		if (!param.lerp)
		{
			sliderImage.fillAmount = targetValue;
			if ((bool)imgFillColor)
			{
				imgFillColor.color = targetColor;
			}
		}
		if (!bOverheat && weaponAdditionOverheatComponent.OverheatState == EOverheatState.CompletelyOverheat)
		{
			bOverheat = true;
		}
		if (bOverheat)
		{
			float num = 0f;
			if (_collection != null && _collection.world != null && _roleCollection != null && _roleCollection.role != null)
			{
				num = GamePlayStaticUtils.GetFinalPropertyValue(_collection.world, _roleCollection.role.ID, EPropertyEnum.OverheatCanShoot);
			}
			if (weaponAdditionOverheatComponent.OverheatState == EOverheatState.CompletelyOverheat && num < 1f)
			{
				imgProhibit.enabled = true;
				return;
			}
			imgProhibit.enabled = false;
			bOverheat = false;
		}
	}

	public void Dispose()
	{
		Reset();
	}

	public void Reset()
	{
		bOverheat = false;
		targetValue = 0f;
		targetColor = Hotcolor0;
		sliderImage.fillAmount = 0f;
		if ((bool)imgFillColor)
		{
			imgFillColor.color = Hotcolor0;
		}
	}
}
