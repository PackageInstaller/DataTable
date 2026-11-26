using AK.Wwise;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class EntitySoundTransmitArgs : BaseTransmitArgs
{
	public string eventName;

	public GameObject followTarget;

	public bool autoRelease;

	public int audioRemoveDelayMs;

	public string cdKey;

	public float cdSeconds;

	public EventCallback endCallback;

	public AudioSourceWrap wrap;

	public int fadeOutMs;

	public AudioSourceWrap result;

	public bool cdPass;

	public override void OnReset()
	{
		base.OnReset();
		eventName = null;
		followTarget = null;
		autoRelease = false;
		audioRemoveDelayMs = 0;
		cdKey = null;
		cdSeconds = 0f;
		endCallback = null;
		wrap = default;
		fadeOutMs = 0;
		result = default;
		cdPass = false;
	}
}
