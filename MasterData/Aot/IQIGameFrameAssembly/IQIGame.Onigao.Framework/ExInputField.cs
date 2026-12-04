using UnityEngine.UI;

namespace IQIGame.Onigao.Framework;

public class ExInputField : InputField, IUGUIEx
{
	public object dynamicData { get; set; }

	public void SetActive(bool isActive)
	{
		gameObject.SetActive(isActive);
	}
}
