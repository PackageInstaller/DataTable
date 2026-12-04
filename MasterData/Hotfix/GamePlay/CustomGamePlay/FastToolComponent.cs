using System;
using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class FastToolComponent : BaseComponent
{
	private uint _CameraEntityId;

	private uint _LocalPlayerEntityId;

	public bool IsPlayingTimelineCamera;

	public uint _LocalRoleEntityId;

	public uint _CameraOwnerEntityId;

	public bool EntranceIsEnd;

	public float LastExecuteTime;

	public float LastUpdateTime;

	public uint CameraEntityId
	{
		get
		{
			return _CameraEntityId;
		}
		set
		{
			if (_CameraEntityId != value)
			{
				OnCameraEntityIdChanged?.Invoke(_CameraEntityId, value);
				_CameraEntityId = value;
			}
		}
	}

	public uint LocalPlayerEntityId
	{
		get
		{
			return _LocalPlayerEntityId;
		}
		set
		{
			if (_LocalPlayerEntityId != value)
			{
				OnLocalPlayerEntityIdChanged?.Invoke(_LocalPlayerEntityId, value);
				_LocalPlayerEntityId = value;
			}
		}
	}

	public uint LocalRoleEntityId
	{
		get
		{
			return _LocalRoleEntityId;
		}
		set
		{
			if (_LocalRoleEntityId != value)
			{
				OnLocalRoleEntityIdChanged?.Invoke(_LocalRoleEntityId, value);
				_LocalRoleEntityId = value;
			}
		}
	}

	public uint CameraOwnerEntityId
	{
		get
		{
			return _CameraOwnerEntityId;
		}
		set
		{
			if (_CameraOwnerEntityId != value)
			{
				OnLocalRoleEntityIdChanged?.Invoke(_CameraOwnerEntityId, value);
				_CameraOwnerEntityId = value;
			}
		}
	}

	public event Action<uint, uint> OnCameraEntityIdChanged;

	public event Action<uint, uint> OnLocalPlayerEntityIdChanged;

	public event Action<uint, uint> OnLocalRoleEntityIdChanged;

	public override void OnReset()
	{
		OnCameraEntityIdChanged = null;
		OnLocalPlayerEntityIdChanged = null;
		OnLocalRoleEntityIdChanged = null;
		CameraEntityId = 0u;
		LocalPlayerEntityId = 0u;
		LocalRoleEntityId = 0u;
		CameraOwnerEntityId = 0u;
		_CameraEntityId = 0u;
		_LocalPlayerEntityId = 0u;
		_LocalRoleEntityId = 0u;
		_CameraOwnerEntityId = 0u;
		EntranceIsEnd = false;
		IsPlayingTimelineCamera = false;
		LastExecuteTime = 0f;
		LastUpdateTime = 0f;
	}
}
