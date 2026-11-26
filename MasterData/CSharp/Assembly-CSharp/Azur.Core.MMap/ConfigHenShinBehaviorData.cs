using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigHenShinBehaviorData : IAzurConfig, IConfigSkillBehaviorData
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

	public int bodySize => 60;

	public Hash128Key fingerprint => new Hash128Key(15302232846167209041uL, 4720814224158810633uL);

	public Vector3 offsetPos => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 0);

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 12);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public ConfigArray<ConfigHenShinBehaviorAnimationFrameData> animationFrameDatas => AzurConfigReadHelper.ReadArray<ConfigHenShinBehaviorAnimationFrameData>(_pointerOffset, 16);

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 20);

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 24);

	public int enemyId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 28);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 32);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 36);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 40);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 44);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 48);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 52);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 56);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 57);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 58);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 59);

	public static bool operator ==(ConfigHenShinBehaviorData a, ConfigHenShinBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigHenShinBehaviorData a, ConfigHenShinBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigHenShinBehaviorData? a, ConfigHenShinBehaviorData? b)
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

	public static bool operator !=(ConfigHenShinBehaviorData? a, ConfigHenShinBehaviorData? b)
	{
		return !(a == b);
	}
}
