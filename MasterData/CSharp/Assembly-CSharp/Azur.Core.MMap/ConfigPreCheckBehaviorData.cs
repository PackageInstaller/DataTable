using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigPreCheckBehaviorData : IAzurConfig, IConfigSkillBehaviorData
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

	public int bodySize => 137;

	public Hash128Key fingerprint => new Hash128Key(7362039472754547948uL, 2415996373922583479uL);

	public Color color => AzurConfigReadHelper.Read<Color>(_pointerOffset, 0);

	public Vector3 size => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 16);

	public Vector3 position => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 28);

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 40);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 44);

	public ConfigArray<VString> customStrings => AzurConfigReadHelper.ReadArray<VString>(_pointerOffset, 48);

	public ConfigArray<Vector3Int> customVector3Ints => AzurConfigReadHelper.ReadArray<Vector3Int>(_pointerOffset, 52);

	public ConfigArray<MyVector3> customVector3s => AzurConfigReadHelper.ReadArray<MyVector3>(_pointerOffset, 56);

	public ConfigArray<MyFloat> customFloats => AzurConfigReadHelper.ReadArray<MyFloat>(_pointerOffset, 60);

	public ConfigArray<int> customInts => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 64);

	public ConfigArray<ConfigMyCurve> customCurves => AzurConfigReadHelper.ReadArray<ConfigMyCurve>(_pointerOffset, 68);

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 72);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 76);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 80);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 84);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 88);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 92);

	public int interval => AzurConfigReadHelper.ReadInt32(_pointerOffset, 96);

	public int collisionType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 100);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 104);

	public int injectionMoveType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 108);

	public int lockType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 112);

	public int mPreChekType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 116);

	public float speed => AzurConfigReadHelper.ReadSingle(_pointerOffset, 120);

	public float radius => AzurConfigReadHelper.ReadSingle(_pointerOffset, 124);

	public float collideHeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 128);

	public bool isOpposite => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 132);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 133);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 134);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 135);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 136);

	public static bool operator ==(ConfigPreCheckBehaviorData a, ConfigPreCheckBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigPreCheckBehaviorData a, ConfigPreCheckBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigPreCheckBehaviorData? a, ConfigPreCheckBehaviorData? b)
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

	public static bool operator !=(ConfigPreCheckBehaviorData? a, ConfigPreCheckBehaviorData? b)
	{
		return !(a == b);
	}
}
