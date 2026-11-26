using Azur.Core.Collection;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigInjectToOwnElementBehaviorData : IAzurConfig, IConfigSkillBehaviorData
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

	public int bodySize => 82;

	public Hash128Key fingerprint => new Hash128Key(14804368154246225931uL, 8559961682821994019uL);

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public ConfigArray<VString> customStrings => AzurConfigReadHelper.ReadArray<VString>(_pointerOffset, 4);

	public ConfigArray<int> customInts => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 8);

	public ConfigArray<MyFloat> customFloats => AzurConfigReadHelper.ReadArray<MyFloat>(_pointerOffset, 12);

	public ConfigArray<MyVector3> customVector3s => AzurConfigReadHelper.ReadArray<MyVector3>(_pointerOffset, 16);

	public ConfigArray<Vector3Int> customVector3Ints => AzurConfigReadHelper.ReadArray<Vector3Int>(_pointerOffset, 20);

	public ConfigArray<UObjectId> elementDataList => AzurConfigReadHelper.ReadArray<UObjectId>(_pointerOffset, 24);

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 28);

	public EDirectInjectTargetType directInjectTargetType => (EDirectInjectTargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 32);

	public EEntityElementalType elementalType => (EEntityElementalType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 36);

	public InjectToOwnElementBehaviorData.EInjectCardIndex injectCardIndex => (InjectToOwnElementBehaviorData.EInjectCardIndex)AzurConfigReadHelper.ReadInt32(_pointerOffset, 40);

	public InjectToOwnElementBehaviorData.EInjectCardType injectCardType => (InjectToOwnElementBehaviorData.EInjectCardType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 44);

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 48);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 52);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 56);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 60);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 64);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 68);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 72);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 76);

	public bool useSelfSource => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 77);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 78);

	public bool removeElementOnEnd => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 79);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 80);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 81);

	public static bool operator ==(ConfigInjectToOwnElementBehaviorData a, ConfigInjectToOwnElementBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigInjectToOwnElementBehaviorData a, ConfigInjectToOwnElementBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigInjectToOwnElementBehaviorData? a, ConfigInjectToOwnElementBehaviorData? b)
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

	public static bool operator !=(ConfigInjectToOwnElementBehaviorData? a, ConfigInjectToOwnElementBehaviorData? b)
	{
		return !(a == b);
	}
}
