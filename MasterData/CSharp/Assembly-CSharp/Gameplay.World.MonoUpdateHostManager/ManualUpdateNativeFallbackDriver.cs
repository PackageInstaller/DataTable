using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Gameplay.World.MonoUpdateHostManager;

public abstract class ManualUpdateNativeFallbackDriver : MonoBehaviour, IManualUpdateModeListener
{
	private int _modeListenerIndex = -1;

	int IManualUpdateModeListener.ManualUpdateModeListenerIndex
	{
		get
		{
			return _modeListenerIndex;
		}
		set
		{
			_modeListenerIndex = value;
		}
	}

	public static TDriver EnsureDriver<TOwner, TDriver>(TOwner owner) where TOwner : Component where TDriver : ManualUpdateNativeFallbackDriver, IManualUpdateNativeFallbackDriver<TOwner>
	{
		TDriver val = owner.GetComponent<TDriver>();
		if (val == null)
		{
			val = owner.gameObject.AddComponent<TDriver>();
		}
		val.Bind(owner);
		return val;
	}

	void IManualUpdateModeListener.OnManualUpdateModeChanged(bool isOpen)
	{
		ApplyManualUpdateMode(isOpen);
	}

	protected virtual void Awake()
	{
		Macro.AddManualUpdateModeListener(this);
		ApplyManualUpdateMode(Macro._OPEN_MANUALUPDATE);
	}

	protected virtual void OnDestroy()
	{
		Macro.RemoveManualUpdateModeListener(this);
	}

	protected void ApplyCurrentManualUpdateMode()
	{
		Macro.AddManualUpdateModeListener(this);
		ApplyManualUpdateMode(Macro._OPEN_MANUALUPDATE);
	}

	private void ApplyManualUpdateMode(bool isOpen)
	{
		enabled = !Application.isPlaying || !isOpen || !WorldProxy._isInGame;
	}
}
public abstract class ManualUpdateNativeFallbackDriver<TOwner> : ManualUpdateNativeFallbackDriver, IManualUpdateNativeFallbackDriver<TOwner> where TOwner : Component
{
	private TOwner _owner;

	protected TOwner Owner
	{
		get
		{
			if (_owner == null)
			{
				_owner = GetComponent<TOwner>();
			}
			return _owner;
		}
	}

	protected override void Awake()
	{
		_owner = GetComponent<TOwner>();
		base.Awake();
	}

	public void Bind(TOwner owner)
	{
		_owner = owner;
		ApplyCurrentManualUpdateMode();
	}
}
