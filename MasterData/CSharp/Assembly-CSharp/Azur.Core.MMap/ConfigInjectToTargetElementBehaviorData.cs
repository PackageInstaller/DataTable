using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigInjectToTargetElementBehaviorData : IAzurConfig, IConfigSkillBehaviorData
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

	public int bodySize => 167;

	public Hash128Key fingerprint => new Hash128Key(13954279151141290837uL, 9634216138063970855uL);

	public Color color => AzurConfigReadHelper.Read<Color>(_pointerOffset, 0);

	public Vector3 size => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 16);

	public Vector3 position => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 28);

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 40);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public ConfigArray<UObjectId> elementBaseDatas => AzurConfigReadHelper.ReadArray<UObjectId>(_pointerOffset, 44);

	public ConfigArray<UObjectId> toOwnElementBaseDatas => AzurConfigReadHelper.ReadArray<UObjectId>(_pointerOffset, 48);

	public ConfigArray<VString> customStrings => AzurConfigReadHelper.ReadArray<VString>(_pointerOffset, 52);

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 56);

	public ConfigArray<Vector3Int> customVector3Ints => AzurConfigReadHelper.ReadArray<Vector3Int>(_pointerOffset, 60);

	public ConfigArray<MyVector3> customVector3s => AzurConfigReadHelper.ReadArray<MyVector3>(_pointerOffset, 64);

	public ConfigArray<MyFloat> customFloats => AzurConfigReadHelper.ReadArray<MyFloat>(_pointerOffset, 68);

	public ConfigArray<int> customInts => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 72);

	public ECollisionLayer collisionLayer => (ECollisionLayer)AzurConfigReadHelper.ReadInt32(_pointerOffset, 76);

	public ETargetType targetType => (ETargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 80);

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 84);

	public int cutGrassMaxNum => AzurConfigReadHelper.ReadInt32(_pointerOffset, 88);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 92);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 96);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 100);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 104);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 108);

	public int maxTargetCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 112);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 116);

	public int interval => AzurConfigReadHelper.ReadInt32(_pointerOffset, 120);

	public int injectionMoveType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 124);

	public int lockType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 128);

	public int collisionType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 132);

	public int toOwnMaxCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 136);

	public float dmgTxtHeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 140);

	public float cutGrassMaxRatio => AzurConfigReadHelper.ReadSingle(_pointerOffset, 144);

	public float speed => AzurConfigReadHelper.ReadSingle(_pointerOffset, 148);

	public float collideHeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 152);

	public float radius => AzurConfigReadHelper.ReadSingle(_pointerOffset, 156);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 160);

	public bool useIndicator => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 161);

	public bool enableCutGrass => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 162);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 163);

	public bool isOpposite => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 164);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 165);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 166);

	public static bool operator ==(ConfigInjectToTargetElementBehaviorData a, ConfigInjectToTargetElementBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigInjectToTargetElementBehaviorData a, ConfigInjectToTargetElementBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigInjectToTargetElementBehaviorData? a, ConfigInjectToTargetElementBehaviorData? b)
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

	public static bool operator !=(ConfigInjectToTargetElementBehaviorData? a, ConfigInjectToTargetElementBehaviorData? b)
	{
		return !(a == b);
	}
}
