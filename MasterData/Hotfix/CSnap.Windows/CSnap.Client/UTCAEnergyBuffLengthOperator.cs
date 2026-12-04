using Entitas;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class UTCAEnergyBuffLengthOperator : IUTCAMonoOperator<UTCAAmmoParam>, IUTCAMonoOperatorBase, IResetable, IUTCARequestData, IUTCATickable
{
	public Image ammoSlider;

	public RectTransform energyslider;

	private UTCAAmmoDataCollection _ammoDataCollection;

	private UTCARoleDataCollection _roleDataCollection;

	public void RequestProgressDataCollection(UTCAController controller)
	{
		_ammoDataCollection = controller.RequestProgressDataCollection<UTCAAmmoDataCollection>();
		_roleDataCollection = controller.RequestProgressDataCollection<UTCARoleDataCollection>();
	}

	public void Init()
	{
	}

	public void OperateMono(UTCAAmmoParam param)
	{
	}

	public void TickProgress()
	{
		energyslider.sizeDelta = new Vector2(ammoSlider.rectTransform.rect.width * ammoSlider.fillAmount, energyslider.sizeDelta.y);
	}

	public void Dispose()
	{
		energyslider = null;
		_ammoDataCollection = null;
		_roleDataCollection = null;
	}

	public void Reset()
	{
		energyslider = null;
	}
}
