using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class LoadingSceneEffect : MonoBehaviour
{
	public class LoadingVal
	{
		public int propertyId;

		public float duration;

		public float defaultVal;

		private float m_val = -1f;

		public LoadingVal(int propertyId, float duration, float defaultVal)
		{
			this.propertyId = propertyId;
			this.duration = duration;
			this.defaultVal = defaultVal;
		}

		public void Rrefresh(Material material, float time)
		{
			float value = (duration - time) / duration;
			value = Mathf.Clamp(value, 0f, 1f);
			if (m_val != value)
			{
				m_val = value;
				material.SetFloat(propertyId, m_val * defaultVal);
			}
		}
	}

	public List<Material> materials;

	public float waitStart = 0.15f;

	private readonly int m_intensity = Shader.PropertyToID("_Intensity");

	private readonly int m_contrast = Shader.PropertyToID("_Contrast");

	private readonly int m_brightness = Shader.PropertyToID("_Brightness");

	private readonly int m_saturation = Shader.PropertyToID("_Saturation");

	private LRawImage m_image;

	private List<LoadingVal> m_list;

	private Material m_curTempMat;

	private float m_curTime;

	private List<Material> m_tempMaterials = new List<Material>();

	[Range(0f, 1f)]
	public float slider;

	public void Awake()
	{
		m_image = GetComponent<LRawImage>();
	}

	public void SetMaterial(string str)
	{
		Material material = materials.Find((Material m) => m.name == str);
		if (m_curTempMat != material)
		{
			m_curTempMat = material;
			if ((bool)m_curTempMat)
			{
				m_curTime = 0f;
				Material material2 = AssetManager.Instance.NewMaterial("LoadingSceneEffect", m_curTempMat);
				m_image.material = material2;
				m_tempMaterials.Add(material2);
				m_list = new List<LoadingVal>
				{
					new LoadingVal(m_intensity, 0.66f, m_curTempMat.GetFloat(m_intensity)),
					new LoadingVal(m_brightness, 0.5f, m_curTempMat.GetFloat(m_brightness)),
					new LoadingVal(m_contrast, 0.5f, m_curTempMat.GetFloat(m_contrast)),
					new LoadingVal(m_saturation, 0.5f, m_curTempMat.GetFloat(m_saturation))
				};
			}
		}
	}

	public void Update()
	{
		if (!m_curTempMat || m_curTime < 0f)
		{
			return;
		}
		m_curTime += Time.deltaTime;
		foreach (LoadingVal item in m_list)
		{
			item.Rrefresh(m_image.material, m_curTime);
		}
	}

	private void OnDestroy()
	{
		foreach (Material tempMaterial in m_tempMaterials)
		{
			AssetManager.Instance.DestroyNewAsset(tempMaterial);
		}
		m_tempMaterials.Clear();
	}
}
