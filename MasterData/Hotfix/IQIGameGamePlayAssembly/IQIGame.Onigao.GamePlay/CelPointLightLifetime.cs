using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[DisallowMultipleComponent]
public sealed class CelPointLightLifetime : MonoBehaviour
{
	private readonly List<CelPointLightBinding> _bindings = new List<CelPointLightBinding>();

	internal void AddBinding(CelPointLightBinding binding)
	{
		_bindings.Add(binding);
	}

	internal void RemoveBinding(CelPointLightBinding binding)
	{
		_bindings.Remove(binding);
	}

	private void OnDisable()
	{
		ReleaseBindings();
	}

	private void OnDestroy()
	{
		ReleaseBindings();
	}

	private void ReleaseBindings()
	{
		while (_bindings.Count > 0)
		{
			int index = _bindings.Count - 1;
			CelPointLightBinding celPointLightBinding = _bindings.get_Item(index);
			_bindings.RemoveAt(index);
			try
			{
				celPointLightBinding.Release();
			}
			catch (Exception e)
			{
				LogGame.LogError("特效 [" + name + "] 禁用时恢复点光失败。");
				LogGame.LogException(e);
			}
		}
	}
}
