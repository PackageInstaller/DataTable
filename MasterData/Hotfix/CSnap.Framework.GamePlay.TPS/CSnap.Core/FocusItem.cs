using CustomGamePlay;
using UnityEngine;

namespace CSnap.Core;

public struct FocusItem
{
	private uint _focusEntityId;

	private GameObject _focusGameObject;

	private Vector3 _focusPosition;

	private GameObject _previousFocusGameObject;

	private Vector3 _previousFocusPosition;

	public GameObject FocusGameObject
	{
		get
		{
			return _focusGameObject;
		}
		set
		{
			_previousFocusGameObject = _focusGameObject;
			_focusGameObject = value;
		}
	}

	public Vector3 FocusPosition
	{
		get
		{
			return _focusPosition;
		}
		set
		{
			_previousFocusPosition = _focusPosition;
			_focusPosition = value;
		}
	}

	public uint FocusEntityId
	{
		get
		{
			return _focusEntityId;
		}
		set
		{
			_focusEntityId = value;
		}
	}

	public void Reset()
	{
		FocusGameObject = null;
		FocusPosition = AIUtility.InvalidLocation.ToVector3();
		FocusEntityId = 0u;
	}

	public void RestoreFocus()
	{
		FocusGameObject = _previousFocusGameObject;
		FocusPosition = _previousFocusPosition;
	}
}
