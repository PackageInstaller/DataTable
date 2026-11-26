using System;
using Gameplay.World.MonoUpdateHostManager;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Gameplay.Modules.BigWorld.Tools.ModelComponents;

[ExecuteInEditMode]
public class FloatComponent : MonoManualUpdate
{
	public bool randomSpeed;

	public float amplitude = 0.5f;

	private Vector3 startPosition;

	public float speed = 1f;

	private double _beginTime;

	private bool _useWorldTime;

	private Vector3 _lastSetPosition;

	private readonly LiteTimer _manualUpdateTimer = new LiteTimer();

	public override string ClassName => "FloatComponent";

	public override bool IsUpdateOnce => false;

	public override int UpdateInterval { get; set; } = 1;

	public override bool ForceUpdateEveryFrame => false;

	public override ManualUpdateLodPreset LODPreset => ManualUpdateLodPreset.FloatRock;

	private double TickTime
	{
		get
		{
			if (!_useWorldTime)
			{
				if (!Application.isPlaying)
				{
					return Time.realtimeSinceStartupAsDouble;
				}
				return Time.timeAsDouble;
			}
			return TimeManager.globalTimeAsDouble;
		}
	}

	protected override void OnEnable()
	{
		startPosition = transform.position;
		_lastSetPosition = Vector3.zero;
		if (randomSpeed && Application.isPlaying)
		{
			speed = UnityEngine.Random.Range(0.2f, 1.3f);
		}
		_useWorldTime = Application.isPlaying && WorldProxy._isInGame;
		_manualUpdateTimer.Update(TickTime);
		_beginTime = _manualUpdateTimer.timeAsDouble;
		if (Application.isPlaying)
		{
			EnsureNativeFallbackDriver();
		}
		RegisterToEveryFrameHost();
	}

	protected override void OnDisable()
	{
		UnregisterFromEveryFrameHost();
		transform.position = startPosition;
		startPosition = Vector3.zero;
		_lastSetPosition = Vector3.zero;
		_beginTime = 0.0;
		_useWorldTime = false;
		_manualUpdateTimer.OnReset();
	}

	public override void ManualUpdate()
	{
		ExecuteFloatTick();
	}

	private void EnsureNativeFallbackDriver()
	{
		ManualUpdateNativeFallbackDriver.EnsureDriver<FloatComponent, FloatComponentFallbackDriver>(this);
	}

	private bool UseManualUpdatePath()
	{
		if (Macro._OPEN_MANUALUPDATE && Application.isPlaying)
		{
			return WorldProxy._isInGame;
		}
		return false;
	}

	internal void MonoUpdate()
	{
		if (!this.IsDisableExecute() && enabled && gameObject.activeInHierarchy && !UseManualUpdatePath())
		{
			ExecuteFloatTick();
		}
	}

	private void ExecuteFloatTick()
	{
		Vector3 position = transform.position;
		if (_lastSetPosition != Vector3.zero && position != _lastSetPosition)
		{
			Vector3 vector = position - _lastSetPosition;
			startPosition += vector;
		}
		_manualUpdateTimer.Update(TickTime);
		double num = _manualUpdateTimer.timeAsDouble - _beginTime;
		float y = startPosition.y + (float)Math.Sin(num * (double)speed) * amplitude;
		Vector3 vector2 = new Vector3(startPosition.x, y, startPosition.z);
		transform.position = vector2;
		_lastSetPosition = vector2;
	}
}
