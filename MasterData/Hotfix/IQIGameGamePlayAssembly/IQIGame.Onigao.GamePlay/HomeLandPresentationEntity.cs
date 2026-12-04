using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class HomeLandPresentationEntity : IReusableClass
{
	private BaseHomeLandEntity _owner;

	private bool _isLoaded;

	private bool _placementValid = true;

	private bool _isSelected;

	private HomeLandInstancedEntityService InstancedEntityService => Singleton<HomeLandModule>.Instance.homeLandController?.entityCtrl?.InstancedEntityService;

	public bool IsLoaded
	{
		get
		{
			if (_isLoaded)
			{
				return InstancedEntityService?.Contains(_owner) ?? false;
			}
			return false;
		}
	}

	public uint MaxStore => 100u;

	public void Init(BaseHomeLandEntity owner)
	{
		_owner = owner;
	}

	public void OnReset()
	{
		HideEntity();
		_owner = null;
		_isSelected = false;
		_placementValid = true;
		_isLoaded = false;
	}

	public UniTask LoadAndInstantiate()
	{
		if (_isLoaded || _owner == null)
		{
			return UniTask.CompletedTask;
		}
		HomeLandInstancedEntityService instancedEntityService = InstancedEntityService;
		if (instancedEntityService == null || !instancedEntityService.IsInitialized)
		{
			LogGame.LogError($"Instanced HomeLand entity service is unavailable for entity {_owner.id}");
			return UniTask.CompletedTask;
		}
		instancedEntityService.SetSelected(_owner, _isSelected);
		instancedEntityService.SetPlacementValid(_owner, _placementValid);
		_isLoaded = instancedEntityService.Create(_owner);
		if (_isLoaded)
		{
			_owner.BroadcastComponentEvent(TComponentEvent.OnEntityObjectLoaded, EntityLoadState.CompleteByLoad);
		}
		return UniTask.CompletedTask;
	}

	private void HideEntity()
	{
		bool isLoaded = _isLoaded;
		InstancedEntityService?.Destroy(_owner);
		_isLoaded = false;
		if (isLoaded)
		{
			_owner?.BroadcastComponentEvent(TComponentEvent.OnEntityObjectHided);
		}
	}

	public void SetEntitySelect(bool selected)
	{
		_isSelected = selected;
		InstancedEntityService?.SetSelected(_owner, selected);
	}

	public void SetEntityPosState(bool valid)
	{
		_placementValid = valid;
		InstancedEntityService?.SetPlacementValid(_owner, valid);
	}

	public bool TryGetScreenBounds(Camera camera, out Rect screenBounds)
	{
		screenBounds = default;
		if (IsLoaded && InstancedEntityService != null)
		{
			return InstancedEntityService.TryGetScreenBounds(_owner, camera, out screenBounds);
		}
		return false;
	}

	public int GetInteractWorldPoints(List<Vector3> results)
	{
		return InstancedEntityService?.GetInteractWorldPoints(_owner, results) ?? 0;
	}

	public void SetVisible(bool visible)
	{
		InstancedEntityService?.SetVisible(_owner, visible);
	}

	public void UpdatePosition()
	{
		InstancedEntityService?.SetPose(_owner);
	}
}
