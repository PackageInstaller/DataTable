using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Modules.Home;

public class ParticleStoreMaterialControl : MonoBehaviour
{
	private float m_currentPercent;

	private float m_startPercent;

	private float m_targetPercent;

	private float deltaSpeed = 1f;

	private float lerpTime;

	private bool bDirty = true;

	private bool bInited;

	private Renderer objectRenderer;

	private List<Material> materialList = new List<Material>();

	public void SetShowPercent(float percent, bool immediately)
	{
		m_targetPercent = percent;
		if (immediately)
		{
			m_currentPercent = m_targetPercent;
		}
		m_startPercent = m_currentPercent;
		lerpTime = 0f;
		bDirty = true;
		UpdateProcedureFillLevel();
	}

	private void Start()
	{
		InitializeComponents();
	}

	private void OnEnable()
	{
		UpdateProcedureFillLevel();
	}

	private void InitializeComponents()
	{
		if (bInited)
		{
			return;
		}
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
		if (componentsInChildren.Length != 0)
		{
			objectRenderer = componentsInChildren[0];
			Renderer[] array = componentsInChildren;
			foreach (Renderer obj in array)
			{
				Material item = (obj.material = obj.material);
				materialList.Add(item);
			}
		}
		InitialKeyword(keyword: true);
		bInited = true;
	}

	public void UpdateProcedureFillLevel()
	{
		if (!bDirty || !bInited || materialList.Count <= 0)
		{
			return;
		}
		Bounds bounds = objectRenderer.bounds;
		float y = bounds.max.y;
		float y2 = bounds.min.y;
		float num = Mathf.Abs(y - y2);
		float value = num * 0.5f - (m_currentPercent + m_currentPercent * 0.1f) * num;
		foreach (Material material in materialList)
		{
			material.SetFloat("_FillLevel", value);
		}
	}

	private void InitialKeyword(bool keyword)
	{
		if (materialList.Count <= 0)
		{
			return;
		}
		foreach (Material material in materialList)
		{
			if (keyword)
			{
				material.EnableKeyword("_PROCEDURE_FILL");
			}
			else
			{
				material.DisableKeyword("_PROCEDURE_FILL");
			}
		}
	}

	private void Update()
	{
		if (bDirty)
		{
			lerpTime += deltaSpeed * Time.deltaTime;
			m_currentPercent = Mathf.Lerp(m_startPercent, m_targetPercent, lerpTime);
			UpdateProcedureFillLevel();
			if (Mathf.Abs(m_currentPercent - m_targetPercent) < 0.001f)
			{
				bDirty = false;
			}
		}
	}

	private void OnDisable()
	{
	}

	private void OnDestroy()
	{
		InitialKeyword(keyword: false);
		materialList.Clear();
	}
}
