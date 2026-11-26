using System;
using Lens.Framework.Extension;
using UnityEngine;

namespace Gameplay.Modules.HomeDorm.Runtime;

[RequireComponent(typeof(HomeDormRoleStockingsController))]
public class HomeDormRoleStockingsTest : MonoBehaviour
{
	public HomeDormRoleStockingsController.E_HomeDormRoleStockingsType type;

	private HomeDormRoleStockingsController _controller;

	private HomeDormRoleStockingsController.HomeDormRoleStockingsData _currentData;

	private Transform _indicator;

	private void Awake()
	{
		_controller = GetComponent<HomeDormRoleStockingsController>();
	}

	public void Init()
	{
		if (_currentData != null)
		{
			HomeDormRoleStockingsController.HomeDormRoleStockingsData currentData = _currentData;
			currentData.OnProgressChange = (Action<float>)Delegate.Remove(currentData.OnProgressChange, new Action<float>(OnProgressChange));
		}
		_currentData = _controller.GetDataByType(type);
		HomeDormRoleStockingsController.HomeDormRoleStockingsData currentData2 = _currentData;
		currentData2.OnProgressChange = (Action<float>)Delegate.Combine(currentData2.OnProgressChange, new Action<float>(OnProgressChange));
		OnProgressChange(_currentData.Progress);
	}

	private void OnDestroy()
	{
		if (_indicator != null)
		{
			UnityEngine.Object.Destroy(_indicator.gameObject);
		}
	}

	private void OnProgressChange(float progress)
	{
		if (_currentData.HasConfig && !(_currentData.indicator == null) && _indicator == null)
		{
			GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
			gameObject.name = "CubeIndicator";
			gameObject.transform.localScale = new Vector3(0.02f, 0.15f, 0.15f);
			_indicator = gameObject.transform;
			_indicator.Reset(_currentData.indicator);
		}
	}
}
