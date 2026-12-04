using UnityEngine;

namespace IQIGame.Onigao.Framework;

public class ExUIMono : MonoBehaviour, IUGUIEx
{
	public object dynamicData { get; set; }

	public void SetActive(bool isActive)
	{
		gameObject.SetActive(isActive);
	}
}
