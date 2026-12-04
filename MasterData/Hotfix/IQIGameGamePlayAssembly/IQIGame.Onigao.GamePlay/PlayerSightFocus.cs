using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Rendering;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class PlayerSightFocus : Singleton<PlayerSightFocus>
{
	public enum Priority
	{
		Hijack,
		AddScene,
		MainScene
	}

	private bool _enabled;

	private Vector3?[] _sightFocusPoints;

	public Vector3 playerSightFocusPoint
	{
		get
		{
			if (_sightFocusPoints == null)
			{
				return default;
			}
			for (int i = 0; i < _sightFocusPoints.Length; i++)
			{
				Vector3? vector = _sightFocusPoints[i];
				if (vector.HasValue)
				{
					return vector.Value;
				}
			}
			return default;
		}
	}

	private PlayerSightFocus()
	{
	}

	public void Enable()
	{
		_enabled = true;
		if (_sightFocusPoints == null)
		{
			_sightFocusPoints = new Vector3?[Enum.GetValues(typeof(Priority)).Length];
		}
		ClearCache();
		ManagerCenter.MonoDriver.updateEvent += OnUpdate;
	}

	public void Disable()
	{
		ManagerCenter.MonoDriver.updateEvent -= OnUpdate;
		ClearCache();
		_enabled = false;
	}

	private void ClearCache()
	{
		for (int i = 0; i < _sightFocusPoints.Length; i++)
		{
			_sightFocusPoints[i] = null;
		}
	}

	private void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
		GameRender.Instance.SetWorldPlayerCenter(playerSightFocusPoint);
		_sightFocusPoints[0] = null;
	}

	internal void SetPlayerSightFocus(Vector3 position, Priority priority)
	{
		if (!_enabled)
		{
			GameRender.Instance.SetWorldPlayerCenter(position);
		}
		else
		{
			_sightFocusPoints[(int)priority] = position;
		}
	}

	internal void BackToMainScene()
	{
		_sightFocusPoints[1] = null;
	}
}
