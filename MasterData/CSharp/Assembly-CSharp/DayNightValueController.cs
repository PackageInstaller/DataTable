using UnityEngine;

public class DayNightValueController : MonoBehaviour
{
	[Range(0f, 1f)]
	public float dayNightValue = 1f;

	private int _DayNightValue = Shader.PropertyToID("_DayNightValue");

	private void Update()
	{
		Shader.SetGlobalFloat(_DayNightValue, dayNightValue);
	}
}
