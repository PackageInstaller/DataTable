using UnityEngine.UI;

namespace IQIGame.Onigao.Framework;

public class ExDropdown : Dropdown, IUGUIEx
{
	public object dynamicData { get; set; }

	public void SetActive(bool isActive)
	{
		gameObject.SetActive(isActive);
	}
}
