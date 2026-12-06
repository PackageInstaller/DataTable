using System.Collections;
using UnityEngine;

public class LightToningColor : BaseEffectToningColor
{
	private Light _light;

	private void Awake()
	{
		_light = GetComponent<Light>();
	}

	private void Start()
	{
		if (!(_light == null))
		{
			StartCoroutine(DelayToDo());
		}
	}

	private IEnumerator DelayToDo()
	{
		yield return new WaitForSeconds(0.01f);
		Color color = GetToningColor();
		_light.color = color;
	}
}
