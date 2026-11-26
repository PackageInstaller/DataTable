using Gameplay.World.MonoUpdateHostManager;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Gameplay.Modules.Home.Mono;

[DisallowMultipleComponent]
[ExecuteAlways]
public class FloatCurveAnimation : MonoManualUpdate
{
	[SerializeField]
	[Tooltip("Height offset curve for one cycle. Curve time should range from 0 to 1.")]
	private AnimationCurve heightCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.25f, 0.2f), new Keyframe(0.75f, -0.2f), new Keyframe(1f, 0f));

	[SerializeField]
	[Min(0.01f)]
	[Tooltip("Duration in seconds for one complete breathing cycle.")]
	private float cycleDuration = 2f;

	private float _initialLocalY;

	private bool _hasInitialLocalY;

	public override string ClassName => "FloatCurveAnimation";

	public override bool IsUpdateOnce => false;

	public override int UpdateInterval { get; set; } = 1;

	public override bool ForceUpdateEveryFrame => false;

	protected override void OnEnable()
	{
		_initialLocalY = transform.localPosition.y;
		_hasInitialLocalY = true;
		EnsureNativeFallbackDriver();
		RegisterToEveryFrameHost();
		SampleHeight();
	}

	protected override void OnDisable()
	{
		UnregisterFromEveryFrameHost();
		RestoreInitialHeight();
	}

	public override void ManualUpdate()
	{
		SampleHeight();
	}

	internal void MonoUpdate()
	{
		if (enabled && gameObject.activeInHierarchy && !UseManualUpdatePath())
		{
			SampleHeight();
		}
	}

	private void SampleHeight()
	{
		if (_hasInitialLocalY && heightCurve != null && heightCurve.length != 0 && !(cycleDuration <= 0f))
		{
			float time = (float)(Time.timeAsDouble % (double)cycleDuration / (double)cycleDuration);
			Vector3 localPosition = transform.localPosition;
			localPosition.y = _initialLocalY + heightCurve.Evaluate(time);
			transform.localPosition = localPosition;
		}
	}

	private void RestoreInitialHeight()
	{
		if (_hasInitialLocalY)
		{
			Vector3 localPosition = transform.localPosition;
			localPosition.y = _initialLocalY;
			transform.localPosition = localPosition;
			_hasInitialLocalY = false;
		}
	}

	private void EnsureNativeFallbackDriver()
	{
		ManualUpdateNativeFallbackDriver.EnsureDriver<FloatCurveAnimation, FloatCurveAnimationFallbackDriver>(this);
	}

	private static bool UseManualUpdatePath()
	{
		if (Application.isPlaying && Macro._OPEN_MANUALUPDATE)
		{
			return WorldProxy._isInGame;
		}
		return false;
	}
}
