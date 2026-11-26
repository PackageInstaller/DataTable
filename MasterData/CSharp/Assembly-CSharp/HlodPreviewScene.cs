using System.Collections.Generic;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Rendering.Azur;

[ExecuteAlways]
public class HlodPreviewScene : MonoBehaviour
{
	public GameObject origin;

	public GameObject hlod1;

	public GameObject hlod2;

	public GameObject hlod3;

	public GameObject hlod4;

	public GameObject hlod5;

	public RealWeatherController weather;

	public LSlider ls;

	public GameObject terrain;

	public GameObject other;

	public GameObject ruler;

	public GameObject ao;

	public List<LText> labels = new List<LText>();

	public Camera camera;

	private void Start()
	{
		Invoke("CloseWeather", 1f);
		Invoke("OpenWeather", 1.2f);
	}

	private void Update()
	{
		foreach (LText label in labels)
		{
			if ((bool)label)
			{
				Vector3 position = label.transform.position;
				Vector3 position2 = camera.transform.position;
				position.y = 0f;
				position2.y = 0f;
				label.text = $"{(int)(position - position2).magnitude}米";
			}
		}
	}

	public void SetOrigin()
	{
		origin.SetActive(value: true);
		hlod1.SetActive(value: false);
		hlod2.SetActive(value: false);
		hlod3.SetActive(value: false);
		hlod4.SetActive(value: false);
		hlod5.SetActive(value: false);
	}

	public void SetHlod1()
	{
		origin.SetActive(value: false);
		hlod1.SetActive(value: true);
		hlod2.SetActive(value: false);
		hlod3.SetActive(value: false);
		hlod4.SetActive(value: false);
		hlod5.SetActive(value: false);
	}

	public void SetHlod2()
	{
		origin.SetActive(value: false);
		hlod1.SetActive(value: false);
		hlod2.SetActive(value: true);
		hlod3.SetActive(value: false);
		hlod4.SetActive(value: false);
		hlod5.SetActive(value: false);
	}

	public void SetHlod3()
	{
		origin.SetActive(value: false);
		hlod1.SetActive(value: false);
		hlod2.SetActive(value: false);
		hlod3.SetActive(value: true);
		hlod4.SetActive(value: false);
		hlod5.SetActive(value: false);
	}

	public void SetHlod4()
	{
		origin.SetActive(value: false);
		hlod1.SetActive(value: false);
		hlod2.SetActive(value: false);
		hlod3.SetActive(value: false);
		hlod4.SetActive(value: true);
		hlod5.SetActive(value: false);
	}

	public void SetHlod5()
	{
		origin.SetActive(value: false);
		hlod1.SetActive(value: false);
		hlod2.SetActive(value: false);
		hlod3.SetActive(value: false);
		hlod4.SetActive(value: false);
		hlod5.SetActive(value: true);
	}

	public void SetTime()
	{
		weather.timeOfDay = ls.value * 2400f;
	}

	public void SetTerrain(bool active)
	{
		terrain.SetActive(active);
	}

	public void SetOther(bool active)
	{
		other.SetActive(active);
	}

	public void SetRuler(bool active)
	{
		ruler.SetActive(active);
	}

	public void CloseWeather()
	{
		ao.SetActive(value: false);
	}

	public void OpenWeather()
	{
		ao.SetActive(value: true);
	}
}
