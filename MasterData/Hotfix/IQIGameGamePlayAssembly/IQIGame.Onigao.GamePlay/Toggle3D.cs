using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class Toggle3D : MonoBehaviour
{
	public GameObject viewOn;

	public GameObject viewOff;

	protected bool _isOn;

	public bool isOn
	{
		get
		{
			return _isOn;
		}
		set
		{
			_isOn = value;
			Refresh();
		}
	}

	protected void Awake()
	{
		Refresh();
	}

	protected void Refresh()
	{
		viewOn.SetActive(isOn);
		viewOff.SetActive(!isOn);
	}
}
