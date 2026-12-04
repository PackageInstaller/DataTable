using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class UTCASpinUpOperator : IUTCAMonoOperator<UTCASpinUpParam>, IUTCAMonoOperatorBase, IResetable, IUTCARequestData, IUTCATickable
{
	public Image sliderImage;

	private UTCAWeaponBaseDataCollection _collection;

	private UTCARoleDataCollection _roleCollection;

	private float targetValue;

	private const float smoothTime = 0.1f;

	private float velocity = 5f;

	public void RequestProgressDataCollection(UTCAController controller)
	{
		_collection = controller.RequestProgressDataCollection<UTCAWeaponBaseDataCollection>();
		_roleCollection = controller.RequestProgressDataCollection<UTCARoleDataCollection>();
	}

	public void Init()
	{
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
		}
	}

	public void OperateMono(UTCASpinUpParam param)
	{
		if (_collection.weapon == null)
		{
			return;
		}
		BaseCombatActorComponent component = _collection.weapon.GetComponent<BaseCombatActorComponent>();
		if (component != null && component.BaseCombatActor is CombatActorWeapon combatActorWeapon)
		{
			WeaponAdditionSpinUpComponent weaponAdditionSpinUpComponent = combatActorWeapon.GetWeaponAdditionSpinUpComponent();
			if (weaponAdditionSpinUpComponent != null)
			{
				float num = weaponAdditionSpinUpComponent.CurrentSpinUpPoint / weaponAdditionSpinUpComponent.SpinUpPointsTotalAmount;
				targetValue = num;
			}
		}
	}

	public void Dispose()
	{
		Reset();
	}

	public void Reset()
	{
		targetValue = 0f;
		sliderImage.fillAmount = 0f;
	}
}
