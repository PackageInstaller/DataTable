using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigPositionRecorderBehaviorData : IAzurConfig, IConfigSkillBehaviorData
{
	private int _pointerOffset;

	public int pointerOffset
	{
		get
		{
			return _pointerOffset;
		}
		set
		{
			_pointerOffset = value;
		}
	}

	public bool isValidConfig => _pointerOffset > 0;

	public int bodySize => 109;

	public Hash128Key fingerprint => new Hash128Key(2834975639625391003uL, 18373178422632741332uL);

	public Vector3 worldPosition => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 0);

	public Vector3 rotOffset => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 12);

	public Vector3 posOffset => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 24);

	public Vector3 chosenPosition => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 36);

	public VString RecordMapVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 48);

	public string RecordMap => RecordMapVS.value;

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 52);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public VString blackBoardNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 56);

	public string blackBoardName => blackBoardNameVS.value;

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 60);

	public PositionRecorderBehaviorData.EOrientationType orientationType => (PositionRecorderBehaviorData.EOrientationType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 64);

	public PositionRecorderBehaviorData.ETargetType targetType => (PositionRecorderBehaviorData.ETargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 68);

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 72);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 76);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 80);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 84);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 88);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 92);

	public int followItemId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 96);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 100);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 104);

	public bool hasTarget => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 105);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 106);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 107);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 108);

	public static bool operator ==(ConfigPositionRecorderBehaviorData a, ConfigPositionRecorderBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigPositionRecorderBehaviorData a, ConfigPositionRecorderBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigPositionRecorderBehaviorData? a, ConfigPositionRecorderBehaviorData? b)
	{
		if (!a.HasValue)
		{
			if (b.HasValue)
			{
				return b.Value._pointerOffset == 0;
			}
			return true;
		}
		if (!b.HasValue)
		{
			return a.Value._pointerOffset == 0;
		}
		return a.Value._pointerOffset == b.Value._pointerOffset;
	}

	public static bool operator !=(ConfigPositionRecorderBehaviorData? a, ConfigPositionRecorderBehaviorData? b)
	{
		return !(a == b);
	}
}
