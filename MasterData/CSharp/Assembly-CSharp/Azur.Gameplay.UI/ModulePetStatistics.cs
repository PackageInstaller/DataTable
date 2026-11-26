using System;
using Lens.Framework.UI;
using Lens.Gameplay.KiboDuel;

namespace Azur.Gameplay.UI;

public class ModulePetStatistics : UIModule
{
	private LTextMeshProUGUI txtDamage;

	private LTextMeshProUGUI txtDamageTaken;

	private LTextMeshProUGUI txtHealing;

	private LSlider sliderDamage;

	private LSlider sliderDamageTaken;

	private LSlider sliderHealing;

	public override void Created()
	{
		BindComponents();
	}

	private void BindComponents()
	{
		txtDamage = bind.GetComponent<LTextMeshProUGUI>("txt_damage");
		txtDamageTaken = bind.GetComponent<LTextMeshProUGUI>("txt_damageTaken");
		txtHealing = bind.GetComponent<LTextMeshProUGUI>("txt_healing");
		sliderDamage = bind.GetComponent<LSlider>("damageSlider");
		sliderDamageTaken = bind.GetComponent<LSlider>("damgeTakenSlider");
		sliderHealing = bind.GetComponent<LSlider>("healingSlider");
	}

	public void SetData(PetStatisticsData data)
	{
		float value = MathF.Truncate(data.damgeValue);
		float value2 = MathF.Truncate(data.damgeTakenValue);
		float value3 = MathF.Truncate(data.healingValue);
		txtDamage.text = value.ToString();
		txtDamageTaken.text = value2.ToString();
		txtHealing.text = value3.ToString();
		sliderDamage.maxValue = data.maxDamge;
		sliderDamageTaken.maxValue = data.maxDamgeTaken;
		sliderHealing.maxValue = data.maxHealing;
		sliderDamage.value = value;
		sliderDamageTaken.value = value2;
		sliderHealing.value = value3;
	}
}
