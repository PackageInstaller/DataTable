using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[ExecuteInEditMode]
public class MeshRendererEffect : MonoBehaviour, ISubEffect
{
	public List<SkinnedMeshRenderer> sourceSkinnedMeshRenderer = new List<SkinnedMeshRenderer>();

	private float m_time;

	public event Action<float> OnTimeChangeHandler;

	public event Action OnFreeHandler;

	private void OnEnable()
	{
		m_time = 0f;
	}

	private void Update()
	{
		if (!Application.isPlaying)
		{
			m_time += Time.deltaTime;
			OnTimeChangeHandler?.Invoke(m_time);
		}
	}

	void ISubEffect.SetModel(IModel model)
	{
		sourceSkinnedMeshRenderer.Clear();
		model.Gets(ref sourceSkinnedMeshRenderer);
	}

	void ISubEffect.SetTarget(Transform target)
	{
		sourceSkinnedMeshRenderer.Clear();
		SkinnedMeshRenderer[] componentsInChildren = target.GetComponentsInChildren<SkinnedMeshRenderer>();
		foreach (SkinnedMeshRenderer item in componentsInChildren)
		{
			sourceSkinnedMeshRenderer.Add(item);
		}
	}

	void ISubEffect.SetTime(float time)
	{
		m_time = time;
		OnTimeChangeHandler?.Invoke(m_time);
	}

	void ISubEffect.OnCreate()
	{
		m_time = 0f;
		OnTimeChangeHandler?.Invoke(m_time);
	}

	public void ToFree()
	{
	}

	void ISubEffect.OnFree()
	{
		OnFreeHandler?.Invoke();
		sourceSkinnedMeshRenderer.Clear();
	}

	void ISubEffect.OnUpdate(float deltaTime)
	{
		m_time += deltaTime;
		OnTimeChangeHandler?.Invoke(m_time);
	}

	void ISubEffect.OnLateUpdate()
	{
	}

	void ISubEffect.Play()
	{
		m_time = 0f;
	}

	void ISubEffect.Pause()
	{
	}

	void ISubEffect.Resume()
	{
	}

	void ISubEffect.Stop()
	{
	}

	void ISubEffect.StarLinkFxShow()
	{
	}

	void ISubEffect.StarLinkFxHidden()
	{
	}

	void ISubEffect.ChangePlaySpeed(float speed)
	{
	}
}
