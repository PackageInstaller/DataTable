using UnityEngine;

namespace Flux;

[FEvent("Sequence/FSwitchEvent", typeof(FInputTrack))]
public class FSwitchEvent : FEvent
{
	[SerializeField]
	[HideInInspector]
	private int _toFrame;

	[SerializeField]
	[HideInInspector]
	private int switchFrame;

	[HideInInspector]
	[SerializeField]
	private int unMoveFrames;

	public InputEventType InputType = InputEventType.Finish;

	public KeyCode keyCode;

	public int ToFrame
	{
		get
		{
			return _toFrame;
		}
		set
		{
			_toFrame = value;
		}
	}

	public int SwitchFrame
	{
		get
		{
			return switchFrame;
		}
		set
		{
			switchFrame = value;
		}
	}

	public int UnMoveFrames
	{
		get
		{
			return unMoveFrames;
		}
		set
		{
			unMoveFrames = value;
		}
	}

	public override string Text
	{
		get
		{
			if (InputType == InputEventType.Finish)
			{
				return InputType.ToString() + UnMoveFrames;
			}
			return InputType.ToString();
		}
	}
}
