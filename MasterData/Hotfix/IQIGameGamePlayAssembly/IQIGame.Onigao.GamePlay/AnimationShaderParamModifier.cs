using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[ExecuteAlways]
public class AnimationShaderParamModifier : MonoBehaviour
{
	public Vector4 DissolveCenter;

	private List<Renderer> _renderers;

	private MaterialPropertyBlock _mpb;

	private Vector4 _preDissolveCenter;

	public MaterialPropertyBlock mpb
	{
		get
		{
			if (_mpb == null)
			{
				_mpb = new MaterialPropertyBlock();
			}
			return _mpb;
		}
	}

	private void Awake()
	{
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>(includeInactive: true);
		if (componentsInChildren == null || componentsInChildren.Length == 0)
		{
			LogGame.LogError("找不到Renderer组件");
			return;
		}
		_renderers = new List<Renderer>();
		Renderer[] array = componentsInChildren;
		foreach (Renderer renderer in array)
		{
			if (renderer is SkinnedMeshRenderer item)
			{
				_renderers.Add(item);
			}
			else if (renderer is MeshRenderer item2)
			{
				_renderers.Add(item2);
			}
		}
		if (ManagerCenter.MonoDriver == null)
		{
			LogGame.LogError("ManagerCenter.MonoDriver is null！AnimationShaderParamModifier仅能依赖Gameplay runtime代码生效");
		}
	}

	private void OnEnable()
	{
		if (ManagerCenter.MonoDriver != null)
		{
			ManagerCenter.MonoDriver.updateEvent += OnUpdate;
		}
	}

	private void OnDisable()
	{
		if (ManagerCenter.MonoDriver != null)
		{
			ManagerCenter.MonoDriver.updateEvent -= OnUpdate;
		}
	}

	private void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
		OnUpdate();
	}

	private void OnUpdate()
	{
		if (!(_preDissolveCenter != DissolveCenter))
		{
			return;
		}
		_preDissolveCenter = DissolveCenter;
		foreach (Renderer renderer in _renderers)
		{
			renderer.GetPropertyBlock(mpb);
			mpb.SetVector("_DissolveCenter", DissolveCenter);
			renderer.SetPropertyBlock(mpb);
		}
	}
}
