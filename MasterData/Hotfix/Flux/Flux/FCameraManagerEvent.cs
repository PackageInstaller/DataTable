using UnityEngine;

namespace Flux;

public class FCameraManagerEvent : FEvent
{
	[Tooltip("Camera that should become active")]
	[SerializeField]
	private Camera _camera;

	public Camera Camera
	{
		get
		{
			return _camera;
		}
		set
		{
			_camera = value;
		}
	}

	public override string Text
	{
		get
		{
			if (!(_camera == null))
			{
				return _camera.name;
			}
			return "!Missing!";
		}
		set
		{
		}
	}

	protected override void OnInit()
	{
		if (GetId() != 0)
		{
			return;
		}
		foreach (FCameraManagerEvent @event in Track.Events)
		{
			if (@event.Camera != null)
			{
				@event.Camera.gameObject.SetActive(value: false);
			}
		}
	}

	protected override void OnTrigger(float timeSinceTrigger)
	{
		_camera.gameObject.SetActive(value: true);
	}

	protected override void OnFinish()
	{
		_camera.gameObject.SetActive(value: false);
	}
}
