using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class CommonSliderItem : UIComponentBase
{
	[SerializeField]
	private UITextMeshPro txt_name;

	[SerializeField]
	private UITextMeshPro txt_value;

	[SerializeField]
	private Slider slider;

	public void SetData(string name, string value, float progress)
	{
		UIUtils.SetActive(gameObject, flag: true);
		txt_name.SetText(name);
		txt_value.SetText(value);
		slider.value = progress;
	}
}
