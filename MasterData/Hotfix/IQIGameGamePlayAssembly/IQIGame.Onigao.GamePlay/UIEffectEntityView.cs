using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIEffectEntityView : EffectEntity
{
	private const string ParticleMainColorKey = "_MainColor";

	private static readonly int MainColorKey = Shader.PropertyToID("_MainColor");

	public EffectControlBehaviour controller;

	public Renderer[] renderers;

	private Dictionary<Renderer, (int layerId, int order)> _defaultSorting = new Dictionary<Renderer, (int, int)>();

	private Dictionary<Renderer, Color> _particleDefaultColor = new Dictionary<Renderer, Color>();

	public override void OnLoadComplete()
	{
		base.OnLoadComplete();
		controller = gameObject.GetComponent<EffectControlBehaviour>();
		renderers = gameObject.GetComponentsInChildren<Renderer>();
		_defaultSorting.Clear();
		Renderer[] array = renderers;
		foreach (Renderer renderer in array)
		{
			if (renderer != null)
			{
				_defaultSorting.set_Item(renderer, (renderer.sortingLayerID, renderer.sortingOrder));
			}
		}
	}

	public void ChangeSortingOrder(int layerId)
	{
		if (renderers == null)
		{
			return;
		}
		Renderer[] array = renderers;
		foreach (Renderer renderer in array)
		{
			if (renderer != null)
			{
				renderer.sortingLayerID = layerId;
			}
		}
	}

	public void ChangeSortingOrder(int sortingLayer, int sortingOrder)
	{
		if (renderers == null)
		{
			return;
		}
		foreach (KeyValuePair<Renderer, (int, int)> item2 in _defaultSorting)
		{
			item2.Deconstruct(out var key, out var value);
			(int, int) tuple = value;
			Renderer renderer = key;
			int item = tuple.Item2;
			renderer.sortingLayerID = sortingLayer;
			int num = sortingOrder + item;
			if (num > 32767)
			{
				LogGame.LogError($"特效[{gameObject.name}]设置sortingOrder出错：原始order+所在UI Order > {short.MaxValue}，检查原始order是否合法，大部分情况下，该值因由程序动态设置，原始order应从0开始，最大不超过其本身renderer的数量。");
			}
			renderer.sortingOrder = num;
		}
	}

	private void ResetSortingOrder()
	{
		foreach (KeyValuePair<Renderer, (int, int)> item in _defaultSorting)
		{
			Renderer key = item.Key;
			if (key != null)
			{
				key.sortingLayerID = item.Value.Item1;
				key.sortingOrder = item.Value.Item2;
			}
		}
	}

	public void SetRenderIntensity(float intensity, Action<Renderer, Material> onUnsupportedMaterial)
	{
		Renderer[] array = renderers;
		foreach (Renderer renderer in array)
		{
			if (renderer != null && renderer.enabled)
			{
				Material sharedMaterial = renderer.sharedMaterial;
				if (sharedMaterial == null || !sharedMaterial.HasProperty(MainColorKey))
				{
					onUnsupportedMaterial?.Invoke(renderer, sharedMaterial);
					continue;
				}
				Color.RGBToHSV(GetRenderDefaultColorWithCache(renderer), out var H, out var S, out var _);
				Color value = Color.HSVToRGB(H, S, intensity);
				renderer.material.SetColor(MainColorKey, value);
			}
		}
	}

	public void ResetRenderColor()
	{
		foreach (KeyValuePair<Renderer, Color> item in _particleDefaultColor)
		{
			if (item.Key != null)
			{
				Material sharedMaterial = item.Key.sharedMaterial;
				if (sharedMaterial != null && sharedMaterial.HasProperty(MainColorKey))
				{
					item.Key.material.SetColor(MainColorKey, item.Value);
				}
			}
		}
		_particleDefaultColor.Clear();
	}

	private Color GetRenderDefaultColorWithCache(Renderer render)
	{
		if (!render.enabled)
		{
			return Color.clear;
		}
		if (_particleDefaultColor.TryGetValue(render, out var value))
		{
			return value;
		}
		value = render.material.GetColor("_MainColor");
		_particleDefaultColor.set_Item(render, value);
		return value;
	}

	public override void OnPutBackToPool()
	{
		base.OnPutBackToPool();
		ResetRenderColor();
		ResetSortingOrder();
	}

	public override void OnReset()
	{
		ResetRenderColor();
		ResetSortingOrder();
		base.OnReset();
		controller = null;
		renderers = null;
		_defaultSorting.Clear();
	}
}
